// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class IshikawaStyles {

	static List<CssRule> rules(MermaidConfig config) {
		CssDeclaration? fixed_(String property, String value) => CssDeclaration.fromThemeStringStringBool(property, value, false);
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		MermaidValue? options = config.themeVariables;
		MermaidValue? option(String name) => ((options != null) && (options!.kind == 5)) ? options!.getItem(name) : null;
		CssDeclaration? theme(String property, String name) => CssDeclaration.fromThemeStringMermaidValueString(property, option(name), "");
		return <CssRule>[IshikawaStyles.rule(<String?>[".ishikawa .ishikawa-spine", ".ishikawa .ishikawa-branch", ".ishikawa .ishikawa-sub-branch"], <CssDeclaration?>[theme("stroke", "lineColor"), fixed_("stroke-width", "2"), fixed_("fill", "none")], 0, 3), IshikawaStyles.rule(<String?>[".ishikawa .ishikawa-sub-branch"], <CssDeclaration?>[fixed_("stroke-width", "1")], 0, 1), IshikawaStyles.rule(<String?>[".ishikawa .ishikawa-arrow"], <CssDeclaration?>[theme("fill", "lineColor")], 0, 1), IshikawaStyles.rule(<String?>[".ishikawa .ishikawa-head"], <CssDeclaration?>[theme("fill", "mainBkg"), theme("stroke", "lineColor"), fixed_("stroke-width", "2")], 0, 3), IshikawaStyles.rule(<String?>[".ishikawa .ishikawa-label-box"], <CssDeclaration?>[theme("fill", "mainBkg"), theme("stroke", "lineColor"), fixed_("stroke-width", "2")], 0, 3), IshikawaStyles.rule(<String?>[".ishikawa text"], <CssDeclaration?>[theme("font-family", "fontFamily"), theme("font-size", "fontSize"), theme("fill", "textColor")], 0, 3), IshikawaStyles.rule(<String?>[".ishikawa .ishikawa-head-label"], <CssDeclaration?>[fixed_("font-weight", "600"), fixed_("text-anchor", "middle"), fixed_("font-size", "14px")], 0, 3), IshikawaStyles.rule(<String?>[".ishikawa .ishikawa-label"], <CssDeclaration?>[fixed_("text-anchor", "end")], 0, 1), IshikawaStyles.rule(<String?>[".ishikawa .ishikawa-label.cause"], <CssDeclaration?>[fixed_("text-anchor", "middle")], 0, 1), IshikawaStyles.rule(<String?>[".ishikawa .ishikawa-label.align"], <CssDeclaration?>[fixed_("text-anchor", "end")], 0, 1)];
	}

	static CssStyleRule rule(List<String?> selectors, List<CssDeclaration?> declarations_a, int declarations_o, int declarations_n) {
		List<CssSelector?> parsed = List<CssSelector?>.filled(selectors.length, null);
		for (int i = 0; i < selectors.length; i++) {
			parsed[i] = CssSelector.parse(selectors[i]!);
		}
		return CssStyleRule.ofIReadOnlyListCssDeclarationSpan(parsed.cast<CssSelector>(), declarations_a, declarations_o, declarations_n);
	}
}
