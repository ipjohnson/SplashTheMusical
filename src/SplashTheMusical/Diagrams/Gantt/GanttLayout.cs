using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Gantt;

/// <summary>
/// The layout of a gantt chart: where <c>ganttRenderer.js</c> puts the excluded days, the time axes, the section
/// bands, the task bars and their texts, the section titles, the today marker and the title, in drawing order.
/// </summary>
public sealed class GanttLayout : DiagramLayout
{
	internal GanttLayout(double width, double? height, SvgViewBox viewBox, GanttDrawing drawing, IReadOnlyList<CssRule> elementRules, GanttEnhancedDrawing? enhanced = null)
		: base(width, height)
	{
		ViewBox = viewBox;
		Drawing = drawing;
		Enhanced = enhanced;
		ElementRules = elementRules;
	}

	internal GanttDrawing Drawing { get; }

	/// <summary>The enhanced layout's drawing, beside an empty <see cref="Drawing"/>, or <c>null</c> for mermaid.js's.</summary>
	internal GanttEnhancedDrawing? Enhanced { get; }

	/// <summary>The time scale the bars are placed by, the left padding the chart adds to it, and the span the today marker runs down.</summary>
	internal GanttTimeAxis? Time { get; init; }

	/// <summary>The db's section names in order, which number the sections an animation names.</summary>
	internal IReadOnlyList<string> Sections { get; init; } = [];

	/// <summary>The rule of the today marker's style, which mermaid.js writes as the line's <c>style</c> attribute.</summary>
	internal override IReadOnlyList<CssRule> ElementRules { get; }
}

/// <summary>The parts of a gantt chart, each list in the order mermaid.js appends its elements.</summary>
internal sealed class GanttDrawing(
	IReadOnlyList<GanttExcludeRange> excludes,
	GanttAxis bottomAxis,
	GanttAxis? topAxis,
	IReadOnlyList<GanttBand> bands,
	IReadOnlyList<GanttBar> bars,
	IReadOnlyList<GanttSectionTitle> sectionTitles,
	GanttTodayLine? today,
	GanttTitle title)
{
	public static GanttDrawing Empty { get; } = new([], new GanttAxis(false, 0, 0, 0, "", []), null, [], [], [], null, new GanttTitle("", 0, 0, default));

	public IReadOnlyList<GanttExcludeRange> Excludes { get; } = excludes;

	public GanttAxis BottomAxis { get; } = bottomAxis;

	public GanttAxis? TopAxis { get; } = topAxis;

	public IReadOnlyList<GanttBand> Bands { get; } = bands;

	public IReadOnlyList<GanttBar> Bars { get; } = bars;

	public IReadOnlyList<GanttSectionTitle> SectionTitles { get; } = sectionTitles;

	public GanttTodayLine? Today { get; } = today;

	public GanttTitle Title { get; } = title;
}

/// <summary>Where a time is drawn: the scale's place of it plus <see cref="Left"/>, between <see cref="Top"/> and <see cref="Bottom"/>.</summary>
internal sealed class GanttTimeAxis(GanttTimeScale scale, double left, double top, double bottom)
{
	public GanttTimeScale Scale { get; } = scale;

	public double Left { get; } = left;

	public double Top { get; } = top;

	public double Bottom { get; } = bottom;

	/// <summary>The place of <paramref name="time"/>, without the scale's rounding, so a playhead moves smoothly.</summary>
	public double X(double time)
	{
		var span = Scale.DomainEnd - Scale.DomainStart;
		var t = span != 0 ? (time - Scale.DomainStart) / span : 0.5;
		return Left + Scale.RangeStart + ((Scale.RangeEnd - Scale.RangeStart) * t);
	}
}

/// <summary>A run of excluded days: <c>drawExcludeDays</c>'s rect.</summary>
internal sealed class GanttExcludeRange(string id, double x, double y, double width, double height)
{
	public string Id { get; } = id;

	public double X { get; } = x;

	public double Y { get; } = y;

	public double Width { get; } = width;

	public double Height { get; } = height;
}

/// <summary>
/// A d3 axis of the time scale, in a <c>g.grid</c> at <see cref="TranslateX"/>, <see cref="TranslateY"/>. Its ticks'
/// lines are <see cref="TickSize"/> long, toward the chart.
/// </summary>
internal sealed class GanttAxis(bool top, double translateX, double translateY, double tickSize, string domain, IReadOnlyList<GanttTick> ticks)
{
	/// <summary>Whether it is <c>axisTop</c>, whose labels are above its line.</summary>
	public bool Top { get; } = top;

	public double TranslateX { get; } = translateX;

	public double TranslateY { get; } = translateY;

	public double TickSize { get; } = tickSize;

	/// <summary>The <c>d</c> of the axis's <c>path.domain</c>.</summary>
	public string Domain { get; } = domain;

	public IReadOnlyList<GanttTick> Ticks { get; } = ticks;
}

internal sealed class GanttTick(double x, string label)
{
	/// <summary>The tick's place along the axis, with d3's half-pixel offset.</summary>
	public double X { get; } = x;

	public string Label { get; } = label;
}

/// <summary>A section's background row behind its tasks: a <c>rect.section</c>.</summary>
internal sealed class GanttBand(double y, double width, double height, string @class)
{
	public double Y { get; } = y;

	public double Width { get; } = width;

	public double Height { get; } = height;

	public string Class { get; } = @class;
}

/// <summary>
/// A task's bar and its text. A milestone's bar is turned 45 degrees and scaled by 0.8 about
/// <see cref="CenterX"/>, <see cref="CenterY"/>, as the <c>.milestone</c> rule's <c>transform</c> turns it about the
/// bar's <c>transform-origin</c>.
/// </summary>
internal sealed class GanttBar(
	GanttDbTask task,
	string id,
	double x,
	double y,
	double width,
	double height,
	double centerX,
	double centerY,
	string @class,
	GanttBarText text)
{
	public GanttDbTask Task { get; } = task;

	public string Id { get; } = id;

	public double X { get; } = x;

	public double Y { get; } = y;

	public double Width { get; } = width;

	public double Height { get; } = height;

	public double CenterX { get; } = centerX;

	public double CenterY { get; } = centerY;

	public string Class { get; } = @class;

	public GanttBarText Text { get; } = text;
}

/// <summary>A task's text, with the box Chromium gives it in the style the stylesheet sets.</summary>
internal sealed class GanttBarText(string id, string text, double x, double y, double fontSize, string @class, GanttBox box)
{
	public string Id { get; } = id;

	public string Text { get; } = text;

	public double X { get; } = x;

	public double Y { get; } = y;

	public double FontSize { get; } = fontSize;

	public string Class { get; } = @class;

	public GanttBox Box { get; } = box;
}

/// <summary>A section's title, one <c>tspan</c> per line, the first <see cref="Dy"/> ems above <see cref="Y"/>.</summary>
internal sealed class GanttSectionTitle(string name, IReadOnlyList<string> rows, double y, double dy, string fontSize, string @class, GanttBox box)
{
	public string Name { get; } = name;

	public IReadOnlyList<string> Rows { get; } = rows;

	public double Y { get; } = y;

	public double Dy { get; } = dy;

	public string FontSize { get; } = fontSize;

	public string Class { get; } = @class;

	public GanttBox Box { get; } = box;
}

/// <summary>The today marker's line, with the class of its style's rule when the chart gives one.</summary>
internal sealed class GanttTodayLine(double x, double y1, double y2, string? styleClass)
{
	public double X { get; } = x;

	public double Y1 { get; } = y1;

	public double Y2 { get; } = y2;

	public string? StyleClass { get; } = styleClass;
}

/// <summary>The chart's <c>text.titleText</c>, empty when the chart has no title.</summary>
internal sealed class GanttTitle(string text, double x, double y, GanttBox box)
{
	public string Text { get; } = text;

	public double X { get; } = x;

	public double Y { get; } = y;

	public GanttBox Box { get; } = box;
}

/// <summary>A box in the SVG's user units.</summary>
internal readonly struct GanttBox(double x, double y, double width, double height)
{
	public double X { get; } = x;

	public double Y { get; } = y;

	public double Width { get; } = width;

	public double Height { get; } = height;
}
