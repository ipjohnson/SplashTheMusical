using SplashTheMusical.Config;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Looks;

/// <summary>
/// mermaid.js's look: mermaid's default config and themes, and the stylesheet of mermaid's <c>createUserStyles</c>.
/// Every <see cref="Mermaid"/> knows it, and draws in it when no look is named.
/// </summary>
public sealed class MermaidJsLook : IDiagramLook
{
	private MermaidJsLook()
	{
	}

	public static MermaidJsLook Default { get; } = new();

	/// <summary><c>mermaid</c>.</summary>
	public string Name => "mermaid";

	public MermaidValue? ConfigDefaults => null;
}

/// <summary>
/// The rules a look in the core adds to mermaid.js's stylesheet. A look that does not implement it draws
/// <see cref="MermaidJsLook"/>'s stylesheet alone. It is internal because <see cref="CssRule"/> is.
/// </summary>
internal interface ILookRules
{
	/// <summary>
	/// The rules that follow the rules of the diagram type's own <c>styles</c> function, for a diagram of
	/// <paramref name="diagramType"/>, from the resolved config alone. The diagram's classes and element rules follow
	/// them.
	/// </summary>
	IReadOnlyList<CssRule> TypeRules(string diagramType, MermaidConfig config);
}
