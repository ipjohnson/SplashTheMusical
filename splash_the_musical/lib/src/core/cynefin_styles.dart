// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class CynefinStyles {

	static List<CssRule> rules(MermaidConfig config) {
		CssDeclaration? fixed_(String property, String value) => CssDeclaration.fromThemeStringStringBool(property, value, false);
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		MermaidValue? theme = CynefinStyles.variables(config);
		CssDeclaration? themeFn(String property, String name, String unit) => CssDeclaration.fromThemeStringMermaidValueString(property, (theme == null) ? null : theme!.getItem(name), unit);
		return <CssRule>[CynefinStyles.rule(".cynefinDomain", <CssDeclaration?>[fixed_("stroke", "none")], 0, 1), CynefinStyles.rule(".cynefinDomainLabel", <CssDeclaration?>[themeFn("font-size", "domainFontSize", "px"), fixed_("font-weight", "bold"), themeFn("fill", "labelColor", "")], 0, 3), CynefinStyles.rule(".cynefinSubtitle", <CssDeclaration?>[fixed_("font-size", "${CynefinStyles.minus((theme == null) ? null : theme!.getItem("itemFontSize"), 1.0)}px"), themeFn("fill", "textColor", ""), fixed_("font-style", "italic")], 0, 3), CynefinStyles.rule(".cynefinItem", <CssDeclaration?>[fixed_("fill-opacity", "0.95"), themeFn("stroke", "boundaryColor", ""), fixed_("stroke-width", "1")], 0, 3), CynefinStyles.rule(".cynefinItemText", <CssDeclaration?>[themeFn("font-size", "itemFontSize", "px"), themeFn("fill", "textColor", "")], 0, 2), CynefinStyles.rule(".cynefinItemOverflow", <CssDeclaration?>[fixed_("fill-opacity", "0.6"), themeFn("stroke", "boundaryColor", ""), fixed_("stroke-width", "1"), fixed_("stroke-dasharray", "3 2")], 0, 4), CynefinStyles.rule(".cynefinBoundary", <CssDeclaration?>[themeFn("stroke", "boundaryColor", ""), themeFn("stroke-width", "boundaryWidth", ""), fixed_("stroke-dasharray", "6 3")], 0, 3), CynefinStyles.rule(".cynefinCliff", <CssDeclaration?>[themeFn("stroke", "cliffColor", ""), themeFn("stroke-width", "cliffWidth", "")], 0, 2), CynefinStyles.rule(".cynefinConfusion", <CssDeclaration?>[themeFn("stroke", "boundaryColor", ""), fixed_("stroke-width", "1.5"), fixed_("stroke-dasharray", "4 2")], 0, 3), CynefinStyles.rule(".cynefinArrowLine", <CssDeclaration?>[themeFn("stroke", "arrowColor", ""), themeFn("stroke-width", "arrowWidth", ""), fixed_("fill", "none")], 0, 3), CynefinStyles.rule(".cynefinArrowHead", <CssDeclaration?>[themeFn("fill", "arrowColor", ""), fixed_("stroke", "none")], 0, 2), CynefinStyles.rule(".cynefinArrowLabel", <CssDeclaration?>[fixed_("font-size", "${CynefinStyles.minus((theme == null) ? null : theme!.getItem("itemFontSize"), 1.0)}px"), themeFn("fill", "textColor", "")], 0, 2), CynefinStyles.rule(".cynefinTitle", <CssDeclaration?>[fixed_("font-size", "${CynefinStyles.plus((theme == null) ? null : theme!.getItem("domainFontSize"), 2.0)}px"), fixed_("font-weight", "bold"), themeFn("fill", "labelColor", "")], 0, 3)];
	}

	static MermaidValue? variables(MermaidConfig config) {
		MermaidValue? variables = null;
		MermaidValue? cynefin = null;
		return ((((variables = config.themeVariables) != null) && (variables!.kind == 5)) && (((cynefin = variables!.getItem("cynefin")) != null) && (cynefin!.kind == 5))) ? cynefin! : null;
	}

	static String? paint(MermaidValue? theme, String name) {
		MermaidValue? value = null;
		int t8494_p;
		String t8495_p;
		return (((((value = (theme == null) ? null : theme!.getItem(name)) != null) && (((t8494_p = value!.kind) == 3) || (t8494_p == 2))) && ((identical(t8495_p = PreambleParser.toJsString(value!), t8495_p)) || true)) && SvgValues.isAllowedPaint(chars(t8495_p), 0, t8495_p.length)) ? t8495_p : null;
	}

	static double fontSize(String text) {
		Float64List size = Float64List(1);
		return (((doubleTryParse(text, 164, size)) && size[0].isFinite) && (size[0] >= 0.0)) ? size[0] : 16.0;
	}

	static String text(MermaidValue? value) {
		return (value == null) ? "undefined" : PreambleParser.toJsString(value!);
	}

	static String minus(MermaidValue? value, double n) {
		return JsNumber.toString_(CynefinStyles.toNumber(value) - n);
	}

	static String plus(MermaidValue? value, double n) {
		return ((value != null) && (value!.kind == 3)) ? "${value!.string}${JsNumber.toString_(n)}" : JsNumber.toString_(CynefinStyles.toNumber(value) + n);
	}

	static double toNumber(MermaidValue? value) {
		return (value == null) ? double.nan : (((value != null) && (value!.kind == 0)) ? 0.0 : (((value != null) && (value!.kind == 1)) ? ((value!.boolean_ ? 1 : 0).toDouble()) : (((value != null) && (value!.kind == 2)) ? value!.number : (((value != null) && (value!.kind == 3)) ? JsDate.toNumber(chars(value!.string), 0, value!.string.length) : double.nan))));
	}

	static CssStyleRule rule(String selector, List<CssDeclaration?> declarations_a, int declarations_o, int declarations_n) {
		return CssStyleRule.ofCssSelectorCssDeclarationSpan(CssSelector.parse(selector), declarations_a, declarations_o, declarations_n);
	}
}
