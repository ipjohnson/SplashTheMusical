// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class GanttStyles {

	static List<CssRule> rules(MermaidConfig config) {
		CssDeclaration? fixed_(String property, String value) => CssDeclaration.fromThemeStringStringBool(property, value, false);
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		MermaidValue? options = config.themeVariables;
		String? option(String name) {
			MermaidValue? value = null;
			return (((options != null) && (options!.kind == 5)) && (((value = options!.getItem(name)) != null) && (!(value!.kind == 0)))) ? PreambleParser.toJsString(value!) : null;
		}
		CssDeclaration? theme(String property, String name) {
			String? value = null;
			return ((value = option(name)) != null) ? CssDeclaration.fromThemeStringStringBool(property, value!, false) : null;
		}
		CssDeclaration? important(String property, String name) {
			String? value = null;
			return ((value = option(name)) != null) ? CssDeclaration.fromThemeStringStringBool(property, value!, true) : null;
		}
		String? title = null;
		String? titleColor = (((title = option("titleColor")) != null) && (title!.length > 0)) ? title! : option("textColor");
		return <CssRule>[GanttStyles.rule(<String?>[".mermaid-main-font"], <CssDeclaration?>[theme("font-family", "fontFamily")], 0, 1), GanttStyles.rule(<String?>[".exclude-range"], <CssDeclaration?>[theme("fill", "excludeBkgColor")], 0, 1), GanttStyles.rule(<String?>[".section"], <CssDeclaration?>[fixed_("stroke", "none"), fixed_("opacity", "0.2")], 0, 2), GanttStyles.rule(<String?>[".section0"], <CssDeclaration?>[theme("fill", "sectionBkgColor")], 0, 1), GanttStyles.rule(<String?>[".section2"], <CssDeclaration?>[theme("fill", "sectionBkgColor2")], 0, 1), GanttStyles.rule(<String?>[".section1", ".section3"], <CssDeclaration?>[theme("fill", "altSectionBkgColor"), fixed_("opacity", "0.2")], 0, 2), GanttStyles.rule(<String?>[".sectionTitle0"], <CssDeclaration?>[theme("fill", "titleColor")], 0, 1), GanttStyles.rule(<String?>[".sectionTitle1"], <CssDeclaration?>[theme("fill", "titleColor")], 0, 1), GanttStyles.rule(<String?>[".sectionTitle2"], <CssDeclaration?>[theme("fill", "titleColor")], 0, 1), GanttStyles.rule(<String?>[".sectionTitle3"], <CssDeclaration?>[theme("fill", "titleColor")], 0, 1), GanttStyles.rule(<String?>[".sectionTitle"], <CssDeclaration?>[fixed_("text-anchor", "start"), theme("font-family", "fontFamily")], 0, 2), GanttStyles.rule(<String?>[".grid .tick"], <CssDeclaration?>[theme("stroke", "gridColor"), fixed_("opacity", "0.8")], 0, 2), GanttStyles.rule(<String?>[".grid .tick text"], <CssDeclaration?>[theme("font-family", "fontFamily"), theme("fill", "textColor")], 0, 2), GanttStyles.rule(<String?>[".grid path"], <CssDeclaration?>[fixed_("stroke-width", "0")], 0, 1), GanttStyles.rule(<String?>[".today"], <CssDeclaration?>[fixed_("fill", "none"), theme("stroke", "todayLineColor"), fixed_("stroke-width", "2px")], 0, 3), GanttStyles.rule(<String?>[".task"], <CssDeclaration?>[fixed_("stroke-width", "2")], 0, 1), GanttStyles.rule(<String?>[".taskText"], <CssDeclaration?>[fixed_("text-anchor", "middle"), theme("font-family", "fontFamily")], 0, 2), GanttStyles.rule(<String?>[".taskTextOutsideRight"], <CssDeclaration?>[theme("fill", "taskTextDarkColor"), fixed_("text-anchor", "start"), theme("font-family", "fontFamily")], 0, 3), GanttStyles.rule(<String?>[".taskTextOutsideLeft"], <CssDeclaration?>[theme("fill", "taskTextDarkColor"), fixed_("text-anchor", "end")], 0, 2), GanttStyles.rule(<String?>[".task.clickable"], <CssDeclaration?>[fixed_("cursor", "pointer")], 0, 1), GanttStyles.rule(<String?>[".taskText.clickable"], <CssDeclaration?>[fixed_("cursor", "pointer"), important("fill", "taskTextClickableColor"), fixed_("font-weight", "bold")], 0, 3), GanttStyles.rule(<String?>[".taskTextOutsideLeft.clickable"], <CssDeclaration?>[fixed_("cursor", "pointer"), important("fill", "taskTextClickableColor"), fixed_("font-weight", "bold")], 0, 3), GanttStyles.rule(<String?>[".taskTextOutsideRight.clickable"], <CssDeclaration?>[fixed_("cursor", "pointer"), important("fill", "taskTextClickableColor"), fixed_("font-weight", "bold")], 0, 3), GanttStyles.rule(<String?>[".taskText0", ".taskText1", ".taskText2", ".taskText3"], <CssDeclaration?>[theme("fill", "taskTextColor")], 0, 1), GanttStyles.rule(<String?>[".task0", ".task1", ".task2", ".task3"], <CssDeclaration?>[theme("fill", "taskBkgColor"), theme("stroke", "taskBorderColor")], 0, 2), GanttStyles.rule(<String?>[".taskTextOutside0", ".taskTextOutside2"], <CssDeclaration?>[theme("fill", "taskTextOutsideColor")], 0, 1), GanttStyles.rule(<String?>[".taskTextOutside1", ".taskTextOutside3"], <CssDeclaration?>[theme("fill", "taskTextOutsideColor")], 0, 1), GanttStyles.rule(<String?>[".active0", ".active1", ".active2", ".active3"], <CssDeclaration?>[theme("fill", "activeTaskBkgColor"), theme("stroke", "activeTaskBorderColor")], 0, 2), GanttStyles.rule(<String?>[".activeText0", ".activeText1", ".activeText2", ".activeText3"], <CssDeclaration?>[important("fill", "taskTextDarkColor")], 0, 1), GanttStyles.rule(<String?>[".done0", ".done1", ".done2", ".done3"], <CssDeclaration?>[theme("stroke", "doneTaskBorderColor"), theme("fill", "doneTaskBkgColor"), fixed_("stroke-width", "2")], 0, 3), GanttStyles.rule(<String?>[".doneText0", ".doneText1", ".doneText2", ".doneText3"], <CssDeclaration?>[important("fill", "taskTextDarkColor")], 0, 1), GanttStyles.rule(GanttStyles.outsideSelectors("doneText"), <CssDeclaration?>[important("fill", "taskTextOutsideColor")], 0, 1), GanttStyles.rule(<String?>[".crit0", ".crit1", ".crit2", ".crit3"], <CssDeclaration?>[theme("stroke", "critBorderColor"), theme("fill", "critBkgColor"), fixed_("stroke-width", "2")], 0, 3), GanttStyles.rule(<String?>[".activeCrit0", ".activeCrit1", ".activeCrit2", ".activeCrit3"], <CssDeclaration?>[theme("stroke", "critBorderColor"), theme("fill", "activeTaskBkgColor"), fixed_("stroke-width", "2")], 0, 3), GanttStyles.rule(<String?>[".doneCrit0", ".doneCrit1", ".doneCrit2", ".doneCrit3"], <CssDeclaration?>[theme("stroke", "critBorderColor"), theme("fill", "doneTaskBkgColor"), fixed_("stroke-width", "2"), fixed_("cursor", "pointer")], 0, 4), GanttStyles.rule(<String?>[".milestoneText"], <CssDeclaration?>[fixed_("font-style", "italic")], 0, 1), GanttStyles.rule(<String?>[".doneCritText0", ".doneCritText1", ".doneCritText2", ".doneCritText3"], <CssDeclaration?>[important("fill", "taskTextDarkColor")], 0, 1), GanttStyles.rule(GanttStyles.outsideSelectors("doneCritText"), <CssDeclaration?>[important("fill", "taskTextOutsideColor")], 0, 1), GanttStyles.rule(<String?>[".vert"], <CssDeclaration?>[theme("stroke", "vertLineColor")], 0, 1), GanttStyles.rule(<String?>[".vertText"], <CssDeclaration?>[fixed_("font-size", "15px"), fixed_("text-anchor", "middle"), important("fill", "vertLineColor")], 0, 3), GanttStyles.rule(<String?>[".activeCritText0", ".activeCritText1", ".activeCritText2", ".activeCritText3"], <CssDeclaration?>[important("fill", "taskTextDarkColor")], 0, 1), GanttStyles.rule(<String?>[".titleText"], <CssDeclaration?>[fixed_("text-anchor", "middle"), fixed_("font-size", "18px"), (titleColor == null) ? null : CssDeclaration.fromThemeStringStringBool("fill", titleColor!, false), theme("font-family", "fontFamily")], 0, 4)];
	}

	static List<String?> outsideSelectors(String prefix) {
		List<String?> selectors = List<String?>.filled(8, null);
		int at = 0;
		String t12038_l = "0123";
		int t12039_n = t12038_l.length;
		for (int t12040_i = 0; t12040_i < t12039_n; t12040_i++) {
			int i = t12038_l.codeUnitAt(t12040_i);
			{
				selectors[at++] = ".${prefix}${String.fromCharCode(i)}.taskTextOutsideLeft";
				selectors[at++] = ".${prefix}${String.fromCharCode(i)}.taskTextOutsideRight";
			}
		}
		return selectors;
	}

	static CssStyleRule rule(List<String?> selectors, List<CssDeclaration?> declarations_a, int declarations_o, int declarations_n) {
		List<CssSelector?> parsed = List<CssSelector?>.filled(selectors.length, null);
		for (int i = 0; i < selectors.length; i++) {
			parsed[i] = CssSelector.parse(selectors[i]!);
		}
		return CssStyleRule.ofIReadOnlyListCssDeclarationSpan(parsed.cast<CssSelector>(), declarations_a, declarations_o, declarations_n);
	}
}
