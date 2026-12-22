// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class VennStyles {

	static List<CssRule> rules(MermaidConfig config) {
		CssDeclaration? fixed_(String property, String value) => CssDeclaration.fromThemeStringStringBool(property, value, false);
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		MermaidValue? options = config.themeVariables;
		MermaidValue? option(String name) => ((options != null) && (options!.kind == 5)) ? options!.getItem(name) : null;
		CssDeclaration? theme(String property, String name) => CssDeclaration.fromThemeStringMermaidValueString(property, option(name), "");
		return <CssRule>[VennStyles.rule(".venn-title", <CssDeclaration?>[fixed_("font-size", "32px"), theme("fill", "vennTitleTextColor"), theme("font-family", "fontFamily")], 0, 3), VennStyles.rule(".venn-circle text", <CssDeclaration?>[fixed_("font-size", "48px"), theme("font-family", "fontFamily")], 0, 2), VennStyles.rule(".venn-intersection text", <CssDeclaration?>[fixed_("font-size", "48px"), theme("fill", "vennSetTextColor"), theme("font-family", "fontFamily")], 0, 3), VennStyles.rule(".venn-text-node", <CssDeclaration?>[theme("font-family", "fontFamily"), theme("fill", "vennSetTextColor")], 0, 2)];
	}

	static CssStyleRule rule(String selector, List<CssDeclaration?> declarations_a, int declarations_o, int declarations_n) {
		return CssStyleRule.ofCssSelectorCssDeclarationSpan(CssSelector.parse(selector), declarations_a, declarations_o, declarations_n);
	}
}
