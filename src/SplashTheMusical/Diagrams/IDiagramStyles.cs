using SplashTheMusical.Config;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams;

/// <summary>A core module whose diagram type has a <c>styles</c> function of its own.</summary>
internal interface IDiagramStyles
{
	/// <summary>
	/// The rules of the type's <c>styles</c> function, which the stylesheet puts after the shared rules. They depend on
	/// the config alone, so <see cref="MermaidStyles"/> writes them once for every diagram of the type and config. A
	/// selector names the SVG's id with <see cref="CssSelector.SvgId"/>.
	/// </summary>
	IReadOnlyList<CssRule> StyleRules(MermaidConfig config);
}
