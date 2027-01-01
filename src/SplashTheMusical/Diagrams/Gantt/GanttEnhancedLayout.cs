using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Gantt;

/// <summary>
/// A gantt chart in the enhanced layout: a column of names at the left, and the bars at the right on one clock. Every
/// place is on the canvas.
/// </summary>
internal sealed class GanttEnhancedDrawing(FrameLayout frame, double width, double height, GanttColors colors, DiagramTones tones)
{
	public FrameLayout Frame { get; } = frame;

	public double Width { get; } = width;

	public double Height { get; } = height;

	public GanttColors Colors { get; } = colors;

	/// <summary>What the numbered marks are drawn in.</summary>
	public DiagramTones Tones { get; } = tones;

	/// <summary>The days that do not count, behind everything else.</summary>
	public List<ShapeBox> Bands { get; } = [];

	/// <summary>The lines of the clock and between the rows.</summary>
	public List<GanttRule> Rules { get; } = [];

	/// <summary>The line from the end of a task to each task that waits for it.</summary>
	public List<GanttWait> Waits { get; } = [];

	/// <summary>What was planned, behind the bars.</summary>
	public List<GanttPlan> Plans { get; } = [];

	/// <summary>Today or the day of <c>@asof</c>, and the <c>vert</c> tasks, each a line over all rows.</summary>
	public List<GanttMarker> Markers { get; } = [];

	public List<GanttEnhancedBar> Bars { get; } = [];

	/// <summary>The texts, in front of everything else, each group those of one task, section or marker, or of the clock.</summary>
	public List<GanttTexts> Texts { get; } = [];

	/// <summary>Where the times of the clock stand on the canvas, or <c>null</c> for a chart with no time.</summary>
	public GanttClockPlace? Clock { get; set; }

	/// <summary>What an animation finds of each task and section, by its animation id.</summary>
	public Dictionary<string, GanttPlace> Places { get; } = new(StringComparer.Ordinal);
}

/// <summary>The clock on the canvas, with the rows that a playhead runs down.</summary>
internal sealed class GanttClockPlace(GanttClock clock, double left, double top, double bottom)
{
	public double Top { get; } = top;

	public double Bottom { get; } = bottom;

	public double X(double time) => left + clock.X(time);
}

/// <summary>Where a task or a section stands, for the actions of an animation.</summary>
/// <param name="task">The task, or <c>null</c> for a section.</param>
/// <param name="shape">The bar, the diamond, or the text of what has neither, which a ring and a badge stand around.</param>
/// <param name="anchor">The shape with the texts beside it, which a leader ends at.</param>
/// <param name="box">All of it, with its name.</param>
internal sealed class GanttPlace(GanttDbTask? task, ShapeBounds shape, ShapeBounds anchor, ShapeBounds box)
{
	public GanttDbTask? Task { get; } = task;

	public ShapeBounds Shape { get; } = shape;

	public ShapeBounds Anchor { get; } = anchor;

	public ShapeBounds Box { get; } = box;

	/// <summary>The bar, or <c>null</c> for what has none.</summary>
	public GanttEnhancedBar? Bar { get; init; }
}

/// <summary>The texts that belong together, with what is drawn under and beside them.</summary>
/// <param name="element">The animation id of the element they are a part of, or <c>null</c> for texts that no animation names.</param>
/// <param name="task">The id of the task they belong to, or <c>null</c>.</param>
internal sealed class GanttTexts(string? element, string? task)
{
	public string? Element { get; } = element;

	public string? Task { get; } = task;

	/// <summary>The box a scale is about, for the texts that are all an element draws.</summary>
	public ShapeBounds? Extent { get; set; }

	/// <summary>The background under a text that a line would cross.</summary>
	public List<ShapeBox> Plates { get; } = [];

	/// <summary>The sign of a critical task.</summary>
	public List<GanttSign> Signs { get; } = [];

	public List<GanttLabel> Labels { get; } = [];

	/// <summary>The numbers of the notes that the frame holds.</summary>
	public List<GanttMark> Marks { get; } = [];
}

/// <summary>What the enhanced layout draws in, each as <c>#rrggbb</c>.</summary>
internal sealed class GanttColors
{
	public required string Background { get; init; }

	public required string Text { get; init; }

	/// <summary>The text of the clock.</summary>
	public required string Quiet { get; init; }

	/// <summary>The lines of the clock and between the tasks.</summary>
	public required string Grid { get; init; }

	/// <summary>The lines between the sections and between the heads of the clock.</summary>
	public required string Rule { get; init; }

	public required string Band { get; init; }

	public required string Wait { get; init; }

	/// <summary>The outline of a plan.</summary>
	public required string Plan { get; init; }

	public required string Today { get; init; }

	public required string TodayText { get; init; }

	public required string Marker { get; init; }

	public required string MarkerText { get; init; }

	/// <summary>The sign of a critical task on the background.</summary>
	public required TonePaint Critical { get; init; }
}

/// <summary>A box by its edges.</summary>
internal readonly struct ShapeBox(double left, double top, double right, double bottom)
{
	public double Left { get; } = left;

	public double Top { get; } = top;

	public double Right { get; } = right;

	public double Bottom { get; } = bottom;
}

/// <summary>A straight line of the clock or between two rows.</summary>
internal readonly struct GanttRule(double x1, double y1, double x2, double y2, bool strong)
{
	public double X1 { get; } = x1;

	public double Y1 { get; } = y1;

	public double X2 { get; } = x2;

	public double Y2 { get; } = y2;

	public bool Strong { get; } = strong;
}

/// <summary>A line with two bends at most, from a task's end to the start of one that waits for it, where its arrow is.</summary>
/// <param name="task">The id of the task that waits.</param>
internal sealed class GanttWait(string? task, List<(double X, double Y)> points)
{
	public string? Task { get; } = task;

	public List<(double X, double Y)> Points { get; } = points;
}

/// <summary>A line down all rows, at a time the source or the render names.</summary>
/// <param name="task">The id of the <c>vert</c> task, or <c>null</c> for today.</param>
internal sealed class GanttMarker(string? id, string? task, double x, double top, double bottom, bool today, string? styleClass)
{
	public string? Id { get; } = id;

	public string? Task { get; } = task;

	public double X { get; } = x;

	public double Top { get; } = top;

	public double Bottom { get; } = bottom;

	public bool Today { get; } = today;

	/// <summary>The class of the rule of the chart's <c>todayMarker</c> style, or <c>null</c>.</summary>
	public string? StyleClass { get; } = styleClass;
}

/// <summary>A task on the clock: a bar, or a diamond for a milestone.</summary>
internal sealed class GanttEnhancedBar(GanttDbTask task, string id, ShapeBox box, string fill, string outline)
{
	public GanttDbTask Task { get; } = task;

	public string Id { get; } = id;

	public ShapeBox Box { get; } = box;

	public string Fill { get; } = fill;

	public string Outline { get; } = outline;

	/// <summary>The hatch of a task that is a wait, or <c>null</c>.</summary>
	public TonePaint? Wait { get; init; }

	/// <summary>How much of the bar is filled, from 0 to 1.</summary>
	public double Progress { get; init; }

	/// <summary>The colour of the filled part, or <c>null</c> without one.</summary>
	public string? ProgressFill { get; init; }
}

/// <summary>What was planned: an outline around the planned length of a bar, or around the planned place of a milestone.</summary>
internal readonly struct GanttPlan(string? task, ShapeBox box, bool milestone)
{
	public string? Task { get; } = task;

	public ShapeBox Box { get; } = box;

	public bool Milestone { get; } = milestone;
}

/// <summary>The number of a note, by its middle.</summary>
internal readonly struct GanttMark(int number, double x, double y)
{
	public int Number { get; } = number;

	public double X { get; } = x;

	public double Y { get; } = y;
}

/// <summary>The sign of a critical task, by its middle.</summary>
internal readonly struct GanttSign(double x, double y, TonePaint paint)
{
	public double X { get; } = x;

	public double Y { get; } = y;

	public TonePaint Paint { get; } = paint;
}

/// <summary>What a text of the chart is, which its class tells.</summary>
internal enum GanttLabelKind
{
	Head,
	Tick,
	Section,
	Task,
	Owner,

	/// <summary>A milestone's date, with its progress and its difference to the plan.</summary>
	Date,

	/// <summary>A task's progress and its difference to the plan.</summary>
	Values,
	Note,
	Marker,
}

/// <summary>A text of one line or more, each centred on its own middle.</summary>
/// <param name="middle">The middle of the first line.</param>
/// <param name="taskId">The id of the bar's element that the text names, or <c>null</c>.</param>
internal sealed class GanttLabel(GanttLabelKind kind, List<string> lines, double x, double middle, string color, string? taskId = null)
{
	public GanttLabelKind Kind { get; } = kind;

	public List<string> Lines { get; } = lines;

	public double X { get; } = x;

	public double Middle { get; } = middle;

	public string Color { get; } = color;

	public string? TaskId { get; } = taskId;
}
