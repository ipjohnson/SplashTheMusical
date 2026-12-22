// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class JourneyStyles {

	static List<CssRule> rules(MermaidConfig config) {
		CssDeclaration? fixed_(String property, String value) => CssDeclaration.fromThemeStringStringBool(property, value, false);
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		MermaidValue? options = config.themeVariables;
		MermaidValue? option(String name) => ((options != null) && (options!.kind == 5)) ? options!.getItem(name) : null;
		bool truthy(String name) {
			MermaidValue? value = null;
			return ((value = option(name)) != null) && PreambleParser.isTruthy(value!);
		}
		String text(String name) {
			MermaidValue? value = null;
			return ((value = option(name)) != null) ? PreambleParser.toJsString(value!) : "undefined";
		}
		CssDeclaration? theme(String property, String name) => CssDeclaration.fromThemeStringMermaidValueString(property, option(name), "");
		List<CssRule> rules = <CssRule>[JourneyStyles.rule(<String?>[".label"], <CssDeclaration?>[theme("font-family", "fontFamily"), theme("color", "textColor")], 0, 2), JourneyStyles.rule(<String?>[".mouth"], <CssDeclaration?>[fixed_("stroke", "#666")], 0, 1), JourneyStyles.rule(<String?>["line"], <CssDeclaration?>[theme("stroke", "textColor")], 0, 1), JourneyStyles.rule(<String?>[".legend"], <CssDeclaration?>[theme("fill", "textColor"), theme("font-family", "fontFamily")], 0, 2), JourneyStyles.rule(<String?>[".label text"], <CssDeclaration?>[fixed_("fill", "#333")], 0, 1), JourneyStyles.rule(<String?>[".label"], <CssDeclaration?>[theme("color", "textColor")], 0, 1), JourneyStyles.rule(<String?>[".face"], <CssDeclaration?>[truthy("faceColor") ? theme("fill", "faceColor") : fixed_("fill", "#FFF8DC"), fixed_("stroke", "#999")], 0, 2), JourneyStyles.rule(<String?>[".node rect", ".node circle", ".node ellipse", ".node polygon", ".node path"], <CssDeclaration?>[theme("fill", "mainBkg"), theme("stroke", "nodeBorder"), fixed_("stroke-width", "1px")], 0, 3), JourneyStyles.rule(<String?>[".node .label"], <CssDeclaration?>[fixed_("text-align", "center")], 0, 1), JourneyStyles.rule(<String?>[".node.clickable"], <CssDeclaration?>[fixed_("cursor", "pointer")], 0, 1), JourneyStyles.rule(<String?>[".arrowheadPath"], <CssDeclaration?>[theme("fill", "arrowheadColor")], 0, 1), JourneyStyles.rule(<String?>[".edgePaths .path"], <CssDeclaration?>[theme("stroke", "lineColor"), fixed_("stroke-width", "1.5px")], 0, 2), JourneyStyles.rule(<String?>[".flowchart-link"], <CssDeclaration?>[theme("stroke", "lineColor"), fixed_("fill", "none")], 0, 2), JourneyStyles.rule(<String?>[".edgeLabel"], <CssDeclaration?>[theme("background-color", "edgeLabelBackground"), fixed_("text-align", "center")], 0, 2), JourneyStyles.rule(<String?>[".edgeLabel rect"], <CssDeclaration?>[fixed_("opacity", "0.5")], 0, 1), JourneyStyles.rule(<String?>[".cluster text"], <CssDeclaration?>[theme("fill", "titleColor")], 0, 1), JourneyStyles.rule(<String?>["div.mermaidTooltip"], <CssDeclaration?>[fixed_("position", "absolute"), fixed_("text-align", "center"), fixed_("max-width", "200px"), fixed_("padding", "2px"), theme("font-family", "fontFamily"), fixed_("font-size", "12px"), theme("background", "tertiaryColor"), CssDeclaration.fromThemeStringStringBool("border", "1px solid ${text("border2")}", false), fixed_("border-radius", "2px"), fixed_("pointer-events", "none"), fixed_("z-index", "100")], 0, 11)];
		bool fills = truthy("fillType0");
		for (int i = 0; i < 8; i++) {
			rules.add(JourneyStyles.rule(<String?>[".task-type-${i}", ".section-type-${i}"], <CssDeclaration?>[fills ? theme("fill", "fillType${i}") : null], 0, 1));
		}
		for (int i = 0; i < 6; i++) {
			rules.add(JourneyStyles.rule(<String?>[".actor-${i}"], <CssDeclaration?>[truthy("actor${i}") ? theme("fill", "actor${i}") : null], 0, 1));
		}
		rules.add(JourneyStyles.rule(<String?>[".label-icon"], <CssDeclaration?>[fixed_("display", "inline-block"), fixed_("height", "1em"), fixed_("overflow", "visible"), fixed_("vertical-align", "-0.125em")], 0, 4));
		rules.add(JourneyStyles.rule(<String?>[".node .label-icon path"], <CssDeclaration?>[fixed_("fill", "currentColor"), fixed_("stroke", "revert"), fixed_("stroke-width", "revert")], 0, 3));
		return rules;
	}

	static CssStyleRule rule(List<String?> selectors, List<CssDeclaration?> declarations_a, int declarations_o, int declarations_n) {
		List<CssSelector?> parsed = List<CssSelector?>.filled(selectors.length, null);
		for (int i = 0; i < selectors.length; i++) {
			parsed[i] = CssSelector.parse(selectors[i]!);
		}
		return CssStyleRule.ofIReadOnlyListCssDeclarationSpan(parsed.cast<CssSelector>(), declarations_a, declarations_o, declarations_n);
	}
}
