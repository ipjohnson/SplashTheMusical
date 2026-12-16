// Upstream: packages/mermaid/src/diagrams/ishikawa/ishikawaStyles.ts
using SplashTheMusical.Config;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Ishikawa;

/// <summary>The Ishikawa diagram's styles: the rules of <c>getStyles</c> in <c>ishikawaStyles.ts</c>, filled from the theme variables.</summary>
/// <remarks>
/// The rules' <c>dominant-baseline</c> declarations are attributes of the texts <see cref="IshikawaRenderer"/> writes,
/// so the <c>.ishikawa-label.up</c> and <c>.ishikawa-label.down</c> rules, which hold nothing else, are left out. The
/// <c>baseline</c> of <c>.up</c> is no value of the property, which the browser drops. A declaration whose theme variable
/// is missing or outside <see cref="CssDeclaration"/>'s grammar is left out, as mermaid.js's stylis drops an empty one.
/// </remarks>
internal static class IshikawaStyles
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
			Rule([".ishikawa .ishikawa-spine", ".ishikawa .ishikawa-branch", ".ishikawa .ishikawa-sub-branch"], Theme("stroke", "lineColor"), Fixed("stroke-width", "2"), Fixed("fill", "none")),
			Rule([".ishikawa .ishikawa-sub-branch"], Fixed("stroke-width", "1")),
			Rule([".ishikawa .ishikawa-arrow"], Theme("fill", "lineColor")),
			Rule([".ishikawa .ishikawa-head"], Theme("fill", "mainBkg"), Theme("stroke", "lineColor"), Fixed("stroke-width", "2")),
			Rule([".ishikawa .ishikawa-label-box"], Theme("fill", "mainBkg"), Theme("stroke", "lineColor"), Fixed("stroke-width", "2")),
			Rule([".ishikawa text"], Theme("font-family", "fontFamily"), Theme("font-size", "fontSize"), Theme("fill", "textColor")),
			Rule([".ishikawa .ishikawa-head-label"], Fixed("font-weight", "600"), Fixed("text-anchor", "middle"), Fixed("font-size", "14px")),
			Rule([".ishikawa .ishikawa-label"], Fixed("text-anchor", "end")),
			Rule([".ishikawa .ishikawa-label.cause"], Fixed("text-anchor", "middle")),
			Rule([".ishikawa .ishikawa-label.align"], Fixed("text-anchor", "end")),
		];
	}

	private static CssStyleRule Rule(string[] selectors, params ReadOnlySpan<CssDeclaration?> declarations)
	{
		var parsed = new CssSelector[selectors.Length];
		for (var i = 0; i < selectors.Length; i++)
		{
			parsed[i] = CssSelector.Parse(selectors[i]);
		}

		return new(parsed, declarations);
	}
}
