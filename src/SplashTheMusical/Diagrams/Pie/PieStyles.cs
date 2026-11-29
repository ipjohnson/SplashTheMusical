// Upstream: packages/mermaid/src/diagrams/pie/pieStyles.ts
using SplashTheMusical.Config;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Pie;

/// <summary>The pie chart's styles: the rules of <c>getStyles</c> in <c>pieStyles.ts</c>, filled from the theme variables.</summary>
/// <remarks>
/// <c>scale</c> is outside the allowlist of <see cref="CssDeclaration"/>, so the <c>highlighted</c> rule keeps only its
/// <c>opacity</c>, and <see cref="PieRenderer"/> gives a highlighted slice the scale as a <c>transform</c>. The
/// <c>.pieCircle.highlightedOnHover:hover</c> rule is left out, because the attribute output matches no
/// <c>:hover</c>, so a hovered slice keeps its class and changes nothing. A declaration whose theme variable is missing or outside
/// <see cref="CssDeclaration"/>'s grammar is left out, as mermaid.js's stylis drops an empty one.
/// </remarks>
internal static class PieStyles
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
			Rule(".pieCircle", Theme("stroke", "pieStrokeColor"), Theme("stroke-width", "pieStrokeWidth"), Theme("opacity", "pieOpacity")),
			Rule(".pieCircle.highlighted", Fixed("opacity", "1")),
			Rule(".pieOuterCircle", Theme("stroke", "pieOuterStrokeColor"), Theme("stroke-width", "pieOuterStrokeWidth"), Fixed("fill", "none")),
			Rule(".pieTitleText", Fixed("text-anchor", "middle"), Theme("font-size", "pieTitleTextSize"), Theme("fill", "pieTitleTextColor"), Theme("font-family", "fontFamily")),
			Rule(".slice", Theme("font-family", "fontFamily"), Theme("fill", "pieSectionTextColor"), Theme("font-size", "pieSectionTextSize")),
			Rule(".legend text", Theme("fill", "pieLegendTextColor"), Theme("font-family", "fontFamily"), Theme("font-size", "pieLegendTextSize")),
		];
	}

	private static CssStyleRule Rule(string selector, params ReadOnlySpan<CssDeclaration?> declarations) => new(CssSelector.Parse(selector), declarations);
}
