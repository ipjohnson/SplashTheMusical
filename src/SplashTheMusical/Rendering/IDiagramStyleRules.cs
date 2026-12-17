using SplashTheMusical.Config;

namespace SplashTheMusical.Rendering;

/// <summary>
/// The rules a diagram type's <c>styles</c> function adds to the stylesheet. <see cref="Diagrams.DiagramModuleBase"/>
/// gives them, and <see cref="MermaidStyles"/> asks the module of its key for them.
/// </summary>
internal interface IDiagramStyleRules
{
	IReadOnlyList<CssRule> StyleRules(MermaidConfig config);
}
