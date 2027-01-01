using System.Globalization;
using SplashTheMusical.Animations;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.State;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Gantt;

/// <summary>
/// What an animation names on a gantt chart: each task by its id, its name or <c>task:&lt;n&gt;</c> in the order the db
/// holds them, and each section by its name or <c>section:&lt;n&gt;</c>. The plan's dates are the db's, resolved as of
/// 1970, which only a chart without dates of its own depends on.
/// </summary>
internal static class GanttAnimation
{
	public const string TaskPrefix = "task:";
	public const string SectionPrefix = "section:";

	private const string Hint = "write a task's id or name, task:<n>, task:<first>..task:<last>, a section's name, section:<n>, class:<name> or nodes";

	// The ISO 8601 forms a sweep's date is read in besides the chart's dateFormat, the first the one the expansion writes for midnight.
	private static readonly string[] IsoFormats = BuildIsoFormats();

	private static string[] BuildIsoFormats() => ["YYYY-MM-DD", "YYYY-MM-DD[T]HH:mm", "YYYY-MM-DD[T]HH:mm:ss", "YYYY-MM-DD[T]HH:mm:ss.SSS"];

	/// <summary>
	/// The id of the follower of a task or a section: its texts in the enhanced layout, which fade with it and stand still
	/// while its bar or its title is raised.
	/// </summary>
	public static string TextsId(string element) => element + "~texts";

	public static string SectionId(int index) => SectionPrefix + (index + 1).ToString(CultureInfo.InvariantCulture);

	/// <summary>The db of <paramref name="document"/> as of 1970, or <c>null</c> when its dates do not resolve.</summary>
	public static GanttDb? Db(GanttDocument document)
	{
		try
		{
			return GanttDb.Resolve(document, 0);
		}
		catch (GanttScriptException)
		{
			return null;
		}
	}

	/// <summary>The tasks with an id, in the order the db holds them, then the sections, with the plan a sweep runs along.</summary>
	public static AnimationScope Scope(GanttDocument document)
	{
		var db = Db(document);
		var elements = new List<(string, ScopeElement)>();
		var followers = new List<ScopeFollower>();
		void Add(string prefix, ScopeElement element)
		{
			elements.Add((prefix, element));
			followers.Add(new ScopeFollower(new AnimationElement(TextsId(element.Element.Id), AnimationElementKind.Node), element));
		}

		var tasks = new Dictionary<string, (double Start, double End)>(StringComparer.Ordinal);
		var start = double.PositiveInfinity;
		var end = double.NegativeInfinity;
		foreach (var task in db?.Tasks ?? [])
		{
			if (task.Id is not { } id || tasks.ContainsKey(id))
			{
				continue;
			}

			var from = task.StartTime ?? double.NaN;
			var to = task.RenderEndTime ?? task.EndTime ?? double.NaN;
			tasks[id] = (from, to);
			start = Math.Min(start, from);
			end = Math.Max(end, task.EndTime ?? double.NaN);
			Add(TaskPrefix, new ScopeElement(new AnimationElement(id, AnimationElementKind.Node), id, EntityCodes.Decode(task.Name).Trim(), null, null, task.Classes));
		}

		var sections = db?.Sections ?? [];
		for (var i = 0; i < sections.Count; i++)
		{
			Add(SectionPrefix, new ScopeElement(new AnimationElement(SectionId(i), AnimationElementKind.Group), null, sections[i].Trim(), null, null, []));
		}

		var format = StateLexer.Trim(document.DateFormat ?? "").ToString();
		var plan = tasks.Count > 0 && double.IsFinite(start) && double.IsFinite(end)
			? new AnimationPlan(start, end, tasks, text => Parse(text, format), Format)
			: null;
		return AnimationScope.Numbered("gantt chart", "task", Hint, elements, plan: plan, followers: followers);
	}

	/// <summary>Tasks by start, then in the db's order, those that start together in one position, and each section with its first task.</summary>
	public static AnimationOrder Order(GanttDocument document, AnimationScope scope)
	{
		var plan = scope.Plan;
		var tasks = new List<(ScopeElement Task, double Start, int Index)>();
		foreach (var e in scope.Elements)
		{
			if (e.Element.Kind == AnimationElementKind.Node)
			{
				tasks.Add((e, plan?.Tasks.GetValueOrDefault(e.Element.Id).Start ?? 0, tasks.Count));
			}
		}

		tasks.Sort((a, b) =>
		{
			var c = a.Start.CompareTo(b.Start);
			return c != 0 ? c : a.Index - b.Index;
		});
		var positions = new List<List<ScopeElement>>();
		var placed = new Dictionary<string, int>(StringComparer.Ordinal);
		double? last = null;
		foreach (var (task, at, _) in tasks)
		{
			if (!last.HasValue || last.Value != at || positions.Count == 0)
			{
				positions.Add([]);
				last = at;
			}

			positions[^1].Add(task);
			placed[task.Element.Id] = positions.Count - 1;
		}

		var db = Db(document);
		foreach (var section in scope.Elements)
		{
			if (section.Element.Kind != AnimationElementKind.Group)
			{
				continue;
			}

			int? earliest = null;
			foreach (var t in db?.Tasks ?? [])
			{
				if (t.Section.Trim() == section.Label && t.Id is not null && placed.TryGetValue(t.Id, out var p) && (earliest is not { } e || p < e))
				{
					earliest = p;
				}
			}

			var first = earliest ?? 0;
			if (positions.Count == 0)
			{
				positions.Add([]);
			}

			positions[first].Add(section);
		}

		return new AnimationOrder([.. positions], []);
	}

	/// <summary>Where the enhanced layout draws <paramref name="element"/>: a task's bar with its texts, or a section's title.</summary>
	public static AttentionPlace? Place(GanttEnhancedDrawing drawing, AnimationElement element) =>
		drawing.Places.TryGetValue(element.Id, out var place) ? new AttentionPlace(place.Box, place.Anchor) : null;

	/// <summary>The fill and the outline the enhanced layout draws a task's bar in.</summary>
	public static AnimationTarget Target(GanttEnhancedDrawing drawing, AnimationElement element) =>
		drawing.Places.TryGetValue(element.Id, out var place) && place.Bar is { } bar ? new(bar.Fill, bar.Outline, null) : default;

	/// <summary>The clock and the bars of the enhanced layout. A playhead runs down its rows.</summary>
	public static SweepGeometry Sweep(GanttEnhancedDrawing drawing)
	{
		var bars = new Dictionary<string, SweepBar>(StringComparer.Ordinal);
		foreach (var (id, place) in drawing.Places)
		{
			if (place.Task is { StartTime: { } start } task)
			{
				var (shape, end) = (place.Shape, task.RenderEndTime ?? task.EndTime ?? start);
				bars[id] = new SweepBar(shape.MinX, shape.MinY, shape.Width, shape.Height, start, end, !task.Milestone && !task.Vert && place.Bar is not null, place.Bar?.Fill);
			}
		}

		return drawing.Clock is { } clock
			? new SweepGeometry(clock.X, clock.Top, clock.Bottom, bars)
			: new SweepGeometry(_ => 0, 0, 0, bars);
	}

	/// <summary>The time a sweep's <paramref name="text"/> names in the chart's <paramref name="format"/> or in ISO 8601, or <c>null</c>.</summary>
	private static double? Parse(string text, string format)
	{
		foreach (var form in (string[])[format, .. IsoFormats])
		{
			if (form.Length == 0)
			{
				continue;
			}

			try
			{
				var time = GanttDayjs.ParseStrict(text, form, 0);
				if (!double.IsNaN(time))
				{
					return time;
				}
			}
			catch (GanttScriptException)
			{
				// A dateFormat with a token mermaid has no plugin for reads no date.
			}
		}

		return null;
	}

	/// <summary>A time in ISO 8601, without the time of day at midnight and without milliseconds when it has none.</summary>
	private static string Format(double time)
	{
		const double Day = 86_400_000;
		var ofDay = ((time % Day) + Day) % Day;
		var form = ofDay == 0 ? IsoFormats[0] : ofDay % 1000 == 0 ? IsoFormats[2] : IsoFormats[3];
		return GanttDayjs.Format(time, form);
	}

	/// <summary>
	/// The fill a bar's class gives it: the theme's <c>critBkgColor</c>, <c>activeTaskBkgColor</c>,
	/// <c>doneTaskBkgColor</c> or <c>taskBkgColor</c>, as the gantt's styles choose them.
	/// </summary>
	public static string? Fill(GanttDbTask task, MermaidConfig config)
	{
		var name = task.Active ? "activeTaskBkgColor"
			: task.Done ? "doneTaskBkgColor"
			: task.Crit ? "critBkgColor"
			: "taskBkgColor";
		return Theme(config, name);
	}

	/// <summary>The border a bar's class gives it, as <see cref="Fill"/> chooses its fill.</summary>
	public static string? Stroke(GanttDbTask task, MermaidConfig config)
	{
		var name = task.Crit ? "critBorderColor"
			: task.Active ? "activeTaskBorderColor"
			: task.Done ? "doneTaskBorderColor"
			: "taskBorderColor";
		return Theme(config, name);
	}

	private static string? Theme(MermaidConfig config, string name) =>
		config.ThemeVariables is { Kind: MermaidValueKind.Mapping } options && options[name] is { Kind: MermaidValueKind.String } color
			? color.String
			: null;
}
