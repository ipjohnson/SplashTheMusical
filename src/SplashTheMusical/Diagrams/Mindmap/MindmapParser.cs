// Upstream grammar: packages/mermaid/src/diagrams/mindmap/parser/mindmap.jison
using System.Globalization;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;
using Kind = SplashTheMusical.Diagrams.Mindmap.MindmapTokenKind;

namespace SplashTheMusical.Diagrams.Mindmap;

/// <summary>
/// The parser of <c>mindmap.jison</c> at mermaid 12.3.0. It reads the tokens of <see cref="MindmapLexer"/> by recursive
/// descent over the grammar:
/// <code>
/// start: spaceLines? mindMap
/// spaceLines: SPACELINE (SPACELINE | NL)*
/// mindMap: MINDMAP NL? document
/// document: (statement stop)+
/// stop: (NL | EOF | SPACELINE) (NL | EOF)*
/// statement: SPACELIST node | SPACELIST ICON | SPACELIST CLASS | SPACELINE | node | ICON | CLASS | SPACELIST
/// node: NODE_ID | NODE_ID NODE_DSTART NODE_DESCR NODE_DEND | NODE_DSTART NODE_DESCR NODE_DEND
/// </code>
/// with the actions of <c>mindmapDb.ts</c>. <c>addNode</c> takes the length of the space before a node as its level,
/// less the first node's, and makes the node a child of the last node with a smaller level. It throws when a later node
/// has none. <c>decorateNode</c> sets the icon or the class of the last node, and throws when there is none. The text is
/// prepared as mermaid.js prepares it for every jison diagram, by <see cref="FlowchartText.Prepare"/>. The lexer does
/// not depend on the parser, so the whole text is lexed first.
/// </summary>
internal ref struct MindmapParser
{
	/// <summary>The words of every type, with a <c>@note</c> above a node.</summary>
	public static AnnotationWords Words { get; } = new("A mindmap", ["a node"], []);

	private readonly ReadOnlySpan<char> _text;
	private readonly ReadOnlySpan<MindmapToken> _tokens;
	private ResourceGuard _guard;
	private SourceCursor _cursor;
	private int _at;
	private string? _expected;
	private string? _message;
	private int _errorAt;

	private PooledList<Pending> _nodes;

	// The node indexes from the root to the last node: the only nodes addNode's getParent can return.
	private PooledInts _path;
	private PooledChars _scratch;

	// The annotations above the node that is read.
	private IReadOnlyList<MermaidAnnotation> _above;
	private int _baseLevel;
	private AnnotationReader _annotations;

	private MindmapParser(ReadOnlySpan<char> source, ReadOnlySpan<char> text, ReadOnlySpan<MindmapToken> tokens, DiagramParseContext context)
	{
		_text = text;
		_tokens = tokens;
		_above = [];
		_guard = ResourceGuard.Start(text, context);
		_cursor = new SourceCursor(text);
		_annotations = new AnnotationReader(source, text, context, Words);
	}

	private struct Pending
	{
		public string Id;
		public string Label;
		public MindmapShape Shape;
		public int Level;
		public int Parent;
		public int Children;
		public string? Icon;
		public string? Class;
		public IReadOnlyList<MermaidAnnotation>? Annotations;
	}

	public static MindmapDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		var body = source[context.BodyStart..];
		var text = new PooledChars(body.Length + 16);
		var tokens = new PooledList<MindmapToken>(64);
		try
		{
			FlowchartText.Prepare(body, ref text, foldSpaceAfterBraces: false);
			MindmapLexer.Lex(text.AsSpan(), ref tokens);
			var parser = new MindmapParser(source, text.AsSpan(), tokens.AsSpan(), context);
			try
			{
				if (!parser.ParseStart())
				{
					parser.Report(source, context);
					return null;
				}

				var document = new MindmapDocument { Root = parser.Tree() };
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
		_nodes.Dispose();
		_path.Dispose();
		_scratch.Dispose();
		_annotations.Dispose();
	}

	private readonly MindmapToken Current => _tokens[Math.Min(_at, _tokens.Length - 1)];

	private readonly Kind Peek => Current.Kind;

	private MindmapToken Take()
	{
		var token = Current;
		_at = Math.Min(_at + 1, _tokens.Length - 1);
		return token;
	}

	private bool ParseStart()
	{
		if (Peek == Kind.SpaceLine)
		{
			while (Peek is Kind.SpaceLine or Kind.Newline)
			{
				_ = Take();
			}
		}

		if (Peek != Kind.Mindmap)
		{
			return Fail("'SPACELINE', 'MINDMAP'");
		}

		_annotations.ReadPreamble();
		_ = Take();
		if (Peek == Kind.Newline)
		{
			_ = Take();
		}

		do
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

			_cursor.Advance(Math.Min(Current.Start, _text.Length) - _cursor.Position);
			_guard.Statement(_cursor);
		}
		while (Peek != Kind.End);

		return true;
	}

	private bool ParseStatement()
	{
		switch (Peek)
		{
			case Kind.SpaceList:
				var level = Take().Length;
				return Peek switch
				{
					Kind.NodeId or Kind.NodeStart => ParseNode(level),
					Kind.Icon or Kind.Class => Decorate(),
					Kind.Newline or Kind.Eof or Kind.SpaceLine => true,
					_ => Fail("'SPACELINE', 'NL', 'EOF', 'ICON', 'CLASS', 'NODE_DSTART', 'NODE_ID'"),
				};
			case Kind.SpaceLine:
				_ = Take();
				return true;
			case Kind.NodeId or Kind.NodeStart:
				return ParseNode(0);
			case Kind.Icon or Kind.Class:
				return Decorate();
			default:
				return Fail("'SPACELIST', 'SPACELINE', 'ICON', 'CLASS', 'NODE_DSTART', 'NODE_ID'");
		}
	}

	/// <summary><c>node</c>, then the db's <c>addNode</c>.</summary>
	private bool ParseNode(int level)
	{
		var statement = _at;
		_above = _annotations.Above(Current.Start, AnnotationWords.FirstStatement);
		string? id = null;
		if (Peek == Kind.NodeId)
		{
			id = Plain(Take().Text(_text));
			if (Peek != Kind.NodeStart)
			{
				return AddNode(statement, level, id, id, MindmapShape.Default);
			}
		}

		var start = (MindmapBracket)Take().Value;
		if (Peek != Kind.NodeDescription)
		{
			return Fail("'NODE_DESCR'");
		}

		var label = Plain(Take().Text(_text));
		if (Peek != Kind.NodeEnd)
		{
			return Fail("'NODE_DEND'");
		}

		var close = Take().Value == 1;
		var shape = start switch
		{
			MindmapBracket.Square => MindmapShape.Rect,
			MindmapBracket.Open => close ? MindmapShape.RoundedRect : MindmapShape.Cloud,
			MindmapBracket.DoubleOpen => MindmapShape.Circle,
			MindmapBracket.Close => MindmapShape.Cloud,
			MindmapBracket.DoubleClose => MindmapShape.Bang,
			MindmapBracket.Braces => MindmapShape.Hexagon,
			_ => MindmapShape.Default,
		};
		return AddNode(statement, level, id ?? label, label, shape);
	}

	private bool AddNode(int statement, int level, string id, string label, MindmapShape shape)
	{
		var parent = -1;
		if (_nodes.Count == 0)
		{
			_baseLevel = level;
			level = 0;
		}
		else
		{
			level -= _baseLevel;
			while (_path.Count > 0 && _nodes[_path[_path.Count - 1]].Level >= level)
			{
				_path.Truncate(_path.Count - 1);
			}

			if (_path.Count == 0)
			{
				_errorAt = statement;
				_message = $"There can be only one root. No parent could be found for (\"{label}\")";
				return false;
			}

			parent = _path[_path.Count - 1];
			_nodes[parent].Children++;
		}

		// A text in quotes may go on for more lines.
		var annotations = _annotations.Through(_above, Current.Start - 1, AnnotationWords.FirstStatement);
		_nodes.Add(new Pending { Id = id, Label = label, Shape = shape, Level = level, Parent = parent, Annotations = annotations.Count > 0 ? annotations : null });
		_path.Add(_nodes.Count - 1);
		_guard.Elements(_nodes.Count, _cursor);
		_guard.Depth(_path.Count, _cursor);
		return true;
	}

	/// <summary><c>ICON</c> or <c>CLASS</c>, then the db's <c>decorateNode</c>.</summary>
	private bool Decorate()
	{
		var statement = _at;
		var above = _annotations.Above(Current.Start, AnnotationWords.FirstStatement);
		var token = Take();
		if (_nodes.Count == 0)
		{
			_errorAt = statement;
			_message = token.Kind == Kind.Icon
				? "Cannot set properties of undefined (setting 'icon')"
				: "Cannot set properties of undefined (setting 'class')";
			return false;
		}

		ref var node = ref _nodes[_nodes.Count - 1];
		if (token.Kind == Kind.Icon)
		{
			node.Icon = Plain(token.Text(_text));
		}
		else
		{
			node.Class = Plain(token.Text(_text));
		}

		if (above.Count > 0)
		{
			node.Annotations = AnnotationReader.Join(node.Annotations ?? [], above);
		}

		return true;
	}

	/// <summary>The nodes as a tree, each list of children made at its final size, or <c>null</c> when there are none.</summary>
	private readonly MindmapNode? Tree()
	{
		if (_nodes.Count == 0)
		{
			return null;
		}

		var made = new PooledList<MindmapNode>(_nodes.Count);
		try
		{
			for (var i = 0; i < _nodes.Count; i++)
			{
				ref readonly var pending = ref _nodes[i];
				var node = new MindmapNode(pending.Label, pending.Shape, pending.Id)
				{
					Level = pending.Level,
					Icon = pending.Icon,
					Class = pending.Class,
				};
				if (pending.Annotations is { } annotations)
				{
					node.Annotations = annotations;
				}

				if (pending.Children > 0)
				{
					node.Children.Capacity = pending.Children;
				}

				if (pending.Parent >= 0)
				{
					made[pending.Parent].Children.Add(node);
				}

				made.Add(node);
			}

			return made[0];
		}
		finally
		{
			made.Dispose();
		}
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
		if (_expected is null && _message is null)
		{
			_errorAt = _at;
			_expected = expected;
		}

		return false;
	}

	private readonly void Report(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		var token = _tokens[Math.Min(_errorAt, _tokens.Length - 1)];
		var offset = Math.Min(token.Start, _text.Length);
		var (line, column) = TextPosition.Of(_text, offset);
		var (bodyLine, _) = TextPosition.Of(source, context.BodyStart);
		var message = _message is not null ? _message
			: token.Kind == Kind.Error
				? string.Create(CultureInfo.InvariantCulture, $"Lexical error on line {line}. Unrecognized text.\n{Excerpt(offset)}")
				: string.Create(CultureInfo.InvariantCulture, $"Parse error on line {line}:\n{Excerpt(offset)}\nExpecting {_expected}, got '{token.Kind}'");
		context.AddError(message, line + bodyLine - 1, column, DiagramParseContext.TokenLength(_text, offset, token.Kind == Kind.Error ? 1 : token.Length));
	}

	/// <summary>jison's <c>showPosition</c>: the line up to the error and a caret under it.</summary>
	private readonly string Excerpt(int offset)
	{
		var lineStart = _text[..offset].LastIndexOf('\n') + 1;
		var lineEnd = _text[offset..].IndexOf('\n');
		var line = _text[lineStart..(lineEnd < 0 ? _text.Length : offset + lineEnd)];
		return string.Concat(line, "\n", new string('-', offset - lineStart), "^");
	}
}
