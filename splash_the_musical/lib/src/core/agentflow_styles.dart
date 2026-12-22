// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class AgentflowStyles {
	static final List<String?> Kinds = AgentflowStyles.buildKinds();

	static List<String?> buildKinds() {
		return <String?>["tool", "task", "decision", "input", "refdoc", "connector", "action"];
	}

	static List<CssRule> rules(MermaidConfig config) {
		CssDeclaration? fixed_(String property, String value) => CssDeclaration.fromThemeStringStringBool(property, value, false);
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		MermaidValue? options = config.themeVariables;
		MermaidValue? option(String name) => ((options != null) && (options!.kind == 5)) ? options!.getItem(name) : null;
		String text(String name) {
			MermaidValue? value = null;
			return ((value = option(name)) != null) ? PreambleParser.toJsString(value!) : "undefined";
		}
		MermaidValue? or(String first, String second) {
			MermaidValue? value = null;
			return (((value = option(first)) != null) && PreambleParser.isTruthy(value!)) ? value! : option(second);
		}
		CssDeclaration? theme(String property, String name) => CssDeclaration.fromThemeStringMermaidValueString(property, option(name), "");
		MermaidValue widthFn(double fallback) {
			MermaidValue? width = null;
			return (((width = option("strokeWidth")) != null) && (!(width!.kind == 0))) ? width! : MermaidValue.fromNumber(fallback);
		}
		List<CssRule> rules = <CssRule>[];
		AgentflowStyles.addColors(rules, config, option("borderColorArray"), option("bkgColorArray"));
		MermaidValue? textColor = or("nodeTextColor", "textColor");
		CssDeclaration? textColorFn(String property) => CssDeclaration.fromThemeStringMermaidValueString(property, textColor, "");
		rules.add(AgentflowStyles.rule(<String?>[".label"], <CssDeclaration?>[theme("font-family", "fontFamily"), textColorFn("color")], 0, 2));
		rules.add(AgentflowStyles.rule(<String?>[".cluster-label text"], <CssDeclaration?>[theme("fill", "titleColor")], 0, 1));
		rules.add(AgentflowStyles.rule(<String?>[".cluster-label span"], <CssDeclaration?>[theme("color", "titleColor")], 0, 1));
		rules.add(AgentflowStyles.rule(<String?>[".cluster-label span p"], <CssDeclaration?>[fixed_("background-color", "transparent")], 0, 1));
		rules.add(AgentflowStyles.rule(<String?>[".label text", "span"], <CssDeclaration?>[textColorFn("fill"), textColorFn("color")], 0, 2));
		rules.add(AgentflowStyles.rule(<String?>[".node rect", ".node circle", ".node ellipse", ".node polygon", ".node path"], <CssDeclaration?>[theme("fill", "mainBkg"), theme("stroke", "nodeBorder"), CssDeclaration.fromThemeStringMermaidValueString("stroke-width", widthFn(1.0), "px")], 0, 3));
		rules.add(AgentflowStyles.rule(<String?>[".rough-node .label text", ".node .label text", ".image-shape .label", ".icon-shape .label"], <CssDeclaration?>[fixed_("text-anchor", "middle")], 0, 1));
		rules.add(AgentflowStyles.rule(<String?>[".node .katex path"], <CssDeclaration?>[textColorFn("fill"), textColorFn("stroke"), fixed_("stroke-width", "1px")], 0, 3));
		rules.add(AgentflowStyles.rule(<String?>[".rough-node .label", ".node .label", ".image-shape .label", ".icon-shape .label"], <CssDeclaration?>[fixed_("text-align", "center")], 0, 1));
		rules.add(AgentflowStyles.rule(<String?>[".node.clickable"], <CssDeclaration?>[fixed_("cursor", "pointer")], 0, 1));
		rules.add(AgentflowStyles.rule(<String?>[".root .anchor path"], <CssDeclaration?>[CssDeclaration.fromThemeStringStringBool("fill", text("lineColor"), true), fixed_("stroke-width", "0"), theme("stroke", "lineColor")], 0, 3));
		rules.add(AgentflowStyles.rule(<String?>[".arrowheadPath"], <CssDeclaration?>[theme("fill", "arrowheadColor")], 0, 1));
		rules.add(AgentflowStyles.rule(<String?>[".edgePaths .path"], <CssDeclaration?>[theme("stroke", "lineColor"), CssDeclaration.fromThemeStringMermaidValueString("stroke-width", widthFn(2.0), "px")], 0, 2));
		rules.add(AgentflowStyles.rule(<String?>[".flowchart-link"], <CssDeclaration?>[theme("stroke", "lineColor"), fixed_("fill", "none")], 0, 2));
		rules.add(AgentflowStyles.rule(<String?>[".edgeLabel"], <CssDeclaration?>[theme("background-color", "edgeLabelBackground"), fixed_("text-align", "center")], 0, 2));
		rules.add(AgentflowStyles.rule(<String?>[".edgeLabel p"], <CssDeclaration?>[theme("background-color", "edgeLabelBackground")], 0, 1));
		rules.add(AgentflowStyles.rule(<String?>[".edgeLabel rect"], <CssDeclaration?>[fixed_("opacity", "0.5"), theme("background-color", "edgeLabelBackground"), theme("fill", "edgeLabelBackground")], 0, 3));
		rules.add(AgentflowStyles.rule(<String?>[".labelBkg"], <CssDeclaration?>[AgentflowStyles.fade(text("edgeLabelBackground"))], 0, 1));
		rules.add(AgentflowStyles.rule(<String?>[".cluster rect"], <CssDeclaration?>[theme("fill", "clusterBkg"), theme("stroke", "clusterBorder"), fixed_("stroke-width", "1px")], 0, 3));
		rules.add(AgentflowStyles.rule(<String?>[".flow-cluster rect"], <CssDeclaration?>[fixed_("fill", "none"), theme("stroke", "clusterBorder"), fixed_("stroke-width", "0.75px")], 0, 3));
		rules.add(AgentflowStyles.rule(<String?>[".node .collapsed-indicator"], <CssDeclaration?>[theme("fill", "nodeBorder"), fixed_("stroke", "none"), fixed_("stroke-width", "0"), fixed_("opacity", "0.5")], 0, 4));
		rules.add(AgentflowStyles.rule(<String?>[".node .collapsed-separator"], <CssDeclaration?>[CssDeclaration.fromThemeStringMermaidValueString("stroke", or("flowContainerStroke", "secondaryBorderColor"), ""), fixed_("stroke-width", "0.75px")], 0, 2));
		rules.add(AgentflowStyles.rule(<String?>[".cluster text"], <CssDeclaration?>[theme("fill", "titleColor")], 0, 1));
		rules.add(AgentflowStyles.rule(<String?>[".cluster span"], <CssDeclaration?>[theme("color", "titleColor")], 0, 1));
		rules.add(AgentflowStyles.rule(<String?>["div.mermaidTooltip"], <CssDeclaration?>[fixed_("position", "absolute"), fixed_("text-align", "center"), fixed_("max-width", "200px"), fixed_("padding", "2px"), theme("font-family", "fontFamily"), fixed_("font-size", "12px"), theme("background", "tertiaryColor"), CssDeclaration.fromThemeStringStringBool("border", "1px solid ${text("border2")}", false), fixed_("border-radius", "2px"), fixed_("pointer-events", "none"), fixed_("z-index", "100")], 0, 11));
		rules.add(AgentflowStyles.rule(<String?>[".agentflowTitleText"], <CssDeclaration?>[fixed_("text-anchor", "middle"), fixed_("font-size", "18px"), theme("fill", "textColor")], 0, 3));
		rules.add(AgentflowStyles.rule(<String?>["rect.text"], <CssDeclaration?>[fixed_("fill", "none"), fixed_("stroke-width", "0")], 0, 2));
		rules.add(AgentflowStyles.rule(<String?>[".icon-shape", ".image-shape"], <CssDeclaration?>[theme("background-color", "edgeLabelBackground"), fixed_("text-align", "center")], 0, 2));
		rules.add(AgentflowStyles.rule(<String?>[".icon-shape p", ".image-shape p"], <CssDeclaration?>[theme("background-color", "edgeLabelBackground"), fixed_("padding", "2px")], 0, 2));
		rules.add(AgentflowStyles.rule(<String?>[".icon-shape .label rect", ".image-shape .label rect"], <CssDeclaration?>[fixed_("opacity", "0.5"), theme("background-color", "edgeLabelBackground"), theme("fill", "edgeLabelBackground")], 0, 3));
		rules.add(AgentflowStyles.rule(<String?>[".label-icon"], <CssDeclaration?>[fixed_("display", "inline-block"), fixed_("height", "1em"), fixed_("overflow", "visible"), fixed_("vertical-align", "-0.125em")], 0, 4));
		rules.add(AgentflowStyles.rule(<String?>[".node .label-icon path"], <CssDeclaration?>[fixed_("fill", "currentColor"), fixed_("stroke", "revert"), fixed_("stroke-width", "revert")], 0, 3));
		return rules;
	}

	static List<StyleClass> classes(AgentflowDocument document) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		List<StyleClass> classes = <StyleClass>[];
		List<AgentflowClass> t6530_l = document.classes;
		int t6531_n = t6530_l.length;
		for (int t6532_i = 0; t6532_i < t6531_n; t6532_i++) {
			AgentflowClass c = t6530_l[t6532_i];
			{
				classes.add(StyleClass(c.id, c.styles, AgentflowData.textStyles(c)));
			}
		}
		return classes;
	}

	static void addColors(List<CssRule> rules, MermaidConfig config, MermaidValue? borders, MermaidValue? backgrounds) {
		if ((!FlowchartStyles.isColorTheme(config)) || (!((borders != null) && (borders!.kind == 4)))) {
			return;
		}
		String? name = null;
		String look = ((((name = config.look) != null) && (name!.length > 0)) && AgentflowStyles.isLookName(name!)) ? name! : "classic";
		MermaidValue? list = null;
		List<MermaidValue>? fills = ((((list = backgrounds) != null) && (list!.kind == 4)) && (list!.items.length > 0)) ? list!.items : null;
		CssDeclaration? fill(int slot) => (fills == null) ? null : CssDeclaration.fromThemeStringStringBool("fill", PreambleParser.toJsString(fills![slot.remainder(fills!.length)]), false);
		List<MermaidValue> palette = borders!.items;
		CssDeclaration? stroke(int slot) => CssDeclaration.fromThemeStringStringBool("stroke", PreambleParser.toJsString(palette[slot.remainder(palette.length)]), false);
		for (int slot = 0; slot < AgentflowStyles.Kinds.length; slot++) {
			String selector = "[data-look=\"${look}\"].node.af-kind-${AgentflowStyles.Kinds[slot]!}";
			rules.add(AgentflowStyles.rule(<String?>["${selector} rect", "${selector} path", "${selector} polygon"], <CssDeclaration?>[stroke(slot), fill(slot)], 0, 2));
		}
		int containers = math.max(1, palette.length - AgentflowStyles.Kinds.length);
		for (int i = 0; i < containers; i++) {
			int slot = AgentflowData.containerSlot(i, palette.length);
			String expanded = "[data-look=\"${look}\"][data-color-id=\"color-${slot}\"].cluster";
			String collapsed = "[data-look=\"${look}\"][data-color-id=\"color-${slot}\"].node";
			rules.add(AgentflowStyles.rule(<String?>["${expanded} rect", "${collapsed} rect", "${expanded} path", "${collapsed} path"], <CssDeclaration?>[stroke(slot), fill(slot)], 0, 2));
		}
	}

	static CssDeclaration? fade(String color) {
		try {
			return CssDeclaration.fromThemeStringStringBool("background-color", Khroma.fade(color, 0.5), false);
		} catch (t6537_e) {
			if (t6537_e is MermaidFormatException) {
				return null;
			} else {
				rethrow;
			}
		}
	}

	static bool isLookName(String name) {
		String t6538_l = name;
		int t6539_n = t6538_l.length;
		for (int t6540_i = 0; t6540_i < t6539_n; t6540_i++) {
			int c = t6538_l.codeUnitAt(t6540_i);
			{
				if ((!CharIsAscii.isAsciiLetterOrDigit(c)) && (!((c == 95) || (c == 45)))) {
					return false;
				}
			}
		}
		return true;
	}

	static CssStyleRule rule(List<String?> selectors, List<CssDeclaration?> declarations_a, int declarations_o, int declarations_n) {
		List<CssSelector?> parsed = List<CssSelector?>.filled(selectors.length, null);
		for (int i = 0; i < selectors.length; i++) {
			parsed[i] = CssSelector.parse(selectors[i]!);
		}
		return CssStyleRule.ofIReadOnlyListCssDeclarationSpan(parsed.cast<CssSelector>(), declarations_a, declarations_o, declarations_n);
	}
}
