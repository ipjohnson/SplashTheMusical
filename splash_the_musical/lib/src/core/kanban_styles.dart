// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class KanbanStyles {

	static List<CssRule> rules(MermaidConfig config) {
		CssDeclaration? fixed_(String property, String value) => CssDeclaration.fromThemeStringStringBool(property, value, false);
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		MermaidValue? options = config.themeVariables;
		MermaidValue? option(String name) => ((options != null) && (options!.kind == 5)) ? options!.getItem(name) : null;
		CssDeclaration? theme(String property, String name) => CssDeclaration.fromThemeStringMermaidValueString(property, option(name), "");
		MermaidValue? count = null;
		int limit = (((count = option("THEME_COLOR_LIMIT")) != null) && (count!.kind == 2)) ? (math.min(count!.number, 1000.0).toInt()) : 0;
		MermaidValue? dark = null;
		bool darkMode = ((dark = option("darkMode")) != null) && PreambleParser.isTruthy(dark!);
		CssDeclaration? adjusted(String property, String name) {
			MermaidValue? value = null;
			if ((!(((value = option(name)) != null) && (value!.kind == 3))) || (!Khroma.tryRgba(value!.string, Float64List(1), Float64List(1), Float64List(1), Float64List(1)))) {
				return null;
			}
			return fixed_(property, darkMode ? Khroma.darken(value!.string, 10.0) : Khroma.lighten(value!.string, 10.0));
		}
		bool htmlTitles = config.htmlLabels ?? (config.flowchart.htmlLabels ?? true);
		List<CssRule> rules = <CssRule>[KanbanStyles.rule(<String?>[".edge"], <CssDeclaration?>[fixed_("stroke-width", "3")], 0, 1)];
		for (int i = 0; i < limit; i++) {
			String section = KanbanStyles.number(i - 1);
			String cScale = "cScale${KanbanStyles.number(i)}";
			int width = 17 - (3 * i);
			rules.add(KanbanStyles.rule(KanbanStyles.shapes(".section-${section}"), <CssDeclaration?>[adjusted("fill", cScale), adjusted("stroke", cScale)], 0, 2));
			if (!htmlTitles) {
				rules.add(KanbanStyles.rule(<String?>[".section-${section} text"], <CssDeclaration?>[theme("fill", "cScaleLabel${KanbanStyles.number(i)}")], 0, 1));
			}
			rules.add(KanbanStyles.rule(<String?>[".section-edge-${section}"], <CssDeclaration?>[theme("stroke", cScale)], 0, 1));
			rules.add(KanbanStyles.rule(<String?>[".edge-depth-${section}"], <CssDeclaration?>[(width >= 0) ? fixed_("stroke-width", KanbanStyles.number(width)) : null], 0, 1));
			rules.add(KanbanStyles.rule(<String?>[".section-${section} line"], <CssDeclaration?>[theme("stroke", "cScaleInv${KanbanStyles.number(i)}"), fixed_("stroke-width", "3")], 0, 2));
			if (i == (limit - 1)) {
				rules.add(KanbanStyles.rule(<String?>[".disabled", ".disabled circle", ".disabled text"], <CssDeclaration?>[fixed_("fill", "lightgray")], 0, 1));
				rules.add(KanbanStyles.rule(<String?>[".disabled text"], <CssDeclaration?>[fixed_("fill", "#efefef")], 0, 1));
				rules.add(KanbanStyles.rule(<String?>[".node rect", ".node circle", ".node ellipse", ".node polygon", ".node path"], <CssDeclaration?>[theme("fill", "background"), theme("stroke", "nodeBorder"), fixed_("stroke-width", "1px")], 0, 3));
			}
		}
		rules.add(KanbanStyles.rule(<String?>[".section-root rect", ".section-root path", ".section-root circle", ".section-root polygon"], <CssDeclaration?>[theme("fill", "git0")], 0, 1));
		rules.add(KanbanStyles.rule(<String?>[".section-root text"], <CssDeclaration?>[theme("fill", "gitBranchLabel0")], 0, 1));
		rules.add(KanbanStyles.rule(<String?>[".edge"], <CssDeclaration?>[fixed_("fill", "none")], 0, 1));
		rules.add(KanbanStyles.rule(<String?>[".cluster-label", ".label"], <CssDeclaration?>[theme("color", "textColor"), theme("fill", "textColor")], 0, 2));
		return rules;
	}

	static List<String?> shapes(String prefix) {
		return <String?>["${prefix} rect", "${prefix} path", "${prefix} circle", "${prefix} polygon", "${prefix} path"];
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
