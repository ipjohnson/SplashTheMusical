// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class RailroadStyles {

	static List<CssRule> rules(MermaidConfig config) {
		CssDeclaration? valueFn(String property, String value) => CssDeclaration.fromThemeStringStringBool(property, value, false);
		RailroadStyleOptions options = RailroadStyleOptions.from(config);
		String fontSize = "${JsNumber.toString_(options.fontSize)}px";
		String strokeWidth = "${JsNumber.toString_(options.strokeWidth)}px";
		return <CssRule>[RailroadStyles.ruleStringCssDeclarationSpan(".railroad-terminal rect", <CssDeclaration?>[valueFn("fill", options.terminalFill), valueFn("stroke", options.terminalStroke), valueFn("stroke-width", strokeWidth)], 0, 3), RailroadStyles.ruleStringCssDeclarationSpan(".railroad-terminal text", <CssDeclaration?>[valueFn("fill", options.terminalTextColor), valueFn("font-family", options.fontFamily), valueFn("font-size", fontSize), valueFn("text-anchor", "middle")], 0, 4), RailroadStyles.ruleStringCssDeclarationSpan(".railroad-nonterminal rect", <CssDeclaration?>[valueFn("fill", options.nonTerminalFill), valueFn("stroke", options.nonTerminalStroke), valueFn("stroke-width", strokeWidth)], 0, 3), RailroadStyles.ruleStringCssDeclarationSpan(".railroad-nonterminal text", <CssDeclaration?>[valueFn("fill", options.nonTerminalTextColor), valueFn("font-family", options.fontFamily), valueFn("font-size", fontSize), valueFn("text-anchor", "middle")], 0, 4), RailroadStyles.ruleStringCssDeclarationSpan(".railroad-line", <CssDeclaration?>[valueFn("stroke", options.lineColor), valueFn("stroke-width", strokeWidth), valueFn("fill", "none")], 0, 3), RailroadStyles.ruleStringArrayCssDeclarationSpan(<String?>[".railroad-start circle", ".railroad-end circle"], <CssDeclaration?>[valueFn("fill", options.markerFill)], 0, 1), RailroadStyles.ruleStringCssDeclarationSpan(".railroad-special rect", <CssDeclaration?>[valueFn("fill", options.specialFill), valueFn("stroke", options.specialStroke), valueFn("stroke-width", strokeWidth), valueFn("stroke-dasharray", "5,3")], 0, 4), RailroadStyles.ruleStringCssDeclarationSpan(".railroad-special text", <CssDeclaration?>[valueFn("fill", options.nonTerminalTextColor), valueFn("font-family", options.fontFamily), valueFn("font-size", fontSize), valueFn("text-anchor", "middle")], 0, 4), RailroadStyles.ruleStringCssDeclarationSpan(".railroad-rule-name", <CssDeclaration?>[valueFn("font-weight", "bold"), valueFn("fill", options.ruleNameColor), valueFn("font-family", options.fontFamily), valueFn("font-size", fontSize)], 0, 4)];
	}

	static CssStyleRule ruleStringCssDeclarationSpan(String selector, List<CssDeclaration?> declarations_a, int declarations_o, int declarations_n) {
		return CssStyleRule.ofCssSelectorCssDeclarationSpan(CssSelector.parse(selector), declarations_a, declarations_o, declarations_n);
	}

	static CssStyleRule ruleStringArrayCssDeclarationSpan(List<String?> selectors, List<CssDeclaration?> declarations_a, int declarations_o, int declarations_n) {
		List<CssSelector?> parsed = List<CssSelector?>.filled(selectors.length, null);
		for (int i = 0; i < selectors.length; i++) {
			parsed[i] = CssSelector.parse(selectors[i]!);
		}
		return CssStyleRule.ofIReadOnlyListCssDeclarationSpan(parsed.cast<CssSelector>(), declarations_a, declarations_o, declarations_n);
	}
}
