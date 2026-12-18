namespace SplashTheMusical.Parsing;

/// <summary>
/// The terminals of <c>packages/parser/src/language/common/common.langium</c> at mermaid 12.3.0, as matchers that
/// return the length of the match at the start of a span or 0, and the conversions of <c>CommonValueConverter</c> and
/// langium's <c>DefaultValueConverter</c>, which write the value to a pooled list so a parser allocates only the string
/// it stores.
/// </summary>
internal static class CommonTerminals
{
	/// <summary><c>accDescr(?:[\t ]*:([^\n\r]*?(?=%%)|[^\n\r]*)|\s*{([^}]*)})</c>, after the leading space.</summary>
	public static int AccDescr(ReadOnlySpan<char> text)
	{
		const string Name = "accDescr";
		if (!text.StartsWith(Name))
		{
			return 0;
		}

		var at = Name.Length;
		while (at < text.Length && text[at] is ' ' or '\t')
		{
			at++;
		}

		if (at < text.Length && text[at] == ':')
		{
			return at + 1 + LineLength(text[(at + 1)..]);
		}

		at = Name.Length;
		while (at < text.Length && PreambleParser.IsSpace(text[at]))
		{
			at++;
		}

		if (at == text.Length || text[at] != '{')
		{
			return 0;
		}

		var close = text[at..].IndexOf('}');
		return close < 0 ? 0 : at + close + 1;
	}

	/// <summary><c>accTitle[\t ]*:(?:[^\n\r]*?(?=%%)|[^\n\r]*)</c>, after the leading space.</summary>
	public static int AccTitle(ReadOnlySpan<char> text)
	{
		const string Name = "accTitle";
		if (!text.StartsWith(Name))
		{
			return 0;
		}

		var at = Name.Length;
		while (at < text.Length && text[at] is ' ' or '\t')
		{
			at++;
		}

		return at < text.Length && text[at] == ':' ? at + 1 + LineLength(text[(at + 1)..]) : 0;
	}

	/// <summary><c>title(?:[\t ][^\n\r]*?(?=%%)|[\t ][^\n\r]*|)</c>, after the leading space.</summary>
	public static int Title(ReadOnlySpan<char> text)
	{
		const string Name = "title";
		if (!text.StartsWith(Name))
		{
			return 0;
		}

		return Name.Length + (text.Length > Name.Length && text[Name.Length] is ' ' or '\t' ? LineLength(text[Name.Length..]) : 0);
	}

	/// <summary>
	/// <c>STRING</c>: <c>"([^"\\]|\\.)*"|'([^'\\]|\\.)*'</c>. JavaScript's <c>.</c> matches no line terminator, so a
	/// <c>\</c> before one ends the match.
	/// </summary>
	public static int String(ReadOnlySpan<char> text)
	{
		if (text.IsEmpty || text[0] is not ('"' or '\''))
		{
			return 0;
		}

		var quote = text[0];
		for (var at = 1; at < text.Length; at++)
		{
			var c = text[at];
			if (c == quote)
			{
				return at + 1;
			}

			if (c == '\\')
			{
				if (at + 1 == text.Length || IsLineTerminator(text[at + 1]))
				{
					return 0;
				}

				at++;
			}
		}

		return 0;
	}

	/// <summary>The hidden terminals after <c>WHITESPACE</c>: <c>YAML</c>, <c>DIRECTIVE</c> and <c>SINGLE_LINE_COMMENT</c>.</summary>
	public static int Hidden(ReadOnlySpan<char> text)
	{
		int length;
		if (text.StartsWith("---") && (length = Yaml(text)) > 0)
		{
			return length;
		}

		if (!text.StartsWith("%%"))
		{
			return 0;
		}

		length = DirectiveReader.MatchLength(text);
		if (length > 0)
		{
			return length;
		}

		var lineEnd = text.IndexOfAny('\r', '\n');
		return lineEnd < 0 ? text.Length : lineEnd;
	}

	/// <summary><c>CommonValueConverter</c> of a <c>title</c> token: the text after <c>title</c>, as <see cref="LineValue"/>.</summary>
	public static void TitleValue(ReadOnlySpan<char> token, ref PooledList<char> output) =>
		LineValue(token[(token.IndexOf("title") + "title".Length)..], ref output);

	/// <summary><c>CommonValueConverter</c> of an <c>accTitle</c> token: the text after the colon, as <see cref="LineValue"/>.</summary>
	public static void AccTitleValue(ReadOnlySpan<char> token, ref PooledList<char> output) =>
		LineValue(token[(token.IndexOf(':') + 1)..], ref output);

	/// <summary>
	/// <c>CommonValueConverter</c> of a one-line value: trimmed, with each run of two or more spaces and tabs folded to
	/// one space.
	/// </summary>
	private static void LineValue(ReadOnlySpan<char> value, ref PooledList<char> output) => Fold(Trim(value), ref output);

	/// <summary>
	/// <c>CommonValueConverter</c> of an <c>accDescr</c> token: a one-line value as <see cref="LineValue"/>, and a
	/// <c>{ }</c> block with each line trimmed, its runs of spaces and tabs folded and its blank lines dropped.
	/// </summary>
	public static void AccDescrValue(ReadOnlySpan<char> token, ref PooledList<char> output)
	{
		var open = token.IndexOf('{');
		var colon = token.IndexOf(':');
		if (colon >= 0 && (open < 0 || colon < open))
		{
			LineValue(token[(colon + 1)..], ref output);
			return;
		}

		var block = token[(open + 1)..^1];
		var first = true;
		while (true)
		{
			var lineEnd = block.IndexOfAny('\r', '\n');
			var line = Trim(lineEnd < 0 ? block : block[..lineEnd]);
			if (!line.IsEmpty)
			{
				if (!first)
				{
					output.Add('\n');
				}

				Fold(line, ref output);
				first = false;
			}

			if (lineEnd < 0)
			{
				return;
			}

			block = block[(lineEnd + 1)..];
		}
	}

	/// <summary>
	/// langium's <c>convertString</c>: the text between the quotes, with <c>\b</c>, <c>\f</c>, <c>\n</c>, <c>\r</c>,
	/// <c>\t</c>, <c>\v</c> and <c>\0</c> read as their characters and any other escaped character as itself.
	/// </summary>
	public static void StringValue(ReadOnlySpan<char> token, ref PooledList<char> output)
	{
		var inner = token[1..^1];
		for (var at = 0; at < inner.Length; at++)
		{
			var c = inner[at];
			if (c != '\\')
			{
				output.Add(c);
				continue;
			}

			at++;
			var escaped = inner[at];
			output.Add(escaped switch
			{
				'b' => '\b',
				'f' => '\f',
				'n' => '\n',
				'r' => '\r',
				't' => '\t',
				'v' => '\v',
				'0' => '\0',
				_ => escaped,
			});
		}
	}

	/// <summary>JavaScript's <c>trim</c>.</summary>
	private static ReadOnlySpan<char> Trim(ReadOnlySpan<char> text)
	{
		var start = 0;
		var end = text.Length;
		while (start < end && PreambleParser.IsSpace(text[start]))
		{
			start++;
		}

		while (end > start && PreambleParser.IsSpace(text[end - 1]))
		{
			end--;
		}

		return text[start..end];
	}

	/// <summary><c>/[\t ]{2,}/gm</c> replaced by one space.</summary>
	private static void Fold(ReadOnlySpan<char> text, ref PooledList<char> output)
	{
		for (var i = 0; i < text.Length; i++)
		{
			if (text[i] is ' ' or '\t' && i + 1 < text.Length && text[i + 1] is ' ' or '\t')
			{
				while (i + 1 < text.Length && text[i + 1] is ' ' or '\t')
				{
					i++;
				}

				output.Add(' ');
				continue;
			}

			output.Add(text[i]);
		}
	}

	/// <summary><c>[^\n\r]*?(?=%%)|[^\n\r]*</c>: the rest of the line, up to a <c>%%</c> on it.</summary>
	private static int LineLength(ReadOnlySpan<char> text)
	{
		var lineEnd = text.IndexOfAny('\r', '\n');
		var line = lineEnd < 0 ? text : text[..lineEnd];
		var comment = line.IndexOf("%%");
		return comment < 0 ? line.Length : comment;
	}

	private static bool IsLineTerminator(char c) => c is '\n' or '\r' or (char)0x2028 or (char)0x2029;

	/// <summary>
	/// <c>---[\t ]*\r?\n(?:[\S\s]*?\r?\n)?---(?:\r?\n|(?!\S))</c>. The optional body is greedy, so every close after a
	/// body line is tried before the close right after the opening line.
	/// </summary>
	internal static int Yaml(ReadOnlySpan<char> text)
	{
		var at = 3;
		while (at < text.Length && text[at] is ' ' or '\t')
		{
			at++;
		}

		if (text[at..].StartsWith("\r\n"))
		{
			at += 2;
		}
		else if (at < text.Length && text[at] == '\n')
		{
			at++;
		}
		else
		{
			return 0;
		}

		for (var close = at + 1; close + 3 <= text.Length; close++)
		{
			if (text[close - 1] == '\n' && YamlClose(text, close) is var end and > 0)
			{
				return end;
			}
		}

		return YamlClose(text, at);
	}

	/// <summary><c>---(?:\r?\n|(?!\S))</c> at <paramref name="close"/>: the end of the match, or 0.</summary>
	private static int YamlClose(ReadOnlySpan<char> text, int close)
	{
		if (!text[close..].StartsWith("---"))
		{
			return 0;
		}

		var end = close + 3;
		if (text[end..].StartsWith("\r\n"))
		{
			return end + 2;
		}

		if (end == text.Length || PreambleParser.IsSpace(text[end]))
		{
			return end < text.Length && text[end] == '\n' ? end + 1 : end;
		}

		return 0;
	}
}
