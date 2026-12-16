// Upstream: packages/mermaid/src/diagrams/radar/styles.ts
using SplashTheMusical.Config;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Radar;

/// <summary>
/// The radar chart's styles: the rules of <c>styles</c> in <c>styles.ts</c>, with the theme variables' <c>radar</c>
/// mapping as <c>buildRadarStyleOptions</c> merges it, and a <c>radarCurve-N</c> and <c>radarLegendBox-N</c> rule for
/// each <c>cScaleN</c> below <c>THEME_COLOR_LIMIT</c>.
/// </summary>
/// <remarks>
/// <c>dominant-baseline</c> is outside the allowlist of <see cref="CssDeclaration"/>, so the <c>radarTitle</c> and
/// <c>radarLegendText</c> rules leave it out, and <see cref="RadarRenderer"/> writes it as an attribute of those texts.
/// No other rule sets it, so they draw the same.
/// </remarks>
internal static class RadarStyles
{
	private const int DefaultColorLimit = 12;

	public static List<CssRule> Rules(MermaidConfig config)
	{
		ArgumentNullException.ThrowIfNull(config);
		var variables = config.ThemeVariables;
		MermaidValue? Variable(string name) => variables is { Kind: MermaidValueKind.Mapping } ? variables[name] : null;
		var options = Variable("radar");
		MermaidValue? Option(string name) => options is { Kind: MermaidValueKind.Mapping } ? options[name] : null;
		CssDeclaration? Theme(string property, string name) => CssDeclaration.FromTheme(property, Variable(name));
		CssDeclaration? Radar(string property, string name, string unit = "") => CssDeclaration.FromTheme(property, Option(name), unit);
		CssDeclaration? Fixed(string property, string value) => CssDeclaration.FromTheme(property, value);

		var rules = new List<CssRule>
		{
			Rule(".radarTitle", Theme("font-size", "fontSize"), Theme("color", "titleColor"), Fixed("text-anchor", "middle")),
			Rule(".radarAxisLine", Radar("stroke", "axisColor"), Radar("stroke-width", "axisStrokeWidth")),
			Rule(".radarAxisLabel", Radar("font-size", "axisLabelFontSize", "px"), Radar("color", "axisColor")),
			Rule(".radarGraticule", Radar("fill", "graticuleColor"), Radar("fill-opacity", "graticuleOpacity"), Radar("stroke", "graticuleColor"), Radar("stroke-width", "graticuleStrokeWidth")),
			Rule(".radarLegendText", Fixed("text-anchor", "start"), Radar("font-size", "legendFontSize", "px")),
		};

		var limit = Variable("THEME_COLOR_LIMIT") is { Kind: MermaidValueKind.Number } count ? count.Number : DefaultColorLimit;
		for (var i = 0; i < limit && i < ColorNames.Length; i++)
		{
			var color = Variable(ColorNames[i]);
			rules.Add(Rule(
				CurveSelectors[i],
				CssDeclaration.FromTheme("color", color),
				CssDeclaration.FromTheme("fill", color),
				Radar("fill-opacity", "curveOpacity"),
				CssDeclaration.FromTheme("stroke", color),
				Radar("stroke-width", "curveStrokeWidth")));
			rules.Add(Rule(LegendSelectors[i], CssDeclaration.FromTheme("fill", color), Radar("fill-opacity", "curveOpacity"), CssDeclaration.FromTheme("stroke", color)));
		}

		return rules;
	}

	private static readonly string[] ColorNames = Numbered("cScale");

	private static readonly string[] CurveSelectors = Numbered(".radarCurve-");

	private static readonly string[] LegendSelectors = Numbered(".radarLegendBox-");

	private static string[] Numbered(string prefix)
	{
		var names = new string[32];
		for (var i = 0; i < names.Length; i++)
		{
			names[i] = prefix + i;
		}

		return names;
	}

	private static CssStyleRule Rule(string selector, params ReadOnlySpan<CssDeclaration?> declarations) => new(CssSelector.Parse(selector), declarations);
}
