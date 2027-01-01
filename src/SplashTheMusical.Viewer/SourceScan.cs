namespace SplashTheMusical.Viewer;

/// <summary>
/// One run of <see cref="SourceClassifier.Classify"/> over a source: the spans found so far, and the lexing each body
/// shares. Every reader walks offsets of the source forward, and <see cref="Add"/> keeps the spans in order and apart.
/// </summary>
internal sealed partial class SourceScan
{
	private readonly string _text;
	private readonly List<SourceSpan> _spans = [];
	private int _end;

	public SourceScan(string text) => _text = text;

	public IReadOnlyList<SourceSpan> Spans => _spans;

	public int Length => _text.Length;

	/// <summary>Adds a span from <paramref name="start"/> to <paramref name="end"/>. A part before the last span's end is cut off, so no two spans overlap.</summary>
	public void Add(SourceKind kind, int start, int end)
	{
		if (start < _end)
		{
			start = _end;
		}

		if (end > _text.Length)
		{
			end = _text.Length;
		}

		if (end <= start)
		{
			return;
		}

		_spans.Add(new SourceSpan(kind, start, end - start));
		_end = end;
	}

	public char At(int at) => at >= 0 && at < _text.Length ? _text[at] : '\0';

	/// <summary>A space inside a line. A line ends at <c>\n</c>, so <c>\r</c> before it is a space.</summary>
	public static bool IsSpace(char c) => c is ' ' or '\t' or '\r' or '\f' or '\v';

	public static bool IsWordChar(char c) => char.IsAsciiLetterOrDigit(c) || c == '_' || c >= '\u0080';

	/// <summary>A character of a CSS identifier or a property name.</summary>
	public static bool IsNameChar(char c) => IsWordChar(c) || c == '-';

	public static bool Contains(string set, char c)
	{
		for (var i = 0; i < set.Length; i++)
		{
			if (set[i] == c)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>Whether the source holds <paramref name="word"/> at <paramref name="at"/>.</summary>
	public bool Matches(int at, string word)
	{
		if (at < 0 || at + word.Length > _text.Length)
		{
			return false;
		}

		for (var i = 0; i < word.Length; i++)
		{
			if (_text[at + i] != word[i])
			{
				return false;
			}
		}

		return true;
	}

	/// <summary>Whether the <paramref name="length"/> characters of <paramref name="text"/> at <paramref name="start"/> are one of <paramref name="words"/>.</summary>
	public static bool IsAny(string text, int start, int length, string[] words)
	{
		foreach (var word in words)
		{
			if (word.Length != length)
			{
				continue;
			}

			var same = true;
			for (var i = 0; i < length && same; i++)
			{
				same = text[start + i] == word[i];
			}

			if (same)
			{
				return true;
			}
		}

		return false;
	}

	public bool IsOneOf(int start, int end, string[] words) => IsAny(_text, start, end - start, words);

	/// <summary>The offset of the <c>\n</c> that ends the line at <paramref name="at"/>, or the source's length.</summary>
	public int LineEnd(int at)
	{
		while (at < _text.Length && _text[at] != '\n')
		{
			at++;
		}

		return at;
	}

	/// <summary>The offset of the first character from <paramref name="at"/> that is not a space inside the line, at most <paramref name="end"/>.</summary>
	public int SkipSpaces(int at, int end)
	{
		while (at < end && IsSpace(_text[at]))
		{
			at++;
		}

		return at;
	}

	/// <summary><paramref name="end"/> moved back over the spaces before it, to no less than <paramref name="start"/>.</summary>
	public int TrimEnd(int start, int end)
	{
		while (end > start && IsSpace(_text[end - 1]))
		{
			end--;
		}

		return end;
	}

	/// <summary>Adds a span of <paramref name="kind"/> over the part from <paramref name="start"/> to <paramref name="end"/> without its spaces at either end.</summary>
	public void AddTrimmed(SourceKind kind, int start, int end)
	{
		start = SkipSpaces(start, end);
		Add(kind, start, TrimEnd(start, end));
	}

	/// <summary>The offset after the word at <paramref name="at"/>. A <c>-</c> between two word characters, and a <c>.</c> between two digits, are part of it.</summary>
	public int WordEnd(int at, int end)
	{
		while (at < end)
		{
			var c = _text[at];
			if (IsWordChar(c)
				|| (c == '-' && at + 1 < end && IsWordChar(_text[at + 1]) && at > 0 && IsWordChar(_text[at - 1]))
				|| (c == '.' && at + 1 < end && char.IsAsciiDigit(_text[at + 1]) && at > 0 && char.IsAsciiDigit(_text[at - 1])))
			{
				at++;
			}
			else
			{
				break;
			}
		}

		return at;
	}

	/// <summary>The offset after the CSS identifier or name at <paramref name="at"/>.</summary>
	public int NameEnd(int at, int end)
	{
		while (at < end && IsNameChar(_text[at]))
		{
			at++;
		}

		return at;
	}

	/// <summary>Whether the part is digits with at most one <c>.</c> among them.</summary>
	public bool IsDigits(int start, int end)
	{
		var dot = false;
		for (var i = start; i < end; i++)
		{
			var c = _text[i];
			if (c == '.' && !dot && i > start && i + 1 < end)
			{
				dot = true;
			}
			else if (!char.IsAsciiDigit(c))
			{
				return false;
			}
		}

		return end > start;
	}

	/// <summary>Whether the part is a number with an optional sign and an optional unit, such as <c>-3</c>, <c>1.5rem</c> or <c>50%</c>.</summary>
	public bool IsNumeric(int start, int end)
	{
		var at = start;
		if (at < end && _text[at] is '-' or '+')
		{
			at++;
		}

		var digits = 0;
		while (at < end && char.IsAsciiDigit(_text[at]))
		{
			at++;
			digits++;
		}

		if (at < end && _text[at] == '.')
		{
			at++;
			while (at < end && char.IsAsciiDigit(_text[at]))
			{
				at++;
				digits++;
			}
		}

		if (digits == 0)
		{
			return false;
		}

		while (at < end && (char.IsAsciiLetter(_text[at]) || _text[at] == '%'))
		{
			at++;
		}

		return at == end;
	}

	/// <summary>
	/// The offset after the string whose opening quote is at <paramref name="at"/>: after its closing quote, which may be
	/// on a later line, or at the end of its line when no closing quote comes before <paramref name="limit"/>. With
	/// <paramref name="escapes"/>, as in YAML, <c>\</c> escapes a character of a double-quoted string and <c>''</c> is a
	/// quote inside a single-quoted one.
	/// </summary>
	public int StringEnd(int at, int limit, bool escapes)
	{
		var quote = _text[at];
		for (var i = at + 1; i < limit; i++)
		{
			var c = _text[i];
			if (escapes && quote == '"' && c == '\\')
			{
				i++;
			}
			else if (c == quote)
			{
				if (escapes && quote == '\'' && i + 1 < limit && _text[i + 1] == '\'')
				{
					i++;
				}
				else
				{
					return i + 1;
				}
			}
		}

		return Math.Min(TrimEnd(at, LineEnd(at)), limit);
	}

	/// <summary>
	/// Adds the directive or the comment that starts with <c>%%</c> at <paramref name="at"/> and gives the offset after
	/// it. A directive runs to its <c>}%%</c>, on any line, or to the end of its line without one. A comment runs to the
	/// end of its line.
	/// </summary>
	public int Percent(int at)
	{
		var lineEnd = LineEnd(at);
		if (At(at + 2) == '{')
		{
			for (var i = at + 3; i + 2 < _text.Length; i++)
			{
				if (_text[i] == '}' && _text[i + 1] == '%' && _text[i + 2] == '%')
				{
					Add(SourceKind.Directive, at, i + 3);
					return i + 3;
				}
			}

			Add(SourceKind.Directive, at, TrimEnd(at, lineEnd));
			return lineEnd;
		}

		Add(SourceKind.Comment, at, TrimEnd(at, lineEnd));
		return lineEnd;
	}

	public bool IsPercent(int at) => At(at) == '%' && At(at + 1) == '%';

	/// <summary>
	/// The body of a type without a reader of its own, from <paramref name="at"/> to <paramref name="end"/>: comments,
	/// directives, strings, numbers, and the keywords, operators and punctuation of <paramref name="table"/>. After a
	/// keyword of <see cref="SourceTable.TextKeywords"/>, and after a <c>:</c> where <see cref="SourceTable.ColonText"/>
	/// holds, the rest of the line is text and strings.
	/// </summary>
	public void Lines(int at, int end, SourceTable table)
	{
		while (at < end)
		{
			var c = _text[at];
			if (c == '\n' || IsSpace(c))
			{
				at++;
				continue;
			}

			if (IsPercent(at))
			{
				at = Percent(at);
				continue;
			}

			var comment = BlockEnd(at, end, table.BlockComments);
			if (comment > at)
			{
				Add(SourceKind.Comment, at, comment);
				at = comment;
				continue;
			}

			if (OperatorLength(at, table.LineComments) > 0)
			{
				var lineEnd = Math.Min(LineEnd(at), end);
				Add(SourceKind.Comment, at, TrimEnd(at, lineEnd));
				at = lineEnd;
				continue;
			}

			if (Contains(table.Quotes, c))
			{
				var block = BlockEnd(at, end, table.BlockStrings);
				var close = block > at ? block : StringEnd(at, end, false);
				Add(SourceKind.String, at, close);
				at = close;
				continue;
			}

			var op = OperatorLength(at, table.Operators);
			if (op > 0)
			{
				Add(SourceKind.Operator, at, at + op);
				at += op;
				continue;
			}

			if (c == ':' && table.ColonText)
			{
				Add(SourceKind.Punctuation, at, at + 1);
				at = Label(at + 1, Math.Min(LineEnd(at), end), "\n", "");
				continue;
			}

			var number = NumberEnd(at, end);
			if (number > at)
			{
				Add(SourceKind.Number, at, number);
				at = number;
				continue;
			}

			if (IsWordChar(c))
			{
				var wordEnd = WordEnd(at, end);
				if (IsKeyword(at, wordEnd, table.Keywords, table.IgnoreCase))
				{
					Add(SourceKind.Keyword, at, wordEnd);
					if (IsKeyword(at, wordEnd, table.TextKeywords, table.IgnoreCase))
					{
						at = TextRest(wordEnd, end);
						continue;
					}
				}
				else if (table.WordsAreIds)
				{
					Add(SourceKind.Id, at, wordEnd);
				}

				at = wordEnd;
				continue;
			}

			if (Contains(table.Punctuation, c))
			{
				Add(SourceKind.Punctuation, at, at + 1);
			}

			at++;
		}
	}

	/// <summary>
	/// The offset after the block comment or string that opens at <paramref name="at"/> with an opener of
	/// <paramref name="pairs"/>, which hold each opener before its closer: after its closer, which may be on a later line,
	/// or <paramref name="end"/> without one. Gives <paramref name="at"/> when none opens there.
	/// </summary>
	private int BlockEnd(int at, int end, string[] pairs)
	{
		for (var i = 0; i + 1 < pairs.Length; i += 2)
		{
			if (!Matches(at, pairs[i]))
			{
				continue;
			}

			for (var p = at + pairs[i].Length; p < end; p++)
			{
				if (Matches(p, pairs[i + 1]))
				{
					return Math.Min(p + pairs[i + 1].Length, end);
				}
			}

			return end;
		}

		return at;
	}

	/// <summary>
	/// The offset after the digits at <paramref name="at"/>, with a <c>.</c> between two of them, when no word character
	/// follows them, as in <c>0-15</c> or <c>2024-01-01</c>. Gives <paramref name="at"/> when no such number starts there.
	/// </summary>
	private int NumberEnd(int at, int end)
	{
		var p = at;
		while (p < end && (char.IsAsciiDigit(_text[p]) || (_text[p] == '.' && p > at && p + 1 < end && char.IsAsciiDigit(_text[p + 1]))))
		{
			p++;
		}

		return p > at && (p >= end || !IsWordChar(_text[p])) ? p : at;
	}

	/// <summary>Whether the part is one of <paramref name="words"/>, with ASCII letters of any case when <paramref name="ignoreCase"/> holds.</summary>
	private bool IsKeyword(int start, int end, string[] words, bool ignoreCase) =>
		ignoreCase ? IsAnyIgnoreCase(_text, start, end - start, words) : IsOneOf(start, end, words);

	/// <summary>Whether the <paramref name="length"/> characters of <paramref name="text"/> at <paramref name="start"/> are one of <paramref name="words"/>, with ASCII letters of any case.</summary>
	public static bool IsAnyIgnoreCase(string text, int start, int length, string[] words)
	{
		foreach (var word in words)
		{
			if (word.Length != length)
			{
				continue;
			}

			var same = true;
			for (var i = 0; i < length && same; i++)
			{
				same = Lower(text[start + i]) == Lower(word[i]);
			}

			if (same)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>Whether <paramref name="text"/> holds <paramref name="word"/> at <paramref name="start"/>, with ASCII letters of any case when <paramref name="ignoreCase"/> holds.</summary>
	public static bool StartsWith(string text, int start, string word, bool ignoreCase)
	{
		if (start + word.Length > text.Length)
		{
			return false;
		}

		for (var i = 0; i < word.Length; i++)
		{
			if (ignoreCase ? Lower(text[start + i]) != Lower(word[i]) : text[start + i] != word[i])
			{
				return false;
			}
		}

		return true;
	}

	private static char Lower(char c) => char.IsAsciiLetterUpper(c) ? (char)(c + 32) : c;

	/// <summary>
	/// The rest of the line after a keyword whose argument is text, such as <c>title</c>: a <c>:</c> before it is
	/// punctuation, and <c>accTitle</c> and <c>accDescr</c> read as in a flowchart, with a <c>{ }</c> block over lines.
	/// </summary>
	private int TextRest(int at, int end)
	{
		var lineEnd = Math.Min(LineEnd(at), end);
		var p = SkipSpaces(at, lineEnd);
		if (At(p) == '{' && Matches(at - 8, "accDescr"))
		{
			return Accessibility(at);
		}

		if (At(p) == ':')
		{
			Add(SourceKind.Punctuation, p, p + 1);
			p++;
		}

		return Label(p, lineEnd, "\n", "");
	}

	private int OperatorLength(int at, string[] operators)
	{
		foreach (var op in operators)
		{
			if (Matches(at, op))
			{
				return op.Length;
			}
		}

		return 0;
	}

	/// <summary>
	/// Style declarations from <paramref name="at"/> to <paramref name="end"/>, as in a CSS rule, a mockup's
	/// <c>style</c> or a flowchart's <c>style</c> and <c>classDef</c>: each name before a <c>:</c> is
	/// <see cref="SourceKind.Property"/> and each part of its value a number, a string or text. It stops at a <c>}</c>
	/// and gives its offset. With <paramref name="commaSeparates"/>, as in a flowchart, a <c>,</c> ends a declaration.
	/// </summary>
	public int Declarations(int at, int end, bool commaSeparates)
	{
		var inValue = false;
		while (at < end)
		{
			var c = _text[at];
			if (c == '\n' || IsSpace(c))
			{
				at++;
				continue;
			}

			if (c == '}')
			{
				return at;
			}

			if (c == ';' || (c == ',' && commaSeparates))
			{
				Add(SourceKind.Punctuation, at, at + 1);
				inValue = false;
				at++;
				continue;
			}

			if (c == '/' && At(at + 1) == '*')
			{
				at = CssComment(at, end);
				continue;
			}

			if (c is '"' or '\'')
			{
				var close = StringEnd(at, end, true);
				Add(SourceKind.String, at, close);
				at = close;
				continue;
			}

			if (!inValue)
			{
				var nameEnd = NameEnd(at, end);
				var colon = SkipSpaces(nameEnd, end);
				if (nameEnd > at && At(colon) == ':')
				{
					Add(SourceKind.Property, at, nameEnd);
					Add(SourceKind.Punctuation, colon, colon + 1);
					inValue = true;
					at = colon + 1;
					continue;
				}
			}

			if (c is '(' or ')' or ',' or '/' or ':')
			{
				Add(SourceKind.Punctuation, at, at + 1);
				at++;
				continue;
			}

			var runEnd = at + 1;
			while (runEnd < end && !IsSpace(_text[runEnd]) && !Contains("\n;}(),/\"'", _text[runEnd]))
			{
				runEnd++;
			}

			Add(c == '!' ? SourceKind.Keyword : IsNumeric(at, runEnd) ? SourceKind.Number : SourceKind.Text, at, runEnd);
			at = runEnd;
		}

		return at;
	}

	/// <summary>Adds the CSS comment at <paramref name="at"/>, which may run over several lines, and gives the offset after its <c>*/</c> or <paramref name="end"/>.</summary>
	public int CssComment(int at, int end)
	{
		var close = end;
		for (var i = at + 2; i + 1 < end; i++)
		{
			if (_text[i] == '*' && _text[i + 1] == '/')
			{
				close = i + 2;
				break;
			}
		}

		Add(SourceKind.Comment, at, close);
		return close;
	}
}
