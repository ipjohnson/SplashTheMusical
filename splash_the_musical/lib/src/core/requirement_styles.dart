// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class RequirementStyles {

	static List<CssRule> rules(MermaidConfig config, bool htmlEdgeLabels) {
		CssDeclaration? fixed_(String property, String value) => CssDeclaration.fromThemeStringStringBool(property, value, false);
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		MermaidValue? options = config.themeVariables;
		MermaidValue? option(String name) => ((options != null) && (options!.kind == 5)) ? options!.getItem(name) : null;
		MermaidValue? or(String first, String second) {
			MermaidValue? value = null;
			return ((((value = option(first)) != null) && (!(value!.kind == 0))) && ((value!.kind != 3) || (value!.string.length > 0))) ? value! : option(second);
		}
		CssDeclaration? theme(String property, String name) => CssDeclaration.fromThemeStringMermaidValueString(property, option(name), "");
		CssDeclaration? either(String property, String first, String second) => CssDeclaration.fromThemeStringMermaidValueString(property, or(first, second), "");
		CssDeclaration? Function(String) text = (String property) => either(property, "nodeTextColor", "textColor");
		List<CssRule> rules = <CssRule>[];
		ErStyles.addColorSlots(rules, config, option("borderColorArray"), option("bkgColorArray"));
		rules.add(RequirementStyles.rule(<String?>["marker"], <CssDeclaration?>[theme("fill", "relationColor"), theme("stroke", "relationColor")], 0, 2));
		rules.add(RequirementStyles.rule(<String?>["marker.cross"], <CssDeclaration?>[theme("stroke", "lineColor")], 0, 1));
		rules.add(RequirementStyles.rule(<String?>["svg"], <CssDeclaration?>[theme("font-family", "fontFamily"), theme("font-size", "fontSize")], 0, 2));
		rules.add(RequirementStyles.rule(<String?>[".reqBox"], <CssDeclaration?>[theme("fill", "requirementBackground"), fixed_("fill-opacity", "1.0"), theme("stroke", "requirementBorderColor"), theme("stroke-width", "requirementBorderSize")], 0, 4));
		rules.add(RequirementStyles.rule(<String?>[".reqTitle", ".reqLabel"], <CssDeclaration?>[theme("fill", "requirementTextColor")], 0, 1));
		rules.add(RequirementStyles.rule(<String?>[".reqLabelBox"], <CssDeclaration?>[theme("fill", "relationLabelBackground"), fixed_("fill-opacity", "1.0")], 0, 2));
		rules.add(RequirementStyles.rule(<String?>[".req-title-line"], <CssDeclaration?>[theme("stroke", "requirementBorderColor"), theme("stroke-width", "requirementBorderSize")], 0, 2));
		rules.add(RequirementStyles.rule(<String?>[".relationshipLine"], <CssDeclaration?>[theme("stroke", "relationColor"), (config.look == "neo") ? theme("stroke-width", "strokeWidth") : fixed_("stroke-width", "1px")], 0, 2));
		rules.add(RequirementStyles.rule(<String?>[".relationshipLabel"], <CssDeclaration?>[theme("fill", "relationLabelColor")], 0, 1));
		rules.add(RequirementStyles.rule(<String?>[".edgeLabel"], <CssDeclaration?>[theme("background-color", "edgeLabelBackground")], 0, 1));
		if (!htmlEdgeLabels) {
			rules.add(RequirementStyles.rule(<String?>[".edgeLabel .label rect"], <CssDeclaration?>[theme("fill", "edgeLabelBackground")], 0, 1));
			rules.add(RequirementStyles.rule(<String?>[".edgeLabel .label text"], <CssDeclaration?>[theme("fill", "relationLabelColor")], 0, 1));
		}
		rules.add(RequirementStyles.rule(<String?>[".divider"], <CssDeclaration?>[theme("stroke", "nodeBorder"), fixed_("stroke-width", "1")], 0, 2));
		rules.add(RequirementStyles.rule(<String?>[".label"], <CssDeclaration?>[theme("font-family", "fontFamily"), text("color")], 0, 2));
		rules.add(RequirementStyles.rule(<String?>[".label text", "span"], <CssDeclaration?>[text("fill"), text("color")], 0, 2));
		MermaidValue? background = null;
		rules.add(RequirementStyles.rule(<String?>[".labelBkg"], <CssDeclaration?>[CssDeclaration.fromThemeStringMermaidValueString("background-color", (((background = option("requirementEdgeLabelBackground")) != null) && (!(background!.kind == 0))) ? background! : option("edgeLabelBackground"), "")], 0, 1));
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
