// Upstream: packages/mermaid/src/diagrams/user-journey/styles.js
using SplashTheMusical.Config;
using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Journey;

/// <summary>The user journey's styles: the rules of <c>getStyles</c> in <c>diagrams/user-journey/styles.js</c>.</summary>
/// <remarks>
/// The template's nested <c>.edgeLabel</c> rule is <c>.edgeLabel rect</c>, and its empty <c>.cluster rect</c> rule
/// is left out. A <c>.task-type-N</c> rule sets <c>fillTypeN</c> only when the theme has <c>fillType0</c>, and a
/// <c>.actor-N</c> rule <c>actorN</c> only when the theme has it, as the template's conditions say. A declaration whose
/// theme variable is missing or outside <see cref="CssDeclaration"/>'s grammar is left out.
/// </remarks>
internal static class JourneyStyles
{
	public static List<CssRule> Rules(MermaidConfig config)
	{
		ArgumentNullException.ThrowIfNull(config);
		var options = config.ThemeVariables;
		MermaidValue? Option(string name) => options is { Kind: MermaidValueKind.Mapping } ? options[name] : null;
		bool Truthy(string name) => Option(name) is { } value && PreambleParser.IsTruthy(value);
		string Text(string name) => Option(name) is { } value ? PreambleParser.ToJsString(value) : "undefined";
		CssDeclaration? Theme(string property, string name) => CssDeclaration.FromTheme(property, Option(name));
		CssDeclaration? Fixed(string property, string value) => CssDeclaration.FromTheme(property, value);

		var rules = new List<CssRule>
		{
			Rule([".label"], Theme("font-family", "fontFamily"), Theme("color", "textColor")),
			Rule([".mouth"], Fixed("stroke", "#666")),
			Rule(["line"], Theme("stroke", "textColor")),
			Rule([".legend"], Theme("fill", "textColor"), Theme("font-family", "fontFamily")),
			Rule([".label text"], Fixed("fill", "#333")),
			Rule([".label"], Theme("color", "textColor")),
			Rule([".face"], Truthy("faceColor") ? Theme("fill", "faceColor") : Fixed("fill", "#FFF8DC"), Fixed("stroke", "#999")),
			Rule(
				[".node rect", ".node circle", ".node ellipse", ".node polygon", ".node path"],
				Theme("fill", "mainBkg"),
				Theme("stroke", "nodeBorder"),
				Fixed("stroke-width", "1px")),
			Rule([".node .label"], Fixed("text-align", "center")),
			Rule([".node.clickable"], Fixed("cursor", "pointer")),
			Rule([".arrowheadPath"], Theme("fill", "arrowheadColor")),
			Rule([".edgePaths .path"], Theme("stroke", "lineColor"), Fixed("stroke-width", "1.5px")),
			Rule([".flowchart-link"], Theme("stroke", "lineColor"), Fixed("fill", "none")),
			Rule([".edgeLabel"], Theme("background-color", "edgeLabelBackground"), Fixed("text-align", "center")),
			Rule([".edgeLabel rect"], Fixed("opacity", "0.5")),
			Rule([".cluster text"], Theme("fill", "titleColor")),
			Rule(
				["div.mermaidTooltip"],
				Fixed("position", "absolute"),
				Fixed("text-align", "center"),
				Fixed("max-width", "200px"),
				Fixed("padding", "2px"),
				Theme("font-family", "fontFamily"),
				Fixed("font-size", "12px"),
				Theme("background", "tertiaryColor"),
				CssDeclaration.FromTheme("border", "1px solid " + Text("border2")),
				Fixed("border-radius", "2px"),
				Fixed("pointer-events", "none"),
				Fixed("z-index", "100")),
		};

		var fills = Truthy("fillType0");
		for (var i = 0; i < 8; i++)
		{
			rules.Add(Rule([$".task-type-{i}", $".section-type-{i}"], fills ? Theme("fill", $"fillType{i}") : null));
		}

		for (var i = 0; i < 6; i++)
		{
			rules.Add(Rule([$".actor-{i}"], Truthy($"actor{i}") ? Theme("fill", $"actor{i}") : null));
		}

		// getIconStyles of diagrams/globalStyles.ts.
		rules.Add(Rule(
			[".label-icon"],
			Fixed("display", "inline-block"),
			Fixed("height", "1em"),
			Fixed("overflow", "visible"),
			Fixed("vertical-align", "-0.125em")));
		rules.Add(Rule([".node .label-icon path"], Fixed("fill", "currentColor"), Fixed("stroke", "revert"), Fixed("stroke-width", "revert")));
		return rules;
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
