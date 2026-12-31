using System.Text;

namespace SplashTheMusical.Schemas;

/// <summary>
/// Knows a document by its first key, such as an OpenAPI spec by <c>openapi</c> or an AsyncAPI document by
/// <c>asyncapi</c>, so the file draws unchanged: YAML whose first key is the key, after any comment lines, or a JSON
/// object with the key among its members. It reads no more of the text than it needs, and does not check the key's
/// value, which the type's reader refuses with an error.
/// </summary>
/// <remarks>
/// A YAML document may start with the document marker <c>---</c>, which Mermaid reads as the start of front matter. Such
/// a document is known only after front matter, as <c>allowMarker</c> says, so the front matter decides what the first
/// <c>---</c> is.
/// </remarks>
internal static class DocumentKey
{
	/// <summary>Whether <paramref name="text"/>, the text the detectors see, is a document of <paramref name="key"/>.</summary>
	/// <param name="allowMarker">Whether the document may start with the YAML document marker <c>---</c>.</param>
	public static bool IsFirst(ReadOnlySpan<char> text, string key, bool allowMarker)
	{
		var at = Start(text, allowMarker);
		return at >= 0 && (text[at..].StartsWith("{", StringComparison.Ordinal) ? OfJson(text, at, key) : OfYaml(text, at, key)) >= 0;
	}

	/// <summary>
	/// The offset after the colon of <paramref name="key"/> among the keys at the top of <paramref name="text"/>, or -1
	/// when it has no such key. In YAML the keys after the first start their lines.
	/// </summary>
	/// <param name="allowMarker">Whether the document may start with the YAML document marker <c>---</c>.</param>
	public static int ValueOf(ReadOnlySpan<char> text, string key, bool allowMarker)
	{
		var at = Start(text, allowMarker);
		if (at < 0 || text[at..].StartsWith("{", StringComparison.Ordinal))
		{
			return at < 0 ? -1 : OfJson(text, at, key);
		}

		while (at < text.Length && !IsMarker(text, at) && !text[at..].StartsWith("...", StringComparison.Ordinal))
		{
			var value = OfYaml(text, at, key);
			if (value >= 0)
			{
				return value;
			}

			var end = text[at..].IndexOfAny('\r', '\n');
			at = end < 0 ? text.Length : at + end + 1;
		}

		return -1;
	}

	// The offset of the document's first key or brace, or -1 when a marker that is not allowed stands before it.
	private static int Start(ReadOnlySpan<char> text, bool allowMarker)
	{
		var at = SkipYamlSpace(text, 0);
		if (!IsMarker(text, at))
		{
			return at;
		}

		return allowMarker ? SkipYamlSpace(text, at + 3) : -1;
	}

	/// <summary>Whether <paramref name="text"/> is a document of <paramref name="key"/> that starts with the YAML document marker <c>---</c>.</summary>
	public static bool StartsWithMarker(ReadOnlySpan<char> text, string key)
	{
		var at = SkipYamlSpace(text, 0);
		return IsMarker(text, at) && OfYaml(text, SkipYamlSpace(text, at + 3), key) >= 0;
	}

	/// <summary>Whether <paramref name="before"/>, the source before the text the detectors see, holds front matter.</summary>
	public static bool HasFrontMatter(ReadOnlySpan<char> before) => before.TrimStart().StartsWith("---", StringComparison.Ordinal);

	/// <summary>
	/// Writes <paramref name="text"/>, a document of <paramref name="key"/>, as it is after the preamble that
	/// <paramref name="output"/> holds. A document that starts with the YAML document marker gets the front matter
	/// <c>{}</c> before it when the preamble wrote none, so the marker is not read as the start of front matter. Front
	/// matter with nothing between its fences is not front matter.
	/// </summary>
	public static void Write(string text, string key, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(output);
		if (StartsWithMarker(text, key) && !HasFrontMatter(output.ToString()))
		{
			output.Insert(0, "---\n{}\n---\n");
		}

		output.Append(text);
	}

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

	// key, "key" or 'key', then a colon that ends the key.
	private static int OfYaml(ReadOnlySpan<char> text, int at, string key)
	{
		var rest = text[at..];
		int length;
		if (rest.StartsWith(key, StringComparison.Ordinal))
		{
			length = key.Length;
		}
		else if (rest.Length > key.Length + 1 && rest[0] is '"' or '\'' && rest[1..].StartsWith(key, StringComparison.Ordinal) && rest[key.Length + 1] == rest[0])
		{
			length = key.Length + 2;
		}
		else
		{
			return -1;
		}

		while (length < rest.Length && rest[length] is ' ' or '\t')
		{
			length++;
		}

		return length < rest.Length && rest[length] == ':' && (length + 1 == rest.Length || rest[length + 1] is ' ' or '\t' or '\r' or '\n') ? at + length + 1 : -1;
	}

	// The members of the object at the top, read up to the key or to the first text that is not JSON.
	private static int OfJson(ReadOnlySpan<char> text, int at, string key)
	{
		at++;
		while (true)
		{
			at = SkipJsonSpace(text, at);
			if (at >= text.Length || text[at] != '"')
			{
				return -1;
			}

			var keyStart = at + 1;
			at = SkipString(text, at);
			if (at < 0)
			{
				return -1;
			}

			var found = text[keyStart..(at - 1)].SequenceEqual(key);
			at = SkipJsonSpace(text, at);
			if (at >= text.Length || text[at] != ':')
			{
				return -1;
			}

			if (found)
			{
				return at + 1;
			}

			at = SkipValue(text, SkipJsonSpace(text, at + 1));
			if (at < 0)
			{
				return -1;
			}

			at = SkipJsonSpace(text, at);
			if (at >= text.Length || text[at] != ',')
			{
				return -1;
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
