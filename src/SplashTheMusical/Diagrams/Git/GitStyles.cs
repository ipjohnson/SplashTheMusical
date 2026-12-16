// Upstream: packages/mermaid/src/diagrams/git/styles.js
using System.Globalization;
using SplashTheMusical.Config;
using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Git;

/// <summary>
/// The git graph's styles: the rules of <c>getStyles</c> in <c>styles.js</c>, with <c>normalTheme</c>, or for a neo or
/// redux theme <c>genColor</c>, once for each of <c>THEME_COLOR_LIMIT</c> colours, filled from the theme variables.
/// </summary>
/// <remarks>
/// <para>
/// <c>.commit-id, .commit-msg, .branch-label</c> sets <c>font-family</c> twice, the second time to
/// <c>var(--mermaid-font-family)</c>, and no element of the drawing has those classes, so STM writes only its fill and
/// colour. A declaration whose theme variable is missing or outside <see cref="CssDeclaration"/>'s grammar is left out,
/// as mermaid.js's stylis drops an empty one, and so is <c>.commit-label-bkg</c>'s empty <c>opacity</c> in a neo or
/// redux theme.
/// </para>
/// <para>
/// mermaid.js writes the filter of a branch label's background in the <c>neo</c> look as a <c>style</c> attribute,
/// which STM writes as a rule on <c>.branchLabelBkg</c>. A tag's background in a neo or redux theme is filtered with
/// the theme's <c>dropShadow</c> as it is, and a redux theme's <c>url(#drop-shadow)</c> names no element, so Chromium
/// draws it without a shadow and STM leaves the filter out.
/// </para>
/// </remarks>
internal static class GitStyles
{
	public static List<CssRule> Rules(MermaidConfig config)
	{
		ArgumentNullException.ThrowIfNull(config);
		MermaidValue? Option(string name) => GitLayoutStep.ThemeValue(config, name);
		CssDeclaration? Theme(string property, string name) => CssDeclaration.FromTheme(property, Option(name));
		CssDeclaration? Fixed(string property, string value) => CssDeclaration.FromTheme(property, value);
		var theme = config.Theme;
		var neoColors = GitLayoutStep.NeoColors(theme);
		var redux = GitLayoutStep.IsRedux(theme);
		var limit = Option("THEME_COLOR_LIMIT") is { Kind: MermaidValueKind.Number } count ? (int)Math.Clamp(count.Number, 0, 1000) : 0;

		var rules = new List<CssRule>
		{
			Rule([".commit-id", ".commit-msg", ".branch-label"], Fixed("fill", "lightgrey"), Fixed("color", "lightgrey")),
		};
		if (neoColors)
		{
			GenColor(rules, config, limit);
		}
		else
		{
			for (var i = 0; i < limit; i++)
			{
				var n = Number(i);
				var ci = Number(i % 8);
				rules.Add(Rule([".branch-label" + n], Theme("fill", "gitBranchLabel" + ci)));
				rules.Add(Rule([".commit" + n], Theme("stroke", "git" + ci), Theme("fill", "git" + ci)));
				rules.Add(Rule([".commit-highlight" + n], Theme("stroke", "gitInv" + ci), Theme("fill", "gitInv" + ci)));
				rules.Add(Rule([".label" + n], Theme("fill", "git" + ci)));
				rules.Add(Rule([".arrow" + n], Theme("stroke", "git" + ci)));
			}
		}

		rules.Add(Rule(
			[".branch"],
			Theme("stroke-width", "strokeWidth"),
			Option("commitLineColor") is { Kind: not MermaidValueKind.Null } line ? CssDeclaration.FromTheme("stroke", line) : Theme("stroke", "lineColor"),
			Fixed("stroke-dasharray", neoColors ? "4 2" : "2")));
		rules.Add(Rule(
			[".commit-label"],
			Theme("font-size", "commitLabelFontSize"),
			neoColors ? Theme("fill", "nodeBorder") : Theme("fill", "commitLabelColor"),
			neoColors ? Theme("font-weight", "noteFontWeight") : null));
		rules.Add(Rule(
			[".commit-label-bkg"],
			Theme("font-size", "commitLabelFontSize"),
			neoColors ? Fixed("fill", "transparent") : Theme("fill", "commitLabelBackground"),
			neoColors ? null : Fixed("opacity", "0.5")));
		rules.Add(Rule([".tag-label"], Theme("font-size", "tagLabelFontSize"), Theme("fill", "tagLabelColor")));
		rules.Add(Rule(
			[".tag-label-bkg"],
			neoColors ? Theme("fill", "mainBkg") : Theme("fill", "tagLabelBackground"),
			neoColors ? Theme("stroke", "nodeBorder") : Theme("stroke", "tagLabelBorder"),
			neoColors ? Shadow(Option("dropShadow")) : null));
		rules.Add(Rule([".tag-hole"], Theme("fill", "textColor")));
		rules.Add(Rule([".commit-merge"], Theme("stroke", neoColors ? "mainBkg" : "primaryColor"), Theme("fill", neoColors ? "mainBkg" : "primaryColor")));
		rules.Add(Rule(
			[".commit-reverse"],
			Theme("stroke", neoColors ? "mainBkg" : "primaryColor"),
			Theme("fill", neoColors ? "mainBkg" : "primaryColor"),
			neoColors ? Theme("stroke-width", "strokeWidth") : Fixed("stroke-width", "3")));
		rules.Add(Rule([".commit-highlight-inner"], Theme("stroke", neoColors ? "mainBkg" : "primaryColor"), Theme("fill", neoColors ? "mainBkg" : "primaryColor")));
		rules.Add(Rule([".arrow"], redux ? Theme("stroke-width", "strokeWidth") : Fixed("stroke-width", "8"), Fixed("stroke-linecap", "round"), Fixed("fill", "none")));
		rules.Add(Rule([".gitTitleText"], Fixed("text-anchor", "middle"), Fixed("font-size", "18px"), Theme("fill", "textColor")));
		if (config.Look == "neo")
		{
			rules.Add(Rule(
				[".branchLabelBkg"],
				redux ? CssDeclaration.WithReference("filter", "", "-drop-shadow", "") : Shadow(Option("dropShadow"))));
		}

		return rules;
	}

	/// <summary><c>genColor</c>: the colours of the neo and redux themes.</summary>
	private static void GenColor(List<CssRule> rules, MermaidConfig config, int limit)
	{
		MermaidValue? Option(string name) => GitLayoutStep.ThemeValue(config, name);
		CssDeclaration? Theme(string property, string name) => CssDeclaration.FromTheme(property, Option(name));
		var theme = config.Theme;
		var redux = GitLayoutStep.IsRedux(theme);
		var weight = redux ? Theme("font-weight", "noteFontWeight") : null;
		if (theme is "neo" or "neo-dark")
		{
			for (var i = 0; i < limit; i++)
			{
				var n = Number(i);
				if (i == 0)
				{
					rules.Add(Rule([".branch-label0"], Theme("fill", "nodeBorder")));
					rules.Add(Rule([".commit0"], Theme("stroke", "nodeBorder")));
					rules.Add(Rule([".commit-highlight0"], Theme("stroke", "nodeBorder"), Theme("fill", "nodeBorder")));
					rules.Add(Rule([".arrow0"], Theme("stroke", "nodeBorder")));
					rules.Add(Rule([".commit-bullets"], Theme("fill", "nodeBorder")));
					rules.Add(Rule([".commit-cherry-pick0"], Theme("stroke", "nodeBorder")));
					if (Option("useGradient") is { } gradient && PreambleParser.IsTruthy(gradient))
					{
						for (var j = 0; j < limit; j++)
						{
							rules.Add(Rule(
								[".label" + Number(j)],
								Theme("fill", "mainBkg"),
								CssDeclaration.WithReference("stroke", "", "-gradient", ""),
								Theme("stroke-width", "strokeWidth")));
						}
					}

					continue;
				}

				var ci = Number(i % 8);
				rules.Add(Rule([".branch-label" + n], Theme("fill", "gitBranchLabel" + ci)));
				rules.Add(Rule([".commit" + n], Theme("stroke", "git" + ci), Theme("fill", "git" + ci)));
				rules.Add(Rule([".commit-highlight" + n], Theme("stroke", "gitInv" + ci), Theme("fill", "gitInv" + ci)));
				rules.Add(Rule([".arrow" + n], Theme("stroke", "git" + ci)));
			}

			return;
		}

		if (!GitLayoutStep.IsColorTheme(theme))
		{
			for (var i = 0; i < limit; i++)
			{
				var n = Number(i);
				rules.Add(Rule([".branch-label" + n], Theme("fill", "nodeBorder"), weight));
				rules.Add(Rule([".commit" + n], Theme("stroke", "nodeBorder")));
				rules.Add(Rule([".commit-highlight" + n], Theme("stroke", "nodeBorder"), Theme("fill", "nodeBorder")));
				rules.Add(Rule([".label" + n], Theme("fill", "mainBkg"), Theme("stroke", "nodeBorder"), Theme("stroke-width", "strokeWidth"), weight));
				rules.Add(Rule([".arrow" + n], Theme("stroke", "nodeBorder")));
				rules.Add(Rule([".commit-bullets"], Theme("fill", "nodeBorder")));
				rules.Add(Rule([".commit-cherry-pick" + n], Theme("stroke", "nodeBorder")));
			}

			return;
		}

		IReadOnlyList<MermaidValue> palette = Option("borderColorArray") is { Kind: MermaidValueKind.Sequence } items ? items.Items : [];
		var dark = GitLayoutStep.IsDark(theme);
		for (var i = 0; i < limit; i++)
		{
			var n = Number(i);
			if (i == 0)
			{
				rules.Add(Rule([".branch-label0"], Theme("fill", "nodeBorder"), weight));
				rules.Add(Rule([".commit0"], Theme("stroke", "nodeBorder")));
				rules.Add(Rule([".commit-highlight0"], Theme("stroke", "nodeBorder"), Theme("fill", "mainBkg")));
				rules.Add(Rule([".label0"], Theme("fill", "mainBkg"), Theme("stroke", "nodeBorder"), Theme("stroke-width", "strokeWidth"), weight));
				rules.Add(Rule([".arrow0"], Theme("stroke", "nodeBorder")));
				rules.Add(Rule([".commit-bullets"], Theme("fill", "nodeBorder")));
				continue;
			}

			var slot = palette.Count > 0 ? palette[i % palette.Count] : null;
			CssDeclaration? Slot(string property) => CssDeclaration.FromTheme(property, slot);
			rules.Add(Rule([".branch-label" + n], Theme("fill", "nodeBorder"), weight));
			rules.Add(Rule([".commit" + n], Slot("stroke"), Slot("fill")));
			rules.Add(Rule([".commit-highlight" + n], Slot("stroke"), Slot("fill")));
			rules.Add(Rule([".label" + n], dark ? Theme("fill", "mainBkg") : Slot("fill"), Slot("stroke"), Theme("stroke-width", "strokeWidth")));
			rules.Add(Rule([".arrow" + n], Slot("stroke")));
		}
	}

	/// <summary>The theme's <c>dropShadow</c> as a filter, or nothing for a <c>url()</c>, which names no element of the SVG.</summary>
	private static CssDeclaration? Shadow(MermaidValue? dropShadow) =>
		dropShadow is { Kind: MermaidValueKind.String } text && !text.String.Contains("url(", StringComparison.Ordinal)
			? CssDeclaration.FromTheme("filter", text.String.TrimEnd().TrimEnd(';'))
			: null;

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
