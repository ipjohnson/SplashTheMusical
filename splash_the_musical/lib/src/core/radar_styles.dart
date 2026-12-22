// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class RadarStyles {
	static final List<String?> ColorNames = RadarStyles.numbered("cScale");
	static final List<String?> CurveSelectors = RadarStyles.numbered(".radarCurve-");
	static final List<String?> LegendSelectors = RadarStyles.numbered(".radarLegendBox-");

	static List<CssRule> rules(MermaidConfig config) {
		CssDeclaration? fixed_(String property, String value) => CssDeclaration.fromThemeStringStringBool(property, value, false);
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		MermaidValue? variables = config.themeVariables;
		MermaidValue? variable(String name) => ((variables != null) && (variables!.kind == 5)) ? variables!.getItem(name) : null;
		CssDeclaration? theme(String property, String name) => CssDeclaration.fromThemeStringMermaidValueString(property, variable(name), "");
		MermaidValue? options = variable("radar");
		MermaidValue? option(String name) => ((options != null) && (options!.kind == 5)) ? options!.getItem(name) : null;
		CssDeclaration? radar(String property, String name, String unit) => CssDeclaration.fromThemeStringMermaidValueString(property, option(name), unit);
		List<CssRule> rules = <CssRule>[RadarStyles.rule(".radarTitle", <CssDeclaration?>[theme("font-size", "fontSize"), theme("color", "titleColor"), fixed_("text-anchor", "middle")], 0, 3), RadarStyles.rule(".radarAxisLine", <CssDeclaration?>[radar("stroke", "axisColor", ""), radar("stroke-width", "axisStrokeWidth", "")], 0, 2), RadarStyles.rule(".radarAxisLabel", <CssDeclaration?>[radar("font-size", "axisLabelFontSize", "px"), radar("color", "axisColor", "")], 0, 2), RadarStyles.rule(".radarGraticule", <CssDeclaration?>[radar("fill", "graticuleColor", ""), radar("fill-opacity", "graticuleOpacity", ""), radar("stroke", "graticuleColor", ""), radar("stroke-width", "graticuleStrokeWidth", "")], 0, 4), RadarStyles.rule(".radarLegendText", <CssDeclaration?>[fixed_("text-anchor", "start"), radar("font-size", "legendFontSize", "px")], 0, 2)];
		MermaidValue? count = null;
		double limit = (((count = variable("THEME_COLOR_LIMIT")) != null) && (count!.kind == 2)) ? count!.number : 12.0;
		for (int i = 0; ((i.toDouble()) < limit) && (i < RadarStyles.ColorNames.length); i++) {
			MermaidValue? color = variable(RadarStyles.ColorNames[i]!);
			rules.add(RadarStyles.rule(RadarStyles.CurveSelectors[i]!, <CssDeclaration?>[CssDeclaration.fromThemeStringMermaidValueString("color", color, ""), CssDeclaration.fromThemeStringMermaidValueString("fill", color, ""), radar("fill-opacity", "curveOpacity", ""), CssDeclaration.fromThemeStringMermaidValueString("stroke", color, ""), radar("stroke-width", "curveStrokeWidth", "")], 0, 5));
			rules.add(RadarStyles.rule(RadarStyles.LegendSelectors[i]!, <CssDeclaration?>[CssDeclaration.fromThemeStringMermaidValueString("fill", color, ""), radar("fill-opacity", "curveOpacity", ""), CssDeclaration.fromThemeStringMermaidValueString("stroke", color, "")], 0, 3));
		}
		return rules;
	}

	static List<String?> numbered(String prefix) {
		List<String?> names = List<String?>.filled(32, null);
		for (int i = 0; i < names.length; i++) {
			names[i] = "${prefix}${i}";
		}
		return names;
	}

	static CssStyleRule rule(String selector, List<CssDeclaration?> declarations_a, int declarations_o, int declarations_n) {
		return CssStyleRule.ofCssSelectorCssDeclarationSpan(CssSelector.parse(selector), declarations_a, declarations_o, declarations_n);
	}
}
