// Upstream: packages/mermaid/src/diagrams/venn/styles.ts
using SplashTheMusical.Config;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Venn;

/// <summary>The Venn diagram's styles: the rules of <c>getStyles</c> in <c>styles.ts</c>, filled from the theme variables.</summary>
/// <remarks>
/// mermaid.js colours a text node's HTML with <c>color</c>. STM draws it as SVG text, so the <c>.venn-text-node</c> rule
/// gives the colour as <c>fill</c>. A declaration whose theme variable is missing or outside
/// <see cref="CssDeclaration"/>'s grammar is left out, as mermaid.js's stylis drops an empty one.
/// </remarks>
internal static class VennStyles
{
	public static List<CssRule> Rules(MermaidConfig config)
	{
		ArgumentNullException.ThrowIfNull(config);
		var options = config.ThemeVariables;
		MermaidValue? Option(string name) => options is { Kind: MermaidValueKind.Mapping } ? options[name] : null;
		CssDeclaration? Theme(string property, string name) => CssDeclaration.FromTheme(property, Option(name));
		CssDeclaration? Fixed(string property, string value) => CssDeclaration.FromTheme(property, value);
		return
		[
			Rule(".venn-title", Fixed("font-size", "32px"), Theme("fill", "vennTitleTextColor"), Theme("font-family", "fontFamily")),
			Rule(".venn-circle text", Fixed("font-size", "48px"), Theme("font-family", "fontFamily")),
			Rule(".venn-intersection text", Fixed("font-size", "48px"), Theme("fill", "vennSetTextColor"), Theme("font-family", "fontFamily")),
			Rule(".venn-text-node", Theme("font-family", "fontFamily"), Theme("fill", "vennSetTextColor")),
		];
	}

	private static CssStyleRule Rule(string selector, params ReadOnlySpan<CssDeclaration?> declarations) => new(CssSelector.Parse(selector), declarations);
}
