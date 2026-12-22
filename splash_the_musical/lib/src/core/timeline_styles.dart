// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class TimelineStyles {

	static List<CssRule> rules(MermaidConfig config) {
		MermaidValue? variable(String name) => TimelineLayoutStep.themeValue(config, name);
		String? textFn(String name) => TimelineLayoutStep.themeString(config, name);
		CssDeclaration? themeFn(String property, String name) => CssDeclaration.fromThemeStringMermaidValueString(property, variable(name), "");
		CssDeclaration? fixed_(String property, String value) => CssDeclaration.fromThemeStringStringBool(property, value, false);
		CssDeclaration? paint(String property, String? value) => CssDeclaration.fromThemeStringStringBool(property, value ?? "undefined", false);
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		String? theme = config.theme;
		bool redux = (theme != null) && theme!.contains("redux");
		bool dark = (theme != null) && theme!.contains("dark");
		bool colorTheme = FlowchartStyles.isColorTheme(config);
		MermaidValue? items = null;
		List<MermaidValue> palette = (((items = variable("borderColorArray")) != null) && (items!.kind == 4)) ? items!.items : (<MermaidValue>[]);
		bool neo = config.look == "neo";
		int limit = TimelineStyles.slotCount(variable("THEME_COLOR_LIMIT"));
		List<CssRule> events = <CssRule>[];
		List<CssRule> rules = <CssRule>[TimelineStyles.rule(<String?>[".edge"], <CssDeclaration?>[fixed_("stroke-width", "3")], 0, 1)];
		for (int i = 0; i < limit; i++) {
			String section = ".section-${JsNumber.toString_((i - 1).toDouble())}";
			String? fill;
			String? stroke = null;
			String? text;
			String? line = textFn("cScaleInv${JsNumber.toString_(i.toDouble())}");
			if (redux) {
				String? slot = colorTheme ? TimelineStyles.paintText(palette[i.remainder(palette.length)]) : null;
				fill = (dark && colorTheme) ? textFn("mainBkg") : (slot ?? textFn("mainBkg"));
				stroke = slot ?? textFn("nodeBorder");
				text = textFn("nodeBorder");
				rules.add(TimelineStyles.rule(<String?>["${section} rect", "${section} path", "${section} circle"], <CssDeclaration?>[paint("fill", fill), paint("stroke", stroke), themeFn("stroke-width", "strokeWidth"), neo ? CssDeclaration.withReference("filter", "", "-drop-shadow", "", false) : null], 0, 4));
				rules.add(TimelineStyles.rule(<String?>["${section} text"], <CssDeclaration?>[paint("fill", text), themeFn("font-weight", "fontWeight")], 0, 2));
			} else {
				fill = textFn("cScale${JsNumber.toString_(i.toDouble())}");
				text = textFn("cScaleLabel${JsNumber.toString_(i.toDouble())}");
				rules.add(TimelineStyles.rule(<String?>["${section} rect", "${section} path", "${section} circle", "${section} path"], <CssDeclaration?>[paint("fill", fill)], 0, 1));
				rules.add(TimelineStyles.rule(<String?>["${section} text"], <CssDeclaration?>[paint("fill", text)], 0, 1));
			}
			rules.add(TimelineStyles.rule(<String?>[".node-icon-${JsNumber.toString_((i - 1).toDouble())}"], <CssDeclaration?>[fixed_("font-size", "40px"), themeFn("color", "cScaleLabel${JsNumber.toString_(i.toDouble())}")], 0, 2));
			rules.add(TimelineStyles.rule(<String?>[".section-edge-${JsNumber.toString_((i - 1).toDouble())}"], <CssDeclaration?>[themeFn("stroke", "cScale${JsNumber.toString_(i.toDouble())}")], 0, 1));
			rules.add(TimelineStyles.rule(<String?>[".edge-depth-${JsNumber.toString_((i - 1).toDouble())}"], <CssDeclaration?>[fixed_("stroke-width", JsNumber.toString_((17 - (3 * i)).toDouble()))], 0, 1));
			rules.add(TimelineStyles.rule(<String?>["${section} line"], <CssDeclaration?>[paint("stroke", line), fixed_("stroke-width", "3")], 0, 2));
			rules.add(redux ? TimelineStyles.rule(<String?>[".lineWrapper line"], <CssDeclaration?>[themeFn("stroke", "nodeBorder"), themeFn("stroke-width", "strokeWidth")], 0, 2) : TimelineStyles.rule(<String?>[".lineWrapper line"], <CssDeclaration?>[themeFn("stroke", "cScaleLabel${JsNumber.toString_(i.toDouble())}")], 0, 1));
			rules.add(TimelineStyles.rule(<String?>[".disabled", ".disabled circle", ".disabled text"], <CssDeclaration?>[paint("fill", textFn("tertiaryColor") ?? "lightgray")], 0, 1));
			rules.add(TimelineStyles.rule(<String?>[".disabled text"], <CssDeclaration?>[paint("fill", textFn("clusterBorder") ?? "#efefef")], 0, 1));
			String wrapped = ".eventWrapper ${section}";
			events.add(TimelineStyles.rule(<String?>["${wrapped} rect", "${wrapped} path", "${wrapped} circle"], <CssDeclaration?>[TimelineStyles.bright("fill", fill), (stroke == null) ? null : TimelineStyles.bright("stroke", stroke!)], 0, 2));
			events.add(TimelineStyles.rule(<String?>["${wrapped} text"], <CssDeclaration?>[TimelineStyles.bright("fill", text)], 0, 1));
			events.add(TimelineStyles.rule(<String?>["${wrapped} line"], <CssDeclaration?>[TimelineStyles.bright("stroke", line)], 0, 1));
		}
		if ((TimelineStyles.truthy(variable("useGradient")) && TimelineStyles.truthy(variable("THEME_COLOR_LIMIT"))) && (theme != "neutral")) {
			for (int i = 0; i < limit; i++) {
				String section = ".section-${JsNumber.toString_((i - 1).toDouble())}[data-look=\"neo\"]";
				CssDeclaration? gradient = CssDeclaration.withReference("stroke", "", "-gradient", "", false);
				rules.add(TimelineStyles.rule(<String?>["${section} rect", "${section} path", "${section} circle"], <CssDeclaration?>[themeFn("fill", "mainBkg"), gradient, fixed_("stroke-width", "2")], 0, 3));
				rules.add(TimelineStyles.rule(<String?>["${section} line"], <CssDeclaration?>[gradient, fixed_("stroke-width", "2")], 0, 2));
				String wrapped = ".eventWrapper ${section}";
				events.add(TimelineStyles.rule(<String?>["${wrapped} rect", "${wrapped} path", "${wrapped} circle"], <CssDeclaration?>[TimelineStyles.bright("fill", textFn("mainBkg"))], 0, 1));
				events.add(TimelineStyles.rule(<String?>["${wrapped} line"], <CssDeclaration?>[gradient], 0, 1));
			}
		}
		rules.add(TimelineStyles.rule(<String?>[".section-root rect", ".section-root path", ".section-root circle"], <CssDeclaration?>[themeFn("fill", "git0")], 0, 1));
		rules.add(TimelineStyles.rule(<String?>[".section-root text"], <CssDeclaration?>[themeFn("fill", "gitBranchLabel0")], 0, 1));
		rules.add(TimelineStyles.rule(<String?>[".edge"], <CssDeclaration?>[fixed_("fill", "none")], 0, 1));
		listAddRange(rules, events);
		return rules;
	}

	static int slotCount(MermaidValue? limit) {
		MermaidValue? number = null;
		double t15939_p = 0.0;
		return (((((number = limit) != null) && (number!.kind == 2)) && (number!.number == number!.number.floorToDouble())) && (((t15939_p = number!.number) > 0.0) && (t15939_p <= 64.0))) ? (number!.number.toInt()) : 12;
	}

	static bool truthy(MermaidValue? value) {
		MermaidValue? flag = null;
		MermaidValue? number = null;
		MermaidValue? text = null;
		return (value == null) ? false : (((value != null) && (value!.kind == 0)) ? false : ((((flag = value) != null) && (flag!.kind == 1)) ? flag!.boolean_ : ((((number = value) != null) && (number!.kind == 2)) ? ((number!.number != 0.0) && (!number!.number.isNaN)) : ((((text = value) != null) && (text!.kind == 3)) ? (text!.string.length > 0) : true))));
	}

	static String? paintText(MermaidValue value) {
		int t15944_s;
		return ((t15944_s = value.kind) == 3) ? value.string : ((t15944_s == 2) ? JsNumber.toString_(value.number) : null);
	}

	static CssDeclaration? bright(String property, String? color) {
		Float64List r = Float64List(1);
		Float64List g = Float64List(1);
		Float64List b = Float64List(1);
		Float64List a = Float64List(1);
		return ((color != null) && Khroma.tryRgba(color!, r, g, b, a)) ? CssDeclaration.fromThemeStringStringBool(property, Khroma.rgbaDoubleDoubleDoubleDouble(MathRound.roundDouble(r[0] * 1.2), MathRound.roundDouble(g[0] * 1.2), MathRound.roundDouble(b[0] * 1.2), a[0]), false) : null;
	}

	static CssStyleRule rule(List<String?> selectors, List<CssDeclaration?> declarations_a, int declarations_o, int declarations_n) {
		List<CssSelector?> parsed = List<CssSelector?>.filled(selectors.length, null);
		for (int i = 0; i < selectors.length; i++) {
			parsed[i] = CssSelector.parse(selectors[i]!);
		}
		return CssStyleRule.ofIReadOnlyListCssDeclarationSpan(parsed.cast<CssSelector>(), declarations_a, declarations_o, declarations_n);
	}
}
