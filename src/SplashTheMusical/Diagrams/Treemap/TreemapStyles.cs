// Upstream: packages/mermaid/src/diagrams/treemap/styles.ts
using System.Globalization;
using SplashTheMusical.Config;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Treemap;

/// <summary>
/// The treemap's styles: the rules of <c>getStyles</c> in <c>styles.ts</c>, with <c>defaultTreemapStyleOptions</c> under
/// the theme variables' <c>treemap</c> mapping, the title colour from <c>titleColor</c> and the label and value colours
/// from <c>textColor</c>. A declaration whose value is missing or outside <see cref="CssDeclaration"/>'s grammar is left
/// out, as mermaid.js's stylis drops an empty one.
/// </summary>
internal static class TreemapStyles
{
	public static List<CssRule> Rules(MermaidConfig config)
	{
		ArgumentNullException.ThrowIfNull(config);
		var variables = config.ThemeVariables;
		MermaidValue? Variable(string name) => variables is { Kind: MermaidValueKind.Mapping } ? variables[name] : null;
		var options = Variable("treemap");
		MermaidValue? Option(string name) => options is { Kind: MermaidValueKind.Mapping } ? options[name] : null;
		CssDeclaration? Declare(string property, string option, string fallback) =>
			Option(option) is { } value ? CssDeclaration.FromTheme(property, value) : CssDeclaration.FromTheme(property, fallback);
		CssDeclaration? Color(string property, string option, string variable) =>
			CssDeclaration.FromTheme(property, Option(option) ?? Variable(variable));
		return
		[
			Rule(".treemapNode.section", Declare("stroke", "sectionStrokeColor", "black"), Declare("stroke-width", "sectionStrokeWidth", "1"), Declare("fill", "sectionFillColor", "#efefef")),
			Rule(".treemapNode.leaf", Declare("stroke", "leafStrokeColor", "black"), Declare("stroke-width", "leafStrokeWidth", "1"), Declare("fill", "leafFillColor", "#efefef")),
			Rule(".treemapLabel", Color("fill", "labelColor", "textColor"), Declare("font-size", "labelFontSize", "12px")),
			Rule(".treemapValue", Color("fill", "valueColor", "textColor"), Declare("font-size", "valueFontSize", "10px")),
			Rule(".treemapTitle", Color("fill", "titleColor", "titleColor"), Declare("font-size", "titleFontSize", "14px")),
		];
	}

	/// <summary>The size in pixels of the <c>treemapTitle</c> rule's <c>font-size</c>, which the title's box is measured at.</summary>
	public static double TitleFontSize(MermaidConfig config)
	{
		var options = config.ThemeVariables is { Kind: MermaidValueKind.Mapping } variables ? variables["treemap"] : null;
		var size = options is { Kind: MermaidValueKind.Mapping } && options["titleFontSize"] is { Kind: MermaidValueKind.String } text ? text.String.Trim() : "14px";
		return size.EndsWith("px", StringComparison.Ordinal)
			&& double.TryParse(size.AsSpan(0, size.Length - 2), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var pixels) && pixels > 0
			? pixels
			: 16;
	}

	private static CssStyleRule Rule(string selector, params ReadOnlySpan<CssDeclaration?> declarations) => new(CssSelector.Parse(selector), declarations);
}
