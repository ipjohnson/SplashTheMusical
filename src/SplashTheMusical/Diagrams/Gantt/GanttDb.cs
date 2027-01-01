using SplashTheMusical.Diagrams.State;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Gantt;

/// <summary>
/// The port of <c>ganttDb.js</c> at mermaid 12.3.0: the statements of a <see cref="GanttDocument"/> applied in order,
/// and <c>getTasks</c>, which resolves each task's start and end. A start or an end that names no known task, and a
/// date the format reads without a year, a month or a day, take the missing part from <c>now</c>, the time the chart
/// is drawn at, which the caller passes. Times are <see cref="JsDate"/> times in UTC, and <c>null</c> is JavaScript's
/// <c>undefined</c>.
/// </summary>
internal sealed class GanttDb
{
	private static readonly string[] TagNames = BuildTagNames();

	private static string[] BuildTagNames() => ["active", "done", "crit", "milestone", "vert"];

	private readonly List<GanttDbTask> _tasks = [];
	private readonly Dictionary<string, int> _positions = new(StringComparer.Ordinal);
	private readonly List<string> _sections = [];
	private readonly List<string> _excludes = [];
	private readonly List<string> _includes = [];
	private readonly Dictionary<string, string> _links = new(StringComparer.Ordinal);
	private readonly string _dateFormat;
	private readonly bool _inclusiveEndDates;
	private readonly DayOfWeek _weekendStart;
	private readonly double _now;
	private int _taskCount;

	private GanttDb(GanttDocument document, double now)
	{
		_now = now;
		_dateFormat = document.DateFormat ?? "";
		_inclusiveEndDates = document.InclusiveEndDates;
		_weekendStart = document.WeekendStart ?? DayOfWeek.Saturday;
		var title = document.DiagramTitle ?? document.Title ?? "";
		Title = StateLexer.TrimStart(title).ToString();
		foreach (var excludes in document.Excludes)
		{
			MergeTokens(_excludes, excludes);
		}

		foreach (var includes in document.Includes)
		{
			MergeTokens(_includes, includes);
		}

		var section = "";
		string? lastId = null;
		var order = 0;
		foreach (var statement in document.Statements)
		{
			switch (statement)
			{
				case GanttSection s:
					section = s.Name;
					_sections.Add(s.Name);
					break;
				case GanttTask task:
					lastId = AddTask(section, task, lastId, ref order);
					break;
				case GanttClick click:
					Click(click);
					break;
			}
		}
	}

	/// <summary>The title statement's text, or the front matter's, without the space at its start.</summary>
	public string Title { get; }

	/// <summary><c>getSections</c>: each section statement's name, in order.</summary>
	public IReadOnlyList<string> Sections => _sections;

	/// <summary><c>getTasks</c>'s tasks once <see cref="Resolve"/> has compiled them.</summary>
	public IReadOnlyList<GanttDbTask> Tasks => _tasks;

	/// <summary><c>getExcludes</c>: the words of every <c>excludes</c> statement in lower case, each once.</summary>
	public IReadOnlyList<string> Excludes => _excludes;

	/// <summary><c>getIncludes</c>, as <see cref="Excludes"/>.</summary>
	public IReadOnlyList<string> Includes => _includes;

	/// <summary><c>getLinks</c>: the URL of each task id a <c>click … href</c> reached.</summary>
	public IReadOnlyDictionary<string, string> Links => _links;

	/// <summary>
	/// Applies the document's statements and runs <c>getTasks</c> once, at most eleven passes of <c>compileTasks</c>.
	/// </summary>
	/// <exception cref="GanttScriptException">The db throws, as on a start that is no date, which mermaid.js reports as the chart's error.</exception>
	public static GanttDb Resolve(GanttDocument document, double now)
	{
		ArgumentNullException.ThrowIfNull(document);
		var db = new GanttDb(document, now);
		var allProcessed = db.CompileTasks();
		for (var i = 0; !allProcessed && i < 10; i++)
		{
			allProcessed = db.CompileTasks();
		}

		return db;
	}

	/// <summary>
	/// <see cref="Resolve"/>, with a <see cref="GanttScriptException"/> turned into the diagnostic of mermaid.js's
	/// error, which <c>render</c> throws.
	/// </summary>
	/// <exception cref="MermaidParseException">The db throws.</exception>
	public static GanttDb ResolveOrRefuse(GanttDocument document, double now)
	{
		try
		{
			return Resolve(document, now);
		}
		catch (GanttScriptException e)
		{
			throw new MermaidParseException(new MermaidDiagnostic(DiagnosticSeverity.Error, e.Message, 0, 0));
		}
	}

	private static void MergeTokens(List<string> existing, string text)
	{
		var lower = text.ToLowerInvariant();
		var at = 0;
		while (at < lower.Length)
		{
			while (at < lower.Length && (lower[at] == ',' || PreambleParser.IsSpace(lower[at])))
			{
				at++;
			}

			var end = at;
			while (end < lower.Length && lower[end] != ',' && !PreambleParser.IsSpace(lower[end]))
			{
				end++;
			}

			if (end > at)
			{
				var token = lower[at..end];
				if (!existing.Contains(token))
				{
					existing.Add(token);
				}
			}

			at = end;
		}
	}

	/// <summary><c>addTask</c> with <c>parseData</c>: the tags and the items of the data, and the id.</summary>
	private string? AddTask(string section, GanttTask statement, string? lastId, ref int order)
	{
		var items = new List<string>(statement.Data.Split(','));
		var task = new GanttDbTask(section, statement.Name) { PreviousTaskId = lastId, Annotations = statement.Annotations };
		var found = true;
		while (found)
		{
			found = false;
			foreach (var tag in TagNames)
			{
				if (items.Count == 0)
				{
					throw new GanttScriptException("Cannot read properties of undefined (reading 'match')");
				}

				if (StateLexer.Trim(items[0]).SequenceEqual(tag))
				{
					task.SetTag(tag);
					items.RemoveAt(0);
					found = true;
				}
			}
		}

		for (var i = 0; i < items.Count; i++)
		{
			items[i] = StateLexer.Trim(items[i]).ToString();
		}

		switch (items.Count)
		{
			case 1:
				task.Id = NextId();
				task.StartKind = GanttStartKind.PreviousTaskEnd;
				task.EndData = items[0];
				break;
			case 2:
				task.Id = NextId();
				task.StartKind = GanttStartKind.StartDate;
				task.StartData = items[0];
				task.EndData = items[1];
				break;
			case 3:
				task.Id = items[0];
				task.StartKind = GanttStartKind.StartDate;
				task.StartData = items[1];
				task.EndData = items[2];
				break;
		}

		if (task.Vert)
		{
			task.Order = -1;
		}
		else
		{
			task.Order = order++;
		}

		_tasks.Add(task);
		var key = task.Id ?? "undefined";
		if (key != "__proto__")
		{
			_positions[key] = _tasks.Count - 1;
		}

		return task.Id;
	}

	private string NextId()
	{
		_taskCount++;
		return string.Concat("task", JsNumber.ToString(_taskCount));
	}

	/// <summary><c>setClickEvent</c> and <c>setLink</c>, which reach only the tasks before the statement.</summary>
	private void Click(GanttClick click)
	{
		if (click.Callback is not null)
		{
			AddClass(click.Ids, "clickable");
		}

		if (click.Href is { } href)
		{
			foreach (var id in click.Ids.Split(','))
			{
				if (FindTask(id) is not null)
				{
					_links[id] = href;
				}
			}

			AddClass(click.Ids, "clickable");
		}
	}

	private void AddClass(string ids, string className)
	{
		foreach (var id in ids.Split(','))
		{
			var task = FindTask(id);
			task?.Classes.Add(className);
		}
	}

	/// <summary><c>findTaskById</c>: the last task with the id.</summary>
	public GanttDbTask? FindTask(string? id) =>
		_positions.TryGetValue(id ?? "undefined", out var position) ? _tasks[position] : null;

	private bool CompileTasks()
	{
		var allProcessed = true;
		foreach (var task in _tasks)
		{
			CompileTask(task);
			allProcessed = allProcessed && task.Processed;
		}

		return allProcessed;
	}

	private void CompileTask(GanttDbTask task)
	{
		switch (task.StartKind)
		{
			case GanttStartKind.PreviousTaskEnd:
				{
					var previous = FindTask(task.PreviousTaskId)
						?? throw new GanttScriptException("Cannot read properties of undefined (reading 'endTime')");
					task.StartTime = previous.EndTime;
					break;
				}

			case GanttStartKind.StartDate:
				if (StartDate(task) is { } start)
				{
					task.StartTime = start;
				}

				break;
			default:
				throw new GanttScriptException("Cannot read properties of undefined (reading 'type')");
		}

		if (task.StartTime is { } startTime)
		{
			task.EndTime = EndDate(startTime, task.EndData!);
			if (task.EndTime is not null)
			{
				task.Processed = true;
				task.ManualEndTime = !double.IsNaN(GanttDayjs.ParseStrict(task.EndData!, "YYYY-MM-DD", _now));
				CheckTaskDates(task);
			}
		}
	}

	/// <summary><c>getStartDate</c>, which also keeps the tasks that an <c>after</c> names.</summary>
	private double? StartDate(GanttDbTask waiting)
	{
		var str = StateLexer.Trim(waiting.StartData!).ToString();
		var format = StateLexer.Trim(_dateFormat).ToString();
		if (format is "x" or "X" && str.Length > 0 && str.AsSpan().IndexOfAnyExceptInRange('0', '9') < 0)
		{
			return JsDate.TimeClip(JsDate.ToNumber(str));
		}

		if (References(str, "after") is { } afterIds)
		{
			waiting.After = afterIds;
			GanttDbTask? latest = null;
			foreach (var id in afterIds)
			{
				var task = FindTask(id);
				if (task is null)
				{
					continue;
				}

				if (latest is null || Greater(task.EndTime, latest.EndTime))
				{
					latest = task;
				}
			}

			return latest is not null ? latest.EndTime : Today();
		}

		var date = GanttDayjs.ParseStrict(str, format, _now);
		if (!double.IsNaN(date))
		{
			return date;
		}

		var parsed = JsDate.Parse(str);
		if (double.IsNaN(parsed) || JsDate.Year(parsed) < -10000 || JsDate.Year(parsed) > 10000)
		{
			throw new GanttScriptException("Invalid date:" + str);
		}

		return parsed;
	}

	/// <summary><c>getEndDate</c>.</summary>
	private double? EndDate(double previous, string text)
	{
		var str = StateLexer.Trim(text).ToString();
		if (References(str, "until") is { } untilIds)
		{
			GanttDbTask? earliest = null;
			foreach (var id in untilIds)
			{
				var task = FindTask(id);
				if (task is null)
				{
					continue;
				}

				if (earliest is null || Greater(earliest.StartTime, task.StartTime))
				{
					earliest = task;
				}
			}

			return earliest is not null ? earliest.StartTime : Today();
		}

		var date = GanttDayjs.ParseStrict(str, StateLexer.Trim(_dateFormat).ToString(), _now);
		if (!double.IsNaN(date))
		{
			return _inclusiveEndDates ? GanttDayjs.Add(date, 1, "d") : date;
		}

		var end = previous;
		if (ParseDuration(str) is { } duration)
		{
			var next = GanttDayjs.Add(end, duration.Value, duration.Unit);
			if (!double.IsNaN(next))
			{
				end = next;
			}
		}

		return end;
	}

	/// <summary>JavaScript's <c>a &gt; b</c> of two dates, false when either is <c>undefined</c>.</summary>
	private static bool Greater(double? a, double? b) => a is { } x && b is { } y && x > y;

	/// <summary>Today at midnight, when an <c>after</c> or <c>until</c> names no known task.</summary>
	private double Today() => JsDate.MakeDate(JsDate.Day(_now), 0);

	/// <summary>
	/// The ids of <c>/^keyword\s+(?&lt;ids&gt;[\d\w- ]+)/</c>, split at spaces, or <c>null</c> when the text does not
	/// start so.
	/// </summary>
	private static List<string>? References(string text, string keyword)
	{
		if (!text.StartsWith(keyword, StringComparison.Ordinal))
		{
			return null;
		}

		var at = keyword.Length;
		var spaceEnd = at;
		while (spaceEnd < text.Length && PreambleParser.IsSpace(text[spaceEnd]))
		{
			spaceEnd++;
		}

		if (spaceEnd == at)
		{
			return null;
		}

		var ids = new List<string>();
		if (!IsIdChar(text, spaceEnd))
		{
			// \s+ gives a space back to the group, which then holds only spaces, or the text does not match.
			return text.AsSpan(at + 1, spaceEnd - at - 1).Contains(' ') ? ids : null;
		}

		var end = spaceEnd;
		while (IsIdChar(text, end))
		{
			end++;
		}

		foreach (var id in text[spaceEnd..end].Split(' '))
		{
			if (id.Length > 0)
			{
				ids.Add(id);
			}
		}

		return ids;
	}

	private static bool IsIdChar(string text, int at) => at < text.Length && (char.IsAsciiLetterOrDigit(text[at]) || text[at] is '_' or '-' or ' ');

	/// <summary><c>parseDuration</c>: <c>/^(\d+(?:\.\d+)?)([Mdhmswy]|ms)$/</c> on the trimmed text.</summary>
	internal static (double Value, string Unit)? ParseDuration(string text)
	{
		var str = StateLexer.Trim(text);
		var at = 0;
		while (at < str.Length && char.IsAsciiDigit(str[at]))
		{
			at++;
		}

		if (at == 0)
		{
			return null;
		}

		if (at + 1 < str.Length && str[at] == '.' && char.IsAsciiDigit(str[at + 1]))
		{
			at++;
			while (at < str.Length && char.IsAsciiDigit(str[at]))
			{
				at++;
			}
		}

		var unit = str[at..];
		if (unit is not ("M" or "d" or "h" or "m" or "s" or "w" or "y" or "ms"))
		{
			return null;
		}

		return (JsDate.ToNumber(str[..at]), unit.ToString());
	}

	/// <summary><c>checkTaskDates</c>: an end that a duration gives moves on past each excluded day.</summary>
	private void CheckTaskDates(GanttDbTask task)
	{
		if (_excludes.Count > 0 && !task.ManualEndTime)
		{
			(task.EndTime, task.RenderEndTime) = PastExcluded(task.StartTime!.Value, task.EndTime!.Value);
		}
	}

	/// <summary>The end moved on past each excluded day, and the end before the days it moved last, or <c>null</c>.</summary>
	private (double End, double? RenderEnd) PastExcluded(double startTime, double end)
	{
		var start = GanttDayjs.Add(startTime, 1, "d");
		var invalid = false;
		double? renderEnd = null;
		var maxEnd = GanttDayjs.Add(end, 10000, "d");
		while (start <= end)
		{
			if (!invalid)
			{
				renderEnd = end;
			}

			invalid = IsInvalidDate(start);
			if (invalid)
			{
				end = GanttDayjs.Add(end, 1, "d");
				if (end > maxEnd)
				{
					throw new GanttScriptException("Failed to find a valid date that was not excluded by `excludes` after 10,000 iterations.");
				}
			}

			start = GanttDayjs.Add(start, 1, "d");
		}

		return (end, renderEnd);
	}

	/// <summary>
	/// The end that <paramref name="text"/>, a duration or a date, would give a task that starts at
	/// <paramref name="start"/>, as <see cref="GanttDbTask.EndTime"/> and <see cref="GanttDbTask.RenderEndTime"/>, or
	/// <c>null</c> when it is neither. Its date is read as an end of the chart is, so the two can be compared.
	/// </summary>
	public (double End, double? RenderEnd)? EndOf(double start, string text)
	{
		var date = ParseDate(text, _dateFormat, _now);
		double end;
		if (!double.IsNaN(date))
		{
			end = _inclusiveEndDates ? GanttDayjs.Add(date, 1, "d") : date;
		}
		else if (ParseDuration(text) is { } duration)
		{
			end = GanttDayjs.Add(start, duration.Value, duration.Unit);
		}
		else
		{
			return null;
		}

		return !double.IsFinite(end) ? null
			: _excludes.Count == 0 || !double.IsNaN(GanttDayjs.ParseStrict(text, "YYYY-MM-DD", _now)) ? (end, null)
			: PastExcluded(start, end);
	}

	/// <summary>The time of a date in the chart's <c>dateFormat</c>, read as a start of the chart is, or <c>null</c>.</summary>
	public double? TimeOf(string text)
	{
		// A start of digits counts milliseconds in both formats, as StartDate reads it.
		var time = StateLexer.Trim(_dateFormat) is "x" or "X" && text.Length > 0 && text.AsSpan().IndexOfAnyExceptInRange('0', '9') < 0
			? JsDate.TimeClip(JsDate.ToNumber(text))
			: ParseDate(text, _dateFormat, _now);
		return double.IsFinite(time) ? time : null;
	}

	/// <summary>A date in <paramref name="dateFormat"/>, or in <c>YYYY-MM-DD</c> for a chart that sets none, or NaN.</summary>
	/// <exception cref="GanttScriptException">The format holds a token that no date can be read with.</exception>
	internal static double ParseDate(string text, string? dateFormat, double now)
	{
		var format = StateLexer.Trim(dateFormat ?? "").ToString();
		return GanttDayjs.ParseStrict(text, format.Length > 0 ? format : "YYYY-MM-DD", now);
	}

	/// <summary>Whether <paramref name="data"/>, a task's text after its colon, starts with tags of which one is <paramref name="tag"/>.</summary>
	internal static bool HasTag(string data, string tag)
	{
		foreach (var item in data.Split(','))
		{
			var trimmed = StateLexer.Trim(item).ToString();
			if (trimmed == tag)
			{
				return true;
			}

			if (Array.IndexOf(TagNames, trimmed) < 0)
			{
				return false;
			}
		}

		return false;
	}

	/// <summary><c>isInvalidDate</c>: whether the excludes leave the day out and the includes do not keep it.</summary>
	public bool IsInvalidDate(double date)
	{
		var formatted = GanttDayjs.Format(date, StateLexer.Trim(_dateFormat).ToString());
		var dateOnly = GanttDayjs.Format(date, "YYYY-MM-DD");
		if (_includes.Contains(formatted) || _includes.Contains(dateOnly))
		{
			return false;
		}

		var weekday = GanttDayjs.IsoWeekday(date);
		var weekendStart = _weekendStart == DayOfWeek.Friday ? 5 : 6;
		if (_excludes.Contains("weekends") && (weekday == weekendStart || weekday == weekendStart + 1))
		{
			return true;
		}

		if (_excludes.Contains(GanttDayjs.Format(date, "dddd").ToLowerInvariant()))
		{
			return true;
		}

		return _excludes.Contains(formatted) || _excludes.Contains(dateOnly);
	}
}

/// <summary>How the db finds a task's start.</summary>
internal enum GanttStartKind
{
	/// <summary>The data has more than three items, so the db has no start, and <c>compileTask</c> throws.</summary>
	None,

	/// <summary>One item: the end of the task before it.</summary>
	PreviousTaskEnd,

	/// <summary>Two or three items: <c>getStartDate</c> of the item before the end.</summary>
	StartDate,
}

/// <summary>A task of the db's <c>rawTasks</c>.</summary>
internal sealed class GanttDbTask(string section, string name)
{
	public string Section { get; } = section;

	public string Name { get; } = name;

	/// <summary>The id the data gives, <c>task</c> and a count when it gives none, or <c>null</c> with more than three items.</summary>
	public string? Id { get; set; }

	public string? PreviousTaskId { get; init; }

	/// <summary>The annotations above the task, which the db does not read.</summary>
	public IReadOnlyList<MermaidAnnotation> Annotations { get; init; } = [];

	public GanttStartKind StartKind { get; set; }

	public string? StartData { get; set; }

	public string? EndData { get; set; }

	/// <summary>The ids its start names with <c>after</c>, or <c>null</c>. An id may name no task.</summary>
	public List<string>? After { get; set; }

	public double? StartTime { get; set; }

	public double? EndTime { get; set; }

	/// <summary>The end before the days the excludes add, which the renderer draws, or <c>null</c>.</summary>
	public double? RenderEndTime { get; set; }

	/// <summary>Whether the end is a <c>YYYY-MM-DD</c> date, which the excludes do not move.</summary>
	public bool ManualEndTime { get; set; }

	public bool Processed { get; set; }

	public bool Active { get; private set; }

	public bool Done { get; private set; }

	public bool Crit { get; private set; }

	public bool Milestone { get; private set; }

	public bool Vert { get; private set; }

	/// <summary>The task's row among the tasks that are not <c>vert</c>, or -1 for a <c>vert</c> task.</summary>
	public int Order { get; set; }

	public List<string> Classes { get; } = [];

	public void SetTag(string tag)
	{
		switch (tag)
		{
			case "active":
				Active = true;
				break;
			case "done":
				Done = true;
				break;
			case "crit":
				Crit = true;
				break;
			case "milestone":
				Milestone = true;
				break;
			default:
				Vert = true;
				break;
		}
	}
}
