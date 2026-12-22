// Upstream grammar: packages/mermaid/src/diagrams/venn/parser/venn.jison
using System.Globalization;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;
using Kind = SplashTheMusical.Diagrams.Venn.VennTokenKind;

namespace SplashTheMusical.Diagrams.Venn;

/// <summary>
/// The parser of <c>venn.jison</c> at mermaid 12.3.0, with the actions of <c>vennDB.ts</c>. It reads the tokens of
/// <see cref="VennLexer"/> by recursive descent over the grammar:
/// <code>
/// start: optNewlines VENN document EOF
/// document: /* empty */ | document line
/// line: NEWLINE | statement
/// statement: TITLE
///     | SET identifier | SET identifier BRACKET_LABEL | SET identifier COLON NUMERIC | SET identifier BRACKET_LABEL COLON NUMERIC
///     | UNION identifierList | UNION identifierList BRACKET_LABEL | UNION identifierList COLON NUMERIC
///     | UNION identifierList BRACKET_LABEL COLON NUMERIC
///     | TEXT identifierList IDENTIFIER | TEXT identifierList STRING | TEXT identifierList NUMERIC
///     | TEXT identifierList IDENTIFIER BRACKET_LABEL | TEXT identifierList STRING BRACKET_LABEL
///     | INDENT_TEXT indentedTextTail
///     | STYLE identifierList stylesOpt
/// indentedTextTail: IDENTIFIER | STRING | NUMERIC | IDENTIFIER BRACKET_LABEL | STRING BRACKET_LABEL
/// stylesOpt: styleField | stylesOpt COMMA styleField
/// styleField: IDENTIFIER COLON styleValue
/// styleValue: STRING | valueTokens
/// valueTokens: valueToken | valueTokens valueToken
/// valueToken: IDENTIFIER | NUMERIC | HEXCOLOR | RGBCOLOR | RGBACOLOR
/// identifierList: identifier | identifierList COMMA identifier
/// identifier: IDENTIFIER | STRING
/// </code>
/// No separator stands between statements, so a line may hold several. The text is prepared as mermaid.js prepares it
/// for every jison diagram, by <see cref="FlowchartText.Prepare"/>. The lexer reads the db's indent mode, which a
/// <c>set</c> or <c>union</c> statement turns on, so the parser takes one token at a time. A <c>union</c> with one
/// set, or with a set no earlier <c>set</c> statement names, fails the parse with the db's message.
/// </summary>
internal ref struct VennParser
{
	private readonly ReadOnlySpan<char> _text;
	private readonly VennDocument _document;
	private VennLexer _lexer;
	private VennToken _token;
	private ResourceGuard _guard;
	private SourceCursor _cursor;
	private string? _expected;
	private string? _actionError;
	private VennToken _errorAt;

	private PooledStringTable _strings;
	private PooledList<bool> _known;
	private PooledInts _ids;
	private PooledList<VennSubset> _subsets;
	private PooledList<VennText> _texts;
	private PooledList<VennStyle> _styles;
	private PooledList<VennStyleProperty> _properties;
	private PooledChars _value;
	private PooledChars _restored;
	private List<string>? _currentSets;

	private VennParser(ReadOnlySpan<char> text, DiagramParseContext context, VennDocument document)
	{
		_text = text;
		_document = document;
		_lexer = new VennLexer(text);
		_guard = ResourceGuard.Start(text, context);
		_cursor = new SourceCursor(text);
	}

	public static VennDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		var body = source[context.BodyStart..];
		var text = new PooledChars(body.Length + 16);
		try
		{
			FlowchartText.Prepare(body, ref text, foldSpaceAfterBraces: false);
			var document = new VennDocument();
			var parser = new VennParser(text.AsSpan(), context, document);
			try
			{
				if (!parser.ParseStart())
				{
					parser.Report(source, context);
					return null;
				}

				document.Subsets.AddRange(parser._subsets.AsSpan());
				document.Texts.AddRange(parser._texts.AsSpan());
				document.Styles.AddRange(parser._styles.AsSpan());
				return document;
			}
			finally
			{
				parser.Dispose();
			}
		}
		finally
		{
			text.Dispose();
		}
	}

	private void Dispose()
	{
		_strings.Dispose();
		_known.Dispose();
		_ids.Dispose();
		_subsets.Dispose();
		_texts.Dispose();
		_styles.Dispose();
		_properties.Dispose();
		_value.Dispose();
		_restored.Dispose();
	}

	private readonly Kind Peek => _token.Kind;

	private VennToken Take()
	{
		var token = _token;
		if (token.Kind is not (Kind.Eof or Kind.Error))
		{
			_token = _lexer.Next();
		}

		return token;
	}

	private bool ParseStart()
	{
		_token = _lexer.Next();
		while (Peek == Kind.Newline)
		{
			_ = Take();
		}

		if (Peek != Kind.Venn)
		{
			return Fail("'VENN'");
		}

		_ = Take();
		while (true)
		{
			var parsed = Peek switch
			{
				Kind.Newline => Skip(),
				Kind.Eof => true,
				Kind.Title => ParseTitle(),
				Kind.Set => ParseSet(),
				Kind.Union => ParseUnion(),
				Kind.Text => ParseText(),
				Kind.IndentText => ParseIndentText(),
				Kind.Style => ParseStyle(),
				_ => Fail("'NEWLINE', 'TITLE', 'SET', 'UNION', 'TEXT', 'INDENT_TEXT', 'STYLE', 'EOF'"),
			};
			if (!parsed)
			{
				return false;
			}

			if (Peek == Kind.Eof)
			{
				return true;
			}

			_cursor.Advance(Math.Min(_token.Start, _text.Length) - _cursor.Position);
			_guard.Statement(_cursor);
		}
	}

	private bool Skip()
	{
		_ = Take();
		return true;
	}

	/// <summary><c>setDiagramTitle($1.substr(6))</c>.</summary>
	private bool ParseTitle()
	{
		var token = Take();
		_document.DiagramTitle = Store(_text.Slice(token.Start + 6, token.Length - 6));
		return true;
	}

	/// <summary><c>addSubsetData([$identifier], label, size)</c>, then <c>setIndentMode(true)</c>.</summary>
	private bool ParseSet()
	{
		_ = Take();
		_ids.Truncate(0);
		if (!ParseIdentifier())
		{
			return false;
		}

		if (!ParseLabelAndSize(out var label, out var size))
		{
			return false;
		}

		var id = _ids[0];
		while (_known.Count <= id)
		{
			_known.Add(false);
		}

		_known[id] = true;
		AddSubset(label, size);
		return true;
	}

	/// <summary>
	/// The checks of the <c>union</c> rules and <c>validateUnionIdentifiers</c>, then <c>addSubsetData</c> and
	/// <c>setIndentMode(true)</c>.
	/// </summary>
	private bool ParseUnion()
	{
		_ = Take();
		_ids.Truncate(0);
		if (!ParseIdentifierList() || !ParseLabelAndSize(out var label, out var size))
		{
			return false;
		}

		if (_ids.Count < 2)
		{
			return FailAction("union requires multiple identifiers");
		}

		string? unknown = null;
		foreach (var id in _ids.AsSpan())
		{
			if (id >= _known.Count || !_known[id])
			{
				unknown = unknown is null ? _strings[id] : $"{unknown}, {_strings[id]}";
			}
		}

		if (unknown is not null)
		{
			return FailAction($"unknown set identifier: {unknown}");
		}

		AddSubset(label, size);
		return true;
	}

	private void AddSubset(string? label, double? size)
	{
		var sets = Sets();
		_subsets.Add(new VennSubset(sets, label, size));
		_currentSets = sets;
		_lexer.IndentMode = true;
		_guard.Elements(_subsets.Count + _texts.Count, _cursor);
	}

	/// <summary>The optional <c>BRACKET_LABEL</c> and <c>COLON NUMERIC</c> of a <c>set</c> or <c>union</c> statement.</summary>
	private bool ParseLabelAndSize(out string? label, out double? size)
	{
		label = Peek == Kind.BracketLabel ? Label(Take()) : null;
		size = null;
		if (Peek != Kind.Colon)
		{
			return true;
		}

		_ = Take();
		if (Peek != Kind.Numeric)
		{
			return Fail("'NUMERIC'");
		}

		var number = Take();
		size = double.Parse(number.Text(_text), NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture);
		return true;
	}

	/// <summary><c>addTextData($identifierList, id, label)</c>.</summary>
	private bool ParseText()
	{
		_ = Take();
		_ids.Truncate(0);
		if (!ParseIdentifierList())
		{
			return false;
		}

		var sets = Sets();
		return ParseTextTail(sets);
	}

	/// <summary><c>addTextData(getCurrentSets(), id, label)</c>.</summary>
	private bool ParseIndentText()
	{
		_ = Take();
		var current = _currentSets!;
		var sets = new List<string>(current.Count);
		sets.AddRange(current);
		return ParseTextTail(sets);
	}

	/// <summary>The id, an <c>IDENTIFIER</c>, <c>STRING</c> or <c>NUMERIC</c>, and the label, which a number cannot have.</summary>
	private bool ParseTextTail(List<string> sets)
	{
		if (Peek is not (Kind.Identifier or Kind.String or Kind.Numeric))
		{
			return Fail("'IDENTIFIER', 'STRING', 'NUMERIC'");
		}

		var token = Take();
		var id = _strings[Intern(token)];
		var label = token.Kind != Kind.Numeric && Peek == Kind.BracketLabel ? Label(Take()) : null;
		_texts.Add(new VennText(sets, id, label));
		_guard.Elements(_subsets.Count + _texts.Count, _cursor);
		return true;
	}

	/// <summary><c>addStyleData($identifierList, $stylesOpt)</c>.</summary>
	private bool ParseStyle()
	{
		_ = Take();
		_ids.Truncate(0);
		if (!ParseIdentifierList())
		{
			return false;
		}

		var targets = Sets();
		_properties.Truncate(0);
		while (true)
		{
			if (Peek != Kind.Identifier)
			{
				return Fail("'IDENTIFIER'");
			}

			var name = _strings[Intern(Take())];
			if (Peek != Kind.Colon)
			{
				return Fail("'COLON'");
			}

			_ = Take();
			string value;
			if (Peek == Kind.String)
			{
				value = Store(Unquoted(Take()));
			}
			else if (_token.IsValueToken)
			{
				_value.Truncate(0);
				while (_token.IsValueToken)
				{
					if (_value.Count > 0)
					{
						_value.Add(' ');
					}

					_value.AddRange(Take().Text(_text));
				}

				value = _value.AsSpan().ToString();
			}
			else
			{
				return Fail("'STRING', 'IDENTIFIER', 'NUMERIC', 'HEXCOLOR', 'RGBCOLOR', 'RGBACOLOR'");
			}

			_properties.Add(new VennStyleProperty(name, value));
			if (Peek != Kind.Comma)
			{
				break;
			}

			_ = Take();
		}

		var properties = new List<VennStyleProperty>(_properties.Count);
		properties.AddRange(_properties.AsSpan());
		_styles.Add(new VennStyle(targets, properties));
		return true;
	}

	/// <summary><c>identifierList</c>, whose ids go to <see cref="_ids"/>.</summary>
	private bool ParseIdentifierList()
	{
		while (true)
		{
			if (!ParseIdentifier())
			{
				return false;
			}

			if (Peek != Kind.Comma)
			{
				return true;
			}

			_ = Take();
		}
	}

	/// <summary><c>identifier</c>: an <c>IDENTIFIER</c> or a <c>STRING</c>, whose id goes to <see cref="_ids"/>.</summary>
	private bool ParseIdentifier()
	{
		if (Peek is not (Kind.Identifier or Kind.String))
		{
			return Fail("'IDENTIFIER', 'STRING'");
		}

		_ids.Add(Intern(Take()));
		return true;
	}

	/// <summary>The ids of <see cref="_ids"/> as a list.</summary>
	private readonly List<string> Sets()
	{
		var ids = _ids.AsSpan();
		var sets = new List<string>(ids.Length);
		foreach (var id in ids)
		{
			sets.Add(_strings[id]);
		}

		return sets;
	}

	/// <summary><c>normalizeText</c> of an id: a <c>STRING</c> without its quotes, other tokens as they are.</summary>
	private int Intern(VennToken token)
	{
		var text = token.Kind == Kind.String ? Unquoted(token) : token.Text(_text);
		if (!FlowchartText.HasPlaceholder(text))
		{
			return _strings.GetOrAdd(text);
		}

		_restored.Truncate(0);
		FlowchartText.Restore(text, ref _restored);
		return _strings.GetOrAdd(_restored.AsSpan());
	}

	/// <summary>
	/// The label of a <c>BRACKET_LABEL</c> as the db keeps it: <c>["..."]</c> gives the text between the quotes and
	/// <c>[...]</c> the text between the brackets, trimmed, an empty one gives no label, and the db trims the rest.
	/// </summary>
	private string? Label(VennToken token)
	{
		var text = token.Text(_text);
		var raw = text[1] == '"' ? text[2..^2] : JsTrim(text[1..^1]);
		return raw.IsEmpty ? null : Store(JsTrim(raw));
	}

	private readonly ReadOnlySpan<char> Unquoted(VennToken token) => _text.Slice(token.Start + 1, token.Length - 2);

	/// <summary>The text as a string, with mermaid.js's entity placeholders turned back into the source's text.</summary>
	private string Store(ReadOnlySpan<char> text)
	{
		if (!FlowchartText.HasPlaceholder(text))
		{
			return text.ToString();
		}

		_restored.Truncate(0);
		FlowchartText.Restore(text, ref _restored);
		return _restored.AsSpan().ToString();
	}

	/// <summary>JavaScript's <c>trim</c>.</summary>
	internal static ReadOnlySpan<char> JsTrim(ReadOnlySpan<char> text)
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

	private bool Fail(string expected)
	{
		_expected ??= expected;
		_errorAt = _token;
		return false;
	}

	private bool FailAction(string message)
	{
		_actionError = message;
		_errorAt = _token;
		return false;
	}

	/// <summary>Adds the error as jison's lexer and parser, or the db's action, words it.</summary>
	private readonly void Report(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		var offset = Math.Min(_errorAt.Start, _text.Length);
		var (line, column) = TextPosition.Of(_text, offset);
		var (bodyLine, _) = TextPosition.Of(source, context.BodyStart);
		var message = _actionError
			?? (_errorAt.Kind == Kind.Error
				? string.Create(CultureInfo.InvariantCulture, $"Lexical error on line {line}. Unrecognized text.\n{Excerpt(offset)}")
				: string.Create(CultureInfo.InvariantCulture, $"Parse error on line {line}:\n{Excerpt(offset)}\nExpecting {_expected}, got '{TokenName(_errorAt.Kind)}'"));
		context.AddError(message, line + bodyLine - 1, column, DiagramParseContext.TokenLength(_text, offset, _errorAt.Length));
	}

	private static string TokenName(Kind kind) => kind switch
	{
		Kind.Eof => "EOF",
		Kind.Newline => "NEWLINE",
		Kind.IndentText => "INDENT_TEXT",
		Kind.BracketLabel => "BRACKET_LABEL",
		Kind.HexColor => "HEXCOLOR",
		Kind.RgbaColor => "RGBACOLOR",
		Kind.RgbColor => "RGBCOLOR",
		_ => kind.ToString().ToUpperInvariant(),
	};

	/// <summary>jison's <c>showPosition</c>: the line up to the error and a caret under it.</summary>
	private readonly string Excerpt(int offset)
	{
		var lineStart = _text[..offset].LastIndexOf('\n') + 1;
		var lineEnd = _text[offset..].IndexOf('\n');
		var line = _text[lineStart..(lineEnd < 0 ? _text.Length : offset + lineEnd)];
		return string.Concat(line, "\n", new string('-', offset - lineStart), "^");
	}
}
