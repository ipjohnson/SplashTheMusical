namespace SplashTheMusical.Viewer;

/// <summary>How <see cref="SourceClassifier"/> reads the body of a diagram type, after its type line.</summary>
internal enum SourceBody
{
	/// <summary>Words, operators, punctuation, strings, numbers, comments and directives, as the type's table lists them.</summary>
	Lines,

	/// <summary>A flowchart's statements, shapes, arrows, edge labels, class names, shape blocks and style lists.</summary>
	Flowchart,

	/// <summary>A mockup's YAML body: its keys, selectors, attributes and values, and the CSS of its <c>style</c> blocks.</summary>
	Mockup,

	/// <summary>A YAML or JSON document: its keys and values.</summary>
	Yaml,
}

/// <summary>
/// What <see cref="SourceClassifier"/> knows of one diagram type: the keywords of its type line, how its body is read,
/// and the words, operators and punctuation of that body.
/// </summary>
internal sealed class SourceTable
{
	public SourceTable(string[] types, SourceBody body)
	{
		Types = types;
		Body = body;
	}

	/// <summary>The keywords of the type line that choose this table, each matched as a prefix of the line's first word, as <c>DiagramDetector</c> matches it.</summary>
	public string[] Types { get; }

	public SourceBody Body { get; }

	/// <summary>Whether <see cref="Types"/> match ASCII letters of any case, as <c>DiagramDetector</c> matches them.</summary>
	public bool TypeIgnoreCase { get; init; }

	/// <summary>Whether <see cref="Keywords"/> and <see cref="TextKeywords"/> match ASCII letters of any case, as the type's lexer does.</summary>
	public bool IgnoreCase { get; init; }

	/// <summary>The words that are <see cref="SourceKind.Keyword"/>, matched as whole words.</summary>
	public string[] Keywords { get; init; } = [];

	/// <summary>The keywords of <see cref="Keywords"/> whose argument is the rest of their line, as text and strings, such as <c>title</c>.</summary>
	public string[] TextKeywords { get; init; } = [];

	/// <summary>The operators of <see cref="SourceBody.Lines"/>, each tried in this order, so a longer one comes before its prefix.</summary>
	public string[] Operators { get; init; } = [];

	/// <summary>The characters that are <see cref="SourceKind.Punctuation"/> in <see cref="SourceBody.Lines"/>.</summary>
	public string Punctuation { get; init; } = "";

	/// <summary>Whether a <c>:</c> that no operator starts begins a label, which runs as text and strings to the end of its line.</summary>
	public bool ColonText { get; init; }

	/// <summary>The quotes that open a <see cref="SourceKind.String"/> in <see cref="SourceBody.Lines"/>.</summary>
	public string Quotes { get; init; } = "\"";

	/// <summary>What opens a comment to the end of its line besides <c>%%</c>, such as <c>//</c>.</summary>
	public string[] LineComments { get; init; } = [];

	/// <summary>The block comments besides CSS's, each opener before its closer, such as <c>(*</c> and <c>*)</c>.</summary>
	public string[] BlockComments { get; init; } = [];

	/// <summary>What opens and closes a <see cref="SourceKind.String"/> that may run over lines, in pairs as <see cref="BlockComments"/>, such as <c>"""</c>.</summary>
	public string[] BlockStrings { get; init; } = [];

	/// <summary>Whether a word that is not a keyword is <see cref="SourceKind.Id"/> in <see cref="SourceBody.Lines"/>. Otherwise it has no span.</summary>
	public bool WordsAreIds { get; init; }
}

/// <summary>
/// The tables of <see cref="SourceClassifier"/>, one per diagram type. A type without one is read with
/// <see cref="Fallback"/>, which knows strings, numbers, comments and directives and nothing else.
/// </summary>
internal static class SourceTables
{
	/// <summary>The keywords of a flowchart, from the rules of <c>FlowchartLexer</c>, with the directions of the type line and of <c>direction</c>.</summary>
	public static readonly string[] FlowchartKeywords = BuildFlowchartKeywords();

	private static readonly string[] XsdKeywords = BuildXsdKeywords();

	private static readonly string[] WsdlKeywords = BuildWsdlKeywords();

	/// <summary>The keys of a mockup's body: those <c>MockupParser.BodyKeyTable</c> lists, and <c>components</c> and <c>use</c>.</summary>
	public static readonly string[] MockupBodyKeys = BuildMockupBodyKeys();

	/// <summary>The keys of the front matter's <c>animation:</c> block, from the key lists of <c>AnimationReader</c>.</summary>
	public static readonly string[] AnimationKeys = BuildAnimationKeys();

	/// <summary>The values the <c>animation:</c> block gives a meaning: <c>AnimationReader</c>'s presets, roles, easings, ends, rates and focus values.</summary>
	public static readonly string[] AnimationValues = BuildAnimationValues();

	public static readonly SourceTable Fallback = new([], SourceBody.Lines);

	public static readonly SourceTable[] All = BuildAll();

	private static string[] BuildXsdKeywords() =>
	[
		"schema", "annotation", "documentation", "appinfo", "include", "import", "redefine", "override", "element",
		"attribute", "attributeGroup", "complexType", "simpleType", "complexContent", "simpleContent", "extension",
		"restriction", "list", "union", "sequence", "choice", "all", "group", "any", "anyAttribute", "enumeration",
		"pattern", "length", "minLength", "maxLength", "minInclusive", "maxInclusive", "minExclusive", "maxExclusive",
		"totalDigits", "fractionDigits", "whiteSpace", "key", "keyref", "unique", "selector", "field", "notation",
	];

	private static string[] BuildWsdlKeywords() =>
	[
		"definitions", "types", "message", "part", "portType", "operation", "input", "output", "fault", "binding", "service",
		"port", "address", .. XsdKeywords,
	];

	private static string[] BuildFlowchartKeywords() =>
	[
		"subgraph", "end", "direction", "classDef", "class", "style", "linkStyle", "click", "call", "href", "default",
		"interpolate", "accTitle", "accDescr", "TB", "TD", "BT", "RL", "LR", "_self", "_blank", "_parent", "_top",
	];

	private static string[] BuildMockupBodyKeys() => ["body", "html", "style", "preset", "canvas", "states", "data", "fill", "components", "use"];

	private static string[] BuildAnimationKeys() =>
	[
		"show", "hide", "highlight", "travel", "flow", "mark", "badge", "count", "fill", "clear", "focus", "callout",
		"group", "because", "hang", "fail", "cut", "restore", "cascade", "retry", "scale", "recover", "ghost", "ping",
		"stream", "draw", "erase", "run", "try", "play", "note", "sweep", "move", "expand", "set", "trace", "type",
		"press", "span", "text", "as", "at", "from", "to", "unit", "value", "close", "nodes", "label", "route", "reason",
		"times", "backoff", "succeeds", "token", "becomes", "each", "ends", "speed", "request", "reply", "rate", "always",
		"cards", "bar", "path", "only", "node", "preset", "reveal", "then", "pointer", "pace", "stepDuration", "loop",
		"hold", "intro", "duration", "tokens", "steps", "tracks", "marks", "endings", "highlights", "opacity", "translate",
		"stroke", "stroke-width", "dash", "role", "meter", "replicas", "caret", "ease", "begin", "dur", "dot", "r",
		"width", "until", "pattern", "offset", "name", "state", "drill", "id", "target",
	];

	private static string[] BuildAnimationValues() =>
	[
		"ok", "fail", "warn", "info", "on", "close", "none", "arrives", "lost", "stall", "trickle", "steady", "busy",
		"walk", "build", "tour", "point", "flow", "auto", "linear", "ease", "ease-in", "ease-out", "ease-in-out",
	];

	// One table per diagram type, in the order of DiagramDetector. Each comment names the lexer its lists come from.
	private static SourceTable[] BuildAll() =>
	[
		// GraphQLLexer, and the keywords of GraphQLReader. It is ahead of the flowchart's, whose graph is the start of graphql.
		new(["graphql"], SourceBody.Lines)
		{
			Keywords =
			[
				"schema", "scalar", "type", "interface", "union", "enum", "input", "directive", "extend", "implements",
				"repeatable", "on", "query", "mutation", "subscription", "true", "false", "null",
			],
			Operators = ["=", "|", "&", "!", "@"],
			Punctuation = "{}()[]:,",
			LineComments = ["#"],
			BlockStrings = ["\"\"\"", "\"\"\""],
			WordsAreIds = true,
		},
		// ProtobufLexer, the keywords of ProtobufReader and the scalars of ProtobufType.
		new(["protobuf"], SourceBody.Lines)
		{
			Keywords =
			[
				"syntax", "edition", "package", "import", "public", "weak", "option", "message", "enum", "service", "rpc",
				"returns", "stream", "extend", "extensions", "reserved", "to", "max", "oneof", "map", "group", "optional",
				"required", "repeated", "export", "local", "true", "false", "inf", "nan", "double", "float", "bool", "string",
				"bytes", "int32", "int64", "uint32", "uint64", "sint32", "sint64", "fixed32", "fixed64", "sfixed32", "sfixed64",
			],
			Operators = ["="],
			Punctuation = "{}()[]<>;,.:",
			Quotes = "\"'",
			LineComments = ["//"],
			BlockComments = ["/*", "*/"],
			WordsAreIds = true,
		},
		// SqlLexer, and the words SqlReader reads tables by with the common types and statements.
		new(["sql"], SourceBody.Lines)
		{
			IgnoreCase = true,
			Keywords =
			[
				"create", "table", "temporary", "temp", "if", "not", "exists", "alter", "add", "column", "only", "constraint",
				"primary", "foreign", "key", "references", "unique", "index", "check", "default", "null", "on", "delete",
				"update", "set", "cascade", "restrict", "no", "action", "comment", "is", "as", "like", "inherits", "partition",
				"of", "by", "collate", "generated", "always", "identity", "auto_increment", "autoincrement", "engine", "with",
				"using", "insert", "into", "values", "select", "from", "where", "and", "or", "drop", "view", "trigger",
				"function", "procedure", "schema", "database", "begin", "end", "commit", "go", "true", "false",
			],
			Operators = ["<=", ">=", "<>", "!=", "::", "||", "=", "<", ">", "+", "-", "*", "/"],
			Punctuation = "()[],;.",
			Quotes = "\"'`",
			LineComments = ["--"],
			BlockComments = ["/*", "*/"],
			WordsAreIds = true,
		},
		// The names of the elements that XsdReader reads. A prefix such as xs is an id.
		new(["xsd"], SourceBody.Lines)
		{
			Keywords = XsdKeywords,
			Operators = ["</", "/>", "<?", "?>", "<", ">", "="],
			Punctuation = ":",
			Quotes = "\"'",
			BlockComments = ["<!--", "-->"],
			WordsAreIds = true,
		},
		// Those of WsdlReader, and of the schemas it holds.
		new(["wsdl"], SourceBody.Lines)
		{
			Keywords = WsdlKeywords,
			Operators = ["</", "/>", "<?", "?>", "<", ">", "="],
			Punctuation = ":",
			Quotes = "\"'",
			BlockComments = ["<!--", "-->"],
			WordsAreIds = true,
		},
		new(["flowchart", "graph", "swimlane-beta"], SourceBody.Flowchart) { Keywords = FlowchartKeywords, WordsAreIds = true },
		new(["mockup"], SourceBody.Mockup) { Keywords = MockupBodyKeys },
		// The keyword lines of JsonSchemaDocument, AvroDocument and DataReader. TOML is not read as YAML is, so it has no table.
		new(["jsonschema", "avro", "json", "yaml"], SourceBody.Yaml) { LineComments = ["#"] },
		// SequenceLexer.
		new(["sequenceDiagram"], SourceBody.Lines)
		{
			IgnoreCase = true,
			Keywords =
			[
				"box", "opt", "alt", "par", "par_over", "and", "else", "end", "loop", "rect", "critical", "option", "break",
				"note", "over", "left", "right", "of", "participant", "actor", "create", "destroy", "activate", "deactivate",
				"as", "autonumber", "off", "link", "links", "properties", "details", "title", "accTitle", "accDescr",
			],
			TextKeywords =
			[
				"title", "accTitle", "accDescr", "box", "loop", "rect", "opt", "alt", "else", "par", "par_over", "and",
				"critical", "option", "break",
			],
			Operators =
			[
				"<<-->>", "<<->>", "-->>", "->>", "-->", "->", "--x", "-x", "--)", "-)",
				"--|\\", "--|/", "--\\\\", "--//", "\\\\--", "//--", "/|--", "\\|--",
				"-|\\", "-|/", "-\\\\", "-//", "\\\\-", "//-", "/|-", "\\|-", "+", "-",
			],
			Punctuation = ",;",
			ColonText = true,
			Quotes = "",
			LineComments = ["#"],
			WordsAreIds = true,
		},
		// ClassLexer, with its arrows whole as well as their parts.
		new(["classDiagram"], SourceBody.Lines)
		{
			Keywords =
			[
				"class", "namespace", "style", "classDef", "cssClass", "callback", "call", "link", "click", "href", "note",
				"for", "direction", "TB", "BT", "RL", "LR", "_self", "_blank", "_parent", "_top", "accTitle", "accDescr",
			],
			TextKeywords = ["accTitle", "accDescr"],
			Operators =
			[
				":::", "<|--", "--|>", "<|..", "..|>", "*--", "--*", "o--", "--o", "<--", "-->", "<..", "..>", "<|", "|>", "()",
				"--", "..", "<<", ">>", "<", ">", "*",
			],
			Punctuation = "{}[],=+~",
			ColonText = true,
			Quotes = "\"`",
			WordsAreIds = true,
		},
		// StateLexer.
		new(["stateDiagram"], SourceBody.Lines)
		{
			IgnoreCase = true,
			Keywords =
			[
				"state", "as", "note", "left", "right", "of", "end", "classDef", "class", "style", "default", "click", "href",
				"scale", "width", "hide", "empty", "description", "direction", "TB", "BT", "RL", "LR", "accTitle", "accDescr",
				"fork", "join", "choice",
			],
			TextKeywords = ["accTitle", "accDescr"],
			Operators = ["-->", ":::", "[*]", "<<", ">>", "[[", "]]", "--"],
			Punctuation = "{}:,",
			ColonText = true,
			LineComments = ["#"],
			WordsAreIds = true,
		},
		// ErLexer.
		new(["erDiagram"], SourceBody.Lines)
		{
			IgnoreCase = true,
			Keywords =
			[
				"style", "classDef", "class", "subgraph", "end", "direction", "TB", "BT", "RL", "LR", "accTitle", "accDescr",
				"one", "or", "zero", "more", "many", "only", "to", "optionally", "PK", "FK", "UK",
			],
			TextKeywords = ["accTitle", "accDescr"],
			Operators = [":::", "|o", "||", "}o", "}|", "o|", "o{", "|{", "--", "..", ".-", "-."],
			Punctuation = "{}[],;",
			ColonText = true,
			WordsAreIds = true,
		},
		// RequirementLexer.
		new(["requirement"], SourceBody.Lines)
		{
			IgnoreCase = true,
			Keywords =
			[
				"requirement", "functionalRequirement", "interfaceRequirement", "performanceRequirement",
				"physicalRequirement", "designConstraint", "element", "id", "text", "risk", "verifyMethod", "type", "docref",
				"low", "medium", "high", "analysis", "inspection", "test", "demonstration", "contains", "copies", "derives",
				"satisfies", "verifies", "refines", "traces", "style", "classDef", "class", "title", "direction", "TB", "BT",
				"RL", "LR", "accTitle", "accDescr",
			],
			TextKeywords = ["title", "accTitle", "accDescr"],
			Operators = [":::", "->", "<-", "-"],
			Punctuation = "{}:,",
			LineComments = ["#"],
			WordsAreIds = true,
		},
		// C4Lexer: its words are the macros, and ids and text are their arguments.
		new(["C4Context", "C4Container", "C4Component", "C4Dynamic", "C4Deployment"], SourceBody.Lines)
		{
			Keywords =
			[
				"Person", "Person_Ext", "System", "System_Ext", "SystemDb", "SystemDb_Ext", "SystemQueue", "SystemQueue_Ext",
				"Container", "Container_Ext", "ContainerDb", "ContainerDb_Ext", "ContainerQueue", "ContainerQueue_Ext",
				"Component", "Component_Ext", "ComponentDb", "ComponentDb_Ext", "ComponentQueue", "ComponentQueue_Ext",
				"Boundary", "Enterprise_Boundary", "System_Boundary", "Container_Boundary", "Deployment_Node", "Node",
				"Node_L", "Node_R", "Rel", "BiRel", "Rel_Up", "Rel_U", "Rel_Down", "Rel_D", "Rel_Left", "Rel_L", "Rel_Right",
				"Rel_R", "Rel_Back", "RelIndex", "UpdateElementStyle", "UpdateRelStyle", "UpdateLayoutConfig", "title",
				"accDescription", "accTitle", "accDescr", "direction", "TB", "BT", "RL", "LR",
			],
			TextKeywords = ["title", "accDescription", "accTitle", "accDescr"],
			Punctuation = "(),{}=",
			WordsAreIds = true,
		},
		// BlockLexer, whose links, shapes and statements are a flowchart's.
		new(["block"], SourceBody.Flowchart)
		{
			Keywords =
			[
				"block", "columns", "auto", "space", "end", "classDef", "class", "style", "accTitle", "accDescr", "right",
				"left", "up", "down", "default", "linkStyle", "interpolate",
			],
			WordsAreIds = true,
		},
		// ArchitectureLexer.
		new(["architecture"], SourceBody.Lines)
		{
			Keywords = ["junction", "service", "group", "in", "L", "R", "T", "B", "column", "align", "row", "title", "accTitle", "accDescr"],
			TextKeywords = ["title", "accTitle", "accDescr"],
			Operators = ["--", "-", "<", ">"],
			Punctuation = ":()[]{}",
			Quotes = "\"'",
			WordsAreIds = true,
		},
		// AgentflowLexer, whose links, shapes and statements are a flowchart's.
		new(["agentflow-beta"], SourceBody.Flowchart)
		{
			Keywords =
			[
				"flow", "connector", "global", "end", "style", "default", "linkStyle", "interpolate", "classDef", "class",
				"click", "href", "call", "accTitle", "accDescr", "_self", "_blank", "_parent", "_top", "direction", "LR", "RL",
				"TB", "BT", "TD", "BR",
			],
			WordsAreIds = true,
		},
		// ZenUmlLexer.
		new(["zenuml"], SourceBody.Lines)
		{
			Keywords =
			[
				"if", "else", "while", "for", "foreach", "forEach", "loop", "return", "new", "par", "group", "opt", "critical",
				"section", "frame", "ref", "as", "try", "catch", "finally", "in", "true", "false", "nil", "null", "const",
				"readonly", "static", "await", "title",
			],
			TextKeywords = ["title"],
			Operators = ["-->", "->", "<<", ">>", "<=", ">=", "==", "!=", "||", "&&", "<", ">", "=", "!", "+", "-", "*", "/", "%", "^"],
			Punctuation = "(){}[];,.",
			ColonText = true,
			LineComments = ["//"],
			WordsAreIds = true,
		},
		// UsecaseLexer.
		new(["usecase-beta"], SourceBody.Lines)
		{
			Keywords =
			[
				"actor", "systemBoundary", "end", "direction", "TD", "TB", "BT", "LR", "RL", "note", "for", "json", "classDef",
				"class", "style", "true", "false", "include", "extend", "accTitle", "accDescr",
			],
			TextKeywords = ["accTitle", "accDescr"],
			Operators = ["--|>", "..>", ":::", "<<", ">>", "<--", "--o", "o--", "--x", "x--", "@{", "--->", "-->", "--"],
			Punctuation = "{}[](),:@",
			Quotes = "\"'",
			WordsAreIds = true,
		},
		// GanttLexer, and the tags and words of task data in GanttDb.
		new(["gantt"], SourceBody.Lines)
		{
			Keywords =
			[
				"dateFormat", "axisFormat", "tickInterval", "includes", "excludes", "todayMarker", "inclusiveEndDates",
				"topAxis", "weekday", "weekend", "monday", "tuesday", "wednesday", "thursday", "friday", "saturday", "sunday",
				"title", "section", "accTitle", "accDescr", "accDescription", "click", "call", "href",
				"active", "done", "crit", "milestone", "vert", "after", "until",
			],
			TextKeywords =
			[
				"dateFormat", "axisFormat", "tickInterval", "includes", "excludes", "todayMarker", "title", "section",
				"accTitle", "accDescr", "accDescription",
			],
			Punctuation = ":,()",
		},
		// GitLexer.
		new(["gitGraph"], SourceBody.Lines)
		{
			Keywords =
			[
				"commit", "branch", "checkout", "switch", "merge", "cherry-pick", "HIGHLIGHT", "REVERSE", "NORMAL",
				"id", "tag", "type", "msg", "order", "parent", "LR", "TB", "BT", "title", "accTitle", "accDescr",
			],
			TextKeywords = ["title", "accTitle", "accDescr"],
			Punctuation = ":",
			Quotes = "\"'",
			WordsAreIds = true,
		},
		// JourneyLexer.
		new(["journey"], SourceBody.Lines)
		{
			IgnoreCase = true,
			Keywords = ["title", "section", "accTitle", "accDescr"],
			TextKeywords = ["title", "section", "accTitle", "accDescr"],
			Punctuation = ":,",
			Quotes = "",
			LineComments = ["#"],
		},
		// TimelineLexer.
		new(["timeline"], SourceBody.Lines)
		{
			IgnoreCase = true,
			Keywords = ["title", "section", "accTitle", "accDescr", "LR", "TD"],
			TextKeywords = ["title", "section", "accTitle", "accDescr"],
			ColonText = true,
			Quotes = "",
			LineComments = ["#"],
		},
		// MindmapLexer.
		new(["mindmap"], SourceBody.Lines)
		{
			IgnoreCase = true,
			Operators = [":::", "::icon"],
			Punctuation = "()[]{}",
		},
		// KanbanLexer, and the keys of a card's shape data in KanbanParser.
		new(["kanban"], SourceBody.Lines)
		{
			IgnoreCase = true,
			Keywords = ["label", "icon", "assigned", "ticket", "priority", "shape"],
			Operators = [":::", "::icon", "@{"],
			Punctuation = "()[]{},:",
		},
		// TreeViewLexer.
		new(["treeView-beta"], SourceBody.Lines)
		{
			Keywords = ["title", "accTitle", "accDescr", "icon"],
			TextKeywords = ["title", "accTitle", "accDescr"],
			Operators = [":::", "##"],
			Punctuation = "():",
			Quotes = "\"'",
		},
		// InfoParser.
		new(["info"], SourceBody.Lines)
		{
			Keywords = ["showInfo", "title", "accTitle", "accDescr"],
			TextKeywords = ["title", "accTitle", "accDescr"],
		},
		// PieLexer.
		new(["pie"], SourceBody.Lines)
		{
			Keywords = ["showData", "title", "accTitle", "accDescr"],
			TextKeywords = ["title", "accTitle", "accDescr"],
			Punctuation = ":",
			Quotes = "\"'",
		},
		// PacketLexer.
		new(["packet"], SourceBody.Lines)
		{
			Keywords = ["title", "accTitle", "accDescr"],
			TextKeywords = ["title", "accTitle", "accDescr"],
			Punctuation = "-+:",
			Quotes = "\"'",
		},
		// QuadrantLexer, and the style keys of QuadrantDb.
		new(["quadrantChart"], SourceBody.Lines)
		{
			IgnoreCase = true,
			Keywords =
			[
				"title", "accTitle", "accDescr", "x-axis", "y-axis", "quadrant-1", "quadrant-2", "quadrant-3", "quadrant-4",
				"classDef", "radius", "color", "stroke-color", "stroke-width",
			],
			TextKeywords = ["title", "accTitle", "accDescr", "quadrant-1", "quadrant-2", "quadrant-3", "quadrant-4"],
			Operators = [":::", "-->"],
			Punctuation = ":,[];",
		},
		// XyChartLexer.
		new(["xychart"], SourceBody.Lines)
		{
			IgnoreCase = true,
			Keywords = ["title", "accTitle", "accDescr", "vertical", "horizontal", "x-axis", "y-axis", "line", "bar"],
			TextKeywords = ["title", "accTitle", "accDescr"],
			Operators = ["-->"],
			Punctuation = "[],;:",
		},
		// RadarLexer.
		new(["radar-beta"], SourceBody.Lines)
		{
			Keywords =
			[
				"showLegend", "graticule", "curve", "ticks", "axis", "max", "min", "circle", "polygon", "true", "false",
				"title", "accTitle", "accDescr",
			],
			TextKeywords = ["title", "accTitle", "accDescr"],
			Punctuation = ":,[]{}",
			Quotes = "\"'",
			WordsAreIds = true,
		},
		// SankeyLexer: rows of source, target and value.
		new(["sankey"], SourceBody.Lines) { IgnoreCase = true, Punctuation = "," },
		// TreemapLexer.
		new(["treemap"], SourceBody.Lines)
		{
			Keywords = ["classDef", "title", "accTitle", "accDescr"],
			TextKeywords = ["title", "accTitle", "accDescr"],
			Operators = [":::"],
			Punctuation = ":,;",
			Quotes = "\"'",
			WordsAreIds = true,
		},
		// VennLexer.
		new(["venn-beta"], SourceBody.Lines)
		{
			IgnoreCase = true,
			Keywords = ["title", "set", "union", "text", "style"],
			TextKeywords = ["title"],
			Punctuation = ",:[]",
			WordsAreIds = true,
		},
		// IshikawaLexer: every line of the body is a cause's text.
		new(["ishikawa"], SourceBody.Lines) { TypeIgnoreCase = true, Quotes = "" },
		// CynefinLexer.
		new(["cynefin-beta"], SourceBody.Lines)
		{
			Keywords = ["complex", "complicated", "clear", "chaotic", "confusion", "title", "accTitle", "accDescr"],
			TextKeywords = ["title", "accTitle", "accDescr"],
			Operators = ["-->"],
			Punctuation = ":",
			Quotes = "\"'",
		},
		// WardleyLexer.
		new(["wardley-beta"], SourceBody.Lines)
		{
			TypeIgnoreCase = true,
			Keywords =
			[
				"size", "evolution", "anchor", "component", "label", "inertia", "evolve", "pipeline", "note", "annotations",
				"annotation", "accelerator", "deaccelerator", "build", "buy", "outsource", "market", "title", "accTitle",
				"accDescr",
			],
			TextKeywords = ["title", "accTitle", "accDescr"],
			Operators = ["-.->", "-->", "->", "+<>", "+<", "+>", ">"],
			Punctuation = "[],@/(){}",
			Quotes = "\"'",
			WordsAreIds = true,
		},
		// RailroadLexer, for each of its four grammars.
		new(["railroad-beta"], SourceBody.Lines)
		{
			TypeIgnoreCase = true,
			Keywords =
			[
				"sequence", "choice", "optional", "oneOrMore", "zeroOrMore", "terminal", "nonterminal", "special", "title",
				"accTitle", "accDescr",
			],
			TextKeywords = ["title", "accTitle", "accDescr"],
			Punctuation = "=;(,)",
			Quotes = "\"'",
			BlockComments = ["/*", "*/"],
			WordsAreIds = true,
		},
		new(["railroad-ebnf-beta"], SourceBody.Lines)
		{
			TypeIgnoreCase = true,
			Keywords = ["title", "accTitle", "accDescr"],
			TextKeywords = ["title", "accTitle", "accDescr"],
			Operators = ["::=", "="],
			Punctuation = ";|,()[]{}?*+-",
			Quotes = "\"'",
			BlockComments = ["(*", "*)", "/*", "*/"],
			WordsAreIds = true,
		},
		new(["railroad-abnf-beta"], SourceBody.Lines)
		{
			TypeIgnoreCase = true,
			Keywords = ["title", "accTitle", "accDescr"],
			TextKeywords = ["title", "accTitle", "accDescr"],
			Operators = ["=", "/"],
			Punctuation = "()[]*",
			LineComments = [";"],
			WordsAreIds = true,
		},
		new(["railroad-peg-beta"], SourceBody.Lines)
		{
			TypeIgnoreCase = true,
			Keywords = ["title", "accTitle", "accDescr"],
			TextKeywords = ["title", "accTitle", "accDescr"],
			Operators = ["<-"],
			Punctuation = ";/&!?*+().",
			Quotes = "\"'",
			LineComments = ["#"],
			WordsAreIds = true,
		},
		// EventModelingLexer.
		new(["eventmodeling"], SourceBody.Lines)
		{
			Keywords =
			[
				"tf", "timeframe", "rf", "resetframe", "entity", "data", "note", "gwt", "given", "when", "then",
				"rmo", "readmodel", "ui", "cmd", "command", "evt", "event", "pcr", "processor",
				"json", "jsobj", "figma", "salt", "uri", "md", "html", "text",
			],
			Operators = ["->>", "[[", "]]"],
			Punctuation = "`.{}",
			Quotes = "\"'",
			LineComments = ["//"],
			BlockComments = ["/*", "*/"],
			WordsAreIds = true,
		},
	];

	/// <summary>The first table with a type that the word of <paramref name="text"/> at <paramref name="start"/> starts with, or <see cref="Fallback"/>.</summary>
	public static SourceTable For(string text, int start, int length)
	{
		foreach (var table in All)
		{
			foreach (var type in table.Types)
			{
				if (type.Length <= length && SourceScan.StartsWith(text, start, type, table.TypeIgnoreCase))
				{
					return table;
				}
			}
		}

		return Fallback;
	}
}
