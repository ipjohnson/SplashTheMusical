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
}
