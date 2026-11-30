using SplashTheMusical.Config;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Looks;

/// <summary>
/// mermaid.js's look: mermaid's default config and themes, and the stylesheet of mermaid's <c>createUserStyles</c>.
/// Every <see cref="Mermaid"/> knows it, and draws in it when no look is named.
/// </summary>
public sealed class MermaidJsLook : IDiagramLook, ILookRules
{
	private MermaidJsLook()
	{
	}

	public static MermaidJsLook Default { get; } = new();

	/// <summary><c>mermaid</c>.</summary>
	public string Name => "mermaid";

	public MermaidValue? ConfigDefaults => null;

	List<CssRule> ILookRules.Stylesheet(MermaidConfig config, IReadOnlyList<CssRule> diagramRules, IReadOnlyList<StyleClass> classes) =>
		MermaidStylesheet.Build(config, diagramRules, classes);
}

/// <summary>
/// The stylesheet a look in the core gives a diagram type. A look that does not implement it draws
/// <see cref="MermaidJsLook"/>'s. It is internal because <see cref="CssRule"/> is.
/// </summary>
internal interface ILookRules
{
	/// <summary>
	/// The rules of the diagram before the layout's element rules: from the resolved config, the rules of the diagram
	/// type's own <c>styles</c> function and the classes, the diagram's own with the look's it does not define.
	/// </summary>
	List<CssRule> Stylesheet(MermaidConfig config, IReadOnlyList<CssRule> diagramRules, IReadOnlyList<StyleClass> classes);
}
