namespace SplashTheMusical.Rendering;

/// <summary>
/// A class a diagram defines with <c>classDef</c>, as mermaid's diagram databases return it from <c>getClasses</c>.
/// Each style is one declaration from the source, such as <c>fill:#f9f</c>. The text styles are the ones the
/// diagram also applies to label text.
/// </summary>
internal sealed class StyleClass(string id, IReadOnlyList<string> styles, IReadOnlyList<string> textStyles)
{
	public string Id { get; } = id;

	public IReadOnlyList<string> Styles { get; } = styles;

	public IReadOnlyList<string> TextStyles { get; } = textStyles;
}
