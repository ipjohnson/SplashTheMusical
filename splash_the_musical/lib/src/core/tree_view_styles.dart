// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class TreeViewStyles {

	static List<CssRule> rules(MermaidConfig config) {
		CssDeclaration? declare(String property, String option, String fallback) => CssDeclaration.fromThemeStringStringBool(property, TreeViewStyles.option(config, option) ?? fallback, false);
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		CssDeclaration? fontSize = declare("font-size", "labelFontSize", "16px");
		return <CssRule>[TreeViewStyles.rule(".treeView-node-label", <CssDeclaration?>[fontSize, declare("fill", "labelColor", "black")], 0, 2), TreeViewStyles.rule(".treeView-node-dir", <CssDeclaration?>[CssDeclaration.fromThemeStringStringBool("font-weight", "bold", false)], 0, 1), TreeViewStyles.rule(".treeView-node-line", <CssDeclaration?>[declare("stroke", "lineColor", "black")], 0, 1), TreeViewStyles.rule(".treeView-node-icon", <CssDeclaration?>[declare("color", "iconColor", "#546e7a")], 0, 1), TreeViewStyles.rule(".treeView-node-description", <CssDeclaration?>[fontSize, declare("fill", "descriptionColor", "#6a9955"), CssDeclaration.fromThemeStringStringBool("font-style", "italic", false)], 0, 3), TreeViewStyles.rule(".treeView-highlight-bg", <CssDeclaration?>[declare("fill", "highlightBg", "rgba(255, 193, 7, 0.15)"), declare("stroke", "highlightStroke", "#ffc107"), CssDeclaration.fromThemeStringStringBool("stroke-width", "1", false)], 0, 3)];
	}

	static double fontSize(MermaidConfig config) {
		String size = StringTrim.trimString(TreeViewStyles.option(config, "labelFontSize") ?? "16px");
		Float64List pixels = Float64List(1);
		bool t16144_b = size.endsWith("px");
		if (t16144_b) {
			int t16143_b = size.length - 2;
			t16144_b = doubleTryParse(size.substring(0, 0 + t16143_b), 32, pixels);
		}
		return (t16144_b && (pixels[0] > 0.0)) ? pixels[0] : 16.0;
	}

	static String fontFamily(MermaidConfig config) {
		MermaidValue? variables = config.themeVariables;
		MermaidValue? value = ((variables != null) && (variables!.kind == 5)) ? variables!.getItem("fontFamily") : null;
		MermaidValue? font = null;
		return StringTrim.trimEndStringChar((((font = value) != null) && (font!.kind == 3)) ? font!.string : (config.fontFamily ?? ""), 59);
	}

	static String? option(MermaidConfig config, String name) {
		MermaidValue? variables = config.themeVariables;
		MermaidValue? options = ((variables != null) && (variables!.kind == 5)) ? variables!.getItem("treeView") : null;
		MermaidValue? value = null;
		return (((options != null) && (options!.kind == 5)) && (((value = options!.getItem(name)) != null) && (!(value!.kind == 0)))) ? PreambleParser.toJsString(value!) : null;
	}

	static CssStyleRule rule(String selector, List<CssDeclaration?> declarations_a, int declarations_o, int declarations_n) {
		return CssStyleRule.ofCssSelectorCssDeclarationSpan(CssSelector.parse(selector), declarations_a, declarations_o, declarations_n);
	}
}
