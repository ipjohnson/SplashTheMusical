// Upstream: packages/mermaid/src/diagrams/kanban/styles.ts
using System.Globalization;
using SplashTheMusical.Config;
using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;
using SplashTheMusical.Themes;

namespace SplashTheMusical.Diagrams.Kanban;

/// <summary>
/// The kanban diagram's styles: the rules of <c>getStyles</c> and <c>genSections</c> in <c>diagrams/kanban/styles.ts</c>,
/// filled from the theme variables. A column's rect is filled and stroked with its <c>cScale</c> colour lightened by
/// 10, or darkened by 10 when the theme's <c>darkMode</c> is on, as <c>adjuster</c> does.
/// </summary>
/// <remarks>
/// STM draws a label as SVG <c>text</c> where mermaid.js draws an HTML label, whose colour is <c>.cluster-label</c>'s and
/// <c>.label</c>'s <c>color</c>. So when the column titles are HTML, which <c>getEffectiveHtmlLabels</c> decides, the
/// <c>.section-N text</c> rules, which match no element of mermaid.js's, are left out, and the titles take the
/// <c>fill</c> of <c>.cluster-label</c>. Rules of HTML no element of STM's carries are left out: <c>.icon-container</c>,
/// <c>.node-icon-N</c>, <c>.kanban-label</c> and the icon styles. So is <c>.kanban-ticket-link</c>: its fill and stroke
/// reach only the HTML label inside the link, which ignores them, and <see cref="KanbanRenderer"/> writes its underline
/// on the ticket's text. <c>genSections</c> repeats its <c>.disabled</c> and <c>.node</c> rules in each section, and only
/// the last copy decides the cascade, so STM writes that one. The theme's <c>lineColorN</c>, which <c>genSections</c> darkens or lightens, reaches no rule. A
/// declaration whose theme variable is missing or outside <see cref="CssDeclaration"/>'s grammar is left out, as
/// mermaid.js's stylis drops an empty one.
/// </remarks>
internal static class KanbanStyles
{
	public static List<CssRule> Rules(MermaidConfig config)
	{
		ArgumentNullException.ThrowIfNull(config);
		var options = config.ThemeVariables;
		MermaidValue? Option(string name) => options is { Kind: MermaidValueKind.Mapping } ? options[name] : null;
		CssDeclaration? Theme(string property, string name) => CssDeclaration.FromTheme(property, Option(name));
		CssDeclaration? Fixed(string property, string value) => CssDeclaration.FromTheme(property, value);
		var limit = Option("THEME_COLOR_LIMIT") is { Kind: MermaidValueKind.Number } count ? (int)Math.Min(count.Number, 1000) : 0;
		var darkMode = Option("darkMode") is { } dark && PreambleParser.IsTruthy(dark);
		var htmlTitles = config.HtmlLabels ?? config.Flowchart.HtmlLabels ?? true;

		CssDeclaration? Adjusted(string property, string name)
		{
			if (Option(name) is not { Kind: MermaidValueKind.String } value || !Khroma.TryRgba(value.String, out _, out _, out _, out _))
			{
				return null;
			}

			return Fixed(property, darkMode ? Khroma.Darken(value.String, 10) : Khroma.Lighten(value.String, 10));
		}

		var rules = new List<CssRule> { Rule([".edge"], Fixed("stroke-width", "3")) };
		for (var i = 0; i < limit; i++)
		{
			var section = Number(i - 1);
			var cScale = "cScale" + Number(i);
			var width = 17 - (3 * i);
			rules.Add(Rule(Shapes($".section-{section}"), Adjusted("fill", cScale), Adjusted("stroke", cScale)));
			if (!htmlTitles)
			{
				rules.Add(Rule([$".section-{section} text"], Theme("fill", "cScaleLabel" + Number(i))));
			}

			rules.Add(Rule([$".section-edge-{section}"], Theme("stroke", cScale)));

			// From the seventh section on, the width is negative, which a browser drops.
			rules.Add(Rule([$".edge-depth-{section}"], width >= 0 ? Fixed("stroke-width", Number(width)) : null));
			rules.Add(Rule([$".section-{section} line"], Theme("stroke", "cScaleInv" + Number(i)), Fixed("stroke-width", "3")));
			if (i == limit - 1)
			{
				rules.Add(Rule([".disabled", ".disabled circle", ".disabled text"], Fixed("fill", "lightgray")));
				rules.Add(Rule([".disabled text"], Fixed("fill", "#efefef")));
				rules.Add(Rule([".node rect", ".node circle", ".node ellipse", ".node polygon", ".node path"], Theme("fill", "background"), Theme("stroke", "nodeBorder"), Fixed("stroke-width", "1px")));
			}
		}

		rules.Add(Rule([".section-root rect", ".section-root path", ".section-root circle", ".section-root polygon"], Theme("fill", "git0")));
		rules.Add(Rule([".section-root text"], Theme("fill", "gitBranchLabel0")));
		rules.Add(Rule([".edge"], Fixed("fill", "none")));
		rules.Add(Rule([".cluster-label", ".label"], Theme("color", "textColor"), Theme("fill", "textColor")));
		return rules;
	}

	/// <summary>The template's <c>rect</c>, <c>path</c>, <c>circle</c>, <c>polygon</c> and again <c>path</c> selectors under <paramref name="prefix"/>.</summary>
	private static string[] Shapes(string prefix) => [$"{prefix} rect", $"{prefix} path", $"{prefix} circle", $"{prefix} polygon", $"{prefix} path"];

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
