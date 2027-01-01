using System.Diagnostics.CodeAnalysis;

namespace SplashTheMusical;

/// <summary>
/// The options of a <see cref="Mermaid"/> instance, for every call it serves. The options argument of a call overrides
/// them.
/// </summary>
public sealed record MermaidOptions
{
	/// <summary>
	/// The site config, as mermaid.js's <c>initialize</c> takes it: the config every diagram starts from, under its front
	/// matter and directives. <c>null</c> is mermaid's default config.
	/// </summary>
	public MermaidValue? SiteConfig { get; init; }

	/// <summary>The limits on the work one call does.</summary>
	public ResourceLimits Limits { get; init; } = ResourceLimits.Default;

	/// <summary>
	/// The config keys a diagram cannot change, which mermaid.js calls <c>secure</c>. When set, it replaces the
	/// <c>secure</c> list of <see cref="SiteConfig"/>. <c>null</c> keeps that list, which is mermaid's by default.
	/// </summary>
	public IReadOnlyList<string>? LockedKeys { get; init; }

	/// <summary>
	/// Whether an image node's <c>http</c> or <c>https</c> URL is drawn, as an <c>image</c> the viewer loads. STM never
	/// fetches it. Default: <c>false</c>, so only a <c>data:</c> PNG or SVG image is drawn, and a remote image gives a
	/// warning.
	/// </summary>
	public bool AllowRemoteImages { get; init; }

	/// <summary>How the SVG holds its styles. Default: <see cref="SvgOutput.Stylesheet"/>, mermaid.js's stylesheet.</summary>
	public SvgOutput Output { get; init; } = SvgOutput.Stylesheet;

	/// <summary>
	/// The <see cref="Looks.IDiagramLook.Name"/> of the look diagrams are drawn in, one of the looks the
	/// <see cref="Mermaid"/> is given or knows, as <see cref="Mermaid.CoreLooks"/> lists them. <c>mermaid</c> draws every
	/// type as mermaid.js does. Default: <c>null</c>, <see cref="Looks.StmDefaultLook"/>'s. It and
	/// <see cref="DiagramLook"/> are not both set. A diagram's <c>%% @look</c> annotation wins over it, unless
	/// <see cref="LockLook"/> is set.
	/// </summary>
	public string? Look { get; init; }

	/// <summary>
	/// Whether a diagram cannot change its look: a <c>%% @look</c> annotation of its source is not followed, whether the
	/// instance or the render gives the look. <see cref="StrictStyling"/> does not follow one either. Default:
	/// <c>false</c>, so a diagram with <c>%% @look mermaid</c> is drawn in the look <c>mermaid</c>.
	/// </summary>
	public bool LockLook { get; init; }

	/// <summary>
	/// The look diagrams are drawn in, which the <see cref="Mermaid"/> need not be given, such as one
	/// <see cref="Looks.LookDesign.ToLook"/> makes. It and <see cref="Look"/> are not both set. Default: <c>null</c>.
	/// </summary>
	public Looks.IDiagramLook? DiagramLook { get; init; }

	/// <summary>
	/// The host's styling policy, which drops the styling a diagram's author wrote. Default: <c>null</c>, and a
	/// diagram's own styling applies as in mermaid.js.
	/// </summary>
	public StrictStyling? StrictStyling { get; init; }

	/// <summary>
	/// The host's policy for a diagram's <c>animation</c> block. It applies to <see cref="IMermaidParser.Parse"/> too, so
	/// <see cref="AnimationProblemMode.Refuse"/> refuses a source whose block has an error. Default:
	/// <see cref="AnimationOptions.Default"/>.
	/// </summary>
	public AnimationOptions Animation { get; init; } = AnimationOptions.Default;

	/// <summary>
	/// Whether <c>elk</c> and <c>elk.box</c> without an <see cref="Layout.Elk.IElkLayoutEngine"/> are laid out with the
	/// dagre port, as before the engine of <c>layout: dread</c> took them. The conformance harness sets it for L3 and for
	/// the tests that measure the dagre port against the oracle, because that engine claims no parity. Its pictures leave
	/// it unset.
	/// </summary>
	internal bool DagreForElk { get; init; }

	public static MermaidOptions Default { get; } = new();
}

/// <summary>The options of one parse. A property left <c>null</c> takes its value from <see cref="MermaidOptions"/>.</summary>
public sealed record ParseOptions
{
	public ResourceLimits? Limits { get; init; }

	/// <summary>
	/// The presets and libraries a mockup's <c>preset</c> and <c>use</c> name for this parse. Default: the registry the
	/// mockup module was built with. No other diagram type reads it.
	/// </summary>
	[Experimental("STM0001")]
	public MockupRegistry? MockupRegistry { get; init; }
}

/// <summary>The options of one render. A property left <c>null</c> takes its value from <see cref="MermaidOptions"/>.</summary>
public sealed record RenderOptions
{
	/// <summary>The <c>id</c> of the <c>svg</c> element, which scopes its stylesheet. It is a CSS identifier. Default: <c>mermaid</c>.</summary>
	public string? SvgId { get; init; }

	/// <inheritdoc cref="MermaidOptions.SiteConfig"/>
	public MermaidValue? SiteConfig { get; init; }

	public ResourceLimits? Limits { get; init; }

	/// <inheritdoc cref="MermaidOptions.AllowRemoteImages"/>
	public bool? AllowRemoteImages { get; init; }

	/// <inheritdoc cref="MermaidOptions.Output"/>
	public SvgOutput? Output { get; init; }

	/// <summary>
	/// The <see cref="Looks.IDiagramLook.Name"/> of the look the diagram is drawn in, one of the looks the
	/// <see cref="Mermaid"/> is given or knows. It and <see cref="DiagramLook"/> are not both set. When either is set, it
	/// overrides <see cref="MermaidOptions.Look"/> and <see cref="MermaidOptions.DiagramLook"/>. A diagram's
	/// <c>%% @look</c> annotation wins over both, unless <see cref="MermaidOptions.LockLook"/> is set.
	/// </summary>
	public string? Look { get; init; }

	/// <summary>
	/// The look the diagram is drawn in, which the <see cref="Mermaid"/> need not be given. It and <see cref="Look"/> are
	/// not both set. A look the instance knows draws as when it is named. Another is resolved on its first render and kept
	/// for the next, by reference, or by value for a <see cref="Looks.StmLook"/>, whose <see cref="Looks.StmLook.Design"/>
	/// is compared, and a <see cref="Looks.ColorSchemeLook"/>, so a look made again from an equal design per render costs
	/// what a named look does. An instance keeps the 64 looks used last.
	/// </summary>
	public Looks.IDiagramLook? DiagramLook { get; init; }

	/// <inheritdoc cref="MermaidOptions.StrictStyling"/>
	public StrictStyling? StrictStyling { get; init; }

	/// <summary>
	/// The host's policy for the diagram's <c>animation</c> block. A <c>RenderSvg</c> of a source parses with it.
	/// </summary>
	public AnimationOptions? Animation { get; init; }

	/// <summary>
	/// The name of the state a mockup is drawn in, one of its <c>states</c>, as a host that shows the states as tabs
	/// draws each. Default: none, and a mockup with states draws every state in a row, each with its name under it.
	/// No other diagram type reads it.
	/// </summary>
	/// <exception cref="MermaidParseException">A render of a mockup that has no state of the name.</exception>
	public string? State { get; init; }

	/// <summary>
	/// A mockup's data sets by name, each as YAML text, which JSON is too. A set given here replaces the source's set of
	/// that name, and is checked as the source's would be. A name the source does not define is a warning that lists its
	/// sets. Default: none. No other diagram type reads it.
	/// </summary>
	/// <exception cref="MermaidParseException">A render of a mockup with a set that has a problem.</exception>
	public IReadOnlyDictionary<string, string>? Data { get; init; }

	/// <summary>
	/// The presets and libraries a mockup's <c>preset</c> and <c>use</c> name, when the render parses its source. A
	/// render of a <see cref="MermaidDocument"/> draws with the registry its parse read. Default: the registry the
	/// mockup module was built with. No other diagram type reads it.
	/// </summary>
	[Experimental("STM0001")]
	public MockupRegistry? MockupRegistry { get; init; }

	/// <summary>
	/// The ids of the groups a flowchart draws collapsed, as a host that lets a person collapse and expand groups gives
	/// them. They replace what the source says with <c>view: collapsed</c> and what the config's <c>dread.collapse</c>
	/// block collapses, so an empty collection draws every group open. An id that names no group is left out.
	/// <see cref="Mermaid.Groups(string, RenderOptions?)"/> gives a diagram's groups and which of them a render draws
	/// collapsed. Default: none, and the source and the config decide. No other diagram type reads it.
	/// </summary>
	public IReadOnlyCollection<string>? CollapsedGroups { get; init; }

	/// <summary>
	/// The level a diagram drawn one level at a time shows, as a trail of row keys from the top level down separated by
	/// <c>&gt;</c>, such as <c>/plans/{id}/steps &gt; POST &gt; 201 &gt; Step</c>. A <c>&gt;</c> or a <c>\</c> in a key is
	/// escaped with <c>\</c>. A trail that names no level adds a warning to <see cref="Diagnostics"/>, and the top level is
	/// drawn. It replaces the <c>focus</c> of the type's config block, such as <c>openapi</c>. Default: none, and the block's
	/// focus or else the top level is drawn. A type that is not drawn one level at a time does not read it.
	/// </summary>
	public string? Focus { get; init; }

	/// <summary>
	/// The page of the level's rows that a diagram drawn one level at a time shows, from 0. A page past either end draws
	/// the first or the last, as a viewer's pager arrows move. Default: none, and the first page is drawn. A
	/// type that is not drawn one level at a time does not read it.
	/// </summary>
	public int? LevelPage { get; init; }

	/// <summary>
	/// The name of the filter of the level's switch that a diagram drawn one level at a time shows, such as an OpenAPI
	/// schema's <c>required</c>. A name the level's switch does not have adds a warning to <see cref="Diagnostics"/>, and the
	/// filter the level shows first is drawn. Default: none, and the filter the level shows first is drawn, such as a
	/// schema's <c>all</c>. A type that is not drawn one level at a time does not read it.
	/// </summary>
	public string? LevelFilter { get; init; }

	/// <summary>
	/// The rows that are open in place in a diagram drawn as an outline, such as a data document, each as a trail of row
	/// keys from the root as <see cref="Focus"/> takes one. They take the rows the frame has left in the order of the list,
	/// so the same list always draws the same outline, and a row that gets none stays closed. An empty list opens no row. A
	/// trail that names no row adds a warning to <see cref="Diagnostics"/>. It replaces the <c>open</c> of the type's config
	/// block, such as <c>data</c>. Default: <c>null</c>, and the block's list is drawn, or else each row that fits is opened
	/// in the order of the document. A type that is not drawn as an outline does not read it.
	/// </summary>
	public IReadOnlyList<string>? OpenRows { get; init; }

	/// <summary>
	/// The time the diagram is drawn at, as mermaid.js reads <c>new Date()</c>: where a gantt chart draws its today
	/// marker, and the day a gantt date without one resolves against. Its wall-clock time in its offset is the local time
	/// mermaid.js reads. Default: the <see cref="ResourceLimits.TimeProvider"/>'s current time in UTC.
	/// </summary>
	public DateTimeOffset? Now { get; init; }

	/// <summary>
	/// The collection the render adds its warnings to, such as an icon no pack has, an image it does not draw, an item
	/// <see cref="StrictStyling"/> drops, a <c>%% @look</c> that names no look or a problem of the animation block.
	/// Default: none, and the warnings are dropped.
	/// </summary>
	public ICollection<MermaidDiagnostic>? Diagnostics { get; init; }

	/// <summary>
	/// Styles the host resolved earlier with <see cref="IMermaidRenderer.ResolveStyles(MermaidDocument, RenderOptions?)"/>.
	/// The render uses them without asking the style cache when their <see cref="MermaidStyles.Key"/> equals the
	/// document's, and asks the cache when it does not. Default: none.
	/// </summary>
	public MermaidStyles? Styles { get; init; }

	/// <summary>
	/// The seed of the stand-in for <c>Math.random</c> the <c>handDrawn</c> look draws from when <c>handDrawnSeed</c> is
	/// 0, as the conformance tests give each case the oracle's. Default: 0.
	/// </summary>
	internal uint? MathRandomSeed { get; init; }
}

/// <summary>The options of one write of <c>.mmd</c> text.</summary>
public sealed record WriteOptions
{
	/// <summary>The line break between statements. Default: LF.</summary>
	public string NewLine { get; init; } = "\n";

	public static WriteOptions Default { get; } = new();
}
