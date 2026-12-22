// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class MindmapStyles {

	static List<CssRule> rules(MermaidConfig config) {
		CssDeclaration? fixed_(String property, String value) => CssDeclaration.fromThemeStringStringBool(property, value, false);
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		MermaidValue? options = config.themeVariables;
		MermaidValue? option(String name) => ((options != null) && (options!.kind == 5)) ? options!.getItem(name) : null;
		CssDeclaration? themeFn(String property, String name) => CssDeclaration.fromThemeStringMermaidValueString(property, option(name), "");
		String? theme = config.theme;
		String? look = config.look;
		bool html = config.htmlLabels ?? true;
		bool redux = (theme != null) && theme!.contains("redux");
		bool reduxOnly = (theme == "redux") || (theme == "redux-dark");
		MermaidValue? count = null;
		int limit = (((count = option("THEME_COLOR_LIMIT")) != null) && (count!.kind == 2)) ? (math.min(count!.number, 1000.0).toInt()) : 0;
		List<CssRule> rules = <CssRule>[MindmapStyles.rule(<String?>[".edge"], <CssDeclaration?>[fixed_("stroke-width", "3")], 0, 1)];
		for (int i = 0; i < limit; i++) {
			String section = (i - 1).toString();
			String cScale = "cScale${MindmapStyles.number(i)}";
			String cScaleLabel = "cScaleLabel${MindmapStyles.number(i)}";
			int width = (look == "neo") ? math.max(10 - ((i - 1) * 2), 2) : (17 - (3 * i));
			MermaidValue? neoLabel = reduxOnly ? option("nodeBorder") : option("cScaleLabel${(theme == "neutral") ? "1" : MindmapStyles.number(i)}");
			rules.add(MindmapStyles.rule(MindmapStyles.shapes(".section-${section}", true), <CssDeclaration?>[themeFn("fill", cScale)], 0, 1));
			rules.add(MindmapStyles.rule(<String?>[".section-${section} text"], <CssDeclaration?>[themeFn("fill", cScaleLabel)], 0, 1));
			rules.add(MindmapStyles.rule(<String?>[".section-edge-${section}"], <CssDeclaration?>[themeFn("stroke", cScale)], 0, 1));
			rules.add(MindmapStyles.rule(<String?>[".edge-depth-${section}"], <CssDeclaration?>[(width >= 0) ? fixed_("stroke-width", MindmapStyles.number(width)) : null], 0, 1));
			rules.add(MindmapStyles.rule(<String?>[".section-${section} line"], <CssDeclaration?>[themeFn("stroke", "cScaleInv${MindmapStyles.number(i)}"), fixed_("stroke-width", "3")], 0, 2));
			if (i == (limit - 1)) {
				rules.add(MindmapStyles.rule(<String?>[".disabled", ".disabled circle", ".disabled text"], <CssDeclaration?>[fixed_("fill", "lightgray")], 0, 1));
				rules.add(MindmapStyles.rule(<String?>[".disabled text"], <CssDeclaration?>[fixed_("fill", "#efefef")], 0, 1));
			}
			MermaidValue? strokeWidth = null;
			rules.add(MindmapStyles.rule(MindmapStyles.shapes("[data-look=\"neo\"].mindmap-node.section-${section}", false), <CssDeclaration?>[(reduxOnly || (theme == "neutral")) ? themeFn("fill", "mainBkg") : themeFn("fill", cScale), reduxOnly ? themeFn("stroke", "nodeBorder") : themeFn("stroke", cScale), CssDeclaration.fromThemeStringMermaidValueString("stroke-width", (((strokeWidth = option("strokeWidth")) != null) && (!(strokeWidth!.kind == 0))) ? strokeWidth! : MermaidValue.fromNumber(2.0), "px")], 0, 3));
			rules.add(MindmapStyles.rule(<String?>["[data-look=\"neo\"].section-edge-${section}"], <CssDeclaration?>[(redux || (theme == "neo-dark")) ? themeFn("stroke", "nodeBorder") : themeFn("stroke", cScale)], 0, 1));
			rules.add(MindmapStyles.rule(<String?>["[data-look=\"neo\"].mindmap-node.section-${section} text"], <CssDeclaration?>[CssDeclaration.fromThemeStringMermaidValueString("fill", neoLabel, "")], 0, 1));
		}
		rules.add(MindmapStyles.rule(MindmapStyles.shapes(".section-root", false), <CssDeclaration?>[themeFn("fill", "git0")], 0, 1));
		rules.add(MindmapStyles.rule(<String?>[".section-root text"], <CssDeclaration?>[(html && redux) ? themeFn("fill", "nodeBorder") : themeFn("fill", "gitBranchLabel0")], 0, 1));
		rules.add(MindmapStyles.rule(<String?>[".edge"], <CssDeclaration?>[fixed_("fill", "none")], 0, 1));
		rules.add(MindmapStyles.rule(<String?>["[data-look=\"neo\"].mindmap-node"], <CssDeclaration?>[MermaidStylesheet.shadow(option("dropShadow"))], 0, 1));
		rules.add(MindmapStyles.rule(MindmapStyles.shapes("[data-look=\"neo\"].mindmap-node.section-root", false), <CssDeclaration?>[redux ? themeFn("fill", "mainBkg") : themeFn("fill", "git0")], 0, 1));
		MermaidValue? neoRootLabel = redux ? option("nodeBorder") : option("cScaleLabel${(theme == "neutral") ? "1" : "0"}");
		rules.add(MindmapStyles.rule(<String?>["[data-look=\"neo\"].mindmap-node.section-root text"], <CssDeclaration?>[CssDeclaration.fromThemeStringMermaidValueString("fill", neoRootLabel, "")], 0, 1));
		MermaidValue? gradient = null;
		MermaidValue? mainBkg = null;
		if (((((gradient = option("useGradient")) != null) && PreambleParser.isTruthy(gradient!)) && ((mainBkg = option("mainBkg")) != null)) && PreambleParser.isTruthy(mainBkg!)) {
			for (int i = 0; i < limit; i++) {
				String section = (i - 1).toString();
				rules.add(MindmapStyles.rule(MindmapStyles.shapes("[data-look=\"neo\"].mindmap-node.section-${section}", false), <CssDeclaration?>[CssDeclaration.withReference("stroke", "", "-gradient", "", false), themeFn("fill", "mainBkg")], 0, 2));
				rules.add(MindmapStyles.rule(<String?>[".section-${section} line"], <CssDeclaration?>[fixed_("stroke-width", "0")], 0, 1));
			}
		}
		return rules;
	}

	static List<String?> shapes(String prefix, bool withPathTwice) {
		return withPathTwice ? (<String?>["${prefix} rect", "${prefix} path", "${prefix} circle", "${prefix} polygon", "${prefix} path"]) : (<String?>["${prefix} rect", "${prefix} path", "${prefix} circle", "${prefix} polygon"]);
	}

	static String number(int value) {
		return value.toString();
	}

	static CssStyleRule rule(List<String?> selectors, List<CssDeclaration?> declarations_a, int declarations_o, int declarations_n) {
		List<CssSelector?> parsed = List<CssSelector?>.filled(selectors.length, null);
		for (int i = 0; i < selectors.length; i++) {
			parsed[i] = CssSelector.parse(selectors[i]!);
		}
		return CssStyleRule.ofIReadOnlyListCssDeclarationSpan(parsed.cast<CssSelector>(), declarations_a, declarations_o, declarations_n);
	}
}
