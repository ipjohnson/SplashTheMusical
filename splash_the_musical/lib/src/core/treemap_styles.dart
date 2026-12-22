// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class TreemapStyles {

	static List<CssRule> rules(MermaidConfig config) {
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		MermaidValue? variables = config.themeVariables;
		MermaidValue? variableFn(String name) => ((variables != null) && (variables!.kind == 5)) ? variables!.getItem(name) : null;
		MermaidValue? options = variableFn("treemap");
		MermaidValue? optionFn(String name) => ((options != null) && (options!.kind == 5)) ? options!.getItem(name) : null;
		CssDeclaration? declare(String property, String option, String fallback) {
			MermaidValue? value = null;
			return ((value = optionFn(option)) != null) ? CssDeclaration.fromThemeStringMermaidValueString(property, value!, "") : CssDeclaration.fromThemeStringStringBool(property, fallback, false);
		}
		CssDeclaration? color(String property, String option, String variable) => CssDeclaration.fromThemeStringMermaidValueString(property, optionFn(option) ?? variableFn(variable), "");
		return <CssRule>[TreemapStyles.rule(".treemapNode.section", <CssDeclaration?>[declare("stroke", "sectionStrokeColor", "black"), declare("stroke-width", "sectionStrokeWidth", "1"), declare("fill", "sectionFillColor", "#efefef")], 0, 3), TreemapStyles.rule(".treemapNode.leaf", <CssDeclaration?>[declare("stroke", "leafStrokeColor", "black"), declare("stroke-width", "leafStrokeWidth", "1"), declare("fill", "leafFillColor", "#efefef")], 0, 3), TreemapStyles.rule(".treemapLabel", <CssDeclaration?>[color("fill", "labelColor", "textColor"), declare("font-size", "labelFontSize", "12px")], 0, 2), TreemapStyles.rule(".treemapValue", <CssDeclaration?>[color("fill", "valueColor", "textColor"), declare("font-size", "valueFontSize", "10px")], 0, 2), TreemapStyles.rule(".treemapTitle", <CssDeclaration?>[color("fill", "titleColor", "titleColor"), declare("font-size", "titleFontSize", "14px")], 0, 2)];
	}

	static double titleFontSize(MermaidConfig config) {
		MermaidValue? variables = null;
		MermaidValue? options = (((variables = config.themeVariables) != null) && (variables!.kind == 5)) ? variables!.getItem("treemap") : null;
		MermaidValue? text = null;
		String size = (((options != null) && (options!.kind == 5)) && (((text = options!.getItem("titleFontSize")) != null) && (text!.kind == 3))) ? StringTrim.trimString(text!.string) : "14px";
		Float64List pixels = Float64List(1);
		bool t16474_b = size.endsWith("px");
		if (t16474_b) {
			int t16473_b = size.length - 2;
			t16474_b = doubleTryParse(size.substring(0, 0 + t16473_b), 32, pixels);
		}
		return (t16474_b && (pixels[0] > 0.0)) ? pixels[0] : 16.0;
	}

	static CssStyleRule rule(String selector, List<CssDeclaration?> declarations_a, int declarations_o, int declarations_n) {
		return CssStyleRule.ofCssSelectorCssDeclarationSpan(CssSelector.parse(selector), declarations_a, declarations_o, declarations_n);
	}
}
