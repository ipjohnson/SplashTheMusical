// Upstream: packages/mermaid/src/diagrams/sankey/styles.js
using SplashTheMusical.Config;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Sankey;

/// <summary>The sankey diagram's styles: the rules of <c>getStyles</c> in <c>styles.js</c>, filled from the theme variables.</summary>
/// <remarks>
/// A declaration whose theme variable is missing or outside <see cref="CssDeclaration"/>'s grammar is left out, as
/// mermaid.js's stylis drops an empty one.
/// </remarks>
internal static class SankeyStyles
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
			Rule(".label", Theme("font-family", "fontFamily")),
			Rule(".node-labels", Theme("font-family", "fontFamily")),
			Rule(
				".sankey-label-bg",
				CssDeclaration.FromTheme("stroke", Truthy(Option("mainBkg")) ?? Truthy(Option("background")) ?? MermaidValue.FromString("#fff")),
				Fixed("stroke-width", "4px"),
				Fixed("stroke-linejoin", "round"),
				Fixed("paint-order", "stroke")),
			Rule(".sankey-label-fg", Theme("fill", "textColor")),
			Rule(".node rect", Fixed("shape-rendering", "crispEdges")),
			Rule(".link", Fixed("fill", "none"), Fixed("stroke-opacity", "0.5"), Fixed("mix-blend-mode", "multiply")),
		];
	}

	/// <summary>The value, or <c>null</c> where JavaScript's <c>||</c> passes over it.</summary>
	private static MermaidValue? Truthy(MermaidValue? value) =>
		value switch
		{
			null => null,
			{ Kind: MermaidValueKind.String } when value.String.Length == 0 => null,
			{ Kind: MermaidValueKind.Number } when value.Number == 0 || double.IsNaN(value.Number) => null,
			{ Kind: MermaidValueKind.Boolean } when !value.Boolean => null,
			{ Kind: MermaidValueKind.Null } => null,
			_ => value,
		};

	private static CssStyleRule Rule(string selector, params ReadOnlySpan<CssDeclaration?> declarations) => new(CssSelector.Parse(selector), declarations);
}
