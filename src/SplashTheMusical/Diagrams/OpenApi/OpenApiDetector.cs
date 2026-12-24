namespace SplashTheMusical.Diagrams.OpenApi;

/// <summary>
/// Knows an OpenAPI spec by its first key, so a spec file draws unchanged: YAML whose first key is <c>openapi</c>, after
/// any comment lines, or a JSON object with an <c>openapi</c> key among its members. It reads no more of the text than
/// it needs, and does not check the version, which the reader refuses with an error when it is not 3.0 or 3.1.
/// </summary>
/// <remarks>
/// A YAML spec may start with the document marker <c>---</c>, which Mermaid reads as the start of front matter. Such a
/// spec is known only after front matter, as <c>allowMarker</c> says, so the front matter decides what the first
/// <c>---</c> is.
/// </remarks>
internal static class OpenApiDetector
{
	private const string Key = "openapi";

	/// <summary>Whether <paramref name="text"/>, the text the detectors see, is an OpenAPI spec.</summary>
	/// <param name="allowMarker">Whether the spec may start with the YAML document marker <c>---</c>.</param>
	public static bool IsSpec(ReadOnlySpan<char> text, bool allowMarker)
	{
		var at = SkipYamlSpace(text, 0);
		if (at < text.Length && text[at] == '{')
		{
			return HasJsonKey(text, at);
		}

		if (IsMarker(text, at))
		{
			if (!allowMarker)
			{
				return false;
			}

			at = SkipYamlSpace(text, at + 3);
		}

		return IsYamlKey(text, at);
	}

	/// <summary>Whether <paramref name="text"/> is a spec that starts with the YAML document marker <c>---</c>.</summary>
	public static bool StartsWithMarker(ReadOnlySpan<char> text)
	{
		var at = SkipYamlSpace(text, 0);
		return IsMarker(text, at) && IsYamlKey(text, SkipYamlSpace(text, at + 3));
	}

	/// <summary>Whether <paramref name="before"/>, the source before the text the detectors see, holds front matter.</summary>
	public static bool HasFrontMatter(ReadOnlySpan<char> before) => before.TrimStart().StartsWith("---", StringComparison.Ordinal);

	// White space, a byte order mark and comment lines.
	private static int SkipYamlSpace(ReadOnlySpan<char> text, int at)
	{
		while (at < text.Length)
		{
			var c = text[at];
			if (c is ' ' or '\t' or '\r' or '\n' or '﻿')
			{
				at++;
			}
			else if (c == '#')
			{
				while (at < text.Length && text[at] is not '\r' and not '\n')
				{
					at++;
				}
			}
			else
			{
				break;
			}
		}

		return at;
	}

	private static bool IsMarker(ReadOnlySpan<char> text, int at) =>
		text[at..].StartsWith("---", StringComparison.Ordinal) && (at + 3 == text.Length || text[at + 3] is ' ' or '\t' or '\r' or '\n');

	// openapi, "openapi" or 'openapi', then a colon that ends the key.
	private static bool IsYamlKey(ReadOnlySpan<char> text, int at)
	{
		var rest = text[at..];
		int length;
		if (rest.StartsWith(Key, StringComparison.Ordinal))
		{
			length = Key.Length;
		}
		else if (rest.Length > Key.Length + 1 && rest[0] is '"' or '\'' && rest[1..].StartsWith(Key, StringComparison.Ordinal) && rest[Key.Length + 1] == rest[0])
		{
			length = Key.Length + 2;
		}
		else
		{
			return false;
		}

		while (length < rest.Length && rest[length] is ' ' or '\t')
		{
			length++;
		}

		return length < rest.Length && rest[length] == ':' && (length + 1 == rest.Length || rest[length + 1] is ' ' or '\t' or '\r' or '\n');
	}

	// The members of the object at the top, read up to the key or to the first text that is not JSON.
	private static bool HasJsonKey(ReadOnlySpan<char> text, int at)
	{
		at++;
		while (true)
		{
			at = SkipJsonSpace(text, at);
			if (at >= text.Length || text[at] != '"')
			{
				return false;
			}

			var keyStart = at + 1;
			at = SkipString(text, at);
			if (at < 0)
			{
				return false;
			}

			if (text[keyStart..(at - 1)].SequenceEqual(Key))
			{
				return true;
			}

			at = SkipJsonSpace(text, at);
			if (at >= text.Length || text[at] != ':')
			{
				return false;
			}

			at = SkipValue(text, SkipJsonSpace(text, at + 1));
			if (at < 0)
			{
				return false;
			}

			at = SkipJsonSpace(text, at);
			if (at >= text.Length || text[at] != ',')
			{
				return false;
			}

			at++;
		}
	}

	private static int SkipJsonSpace(ReadOnlySpan<char> text, int at)
	{
		while (at < text.Length && text[at] is ' ' or '\t' or '\r' or '\n')
		{
			at++;
		}

		return at;
	}

	/// <summary>The offset after the string that opens at <paramref name="at"/>, or -1 when it does not close.</summary>
	private static int SkipString(ReadOnlySpan<char> text, int at)
	{
		at++;
		while (at < text.Length)
		{
			var c = text[at];
			if (c == '\\')
			{
				at += 2;
			}
			else if (c == '"')
			{
				return at + 1;
			}
			else
			{
				at++;
			}
		}

		return -1;
	}

	/// <summary>The offset after the value at <paramref name="at"/>, or -1 when it does not end.</summary>
	private static int SkipValue(ReadOnlySpan<char> text, int at)
	{
		if (at >= text.Length)
		{
			return -1;
		}

		if (text[at] == '"')
		{
			return SkipString(text, at);
		}

		if (text[at] is '{' or '[')
		{
			var depth = 0;
			while (at < text.Length)
			{
				var c = text[at];
				if (c == '"')
				{
					at = SkipString(text, at);
					if (at < 0)
					{
						return -1;
					}

					continue;
				}

				if (c is '{' or '[')
				{
					depth++;
				}
				else if (c is '}' or ']' && --depth == 0)
				{
					return at + 1;
				}

				at++;
			}

			return -1;
		}

		var start = at;
		while (at < text.Length && text[at] is not (',' or '}' or ']' or ' ' or '\t' or '\r' or '\n'))
		{
			at++;
		}

		return at > start ? at : -1;
	}
}
