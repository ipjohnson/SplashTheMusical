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
	/// directives, strings, numbers, and the keywords, operators and punctuation of <paramref name="table"/>.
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

			if (c == '"')
			{
				var close = StringEnd(at, end, false);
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

			if (IsWordChar(c))
			{
				var wordEnd = WordEnd(at, end);
				if (IsDigits(at, wordEnd))
				{
					Add(SourceKind.Number, at, wordEnd);
				}
				else if (IsOneOf(at, wordEnd, table.Keywords))
				{
					Add(SourceKind.Keyword, at, wordEnd);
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
