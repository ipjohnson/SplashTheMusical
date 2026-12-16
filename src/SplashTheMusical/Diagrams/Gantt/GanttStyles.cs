// Upstream: packages/mermaid/src/diagrams/gantt/styles.js
using SplashTheMusical.Config;
using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Gantt;

/// <summary>The gantt chart's styles: the rules of <c>getStyles</c> in <c>diagrams/gantt/styles.js</c>.</summary>
/// <remarks>
/// <c>shape-rendering</c> and <c>transform</c> are outside the allowlist of <see cref="CssDeclaration"/>, so the
/// <c>.grid .tick</c> and <c>.doneCrit</c> rules leave out <c>crispEdges</c>, and the renderer turns a milestone with
/// a <c>transform</c> attribute in place of the <c>.milestone</c> rule's.
/// </remarks>
internal static class GanttStyles
{
	public static List<CssRule> Rules(MermaidConfig config)
	{
		ArgumentNullException.ThrowIfNull(config);
		var options = config.ThemeVariables;
		string? Option(string name) => options is { Kind: MermaidValueKind.Mapping } && options[name] is { Kind: not MermaidValueKind.Null } value
			? PreambleParser.ToJsString(value)
			: null;
		CssDeclaration? Theme(string property, string name) => Option(name) is { } value ? CssDeclaration.FromTheme(property, value) : null;
		CssDeclaration? Important(string property, string name) => Option(name) is { } value ? CssDeclaration.FromTheme(property, value, important: true) : null;
		CssDeclaration? Fixed(string property, string value) => CssDeclaration.FromTheme(property, value);
		var titleColor = Option("titleColor") is { Length: > 0 } title ? title : Option("textColor");
		return
		[
			Rule([".mermaid-main-font"], Theme("font-family", "fontFamily")),
			Rule([".exclude-range"], Theme("fill", "excludeBkgColor")),
			Rule([".section"], Fixed("stroke", "none"), Fixed("opacity", "0.2")),
			Rule([".section0"], Theme("fill", "sectionBkgColor")),
			Rule([".section2"], Theme("fill", "sectionBkgColor2")),
			Rule([".section1", ".section3"], Theme("fill", "altSectionBkgColor"), Fixed("opacity", "0.2")),
			Rule([".sectionTitle0"], Theme("fill", "titleColor")),
			Rule([".sectionTitle1"], Theme("fill", "titleColor")),
			Rule([".sectionTitle2"], Theme("fill", "titleColor")),
			Rule([".sectionTitle3"], Theme("fill", "titleColor")),
			Rule([".sectionTitle"], Fixed("text-anchor", "start"), Theme("font-family", "fontFamily")),
			Rule([".grid .tick"], Theme("stroke", "gridColor"), Fixed("opacity", "0.8")),
			Rule([".grid .tick text"], Theme("font-family", "fontFamily"), Theme("fill", "textColor")),
			Rule([".grid path"], Fixed("stroke-width", "0")),
			Rule([".today"], Fixed("fill", "none"), Theme("stroke", "todayLineColor"), Fixed("stroke-width", "2px")),
			Rule([".task"], Fixed("stroke-width", "2")),
			Rule([".taskText"], Fixed("text-anchor", "middle"), Theme("font-family", "fontFamily")),
			Rule([".taskTextOutsideRight"], Theme("fill", "taskTextDarkColor"), Fixed("text-anchor", "start"), Theme("font-family", "fontFamily")),
			Rule([".taskTextOutsideLeft"], Theme("fill", "taskTextDarkColor"), Fixed("text-anchor", "end")),
			Rule([".task.clickable"], Fixed("cursor", "pointer")),
			Rule([".taskText.clickable"], Fixed("cursor", "pointer"), Important("fill", "taskTextClickableColor"), Fixed("font-weight", "bold")),
			Rule([".taskTextOutsideLeft.clickable"], Fixed("cursor", "pointer"), Important("fill", "taskTextClickableColor"), Fixed("font-weight", "bold")),
			Rule([".taskTextOutsideRight.clickable"], Fixed("cursor", "pointer"), Important("fill", "taskTextClickableColor"), Fixed("font-weight", "bold")),
			Rule([".taskText0", ".taskText1", ".taskText2", ".taskText3"], Theme("fill", "taskTextColor")),
			Rule([".task0", ".task1", ".task2", ".task3"], Theme("fill", "taskBkgColor"), Theme("stroke", "taskBorderColor")),
			Rule([".taskTextOutside0", ".taskTextOutside2"], Theme("fill", "taskTextOutsideColor")),
			Rule([".taskTextOutside1", ".taskTextOutside3"], Theme("fill", "taskTextOutsideColor")),
			Rule([".active0", ".active1", ".active2", ".active3"], Theme("fill", "activeTaskBkgColor"), Theme("stroke", "activeTaskBorderColor")),
			Rule([".activeText0", ".activeText1", ".activeText2", ".activeText3"], Important("fill", "taskTextDarkColor")),
			Rule([".done0", ".done1", ".done2", ".done3"], Theme("stroke", "doneTaskBorderColor"), Theme("fill", "doneTaskBkgColor"), Fixed("stroke-width", "2")),
			Rule([".doneText0", ".doneText1", ".doneText2", ".doneText3"], Important("fill", "taskTextDarkColor")),
			Rule(OutsideSelectors("doneText"), Important("fill", "taskTextOutsideColor")),
			Rule([".crit0", ".crit1", ".crit2", ".crit3"], Theme("stroke", "critBorderColor"), Theme("fill", "critBkgColor"), Fixed("stroke-width", "2")),
			Rule([".activeCrit0", ".activeCrit1", ".activeCrit2", ".activeCrit3"], Theme("stroke", "critBorderColor"), Theme("fill", "activeTaskBkgColor"), Fixed("stroke-width", "2")),
			Rule([".doneCrit0", ".doneCrit1", ".doneCrit2", ".doneCrit3"], Theme("stroke", "critBorderColor"), Theme("fill", "doneTaskBkgColor"), Fixed("stroke-width", "2"), Fixed("cursor", "pointer")),
			Rule([".milestoneText"], Fixed("font-style", "italic")),
			Rule([".doneCritText0", ".doneCritText1", ".doneCritText2", ".doneCritText3"], Important("fill", "taskTextDarkColor")),
			Rule(OutsideSelectors("doneCritText"), Important("fill", "taskTextOutsideColor")),
			Rule([".vert"], Theme("stroke", "vertLineColor")),
			Rule([".vertText"], Fixed("font-size", "15px"), Fixed("text-anchor", "middle"), Important("fill", "vertLineColor")),
			Rule([".activeCritText0", ".activeCritText1", ".activeCritText2", ".activeCritText3"], Important("fill", "taskTextDarkColor")),
			Rule([".titleText"], Fixed("text-anchor", "middle"), Fixed("font-size", "18px"), titleColor is null ? null : CssDeclaration.FromTheme("fill", titleColor), Theme("font-family", "fontFamily")),
		];
	}

	/// <summary><c>.doneText0.taskTextOutsideLeft</c>, <c>.doneText0.taskTextOutsideRight</c> and on to section 3.</summary>
	private static string[] OutsideSelectors(string prefix)
	{
		var selectors = new string[8];
		var at = 0;
		foreach (var i in "0123")
		{
			selectors[at++] = string.Concat(".", prefix, i.ToString(), ".taskTextOutsideLeft");
			selectors[at++] = string.Concat(".", prefix, i.ToString(), ".taskTextOutsideRight");
		}

		return selectors;
	}

	private static CssStyleRule Rule(string[] selectors, params ReadOnlySpan<CssDeclaration?> declarations)
	{
		var parsed = new CssSelector[selectors.Length];
		for (var i = 0; i < selectors.Length; i++)
		{
			parsed[i] = CssSelector.Parse(selectors[i]);
		}

		return new(parsed, declarations);
	}
}
