// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class ClassStyles {
	static final List<String?> Markers = ClassStyles.buildMarkers();

	static List<String?> buildMarkers() {
		return <String?>["composition", "dependency", "extension", "aggregation", "lollipop"];
	}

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
		String text(String name) {
			MermaidValue? value = null;
			return ((value = option(name)) != null) ? PreambleParser.toJsString(value!) : "undefined";
		}
		CssDeclaration? theme(String property, String name) => CssDeclaration.fromThemeStringMermaidValueString(property, option(name), "");
		CssDeclaration? important(String property, String name) => CssDeclaration.fromThemeStringStringBool(property, text(name), true);
		List<CssRule> rules = <CssRule>[];
		ClassStyles.addColorSlots(rules, config, option("borderColorArray"), option("bkgColorArray"));
		rules.add(ClassStyles.rule(<String?>["g.classGroup text"], <CssDeclaration?>[CssDeclaration.fromThemeStringMermaidValueString("fill", or("nodeBorder", "classText"), ""), fixed_("stroke", "none"), theme("font-family", "fontFamily"), fixed_("font-size", "10px")], 0, 4));
		rules.add(ClassStyles.rule(<String?>["g.classGroup text .title"], <CssDeclaration?>[fixed_("font-weight", "bolder")], 0, 1));
		rules.add(ClassStyles.rule(<String?>[".cluster-label text"], <CssDeclaration?>[theme("fill", "titleColor")], 0, 1));
		rules.add(ClassStyles.rule(<String?>[".cluster-label span"], <CssDeclaration?>[theme("color", "titleColor")], 0, 1));
		rules.add(ClassStyles.rule(<String?>[".cluster-label span p"], <CssDeclaration?>[fixed_("background-color", "transparent")], 0, 1));
		rules.add(ClassStyles.rule(<String?>[".cluster rect"], <CssDeclaration?>[theme("fill", "clusterBkg"), theme("stroke", "clusterBorder"), fixed_("stroke-width", "1px")], 0, 3));
		rules.add(ClassStyles.rule(<String?>[".cluster text"], <CssDeclaration?>[theme("fill", "titleColor")], 0, 1));
		rules.add(ClassStyles.rule(<String?>[".cluster span"], <CssDeclaration?>[theme("color", "titleColor")], 0, 1));
		rules.add(ClassStyles.rule(<String?>[".nodeLabel", ".edgeLabel"], <CssDeclaration?>[theme("color", "classText")], 0, 1));
		rules.add(ClassStyles.rule(<String?>[".noteLabel .nodeLabel", ".noteLabel .edgeLabel"], <CssDeclaration?>[theme("color", "noteTextColor")], 0, 1));
		rules.add(ClassStyles.rule(<String?>[".edgeLabel .label rect"], <CssDeclaration?>[theme("fill", "mainBkg")], 0, 1));
		rules.add(ClassStyles.rule(<String?>[".label text"], <CssDeclaration?>[theme("fill", "classText")], 0, 1));
		rules.add(ClassStyles.rule(<String?>[".labelBkg"], <CssDeclaration?>[theme("background", "mainBkg")], 0, 1));
		rules.add(ClassStyles.rule(<String?>[".edgeLabel .label span"], <CssDeclaration?>[theme("background", "mainBkg")], 0, 1));
		rules.add(ClassStyles.rule(<String?>[".classTitle"], <CssDeclaration?>[fixed_("font-weight", "bolder")], 0, 1));
		rules.add(ClassStyles.rule(<String?>[".node rect", ".node circle", ".node ellipse", ".node polygon", ".node path"], <CssDeclaration?>[theme("fill", "mainBkg"), theme("stroke", "nodeBorder"), theme("stroke-width", "strokeWidth")], 0, 3));
		rules.add(ClassStyles.rule(<String?>[".divider"], <CssDeclaration?>[theme("stroke", "nodeBorder"), fixed_("stroke-width", "1")], 0, 2));
		rules.add(ClassStyles.rule(<String?>["g.clickable"], <CssDeclaration?>[fixed_("cursor", "pointer")], 0, 1));
		rules.add(ClassStyles.rule(<String?>["g.classGroup rect"], <CssDeclaration?>[theme("fill", "mainBkg"), theme("stroke", "nodeBorder")], 0, 2));
		rules.add(ClassStyles.rule(<String?>["g.classGroup line"], <CssDeclaration?>[theme("stroke", "nodeBorder"), fixed_("stroke-width", "1")], 0, 2));
		rules.add(ClassStyles.rule(<String?>[".classLabel .box"], <CssDeclaration?>[fixed_("stroke", "none"), fixed_("stroke-width", "0"), theme("fill", "mainBkg"), fixed_("opacity", "0.5")], 0, 4));
		rules.add(ClassStyles.rule(<String?>[".classLabel .label"], <CssDeclaration?>[theme("fill", "nodeBorder"), fixed_("font-size", "10px")], 0, 2));
		rules.add(ClassStyles.rule(<String?>[".relation"], <CssDeclaration?>[theme("stroke", "lineColor"), theme("stroke-width", "strokeWidth"), fixed_("fill", "none")], 0, 3));
		rules.add(ClassStyles.rule(<String?>[".dashed-line"], <CssDeclaration?>[fixed_("stroke-dasharray", "3")], 0, 1));
		rules.add(ClassStyles.rule(<String?>[".dotted-line"], <CssDeclaration?>[fixed_("stroke-dasharray", "1 2")], 0, 1));
		List<String?> t8269_a = ClassStyles.Markers;
		int t8270_o = 0;
		int t8271_n = ClassStyles.Markers.length;
		for (int t8272_i = 0; t8272_i < t8271_n; t8272_i++) {
			String marker = t8269_a[t8270_o + t8272_i]!;
			{
				CssDeclaration? fill = ((marker == "composition") || (marker == "dependency")) ? important("fill", "lineColor") : ((marker == "lollipop") ? important("fill", "mainBkg") : CssDeclaration.fromThemeStringStringBool("fill", "transparent", true));
				List<String?> t8273_a = <String?>["Start", "End"];
				int t8274_o = 0;
				int t8275_n = 2;
				for (int t8276_i = 0; t8276_i < t8275_n; t8276_i++) {
					String end = t8273_a[t8274_o + t8276_i]!;
					{
						String id = "#\u0001_classDiagram-${marker}${end}";
						rules.add(ClassStyles.rule(<String?>[id, ".${marker}"], <CssDeclaration?>[fill, important("stroke", "lineColor"), fixed_("stroke-width", "1")], 0, 3));
					}
				}
			}
		}
		rules.add(ClassStyles.rule(<String?>[".edgeTerminals"], <CssDeclaration?>[fixed_("font-size", "11px"), fixed_("line-height", "initial")], 0, 2));
		rules.add(ClassStyles.rule(<String?>[".classTitleText"], <CssDeclaration?>[fixed_("text-anchor", "middle"), fixed_("font-size", "18px"), theme("fill", "textColor")], 0, 3));
		rules.add(ClassStyles.rule(<String?>[".edgeLabel[data-look=\"neo\"]"], <CssDeclaration?>[theme("background-color", "edgeLabelBackground"), fixed_("text-align", "center")], 0, 2));
		rules.add(ClassStyles.rule(<String?>[".edgeLabel[data-look=\"neo\"] p"], <CssDeclaration?>[theme("background-color", "edgeLabelBackground")], 0, 1));
		rules.add(ClassStyles.rule(<String?>[".edgeLabel[data-look=\"neo\"] rect"], <CssDeclaration?>[fixed_("opacity", "0.5"), theme("background-color", "edgeLabelBackground"), theme("fill", "edgeLabelBackground")], 0, 3));
		rules.add(ClassStyles.rule(<String?>[".label-icon"], <CssDeclaration?>[fixed_("display", "inline-block"), fixed_("height", "1em"), fixed_("overflow", "visible"), fixed_("vertical-align", "-0.125em")], 0, 4));
		rules.add(ClassStyles.rule(<String?>[".node .label-icon path"], <CssDeclaration?>[fixed_("fill", "currentColor"), fixed_("stroke", "revert"), fixed_("stroke-width", "revert")], 0, 3));
		return rules;
	}

	static List<StyleClass> classes(ClassData data) {
		if (data == null) {
			throw ArgumentError("ArgumentNullException: data");
		}
		List<StyleClass> classes = <StyleClass>[];
		for (final ClassDataStyleClass c in data.styleClasses.values) {
			{
				classes.add(StyleClass(c.id, c.styles, c.textStyles));
			}
		}
		return classes;
	}

	static void addColorSlots(List<CssRule> rules, MermaidConfig config, MermaidValue? borders, MermaidValue? backgrounds) {
		if ((!FlowchartStyles.isColorTheme(config)) || (!((borders != null) && (borders!.kind == 4)))) {
			return;
		}
		String? name = null;
		String look = ((((name = config.look) != null) && (name!.length > 0)) && ClassStyles.isLookName(name!)) ? name! : "classic";
		MermaidValue? list = null;
		List<MermaidValue>? fills = ((((list = backgrounds) != null) && (list!.kind == 4)) && (list!.items.length > 0)) ? list!.items : null;
		List<MermaidValue> palette = borders!.items;
		for (int i = 0; i < FlowchartStyles.paletteLength(config); i++) {
			String border = PreambleParser.toJsString(palette[i.remainder(palette.length)]);
			String? fill = (fills == null) ? null : PreambleParser.toJsString(fills![i.remainder(fills!.length)]);
			String slot = "[data-look=\"${look}\"][data-color-id=\"color-${i}\"]";
			rules.add(ClassStyles.rule(<String?>["${slot}.node .outer-path path"], <CssDeclaration?>[CssDeclaration.fromThemeStringStringBool("stroke", border, false), (fill == null) ? null : CssDeclaration.fromThemeStringStringBool("fill", fill!, false)], 0, 2));
			rules.add(ClassStyles.rule(<String?>["${slot}.node .divider path"], <CssDeclaration?>[CssDeclaration.fromThemeStringStringBool("stroke", border, false)], 0, 1));
		}
	}

	static bool isLookName(String name) {
		String t8281_l = name;
		int t8282_n = t8281_l.length;
		for (int t8283_i = 0; t8283_i < t8282_n; t8283_i++) {
			int c = t8281_l.codeUnitAt(t8283_i);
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
