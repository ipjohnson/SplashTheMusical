namespace SplashTheMusical.Diagrams.Wardley;

/// <summary>
/// A Wardley map: <c>wardley-beta</c>, then the statements of <c>packages/parser/src/language/wardley/wardley.langium</c>.
/// The grammar gathers the statements of each kind in a list of its own, and <c>populateDb</c> in
/// <c>packages/mermaid/src/diagrams/wardley/wardleyParser.ts</c> reads the lists kind by kind, so the order of the
/// statements of different kinds changes nothing and the model keeps one list per kind.
/// </summary>
/// <remarks>
/// A position is written <c>[visibility, evolution]</c>. A value of 1 or less is a share and a larger one a percentage,
/// as <c>toPercent</c> reads it, and <c>populateDb</c> refuses one over 100. Names and texts are the values the grammar's
/// terminals give: a <c>STRING</c> without its quotes and with its escapes read, a name without quotes as written.
/// </remarks>
public sealed class WardleyDocument : MermaidDocument
{
	public override string DiagramType => "wardley";

	/// <summary>
	/// The text of the last <c>title</c> statement, or <c>null</c> when there is none. An empty title is no title, and
	/// the front matter's title stands.
	/// </summary>
	public string? DiagramTitle { get; set; }

	/// <summary>The last <c>size [width, height]</c> statement, or <c>null</c>.</summary>
	public WardleySize? Size { get; set; }

	/// <summary>The stages of the last <c>evolution</c> statement, two or more, or an empty list when there is none.</summary>
	public List<WardleyStage> Stages { get; init; } = [];

	/// <summary>The <c>anchor</c> statements, which the db adds as nodes of the class <c>anchor</c> before the components.</summary>
	public List<WardleyAnchor> Anchors { get; init; } = [];

	/// <summary>The <c>component</c> statements outside a pipeline.</summary>
	public List<WardleyComponent> Components { get; init; } = [];

	/// <summary>The links, each a line of two names.</summary>
	public List<WardleyLink> Links { get; init; } = [];

	/// <summary>The <c>evolve</c> statements. The db ignores one whose name is no node's id.</summary>
	public List<WardleyEvolve> Evolves { get; init; } = [];

	/// <summary>The <c>pipeline</c> statements. The db refuses one whose parent is no node's id.</summary>
	public List<WardleyPipeline> Pipelines { get; init; } = [];

	/// <summary>The <c>note</c> statements.</summary>
	public List<WardleyNote> Notes { get; init; } = [];

	/// <summary>
	/// The position of the first <c>annotations</c> statement, or <c>null</c>. The db reads only the first, so the model
	/// keeps only the first.
	/// </summary>
	public WardleyPosition? AnnotationsBox { get; set; }

	/// <summary>The <c>annotation</c> statements.</summary>
	public List<WardleyAnnotation> Annotations { get; init; } = [];

	/// <summary>The <c>accelerator</c> statements.</summary>
	public List<WardleyAccelerator> Accelerators { get; init; } = [];

	/// <summary>The <c>deaccelerator</c> statements.</summary>
	public List<WardleyAccelerator> Deaccelerators { get; init; } = [];
}

/// <summary>A position as the source writes it, <c>[visibility, evolution]</c>.</summary>
public readonly record struct WardleyPosition(double Visibility, double Evolution);

/// <summary>The canvas size of <c>size [width, height]</c>, whole numbers as <c>parseInt</c> reads <c>INT</c>.</summary>
public readonly record struct WardleySize(double Width, double Height);

/// <summary>The label offset of <c>label [x, y]</c>, whole numbers with their signs.</summary>
public readonly record struct WardleyOffset(double X, double Y);

/// <summary>A stage of <c>evolution</c>: <c>name</c>, <c>name@boundary</c>, <c>name / second</c> or both.</summary>
public sealed class WardleyStage(string name)
{
	/// <summary>The name. The db trims it.</summary>
	public string Name { get; set; } = name;

	/// <summary>The decimal after <c>@</c>, or <c>null</c>.</summary>
	public double? Boundary { get; set; }

	/// <summary>The name after <c>/</c>, or <c>null</c>. The db shows the stage as <c>name / second</c>, both trimmed.</summary>
	public string? SecondName { get; set; }
}

/// <summary><c>anchor name [visibility, evolution]</c>.</summary>
public sealed class WardleyAnchor(string name, double visibility, double evolution)
{
	public string Name { get; set; } = name;

	public double Visibility { get; set; } = visibility;

	public double Evolution { get; set; } = evolution;
}

/// <summary>
/// <c>component name [visibility, evolution]</c>, then optionally <c>label [x, y]</c>, a sourcing strategy in brackets
/// and <c>inertia</c> or <c>(inertia)</c>.
/// </summary>
public sealed class WardleyComponent(string name, double visibility, double evolution)
{
	public string Name { get; set; } = name;

	public double Visibility { get; set; } = visibility;

	public double Evolution { get; set; } = evolution;

	/// <summary>The offset of <c>label [x, y]</c>, or <c>null</c>.</summary>
	public WardleyOffset? Label { get; set; }

	/// <summary>The strategy of <c>(build)</c>, <c>(buy)</c>, <c>(outsource)</c> or <c>(market)</c>, or <c>null</c>.</summary>
	public WardleyStrategy? Strategy { get; set; }

	/// <summary>Whether the statement says <c>inertia</c>.</summary>
	public bool Inertia { get; set; }
}

/// <summary>The sourcing strategies of the grammar's <c>STRATEGY</c>.</summary>
public enum WardleyStrategy
{
	Build,
	Buy,
	Outsource,
	Market,
}

/// <summary>
/// A link: <c>from</c>, an optional port, an optional arrow, <c>to</c>, an optional port and an optional
/// <c>; label</c>. The names are as written. The db resolves each to a node's id, or to the id of the first node whose
/// label it is.
/// </summary>
public sealed class WardleyLink(string from, string to)
{
	public string From { get; set; } = from;

	public string To { get; set; } = to;

	/// <summary>The port after <see cref="From"/>: <c>+&gt;</c>, <c>+&lt;</c> or <c>+&lt;&gt;</c>, or <c>null</c>.</summary>
	public WardleyFlow? FromPort { get; set; }

	/// <summary>The arrow, or <c>null</c> for a link without one.</summary>
	public WardleyArrow? Arrow { get; set; }

	/// <summary>
	/// The text between the quotes of a <see cref="WardleyArrow.Flow"/> arrow, <c>+'text'&gt;</c>, which holds no
	/// <c>'</c>. <c>null</c> for the other arrows.
	/// </summary>
	public string? ArrowLabel { get; set; }

	/// <summary>The end of a <see cref="WardleyArrow.Flow"/> arrow: <c>&gt;</c>, <c>&lt;</c> or <c>&lt;&gt;</c>. <c>null</c> for the other arrows.</summary>
	public WardleyFlow? ArrowFlow { get; set; }

	/// <summary>The port after <see cref="To"/>, or <c>null</c>.</summary>
	public WardleyFlow? ToPort { get; set; }

	/// <summary>The text after <c>;</c>, trimmed as the value converter trims it, or <c>null</c>.</summary>
	public string? Label { get; set; }
}

/// <summary>The arrows of the grammar's <c>ARROW</c> and <c>LINK_ARROW</c>.</summary>
public enum WardleyArrow
{
	/// <summary><c>-&gt;</c>.</summary>
	Plain,

	/// <summary><c>--&gt;</c>.</summary>
	Solid,

	/// <summary><c>-.-&gt;</c>, which the db draws dashed.</summary>
	Dashed,

	/// <summary><c>&gt;</c>.</summary>
	Head,

	/// <summary><c>+'label'&gt;</c>, <c>+'label'&lt;</c> or <c>+'label'&lt;&gt;</c>.</summary>
	Flow,
}

/// <summary>The directions of the ports and flow arrows: <c>&gt;</c>, <c>&lt;</c> and <c>&lt;&gt;</c>.</summary>
public enum WardleyFlow
{
	Forward,
	Backward,
	Both,
}

/// <summary><c>evolve name target</c>.</summary>
public sealed class WardleyEvolve(string component, double target)
{
	public string Component { get; set; } = component;

	public double Target { get; set; } = target;
}

/// <summary>
/// <c>pipeline parent { ... }</c> with one <c>component name [evolution]</c> per line. The db gives each component the
/// id <c>parent_name</c> and the parent's visibility.
/// </summary>
public sealed class WardleyPipeline(string parent)
{
	public string Parent { get; set; } = parent;

	/// <summary>The components, one or more.</summary>
	public List<WardleyPipelineComponent> Components { get; init; } = [];
}

/// <summary><c>component name [evolution]</c> in a pipeline, with an optional <c>label [x, y]</c>.</summary>
public sealed class WardleyPipelineComponent(string name, double evolution)
{
	public string Name { get; set; } = name;

	public double Evolution { get; set; } = evolution;

	public WardleyOffset? Label { get; set; }
}

/// <summary><c>note "text" [visibility, evolution]</c>.</summary>
public sealed class WardleyNote(string text, double visibility, double evolution)
{
	public string Text { get; set; } = text;

	public double Visibility { get; set; } = visibility;

	public double Evolution { get; set; } = evolution;
}

/// <summary>
/// <c>annotation number,[visibility, evolution] "text"</c>. The grammar names the position's values <c>x</c> and
/// <c>y</c>, and the db reads them as visibility and evolution.
/// </summary>
public sealed class WardleyAnnotation(double number, double visibility, double evolution, string text)
{
	/// <summary>The number, a whole number as <c>parseInt</c> reads <c>INT</c>.</summary>
	public double Number { get; set; } = number;

	public double Visibility { get; set; } = visibility;

	public double Evolution { get; set; } = evolution;

	public string Text { get; set; } = text;
}

/// <summary>
/// <c>accelerator name [visibility, evolution]</c> or <c>deaccelerator name [visibility, evolution]</c>. The grammar
/// names the position's values <c>x</c> and <c>y</c>, and the db reads them as visibility and evolution.
/// </summary>
public sealed class WardleyAccelerator(string name, double visibility, double evolution)
{
	public string Name { get; set; } = name;

	public double Visibility { get; set; } = visibility;

	public double Evolution { get; set; } = evolution;
}
