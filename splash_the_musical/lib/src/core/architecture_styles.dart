// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class ArchitectureStyles {

	static List<CssRule> rules(MermaidConfig config) {
		CssDeclaration? fixed_(String property, String value) => CssDeclaration.fromThemeStringStringBool(property, value, false);
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		MermaidValue? options = config.themeVariables;
		MermaidValue? option(String name) => ((options != null) && (options!.kind == 5)) ? options!.getItem(name) : null;
		CssDeclaration? theme(String property, String name) => CssDeclaration.fromThemeStringMermaidValueString(property, option(name), "");
		return <CssRule>[ArchitectureStyles.rule(".edge", <CssDeclaration?>[theme("stroke-width", "archEdgeWidth"), theme("stroke", "archEdgeColor"), fixed_("fill", "none")], 0, 3), ArchitectureStyles.rule(".arrow", <CssDeclaration?>[theme("fill", "archEdgeArrowColor")], 0, 1), ArchitectureStyles.rule(".node-bkg", <CssDeclaration?>[fixed_("fill", "none"), theme("stroke", "archGroupBorderColor"), theme("stroke-width", "archGroupBorderWidth"), fixed_("stroke-dasharray", "8")], 0, 4), ArchitectureStyles.rule(".node-icon-text", <CssDeclaration?>[fixed_("fill", "#fff")], 0, 1)];
	}

	static CssStyleRule rule(String selector, List<CssDeclaration?> declarations_a, int declarations_o, int declarations_n) {
		return CssStyleRule.ofCssSelectorCssDeclarationSpan(CssSelector.parse(selector), declarations_a, declarations_o, declarations_n);
	}
}
