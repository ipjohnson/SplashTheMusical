using SplashTheMusical.Themes;

namespace SplashTheMusical.Looks;

/// <summary>
/// How diagrams are drawn: config defaults, a theme, styles for class names and options that a renderer or a layout
/// reads. <see cref="MermaidOptions.Look"/> and <see cref="RenderOptions.Look"/> name one of the looks a
/// <see cref="Mermaid"/> is given. With none named, a diagram is drawn in <see cref="MermaidJsLook"/>.
/// </summary>
/// <remarks>
/// A diagram module reads the config, the theme variables and <see cref="DiagramRenderContext.Look"/>, and never the
/// look's name. A member a later version adds has a default, so a host's look compiles unchanged. An implementation is
/// immutable and thread safe.
/// </remarks>
public interface IDiagramLook
{
	/// <summary>The name <see cref="MermaidOptions.Look"/> and <see cref="RenderOptions.Look"/> give.</summary>
	string Name { get; }

	/// <summary>
	/// Config between mermaid's default config and the site config, as a mapping such as the site config is: keys such
	/// as <c>theme</c>, <c>look</c>, <c>themeVariables</c>, <c>fontFamily</c> and <c>flowchart.rankSpacing</c>. The
	/// site config, the front matter and the directives override it, unless <see cref="MermaidOptions.LockedKeys"/>
	/// locks a key. Its <c>secure</c> key is ignored. <c>null</c> sets nothing.
	/// </summary>
	MermaidValue? ConfigDefaults { get; }

	/// <summary>
	/// Themes the look adds to the <see cref="Mermaid"/>'s <see cref="IThemeProvider"/>, which a <c>theme</c> of the
	/// config can name, such as the one <see cref="ConfigDefaults"/> names. A theme of this provider wins over one of the
	/// same name. <c>null</c> adds none.
	/// </summary>
	IThemeProvider? Themes => null;

	/// <summary>
	/// Styles for class names a diagram uses without a <c>classDef</c>, such as <c>done</c>. A <c>classDef</c> of the
	/// same name in the diagram wins.
	/// </summary>
	IReadOnlyList<LookClass> Classes => [];

	/// <summary>What a renderer or a layout does that no config key or style expresses.</summary>
	LookOptions Options => LookOptions.Default;
}

/// <summary>
/// The styles of a class a look gives, which apply as a diagram's <c>classDef</c> of <paramref name="Name"/> with
/// <paramref name="Styles"/> does. Each style is one declaration, such as <c>fill:#f9f</c>, and one that a
/// <c>classDef</c> could not hold is left out.
/// </summary>
/// <param name="Name">The class name, as a diagram's <c>class</c> statement gives it.</param>
/// <param name="Styles">The declarations of the diagram's shapes, or labels with HTML labels on.</param>
public sealed record LookClass(string Name, IReadOnlyList<string> Styles)
{
	/// <summary>The declarations of the label text, with <c>color</c> read as <c>fill</c>. Default: none.</summary>
	public IReadOnlyList<string> TextStyles { get; init; } = [];
}

/// <summary>
/// The typed options of a look, which <see cref="DiagramRenderContext.Look"/> gives a renderer or a layout. Each is off
/// in <see cref="Default"/>, which <see cref="MermaidJsLook"/> uses.
/// </summary>
public sealed record LookOptions
{
	public static LookOptions Default { get; } = new();

	/// <summary>
	/// Whether every edge label of a flowchart, state, class, ER, requirement or block diagram, and the text of a C4
	/// relation, is drawn on a box at full opacity after every line, so no line shows through it, also where mermaid.js
	/// draws no box or a translucent one. The box has the colour mermaid.js gives the type's label background, or else
	/// the theme's <c>edgeLabelBackground</c>, laid over the theme's <c>background</c> where the colour has an alpha.
	/// Default: <c>false</c>.
	/// </summary>
	public bool OpaqueEdgeLabels { get; init; }

	/// <summary>
	/// Whether an edge label of a flowchart, state, class, ER, requirement or block diagram that the layout puts on
	/// another label or on a node is moved to the nearest free place on or beside its own edge, and the diagram grows
	/// to hold it. Default: <c>false</c>, which keeps mermaid.js's places, where a self loop's label can cover another.
	/// </summary>
	public bool SeparateEdgeLabels { get; init; }

	/// <summary>
	/// Whether the SVG is written smaller for the same picture, in either <see cref="SvgOutput"/>: a definition such as a
	/// <c>marker</c>, a <c>filter</c> or a gradient only where the document names its id, coordinates and lengths to 2
	/// decimals and scale factors to 6, each class name of an element once, no empty <c>g</c> or <c>defs</c> whose id
	/// nothing names, and in <see cref="SvgOutput.Attributes"/> one clip per arrowhead shape rather than one per arrowhead.
	/// The stylesheet is the same. Default: <c>false</c>, which writes what mermaid.js writes.
	/// </summary>
	public bool CompactOutput { get; init; }

	/// <summary>
	/// The corner radius of the outlines mermaid.js draws as square rects: a node's square rect in a flowchart, state,
	/// class, ER, requirement or block diagram, a group's frame, a sequence diagram's participant box and note, and a
	/// packet diagram's block. A
	/// shape mermaid.js rounds itself, such as a flowchart's <c>(rounded)</c> node, keeps its radius, which the theme's
	/// <c>radius</c> gives. Default: <c>null</c>, which keeps mermaid.js's corners.
	/// </summary>
	public double? CornerRadius { get; init; }

	/// <summary>
	/// A factor on the spacing between nodes, layers and edges of a flowchart, state, class, ER or requirement diagram
	/// that the layered engine lays out, as <c>layout: elk</c> asks. mermaid.js's ELK input fixes these spacings, and
	/// the dagre port reads <c>nodeSpacing</c> and <c>rankSpacing</c> from the config instead. Default: 1.
	/// </summary>
	public double LayeredSpacing { get; init; } = 1;
}
