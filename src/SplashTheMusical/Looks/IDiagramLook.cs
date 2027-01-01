using SplashTheMusical.Diagrams;
using SplashTheMusical.Themes;

namespace SplashTheMusical.Looks;

/// <summary>
/// How diagrams are drawn: config defaults, a theme, styles for class names and options that a renderer or a layout
/// reads. <see cref="MermaidOptions.Look"/> and <see cref="RenderOptions.Look"/> name one of the looks a
/// <see cref="Mermaid"/> is given, and <see cref="MermaidOptions.DiagramLook"/> and <see cref="RenderOptions.DiagramLook"/>
/// give any look. With none named or given, a diagram is drawn in <see cref="StmDefaultLook"/>. A diagram's own
/// <c>%% @look</c> annotation names a look over the host's unless <see cref="MermaidOptions.LockLook"/> is set.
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
	/// The diagram types drawn in STM's enhanced layout, each by its <see cref="IDiagramModule.DiagramType"/>, such as
	/// <c>gantt</c>. A type that has no enhanced layout is drawn as without its entry. <see cref="StmDefaultLook"/>, the
	/// looks of <see cref="StmLook.All"/> and every <see cref="ColorSchemeLook"/> hold the types that are finished.
	/// Default: none, which keeps mermaid.js's layout of every type.
	/// </summary>
	public IReadOnlyList<string> EnhancedTypes { get; init; } = [];

	/// <summary>Whether <see cref="EnhancedTypes"/> holds <paramref name="diagramType"/>, which a module asks of its own type.</summary>
	public bool Enhances(string diagramType)
	{
		foreach (var type in EnhancedTypes)
		{
			if (string.Equals(type, diagramType, StringComparison.Ordinal))
			{
				return true;
			}
		}

		return false;
	}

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

	/// <summary>
	/// A soft shadow under each node of a flowchart, state, class, ER, requirement or block diagram, and under a
	/// sequence diagram's participant boxes and notes, drawn as stacked copies of the outline with no <c>filter</c>, so
	/// that both outputs draw it. A node of the class <c>active</c> gets <see cref="LookShadow.ActiveColor"/>'s glow
	/// instead. Default: <c>null</c>, no shadow.
	/// </summary>
	public LookShadow? Shadow { get; init; }

	/// <summary>
	/// A vertical gradient laid over the fill of each node, participant box and note that <see cref="Shadow"/> draws
	/// under, whatever colour the fill is. Default: <c>null</c>, a flat fill.
	/// </summary>
	public LookSheen? Sheen { get; init; }

	/// <summary>
	/// How much a diagram in the <c>handDrawn</c> look draws, in each type that draws through STM's port of roughjs, such
	/// as flowchart, state, class, ER, requirement, venn, use case and agentflow diagrams. Default:
	/// <see cref="HandDrawnDetail.Light"/>. <see cref="HandDrawnDetail.Heavy"/> writes what mermaid.js writes. The
	/// config's <c>handDrawn</c>, <see cref="Config.MermaidConfig.HandDrawnDetail"/>, wins over it when it is set.
	/// </summary>
	public HandDrawnDetail HandDrawnDetail { get; init; }
}

/// <summary>
/// How much a diagram in the <c>handDrawn</c> look draws, which the config's <c>handDrawn</c> or
/// <see cref="LookOptions.HandDrawnDetail"/> gives.
/// </summary>
public enum HandDrawnDetail
{
	/// <summary>
	/// The default. STM's own drawing, not mermaid.js's: the same sketchy outlines and fills in the same colours, written
	/// with a fraction of the characters, about as many as the classic look writes.
	/// <list type="bullet">
	/// <item>roughjs draws with <c>disableMultiStroke</c> and <c>disableMultiStrokeFill</c>, so an outline is one rough
	/// stroke and each line of a fill one stroke.</item>
	/// <item>A hachure fill whose lines are at least as wide as they are apart, which covers its shape, as the fill of a
	/// node and of a group does, is one filled path. A fill of <c>none</c> draws nothing.</item>
	/// <item>Each line of any other hachure, cross-hatch, zigzag or dashed fill is written as a straight line between the
	/// ends roughjs gives it, and all of a fill's lines are one <c>path</c>.</item>
	/// <item>An edge keeps the classic look's path, so each marker has the classic look's angle.</item>
	/// <item>A node has the size its geometry gives it, as in the classic look, and not the reach of its strokes.</item>
	/// <item>Each number of these paths has at most 2 decimals, and a command is relative where that is shorter.</item>
	/// </list>
	/// A <c>handDrawnSeed</c> gives the same SVG on each render, as in <see cref="Heavy"/>, but not the same strokes as
	/// <see cref="Heavy"/>.
	/// </summary>
	Light,

	/// <summary>
	/// mermaid.js's drawing: each roughjs call as mermaid.js makes it, so the strokes land where mermaid.js's do: an
	/// outline drawn twice, each line of a hachure fill as two bowed curves, and each number in full. It writes about 20
	/// times the characters of <see cref="Light"/> and takes about 40 times as long.
	/// </summary>
	Heavy,
}

/// <summary>
/// A shadow under a node: its offset, how far it spreads, its colour and its opacity under the node. A colour is a CSS
/// colour khroma reads, such as <c>#1e293b</c>, at full opacity.
/// </summary>
/// <remarks>
/// The shadow is 3 to 6 copies of the node's outline, one more for each 2 units of <see cref="Blur"/>, each grown by a
/// stroke of its own width, so the opacity falls off towards the outer edge.
/// </remarks>
/// <exception cref="ArgumentException">A colour is not one STM reads, or an opacity or length is out of range.</exception>
public sealed record LookShadow
{
	/// <param name="offsetX">The shadow's offset to the right.</param>
	/// <param name="offsetY">The shadow's offset downwards.</param>
	/// <param name="blur">How far past the outline the shadow fades out.</param>
	/// <param name="color">The shadow's colour.</param>
	/// <param name="opacity">The opacity under the node, from 0 to 1.</param>
	public LookShadow(double offsetX, double offsetY, double blur, string color, double opacity)
	{
		OffsetX = offsetX;
		OffsetY = offsetY;
		Blur = blur;
		Color = color;
		Opacity = opacity;
	}

	/// <summary>The shadow's offset to the right.</summary>
	public double OffsetX { get; init => field = LookChecks.Offset(value, nameof(OffsetX)); }

	/// <summary>The shadow's offset downwards.</summary>
	public double OffsetY { get; init => field = LookChecks.Offset(value, nameof(OffsetY)); }

	/// <summary>How far past the outline the shadow fades out. 0 draws one copy of the outline, a hard shadow.</summary>
	public double Blur { get; init => field = LookChecks.Length(value, nameof(Blur)); }

	/// <summary>The shadow's colour.</summary>
	public string Color { get; init => field = LookChecks.Color(value, nameof(Color)); }

	/// <summary>The opacity under the node, from 0 to 1.</summary>
	public double Opacity { get; init => field = LookChecks.Opacity(value, nameof(Opacity)); }

	/// <summary>
	/// The colour of a glow centred under a node of the class <c>active</c>, which takes the place of its shadow, or
	/// <c>null</c> to draw the node's shadow. Default: <c>null</c>.
	/// </summary>
	public string? ActiveColor { get; init => field = value is null ? null : LookChecks.Color(value, nameof(ActiveColor)); }

	/// <summary>The opacity of the glow under the node. Default: 0.5.</summary>
	public double ActiveOpacity { get; init => field = LookChecks.Opacity(value, nameof(ActiveOpacity)); } = 0.5;

	/// <summary>How far past the outline the glow fades out. Default: 10.</summary>
	public double ActiveBlur { get; init => field = LookChecks.Length(value, nameof(ActiveBlur)); } = 10;
}

/// <summary>
/// A gradient laid over a fill, from <see cref="TopOpacity"/> of <see cref="Color"/> at the top to
/// <see cref="BottomOpacity"/> of <see cref="BottomColor"/> at the bottom. A colour is a CSS colour khroma reads, at
/// full opacity.
/// </summary>
/// <exception cref="ArgumentException">A colour is not one STM reads, or an opacity is out of range.</exception>
public sealed record LookSheen
{
	/// <param name="topOpacity">The gradient's opacity at the top, from 0 to 1.</param>
	/// <param name="bottomOpacity">The gradient's opacity at the bottom, from 0 to 1.</param>
	public LookSheen(double topOpacity, double bottomOpacity)
	{
		TopOpacity = topOpacity;
		BottomOpacity = bottomOpacity;
	}

	/// <summary>The gradient's opacity at the top, from 0 to 1.</summary>
	public double TopOpacity { get; init => field = LookChecks.Opacity(value, nameof(TopOpacity)); }

	/// <summary>The gradient's opacity at the bottom, from 0 to 1.</summary>
	public double BottomOpacity { get; init => field = LookChecks.Opacity(value, nameof(BottomOpacity)); }

	/// <summary>The gradient's colour. Default: <c>#ffffff</c>.</summary>
	public string Color { get; init => field = LookChecks.Color(value, nameof(Color)); } = "#ffffff";

	/// <summary>The colour at the bottom, or <c>null</c> for <see cref="Color"/>. Default: <c>null</c>.</summary>
	public string? BottomColor { get; init => field = value is null ? null : LookChecks.Color(value, nameof(BottomColor)); }

	/// <summary>
	/// Whether <paramref name="text"/> can be read on <paramref name="fill"/> with the gradient between them. A white one
	/// hides the light texts on the boxes of a dark theme that a source sets. Each colour is <c>#rrggbb</c>.
	/// </summary>
	internal bool KeepsReadable(string text, string fill)
	{
		var light = SchemeColor.Mix(SchemeColor.FromKhroma(Color), SchemeColor.FromKhroma(BottomColor ?? Color), 0.5);
		var behind = SchemeColor.Mix(light, SchemeColor.FromKhroma(fill), (TopOpacity + BottomOpacity) / 2);
		return SchemeColor.Contrast(SchemeColor.FromKhroma(text), behind) >= DiagramTones.TextContrast;
	}
}
