// Upstream: packages/mermaid/src/diagrams/agentflow/styles.ts
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;
using SplashTheMusical.Themes;

namespace SplashTheMusical.Diagrams.Agentflow;

/// <summary>
/// The agentflow diagram's styles: the rules of <c>getStyles</c> in <c>diagrams/agentflow/styles.ts</c>, with
/// <c>genColor</c>'s palette rules first, and the classes of <c>classDef</c>.
/// </summary>
/// <remarks>
/// The template's <c>.label text,span</c> is the two selectors <c>.label text</c> and <c>span</c>, and its nested
/// <c>.edgeLabel p</c> and <c>.edgeLabel rect</c> blocks are rules of their own. A declaration whose theme variable is
/// missing or outside <see cref="CssDeclaration"/>'s grammar is left out, as mermaid.js's stylis drops an empty one.
/// mermaid.js gives a collapsed flow's separator line the stroke <c>flowContainerStroke</c> or
/// <c>secondaryBorderColor</c> as an attribute, which the <c>.node .collapsed-separator</c> rule carries here.
/// </remarks>
internal static class AgentflowStyles
{
	/// <summary><c>KINDS</c> of <c>colorSlots.ts</c>, each at the palette slot of its place.</summary>
	private static readonly string[] Kinds = BuildKinds();

	private static string[] BuildKinds() => ["tool", "task", "decision", "input", "refdoc", "connector", "action"];

	/// <summary><c>getStyles</c> with the options <c>createUserStyles</c> passes: the theme variables with the config's <c>theme</c> and <c>look</c>.</summary>
	public static List<CssRule> Rules(MermaidConfig config)
	{
		ArgumentNullException.ThrowIfNull(config);
		var options = config.ThemeVariables;
		MermaidValue? Option(string name) => options is { Kind: MermaidValueKind.Mapping } ? options[name] : null;
		string Text(string name) => Option(name) is { } value ? PreambleParser.ToJsString(value) : "undefined";
		MermaidValue? Or(string first, string second) => Option(first) is { } value && PreambleParser.IsTruthy(value) ? value : Option(second);
		CssDeclaration? Theme(string property, string name) => CssDeclaration.FromTheme(property, Option(name));
		CssDeclaration? Fixed(string property, string value) => CssDeclaration.FromTheme(property, value);
		MermaidValue Width(double fallback) => Option("strokeWidth") is { Kind: not MermaidValueKind.Null } width ? width : MermaidValue.FromNumber(fallback);

		var rules = new List<CssRule>();
		AddColors(rules, config, Option("borderColorArray"), Option("bkgColorArray"));
		var textColor = Or("nodeTextColor", "textColor");
		CssDeclaration? TextColor(string property) => CssDeclaration.FromTheme(property, textColor);
		rules.Add(Rule([".label"], Theme("font-family", "fontFamily"), TextColor("color")));
		rules.Add(Rule([".cluster-label text"], Theme("fill", "titleColor")));
		rules.Add(Rule([".cluster-label span"], Theme("color", "titleColor")));
		rules.Add(Rule([".cluster-label span p"], Fixed("background-color", "transparent")));
		rules.Add(Rule([".label text", "span"], TextColor("fill"), TextColor("color")));
		rules.Add(Rule(
			[".node rect", ".node circle", ".node ellipse", ".node polygon", ".node path"],
			Theme("fill", "mainBkg"),
			Theme("stroke", "nodeBorder"),
			CssDeclaration.FromTheme("stroke-width", Width(1), "px")));
		rules.Add(Rule([".rough-node .label text", ".node .label text", ".image-shape .label", ".icon-shape .label"], Fixed("text-anchor", "middle")));
		rules.Add(Rule([".node .katex path"], TextColor("fill"), TextColor("stroke"), Fixed("stroke-width", "1px")));
		rules.Add(Rule([".rough-node .label", ".node .label", ".image-shape .label", ".icon-shape .label"], Fixed("text-align", "center")));
		rules.Add(Rule([".node.clickable"], Fixed("cursor", "pointer")));
		rules.Add(Rule(
			[".root .anchor path"],
			CssDeclaration.FromTheme("fill", Text("lineColor"), important: true),
			Fixed("stroke-width", "0"),
			Theme("stroke", "lineColor")));
		rules.Add(Rule([".arrowheadPath"], Theme("fill", "arrowheadColor")));
		rules.Add(Rule([".edgePaths .path"], Theme("stroke", "lineColor"), CssDeclaration.FromTheme("stroke-width", Width(2), "px")));
		rules.Add(Rule([".flowchart-link"], Theme("stroke", "lineColor"), Fixed("fill", "none")));
		rules.Add(Rule([".edgeLabel"], Theme("background-color", "edgeLabelBackground"), Fixed("text-align", "center")));
		rules.Add(Rule([".edgeLabel p"], Theme("background-color", "edgeLabelBackground")));
		rules.Add(Rule([".edgeLabel rect"], Fixed("opacity", "0.5"), Theme("background-color", "edgeLabelBackground"), Theme("fill", "edgeLabelBackground")));
		rules.Add(Rule([".labelBkg"], Fade(Text("edgeLabelBackground"))));
		rules.Add(Rule([".cluster rect"], Theme("fill", "clusterBkg"), Theme("stroke", "clusterBorder"), Fixed("stroke-width", "1px")));
		rules.Add(Rule([".flow-cluster rect"], Fixed("fill", "none"), Theme("stroke", "clusterBorder"), Fixed("stroke-width", "0.75px")));
		rules.Add(Rule([".node .collapsed-indicator"], Theme("fill", "nodeBorder"), Fixed("stroke", "none"), Fixed("stroke-width", "0"), Fixed("opacity", "0.5")));
		rules.Add(Rule([".node .collapsed-separator"], CssDeclaration.FromTheme("stroke", Or("flowContainerStroke", "secondaryBorderColor")), Fixed("stroke-width", "0.75px")));
		rules.Add(Rule([".cluster text"], Theme("fill", "titleColor")));
		rules.Add(Rule([".cluster span"], Theme("color", "titleColor")));
		rules.Add(Rule(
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
			Fixed("z-index", "100")));
		rules.Add(Rule([".agentflowTitleText"], Fixed("text-anchor", "middle"), Fixed("font-size", "18px"), Theme("fill", "textColor")));
		rules.Add(Rule(["rect.text"], Fixed("fill", "none"), Fixed("stroke-width", "0")));
		rules.Add(Rule([".icon-shape", ".image-shape"], Theme("background-color", "edgeLabelBackground"), Fixed("text-align", "center")));
		rules.Add(Rule([".icon-shape p", ".image-shape p"], Theme("background-color", "edgeLabelBackground"), Fixed("padding", "2px")));
		rules.Add(Rule(
			[".icon-shape .label rect", ".image-shape .label rect"],
			Fixed("opacity", "0.5"),
			Theme("background-color", "edgeLabelBackground"),
			Theme("fill", "edgeLabelBackground")));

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

	/// <summary><c>AgentFlowDB.getClasses</c>: the <c>classDef</c> classes, in the order the source first defines them.</summary>
	public static List<StyleClass> Classes(AgentflowDocument document)
	{
		ArgumentNullException.ThrowIfNull(document);
		var classes = new List<StyleClass>(document.Classes.Count);
		foreach (var c in document.Classes)
		{
			classes.Add(new StyleClass(c.Id, c.Styles, AgentflowData.TextStyles(c)));
		}

		return classes;
	}

	/// <summary>
	/// <c>genColor</c>: under a colour theme, the stroke and fill of each vertex kind's slot, then of each container
	/// slot, expanded or collapsed.
	/// </summary>
	private static void AddColors(List<CssRule> rules, MermaidConfig config, MermaidValue? borders, MermaidValue? backgrounds)
	{
		if (!FlowchartStyles.IsColorTheme(config) || borders is not { Kind: MermaidValueKind.Sequence })
		{
			return;
		}

		var look = config.Look is { Length: > 0 } name && IsLookName(name) ? name : "classic";
		var fills = backgrounds is { Kind: MermaidValueKind.Sequence } list && list.Items.Count > 0 ? list.Items : null;
		var palette = borders.Items;
		CssDeclaration? Stroke(int slot) => CssDeclaration.FromTheme("stroke", PreambleParser.ToJsString(palette[slot % palette.Count]));
		CssDeclaration? Fill(int slot) => fills is null ? null : CssDeclaration.FromTheme("fill", PreambleParser.ToJsString(fills[slot % fills.Count]));
		for (var slot = 0; slot < Kinds.Length; slot++)
		{
			var selector = $"[data-look=\"{look}\"].node.af-kind-{Kinds[slot]}";
			rules.Add(Rule([selector + " rect", selector + " path", selector + " polygon"], Stroke(slot), Fill(slot)));
		}

		var containers = Math.Max(1, palette.Count - Kinds.Length);
		for (var i = 0; i < containers; i++)
		{
			var slot = AgentflowData.ContainerSlot(i, palette.Count);
			var expanded = $"[data-look=\"{look}\"][data-color-id=\"color-{slot}\"].cluster";
			var collapsed = $"[data-look=\"{look}\"][data-color-id=\"color-{slot}\"].node";
			rules.Add(Rule([expanded + " rect", collapsed + " rect", expanded + " path", collapsed + " path"], Stroke(slot), Fill(slot)));
		}
	}

	// fade: rgba() of the colour's channels at half opacity. khroma throws on a colour it cannot read, and the rule is
	// left without the declaration.
	private static CssDeclaration? Fade(string color)
	{
		try
		{
			return CssDeclaration.FromTheme("background-color", Khroma.Fade(color, 0.5));
		}
		catch (MermaidFormatException)
		{
			return null;
		}
	}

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
