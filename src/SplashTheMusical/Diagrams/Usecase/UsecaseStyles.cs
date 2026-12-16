// Upstream: packages/mermaid/src/diagrams/usecase/styles.ts
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Usecase;

/// <summary>
/// The use case diagram's styles: the rules of <c>getStyles</c> in <c>diagrams/usecase/styles.ts</c>, with the colour
/// slots of <c>genColor</c>. The db has no <c>getClasses</c>, so a <c>classDef</c> reaches an element only through its
/// compiled styles, which <see cref="FlowchartStyles.ElementRules"/> writes.
/// </summary>
/// <remarks>
/// A <c>var(--mermaid-usecase-*)</c> font is the value the renderer sets the variable to from the <c>usecase</c>
/// config. A declaration whose theme variable is missing or outside <see cref="CssDeclaration"/>'s grammar is left out,
/// as mermaid.js's stylis drops an empty one.
/// </remarks>
internal static class UsecaseStyles
{
	public static List<CssRule> Rules(MermaidConfig config)
	{
		ArgumentNullException.ThrowIfNull(config);
		var options = config.ThemeVariables;
		MermaidValue? Option(string name) => options is { Kind: MermaidValueKind.Mapping } ? options[name] : null;
		MermaidValue? First(params string[] names)
		{
			foreach (var name in names)
			{
				if (Option(name) is { Kind: not MermaidValueKind.Null } value)
				{
					return value;
				}
			}

			return null;
		}

		CssDeclaration? Theme(string property, MermaidValue? value) => CssDeclaration.FromTheme(property, value);
		CssDeclaration? Fixed(string property, string value) => CssDeclaration.FromTheme(property, value);

		var actorBkg = First("usecaseActorBkg", "actorBkg", "mainBkg");
		var actorBorder = First("usecaseActorBorder", "actorBorder", "primaryColor");
		var bkg = First("usecaseBkg", "mainBkg");
		var border = First("usecaseBorder", "nodeBorder", "primaryColor");
		var boundaryBkg = First("usecaseBoundaryBkg", "clusterBkg");
		var boundaryBorder = First("usecaseBoundaryBorder", "clusterBorder");
		var includeLine = First("usecaseIncludeLine", "lineColor");
		var extendLine = First("usecaseExtendLine", "lineColor");
		var actorText = First("actorTextColor", "primaryTextColor");
		var primaryText = Option("primaryTextColor");
		var titleText = First("titleColor", "primaryTextColor");
		var usecase = config.Usecase;
		var look = Look(config.Look);
		var handDrawn = look == "handDrawn";

		var rules = new List<CssRule>();
		AddColorSlots(rules, config, look, Option("borderColorArray"), Option("bkgColorArray"), usecase.ColorScheme == "rotate");
		rules.Add(Rule([".usecase-actor"], Theme("color", actorText)));
		rules.Add(Rule(
			[".usecase-actor-shape", ".usecase-actor-hollow", ".usecase-actor-awesome", ".usecase-actor-icon"],
			Theme("fill", actorBkg),
			Theme("stroke", actorBorder),
			Fixed("stroke-width", "2px")));
		if (!handDrawn)
		{
			rules.Add(Rule([".node.usecase-actor .usecase-actor-glyph path", ".node.usecase-actor .usecase-actor-glyph circle"], Theme("stroke", actorBorder)));
		}

		rules.Add(Rule(
			[".usecase-actor .nodeLabel", ".actor-label"],
			Theme("color", actorText),
			Theme("fill", actorText),
			Fixed("font-family", usecase.ActorFontFamily ?? ""),
			Fixed("font-size", Px(usecase.ActorFontSize ?? 14)),
			Fixed("font-weight", usecase.ActorFontWeight ?? "normal")));
		rules.Add(Rule(
			[".usecase-element ellipse", ".usecase-element rect", ".usecase-business ellipse", ".usecase-business rect"],
			Theme("fill", bkg),
			Theme("stroke", border),
			Fixed("stroke-width", "2px")));
		if (!handDrawn)
		{
			var scope = $"[data-look=\"{look}\"].node.usecase-element";
			rules.Add(Rule([scope + " ellipse", scope + " rect"], Theme("fill", bkg), Theme("stroke", border)));
			rules.Add(Rule([scope + " .usecase-business-marker"], Theme("stroke", border)));
		}

		rules.Add(Rule(
			[".usecase-element .nodeLabel", ".usecase-label"],
			Theme("color", primaryText),
			Theme("fill", primaryText),
			Fixed("font-family", usecase.UsecaseFontFamily ?? ""),
			Fixed("font-size", Px(usecase.UsecaseFontSize ?? 12)),
			Fixed("font-weight", usecase.UsecaseFontWeight ?? "normal")));
		rules.Add(Rule([".usecase-stereotype", ".usecase-business-marker"], Theme("color", primaryText), Theme("fill", primaryText), Theme("stroke", border)));
		rules.Add(Rule(
			[".system-boundary rect.boundary-body", ".system-boundary rect.boundary-tab", ".system-boundary-package-tab"],
			Theme("fill", boundaryBkg),
			Theme("stroke", boundaryBorder),
			Fixed("stroke-width", "1px")));
		rules.Add(Rule([".system-boundary-title text"], Theme("fill", titleText)));
		rules.Add(Rule([".system-boundary-title span"], Theme("color", titleText)));
		rules.Add(Rule([".usecase-note"], Theme("fill", Option("noteBkgColor")), Theme("stroke", Option("noteBorderColor")), Theme("color", Option("noteTextColor"))));
		rules.Add(Rule([".usecase-note .nodeLabel"], Theme("color", Option("noteTextColor")), Theme("fill", Option("noteTextColor"))));

		// The note shape fills its outline with noteBkgColor through roughjs, which STM's shared note shape leaves to the theme.
		rules.Add(Rule([".usecase-note .label-container"], Theme("fill", Option("noteBkgColor"))));
		rules.Add(Rule([".usecase-json-table", ".usecase-json-table rect", ".usecase-json-cell"], Theme("fill", Option("mainBkg")), Theme("stroke", First("nodeBorder", "primaryColor"))));
		rules.Add(Rule([".usecase-json-title", ".usecase-json-key", ".usecase-json-value"], Theme("color", primaryText), Theme("fill", primaryText)));
		rules.Add(Rule([".relationship"], Fixed("fill", "none"), Theme("stroke", Option("lineColor"))));
		rules.Add(Rule([".relationship-include", ".relationship-extend", ".relationship-note"], Fixed("stroke-dasharray", "3")));
		rules.Add(Rule([".relationship-include"], Theme("stroke", includeLine)));
		rules.Add(Rule([".relationship-extend"], Theme("stroke", extendLine)));
		rules.Add(Rule([".relationship.edge-animation-fast", ".relationship.edge-animation-slow"], Fixed("stroke-linecap", "round")));
		rules.Add(Rule([".edgeLabel", ".edgeLabel p"], Theme("background-color", Option("edgeLabelBackground"))));
		rules.Add(Rule([".labelBkg"], Theme("background-color", Option("edgeLabelBackground")), Fixed("padding", "0 2px")));
		rules.Add(Rule([".edgeLabel .label rect"], Theme("fill", Option("edgeLabelBackground"))));
		rules.Add(Rule(
			[".relationship-label", ".edgeLabel"],
			Theme("color", primaryText),
			Theme("fill", primaryText),
			Theme("font-family", Option("fontFamily")),
			Fixed("font-size", "10px"),
			Fixed("font-weight", "normal")));
		rules.Add(Rule([".marker", ".marker.point", ".marker.circle", ".marker.cross"], Theme("fill", Option("lineColor")), Theme("stroke", Option("lineColor"))));
		rules.Add(Rule([".marker.extension"], Theme("fill", Option("mainBkg")), Theme("stroke", Option("lineColor"))));
		return rules;
	}

	/// <summary><c>safeLook</c>: the look when it is a plain name, or <c>classic</c>.</summary>
	private static string Look(string? look) =>
		look is { Length: > 0 } name && IsLookName(name) ? name : "classic";

	/// <summary>
	/// <c>genColor</c>: under a colour theme, each palette slot's border and fill on the boundaries, and with
	/// <c>usecase.colorScheme</c> <c>rotate</c> on the use cases and actors too.
	/// </summary>
	private static void AddColorSlots(List<CssRule> rules, MermaidConfig config, string look, MermaidValue? borders, MermaidValue? backgrounds, bool rotate)
	{
		if (!FlowchartStyles.IsColorTheme(config) || borders is not { Kind: MermaidValueKind.Sequence } || borders.Items.Count == 0)
		{
			return;
		}

		var fills = backgrounds is { Kind: MermaidValueKind.Sequence } list && list.Items.Count > 0 ? list.Items : null;
		for (var i = 0; i < borders.Items.Count; i++)
		{
			var border = CssDeclaration.FromTheme("stroke", PreambleParser.ToJsString(borders.Items[i]));
			var fill = fills is null ? null : CssDeclaration.FromTheme("fill", PreambleParser.ToJsString(fills[i % fills.Count]));
			var slot = $"[data-look=\"{look}\"][data-color-id=\"color-{i}\"]";
			rules.Add(Rule(
				[slot + ".system-boundary rect.boundary-body", slot + ".system-boundary rect.boundary-tab", slot + ".system-boundary .boundary-body path", slot + ".system-boundary .boundary-tab path"],
				border,
				fill));
			if (!rotate)
			{
				continue;
			}

			rules.Add(Rule([slot + ".usecase-element ellipse", slot + ".usecase-element rect"], border, fill));
			rules.Add(Rule([slot + ".usecase-element .usecase-business-marker"], border));
			rules.Add(Rule(
				[slot + ".usecase-actor .usecase-actor-shape", slot + ".usecase-actor .usecase-actor-hollow", slot + ".usecase-actor .usecase-actor-awesome", slot + ".usecase-actor .usecase-actor-icon"],
				border,
				fill));
			if (look != "handDrawn")
			{
				rules.Add(Rule([slot + ".usecase-actor .usecase-actor-glyph path", slot + ".usecase-actor .usecase-actor-glyph circle"], border));
			}
		}
	}

	private static string Px(double size) => JsNumber.ToString(size) + "px";

	private static bool IsLookName(string name)
	{
		foreach (var c in name)
		{
			if (!char.IsAsciiLetterOrDigit(c) && c is not ('_' or '-'))
			{
				return false;
			}
		}

		return true;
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
