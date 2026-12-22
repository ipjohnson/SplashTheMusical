// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class BlockStyles {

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
		MermaidValue? textColor = or("nodeTextColor", "textColor");
		List<CssRule> rules = <CssRule>[];
		BlockStyles.addColorSlots(rules, config, option("borderColorArray"), option("bkgColorArray"));
		rules.add(BlockStyles.rule(<String?>[".label"], <CssDeclaration?>[theme("font-family", "fontFamily"), CssDeclaration.fromThemeStringMermaidValueString("color", textColor, "")], 0, 2));
		rules.add(BlockStyles.rule(<String?>[".cluster-label text"], <CssDeclaration?>[theme("fill", "titleColor")], 0, 1));
		rules.add(BlockStyles.rule(<String?>[".cluster-label span"], <CssDeclaration?>[theme("color", "titleColor")], 0, 1));
		rules.add(BlockStyles.rule(<String?>[".label text", "span"], <CssDeclaration?>[CssDeclaration.fromThemeStringMermaidValueString("fill", textColor, ""), CssDeclaration.fromThemeStringMermaidValueString("color", textColor, "")], 0, 2));
		MermaidValue? width = null;
		rules.add(BlockStyles.rule(<String?>[".node rect", ".node circle", ".node ellipse", ".node polygon", ".node path"], <CssDeclaration?>[theme("fill", "mainBkg"), theme("stroke", "nodeBorder"), CssDeclaration.fromThemeStringMermaidValueString("stroke-width", (((width = option("strokeWidth")) != null) && (!(width!.kind == 0))) ? width! : MermaidValue.fromNumber(1.0), "px")], 0, 3));
		rules.add(BlockStyles.rule(<String?>[".flowchart-label text"], <CssDeclaration?>[fixed_("text-anchor", "middle")], 0, 1));
		rules.add(BlockStyles.rule(<String?>[".node .label"], <CssDeclaration?>[fixed_("text-align", "center")], 0, 1));
		rules.add(BlockStyles.rule(<String?>[".node.clickable"], <CssDeclaration?>[fixed_("cursor", "pointer")], 0, 1));
		rules.add(BlockStyles.rule(<String?>[".arrowheadPath"], <CssDeclaration?>[theme("fill", "arrowheadColor")], 0, 1));
		rules.add(BlockStyles.rule(<String?>[".edgePaths .path"], <CssDeclaration?>[theme("stroke", "lineColor"), fixed_("stroke-width", "2.0px")], 0, 2));
		rules.add(BlockStyles.rule(<String?>[".flowchart-link"], <CssDeclaration?>[theme("stroke", "lineColor"), fixed_("fill", "none")], 0, 2));
		rules.add(BlockStyles.rule(<String?>[".edgeLabel"], <CssDeclaration?>[theme("background-color", "edgeLabelBackground"), fixed_("text-align", "center")], 0, 2));
		rules.add(BlockStyles.rule(<String?>[".edgeLabel p"], <CssDeclaration?>[fixed_("margin", "0"), fixed_("padding", "0"), fixed_("display", "inline")], 0, 3));
		rules.add(BlockStyles.rule(<String?>[".edgeLabel rect"], <CssDeclaration?>[fixed_("opacity", "0.5"), theme("background-color", "edgeLabelBackground"), theme("fill", "edgeLabelBackground")], 0, 3));
		rules.add(BlockStyles.rule(<String?>[".labelBkg"], <CssDeclaration?>[theme("background-color", "edgeLabelBackground")], 0, 1));
		rules.add(BlockStyles.rule(<String?>[".node .cluster"], <CssDeclaration?>[BlockStyles.fade("fill", text("clusterBkg"), 0.5), BlockStyles.fade("stroke", text("clusterBorder"), 0.2), fixed_("stroke-width", "1px")], 0, 3));
		rules.add(BlockStyles.rule(<String?>[".cluster text"], <CssDeclaration?>[theme("fill", "titleColor")], 0, 1));
		rules.add(BlockStyles.rule(<String?>[".cluster span"], <CssDeclaration?>[theme("color", "titleColor")], 0, 1));
		rules.add(BlockStyles.rule(<String?>["div.mermaidTooltip"], <CssDeclaration?>[fixed_("position", "absolute"), fixed_("text-align", "center"), fixed_("max-width", "200px"), fixed_("padding", "2px"), theme("font-family", "fontFamily"), fixed_("font-size", "12px"), theme("background", "tertiaryColor"), CssDeclaration.fromThemeStringStringBool("border", "1px solid ${text("border2")}", false), fixed_("border-radius", "2px"), fixed_("pointer-events", "none"), fixed_("z-index", "100")], 0, 11));
		rules.add(BlockStyles.rule(<String?>[".flowchartTitleText"], <CssDeclaration?>[fixed_("text-anchor", "middle"), fixed_("font-size", "18px"), theme("fill", "textColor")], 0, 3));
		rules.add(BlockStyles.rule(<String?>[".label-icon"], <CssDeclaration?>[fixed_("display", "inline-block"), fixed_("height", "1em"), fixed_("overflow", "visible"), fixed_("vertical-align", "-0.125em")], 0, 4));
		rules.add(BlockStyles.rule(<String?>[".node .label-icon path"], <CssDeclaration?>[fixed_("fill", "currentColor"), fixed_("stroke", "revert"), fixed_("stroke-width", "revert")], 0, 3));
		return rules;
	}

	static List<StyleClass> classes(BlockDb db) {
		if (db == null) {
			throw ArgumentError("ArgumentNullException: db");
		}
		List<StyleClass> classes = <StyleClass>[];
		for (final BlockDbClass c in db.classes.values) {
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
		String look = ((((name = config.look) != null) && (name!.length > 0)) && BlockStyles.isLookName(name!)) ? name! : "classic";
		MermaidValue? list = null;
		List<MermaidValue>? fills = ((((list = backgrounds) != null) && (list!.kind == 4)) && (list!.items.length > 0)) ? list!.items : null;
		List<MermaidValue> palette = borders!.items;
		for (int i = 0; i < palette.length; i++) {
			String border = PreambleParser.toJsString(palette[i]);
			String? fill = (fills == null) ? null : PreambleParser.toJsString(fills![i.remainder(fills!.length)]);
			String slot = "[data-look=\"${look}\"][data-color-id=\"color-${i}\"].node rect.composite";
			rules.add(BlockStyles.rule(<String?>[slot], <CssDeclaration?>[CssDeclaration.fromThemeStringStringBool("stroke", border, false), (fill == null) ? null : CssDeclaration.fromThemeStringStringBool("fill", fill!, false)], 0, 2));
		}
	}

	static CssDeclaration? fade(String property, String color, double alpha) {
		try {
			return CssDeclaration.fromThemeStringStringBool(property, Khroma.fade(color, alpha), false);
		} catch (t7463_e) {
			if (t7463_e is MermaidFormatException) {
				return null;
			} else {
				rethrow;
			}
		}
	}

	static bool isLookName(String name) {
		String t7464_l = name;
		int t7465_n = t7464_l.length;
		for (int t7466_i = 0; t7466_i < t7465_n; t7466_i++) {
			int c = t7464_l.codeUnitAt(t7466_i);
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
