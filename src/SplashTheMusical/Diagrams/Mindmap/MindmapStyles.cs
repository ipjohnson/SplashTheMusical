// Upstream: packages/mermaid/src/diagrams/mindmap/styles.ts
using System.Globalization;
using SplashTheMusical.Config;
using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Mindmap;

/// <summary>
/// The mindmap's styles: the rules of <c>getStyles</c> and <c>genSections</c> in <c>diagrams/mindmap/styles.ts</c>,
/// filled from the theme variables with the config's <c>theme</c> and <c>look</c>.
/// </summary>
/// <remarks>
/// STM draws a label as SVG <c>text</c>, where mermaid.js draws an HTML label's <c>span</c> or an SVG label's
/// <c>tspan.text-inner-tspan</c>. So a rule that colours a <c>span</c> is a <c>text</c> rule of that colour as its
/// <c>fill</c> when labels are HTML, and a rule for <c>.text-inner-tspan</c> is one when they are SVG text. Rules of
/// HTML no element of either output carries are left out: <c>.icon-container</c>, <c>.node-icon-N</c> and
/// <c>.mindmap-node-label</c>. <c>genSections</c> repeats its <c>.disabled</c> rules in each section, and only the last
/// copy decides the cascade, so STM writes that one. The theme's <c>lineColorN</c>, which <c>genSections</c> darkens or
/// lightens, reaches no rule. A declaration whose theme variable is missing or outside <see cref="CssDeclaration"/>'s
/// grammar is left out, as mermaid.js's stylis drops an empty one.
/// </remarks>
internal static class MindmapStyles
{
	private const string Neo = "[data-look=\"neo\"]";

	public static List<CssRule> Rules(MermaidConfig config)
	{
		ArgumentNullException.ThrowIfNull(config);
		var options = config.ThemeVariables;
		MermaidValue? Option(string name) => options is { Kind: MermaidValueKind.Mapping } ? options[name] : null;
		CssDeclaration? Theme(string property, string name) => CssDeclaration.FromTheme(property, Option(name));
		CssDeclaration? Fixed(string property, string value) => CssDeclaration.FromTheme(property, value);
		var theme = config.Theme;
		var look = config.Look;
		var html = config.HtmlLabels ?? true;
		var redux = theme is not null && theme.Contains("redux", StringComparison.Ordinal);
		var reduxOnly = theme is "redux" or "redux-dark";
		var limit = Option("THEME_COLOR_LIMIT") is { Kind: MermaidValueKind.Number } count ? (int)Math.Min(count.Number, 1000) : 0;

		var rules = new List<CssRule> { Rule([".edge"], Fixed("stroke-width", "3")) };
		for (var i = 0; i < limit; i++)
		{
			var section = (i - 1).ToString(CultureInfo.InvariantCulture);
			var cScale = "cScale" + Number(i);
			var cScaleLabel = "cScaleLabel" + Number(i);
			var width = look == "neo" ? Math.Max(10 - ((i - 1) * 2), 2) : 17 - (3 * i);
			var neoLabel = reduxOnly ? Option("nodeBorder") : Option("cScaleLabel" + (theme == "neutral" ? "1" : Number(i)));
			rules.Add(Rule(Shapes($".section-{section}", withPathTwice: true), Theme("fill", cScale)));
			// The span rule gives an HTML label the same colour.
			rules.Add(Rule([$".section-{section} text"], Theme("fill", cScaleLabel)));
			rules.Add(Rule([$".section-edge-{section}"], Theme("stroke", cScale)));
			// From the sixth section on, the classic look's width is negative, which a browser drops.
			rules.Add(Rule([$".edge-depth-{section}"], width >= 0 ? Fixed("stroke-width", Number(width)) : null));
			rules.Add(Rule([$".section-{section} line"], Theme("stroke", "cScaleInv" + Number(i)), Fixed("stroke-width", "3")));
			if (i == limit - 1)
			{
				rules.Add(Rule([".disabled", ".disabled circle", ".disabled text"], Fixed("fill", "lightgray")));
				rules.Add(Rule([".disabled text"], Fixed("fill", "#efefef")));
			}

			rules.Add(Rule(
				Shapes($"{Neo}.mindmap-node.section-{section}"),
				reduxOnly || theme == "neutral" ? Theme("fill", "mainBkg") : Theme("fill", cScale),
				reduxOnly ? Theme("stroke", "nodeBorder") : Theme("stroke", cScale),
				CssDeclaration.FromTheme("stroke-width", Option("strokeWidth") is { Kind: not MermaidValueKind.Null } strokeWidth ? strokeWidth : MermaidValue.FromNumber(2), "px")));
			rules.Add(Rule([$"{Neo}.section-edge-{section}"], redux || theme == "neo-dark" ? Theme("stroke", "nodeBorder") : Theme("stroke", cScale)));

			// The template's "text, span" rule: both take the colour, and STM's text takes it once.
			rules.Add(Rule([$"{Neo}.mindmap-node.section-{section} text"], CssDeclaration.FromTheme("fill", neoLabel)));
		}

		rules.Add(Rule(Shapes(".section-root"), Theme("fill", "git0")));
		rules.Add(Rule([".section-root text"], html && redux ? Theme("fill", "nodeBorder") : Theme("fill", "gitBranchLabel0")));
		rules.Add(Rule([".edge"], Fixed("fill", "none")));
		rules.Add(Rule([$"{Neo}.mindmap-node"], MermaidStylesheet.Shadow(Option("dropShadow"))));
		rules.Add(Rule(Shapes($"{Neo}.mindmap-node.section-root"), redux ? Theme("fill", "mainBkg") : Theme("fill", "git0")));
		var neoRootLabel = redux ? Option("nodeBorder") : Option("cScaleLabel" + (theme == "neutral" ? "1" : "0"));
		rules.Add(Rule([$"{Neo}.mindmap-node.section-root text"], CssDeclaration.FromTheme("fill", neoRootLabel)));
		if (Option("useGradient") is { } gradient && PreambleParser.IsTruthy(gradient) && Option("mainBkg") is { } mainBkg && PreambleParser.IsTruthy(mainBkg))
		{
			for (var i = 0; i < limit; i++)
			{
				var section = (i - 1).ToString(CultureInfo.InvariantCulture);
				rules.Add(Rule(
					Shapes($"{Neo}.mindmap-node.section-{section}"),
					CssDeclaration.WithReference("stroke", string.Empty, "-gradient", string.Empty),
					Theme("fill", "mainBkg")));
				rules.Add(Rule([$".section-{section} line"], Fixed("stroke-width", "0")));
			}
		}

		return rules;
	}

	/// <summary>The template's <c>rect</c>, <c>path</c>, <c>circle</c> and <c>polygon</c> selectors under <paramref name="prefix"/>.</summary>
	private static string[] Shapes(string prefix, bool withPathTwice = false) =>
		withPathTwice
			? [$"{prefix} rect", $"{prefix} path", $"{prefix} circle", $"{prefix} polygon", $"{prefix} path"]
			: [$"{prefix} rect", $"{prefix} path", $"{prefix} circle", $"{prefix} polygon"];

	private static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);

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
