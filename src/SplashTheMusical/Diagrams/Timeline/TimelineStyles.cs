// Upstream: packages/mermaid/src/diagrams/timeline/styles.js
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Rendering;
using SplashTheMusical.Themes;

namespace SplashTheMusical.Diagrams.Timeline;

/// <summary>
/// The timeline's styles: the rules of <c>getStyles</c> in <c>styles.js</c>, with <c>genSections</c> or, for a redux
/// theme, <c>genReduxSections</c>, once for each of <c>colorSlotCount(THEME_COLOR_LIMIT)</c> sections, and the
/// <c>neo</c> look's gradient rules.
/// </summary>
/// <remarks>
/// <para>
/// mermaid.js brightens each event with <c>.eventWrapper { filter: brightness(120%) }</c>, which multiplies the red,
/// green and blue of what it draws by 1.2. STM writes no CSS filter, so it writes rules that give an event's
/// background, line and text those brightened colours, which both SVG outputs draw. A gradient stroke stays as it is.
/// </para>
/// <para>
/// A redux theme's sections are filtered with the drop shadow that only the <c>neo</c> look defines. Chromium draws
/// a node whose filter names no element without one, so the filter is written only for the <c>neo</c> look. The gradient
/// rules go in when the theme's <c>useGradient</c> is on, and the renderer defines the gradient for the <c>neo</c> look
/// in both directions. A declaration whose value is outside <see cref="CssDeclaration"/>'s grammar is left out, as
/// mermaid.js's stylis drops one it cannot read.
/// </para>
/// </remarks>
internal static class TimelineStyles
{
	private const double Brightness = 1.2;

	public static List<CssRule> Rules(MermaidConfig config)
	{
		ArgumentNullException.ThrowIfNull(config);
		MermaidValue? Variable(string name) => TimelineLayoutStep.ThemeValue(config, name);
		string? Text(string name) => TimelineLayoutStep.ThemeString(config, name);
		CssDeclaration? Theme(string property, string name) => CssDeclaration.FromTheme(property, Variable(name));
		CssDeclaration? Fixed(string property, string value) => CssDeclaration.FromTheme(property, value);
		CssDeclaration? Paint(string property, string? value) => CssDeclaration.FromTheme(property, value ?? "undefined");

		var theme = config.Theme;
		var redux = theme is not null && theme.Contains("redux", StringComparison.Ordinal);
		var dark = theme is not null && theme.Contains("dark", StringComparison.Ordinal);
		var colorTheme = FlowchartStyles.IsColorTheme(config);
		IReadOnlyList<MermaidValue> palette = Variable("borderColorArray") is { Kind: MermaidValueKind.Sequence } items ? items.Items : [];
		var neo = config.Look == "neo";
		var limit = SlotCount(Variable("THEME_COLOR_LIMIT"));
		var events = new List<CssRule>();
		var rules = new List<CssRule> { Rule([".edge"], Fixed("stroke-width", "3")) };
		for (var i = 0; i < limit; i++)
		{
			var section = ".section-" + JsNumber.ToString(i - 1);
			string? fill;
			string? stroke = null;
			string? text;
			var line = Text("cScaleInv" + JsNumber.ToString(i));
			if (redux)
			{
				var slot = colorTheme ? PaintText(palette[i % palette.Count]) : null;
				fill = dark && colorTheme ? Text("mainBkg") : slot ?? Text("mainBkg");
				stroke = slot ?? Text("nodeBorder");
				text = Text("nodeBorder");
				rules.Add(Rule(
					[section + " rect", section + " path", section + " circle"],
					Paint("fill", fill),
					Paint("stroke", stroke),
					Theme("stroke-width", "strokeWidth"),
					neo ? CssDeclaration.WithReference("filter", "", "-drop-shadow", "") : null));
				rules.Add(Rule([section + " text"], Paint("fill", text), Theme("font-weight", "fontWeight")));
			}
			else
			{
				fill = Text("cScale" + JsNumber.ToString(i));
				text = Text("cScaleLabel" + JsNumber.ToString(i));
				rules.Add(Rule([section + " rect", section + " path", section + " circle", section + " path"], Paint("fill", fill)));
				rules.Add(Rule([section + " text"], Paint("fill", text)));
			}

			rules.Add(Rule([".node-icon-" + JsNumber.ToString(i - 1)], Fixed("font-size", "40px"), Theme("color", "cScaleLabel" + JsNumber.ToString(i))));
			rules.Add(Rule([".section-edge-" + JsNumber.ToString(i - 1)], Theme("stroke", "cScale" + JsNumber.ToString(i))));
			rules.Add(Rule([".edge-depth-" + JsNumber.ToString(i - 1)], Fixed("stroke-width", JsNumber.ToString(17 - (3 * i)))));
			rules.Add(Rule([section + " line"], Paint("stroke", line), Fixed("stroke-width", "3")));
			rules.Add(redux
				? Rule([".lineWrapper line"], Theme("stroke", "nodeBorder"), Theme("stroke-width", "strokeWidth"))
				: Rule([".lineWrapper line"], Theme("stroke", "cScaleLabel" + JsNumber.ToString(i))));
			rules.Add(Rule([".disabled", ".disabled circle", ".disabled text"], Paint("fill", Text("tertiaryColor") ?? "lightgray")));
			rules.Add(Rule([".disabled text"], Paint("fill", Text("clusterBorder") ?? "#efefef")));

			var wrapped = ".eventWrapper " + section;
			events.Add(Rule([wrapped + " rect", wrapped + " path", wrapped + " circle"], Bright("fill", fill), stroke is null ? null : Bright("stroke", stroke)));
			events.Add(Rule([wrapped + " text"], Bright("fill", text)));
			events.Add(Rule([wrapped + " line"], Bright("stroke", line)));
		}

		if (Truthy(Variable("useGradient")) && Truthy(Variable("THEME_COLOR_LIMIT")) && theme != "neutral")
		{
			for (var i = 0; i < limit; i++)
			{
				var section = ".section-" + JsNumber.ToString(i - 1) + "[data-look=\"neo\"]";
				var gradient = CssDeclaration.WithReference("stroke", "", "-gradient", "");
				rules.Add(Rule([section + " rect", section + " path", section + " circle"], Theme("fill", "mainBkg"), gradient, Fixed("stroke-width", "2")));
				rules.Add(Rule([section + " line"], gradient, Fixed("stroke-width", "2")));
				var wrapped = ".eventWrapper " + section;
				events.Add(Rule([wrapped + " rect", wrapped + " path", wrapped + " circle"], Bright("fill", Text("mainBkg"))));
				events.Add(Rule([wrapped + " line"], gradient));
			}
		}

		rules.Add(Rule([".section-root rect", ".section-root path", ".section-root circle"], Theme("fill", "git0")));
		rules.Add(Rule([".section-root text"], Theme("fill", "gitBranchLabel0")));
		rules.Add(Rule([".edge"], Fixed("fill", "none")));
		rules.AddRange(events);
		return rules;
	}

	/// <summary>
	/// <c>colorSlotCount(THEME_COLOR_LIMIT)</c> of <c>colorThemeGate.ts</c>: the limit when it is a whole number from 1
	/// to 64, and 12 otherwise.
	/// </summary>
	private static int SlotCount(MermaidValue? limit) =>
		limit is { Kind: MermaidValueKind.Number } number && number.Number == Math.Floor(number.Number) && number.Number is > 0 and <= 64 ? (int)number.Number : 12;

	private static bool Truthy(MermaidValue? value) => value switch
	{
		null => false,
		{ Kind: MermaidValueKind.Null } => false,
		{ Kind: MermaidValueKind.Boolean } flag => flag.Boolean,
		{ Kind: MermaidValueKind.Number } number => number.Number != 0 && !double.IsNaN(number.Number),
		{ Kind: MermaidValueKind.String } text => text.String.Length > 0,
		_ => true,
	};

	private static string? PaintText(MermaidValue value) => value.Kind switch
	{
		MermaidValueKind.String => value.String,
		MermaidValueKind.Number => JsNumber.ToString(value.Number),
		_ => null,
	};

	/// <summary>The colour <c>brightness(120%)</c> paints for <paramref name="color"/>, or <c>null</c> when it is not a colour.</summary>
	private static CssDeclaration? Bright(string property, string? color) =>
		color is not null && Khroma.TryRgba(color, out var r, out var g, out var b, out var a)
			? CssDeclaration.FromTheme(property, Khroma.Rgba(Math.Round(r * Brightness), Math.Round(g * Brightness), Math.Round(b * Brightness), a))
			: null;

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
