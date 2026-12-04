// Upstream: packages/mermaid/src/diagrams/architecture/architectureStyles.ts
using SplashTheMusical.Config;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Architecture;

/// <summary>
/// The architecture diagram's styles: the rules of <c>getStyles</c> in <c>architectureStyles.ts</c>, filled from the
/// theme variables. The <c>node-icon-text</c> rules style the HTML of a service's icon text, which
/// <see cref="ArchitectureRenderer"/> draws as SVG text, so the rule keeps only the white of its <c>color</c> as the
/// text's <c>fill</c>. A declaration whose theme variable is missing or outside <see cref="CssDeclaration"/>'s grammar
/// is left out, as mermaid.js's stylis drops an empty one.
/// </summary>
internal static class ArchitectureStyles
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
			Rule(".edge", Theme("stroke-width", "archEdgeWidth"), Theme("stroke", "archEdgeColor"), Fixed("fill", "none")),
			Rule(".arrow", Theme("fill", "archEdgeArrowColor")),
			Rule(
				".node-bkg",
				Fixed("fill", "none"),
				Theme("stroke", "archGroupBorderColor"),
				Theme("stroke-width", "archGroupBorderWidth"),
				Fixed("stroke-dasharray", "8")),
			Rule(".node-icon-text", Fixed("fill", "#fff")),
		];
	}

	private static CssStyleRule Rule(string selector, params ReadOnlySpan<CssDeclaration?> declarations) => new(CssSelector.Parse(selector), declarations);
}
