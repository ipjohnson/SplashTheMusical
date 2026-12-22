// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class ErStyles {
	static final List<String?> ColorThemes = ErStyles.buildColorThemes();

	static List<String?> buildColorThemes() {
		return <String?>["redux-color", "redux-dark-color"];
	}

	static String edgeLabelBackgroundName(MermaidConfig config) {
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		MermaidValue? options = null;
		MermaidValue? background = null;
		return ((((ArrayIndexOf.indexOfStringArrayString(ErStyles.ColorThemes, config.theme) >= 0) && (((options = config.themeVariables) != null) && (options!.kind == 5))) && ((background = options!.getItem("erEdgeLabelBackground")) != null)) && PreambleParser.isTruthy(background!)) ? "erEdgeLabelBackground" : "edgeLabelBackground";
	}

	static String? htmlLabelBackground(MermaidConfig config) {
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		MermaidValue? mapping = null;
		MermaidValue? options = (((mapping = config.themeVariables) != null) && (mapping!.kind == 5)) ? mapping! : null;
		String? option(String name) {
			MermaidValue? value = null;
			return (((value = (options == null) ? null : options!.getItem(name)) != null) && (value!.kind == 3)) ? value!.string : null;
		}
		if (ErStyles.edgeLabelBackgroundName(config) == "erEdgeLabelBackground") {
			return option("erEdgeLabelBackground");
		}
		try {
			String? tertiary = null;
			return ((tertiary = option("tertiaryColor")) != null) ? Khroma.fade(tertiary!, 0.5) : null;
		} catch (t9069_e) {
			if (t9069_e is MermaidFormatException) {
				return null;
			} else {
				rethrow;
			}
		}
	}

	static List<CssRule> rules(MermaidConfig config) {
		CssDeclaration? fixed_(String property, String value, bool important) => CssDeclaration.fromThemeStringStringBool(property, value, important);
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		MermaidValue? options = config.themeVariables;
		MermaidValue? option(String name) => ((options != null) && (options!.kind == 5)) ? options!.getItem(name) : null;
		MermaidValue? or(String first, String second) {
			MermaidValue? value = null;
			return (((value = option(first)) != null) && (!(value!.kind == 0))) ? value! : option(second);
		}
		CssDeclaration? theme(String property, String name) => CssDeclaration.fromThemeStringMermaidValueString(property, option(name), "");
		CssDeclaration? either(String property, String first, String second) => CssDeclaration.fromThemeStringMermaidValueString(property, or(first, second), "");
		CssDeclaration? edgeBackground(String property) => theme(property, ErStyles.edgeLabelBackgroundName(config));
		bool neo = config.look == "neo";
		CssDeclaration? width() => neo ? CssDeclaration.fromThemeStringMermaidValueString("stroke-width", option("strokeWidth"), "") : fixed_("stroke-width", "1px", false);
		bool colorTheme = ErStyles.edgeLabelBackgroundName(config) == "erEdgeLabelBackground";
		List<CssRule> rules = <CssRule>[];
		ErStyles.addColorSlots(rules, config, option("borderColorArray"), option("bkgColorArray"));
		rules.add(ErStyles.rule(<String?>[".entityBox"], <CssDeclaration?>[theme("fill", "mainBkg"), theme("stroke", "nodeBorder")], 0, 2));
		rules.add(ErStyles.rule(<String?>[".relationshipLabelBox"], <CssDeclaration?>[theme("fill", "tertiaryColor"), fixed_("opacity", "0.7", false), theme("background-color", "tertiaryColor")], 0, 3));
		rules.add(ErStyles.rule(<String?>[".relationshipLabelBox rect"], <CssDeclaration?>[fixed_("opacity", "0.5", false)], 0, 1));
		if (colorTheme) {
			rules.add(ErStyles.rule(<String?>[".labelBkg"], <CssDeclaration?>[theme("background-color", "erEdgeLabelBackground")], 0, 1));
		}
		rules.add(ErStyles.rule(<String?>[".edgeLabel"], <CssDeclaration?>[edgeBackground("background-color")], 0, 1));
		rules.add(ErStyles.rule(<String?>[".edgeLabel .label rect"], <CssDeclaration?>[edgeBackground("fill")], 0, 1));
		rules.add(ErStyles.rule(<String?>[".edgeLabel .label text"], <CssDeclaration?>[theme("fill", "textColor")], 0, 1));
		rules.add(ErStyles.rule(<String?>[".edgeLabel .label"], <CssDeclaration?>[theme("fill", "nodeBorder"), fixed_("font-size", "14px", false)], 0, 2));
		rules.add(ErStyles.rule(<String?>[".label"], <CssDeclaration?>[theme("font-family", "fontFamily"), either("color", "nodeTextColor", "textColor")], 0, 2));
		rules.add(ErStyles.rule(<String?>[".edge-pattern-dashed"], <CssDeclaration?>[fixed_("stroke-dasharray", "8,8", false)], 0, 1));
		rules.add(ErStyles.rule(<String?>[".node rect", ".node circle", ".node ellipse", ".node polygon"], <CssDeclaration?>[theme("fill", "mainBkg"), theme("stroke", "nodeBorder"), width()], 0, 3));
		rules.add(ErStyles.rule(<String?>[".relationshipLine"], <CssDeclaration?>[theme("stroke", "lineColor"), width(), fixed_("fill", "none", false)], 0, 3));
		MermaidValue? line = null;
		rules.add(ErStyles.rule(<String?>[".marker"], <CssDeclaration?>[fixed_("fill", "none", true), CssDeclaration.fromThemeStringStringBool("stroke", (((line = option("lineColor")) != null) && (line!.kind == 3)) ? line!.string : "", true), fixed_("stroke-width", "1", false)], 0, 3));
		rules.add(ErStyles.rule(<String?>[".cluster rect"], <CssDeclaration?>[either("fill", "clusterBkg", "mainBkg"), either("stroke", "clusterBorder", "nodeBorder"), fixed_("stroke-width", "1px", false)], 0, 3));
		rules.add(ErStyles.rule(<String?>[".cluster text"], <CssDeclaration?>[either("fill", "titleColor", "textColor")], 0, 1));
		rules.add(ErStyles.rule(<String?>[".cluster-label text"], <CssDeclaration?>[either("fill", "titleColor", "textColor")], 0, 1));
		return rules;
	}

	static void addColorSlots(List<CssRule> rules, MermaidConfig config, MermaidValue? borders, MermaidValue? backgrounds) {
		if ((!FlowchartStyles.isColorTheme(config)) || (!((borders != null) && (borders!.kind == 4)))) {
			return;
		}
		String? name = null;
		String look = ((((name = config.look) != null) && (name!.length > 0)) && ErStyles.isLookName(name!)) ? name! : "classic";
		MermaidValue? list = null;
		List<MermaidValue>? fills = ((((list = backgrounds) != null) && (list!.kind == 4)) && (list!.items.length > 0)) ? list!.items : null;
		List<MermaidValue> palette = borders!.items;
		for (int i = 0; i < palette.length; i++) {
			String border = PreambleParser.toJsString(palette[i]);
			String? fill = (fills == null) ? null : PreambleParser.toJsString(fills![i.remainder(fills!.length)]);
			String slot = "[data-look=\"${look}\"][data-color-id=\"color-${i}\"].node";
			rules.add(ErStyles.rule(<String?>["${slot} path"], <CssDeclaration?>[CssDeclaration.fromThemeStringStringBool("stroke", border, false), (fill == null) ? null : CssDeclaration.fromThemeStringStringBool("fill", fill!, false)], 0, 2));
			rules.add(ErStyles.rule(<String?>["${slot} rect"], <CssDeclaration?>[CssDeclaration.fromThemeStringStringBool("stroke", border, false), (fill == null) ? null : CssDeclaration.fromThemeStringStringBool("fill", fill!, false)], 0, 2));
		}
	}

	static bool isLookName(String name) {
		String t9080_l = name;
		int t9081_n = t9080_l.length;
		for (int t9082_i = 0; t9082_i < t9081_n; t9082_i++) {
			int c = t9080_l.codeUnitAt(t9082_i);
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
