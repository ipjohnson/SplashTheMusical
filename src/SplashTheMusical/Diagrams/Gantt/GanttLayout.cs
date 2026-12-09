using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Gantt;

/// <summary>
/// The layout of a gantt chart: where <c>ganttRenderer.js</c> puts the excluded days, the time axes, the section
/// bands, the task bars and their texts, the section titles, the today marker and the title, in drawing order.
/// </summary>
public sealed class GanttLayout : DiagramLayout
{
	internal GanttLayout(double width, double? height, SvgViewBox viewBox, GanttDrawing drawing, IReadOnlyList<CssRule> elementRules)
		: base(width, height)
	{
		ViewBox = viewBox;
		Drawing = drawing;
		ElementRules = elementRules;
	}

	internal GanttDrawing Drawing { get; }

	/// <summary>The time scale the bars are placed by, the left padding the chart adds to it, and the span the today marker runs down.</summary>
	internal GanttTimeAxis? Time { get; init; }

	/// <summary>The db's section names in order, which number the sections an animation names.</summary>
	internal IReadOnlyList<string> Sections { get; init; } = [];

	/// <summary>The rule of the today marker's style, which mermaid.js writes as the line's <c>style</c> attribute.</summary>
	internal override IReadOnlyList<CssRule> ElementRules { get; }
}

/// <summary>The parts of a gantt chart, each list in the order mermaid.js appends its elements.</summary>
internal sealed record GanttDrawing(
	IReadOnlyList<GanttExcludeRange> Excludes,
	GanttAxis BottomAxis,
	GanttAxis? TopAxis,
	IReadOnlyList<GanttBand> Bands,
	IReadOnlyList<GanttBar> Bars,
	IReadOnlyList<GanttSectionTitle> SectionTitles,
	GanttTodayLine? Today,
	GanttTitle Title);

/// <summary>Where a time is drawn: the scale's place of it plus <paramref name="Left"/>, between <paramref name="Top"/> and <paramref name="Bottom"/>.</summary>
internal sealed record GanttTimeAxis(GanttTimeScale Scale, double Left, double Top, double Bottom)
{
	/// <summary>The place of <paramref name="time"/>, without the scale's rounding, so a playhead moves smoothly.</summary>
	public double X(double time)
	{
		var span = Scale.DomainEnd - Scale.DomainStart;
		var t = span != 0 ? (time - Scale.DomainStart) / span : 0.5;
		return Left + Scale.RangeStart + ((Scale.RangeEnd - Scale.RangeStart) * t);
	}
}

/// <summary>A run of excluded days: <c>drawExcludeDays</c>'s rect.</summary>
internal sealed record GanttExcludeRange(string Id, double X, double Y, double Width, double Height);

/// <summary>
/// A d3 axis of the time scale, in a <c>g.grid</c> at <see cref="TranslateX"/>, <see cref="TranslateY"/>. Its ticks'
/// lines are <see cref="TickSize"/> long, toward the chart.
/// </summary>
/// <param name="Top">Whether it is <c>axisTop</c>, whose labels are above its line.</param>
/// <param name="Domain">The <c>d</c> of the axis's <c>path.domain</c>.</param>
internal sealed record GanttAxis(bool Top, double TranslateX, double TranslateY, double TickSize, string Domain, IReadOnlyList<GanttTick> Ticks);

/// <param name="X">The tick's place along the axis, with d3's half-pixel offset.</param>
internal sealed record GanttTick(double X, string Label);

/// <summary>A section's background row behind its tasks: a <c>rect.section</c>.</summary>
internal sealed record GanttBand(double Y, double Width, double Height, string Class);

/// <summary>
/// A task's bar and its text. A milestone's bar is turned 45 degrees and scaled by 0.8 about
/// <see cref="CenterX"/>, <see cref="CenterY"/>, as the <c>.milestone</c> rule's <c>transform</c> turns it about the
/// bar's <c>transform-origin</c>.
/// </summary>
internal sealed record GanttBar(
	GanttDbTask Task,
	string Id,
	double X,
	double Y,
	double Width,
	double Height,
	double CenterX,
	double CenterY,
	string Class,
	GanttBarText Text);

/// <summary>A task's text, with the box Chromium gives it in the style the stylesheet sets.</summary>
internal sealed record GanttBarText(string Id, string Text, double X, double Y, double FontSize, string Class, GanttBox Box);

/// <summary>A section's title, one <c>tspan</c> per line, the first <see cref="Dy"/> ems above <see cref="Y"/>.</summary>
internal sealed record GanttSectionTitle(string Name, IReadOnlyList<string> Rows, double Y, double Dy, string FontSize, string Class, GanttBox Box);

/// <summary>The today marker's line, with the class of its style's rule when the chart gives one.</summary>
internal sealed record GanttTodayLine(double X, double Y1, double Y2, string? StyleClass);

/// <summary>The chart's <c>text.titleText</c>, empty when the chart has no title.</summary>
internal sealed record GanttTitle(string Text, double X, double Y, GanttBox Box);

/// <summary>A box in the SVG's user units.</summary>
internal readonly record struct GanttBox(double X, double Y, double Width, double Height);
