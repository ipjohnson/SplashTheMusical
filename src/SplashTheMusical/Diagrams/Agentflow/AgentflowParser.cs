// Upstream grammar: packages/mermaid/src/diagrams/agentflow/parser/agentflow.jison
using System.Globalization;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;
using Kind = SplashTheMusical.Diagrams.Agentflow.AgentflowTokenKind;

namespace SplashTheMusical.Diagrams.Agentflow;

/// <summary>
/// The parser of <c>agentflow.jison</c> at mermaid 12.3.0, with the actions of <c>agentflowDb.ts</c>. It reads the
/// tokens of <see cref="AgentflowLexer"/> by recursive descent over the grammar:
/// <code>
/// start: graphConfig document
/// graphConfig: (SPACE | NEWLINE | COMMENT)* GRAPH (NODIR | DIR FirstStmtSeparator)
/// line: statement | COMMENT | SEMI | NEWLINE | SPACE | EOF
/// statement: vertexStatement separator | styleStatement separator | linkStyleStatement separator
///     | classDefStatement separator | classStatement separator | clickStatement separator
///     | flow SPACE textNoTags (SQS text SQE)? shapeData? separator document end | flow separator document end
///     | global separator document end | connector SPACE textNoTags (SQS text SQE)? shapeData? separator
///     | direction | acc_title acc_title_value | acc_descr acc_descr_value | acc_descr_multiline_value
/// separator: NEWLINE | SEMI | EOF | COMMENT
/// vertexStatement: node (shapeData | spaceList)? (link node (shapeData | spaceList)?)*
/// node: styledVertex (shapeData? spaceList AMP spaceList styledVertex)*
/// </code>
/// The actions run in the order jison reduces the rules, so a node's <c>@{ }</c> block applies after the vertex it
/// follows, and an edge is added after the nodes at both ends. The actions that throw in mermaid.js, such as an unknown
/// shape, a <c>@{ }</c> block that is not YAML or a <c>linkStyle</c> index past the last edge, refuse the source.
/// </summary>
internal ref struct AgentflowParser
{
	private const string Clickable = "clickable";

	// The stack buffer an edge or flow id is written into before it is interned. A longer edge id is made as a string.
	private const int IdBufferLength = 128;

	private readonly ReadOnlySpan<char> _text;
	private readonly ReadOnlySpan<AgentflowToken> _tokens;
	private readonly DiagramParseContext _context;
	private readonly AgentflowDocument _document;
	private ResourceGuard _guard;
	private SourceCursor _cursor;
	private int _at;
	private string? _error;
	private int _errorAt;
	private bool _expected;

	// Every id the parse meets, with what it names: a node, the first edge with that id, a flow, the flow that holds it,
	// the stamp of the last member list it was seen in, and whether a global block holds it.
	private PooledStringTable _ids;
	private PooledInts _nodeOf;
	private PooledInts _edgeOf;
	private PooledInts _flowOf;
	private PooledInts _memberOf;
	private PooledInts _seenIn;
	private PooledList<bool> _global;
	private PooledInts _firstEdgeFrom;
	private PooledInts _nextEdgeFrom;
	private PooledInts _edgeEndIds;

	private PooledList<AgentflowNode> _nodes;
	private PooledList<AgentflowEdge> _edges;
	private PooledList<AgentflowFlow> _flows;
	private PooledList<AgentflowClass> _classes;
	private PooledStringTable _classIds;
	private PooledList<KeyValuePair<string, string>> _tooltips;

	// The member lists of the open blocks, one frame per flow or global block, and each frame's last direction.
	private PooledList<string> _members;
	private PooledInts _frames;
	private PooledList<string?> _frameDirections;

	// The node ids of the vertex statement being read, and where each of its node groups starts.
	private PooledList<string> _statementIds;
	private PooledInts _groups;

	private PooledChars _scratch;
	private int _flowCount;
	private int _stamp;

	private AgentflowParser(ReadOnlySpan<char> text, ReadOnlySpan<AgentflowToken> tokens, DiagramParseContext context, AgentflowDocument document)
	{
		_text = text;
		_tokens = tokens;
		_context = context;
		_document = document;
		_guard = ResourceGuard.Start(text, context);
		_cursor = new SourceCursor(text);
	}

	public static AgentflowDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		var body = source[context.BodyStart..];
		var text = new PooledChars(body.Length + 16);
		var tokens = new PooledList<AgentflowToken>(64);
		try
		{
			// Diagram.fromText parses the source with its comments unless that is longer than maxTextSize.
			FlowchartText.Prepare(body, ref text, keepComments: body.Length <= MaxTextSize);
			var lexError = AgentflowLexer.Lex(text.AsSpan(), ref tokens);
			if (lexError >= 0)
			{
				tokens.Add(new AgentflowToken(Kind.Error, lexError, 0));
				tokens.Add(new AgentflowToken(Kind.End, text.Count, 0));
			}

			var document = new AgentflowDocument();
			var parser = new AgentflowParser(text.AsSpan(), tokens.AsSpan(), context, document);
			try
			{
				if (parser.ParseStart() && parser.Finish())
				{
					return document;
				}

				parser.Report(source, context.BodyStart);
				return null;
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

	/// <summary>mermaid.js's default <c>maxTextSize</c>.</summary>
	private const int MaxTextSize = 50000;

	private void Dispose()
	{
		_ids.Dispose();
		_nodeOf.Dispose();
		_edgeOf.Dispose();
		_flowOf.Dispose();
		_memberOf.Dispose();
		_seenIn.Dispose();
		_global.Dispose();
		_firstEdgeFrom.Dispose();
		_nextEdgeFrom.Dispose();
		_edgeEndIds.Dispose();
		_nodes.Dispose();
		_edges.Dispose();
		_flows.Dispose();
		_classes.Dispose();
		_classIds.Dispose();
		_tooltips.Dispose();
		_members.Dispose();
		_frames.Dispose();
		_frameDirections.Dispose();
		_statementIds.Dispose();
		_groups.Dispose();
		_scratch.Dispose();
	}

	private readonly AgentflowToken Token => _tokens[_at];

	private readonly Kind Peek => _tokens[_at].Kind;

	private readonly ReadOnlySpan<char> TextOf(AgentflowToken token) => _text.Slice(token.Start, Math.Max(token.Length, 0));

	// ---- Grammar ----

	private bool ParseStart()
	{
		while (Peek is Kind.Space or Kind.NewLine or Kind.Comment)
		{
			_at++;
		}

		if (Peek != Kind.Graph)
		{
			return Fail("'GRAPH'");
		}

		_at++;
		if (Peek == Kind.NoDir)
		{
			_at++;
			_document.Direction = "TB";
		}
		else if (Peek == Kind.Dir)
		{
			var direction = TextOf(Token);
			_at++;
			if (Peek is Kind.Semi or Kind.NewLine or Kind.Comment)
			{
				_at++;
			}
			else if (Peek == Kind.Space)
			{
				SkipSpaces();
				if (Peek != Kind.NewLine)
				{
					return Fail("'NEWLINE'");
				}

				_at++;
			}
			else
			{
				return Fail("'SEMI', 'NEWLINE', 'SPACE', 'COMMENT'");
			}

			_document.Direction = NormalizeDirection(direction);
		}
		else
		{
			return Fail("'NODIR', 'DIR'");
		}

		if (!ParseDocument(0))
		{
			return false;
		}

		return Peek == Kind.End || Fail("'EOF'");
	}

	/// <summary>Lines up to the end of the input, or up to <c>end</c> inside a block.</summary>
	private bool ParseDocument(int depth)
	{
		while (true)
		{
			switch (Peek)
			{
				case Kind.End:
					return depth == 0 || Fail("'end'");
				case Kind.EndKeyword:
					return depth > 0 || Fail("a statement");
				case Kind.Semi:
					AddMember(";", depth);
					_at++;
					continue;
				case Kind.NewLine or Kind.Space or Kind.Eof or Kind.Comment:
					_at++;
					continue;
			}

			if (!ParseStatement(depth))
			{
				return false;
			}

			_cursor.Advance(Math.Min(Token.Start, _text.Length) - _cursor.Position);
			_guard.Statement(_cursor);
		}
	}

	private bool ParseStatement(int depth)
	{
		switch (Peek)
		{
			case Kind.Style:
				return ParseStyle() && Separator();
			case Kind.LinkStyle:
				return ParseLinkStyle() && Separator();
			case Kind.ClassDef:
				return ParseClassDef() && Separator();
			case Kind.Class:
				return ParseClass() && Separator();
			case Kind.Click:
				return ParseClick() && Separator();
			case Kind.Flow:
				return ParseFlow(depth);
			case Kind.Global:
				return ParseGlobal(depth);
			case Kind.Connector:
				return ParseConnector(depth);
			case Kind.DirectionTb or Kind.DirectionBt or Kind.DirectionRl or Kind.DirectionLr or Kind.DirectionTd:
				if (depth > 0)
				{
					_frameDirections[_frameDirections.Count - 1] = Peek switch
					{
						Kind.DirectionTb => "TB",
						Kind.DirectionBt => "BT",
						Kind.DirectionRl => "RL",
						Kind.DirectionLr => "LR",
						_ => "TD",
					};
				}

				_at++;
				return true;
			case Kind.AccTitle:
				_at++;
				if (Peek != Kind.AccTitleValue)
				{
					return Fail("'acc_title_value'");
				}

				_document.AccessibilityTitle = MakeString(TrimJs(TextOf(Token)));
				AddMember(_document.AccessibilityTitle, depth);
				_at++;
				return true;
			case Kind.AccDescr:
				_at++;
				if (Peek != Kind.AccDescrValue)
				{
					return Fail("'acc_descr_value'");
				}

				_document.AccessibilityDescription = MakeString(TrimJs(TextOf(Token)));
				AddMember(_document.AccessibilityDescription, depth);
				_at++;
				return true;
			case Kind.AccDescrMultilineValue:
				_document.AccessibilityDescription = MakeString(TrimJs(TextOf(Token)));
				AddMember(_document.AccessibilityDescription, depth);
				_at++;
				return true;
			default:
				return ParseVertexStatement(depth) && Separator();
		}
	}

	private bool Separator()
	{
		if (Peek is Kind.NewLine or Kind.Semi or Kind.Eof or Kind.Comment)
		{
			_at++;
			return true;
		}

		return Fail("'NEWLINE', 'SEMI', 'EOF', 'COMMENT'");
	}

	private void SkipSpaces()
	{
		while (Peek == Kind.Space)
		{
			_at++;
		}
	}

	private static bool IsShapeData(Kind kind) => kind is Kind.ShapeDataStart or Kind.ShapeData or Kind.ShapeDataString;

	private static bool IsLinkStart(Kind kind) => kind is Kind.Link or Kind.StartLink or Kind.LinkId;

	/// <summary>
	/// <c>vertexStatement</c>. A node with a <c>@{ }</c> block takes no space after it, because agentflow has no
	/// <c>node shapeData spaceList</c> rule.
	/// </summary>
	private bool ParseVertexStatement(int depth)
	{
		_statementIds.Truncate(0);
		_groups.Truncate(0);
		if (!ParseNode())
		{
			return false;
		}

		if (IsShapeData(Peek))
		{
			if (!ApplyShapeData(_statementIds[_statementIds.Count - 1], ReadShapeDataRange()))
			{
				return false;
			}
		}
		else
		{
			SkipSpaces();
		}

		while (IsLinkStart(Peek))
		{
			if (!ParseLink(out var link))
			{
				return false;
			}

			var previous = _groups[_groups.Count - 1];
			if (!ParseNode())
			{
				return false;
			}

			var shapeData = IsShapeData(Peek);
			if (shapeData && !ApplyShapeData(_statementIds[_statementIds.Count - 1], ReadShapeDataRange()))
			{
				return false;
			}

			var current = _groups[_groups.Count - 1];
			AddLink(previous, current, _statementIds.Count, link);
			if (!shapeData)
			{
				SkipSpaces();
			}
		}

		if (depth > 0)
		{
			// The statement's value is its last node group, then the groups before it, newest first.
			var end = _statementIds.Count;
			for (var group = _groups.Count - 1; group >= 0; group--)
			{
				var start = _groups[group];
				for (var i = start; i < end; i++)
				{
					AddMember(_statementIds[i], depth);
				}

				end = start;
			}
		}

		return true;
	}

	/// <summary><c>node</c>: one group of nodes joined by <c>&amp;</c>, appended to the statement's ids.</summary>
	private bool ParseNode()
	{
		_groups.Add(_statementIds.Count);
		if (!ParseStyledVertex(out var id))
		{
			return false;
		}

		_statementIds.Add(id);
		while (true)
		{
			var save = _at;
			var shapeData = (Start: -1, End: -1);
			if (IsShapeData(Peek))
			{
				shapeData = ReadShapeDataRange();
			}

			if (Peek != Kind.Space)
			{
				_at = save;
				return true;
			}

			SkipSpaces();
			if (Peek != Kind.Amp)
			{
				_at = save;
				return true;
			}

			_at++;
			if (Peek != Kind.Space)
			{
				return Fail("'SPACE'");
			}

			SkipSpaces();
			if (!ParseStyledVertex(out var next))
			{
				return false;
			}

			if (shapeData.Start >= 0 && !ApplyShapeData(_statementIds[_statementIds.Count - 1], shapeData))
			{
				return false;
			}

			_statementIds.Add(next);
		}
	}

	private bool ParseStyledVertex(out string id)
	{
		if (!ParseVertex(out id))
		{
			return false;
		}

		if (Peek == Kind.StyleSeparator)
		{
			_at++;
			if (!ParseIdString(out var className))
			{
				return false;
			}

			SetClass(id, className);
		}

		return true;
	}

	private bool ParseVertex(out string id)
	{
		if (!ParseIdString(out id))
		{
			return false;
		}

		string shape;
		Kind close;
		switch (Peek)
		{
			case Kind.Sqs:
				(shape, close) = ("square", Kind.Sqe);
				break;
			case Kind.DoubleCircleStart:
				(shape, close) = ("doublecircle", Kind.DoubleCircleEnd);
				break;
			case Kind.Ps when _tokens[_at + 1].Kind == Kind.Ps:
				_at++;
				(shape, close) = ("circle", Kind.Pe);
				break;
			case Kind.Ps:
				(shape, close) = ("round", Kind.Pe);
				break;
			case Kind.EllipseStart:
				(shape, close) = ("ellipse", Kind.EllipseEnd);
				break;
			case Kind.StadiumStart:
				(shape, close) = ("stadium", Kind.StadiumEnd);
				break;
			case Kind.SubroutineStart:
				(shape, close) = ("subroutine", Kind.SubroutineEnd);
				break;
			case Kind.CylinderStart:
				(shape, close) = ("cylinder", Kind.CylinderEnd);
				break;
			case Kind.DiamondStart when _tokens[_at + 1].Kind == Kind.DiamondStart:
				_at++;
				(shape, close) = ("hexagon", Kind.DiamondStop);
				break;
			case Kind.DiamondStart:
				(shape, close) = ("diamond", Kind.DiamondStop);
				break;
			case Kind.TagEnd:
				(shape, close) = ("odd", Kind.Sqe);
				break;
			case Kind.TrapStart:
				(shape, close) = ("trapezoid", Kind.TrapEnd);
				break;
			case Kind.InvTrapStart:
				(shape, close) = ("inv_trapezoid", Kind.InvTrapEnd);
				break;
			case Kind.VertexWithPropsStart:
				_at++;
				if (Peek != Kind.NodeString)
				{
					return Fail("'NODE_STRING'");
				}

				_at++;
				if (Peek != Kind.Colon)
				{
					return Fail("'COLON'");
				}

				_at++;
				if (Peek != Kind.NodeString)
				{
					return Fail("'NODE_STRING'");
				}

				_at++;
				if (Peek != Kind.Pipe)
				{
					return Fail("'PIPE'");
				}

				(shape, close) = ("rect", Kind.Sqe);
				break;
			default:
				AddVertex(id);
				return true;
		}

		_at++;
		if (!ParseText(out var label, out var labelType))
		{
			return false;
		}

		if (shape is "trapezoid" or "inv_trapezoid")
		{
			// [/text\] and [\text/] close with the other slash.
			if (Peek == (shape == "trapezoid" ? Kind.InvTrapEnd : Kind.TrapEnd))
			{
				(shape, close) = shape == "trapezoid" ? ("lean_right", Kind.InvTrapEnd) : ("lean_left", Kind.TrapEnd);
			}
		}

		if (Peek != close)
		{
			return Fail("'" + Name(close) + "'");
		}

		_at++;
		if (shape is "circle" or "hexagon")
		{
			if (Peek != close)
			{
				return Fail("'" + Name(close) + "'");
			}

			_at++;
		}

		AddVertex(id, label, labelType, shape);
		return true;
	}

	private static bool IsIdStringToken(Kind kind) =>
		kind is Kind.Num or Kind.NodeString or Kind.Down or Kind.Minus or Kind.Default or Kind.Comma or Kind.Colon or Kind.Amp
			or Kind.Brkt or Kind.Mult or Kind.UnicodeText;

	private static bool IsAlphaNumToken(Kind kind) =>
		kind is Kind.Num or Kind.UnicodeText or Kind.NodeString or Kind.Dir or Kind.Down or Kind.Minus or Kind.Comma or Kind.Colon
			or Kind.Amp or Kind.Brkt or Kind.Mult;

	private static bool IsTextToken(Kind kind) => kind is Kind.Text or Kind.TagStart or Kind.TagEnd or Kind.UnicodeText;

	private static bool IsEdgeTextToken(Kind kind) => kind is Kind.EdgeText or Kind.UnicodeText;

	private static bool IsTextNoTagsToken(Kind kind) =>
		kind is Kind.Num or Kind.NodeString or Kind.Space or Kind.Minus or Kind.Amp or Kind.UnicodeText or Kind.Colon or Kind.Mult
			or Kind.Brkt or Kind.Style or Kind.LinkStyle or Kind.ClassDef or Kind.Class or Kind.Click or Kind.Graph or Kind.Dir
			or Kind.Flow or Kind.Connector or Kind.Global or Kind.EndKeyword or Kind.Down or Kind.Up or Kind.StartLink;

	/// <summary><c>idString</c>: adjacent id tokens, which the lexer leaves touching, so the id is one slice of the text.</summary>
	private bool ParseIdString(out string id)
	{
		id = "";
		if (!IsIdStringToken(Peek))
		{
			return Fail("an id");
		}

		var start = Token.Start;
		while (IsIdStringToken(Peek))
		{
			_at++;
		}

		id = Intern(_text[start.._tokens[_at - 1].End]);
		return true;
	}

	private bool ParseAlphaNum(out string value)
	{
		value = "";
		if (!IsAlphaNumToken(Peek))
		{
			return Fail("'ALPHA_NUM'");
		}

		var start = Token.Start;
		while (IsAlphaNumToken(Peek))
		{
			_at++;
		}

		value = _text[start.._tokens[_at - 1].End].ToString();
		return true;
	}

	/// <summary>
	/// <c>text</c>, <c>edgeText</c> or <c>textNoTags</c>: a string, a Markdown string or a token the rule allows, then
	/// more tokens it allows. The pieces are joined into the scratch buffer.
	/// </summary>
	private bool ReadText(Func<Kind, bool> allowed, AgentflowLabelType stringType, out AgentflowLabelType type)
	{
		_scratch.Truncate(0);
		switch (Peek)
		{
			case Kind.Str:
				type = stringType;
				break;
			case Kind.MdStr:
				type = AgentflowLabelType.Markdown;
				break;
			case var kind when allowed(kind):
				type = AgentflowLabelType.Text;
				break;
			default:
				type = AgentflowLabelType.Text;
				return Fail("text");
		}

		_scratch.AddRange(TextOf(Token));
		_at++;
		while (allowed(Peek))
		{
			_scratch.AddRange(TextOf(Token));
			_at++;
		}

		return true;
	}

	private bool ParseText(out string text, out AgentflowLabelType type)
	{
		text = "";
		if (!ReadText(IsTextToken, AgentflowLabelType.String, out type))
		{
			return false;
		}

		text = Label(_scratch.AsSpan());
		return true;
	}

	private readonly struct LinkInfo(AgentflowEdgeKind kind, int length, string? id, string? label, AgentflowLabelType labelType)
	{
		public AgentflowEdgeKind Kind { get; } = kind;

		public int Length { get; } = length;

		public string? Id { get; init; } = id;

		public string? Label { get; init; } = label;

		public AgentflowLabelType LabelType { get; init; } = labelType;
	}

	private bool ParseLink(out LinkInfo link)
	{
		link = default;
		string? id = null;
		if (Peek == Kind.LinkId)
		{
			id = TextOf(Token).ToString();
			_at++;
		}

		if (Peek == Kind.Link)
		{
			link = DestructLink(TextOf(Token)) with { Id = id };
			_at++;
			if (Peek == Kind.Pipe)
			{
				_at++;
				if (!ParseText(out var label, out var type))
				{
					return false;
				}

				if (Peek != Kind.Pipe)
				{
					return Fail("'PIPE'");
				}

				_at++;
				link = link with { Label = label, LabelType = type };
				if (Peek == Kind.Space)
				{
					_at++;
				}
			}

			return true;
		}

		if (Peek != Kind.StartLink)
		{
			return Fail("'LINK', 'START_LINK'");
		}

		_at++;
		if (!ReadText(IsEdgeTextToken, AgentflowLabelType.String, out var edgeType))
		{
			return false;
		}

		var edgeLabel = Label(_scratch.AsSpan());
		if (Peek != Kind.Link)
		{
			return Fail("'LINK'");
		}

		// The start link carries only a normal stroke, and the links that end edge text are -->, --x and their longer forms.
		link = DestructLink(TextOf(Token)) with { Id = id, Label = edgeLabel, LabelType = edgeType };
		_at++;
		return true;
	}

	/// <summary><c>destructEndLink</c> and <c>computeEdgeSemantic</c>: the operator's meaning and length.</summary>
	private static LinkInfo DestructLink(ReadOnlySpan<char> link)
	{
		var text = TrimJs(link);
		return text[^1] switch
		{
			'>' => new LinkInfo(AgentflowEdgeKind.Sequence, text.Length - 2, null, null, default),
			'x' => new LinkInfo(AgentflowEdgeKind.Failure, text.Length - 2, null, null, default),
			_ => new LinkInfo(AgentflowEdgeKind.Reference, text.Count('.'), null, null, default),
		};
	}

	private (int Start, int End) ReadShapeDataRange()
	{
		var start = _at;
		while (IsShapeData(Peek))
		{
			_at++;
		}

		return (start, _at);
	}

	private bool ParseStyle()
	{
		_at++;
		if (Peek != Kind.Space)
		{
			return Fail("'SPACE'");
		}

		_at++;
		if (!ParseIdString(out var id))
		{
			return false;
		}

		if (Peek != Kind.Space)
		{
			return Fail("'SPACE'");
		}

		_at++;
		var styles = new PooledList<string>(4);
		try
		{
			if (!ParseStyles(ref styles))
			{
				return false;
			}

			var index = AddVertex(id);
			if (index >= 0)
			{
				foreach (var style in styles.AsSpan())
				{
					_nodes[index].Styles.Add(Restored(style));
				}
			}

			return true;
		}
		finally
		{
			styles.Dispose();
		}
	}

	private static bool IsStyleComponent(Kind kind) =>
		kind is Kind.Num or Kind.NodeString or Kind.Colon or Kind.Space or Kind.Brkt or Kind.Style;

	private bool ParseStyles(ref PooledList<string> styles)
	{
		while (true)
		{
			if (!IsStyleComponent(Peek))
			{
				return Fail("a style");
			}

			var start = Token.Start;
			while (IsStyleComponent(Peek))
			{
				_at++;
			}

			styles.Add(_text[start.._tokens[_at - 1].End].ToString());
			if (Peek != Kind.Comma)
			{
				return true;
			}

			_at++;
		}
	}

	private bool ParseLinkStyle()
	{
		_at++;
		if (Peek != Kind.Space)
		{
			return Fail("'SPACE'");
		}

		_at++;
		var positions = new PooledInts(4);
		var styles = new PooledList<string>(4);
		try
		{
			// -1 stands for `default`, and -2 for a number that is not an index of the edges array.
			if (Peek == Kind.Default)
			{
				positions.Add(-1);
				_at++;
			}
			else
			{
				while (true)
				{
					if (Peek != Kind.Num)
					{
						return Fail("'NUM'");
					}

					positions.Add(EdgeIndex(TextOf(Token)));
					_at++;
					if (Peek != Kind.Comma)
					{
						break;
					}

					_at++;
				}
			}

			if (Peek != Kind.Space)
			{
				return Fail("'SPACE'");
			}

			_at++;
			if (Peek == Kind.Interpolate)
			{
				_at++;
				if (Peek != Kind.Space)
				{
					return Fail("'SPACE'");
				}

				_at++;
				if (!ParseAlphaNum(out var curve))
				{
					return false;
				}

				if (!UpdateInterpolate(positions.AsSpan(), curve))
				{
					return false;
				}

				if (Peek != Kind.Space)
				{
					return true;
				}

				_at++;
			}

			return ParseStyles(ref styles) && UpdateEdgeStyles(positions.AsSpan(), styles.AsSpan());
		}
		finally
		{
			positions.Dispose();
			styles.Dispose();
		}
	}

	private bool ParseClassDef()
	{
		_at++;
		if (Peek != Kind.Space)
		{
			return Fail("'SPACE'");
		}

		_at++;
		if (!ParseIdString(out var ids))
		{
			return false;
		}

		if (Peek != Kind.Space)
		{
			return Fail("'SPACE'");
		}

		_at++;
		var styles = new PooledList<string>(4);
		try
		{
			if (!ParseStyles(ref styles))
			{
				return false;
			}

			AddClass(ids, styles.AsSpan());
			return true;
		}
		finally
		{
			styles.Dispose();
		}
	}

	private bool ParseClass()
	{
		_at++;
		if (Peek != Kind.Space)
		{
			return Fail("'SPACE'");
		}

		_at++;
		if (!ParseIdString(out var ids))
		{
			return false;
		}

		if (Peek != Kind.Space)
		{
			return Fail("'SPACE'");
		}

		_at++;
		if (!ParseIdString(out var className))
		{
			return false;
		}

		SetClass(ids, className);
		return true;
	}

	private bool ParseClick()
	{
		var ids = TextOf(Token);
		_at++;
		string? tooltip = null;
		switch (Peek)
		{
			case Kind.CallbackName:
				_at++;
				if (Peek == Kind.CallbackArgs)
				{
					_at++;
				}

				if (Peek == Kind.Space && _tokens[_at + 1].Kind == Kind.Str)
				{
					tooltip = TextOf(_tokens[_at + 1]).ToString();
					_at += 2;
				}

				SetClass(ids.ToString(), Clickable);
				break;
			case Kind.Href or Kind.Str:
				if (Peek == Kind.Href)
				{
					_at++;
					if (Peek != Kind.Str)
					{
						return Fail("'STR'");
					}
				}

				var link = TextOf(Token).ToString();
				_at++;
				string? target = null;
				if (Peek == Kind.Space && _tokens[_at + 1].Kind == Kind.Str)
				{
					tooltip = TextOf(_tokens[_at + 1]).ToString();
					_at += 2;
				}

				if (Peek == Kind.Space && _tokens[_at + 1].Kind == Kind.LinkTarget)
				{
					target = TextOf(_tokens[_at + 1]).ToString();
					_at += 2;
				}

				SetLink(ids, link, target);
				break;
			default:
				if (!ParseAlphaNum(out _))
				{
					return false;
				}

				if (Peek == Kind.Space && _tokens[_at + 1].Kind == Kind.Str)
				{
					tooltip = TextOf(_tokens[_at + 1]).ToString();
					_at += 2;
				}

				SetClass(ids.ToString(), Clickable);
				break;
		}

		if (tooltip is not null)
		{
			foreach (var range in ids.Split(','))
			{
				_tooltips.Add(new KeyValuePair<string, string>(Intern(ids[range]), tooltip));
			}
		}

		return true;
	}

	/// <summary>
	/// <c>flow SPACE textNoTags (SQS text SQE)? shapeData? separator document end</c> or <c>flow separator document end</c>.
	/// A flow with an id and no title has an empty title, and one without an id is <c>subGraphN</c> with a Markdown title.
	/// </summary>
	private bool ParseFlow(int depth)
	{
		_at++;
		string? id = null;
		var title = "";
		var titleType = AgentflowLabelType.Markdown;
		var shapeData = (Start: -1, End: -1);
		if (Peek == Kind.Space)
		{
			_at++;
			if (!ReadText(IsTextNoTagsToken, AgentflowLabelType.Text, out _))
			{
				return false;
			}

			id = MakeString(TrimJs(_scratch.AsSpan()));
			titleType = AgentflowLabelType.Text;
			if (Peek == Kind.Sqs)
			{
				_at++;
				if (!ReadText(IsTextToken, AgentflowLabelType.String, out titleType))
				{
					return false;
				}

				title = MakeString(TrimJs(_scratch.AsSpan()));
				if (Peek != Kind.Sqe)
				{
					return Fail("'SQE'");
				}

				_at++;
			}

			if (IsShapeData(Peek))
			{
				shapeData = ReadShapeDataRange();
			}
		}

		if (!Separator() || !ParseBlock(depth))
		{
			return false;
		}

		var frame = _frames[_frames.Count - 1];
		var direction = _frameDirections[_frameDirections.Count - 1];
		var flowId = AddFlow(id, title, titleType, frame, direction);
		CloseBlock();
		if (shapeData.Start >= 0 && !ApplyShapeData(flowId, shapeData))
		{
			return false;
		}

		AddMember(flowId, depth);
		return true;
	}

	/// <summary><c>global separator document end</c>: <c>addGlobal</c> takes the ids of the block out of every flow.</summary>
	private bool ParseGlobal(int depth)
	{
		_at++;
		if (!Separator() || !ParseBlock(depth))
		{
			return false;
		}

		var frame = _frames[_frames.Count - 1];
		foreach (var member in _members.AsSpan()[frame..])
		{
			var index = IdIndex(member);
			if (!_global[index])
			{
				_global[index] = true;
				_document.GlobalNodes.Add(_ids[index]);
			}
		}

		foreach (var flow in _flows.AsSpan())
		{
			for (var i = flow.Nodes.Count - 1; i >= 0; i--)
			{
				if (LookupFlag(flow.Nodes[i], ref _global))
				{
					flow.Nodes.RemoveAt(i);
				}
			}
		}

		CloseBlock();
		return true;
	}

	/// <summary>The document of a flow or global block, up to and through its <c>end</c>, as a new member frame.</summary>
	private bool ParseBlock(int depth)
	{
		_cursor.Advance(Math.Min(Token.Start, _text.Length) - _cursor.Position);
		_guard.Depth(depth + 1, _cursor);
		_frames.Add(_members.Count);
		_frameDirections.Add(null);
		if (!ParseDocument(depth + 1))
		{
			return false;
		}

		if (Peek != Kind.EndKeyword)
		{
			return Fail("'end'");
		}

		_at++;
		return true;
	}

	private void CloseBlock()
	{
		_members.Truncate(_frames[_frames.Count - 1]);
		_frames.Truncate(_frames.Count - 1);
		_frameDirections.Truncate(_frameDirections.Count - 1);
	}

	/// <summary><c>connector SPACE textNoTags (SQS text SQE)? shapeData? separator</c>.</summary>
	private bool ParseConnector(int depth)
	{
		_at++;
		if (Peek != Kind.Space)
		{
			return Fail("'SPACE'");
		}

		_at++;
		if (!ReadText(IsTextNoTagsToken, AgentflowLabelType.Text, out _))
		{
			return false;
		}

		var id = MakeString(TrimJs(_scratch.AsSpan()));
		var title = "";
		if (Peek == Kind.Sqs)
		{
			_at++;
			if (!ReadText(IsTextToken, AgentflowLabelType.String, out _))
			{
				return false;
			}

			title = MakeString(TrimJs(_scratch.AsSpan()));
			if (Peek != Kind.Sqe)
			{
				return Fail("'SQE'");
			}

			_at++;
		}

		if (id.Length > 0)
		{
			AddConnector(Intern(id), title);
		}

		if (IsShapeData(Peek) && !ApplyShapeData(id, ReadShapeDataRange()))
		{
			return false;
		}

		AddMember(id, depth);
		return Separator();
	}

	// ---- agentflowDb actions ----

	private int IdIndex(string id)
	{
		var index = _ids.GetOrAdd(id);
		while (_nodeOf.Count < _ids.Count)
		{
			_nodeOf.Add(-1);
			_edgeOf.Add(-1);
			_flowOf.Add(-1);
			_memberOf.Add(-1);
			_seenIn.Add(0);
			_global.Add(false);
			_firstEdgeFrom.Add(-1);
		}

		return index;
	}

	private string Intern(scoped ReadOnlySpan<char> id)
	{
		var index = _ids.GetOrAdd(id);
		IdIndex(_ids[index]);
		return _ids[index];
	}

	private string Intern(string id)
	{
		var index = _ids.GetOrAdd(id);
		IdIndex(_ids[index]);
		return _ids[index];
	}

	private readonly int LookupIndex(ReadOnlySpan<char> id, ref readonly PooledInts table) =>
		_ids.TryGetIndex(id, out var index) ? table[index] : -1;

	private readonly bool LookupFlag(ReadOnlySpan<char> id, ref readonly PooledList<bool> table) =>
		_ids.TryGetIndex(id, out var index) && table[index];

	/// <summary>
	/// <c>addVertex</c> without a <c>@{ }</c> block: the node, unless the id is blank, <c>connectors</c> or an edge's.
	/// Returns the node's index, or -1.
	/// </summary>
	private int AddVertex(string id)
	{
		if (IsBlank(id) || id == "connectors" || LookupIndex(id, ref _edgeOf) >= 0)
		{
			return -1;
		}

		var index = IdIndex(id);
		if (_nodeOf[index] < 0)
		{
			_nodeOf[index] = _nodes.Count;
			_nodes.Add(new AgentflowNode(_ids[index]));
			CheckElements();
		}

		return _nodeOf[index];
	}

	private void AddVertex(string id, string label, AgentflowLabelType labelType, string shape)
	{
		var index = AddVertex(id);
		if (index < 0)
		{
			return;
		}

		var node = _nodes[index];
		node.Label = label;
		node.LabelType = labelType;
		node.Shape = shape;
	}

	/// <summary>
	/// <c>addConnector</c>: a new connector takes the place of a node of the same id, and a title names it. A connector
	/// declared again keeps its title unless the new declaration has one.
	/// </summary>
	private void AddConnector(string id, string title)
	{
		var index = IdIndex(id);
		var existing = _nodeOf[index];
		if (existing >= 0 && _nodes[existing].IsConnector)
		{
			if (title.Length > 0)
			{
				_nodes[existing].Label = title;
			}

			return;
		}

		var connector = new AgentflowNode(id) { IsConnector = true, Label = title.Length > 0 ? title : id };
		if (existing >= 0)
		{
			_nodes[existing] = connector;
		}
		else
		{
			_nodeOf[index] = _nodes.Count;
			_nodes.Add(connector);
			CheckElements();
		}
	}

	/// <summary>
	/// <c>addVertex</c> with a <c>@{ }</c> block, read as js-yaml's <c>JSON_SCHEMA</c> reads it: as a flow mapping when
	/// it is one line, and as a block document when it holds a line break, where a block that does not load is read again
	/// without its line-trailing commas. It goes to the flow, the connector or the edge of that id when there is one.
	/// </summary>
	private bool ApplyShapeData(string id, (int Start, int End) tokens)
	{
		if (IsBlank(id))
		{
			return true;
		}

		_scratch.Truncate(0);
		var multiline = false;
		for (var i = tokens.Start; i < tokens.End; i++)
		{
			var token = _tokens[i];
			if (token.Kind == Kind.ShapeDataStart)
			{
				continue;
			}

			var piece = TextOf(token);
			if (token.Kind == Kind.ShapeDataString)
			{
				AppendWithBreaks(piece);
			}
			else
			{
				multiline |= piece.Contains('\n');
				_scratch.AddRange(piece);
			}
		}

		if (!LoadMetadata(multiline, out var value))
		{
			return false;
		}

		value = WithoutPrototypeKeys(value);
		var truthy = value.Kind is MermaidValueKind.Mapping or MermaidValueKind.Sequence || PreambleParser.IsTruthy(value);
		var authored = value.Kind == MermaidValueKind.Mapping && value["shape"] is { Kind: MermaidValueKind.String } shapeText ? shapeText.String : null;
		var flow = LookupIndex(id, ref _flowOf);
		if (flow >= 0 && truthy)
		{
			_flows[flow].Metadata = Merge(_flows[flow].Metadata, value);
			return true;
		}

		var existing = LookupIndex(id, ref _nodeOf);
		if (existing >= 0 && _nodes[existing].IsConnector && truthy)
		{
			_nodes[existing].Metadata = Merge(_nodes[existing].Metadata, value);
			return true;
		}

		if (id == "connectors")
		{
			return true;
		}

		var edge = LookupIndex(id, ref _edgeOf);
		if (edge >= 0)
		{
			var target = _edges[edge];
			if (value.Kind == MermaidValueKind.Mapping && value["curve"] is { } curve && curve.Kind != MermaidValueKind.Null)
			{
				target.Interpolate = Restored(PreambleParser.ToJsString(curve));
			}

			if (truthy)
			{
				target.Metadata = Merge(target.Metadata, value);
			}

			return true;
		}

		var index = AddVertex(id);
		if (index < 0 || !truthy)
		{
			return true;
		}

		var node = _nodes[index];

		node.Metadata = Merge(node.Metadata, value);
		if (value.Kind != MermaidValueKind.Mapping)
		{
			return true;
		}

		if (value["shape"] is { } shape && PreambleParser.IsTruthy(shape))
		{
			if (authored is null)
			{
				return Fail(null, $"No such shape: {PreambleParser.ToJsString(shape)}.");
			}

			if (!authored.Equals(authored.ToLowerInvariant(), StringComparison.Ordinal) || authored.Contains('_'))
			{
				return Fail(null, $"No such shape: {authored}. Shape names should be lowercase.");
			}

			var resolved = AgentflowShapes.Resolve(authored);
			if (!FlowchartShapes.IsValid(resolved))
			{
				return Fail(null, $"No such shape: {resolved}.");
			}

			node.Shape = resolved;
		}

		if (value["label"] is { } label && PreambleParser.IsTruthy(label))
		{
			node.Label = Restored(PreambleParser.ToJsString(label));
			node.LabelType = value["labelType"] is { Kind: MermaidValueKind.String } labelType
				? labelType.String switch
				{
					"string" => AgentflowLabelType.String,
					"text" => AgentflowLabelType.Text,
					_ => AgentflowLabelType.Markdown,
				}
				: AgentflowLabelType.Markdown;
		}

		return true;
	}

	/// <summary><c>yaml.load(…, { schema: JSON_SCHEMA }) ?? {}</c> of the block in the scratch buffer, with the retry without trailing commas.</summary>
	private bool LoadMetadata(bool multiline, out MermaidValue value)
	{
		var data = _scratch.AsSpan();
		var yaml = new PooledChars(data.Length + 4);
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

			var diagnostics = new List<MermaidDiagnostic>();
			if (TryReadYaml(yaml.AsSpan(), diagnostics, out value))
			{
				return true;
			}

			if (multiline)
			{
				yaml.Truncate(0);
				if (AgentflowMetadata.StripLineTrailingCommas(data, ref yaml) && TryReadYaml(yaml.AsSpan(), [], out value))
				{
					return true;
				}
			}

			return Fail(null, diagnostics.Count > 0 ? diagnostics[0].Message : "The @{ } block is not valid YAML.");
		}
		finally
		{
			yaml.Dispose();
		}
	}

	private bool TryReadYaml(ReadOnlySpan<char> yaml, List<MermaidDiagnostic> diagnostics, out MermaidValue value)
	{
		value = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal));
		if (IsEmptyYaml(yaml))
		{
			return true;
		}

		var read = YamlReader.Read(yaml, diagnostics, _context.Limits, checkpoint: _guard.Checkpoint);
		if (read is null)
		{
			return false;
		}

		if (read.Kind != MermaidValueKind.Null)
		{
			value = read;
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

	/// <summary>Whether js-yaml loads the text as no document, which <c>yaml.load</c> returns as <c>undefined</c>.</summary>
	private static bool IsEmptyYaml(ReadOnlySpan<char> yaml)
	{
		foreach (var range in yaml.Split('\n'))
		{
			var line = TrimJs(yaml[range]);
			if (!line.IsEmpty && line[0] != '#')
			{
				return false;
			}
		}

		return true;
	}

	/// <summary><c>stripPrototypeKeys</c>: <c>__proto__</c>, <c>constructor</c> and <c>prototype</c> out of every mapping.</summary>
	private static MermaidValue WithoutPrototypeKeys(MermaidValue value)
	{
		switch (value.Kind)
		{
			case MermaidValueKind.Mapping:
				if (!HoldsPrototypeKey(value))
				{
					return value;
				}

				var kept = new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal);
				foreach (var (key, entry) in value.Entries)
				{
					if (key is not "__proto__" and not "constructor" and not "prototype")
					{
						kept[key] = WithoutPrototypeKeys(entry);
					}
				}

				return MermaidValue.FromEntries(kept);
			case MermaidValueKind.Sequence:
				var items = new List<MermaidValue>(value.Items.Count);
				var any = false;
				foreach (var item in value.Items)
				{
					var clean = WithoutPrototypeKeys(item);
					any |= !ReferenceEquals(clean, item);
					items.Add(clean);
				}

				return any ? MermaidValue.FromItems(items) : value;
			default:
				return value;
		}
	}

	private static bool HoldsPrototypeKey(MermaidValue mapping)
	{
		foreach (var (key, entry) in mapping.Entries)
		{
			if (key is "__proto__" or "constructor" or "prototype" || !ReferenceEquals(WithoutPrototypeKeys(entry), entry))
			{
				return true;
			}
		}

		return false;
	}

	private static MermaidValue Merge(MermaidValue? existing, MermaidValue added)
	{
		if (added.Kind != MermaidValueKind.Mapping)
		{
			return existing ?? MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal));
		}

		if (existing is not { Kind: MermaidValueKind.Mapping })
		{
			return added;
		}

		var merged = new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal);
		foreach (var (key, entry) in existing.Entries)
		{
			merged[key] = entry;
		}

		foreach (var (key, entry) in added.Entries)
		{
			merged[key] = entry;
		}

		return MermaidValue.FromEntries(merged);
	}

	private string Restored(string text) => FlowchartText.HasPlaceholder(text) ? MakeString(text) : text;

	/// <summary><c>addLink</c>: an edge from every node of one group to every node of the next.</summary>
	private void AddLink(int startGroup, int endGroup, int endGroupEnd, LinkInfo link)
	{
		var id = link.Id;
		if (id is not null)
		{
			var at = id.IndexOf('@', StringComparison.Ordinal);
			id = at < 0 ? id : string.Concat(id.AsSpan(0, at), id.AsSpan(at + 1));
		}

		var lastStart = _statementIds[endGroup - 1];
		var firstEnd = _statementIds[endGroup];
		for (var s = startGroup; s < endGroup; s++)
		{
			for (var e = endGroup; e < endGroupEnd; e++)
			{
				var start = _statementIds[s];
				var end = _statementIds[e];
				AddSingleLink(start, end, link, start == lastStart && end == firstEnd ? id : null);
			}
		}
	}

	private void AddSingleLink(string start, string end, LinkInfo link, string? id)
	{
		var startIndex = IdIndex(start);
		var endIndex = IdIndex(end);
		string edgeId;
		var userDefined = false;
		if (!string.IsNullOrEmpty(id) && LookupIndex(id, ref _edgeOf) < 0)
		{
			edgeId = Intern(id);
			userDefined = true;
		}
		else
		{
			var existing = 0;
			for (var edge = _firstEdgeFrom[startIndex]; edge >= 0; edge = _nextEdgeFrom[edge])
			{
				if (_edgeEndIds[edge] == endIndex)
				{
					existing++;
				}
			}

			var counter = existing == 0 ? 0 : existing + 1;
			Span<char> buffer = stackalloc char[IdBufferLength];
			edgeId = buffer.TryWrite(CultureInfo.InvariantCulture, $"L_{start}_{end}_{counter}", out var written)
				? Intern(buffer[..written])
				: Intern(string.Create(CultureInfo.InvariantCulture, $"L_{start}_{end}_{counter}"));
		}

		var agentflowEdge = new AgentflowEdge(start, end, edgeId)
		{
			IsUserDefinedId = userDefined,
			Kind = link.Kind,
			Length = Math.Min(link.Length, 10),
			Interpolate = _document.DefaultInterpolate,
		};
		if (link.Label is not null)
		{
			agentflowEdge.Label = link.Label;
			agentflowEdge.LabelType = link.LabelType;
		}

		var index = _edges.Count;
		_edges.Add(agentflowEdge);
		_edgeEndIds.Add(endIndex);
		_nextEdgeFrom.Add(_firstEdgeFrom[startIndex]);
		_firstEdgeFrom[startIndex] = index;
		var idIndex = IdIndex(edgeId);
		if (_edgeOf[idIndex] < 0)
		{
			_edgeOf[idIndex] = index;
		}

		CheckElements();
	}

	private static int EdgeIndex(ReadOnlySpan<char> text) =>
		(text.Length == 1 || text[0] != '0') && int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var index) ? index : -2;

	private bool UpdateInterpolate(ReadOnlySpan<int> positions, string curve)
	{
		foreach (var position in positions)
		{
			if (position == -1)
			{
				_document.DefaultInterpolate = curve;
			}
			else if (position < 0 || position >= _edges.Count)
			{
				return Fail(null, $"The index {position} for linkStyle is out of bounds.");
			}
			else
			{
				_edges[position].Interpolate = curve;
			}
		}

		return true;
	}

	private bool UpdateEdgeStyles(ReadOnlySpan<int> positions, ReadOnlySpan<string> styles)
	{
		foreach (var position in positions)
		{
			if (position == -1)
			{
				_document.DefaultEdgeStyles = new List<string>(styles.Length);
				foreach (var style in styles)
				{
					_document.DefaultEdgeStyles.Add(Restored(style));
				}

				continue;
			}

			if (position < 0 || position >= _edges.Count)
			{
				return Fail(null, $"The index {position} for linkStyle is out of bounds.");
			}

			var edgeStyles = new List<string>(styles.Length + 1);
			var hasFill = false;
			foreach (var style in styles)
			{
				edgeStyles.Add(Restored(style));
				hasFill |= style.StartsWith("fill", StringComparison.Ordinal);
			}

			if (!hasFill && styles.Length > 0)
			{
				edgeStyles.Add("fill:none");
			}

			_edges[position].Styles = edgeStyles;
		}

		return true;
	}

	/// <summary>
	/// <c>addClass</c>: <c>_style.join().replace(/\\,/g, '§§§').replace(/,/g, ';').replace(/§§§/g, ',').split(';')</c>.
	/// </summary>
	private void AddClass(string ids, ReadOnlySpan<string> styles)
	{
		var pieces = new PooledList<string>(styles.Length + 2);
		try
		{
			SplitClassStyles(styles, ref pieces);
			foreach (var range in ids.AsSpan().Split(','))
			{
				var classId = ids.AsSpan()[range];
				AgentflowClass target;
				if (_classIds.TryGetIndex(classId, out var index))
				{
					target = _classes[index];
				}
				else
				{
					target = new AgentflowClass(_classIds[_classIds.GetOrAdd(classId)]);
					_classes.Add(target);
				}

				target.Styles.AddRange(pieces.AsSpan());
			}
		}
		finally
		{
			pieces.Dispose();
		}
	}

	private void SplitClassStyles(ReadOnlySpan<string> styles, ref PooledList<string> pieces)
	{
		const string Mark = "§§§";
		var joined = new PooledChars(64);
		var escaped = new PooledChars(64);
		try
		{
			for (var i = 0; i < styles.Length; i++)
			{
				if (i > 0)
				{
					joined.Add(',');
				}

				joined.AddRange(styles[i]);
			}

			var rest = joined.AsSpan();
			int found;
			while ((found = rest.IndexOf("\\,", StringComparison.Ordinal)) >= 0)
			{
				escaped.AddRange(rest[..found]);
				escaped.AddRange(Mark);
				rest = rest[(found + 2)..];
			}

			escaped.AddRange(rest);
			_scratch.Truncate(0);
			var text = escaped.AsSpan();
			for (var at = 0; at < text.Length; at++)
			{
				if (text[at..].StartsWith(Mark, StringComparison.Ordinal))
				{
					_scratch.Add(',');
					at += Mark.Length - 1;
				}
				else if (text[at] is ',' or ';')
				{
					pieces.Add(MakeString(_scratch.AsSpan()));
					_scratch.Truncate(0);
				}
				else
				{
					_scratch.Add(text[at]);
				}
			}

			pieces.Add(MakeString(_scratch.AsSpan()));
		}
		finally
		{
			joined.Dispose();
			escaped.Dispose();
		}
	}

	/// <summary><c>setClass</c>: the class on each node, edge and flow the comma-separated ids name.</summary>
	private void SetClass(string ids, string className)
	{
		foreach (var range in ids.AsSpan().Split(','))
		{
			var id = ids.AsSpan()[range];
			if (LookupIndex(id, ref _nodeOf) is var node and >= 0)
			{
				_nodes[node].Classes.Add(className);
			}

			if (LookupIndex(id, ref _edgeOf) is var edge and >= 0)
			{
				_edges[edge].Classes.Add(className);
			}

			if (LookupIndex(id, ref _flowOf) is var flow and >= 0)
			{
				_flows[flow].Classes.Add(className);
			}
		}
	}

	private void SetLink(ReadOnlySpan<char> ids, string link, string? target)
	{
		foreach (var range in ids.Split(','))
		{
			if (LookupIndex(ids[range], ref _nodeOf) is var node and >= 0)
			{
				_nodes[node].Link = link;
				_nodes[node].LinkTarget = target;
			}
		}

		SetClass(ids.ToString(), Clickable);
	}

	private void AddMember(string member, int depth)
	{
		if (depth > 0 && !IsBlank(member))
		{
			_members.Add(member);
		}
	}

	/// <summary>
	/// <c>addSubGraph</c>: the members of the flow's document without repeats, without the flow itself, without the ids
	/// of a global block and without the nodes an earlier flow holds. A flow whose id was used before adds its members to
	/// the first, and takes the new title and direction when they are set.
	/// </summary>
	private string AddFlow(string? id, string title, AgentflowLabelType titleType, int frame, string? direction)
	{
		if (id is null)
		{
			Span<char> buffer = stackalloc char[IdBufferLength];
			_ = buffer.TryWrite(CultureInfo.InvariantCulture, $"subGraph{_flowCount}", out var written);
			id = Intern(buffer[..written]);
		}
		else
		{
			id = Intern(id);
		}

		_flowCount++;
		var idIndex = IdIndex(id);
		var existing = _flowOf[idIndex];
		AgentflowFlow flow;
		if (existing < 0)
		{
			flow = new AgentflowFlow(id) { Title = title, LabelType = titleType, Direction = direction };
		}
		else
		{
			flow = _flows[existing];
			if (title.Length > 0)
			{
				flow.Title = title;
			}

			if (direction is not null)
			{
				flow.Direction = direction;
			}
		}

		var target = existing >= 0 ? existing : _flows.Count;
		_stamp++;
		var members = _members.AsSpan()[frame..];
		for (var i = 0; i < members.Length; i++)
		{
			var member = IdIndex(members[i]);
			if (_seenIn[member] == _stamp)
			{
				continue;
			}

			_seenIn[member] = _stamp;
			if (_memberOf[member] >= 0 || member == idIndex || _global[member])
			{
				continue;
			}

			flow.Nodes.Add(_ids[member]);
		}

		foreach (var member in flow.Nodes)
		{
			var index = IdIndex(member);
			if (_memberOf[index] < 0)
			{
				_memberOf[index] = target;
			}
		}

		if (existing < 0)
		{
			_flows.Add(flow);
			_flowOf[idIndex] = target;
		}

		return id;
	}

	private void CheckElements()
	{
		_cursor.Advance(Math.Min(Token.Start, _text.Length) - _cursor.Position);
		_guard.Elements(_nodes.Count + _edges.Count, _cursor);
	}

	/// <summary>Copies the collections into the document and gives each node its tooltip.</summary>
	private bool Finish()
	{
		foreach (var tooltip in _tooltips.AsSpan())
		{
			if (LookupIndex(tooltip.Key, ref _nodeOf) is var node and >= 0)
			{
				_nodes[node].Tooltip = tooltip.Value;
			}
		}

		_document.Nodes.AddRange(_nodes.AsSpan());
		_document.Edges.AddRange(_edges.AsSpan());
		_document.Flows.AddRange(_flows.AsSpan());
		_document.Classes.AddRange(_classes.AsSpan());
		return true;
	}

	// ---- Text ----

	private string Label(ReadOnlySpan<char> text)
	{
		text = TrimJs(text);
		if (text.Length >= 2 && text[0] == '"' && text[^1] == '"')
		{
			text = text[1..^1];
		}

		return MakeString(text);
	}

	private readonly string MakeString(ReadOnlySpan<char> text)
	{
		if (!FlowchartText.HasPlaceholder(text))
		{
			return text.ToString();
		}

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

	private static ReadOnlySpan<char> TrimJs(ReadOnlySpan<char> text)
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

	private static bool IsBlank(ReadOnlySpan<char> text) => TrimJs(text).IsEmpty;

	private static string NormalizeDirection(ReadOnlySpan<char> direction)
	{
		var text = TrimJs(direction);
		return text switch
		{
			"TB" or "TD" => "TB",
			"BT" => "BT",
			"LR" => "LR",
			"RL" => "RL",
			"<" => "RL",
			"^" => "BT",
			">" => "LR",
			"v" => "TB",
			_ => text.ToString(),
		};
	}

	// ---- Errors ----

	private bool Fail(string? expected, string? message = null)
	{
		if (_error is null)
		{
			_errorAt = _at;
			_error = message ?? expected;
			_expected = message is null;
		}

		return false;
	}

	private readonly void Report(ReadOnlySpan<char> source, int bodyStart)
	{
		var token = _tokens[Math.Min(_errorAt, _tokens.Length - 1)];
		var offset = Math.Min(token.Start, _text.Length);
		var (line, column) = TextPosition.Of(_text, offset);
		var (bodyLine, _) = TextPosition.Of(source, bodyStart);
		var sourceLine = line + bodyLine - 1;
		string message;
		if (token.Kind == Kind.Error)
		{
			message = string.Create(CultureInfo.InvariantCulture, $"Lexical error on line {line}. Unrecognized text.\n{Excerpt(offset)}");
		}
		else if (_expected)
		{
			message = string.Create(
				CultureInfo.InvariantCulture,
				$"Parse error on line {line}:\n{Excerpt(offset)}\nExpecting {_error}, got '{Name(token.Kind)}'");
		}
		else
		{
			message = _error ?? "The agentflow diagram did not parse.";
		}

		_context.AddError(message, sourceLine, column, DiagramParseContext.TokenLength(_text, offset, token.Length));
	}

	private readonly string Excerpt(int offset)
	{
		var lineStart = _text[..offset].LastIndexOf('\n') + 1;
		var lineEnd = _text[offset..].IndexOf('\n');
		var line = _text[lineStart..(lineEnd < 0 ? _text.Length : offset + lineEnd)];
		return string.Concat(line, "\n", new string('-', offset - lineStart), "^");
	}

	private static string Name(Kind kind) => kind switch
	{
		Kind.End or Kind.Eof => "EOF",
		Kind.ShapeDataStart or Kind.ShapeData or Kind.ShapeDataString => "SHAPE_DATA",
		Kind.Str => "STR",
		Kind.MdStr => "MD_STR",
		Kind.Graph => "GRAPH",
		Kind.Flow => "flow",
		Kind.Connector => "connector",
		Kind.Global => "global",
		Kind.EndKeyword => "end",
		Kind.Link => "LINK",
		Kind.StartLink => "START_LINK",
		Kind.Comment => "COMMENT",
		Kind.Text => "TEXT",
		Kind.NodeString => "NODE_STRING",
		Kind.Pipe => "PIPE",
		Kind.Ps => "PS",
		Kind.Pe => "PE",
		Kind.Sqs => "SQS",
		Kind.Sqe => "SQE",
		Kind.DiamondStart => "DIAMOND_START",
		Kind.DiamondStop => "DIAMOND_STOP",
		Kind.StadiumEnd => "STADIUMEND",
		Kind.SubroutineEnd => "SUBROUTINEEND",
		Kind.CylinderEnd => "CYLINDEREND",
		Kind.DoubleCircleEnd => "DOUBLECIRCLEEND",
		Kind.TrapEnd => "TRAPEND",
		Kind.InvTrapEnd => "INVTRAPEND",
		Kind.EllipseEnd => "-)",
		Kind.NewLine => "NEWLINE",
		Kind.Space => "SPACE",
		_ => kind.ToString().ToUpperInvariant(),
	};
}
