using System.Globalization;
using System.Text;

namespace SplashTheMusical.Diagrams.GraphQL;

/// <summary>The values of GraphQL's strings, as the specification of September 2026 says under String Value.</summary>
internal static class GraphQLStrings
{
	/// <summary>
	/// The length of the escape sequence that <paramref name="text"/> starts with, and the character it stands for in
	/// <paramref name="value"/>, or 0 when GraphQL has no such escape sequence. Two <c>\u</c> sequences of a surrogate
	/// pair are one escape sequence.
	/// </summary>
	public static int EscapeLength(ReadOnlySpan<char> text, out int value)
	{
		value = 0;
		if (text.Length < 2)
		{
			return 0;
		}

		if (text[1] != 'u')
		{
			value = text[1] switch
			{
				'"' or '\\' or '/' => text[1],
				'b' => '\b',
				'f' => '\f',
				'n' => '\n',
				'r' => '\r',
				't' => '\t',
				_ => 0,
			};
			return value == 0 ? 0 : 2;
		}

		if (text.Length > 2 && text[2] == '{')
		{
			var at = 3;
			while (at < text.Length && Hex(text[at]) is >= 0 and var digit)
			{
				value = (value * 16) + digit;
				if (value > 0x10FFFF)
				{
					return 0;
				}

				at++;
			}

			return at > 3 && at < text.Length && text[at] == '}' && value is < 0xD800 or > 0xDFFF ? at + 1 : 0;
		}

		value = Hex4(text, 2);
		if (value is < 0xD800 or > 0xDFFF)
		{
			return value < 0 ? 0 : 6;
		}

		if (value > 0xDBFF || text.Length < 12 || text[6] != '\\' || text[7] != 'u' || Hex4(text, 8) is not (>= 0xDC00 and <= 0xDFFF and var trailing))
		{
			return 0;
		}

		value = ((value - 0xD800) * 0x400) + (trailing - 0xDC00) + 0x10000;
		return 12;
	}

	/// <summary>The value of a string from the text between its quotes, whose escape sequences the lexer has checked.</summary>
	public static string Value(ReadOnlySpan<char> text)
	{
		if (!text.Contains('\\'))
		{
			return text.ToString();
		}

		var value = new StringBuilder(text.Length);
		var at = 0;
		while (at < text.Length)
		{
			if (text[at] != '\\')
			{
				value.Append(text[at]);
				at++;
				continue;
			}

			at += EscapeLength(text[at..], out var character);
			if (character > 0xFFFF)
			{
				value.Append((char)(0xD800 + ((character - 0x10000) >> 10)));
				character = 0xDC00 + ((character - 0x10000) & 0x3FF);
			}

			value.Append((char)character);
		}

		return value.ToString();
	}

	/// <summary>
	/// The value of a block string from the text between its quotes, as the specification's <c>BlockStringValue</c> gives
	/// it: without the indent that every line but the first has, and without the blank lines at its start and its end.
	/// </summary>
	public static string BlockValue(ReadOnlySpan<char> text)
	{
		var common = int.MaxValue;
		var (first, last) = (-1, -1);
		var line = 0;
		for (var at = 0; at >= 0; line++)
		{
			var content = NextLine(text, ref at);
			var indent = Indent(content);
			if (indent == content.Length)
			{
				continue;
			}

			first = first < 0 ? line : first;
			last = line;
			if (line > 0)
			{
				common = Math.Min(common, indent);
			}
		}

		var value = new StringBuilder(text.Length);
		line = 0;
		for (var at = 0; at >= 0 && line <= last; line++)
		{
			var content = NextLine(text, ref at);
			if (line < first)
			{
				continue;
			}

			if (line > first)
			{
				value.Append('\n');
			}

			value.Append(line == 0 ? content : content[Math.Min(common, content.Length)..]);
		}

		return value.ToString().Replace("\\\"\"\"", "\"\"\"", StringComparison.Ordinal);
	}

	/// <summary>Appends <paramref name="value"/> as a string of one line in quotes.</summary>
	public static void AppendQuoted(StringBuilder output, string value)
	{
		output.Append('"');
		foreach (var c in value)
		{
			switch (c)
			{
				case '"' or '\\':
					output.Append('\\').Append(c);
					break;
				case '\n':
					output.Append("\\n");
					break;
				case '\t':
					output.Append("\\t");
					break;
				case < ' ':
					output.Append("\\u").Append(((int)c).ToString("X4", CultureInfo.InvariantCulture));
					break;
				default:
					output.Append(c);
					break;
			}
		}

		output.Append('"');
	}

	/// <summary>The offset of the first surrogate that is not half of a pair, which no GraphQL source holds, or -1.</summary>
	public static int UnpairedSurrogate(ReadOnlySpan<char> text)
	{
		for (var at = 0; at < text.Length; at++)
		{
			if (!char.IsSurrogate(text[at]))
			{
				continue;
			}

			if (!char.IsHighSurrogate(text[at]) || at + 1 == text.Length || !char.IsLowSurrogate(text[at + 1]))
			{
				return at;
			}

			at++;
		}

		return -1;
	}

	/// <summary>The line at <paramref name="at"/>, which then is the offset of the next one, or -1 after the last.</summary>
	private static ReadOnlySpan<char> NextLine(ReadOnlySpan<char> text, ref int at)
	{
		var rest = text[at..];
		var length = rest.IndexOfAny('\r', '\n');
		if (length < 0)
		{
			at = -1;
			return rest;
		}

		at += length + (rest[length] == '\r' && length + 1 < rest.Length && rest[length + 1] == '\n' ? 2 : 1);
		return rest[..length];
	}

	private static int Indent(ReadOnlySpan<char> line)
	{
		var indent = line.IndexOfAnyExcept(' ', '\t');
		return indent < 0 ? line.Length : indent;
	}

	private static int Hex4(ReadOnlySpan<char> text, int at)
	{
		if (text.Length < at + 4)
		{
			return -1;
		}

		var value = 0;
		for (var i = at; i < at + 4; i++)
		{
			var digit = Hex(text[i]);
			if (digit < 0)
			{
				return -1;
			}

			value = (value * 16) + digit;
		}

		return value;
	}

	private static int Hex(char c) => c switch
	{
		>= '0' and <= '9' => c - '0',
		>= 'a' and <= 'f' => c - 'a' + 10,
		>= 'A' and <= 'F' => c - 'A' + 10,
		_ => -1,
	};
}
