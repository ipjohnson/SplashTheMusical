namespace SplashTheMusical.Diagrams.Gantt;

/// <summary>
/// A gantt chart: the settings of <c>gantt.jison</c>'s statements and its sections, tasks and <c>click</c> statements
/// in source order. mermaid.js's db reads the settings only once the whole text has parsed, so a setting holds the
/// last statement's value, and <see cref="Excludes"/> and <see cref="Includes"/> hold every statement's. A task keeps
/// its data as written, and <see cref="GanttDb"/> resolves the dates as the db does. Text keeps entity codes such as
/// <c>#quot;</c> as written, and each value keeps the space around it that the grammar's token holds.
/// </summary>
public sealed class GanttDocument : MermaidDocument
{
	public override string DiagramType => "gantt";

	/// <summary>The text after <c>title</c> and one space, of the last <c>title</c> statement, or <c>null</c>.</summary>
	public string? DiagramTitle { get; set; }

	/// <summary>The dayjs format after <c>dateFormat</c> and one space, or <c>null</c>. The db trims it.</summary>
	public string? DateFormat { get; set; }

	/// <summary>The d3 time format after <c>axisFormat</c> and one space, or <c>null</c>.</summary>
	public string? AxisFormat { get; set; }

	/// <summary>The interval after <c>tickInterval</c> and one space, such as <c>1week</c>, or <c>null</c>.</summary>
	public string? TickInterval { get; set; }

	/// <summary>The text after <c>todayMarker</c> and one space, <c>off</c> or a style, or <c>null</c>.</summary>
	public string? TodayMarker { get; set; }

	/// <summary>Whether the chart has <c>inclusiveEndDates</c>, which makes an end date include its day.</summary>
	public bool InclusiveEndDates { get; set; }

	/// <summary>The day of <c>weekday monday</c> and the other days, which starts the axis's weeks, or <c>null</c>.</summary>
	public DayOfWeek? Weekday { get; set; }

	/// <summary>The day of <c>weekend friday</c> or <c>weekend saturday</c>, which starts the excluded weekend, or <c>null</c>.</summary>
	public DayOfWeek? WeekendStart { get; set; }

	/// <summary>The text after <c>excludes</c> and one space, of each <c>excludes</c> statement in order.</summary>
	public List<string> Excludes { get; init; } = [];

	/// <summary>The text after <c>includes</c> and one space, of each <c>includes</c> statement in order.</summary>
	public List<string> Includes { get; init; } = [];

	/// <summary>
	/// The sections, tasks and <c>click</c> statements in source order. A task belongs to the section before it, or to
	/// the empty section when none is. A <c>click</c> only reaches the tasks before it.
	/// </summary>
	public List<GanttStatement> Statements { get; init; } = [];
}

/// <summary>A section, a task or a <c>click</c> statement of a gantt chart.</summary>
public abstract class GanttStatement
{
	/// <summary>
	/// The annotations above the statement, such as <c>%% @owner Ada</c>, in source order. A write puts them above it again.
	/// </summary>
	public IReadOnlyList<MermaidAnnotation> Annotations { get; set; } = [];
}

/// <summary><c>section name</c>, which the tasks after it belong to.</summary>
public sealed class GanttSection : GanttStatement
{
	public GanttSection(string name)
	{
		ArgumentException.ThrowIfNullOrEmpty(name);
		Name = name;
	}

	/// <summary>The text after <c>section</c> and one space.</summary>
	public string Name { get; }
}

/// <summary>
/// <c>name :data</c>: a task. The data is a comma-separated list the db reads: tags such as <c>done</c>, <c>active</c>,
/// <c>crit</c>, <c>milestone</c> and <c>vert</c> first, then the end, the start and the end, or the id, the start and
/// the end. A start is a date in the chart's <see cref="GanttDocument.DateFormat"/> or <c>after</c> and task ids, and
/// an end is a date, a duration such as <c>3d</c>, or <c>until</c> and task ids.
/// </summary>
public sealed class GanttTask : GanttStatement
{
	public GanttTask(string name, string data)
	{
		ArgumentException.ThrowIfNullOrEmpty(name);
		ArgumentException.ThrowIfNullOrEmpty(data);
		Name = name;
		Data = data;
	}

	/// <summary>The text before the <c>:</c>, with the space before the <c>:</c>.</summary>
	public string Name { get; }

	/// <summary>The text after the <c>:</c>.</summary>
	public string Data { get; }
}

/// <summary>
/// <c>click ids call callback(arguments)</c>, <c>click ids href "url"</c> or both: a callback or a link on the tasks of
/// the comma-separated ids.
/// </summary>
public sealed class GanttClick : GanttStatement
{
	public GanttClick(string ids)
	{
		ArgumentException.ThrowIfNullOrEmpty(ids);
		Ids = ids;
	}

	/// <summary>The comma-separated task ids after <c>click</c>.</summary>
	public string Ids { get; }

	/// <summary>The function name after <c>call</c>, up to its <c>(</c>, or <c>null</c>.</summary>
	public string? Callback { get; init; }

	/// <summary>The text between the callback's parentheses, or <c>null</c> when they hold only space.</summary>
	public string? CallbackArguments { get; init; }

	/// <summary>The URL between the quotes after <c>href</c>, or <c>null</c>.</summary>
	public string? Href { get; init; }
}
