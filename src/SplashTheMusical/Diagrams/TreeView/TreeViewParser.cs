// Upstream grammar: packages/parser/src/language/treeView/treeView.langium
using System.Globalization;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;
using Kind = SplashTheMusical.Diagrams.TreeView.TreeViewTokenKind;

namespace SplashTheMusical.Diagrams.TreeView;

/// <summary>
/// The parser of <c>packages/parser/src/language/treeView/treeView.langium</c> at mermaid 12.3.0, over the tokens of
/// <see cref="TreeViewLexer"/>:
/// <code>
/// entry TreeView: "treeView-beta" TitleAndAccessibilities? nodes+=TreeNode*;
/// fragment TitleAndAccessibilities: ((accDescr=ACC_DESCR | accTitle=ACC_TITLE | title=TITLE))+;
/// TreeNode: indent=INDENTATION? (name=QUOTED_NAME | name=BARE_NAME)
///     (classAnnotation=CLASS_ANNOTATION | iconAnnotation=ICON_ANNOTATION | descAnnotation=DESC_ANNOTATION)*;
/// </code>
/// Line breaks are hidden, so a row's indentation is the run of spaces and tabs before its name, which may be the end of
/// the line before, and two rows may share a line. A repeated assignment keeps the last value. The text is prepared as
/// mermaid.js prepares every diagram's, by <see cref="FlowchartText.Prepare"/>, then by
/// <see cref="TreeViewBoxDrawing"/>, as <c>parser.ts</c> does, and the whole of it is lexed first. mermaid.js refuses
/// the parse on any lexer or parser error, and on a line the box-drawing step refuses.
/// </summary>
/// <remarks>
/// <c>TreeViewValueConverter</c> reads an indentation as its length, a tab as one, a quoted name as the text between
/// its quotes, a bare name without the spaces and tabs at its end, and each annotation's value trimmed. <c>populate</c>
/// in <c>parser.ts</c> makes a name that ends with <c>/</c> a directory without it, reads <c>icon()</c> as
/// <c>none</c>, and drops an empty description. <c>addNode</c> in <c>db.ts</c> makes each row a child of the last row
/// before it with a lower indentation, or a node of the top when there is none.
/// </remarks>
internal ref struct TreeViewParser
{
	private readonly ReadOnlySpan<char> _text;
	private readonly ReadOnlySpan<TreeViewToken> _tokens;
	private readonly TreeViewDocument _document;
	private ResourceGuard _guard;
	private SourceCursor _cursor;
	private int _at;
	private string? _error;
	private int _errorAt;
	private int _nodeCount;

	private PooledList<OpenNode> _open;
	private PooledList<char> _value;
	private PooledList<char> _restored;

	private TreeViewParser(ReadOnlySpan<char> text, ReadOnlySpan<TreeViewToken> tokens, DiagramParseContext context, TreeViewDocument document)
	{
		_text = text;
		_tokens = tokens;
		_document = document;
		_guard = ResourceGuard.Start(text, context.Limits);
		_cursor = new SourceCursor(text);
	}

	/// <summary>A node that the rows after it may be children of, with its row's indentation.</summary>
	private readonly record struct OpenNode(TreeViewNode Node, int Level);

	public static TreeViewDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		var body = source[context.BodyStart..];
		var prepared = new PooledList<char>(body.Length + 16);
		var converted = new PooledList<char>(0);
		var lines = new PooledList<int>(0);
		var tokens = new PooledList<TreeViewToken>(32);
		try
		{
			FlowchartText.Prepare(body, ref prepared, foldSpaceAfterBraces: false);
			var text = prepared.AsSpan();
			if (TreeViewBoxDrawing.Convert(text, ref converted, ref lines, out var boxError))
			{
				if (boxError is not null)
				{
					var (bodyLine, bodyColumn) = TextPosition.Of(source, context.BodyStart);
					context.AddError(boxError, bodyLine, bodyColumn);
					return null;
				}

				text = converted.AsSpan();
			}

			var lexerError = TreeViewLexer.Lex(text, ref tokens);
			var document = new TreeViewDocument();
			var parser = new TreeViewParser(text, tokens.AsSpan(), context, document);
			try
			{
				if (!parser.ParseTreeView() || lexerError is not null)
				{
					parser.Report(source, context, lexerError, lines.AsSpan());
					return null;
				}

				return document;
			}
			finally
			{
				parser.Dispose();
			}
		}
		finally
		{
			prepared.Dispose();
			converted.Dispose();
			lines.Dispose();
			tokens.Dispose();
		}
	}

	private void Dispose()
	{
		_open.Dispose();
		_value.Dispose();
		_restored.Dispose();
	}

	private readonly TreeViewToken Current => _tokens[_at];

	private readonly Kind Peek => _tokens[_at].Kind;

	private TreeViewToken Take()
	{
		var token = _tokens[_at];
		_at = Math.Min(_at + 1, _tokens.Length - 1);
		return token;
	}

	private bool ParseTreeView()
	{
		if (Peek != Kind.Keyword)
		{
			return Fail("Expecting token of type 'treeView-beta' but found");
		}

		_ = Take();
		while (Peek is Kind.AccDescr or Kind.AccTitle or Kind.Title)
		{
			ParseTitleOrAccessibility();
		}

		while (true)
		{
			switch (Peek)
			{
				case Kind.Indentation or Kind.QuotedName or Kind.BareName:
					if (!ParseNode())
					{
						return false;
					}

					break;
				case Kind.End:
					return true;
				default:
					return Fail("Expecting end of file but found");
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

	/// <summary><c>TreeNode</c>, and <c>populate</c> and <c>addNode</c> for it.</summary>
	private bool ParseNode()
	{
		var level = Peek == Kind.Indentation ? Take().Length : 0;
		if (Peek is not (Kind.QuotedName or Kind.BareName))
		{
			return Fail("Expecting: one of these possible Token sequences:\n  1. [QUOTED_NAME]\n  2. [BARE_NAME]\nbut found");
		}

		var nameToken = Take();
		TreeViewToken? classToken = null;
		TreeViewToken? iconToken = null;
		TreeViewToken? descToken = null;
		while (true)
		{
			switch (Peek)
			{
				case Kind.ClassAnnotation:
					classToken = Take();
					continue;
				case Kind.IconAnnotation:
					iconToken = Take();
					continue;
				case Kind.DescAnnotation:
					descToken = Take();
					continue;
			}

			break;
		}

		var name = _text.Slice(nameToken.Start, nameToken.Length);
		name = nameToken.Kind == Kind.QuotedName ? name[1..^1] : name.TrimEnd(" \t");
		var nodeType = TreeViewNodeType.File;
		if (name.EndsWith('/'))
		{
			nodeType = TreeViewNodeType.Directory;
			name = name[..^1];
		}

		var node = new TreeViewNode(Store(name), nodeType);
		if (classToken is { } c)
		{
			var annotation = Annotation(c);
			node.CssClass = Store(annotation[(3 + TreeViewLexer.Indent(annotation[3..]))..]);
		}

		if (iconToken is { } i)
		{
			var icon = Annotation(i)[5..^1];
			node.Icon = icon.IsEmpty ? "none" : Store(icon);
		}

		if (descToken is { } d)
		{
			var description = Trim(Annotation(d)[2..]);
			if (!description.IsEmpty)
			{
				node.Description = Store(description);
			}
		}

		Add(node, level);
		return true;
	}

	/// <summary>The text of an annotation token without the space before it.</summary>
	private readonly ReadOnlySpan<char> Annotation(TreeViewToken token)
	{
		var text = _text.Slice(token.Start, token.Length);
		return text[TreeViewLexer.Indent(text)..];
	}

	/// <summary><c>addNode</c>: the node is a child of the last open node with a lower level.</summary>
	private void Add(TreeViewNode node, int level)
	{
		while (_open.Count > 0 && level <= _open[^1].Level)
		{
			_open.Truncate(_open.Count - 1);
		}

		(_open.Count == 0 ? _document.Nodes : _open[^1].Node.Children).Add(node);
		_open.Add(new OpenNode(node, level));
		_guard.Elements(++_nodeCount, _cursor);
		_guard.Depth(_open.Count, _cursor);
	}

	/// <summary>JavaScript's <c>trim</c>.</summary>
	private static ReadOnlySpan<char> Trim(ReadOnlySpan<char> text)
	{
		var start = 0;
		while (start < text.Length && PreambleParser.IsSpace(text[start]))
		{
			start++;
		}

		var end = text.Length;
		while (end > start && PreambleParser.IsSpace(text[end - 1]))
		{
			end--;
		}

		return text[start..end];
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

	private string Store(ReadOnlySpan<char> text)
	{
		_value.Truncate(0);
		_value.AddRange(text);
		return Store();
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

	/// <summary>
	/// Adds the errors as langium's <c>MermaidParseError</c> writes them, with each line number of the box-drawing step's
	/// text read as the line it came from, as <c>remapErrorLines</c> does.
	/// </summary>
	private readonly void Report(ReadOnlySpan<char> source, DiagramParseContext context, string? lexerError, ReadOnlySpan<int> lines)
	{
		var (bodyLine, bodyColumn) = TextPosition.Of(source, context.BodyStart);
		string? parserError = null;
		if (_error is not null)
		{
			var token = _tokens[_errorAt];
			var (line, column) = TextPosition.Of(_text, token.Start);
			var image = token.Kind == Kind.End ? "EOF" : _text.Slice(token.Start, token.Length).ToString();
			parserError = string.Create(CultureInfo.InvariantCulture, $"Parse error on line {Original(line, lines)}, column {column}: {_error} `{image}`.");
		}

		if (lexerError is not null && lines.Length > 0)
		{
			var (line, _) = TextPosition.Of(_text, LexerErrorOffset(lexerError));
			lexerError = lexerError.Replace($"line {line},", $"line {Original(line, lines)},", StringComparison.Ordinal);
		}

		context.AddError($"Parsing failed: {lexerError} {parserError}".Trim(), bodyLine, bodyColumn);
	}

	private static int Original(int line, ReadOnlySpan<int> lines) => line >= 1 && line <= lines.Length ? lines[line - 1] : line;

	/// <summary>The offset a lexer error message names after <c>at offset: </c>.</summary>
	private static int LexerErrorOffset(string message)
	{
		const string Marker = "at offset: ";
		var at = message.IndexOf(Marker, StringComparison.Ordinal) + Marker.Length;
		var end = message.IndexOf(',', at);
		return int.Parse(message.AsSpan(at, end - at), CultureInfo.InvariantCulture);
	}
}
