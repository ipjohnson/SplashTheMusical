using SplashTheMusical.Schemas;

namespace SplashTheMusical.Diagrams.JsonSchema;

/// <summary>
/// Knows a JSON Schema by its content: a <c>$schema</c> among the keys at the top whose value is an address of
/// <c>json-schema.org</c>, with <c>http</c> or <c>https</c>. A <c>$schema</c> of another address, as the config file of a
/// tool names the schema it is checked with, is no mark of a schema, and neither is one below the top.
/// </summary>
internal static class JsonSchemaDetector
{
	public const string Key = "$schema";

	private const string Host = "json-schema.org";

	/// <summary>Whether <paramref name="text"/>, the text the detectors see, is a JSON Schema.</summary>
	/// <param name="allowMarker">Whether the schema may start with the YAML document marker <c>---</c>.</param>
	public static bool IsSchema(ReadOnlySpan<char> text, bool allowMarker)
	{
		// Few texts hold the host, so the keys of most are not read.
		if (!text.Contains(Host, StringComparison.Ordinal) || !StartsWithKey(text))
		{
			return false;
		}

		var at = DocumentKey.ValueOf(text, Key, allowMarker);
		return at >= 0 && IsAddress(ValueAt(text, at));
	}

	/// <summary>Whether <paramref name="text"/> is a JSON Schema that starts with the YAML document marker <c>---</c>.</summary>
	public static bool StartsWithMarker(ReadOnlySpan<char> text) => !IsSchema(text, allowMarker: false) && IsSchema(text, allowMarker: true);

	/// <summary>Whether <paramref name="address"/> is one of <c>json-schema.org</c>, such as <c>http://json-schema.org/draft-07/schema#</c>.</summary>
	public static bool IsAddress(string address)
	{
		var at = address.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ? 8
			: address.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ? 7
			: -1;
		if (at < 0 || !address.AsSpan(at).StartsWith(Host, StringComparison.Ordinal))
		{
			return false;
		}

		var end = at + Host.Length;
		return end == address.Length || address[end] is '/' or '#';
	}

	/// <summary>
	/// Whether the first line that is not blank, a comment or the marker <c>---</c> starts a JSON object or holds a colon,
	/// as a YAML key does. A keyword line, such as <c>yaml</c>, holds none, so it decides the type.
	/// </summary>
	private static bool StartsWithKey(ReadOnlySpan<char> text)
	{
		while (!text.IsEmpty)
		{
			var end = text.IndexOfAny('\r', '\n');
			var line = (end < 0 ? text : text[..end]).Trim(" \t﻿");
			if (!line.IsEmpty && line[0] != '#' && !line.StartsWith("---", StringComparison.Ordinal))
			{
				return line[0] == '{' || line.Contains(':');
			}

			text = end < 0 ? default : text[(end + 1)..];
		}

		return false;
	}

	/// <summary>The string that starts at or after <paramref name="at"/> on its line, without its quotes. JSON may write a <c>/</c> as <c>\/</c>.</summary>
	private static string ValueAt(ReadOnlySpan<char> text, int at)
	{
		while (at < text.Length && text[at] is ' ' or '\t' or '\r' or '\n')
		{
			at++;
		}

		var rest = text[at..];
		if (rest.IsEmpty)
		{
			return "";
		}

		if (rest[0] is '"' or '\'')
		{
			var close = rest[1..].IndexOf(rest[0]);
			return close < 0 ? "" : rest.Slice(1, close).ToString().Replace("\\/", "/", StringComparison.Ordinal);
		}

		var end = rest.IndexOfAny(' ', '\r', '\n');
		return (end < 0 ? rest : rest[..end]).ToString();
	}
}
