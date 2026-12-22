// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class StateStyles {

	static List<CssRule> rules(MermaidConfig config) {
		CssDeclaration? fixed_(String property, String value) => CssDeclaration.fromThemeStringStringBool(property, value, false);
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		MermaidValue? options = config.themeVariables;
		MermaidValue? option(String name) => ((options != null) && (options!.kind == 5)) ? options!.getItem(name) : null;
		MermaidValue? or(String first, String second) {
			MermaidValue? value = null;
			return (((value = option(first)) != null) && PreambleParser.isTruthy(value!)) ? value! : option(second);
		}
		CssDeclaration? theme(String property, String name) => CssDeclaration.fromThemeStringMermaidValueString(property, option(name), "");
		CssDeclaration? either(String property, String first, String second) => CssDeclaration.fromThemeStringMermaidValueString(property, or(first, second), "");
		MermaidValue strokeWidthFn() {
			MermaidValue? width = null;
			return (((width = option("strokeWidth")) != null) && PreambleParser.isTruthy(width!)) ? width! : MermaidValue.fromNumber(1.0);
		}
		CssDeclaration? widthFn(String unit) => CssDeclaration.fromThemeStringMermaidValueString("stroke-width", strokeWidthFn(), unit);
		MermaidValue? alt = null;
		MermaidValue altBackground = (((alt = option("altBackground")) != null) && PreambleParser.isTruthy(alt!)) ? alt! : MermaidValue.fromString("#efefef");
		List<CssRule> rules = <CssRule>[];
		StateStyles.addColorSlots(rules, config, option("borderColorArray"), option("bkgColorArray"));
		String barbEnd = "#\u0001_stateDiagram-barbEnd";
		rules.add(StateStyles.rule(<String?>["defs ${barbEnd}"], <CssDeclaration?>[theme("fill", "transitionColor"), theme("stroke", "transitionColor")], 0, 2));
		rules.add(StateStyles.rule(<String?>["g.stateGroup text"], <CssDeclaration?>[theme("fill", "nodeBorder"), fixed_("stroke", "none"), fixed_("font-size", "10px")], 0, 3));
		rules.add(StateStyles.rule(<String?>["g.stateGroup text"], <CssDeclaration?>[theme("fill", "textColor"), fixed_("stroke", "none"), fixed_("font-size", "10px")], 0, 3));
		rules.add(StateStyles.rule(<String?>["g.stateGroup .state-title"], <CssDeclaration?>[fixed_("font-weight", "bolder"), theme("fill", "stateLabelColor")], 0, 2));
		rules.add(StateStyles.rule(<String?>["g.stateGroup rect"], <CssDeclaration?>[theme("fill", "mainBkg"), theme("stroke", "nodeBorder")], 0, 2));
		rules.add(StateStyles.rule(<String?>["g.stateGroup line"], <CssDeclaration?>[theme("stroke", "lineColor"), widthFn("")], 0, 2));
		rules.add(StateStyles.rule(<String?>[".transition"], <CssDeclaration?>[theme("stroke", "transitionColor"), widthFn(""), fixed_("fill", "none")], 0, 3));
		rules.add(StateStyles.rule(<String?>[".stateGroup .composit"], <CssDeclaration?>[theme("fill", "background")], 0, 1));
		rules.add(StateStyles.rule(<String?>[".stateGroup .alt-composit"], <CssDeclaration?>[fixed_("fill", "#e0e0e0")], 0, 1));
		rules.add(StateStyles.rule(<String?>[".state-note"], <CssDeclaration?>[theme("stroke", "noteBorderColor"), theme("fill", "noteBkgColor")], 0, 2));
		rules.add(StateStyles.rule(<String?>[".state-note text"], <CssDeclaration?>[theme("fill", "noteTextColor"), fixed_("stroke", "none"), fixed_("font-size", "10px")], 0, 3));
		rules.add(StateStyles.rule(<String?>[".stateLabel .box"], <CssDeclaration?>[fixed_("stroke", "none"), fixed_("stroke-width", "0"), theme("fill", "mainBkg"), fixed_("opacity", "0.5")], 0, 4));
		rules.add(StateStyles.rule(<String?>[".edgeLabel .label rect"], <CssDeclaration?>[theme("fill", "labelBackgroundColor"), fixed_("opacity", "0.5")], 0, 2));
		rules.add(StateStyles.rule(<String?>[".edgeLabel"], <CssDeclaration?>[theme("background-color", "edgeLabelBackground"), fixed_("text-align", "center")], 0, 2));
		rules.add(StateStyles.rule(<String?>[".edgeLabel p"], <CssDeclaration?>[theme("background-color", "edgeLabelBackground")], 0, 1));
		rules.add(StateStyles.rule(<String?>[".edgeLabel rect"], <CssDeclaration?>[fixed_("opacity", "0.5"), theme("background-color", "edgeLabelBackground"), theme("fill", "edgeLabelBackground")], 0, 3));
		rules.add(StateStyles.rule(<String?>[".edgeLabel .label text"], <CssDeclaration?>[either("fill", "transitionLabelColor", "tertiaryTextColor")], 0, 1));
		rules.add(StateStyles.rule(<String?>[".label div .edgeLabel"], <CssDeclaration?>[either("color", "transitionLabelColor", "tertiaryTextColor")], 0, 1));
		rules.add(StateStyles.rule(<String?>[".stateLabel text"], <CssDeclaration?>[theme("fill", "stateLabelColor"), fixed_("font-size", "10px"), fixed_("font-weight", "bold")], 0, 3));
		rules.add(StateStyles.rule(<String?>[".node circle.state-start"], <CssDeclaration?>[theme("fill", "specialStateColor"), theme("stroke", "specialStateColor")], 0, 2));
		rules.add(StateStyles.rule(<String?>[".node .fork-join"], <CssDeclaration?>[theme("fill", "specialStateColor"), theme("stroke", "specialStateColor")], 0, 2));
		rules.add(StateStyles.rule(<String?>[".node circle.state-end"], <CssDeclaration?>[theme("fill", "innerEndBackground"), theme("stroke", "background"), fixed_("stroke-width", "1.5")], 0, 3));
		rules.add(StateStyles.rule(<String?>[".end-state-inner"], <CssDeclaration?>[either("fill", "compositeBackground", "background"), fixed_("stroke-width", "1.5")], 0, 2));
		rules.add(StateStyles.rule(<String?>[".node rect"], <CssDeclaration?>[either("fill", "stateBkg", "mainBkg"), either("stroke", "stateBorder", "nodeBorder"), widthFn("px")], 0, 3));
		rules.add(StateStyles.rule(<String?>[".node polygon"], <CssDeclaration?>[theme("fill", "mainBkg"), either("stroke", "stateBorder", "nodeBorder"), widthFn("px")], 0, 3));
		rules.add(StateStyles.rule(<String?>[barbEnd], <CssDeclaration?>[theme("fill", "lineColor")], 0, 1));
		rules.add(StateStyles.rule(<String?>[".statediagram-cluster rect"], <CssDeclaration?>[theme("fill", "compositeTitleBackground"), either("stroke", "stateBorder", "nodeBorder"), widthFn("px")], 0, 3));
		rules.add(StateStyles.rule(<String?>[".cluster-label", ".nodeLabel"], <CssDeclaration?>[theme("color", "stateLabelColor")], 0, 1));
		rules.add(StateStyles.rule(<String?>[".statediagram-state .divider"], <CssDeclaration?>[either("stroke", "stateBorder", "nodeBorder")], 0, 1));
		rules.add(StateStyles.rule(<String?>[".statediagram-cluster.statediagram-cluster .inner"], <CssDeclaration?>[either("fill", "compositeBackground", "background")], 0, 1));
		rules.add(StateStyles.rule(<String?>[".statediagram-cluster.statediagram-cluster-alt .inner"], <CssDeclaration?>[CssDeclaration.fromThemeStringMermaidValueString("fill", altBackground, "")], 0, 1));
		rules.add(StateStyles.rule(<String?>[".statediagram-state rect.divider"], <CssDeclaration?>[fixed_("stroke-dasharray", "10,10"), CssDeclaration.fromThemeStringMermaidValueString("fill", altBackground, "")], 0, 2));
		rules.add(StateStyles.rule(<String?>[".note-edge"], <CssDeclaration?>[fixed_("stroke-dasharray", "5")], 0, 1));
		for (int i = 0; i < 2; i++) {
			rules.add(StateStyles.rule(<String?>[".statediagram-note rect"], <CssDeclaration?>[theme("fill", "noteBkgColor"), theme("stroke", "noteBorderColor"), fixed_("stroke-width", "1px")], 0, 3));
		}
		rules.add(StateStyles.rule(<String?>[".statediagram-note text"], <CssDeclaration?>[theme("fill", "noteTextColor")], 0, 1));
		rules.add(StateStyles.rule(<String?>[".statediagram-note .nodeLabel"], <CssDeclaration?>[theme("color", "noteTextColor")], 0, 1));
		rules.add(StateStyles.rule(<String?>[".statediagram .edgeLabel"], <CssDeclaration?>[fixed_("color", "red")], 0, 1));
		rules.add(StateStyles.rule(<String?>[".statediagramTitleText"], <CssDeclaration?>[fixed_("text-anchor", "middle"), fixed_("font-size", "18px"), theme("fill", "textColor")], 0, 3));
		MermaidValue? useGradient = null;
		bool gradient = ((useGradient = option("useGradient")) != null) && PreambleParser.isTruthy(useGradient!);
		MermaidValue? strokeWidth = null;
		MermaidValue neoWidth = (((strokeWidth = option("strokeWidth")) != null) && (!(strokeWidth!.kind == 0))) ? strokeWidth! : MermaidValue.fromNumber(1.0);
		rules.add(StateStyles.rule(<String?>["[data-look=\"neo\"].statediagram-cluster rect"], <CssDeclaration?>[theme("fill", "mainBkg"), gradient ? CssDeclaration.withReference("stroke", "", "-gradient", "", false) : either("stroke", "stateBorder", "nodeBorder"), CssDeclaration.fromThemeStringMermaidValueString("stroke-width", neoWidth, "")], 0, 3));
		rules.add(StateStyles.rule(<String?>["[data-look=\"neo\"].statediagram-cluster rect.outer"], <CssDeclaration?>[MermaidStylesheet.shadow(option("dropShadow"))], 0, 1));
		return rules;
	}

	static StateCorners corners(MermaidConfig config, String look) {
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		double Radius = 5.0;
		double cluster = 5.0;
		Float64List radius = Float64List(1);
		MermaidValue? variables = null;
		MermaidValue? value = null;
		int t15632_p = 0;
		if ((((look == "neo") && (((variables = config.themeVariables) != null) && (variables!.kind == 5))) && (((value = variables!.getItem("radius")) != null) && (((t15632_p = value!.kind) == 2) || (t15632_p == 3)))) && (doubleTryParse(PreambleParser.toJsString(value!), 32, radius))) {
			cluster = radius[0];
		}
		return StateCorners.ofDoubleDouble(5.0, cluster);
	}

	static List<StyleClass> classes(StateData data) {
		if (data == null) {
			throw ArgumentError("ArgumentNullException: data");
		}
		List<StyleClass> classes = <StyleClass>[];
		for (int i = 0; i < data.classCount; i++) {
			StateStyleClass c = data.classAt(i);
			classes.add(StyleClass(c.id, c.styles, c.textStyles));
		}
		return classes;
	}

	static void addColorSlots(List<CssRule> rules, MermaidConfig config, MermaidValue? borders, MermaidValue? backgrounds) {
		if ((!FlowchartStyles.isColorTheme(config)) || (!((borders != null) && (borders!.kind == 4)))) {
			return;
		}
		String? name = null;
		String look = ((((name = config.look) != null) && (name!.length > 0)) && StateStyles.isLookName(name!)) ? name! : "classic";
		MermaidValue? list = null;
		List<MermaidValue>? fills = ((((list = backgrounds) != null) && (list!.kind == 4)) && (list!.items.length > 0)) ? list!.items : null;
		List<MermaidValue> palette = borders!.items;
		for (int i = 0; i < palette.length; i++) {
			String border = PreambleParser.toJsString(palette[i]);
			CssDeclaration? stroke() => CssDeclaration.fromThemeStringStringBool("stroke", border, false);
			String? fill = (fills == null) ? null : PreambleParser.toJsString(fills![i.remainder(fills!.length)]);
			CssDeclaration? fillFn() => (fill == null) ? null : CssDeclaration.fromThemeStringStringBool("fill", fill!, false);
			String slot = "[data-look=\"${look}\"][data-color-id=\"color-${i}\"]";
			rules.add(StateStyles.rule(<String?>["${slot}.statediagram-cluster rect.outer"], <CssDeclaration?>[stroke(), fillFn()], 0, 2));
			rules.add(StateStyles.rule(<String?>["${slot}.statediagram-cluster rect.inner"], <CssDeclaration?>[stroke()], 0, 1));
			rules.add(StateStyles.rule(<String?>["${slot}.statediagram-cluster rect.divider"], <CssDeclaration?>[stroke(), fillFn()], 0, 2));
			rules.add(StateStyles.rule(<String?>["${slot}.statediagram-cluster .outer path[stroke=\"none\"]"], <CssDeclaration?>[fillFn()], 0, 1));
			rules.add(StateStyles.rule(<String?>["${slot}.statediagram-cluster .outer path[fill=\"none\"]"], <CssDeclaration?>[stroke()], 0, 1));
			rules.add(StateStyles.rule(<String?>["${slot}.statediagram-cluster .divider path[stroke=\"none\"]"], <CssDeclaration?>[fillFn()], 0, 1));
			rules.add(StateStyles.rule(<String?>["${slot}.statediagram-cluster .divider path[fill=\"none\"]"], <CssDeclaration?>[stroke()], 0, 1));
		}
	}

	static bool isLookName(String name) {
		String t15637_l = name;
		int t15638_n = t15637_l.length;
		for (int t15639_i = 0; t15639_i < t15638_n; t15639_i++) {
			int c = t15637_l.codeUnitAt(t15639_i);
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
