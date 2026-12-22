namespace SplashTheMusical.Viewer;

/// <summary>
/// The body of a flowchart, after the rules of <c>FlowchartLexer</c>: a statement's keyword and what follows it, the
/// arrows of <c>Link</c>, <c>StartLink</c> and <c>InvisibleLink</c> with their edge text, the shapes' brackets and
/// labels, <c>|labels|</c>, <c>:::class</c>, edge ids, <c>@{ }</c> shape blocks, and ids.
/// </summary>
internal sealed partial class SourceScan
{
	// Longest first. Each opener's closer is at the same place in ShapeClosers.
	private static readonly string[] ShapeOpeners = BuildShapeOpeners();

	private static readonly string[] ShapeClosers = BuildShapeClosers();

	private static string[] BuildShapeOpeners() => ["(((", "((", "([", "[[", "[(", "[/", "[\\", "{{", "(-", "(", "[", "{", ">"];

	private static string[] BuildShapeClosers() => [")))", "))", "])", "]]", ")]", "/]", "\\]", "}}", "-)", ")", "]", "}", "]"];

	public void Flowchart(int at, SourceTable table)
	{
		var end = _text.Length;
		var statement = true;
		while (at < end)
		{
			var c = _text[at];
			if (c == '\n')
			{
				statement = true;
				at++;
				continue;
			}

			if (IsSpace(c))
			{
				at++;
				continue;
			}

			if (IsPercent(at))
			{
				at = Percent(at);
				continue;
			}

			if (c == ';')
			{
				Add(SourceKind.Punctuation, at, at + 1);
				statement = true;
				at++;
				continue;
			}

			var first = statement;
			statement = false;
			if (c == '"')
			{
				var close = StringEnd(at, end, false);
				Add(SourceKind.String, at, close);
				at = close;
				continue;
			}

			if (Matches(at, "@{"))
			{
				Add(SourceKind.Operator, at, at + 2);
				at = ShapeBlock(at + 2, end);
				continue;
			}

			if (Matches(at, ":::"))
			{
				Add(SourceKind.Operator, at, at + 3);
				var nameEnd = NameEnd(at + 3, end);
				Add(SourceKind.ClassName, at + 3, nameEnd);
				at = nameEnd;
				continue;
			}

			var link = FlowLink(at);
			if (link > 0)
			{
				Add(SourceKind.Operator, at, at + link);
				at += link;
				continue;
			}

			link = FlowStartLink(at, out var line);
			if (link > 0)
			{
				Add(SourceKind.Operator, at, at + link);
				at = EdgeText(at + link, line);
				continue;
			}

			if (c == '|')
			{
				at = PipeLabel(at);
				continue;
			}

			if (c == '&')
			{
				Add(SourceKind.Operator, at, at + 1);
				at++;
				continue;
			}

			if (c == ',')
			{
				Add(SourceKind.Punctuation, at, at + 1);
				at++;
				continue;
			}

			var shape = ShapeOpener(at);
			if (shape >= 0)
			{
				at = ShapeLabel(at, shape);
				continue;
			}

			if (IsWordChar(c))
			{
				var wordEnd = WordEnd(at, end);
				var after = first ? FlowStatement(at, wordEnd, table) : -1;
				if (after >= 0)
				{
					at = after;
					continue;
				}

				if (At(wordEnd) == '@' && wordEnd + 1 < end && _text[wordEnd + 1] is not '{' and not '"')
				{
					Add(SourceKind.Id, at, wordEnd);
					Add(SourceKind.Operator, wordEnd, wordEnd + 1);
					at = wordEnd + 1;
					continue;
				}

				Add(IsDigits(at, wordEnd) ? SourceKind.Number : IsOneOf(at, wordEnd, table.Keywords) ? SourceKind.Keyword : SourceKind.Id, at, wordEnd);
				at = wordEnd;
				continue;
			}

			at++;
		}
	}

	/// <summary>
	/// Reads the statement whose keyword is the word from <paramref name="at"/> to <paramref name="wordEnd"/> and gives
	/// the offset after it, or -1 when the word starts no statement with a reader of its own.
	/// </summary>
	private int FlowStatement(int at, int wordEnd, SourceTable table)
	{
		var length = wordEnd - at;
		var kind = length switch
		{
			5 when Matches(at, "style") => 1,
			8 when Matches(at, "classDef") => 2,
			9 when Matches(at, "linkStyle") => 3,
			5 when Matches(at, "class") => 4,
			5 when Matches(at, "click") => 5,
			8 when Matches(at, "subgraph") => 6,
			8 when Matches(at, "accTitle") || Matches(at, "accDescr") => 7,
			_ => 0,
		};
		if (kind == 0)
		{
			return -1;
		}

		Add(SourceKind.Keyword, at, wordEnd);
		if (kind == 7)
		{
			return Accessibility(wordEnd);
		}

		var end = StatementEnd(wordEnd);
		switch (kind)
		{
			case 1:
				Declarations(Targets(wordEnd, end, SourceKind.Id, table), end, true);
				break;
			case 2:
				Declarations(Targets(wordEnd, end, SourceKind.ClassName, table), end, true);
				break;
			case 3:
				LinkStyle(SkipSpaces(Targets(wordEnd, end, SourceKind.Number, table), end), end);
				break;
			case 4:
				Targets(Targets(wordEnd, end, SourceKind.Id, table), end, SourceKind.ClassName, table);
				break;
			default:
				StatementRest(wordEnd, end, kind == 6, table);
				break;
		}

		return end;
	}

	/// <summary>A <c>linkStyle</c> statement after its targets: <c>interpolate</c> and its curve, then the declarations.</summary>
	private void LinkStyle(int at, int end)
	{
		var curve = WordEnd(at, end);
		if (curve - at == 11 && Matches(at, "interpolate"))
		{
			Add(SourceKind.Keyword, at, curve);
			at = SkipSpaces(curve, end);
			curve = WordEnd(at, end);
			Add(SourceKind.Text, at, curve);
			at = curve;
		}

		Declarations(at, end, true);
	}

	/// <summary>The offset of the <c>;</c>, the line break or the <c>%%</c> that ends the statement at <paramref name="at"/>, outside strings.</summary>
	private int StatementEnd(int at)
	{
		while (at < _text.Length)
		{
			var c = _text[at];
			if (c is ';' or '\n' || IsPercent(at))
			{
				return at;
			}

			at = c == '"' ? StringEnd(at, LineEnd(at), false) : at + 1;
		}

		return at;
	}

	/// <summary>Adds the words from <paramref name="at"/> that a <c>,</c> joins, each of <paramref name="kind"/> or a keyword, and gives the offset after the last.</summary>
	private int Targets(int at, int end, SourceKind kind, SourceTable table)
	{
		while (true)
		{
			var p = SkipSpaces(at, end);
			var wordEnd = WordEnd(p, end);
			if (wordEnd == p)
			{
				return at;
			}

			Add(IsOneOf(p, wordEnd, table.Keywords) ? SourceKind.Keyword : kind, p, wordEnd);
			at = wordEnd;
			if (At(at) != ',')
			{
				return at;
			}

			Add(SourceKind.Punctuation, at, at + 1);
			at++;
		}
	}

	/// <summary>
	/// The rest of a <c>click</c> or a <c>subgraph</c> statement: its first word is an id, and after it strings, keywords,
	/// brackets and text. A subgraph's title may be a shape's label.
	/// </summary>
	private void StatementRest(int at, int end, bool subgraph, SourceTable table)
	{
		at = SkipSpaces(at, end);
		var idEnd = WordEnd(at, end);
		Add(SourceKind.Id, at, idEnd);
		at = idEnd;
		while (at < end)
		{
			var c = _text[at];
			if (IsSpace(c))
			{
				at++;
				continue;
			}

			if (c == '"')
			{
				var close = StringEnd(at, end, false);
				Add(SourceKind.String, at, close);
				at = close;
				continue;
			}

			var shape = subgraph ? ShapeOpener(at) : -1;
			if (shape >= 0)
			{
				at = ShapeLabel(at, shape);
				continue;
			}

			if (c is '(' or ')' or ',')
			{
				Add(SourceKind.Punctuation, at, at + 1);
				at++;
				continue;
			}

			var wordEnd = WordEnd(at, end);
			if (wordEnd == at)
			{
				at++;
				continue;
			}

			Add(IsOneOf(at, wordEnd, table.Keywords) ? SourceKind.Keyword : SourceKind.Text, at, wordEnd);
			at = wordEnd;
		}
	}

	/// <summary><c>accTitle: text</c>, <c>accDescr: text</c> and <c>accDescr { text }</c> after the keyword, which may run over several lines.</summary>
	private int Accessibility(int at)
	{
		var lineEnd = LineEnd(at);
		var p = SkipSpaces(at, lineEnd);
		if (At(p) == ':')
		{
			Add(SourceKind.Punctuation, p, p + 1);
			AddTrimmed(SourceKind.Text, p + 1, lineEnd);
			return lineEnd;
		}

		if (At(p) != '{')
		{
			return p;
		}

		Add(SourceKind.Punctuation, p, p + 1);
		var line = p + 1;
		while (line < _text.Length)
		{
			lineEnd = LineEnd(line);
			for (var i = line; i < lineEnd; i++)
			{
				if (_text[i] == '}')
				{
					AddTrimmed(SourceKind.Text, line, i);
					Add(SourceKind.Punctuation, i, i + 1);
					return i + 1;
				}
			}

			AddTrimmed(SourceKind.Text, line, lineEnd);
			line = lineEnd + 1;
		}

		return _text.Length;
	}

	/// <summary>The length of the arrow of <c>Link</c> for <c>-</c>, <c>=</c> and <c>.</c>, or of <c>InvisibleLink</c>, at <paramref name="at"/>, without the spaces after it, or 0.</summary>
	private int FlowLink(int at)
	{
		var length = PrefixedLink(at, '-');
		if (length == 0)
		{
			length = PrefixedLink(at, '=');
		}

		if (length == 0)
		{
			length = PrefixedLink(at, '.');
		}

		if (length == 0)
		{
			var tildes = at;
			while (At(tildes) == '~')
			{
				tildes++;
			}

			length = tildes - at >= 3 ? tildes - at : 0;
		}

		return length;
	}

	/// <summary><c>[xo&lt;]?</c> and the link body of <paramref name="line"/>.</summary>
	private int PrefixedLink(int at, char line)
	{
		if (At(at) is 'x' or 'o' or '<')
		{
			var length = LinkBody(at + 1, line);
			if (length > 0)
			{
				return length + 1;
			}
		}

		return LinkBody(at, line);
	}

	/// <summary><c>\-\-+[-xo&gt;]</c>, <c>\=\=+[=xo&gt;]</c> or <c>\-?\.+\-[xo&gt;]?</c> at <paramref name="at"/>: its length or 0.</summary>
	private int LinkBody(int at, char line)
	{
		if (line == '.')
		{
			var dots = At(at) == '-' && At(at + 1) == '.' ? at + 1 : at;
			var dotsEnd = dots;
			while (At(dotsEnd) == '.')
			{
				dotsEnd++;
			}

			if (dotsEnd == dots || At(dotsEnd) != '-')
			{
				return 0;
			}

			dotsEnd++;
			if (At(dotsEnd) is 'x' or 'o' or '>')
			{
				dotsEnd++;
			}

			return dotsEnd - at;
		}

		var end = at;
		while (At(end) == line)
		{
			end++;
		}

		var run = end - at;
		if (run >= 2 && At(end) is 'x' or 'o' or '>')
		{
			return run + 1;
		}

		return run >= 3 ? run : 0;
	}

	/// <summary><c>[xo&lt;]?\-\-</c>, <c>[xo&lt;]?\=\=</c> or <c>[xo&lt;]?\-\.</c>, which opens an edge's text: its length and the line of the link that closes it, or 0.</summary>
	private int FlowStartLink(int at, out char line)
	{
		var prefix = At(at) is 'x' or 'o' or '<' ? 1 : 0;
		var forms = "-=.";
		for (var i = 0; i < forms.Length; i++)
		{
			var each = forms[i];
			var first = each == '.' ? '-' : each;
			for (var p = prefix; p >= 0; p--)
			{
				if (At(at + p) == first && At(at + p + 1) == each)
				{
					line = each;
					return p + 2;
				}
			}
		}

		line = '-';
		return 0;
	}

	/// <summary>The text of an edge after its opening link, to the link of the same line that closes it on this line, which it adds and gives the offset after.</summary>
	private int EdgeText(int at, char line)
	{
		var lineEnd = LineEnd(at);
		var textStart = at;
		var p = at;
		while (p < lineEnd)
		{
			if (_text[p] == '"')
			{
				AddTrimmed(SourceKind.Text, textStart, p);
				var close = StringEnd(p, lineEnd, false);
				Add(SourceKind.String, p, close);
				p = close;
				textStart = close;
				continue;
			}

			var link = PrefixedLink(p, line);
			if (link > 0)
			{
				AddTrimmed(SourceKind.Text, textStart, p);
				Add(SourceKind.Operator, p, p + link);
				return p + link;
			}

			p++;
		}

		AddTrimmed(SourceKind.Text, textStart, lineEnd);
		return lineEnd;
	}

	/// <summary>An edge's <c>|label|</c>, to the closing pipe on its line.</summary>
	private int PipeLabel(int at)
	{
		Add(SourceKind.Punctuation, at, at + 1);
		var p = Label(at + 1, LineEnd(at), "|", "");
		if (At(p) == '|')
		{
			Add(SourceKind.Punctuation, p, p + 1);
			return p + 1;
		}

		return p;
	}

	/// <summary>The place in <see cref="ShapeOpeners"/> of the shape's opening bracket at <paramref name="at"/>, or -1. A <c>&gt;</c> opens a shape only right after an id.</summary>
	private int ShapeOpener(int at)
	{
		for (var i = 0; i < ShapeOpeners.Length; i++)
		{
			if (Matches(at, ShapeOpeners[i]))
			{
				return ShapeOpeners[i] != ">" || IsWordChar(At(at - 1)) ? i : -1;
			}
		}

		return -1;
	}

	/// <summary>A shape's brackets and its label, to its closing bracket on its line, or on a later line when the label is a string that runs over lines.</summary>
	private int ShapeLabel(int at, int shape)
	{
		var opener = ShapeOpeners[shape];
		var closer = ShapeClosers[shape];
		var other = opener == "[/" ? "\\]" : opener == "[\\" ? "/]" : "";
		Add(SourceKind.Punctuation, at, at + opener.Length);
		var p = Label(at + opener.Length, LineEnd(at), closer, other);
		if (Matches(p, closer))
		{
			Add(SourceKind.Punctuation, p, p + closer.Length);
			return p + closer.Length;
		}

		if (other.Length > 0 && Matches(p, other))
		{
			Add(SourceKind.Punctuation, p, p + other.Length);
			return p + other.Length;
		}

		return p;
	}

	/// <summary>Adds the text and strings of a label from <paramref name="at"/> and gives the offset of its closer, or of the end of its line without one.</summary>
	private int Label(int at, int lineEnd, string closer, string other)
	{
		var textStart = at;
		var p = at;
		while (p < lineEnd && !Matches(p, closer) && (other.Length == 0 || !Matches(p, other)))
		{
			if (_text[p] == '"')
			{
				AddTrimmed(SourceKind.Text, textStart, p);
				var close = StringEnd(p, _text.Length, false);
				Add(SourceKind.String, p, close);
				if (close > lineEnd)
				{
					lineEnd = LineEnd(close);
				}

				p = close;
				textStart = close;
				continue;
			}

			p++;
		}

		AddTrimmed(SourceKind.Text, textStart, p);
		return p;
	}

	/// <summary>
	/// A shape block after its <c>@{</c>, to its <c>}</c>: each key is <see cref="SourceKind.Property"/>, and each value a
	/// string, a number or text. A line break or a <c>,</c> ends a value.
	/// </summary>
	private int ShapeBlock(int at, int end)
	{
		var inValue = false;
		while (at < end)
		{
			var c = _text[at];
			if (c == '\n')
			{
				inValue = false;
				at++;
				continue;
			}

			if (IsSpace(c))
			{
				at++;
				continue;
			}

			if (c == '}')
			{
				Add(SourceKind.Punctuation, at, at + 1);
				return at + 1;
			}

			if (c == ',')
			{
				Add(SourceKind.Punctuation, at, at + 1);
				inValue = false;
				at++;
				continue;
			}

			if (c is '"' or '\'')
			{
				var close = StringEnd(at, end, true);
				Add(SourceKind.String, at, close);
				at = close;
				continue;
			}

			var runEnd = at;
			while (runEnd < end && _text[runEnd] is not ',' and not '}' and not '\n' && (inValue || _text[runEnd] != ':'))
			{
				runEnd++;
			}

			if (!inValue && At(runEnd) == ':')
			{
				AddTrimmed(SourceKind.Property, at, runEnd);
				Add(SourceKind.Punctuation, runEnd, runEnd + 1);
				inValue = true;
				at = runEnd + 1;
				continue;
			}

			var valueEnd = TrimEnd(at, runEnd);
			Add(IsNumeric(at, valueEnd) ? SourceKind.Number : SourceKind.Text, at, valueEnd);
			at = runEnd;
		}

		return at;
	}
}
