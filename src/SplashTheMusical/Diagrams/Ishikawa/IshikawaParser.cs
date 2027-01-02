// Upstream grammar: packages/mermaid/src/diagrams/ishikawa/parser/ishikawa.jison
using System.Globalization;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;
using Kind = SplashTheMusical.Diagrams.Ishikawa.IshikawaTokenKind;

namespace SplashTheMusical.Diagrams.Ishikawa;

/// <summary>
/// The parser of <c>ishikawa.jison</c> at mermaid 12.3.0. It reads the tokens of <see cref="IshikawaLexer"/> by
/// recursive descent over the grammar:
/// <code>
/// start: spaceLines? ishikawa
/// spaceLines: SPACELINE (SPACELINE | NL)*
/// ishikawa: ISHIKAWA NL? document
/// document: (statement stop)+
/// stop: (NL | EOF | SPACELINE) (NL | EOF)*
/// statement: SPACELIST TEXT | TEXT | SPACELINE | SPACELIST
/// </code>
/// with the actions of <c>ishikawaDb.ts</c>. A statement with text calls <c>addNode</c> with the length of the space
/// before it, or 0, and the text trimmed. The first such statement is the root. The first after it sets the base level,
/// each one's level is its space less the base level plus 1, at least 1, and a node is a child of the last node with a
/// lower level, or of the root. A <c>SPACELINE</c> right after the keyword or a stop is a statement, so it needs a stop
/// after it: a blank line after the keyword line makes mermaid.js refuse the next line. The text is prepared as
/// mermaid.js prepares it for every jison diagram, by <see cref="FlowchartText.Prepare"/>, and the whole text is lexed
/// first.
/// </summary>
internal ref struct IshikawaParser
{
	/// <summary>The words of every type, with a <c>@note</c> above the effect or a cause.</summary>
	public static AnnotationWords Words { get; } = new("An Ishikawa diagram", ["the effect or a cause"], []);

	private readonly ReadOnlySpan<char> _text;
	private readonly ReadOnlySpan<IshikawaToken> _tokens;
	private ResourceGuard _guard;
	private SourceCursor _cursor;
	private int _at;
	private string? _expected;
	private int _errorAt;

	private IshikawaNode? _root;

	// The open nodes from the root to the last node, with their levels: the only nodes addNode's stack holds.
	private PooledList<OpenNode> _open;
	private PooledChars _scratch;
	private int? _baseLevel;
	private int _nodeCount;
	private AnnotationReader _annotations;

	private IshikawaParser(ReadOnlySpan<char> source, ReadOnlySpan<char> text, ReadOnlySpan<IshikawaToken> tokens, DiagramParseContext context)
	{
		_text = text;
		_tokens = tokens;
		_guard = ResourceGuard.Start(text, context);
		_cursor = new SourceCursor(text);
		_annotations = new AnnotationReader(source, text, context, Words);
	}

	private readonly struct OpenNode(IshikawaNode node, int level)
	{
		public IshikawaNode Node { get; } = node;

		public int Level { get; } = level;
	}

	public static IshikawaDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		var body = source[context.BodyStart..];
		var text = new PooledChars(body.Length + 16);
		var tokens = new PooledList<IshikawaToken>(32);
		try
		{
			FlowchartText.Prepare(body, ref text, foldSpaceAfterBraces: false);
			IshikawaLexer.Lex(text.AsSpan(), ref tokens);
			var parser = new IshikawaParser(source, text.AsSpan(), tokens.AsSpan(), context);
			try
			{
				if (!parser.ParseStart())
				{
					parser.Report(source, context);
					return null;
				}

				var document = new IshikawaDocument { Root = parser._root };
				parser._annotations.Finish(document);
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
		_open.Dispose();
		_scratch.Dispose();
		_annotations.Dispose();
	}

	private readonly Kind Peek => _tokens[_at].Kind;

	private IshikawaToken Take()
	{
		var token = _tokens[_at];
		_at = Math.Min(_at + 1, _tokens.Length - 1);
		return token;
	}

	private bool ParseStart()
	{
		var afterSpaceLines = false;
		if (Peek == Kind.SpaceLine)
		{
			afterSpaceLines = true;
			while (Peek is Kind.SpaceLine or Kind.Newline)
			{
				_ = Take();
			}
		}

		if (Peek != Kind.Ishikawa)
		{
			return Fail(afterSpaceLines ? "'SPACELINE', 'NL', 'ISHIKAWA'" : "'SPACELINE', 'ISHIKAWA'");
		}

		_annotations.ReadPreamble();
		_ = Take();
		var first = "'SPACELINE', 'NL', 'SPACELIST', 'TEXT'";
		if (Peek == Kind.Newline)
		{
			_ = Take();
			first = "'SPACELINE', 'SPACELIST', 'TEXT'";
		}

		if (Peek is not (Kind.SpaceLine or Kind.SpaceList or Kind.Text))
		{
			return Fail(first);
		}

		while (true)
		{
			if (!ParseStatement())
			{
				return false;
			}

			if (Peek is not (Kind.Newline or Kind.Eof or Kind.SpaceLine))
			{
				return Fail("'SPACELINE', 'NL', 'EOF'");
			}

			_ = Take();
			while (Peek is Kind.Newline or Kind.Eof)
			{
				_ = Take();
			}

			_cursor.Advance(Math.Min(_tokens[_at].Start, _text.Length) - _cursor.Position);
			_guard.Statement(_cursor);
			switch (Peek)
			{
				case Kind.End:
					return true;
				case Kind.SpaceLine or Kind.SpaceList or Kind.Text:
					continue;
				default:
					return Fail("'SPACELINE', 'NL', 'EOF', 'SPACELIST', 'TEXT'");
			}
		}
	}

	private bool ParseStatement()
	{
		var token = Take();
		switch (token.Kind)
		{
			case Kind.SpaceList:
				if (Peek == Kind.Text)
				{
					AddNode(token.Length, Take());
					return true;
				}

				return Peek is Kind.Newline or Kind.Eof or Kind.SpaceLine || Fail("'SPACELINE', 'NL', 'EOF', 'TEXT'");
			case Kind.Text:
				AddNode(0, token);
				return true;
			default:
				return true;
		}
	}

	/// <summary><c>addNode</c> of <c>ishikawaDb.ts</c>.</summary>
	private void AddNode(int rawLevel, IshikawaToken token)
	{
		var node = new IshikawaNode(Plain(Trim(token.Text(_text))));
		if (_annotations.Above(token.Start, AnnotationWords.FirstStatement) is { Count: > 0 } above)
		{
			node.Annotations = above;
		}

		if (_root is null)
		{
			_root = node;
			_open.Add(new OpenNode(node, 0));
			_guard.Elements(++_nodeCount, _cursor);
			return;
		}

		_baseLevel ??= rawLevel;
		var level = Math.Max(rawLevel - _baseLevel.Value + 1, 1);
		while (_open.Count > 1 && _open[^1].Level >= level)
		{
			_open.Truncate(_open.Count - 1);
		}

		_open[^1].Node.Children.Add(node);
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

	/// <summary>Text, with mermaid.js's entity placeholders turned back into the source's text.</summary>
	private string Plain(ReadOnlySpan<char> text)
	{
		if (!FlowchartText.HasPlaceholder(text))
		{
			return text.ToString();
		}

		_scratch.Truncate(0);
		FlowchartText.Restore(text, ref _scratch);
		return _scratch.AsSpan().ToString();
	}

	private bool Fail(string expected)
	{
		if (_expected is null)
		{
			_errorAt = _at;
			_expected = expected;
		}

		return false;
	}

	private readonly void Report(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		var token = _tokens[_errorAt];
		var offset = Math.Min(token.Start, _text.Length);
		var (line, column) = TextPosition.Of(_text, offset);
		var (bodyLine, _) = TextPosition.Of(source, context.BodyStart);
		var message = string.Create(CultureInfo.InvariantCulture, $"Parse error on line {line}:\n{Excerpt(offset)}\nExpecting {_expected}, got '{Name(token.Kind)}'");
		context.AddError(message, line + bodyLine - 1, column, DiagramParseContext.TokenLength(_text, offset, token.Length));
	}

	private static string Name(Kind kind) => kind switch
	{
		Kind.End => "1",
		Kind.Eof => "EOF",
		Kind.Ishikawa => "ISHIKAWA",
		Kind.SpaceLine => "SPACELINE",
		Kind.Newline => "NL",
		Kind.SpaceList => "SPACELIST",
		_ => "TEXT",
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
