namespace SplashTheMusical.Rendering;

/// <summary>
/// The text of a stylesheet's rules that do not depend on the diagram, in its parts: the shared rules before the type's
/// own and after them, which every type of one theme shares, the type's own, and the font rules of the config.
/// </summary>
internal sealed class ScopedStylesheet(ScopedMarkup before, ScopedMarkup type, ScopedMarkup after, ScopedMarkup fonts)
{
	/// <summary>The parts in the order they are written.</summary>
	public ScopedMarkup[] Parts { get; } = [before, type, after, fonts];
}
