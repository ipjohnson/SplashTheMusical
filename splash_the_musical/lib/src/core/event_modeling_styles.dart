// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class EventModelingStyles {

	static List<CssRule> rules(MermaidConfig config) {
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		return <CssRule>[CssStyleRule.ofCssSelectorCssDeclarationSpan(CssSelector.parse(".em-box-text"), <CssDeclaration?>[CssDeclaration.fromThemeStringStringBool("fill", "#000000", false)], 0, 1)];
	}
}
