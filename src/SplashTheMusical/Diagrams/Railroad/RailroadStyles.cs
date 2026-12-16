// Upstream: packages/mermaid/src/diagrams/railroad/styles.ts
using SplashTheMusical.Config;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Railroad;

/// <summary>The railroad diagram's styles: the rules of <c>getStyles</c> in <c>styles.ts</c>, from <see cref="RailroadStyleOptions"/>.</summary>
/// <remarks>
/// The <c>dominant-baseline</c> declarations are attributes of the texts <see cref="RailroadRenderer"/> writes. The
/// <c>.railroad-diagram</c> rule is left out, because mermaid.js scopes it to the SVG's descendants and the class is the
/// SVG's own, and so are the <c>.railroad-comment</c> and <c>.railroad-group</c> rules, because no element has those
/// classes.
/// </remarks>
internal static class RailroadStyles
{
	public static List<CssRule> Rules(MermaidConfig config)
	{
		var options = RailroadStyleOptions.From(config);
		var fontSize = JsNumber.ToString(options.FontSize) + "px";
		var strokeWidth = JsNumber.ToString(options.StrokeWidth) + "px";
		CssDeclaration? Value(string property, string value) => CssDeclaration.FromTheme(property, value);
		return
		[
			Rule(".railroad-terminal rect", Value("fill", options.TerminalFill), Value("stroke", options.TerminalStroke), Value("stroke-width", strokeWidth)),
			Rule(
				".railroad-terminal text",
				Value("fill", options.TerminalTextColor),
				Value("font-family", options.FontFamily),
				Value("font-size", fontSize),
				Value("text-anchor", "middle")),
			Rule(".railroad-nonterminal rect", Value("fill", options.NonTerminalFill), Value("stroke", options.NonTerminalStroke), Value("stroke-width", strokeWidth)),
			Rule(
				".railroad-nonterminal text",
				Value("fill", options.NonTerminalTextColor),
				Value("font-family", options.FontFamily),
				Value("font-size", fontSize),
				Value("text-anchor", "middle")),
			Rule(".railroad-line", Value("stroke", options.LineColor), Value("stroke-width", strokeWidth), Value("fill", "none")),
			Rule([".railroad-start circle", ".railroad-end circle"], Value("fill", options.MarkerFill)),
			Rule(
				".railroad-special rect",
				Value("fill", options.SpecialFill),
				Value("stroke", options.SpecialStroke),
				Value("stroke-width", strokeWidth),
				Value("stroke-dasharray", "5,3")),
			Rule(
				".railroad-special text",
				Value("fill", options.NonTerminalTextColor),
				Value("font-family", options.FontFamily),
				Value("font-size", fontSize),
				Value("text-anchor", "middle")),
			Rule(
				".railroad-rule-name",
				Value("font-weight", "bold"),
				Value("fill", options.RuleNameColor),
				Value("font-family", options.FontFamily),
				Value("font-size", fontSize)),
		];
	}

	private static CssStyleRule Rule(string selector, params ReadOnlySpan<CssDeclaration?> declarations) => new(CssSelector.Parse(selector), declarations);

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
