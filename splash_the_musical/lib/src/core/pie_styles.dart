// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class PieStyles {

	static List<CssRule> rules(MermaidConfig config) {
		CssDeclaration? fixed_(String property, String value) => CssDeclaration.fromThemeStringStringBool(property, value, false);
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		MermaidValue? options = config.themeVariables;
		MermaidValue? option(String name) => ((options != null) && (options!.kind == 5)) ? options!.getItem(name) : null;
		CssDeclaration? theme(String property, String name) => CssDeclaration.fromThemeStringMermaidValueString(property, option(name), "");
		return <CssRule>[PieStyles.rule(".pieCircle", <CssDeclaration?>[theme("stroke", "pieStrokeColor"), theme("stroke-width", "pieStrokeWidth"), theme("opacity", "pieOpacity")], 0, 3), PieStyles.rule(".pieCircle.highlighted", <CssDeclaration?>[fixed_("opacity", "1")], 0, 1), PieStyles.rule(".pieOuterCircle", <CssDeclaration?>[theme("stroke", "pieOuterStrokeColor"), theme("stroke-width", "pieOuterStrokeWidth"), fixed_("fill", "none")], 0, 3), PieStyles.rule(".pieTitleText", <CssDeclaration?>[fixed_("text-anchor", "middle"), theme("font-size", "pieTitleTextSize"), theme("fill", "pieTitleTextColor"), theme("font-family", "fontFamily")], 0, 4), PieStyles.rule(".slice", <CssDeclaration?>[theme("font-family", "fontFamily"), theme("fill", "pieSectionTextColor"), theme("font-size", "pieSectionTextSize")], 0, 3), PieStyles.rule(".legend text", <CssDeclaration?>[theme("fill", "pieLegendTextColor"), theme("font-family", "fontFamily"), theme("font-size", "pieLegendTextSize")], 0, 3)];
	}

	static CssStyleRule rule(String selector, List<CssDeclaration?> declarations_a, int declarations_o, int declarations_n) {
		return CssStyleRule.ofCssSelectorCssDeclarationSpan(CssSelector.parse(selector), declarations_a, declarations_o, declarations_n);
	}
}
