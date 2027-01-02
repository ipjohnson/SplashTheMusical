// Upstream grammar: packages/mermaid/src/diagrams/kanban/parser/kanban.jison
using System.Globalization;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;
using Kind = SplashTheMusical.Diagrams.Kanban.KanbanTokenKind;

namespace SplashTheMusical.Diagrams.Kanban;

/// <summary>
/// The parser of <c>kanban.jison</c> at mermaid 12.3.0. It reads the tokens of <see cref="KanbanLexer"/> by recursive
/// descent over the grammar:
/// <code>
/// start: mindMap | spaceLines mindMap
/// spaceLines: SPACELINE | spaceLines SPACELINE | spaceLines NL
/// mindMap: KANBAN document | KANBAN NL document
/// stop: NL | EOF | SPACELINE | stop NL | stop EOF
/// document: document statement stop | statement stop
/// statement: SPACELIST node shapeData | SPACELIST node | SPACELIST ICON | SPACELIST CLASS | SPACELINE
///     | node shapeData | node | ICON | CLASS | SPACELIST
/// node: nodeWithoutId | nodeWithId
/// nodeWithoutId: NODE_DSTART NODE_DESCR NODE_DEND
/// nodeWithId: NODE_ID | NODE_ID NODE_DSTART NODE_DESCR NODE_DEND
/// shapeData: shapeData SHAPE_DATA | SHAPE_DATA
/// </code>
/// The text is prepared as mermaid.js prepares it for every jison diagram, by <see cref="FlowchartText.Prepare"/>, and
/// the parser starts at <c>KANBAN</c>, because the caller has read what comes before it. The lexer does not depend on
/// the parser, so the whole text is lexed first. The parse fails where the actions of <c>kanbanDb.ts</c> throw:
/// <c>decorateNode</c> before any node, <c>addNode</c> on a <c>@{ }</c> block that is not YAML, is empty or names a
/// shape that is not lowercase, and <c>getSection</c> on a node after one whose level is below the first node's. The
/// YAML of a <c>@{ }</c> block allocates its value besides the model.
/// </summary>
internal ref struct KanbanParser
{
	/// <summary>The words of every type, with a <c>@note</c> above a node.</summary>
	public static AnnotationWords Words { get; } = new("A kanban board", ["a card or a column"], []);

	private readonly ReadOnlySpan<char> _text;
	private readonly ReadOnlySpan<KanbanToken> _tokens;
	private readonly DiagramParseContext _context;
	private ResourceGuard _guard;
	private SourceCursor _cursor;
	private int _at;
	private string? _expected;
	private int _errorAt;
	private string? _dbError;

	private PooledStringTable _strings;
	private PooledList<KanbanNode> _nodes;
	private PooledChars _scratch;
	private AnnotationReader _annotations;

	private KanbanParser(ReadOnlySpan<char> source, ReadOnlySpan<char> text, ReadOnlySpan<KanbanToken> tokens, DiagramParseContext context)
	{
		_text = text;
		_tokens = tokens;
		_context = context;
		_guard = ResourceGuard.Start(text, context);
		_cursor = new SourceCursor(text);
		_annotations = new AnnotationReader(source, text, context, Words);
	}

	public static KanbanDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		var body = source[context.BodyStart..];
		var text = new PooledChars(body.Length + 16);
		var tokens = new PooledList<KanbanToken>(64);
		try
		{
			FlowchartText.Prepare(body, ref text, foldSpaceAfterBraces: false);
			KanbanLexer.Lex(text.AsSpan(), ref tokens);
			var parser = new KanbanParser(source, text.AsSpan(), tokens.AsSpan(), context);
			try
			{
				if (!parser.ParseStart())
				{
					parser.Report(source, context);
					return null;
				}

				var document = new KanbanDocument();
				document.Nodes.AddRange(parser._nodes.AsSpan());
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
		_strings.Dispose();
		_nodes.Dispose();
		_scratch.Dispose();
		_annotations.Dispose();
	}

	private readonly KanbanToken Current => _tokens[Math.Min(_at, _tokens.Length - 1)];

	private readonly Kind Peek => Current.Kind;

	private KanbanToken Take()
	{
		var token = Current;
		_at = Math.Min(_at + 1, _tokens.Length - 1);
		return token;
	}

	private bool ParseStart()
	{
		if (Peek != Kind.Kanban)
		{
			return Fail("'KANBAN'");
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

			if (Peek is not (Kind.SpaceLine or Kind.Newline or Kind.Eof))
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
			case Kind.SpaceLine:
				_ = Take();
				return true;
			case Kind.SpaceList:
				var level = Take().Length;
				return Peek switch
				{
					Kind.Icon or Kind.Class => Decorate(),
					Kind.NodeStart or Kind.NodeId => ParseNode(level),
					Kind.SpaceLine or Kind.Newline or Kind.Eof => true,
					_ => Fail("'SPACELINE', 'NL', 'EOF', 'ICON', 'CLASS', 'NODE_DSTART', 'NODE_ID'"),
				};
			case Kind.Icon or Kind.Class:
				return Decorate();
			case Kind.NodeStart or Kind.NodeId:
				return ParseNode(0);
			default:
				return Fail("'SPACELINE', 'SPACELIST', 'ICON', 'CLASS', 'NODE_DSTART', 'NODE_ID'");
		}
	}

	/// <summary><c>decorateNode</c>, which sets the icon or the classes of the last node, and throws when there is none.</summary>
	private bool Decorate()
	{
		var above = _annotations.Above(Current.Start, AnnotationWords.FirstStatement);
		var token = Take();
		var icon = token.Kind == Kind.Icon;
		if (_nodes.Count == 0)
		{
			return FailDb(token, icon ? "Cannot set properties of undefined (setting 'icon')" : "Cannot set properties of undefined (setting 'cssClasses')");
		}

		var text = Plain(token.Text(_text));
		if (icon)
		{
			_nodes[^1].Icon = text;
		}
		else
		{
			_nodes[^1].CssClasses = text;
		}

		if (above.Count > 0)
		{
			_nodes[^1].Annotations = AnnotationReader.Join(_nodes[^1].Annotations, above);
		}

		return true;
	}

	private bool ParseNode(int level)
	{
		var first = Current;
		var above = _annotations.Above(first.Start, AnnotationWords.FirstStatement);
		string? id = null;
		string? description = null;
		var shape = KanbanNodeShape.Default;
		if (Peek == Kind.NodeId)
		{
			id = Id(Take().Text(_text));
		}

		if (Peek == Kind.NodeStart)
		{
			var start = Take();
			if (Peek != Kind.NodeDescription)
			{
				return Fail("'NODE_DESCR'");
			}

			description = Plain(Take().Text(_text));
			if (Peek != Kind.NodeEnd)
			{
				return Fail("'NODE_DEND'");
			}

			shape = ShapeOf(start.Text(_text), Take().Text(_text));
		}

		KanbanMetadata? metadata = null;
		if (Peek == Kind.ShapeDataStart)
		{
			var dataStart = _at;
			while (Peek is Kind.ShapeDataStart or Kind.ShapeData or Kind.ShapeDataString)
			{
				_ = Take();
			}

			if (!ReadMetadata(dataStart, _at, first, out metadata))
			{
				return false;
			}
		}

		// getSection: the first node's level is the column level, and a node below it is a card only as the last node.
		if (_nodes.Count > 0 && _nodes[^1].Indent < _nodes[0].Indent)
		{
			return FailDb(first, $"Items without section detected, found section (\"{KanbanData.AddedLabel(_nodes[^1])}\")");
		}

		var node = new KanbanNode(level, id, description) { Shape = shape, Metadata = metadata };

		// A text in quotes and a block may go on for more lines.
		above = _annotations.Through(above, Current.Start - 1, AnnotationWords.FirstStatement);
		if (above.Count > 0)
		{
			node.Annotations = above;
		}

		_nodes.Add(node);
		_guard.Elements(_nodes.Count, _cursor);
		return true;
	}

	/// <summary><c>getType</c>: the shape of a node's start delimiter, and of its end after <c>(</c>.</summary>
	private static KanbanNodeShape ShapeOf(ReadOnlySpan<char> start, ReadOnlySpan<char> end) => start switch
	{
		"[" => KanbanNodeShape.Rect,
		"(" => end is ")" ? KanbanNodeShape.RoundedRect : KanbanNodeShape.Cloud,
		"((" => KanbanNodeShape.Circle,
		")" => KanbanNodeShape.Cloud,
		"))" => KanbanNodeShape.Bang,
		"{{" => KanbanNodeShape.Hexagon,
		_ => KanbanNodeShape.Default,
	};

	/// <summary>
	/// The <c>@{ }</c> block of <c>addNode</c>, read as js-yaml's <c>JSON_SCHEMA</c> reads it: as a flow mapping when it
	/// is one line, and as a block document when it holds a line break. It fails where <c>addNode</c> throws: on YAML
	/// js-yaml refuses, on an empty document, whose <c>shape</c> it reads, and on a <c>shape</c> that is not a lowercase
	/// string without <c>_</c>. The keys the db reads are kept when their value is truthy.
	/// </summary>
	private bool ReadMetadata(int start, int end, KanbanToken node, out KanbanMetadata? metadata)
	{
		metadata = null;
		_scratch.Truncate(0);
		var multiline = false;
		for (var i = start; i < end; i++)
		{
			var token = _tokens[i];
			var piece = token.Text(_text);
			if (token.Kind == Kind.ShapeDataString)
			{
				AppendWithBreaks(piece);
			}
			else if (token.Kind == Kind.ShapeData)
			{
				multiline |= piece.Contains('\n');
				_scratch.AddRange(piece);
			}
		}

		// The YAML reads the text with mermaid.js's entity placeholders in it, so the # of an entity is not a comment.
		var data = _scratch.AsSpan();
		var yaml = new PooledChars(data.Length + 4);
		MermaidValue? value;
		try
		{
			if (multiline)
			{
				yaml.AddRange(data);
				yaml.Add('\n');
			}
			else
			{
				yaml.AddRange("{\n");
				yaml.AddRange(data);
				yaml.AddRange("\n}");
			}

			if (multiline && IsEmptyYaml(yaml.AsSpan()))
			{
				return FailDb(node, "Cannot read properties of undefined (reading 'shape')");
			}

			var diagnostics = new List<MermaidDiagnostic>();
			value = YamlReader.Read(yaml.AsSpan(), diagnostics, _context.Limits, checkpoint: _guard.Checkpoint);
			if (value is null)
			{
				return FailDb(node, diagnostics.Count > 0 ? diagnostics[0].Message : "The @{ } block is not valid YAML.");
			}
		}
		finally
		{
			yaml.Dispose();
		}

		if (value.Kind == MermaidValueKind.Null)
		{
			return FailDb(node, "Cannot read properties of null (reading 'shape')");
		}

		if (value.Kind != MermaidValueKind.Mapping)
		{
			metadata = new KanbanMetadata();
			return true;
		}

		if (value["shape"] is { } shape && PreambleParser.IsTruthy(shape))
		{
			if (shape.Kind != MermaidValueKind.String)
			{
				return FailDb(node, "doc.shape.toLowerCase is not a function");
			}

			var name = shape.String;
			if (!string.Equals(name, name.ToLowerInvariant(), StringComparison.Ordinal) || name.Contains('_', StringComparison.Ordinal))
			{
				return FailDb(node, $"No such shape: {name}. Shape names should be lowercase.");
			}
		}

		metadata = new KanbanMetadata
		{
			Label = Key(value, "label"),
			Icon = Key(value, "icon"),
			Assigned = Key(value, "assigned"),
			Ticket = Key(value, "ticket"),
			Priority = Key(value, "priority"),
		};
		return true;
	}

	/// <summary>A key's value as JavaScript's <c>String</c> gives it, or <c>null</c> when it is missing or falsy.</summary>
	private static string? Key(MermaidValue data, string key)
	{
		if (data[key] is not { } value || !PreambleParser.IsTruthy(value))
		{
			return null;
		}

		var text = PreambleParser.ToJsString(value);
		return FlowchartText.HasPlaceholder(text) ? Restored(text) : text;
	}

	/// <summary>Whether js-yaml loads the text as no document, which <c>yaml.load</c> returns as <c>undefined</c>.</summary>
	private static bool IsEmptyYaml(ReadOnlySpan<char> yaml)
	{
		foreach (var range in yaml.Split('\n'))
		{
			var line = yaml[range];
			var start = 0;
			while (start < line.Length && PreambleParser.IsSpace(line[start]))
			{
				start++;
			}

			if (start < line.Length && line[start] != '#')
			{
				return false;
			}
		}

		return true;
	}

	/// <summary>The <c>&lt;shapeDataStr&gt;</c> rule's <c>yytext.replace(/\n\s*/g, "&lt;br/&gt;")</c>.</summary>
	private void AppendWithBreaks(ReadOnlySpan<char> piece)
	{
		int at;
		while ((at = piece.IndexOf('\n')) >= 0)
		{
			_scratch.AddRange(piece[..at]);
			_scratch.AddRange("<br/>");
			var next = at + 1;
			while (next < piece.Length && PreambleParser.IsSpace(piece[next]))
			{
				next++;
			}

			piece = piece[next..];
		}

		_scratch.AddRange(piece);
	}

	/// <summary>An id, interned, with mermaid.js's entity placeholders turned back into the source's text.</summary>
	private string Id(ReadOnlySpan<char> text) =>
		FlowchartText.HasPlaceholder(text) ? _strings[_strings.GetOrAdd(Restored(text))] : _strings[_strings.GetOrAdd(text)];

	/// <summary>Text, with mermaid.js's entity placeholders turned back into the source's text.</summary>
	private static string Plain(ReadOnlySpan<char> text) => FlowchartText.HasPlaceholder(text) ? Restored(text) : text.ToString();

	private static string Restored(ReadOnlySpan<char> text)
	{
		var restored = new PooledChars(text.Length);
		try
		{
			FlowchartText.Restore(text, ref restored);
			return restored.AsSpan().ToString();
		}
		finally
		{
			restored.Dispose();
		}
	}

	private bool Fail(string expected)
	{
		if (_expected is null && _dbError is null)
		{
			_errorAt = _at;
			_expected = expected;
		}

		return false;
	}

	/// <summary>Fails with what an action of <c>kanbanDb.ts</c> throws, at the statement's first token.</summary>
	private bool FailDb(KanbanToken at, string message)
	{
		if (_expected is null && _dbError is null)
		{
			_errorAt = _at;
			for (var i = 0; i < _tokens.Length; i++)
			{
				var token = _tokens[i];
				if (token.Kind == at.Kind && token.Start == at.Start && token.Length == at.Length)
				{
					_errorAt = i;
					break;
				}
			}

			_dbError = message;
		}

		return false;
	}

	private readonly void Report(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		var token = _tokens[Math.Min(_errorAt, _tokens.Length - 1)];
		var offset = Math.Min(token.Start, _text.Length);
		var (line, column) = TextPosition.Of(_text, offset);
		var (bodyLine, _) = TextPosition.Of(source, context.BodyStart);
		var message = _dbError
			?? (token.Kind == Kind.Error
				? string.Create(CultureInfo.InvariantCulture, $"Lexical error on line {line}. Unrecognized text.\n{Excerpt(offset)}")
				: string.Create(
					CultureInfo.InvariantCulture,
					$"Parse error on line {line}:\n{Excerpt(offset)}\nExpecting {_expected}, got '{token.Kind}'"));
		context.AddError(message, line + bodyLine - 1, column, DiagramParseContext.TokenLength(_text, offset, token.Length));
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
