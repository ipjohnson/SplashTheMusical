// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class SankeyStyles {

	static List<CssRule> rules(MermaidConfig config) {
		CssDeclaration? fixed_(String property, String value) => CssDeclaration.fromThemeStringStringBool(property, value, false);
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		MermaidValue? options = config.themeVariables;
		MermaidValue? option(String name) => ((options != null) && (options!.kind == 5)) ? options!.getItem(name) : null;
		CssDeclaration? theme(String property, String name) => CssDeclaration.fromThemeStringMermaidValueString(property, option(name), "");
		return <CssRule>[SankeyStyles.rule(".label", <CssDeclaration?>[theme("font-family", "fontFamily")], 0, 1), SankeyStyles.rule(".node-labels", <CssDeclaration?>[theme("font-family", "fontFamily")], 0, 1), SankeyStyles.rule(".sankey-label-bg", <CssDeclaration?>[CssDeclaration.fromThemeStringMermaidValueString("stroke", SankeyStyles.truthy(option("mainBkg")) ?? (SankeyStyles.truthy(option("background")) ?? MermaidValue.fromString("#fff")), ""), fixed_("stroke-width", "4px"), fixed_("stroke-linejoin", "round"), fixed_("paint-order", "stroke")], 0, 4), SankeyStyles.rule(".sankey-label-fg", <CssDeclaration?>[theme("fill", "textColor")], 0, 1), SankeyStyles.rule(".node rect", <CssDeclaration?>[fixed_("shape-rendering", "crispEdges")], 0, 1), SankeyStyles.rule(".link", <CssDeclaration?>[fixed_("fill", "none"), fixed_("stroke-opacity", "0.5"), fixed_("mix-blend-mode", "multiply")], 0, 3)];
	}

	static MermaidValue? truthy(MermaidValue? value) {
		return (value == null) ? null : ((((value != null) && (value!.kind == 3)) && (value!.string.length == 0)) ? null : ((((value != null) && (value!.kind == 2)) && ((value!.number == 0.0) || value!.number.isNaN)) ? null : ((((value != null) && (value!.kind == 1)) && (!value!.boolean_)) ? null : (((value != null) && (value!.kind == 0)) ? null : value!))));
	}

	static CssStyleRule rule(String selector, List<CssDeclaration?> declarations_a, int declarations_o, int declarations_n) {
		return CssStyleRule.ofCssSelectorCssDeclarationSpan(CssSelector.parse(selector), declarations_a, declarations_o, declarations_n);
	}
}
