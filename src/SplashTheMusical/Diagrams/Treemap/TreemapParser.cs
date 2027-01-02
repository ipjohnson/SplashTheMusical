// Upstream grammar: packages/parser/src/language/treemap/treemap.langium
// Upstream grammar: packages/parser/src/language/common/common.langium
using System.Globalization;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;
using Kind = SplashTheMusical.Diagrams.Treemap.TreemapTokenKind;

namespace SplashTheMusical.Diagrams.Treemap;

/// <summary>
/// The parser of <c>packages/parser/src/language/treemap/treemap.langium</c> at mermaid 12.3.0, over the tokens of
/// <see cref="TreemapLexer"/>:
/// <code>
/// entry Treemap: TREEMAP_KEYWORD (TitleAndAccessibilities | TreemapRows+=TreemapRow)*;
/// fragment TitleAndAccessibilities: (accDescr=ACC_DESCR | accTitle=ACC_TITLE | title=TITLE)+;
/// TreemapRow: indent=INDENTATION? (item=Item | ClassDef);
/// ClassDef returns string: CLASS_DEF;
/// Item: Leaf | Section;
/// Section: name=STRING2 (STYLE_SEPARATOR classSelector=ID2)?;
/// Leaf: name=STRING2 INDENTATION? (SEPARATOR | COMMA) INDENTATION? value=MyNumber (STYLE_SEPARATOR classSelector=ID2)?;
/// MyNumber returns number: NUMBER2;
/// </code>
/// Line breaks are hidden, so a row may follow another on the same line, and a row's indentation is the run of spaces
/// and tabs before its name, which may be the end of the line before. A repeated assignment keeps the last value. The
/// text is prepared as mermaid.js prepares every diagram's, by <see cref="FlowchartText.Prepare"/>, and the whole of it
/// is lexed first. mermaid.js refuses the parse on any lexer or parser error.
/// </summary>
/// <remarks>
/// <c>TreemapValueConverter</c> reads an indentation as its length, a number as <c>parseFloat</c> of its text without
/// commas, and a name as the text between its quotes. <c>populate</c> in <c>parser.ts</c> takes each row's indentation as
/// its level, and <c>buildHierarchy</c> in <c>utils.ts</c> makes each node a child of the last section before it with a
/// lower level, or a node of the top when there is none. A leaf never has children.
/// </remarks>
internal ref struct TreemapParser
{
	private readonly ReadOnlySpan<char> _text;
	private readonly ReadOnlySpan<TreemapToken> _tokens;
	private readonly TreemapDocument _document;
	private ResourceGuard _guard;
	private SourceCursor _cursor;
	private int _at;
	private string? _error;
	private int _errorAt;
	private int _nodeCount;

	private PooledList<TreemapClassDef> _classDefs;
	private PooledList<TreemapNode> _pending;
	private PooledList<OpenSection> _open;
	private PooledChars _value;
	private PooledChars _restored;

	private TreemapParser(ReadOnlySpan<char> text, ReadOnlySpan<TreemapToken> tokens, DiagramParseContext context, TreemapDocument document)
	{
		_text = text;
		_tokens = tokens;
		_document = document;
		_guard = ResourceGuard.Start(text, context.Limits);
		_cursor = new SourceCursor(text);
	}

	/// <summary>A section whose children are still being read: the children are <see cref="_pending"/> from <see cref="Start"/>.</summary>
	private readonly struct OpenSection(TreemapNode node, int level, int start)
	{
		public TreemapNode Node { get; } = node;

		public int Level { get; } = level;

		public int Start { get; } = start;
	}

	public static TreemapDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		var body = source[context.BodyStart..];
		var text = new PooledChars(body.Length + 16);
		var tokens = new PooledList<TreemapToken>(32);
		try
		{
			FlowchartText.Prepare(body, ref text, foldSpaceAfterBraces: false);
			var lexerError = TreemapLexer.Lex(text.AsSpan(), ref tokens);
			var document = new TreemapDocument();
			var parser = new TreemapParser(text.AsSpan(), tokens.AsSpan(), context, document);
			try
			{
				if (!parser.ParseTreemap() || lexerError is not null)
				{
					parser.Report(source, context, lexerError);
					return null;
				}

				parser.CloseSections(0);
				document.Nodes.AddRange(parser._pending.AsSpan());
				document.ClassDefs.AddRange(parser._classDefs.AsSpan());
				TreemapAnnotations.Read(source, context, document);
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
			tokens.Dispose();
		}
	}

	private void Dispose()
	{
		_classDefs.Dispose();
		_pending.Dispose();
		_open.Dispose();
		_value.Dispose();
		_restored.Dispose();
	}

	private readonly TreemapToken Current => _tokens[_at];

	private readonly Kind Peek => _tokens[_at].Kind;

	private readonly Kind PeekAt(int offset) => _tokens[Math.Min(_at + offset, _tokens.Length - 1)].Kind;

	private TreemapToken Take()
	{
		var token = _tokens[_at];
		_at = Math.Min(_at + 1, _tokens.Length - 1);
		return token;
	}

	private bool ParseTreemap()
	{
		if (Peek != Kind.Keyword)
		{
			return Fail("Expecting token of type 'TREEMAP_KEYWORD' but found");
		}

		var keyword = Take();
		_document.Beta = keyword.Length > "treemap".Length;
		while (true)
		{
			switch (Peek)
			{
				case Kind.AccDescr or Kind.AccTitle or Kind.Title:
					ParseTitleOrAccessibility();
					break;
				case Kind.Indentation or Kind.String or Kind.ClassDef:
					if (!ParseRow())
					{
						return false;
					}

					break;
				case Kind.End:
					return true;
				default:
					return Fail("Expecting token of type 'EOF' but found");
			}

			_cursor.Advance(Math.Min(Current.Start, _text.Length) - _cursor.Position);
			_guard.Statement(_cursor);
		}
	}

	private void ParseTitleOrAccessibility()
	{
		var token = Take();
		var text = _text.Slice(token.Start, token.Length);
		_value.Truncate(0);
		switch (token.Kind)
		{
			case Kind.AccDescr:
				CommonTerminals.AccDescrValue(text, ref _value);
				_document.AccessibilityDescription = Store();
				break;
			case Kind.AccTitle:
				CommonTerminals.AccTitleValue(text, ref _value);
				_document.AccessibilityTitle = Store();
				break;
			default:
				CommonTerminals.TitleValue(text, ref _value);
				_document.DiagramTitle = Store();
				break;
		}
	}

	/// <summary><c>TreemapRow: indent=INDENTATION? (item=Item | ClassDef)</c>.</summary>
	private bool ParseRow()
	{
		var level = Peek == Kind.Indentation ? Take().Length : 0;
		if (Peek == Kind.ClassDef)
		{
			var token = Take();
			var text = _text.Slice(token.Start, token.Length);
			_ = TreemapLexer.ClassDef(text, out var name, out var styles);
			_value.Truncate(0);
			_value.AddRange(text[name]);
			var className = Store();
			_value.Truncate(0);
			_value.AddRange(text[styles]);
			_classDefs.Add(new TreemapClassDef(className, Store()));
			return true;
		}

		if (Peek != Kind.String)
		{
			return Fail("Expecting: one of these possible Token sequences: STRING2, CLASS_DEF but found");
		}

		var nameToken = Take();
		var isLeaf = Peek is Kind.Separator or Kind.Comma || (Peek == Kind.Indentation && PeekAt(1) is Kind.Separator or Kind.Comma);
		TreemapToken? number = null;
		if (isLeaf)
		{
			if (Peek == Kind.Indentation)
			{
				_ = Take();
			}

			_ = Take();
			if (Peek == Kind.Indentation)
			{
				_ = Take();
			}

			if (Peek != Kind.Number)
			{
				return Fail("Expecting token of type 'NUMBER2' but found");
			}

			number = Take();
		}

		TreemapToken? classToken = null;
		if (Peek == Kind.StyleSeparator)
		{
			_ = Take();
			if (Peek != Kind.Id)
			{
				return Fail("Expecting token of type 'ID2' but found");
			}

			classToken = Take();
		}

		double? value = number is { } n ? ParseFloat(_text.Slice(n.Start, n.Length)) : null;
		_value.Truncate(0);
		_value.AddRange(_text.Slice(nameToken.Start + 1, nameToken.Length - 2));
		var node = new TreemapNode(Store(), value);
		if (classToken is { } c)
		{
			_value.Truncate(0);
			_value.AddRange(_text.Slice(c.Start, c.Length));
			node.ClassName = Store();
		}

		Add(node, level);
		return true;
	}

	/// <summary><c>buildHierarchy</c>'s step for one node.</summary>
	private void Add(TreemapNode node, int level)
	{
		CloseSections(level);
		_pending.Add(node);
		_guard.Elements(++_nodeCount, _cursor);
		if (node.Value is null)
		{
			_open.Add(new OpenSection(node, level, _pending.Count));
			_guard.Depth(_open.Count, _cursor);
		}
	}

	/// <summary>Gives each open section of <paramref name="level"/> or more its children, innermost first.</summary>
	private void CloseSections(int level)
	{
		while (_open.Count > 0 && _open[^1].Level >= level)
		{
			var section = _open[^1];
			_open.Truncate(_open.Count - 1);
			section.Node.Children.AddRange(_pending.AsSpan()[section.Start..]);
			_pending.Truncate(section.Start);
		}
	}

	/// <summary>
	/// <c>parseFloat(input.replace(/,/g, ''))</c> over <c>NUMBER2</c>'s text: the longest prefix of digits with one
	/// <c>.</c>, or NaN when it has no digit.
	/// </summary>
	private double ParseFloat(ReadOnlySpan<char> token)
	{
		_value.Truncate(0);
		var digits = false;
		var dot = false;
		foreach (var c in token)
		{
			if (c == ',')
			{
				continue;
			}

			if (char.IsAsciiDigit(c))
			{
				digits = true;
			}
			else if (c != '.' || dot)
			{
				break;
			}
			else
			{
				dot = true;
			}

			_value.Add(c);
		}

		return digits ? double.Parse(_value.AsSpan(), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture) : double.NaN;
	}

	/// <summary><see cref="_value"/> as a string, with mermaid.js's entity placeholders turned back into the source's text.</summary>
	private string Store()
	{
		var value = _value.AsSpan();
		if (!FlowchartText.HasPlaceholder(value))
		{
			return value.ToString();
		}

		_restored.Truncate(0);
		FlowchartText.Restore(value, ref _restored);
		return _restored.AsSpan().ToString();
	}

	private bool Fail(string message)
	{
		if (_error is null)
		{
			_error = message;
			_errorAt = _at;
		}

		return false;
	}

	/// <summary>Adds the errors as langium's <c>MermaidParseError</c> writes them.</summary>
	private readonly void Report(ReadOnlySpan<char> source, DiagramParseContext context, string? lexerError)
	{
		string? parserError = null;
		if (_error is not null)
		{
			var token = _tokens[_errorAt];
			var (line, column) = TextPosition.Of(_text, token.Start);
			var image = token.Kind == Kind.End ? "EOF" : _text.Slice(token.Start, token.Length).ToString();
			parserError = string.Create(CultureInfo.InvariantCulture, $"Parse error on line {line}, column {column}: {_error} `{image}`.");
		}

		var refused = _error is null ? default : _tokens[_errorAt];
		LangiumError.Add(context, $"Parsing failed: {lexerError} {parserError}".Trim(), source, _text, lexerError, _error is null ? -1 : refused.Start, refused.Length);
	}
}
