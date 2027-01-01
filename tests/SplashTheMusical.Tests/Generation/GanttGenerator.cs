using System.Globalization;
using CsCheck;
using SplashTheMusical.Diagrams.Gantt;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// Random gantt charts in the form <see cref="GanttParser"/> gives them: every setting, with dates in four formats,
/// annotations on every second chart, sections, tasks with each tag, one, two or three data items, starts that are dates or <c>after</c> one or two ids,
/// ends that are dates, durations of each unit or <c>until</c> an id, <c>click</c> statements with callbacks and
/// links, and the accessibility statements. Text holds entity codes, quotes, brackets and HTML line breaks.
/// </summary>
/// <remarks>
/// The documents hold only what mermaid.js 12.3.0 draws: the first task has a start, an <c>after</c> or
/// <c>until</c> names only tasks before it, and the excludes leave weekdays to draw on. A task's name holds no
/// <c>:</c>, which ends it, and no text holds a <c>%</c>, which starts a comment.
/// </remarks>
public static class GanttGenerator
{
	private static readonly string[] Formats = ["", "YYYY-MM-DD", "YYYY-MM-DD HH:mm", "DD/MM/YYYY"];

	private static readonly string[] Tags = ["active", "done", "crit", "milestone", "vert"];

	private static readonly string[] Units = ["d", "w", "h", "m", "s", "ms", "M", "y"];

	private static readonly string[] Excludes = ["weekends", "friday", "2024-01-10", "sunday, 2024-02-01", "Weekends 2024-01-15"];

	private static readonly string[] AxisFormats = ["%Y-%m-%d", "%d/%m", "%b %d", "%H:%M"];

	private static readonly string[] TickIntervals = ["1day", "1week", "2day", "6hour", "1month"];

	private static readonly string[] TodayMarkers = ["off", "stroke-width:5px,stroke:#00f,opacity:0.5"];

	private static readonly string[] Callbacks = ["ganttClick", "fn", "app.open"];

	private static readonly string?[] CallbackArguments = [null, "\"a\"", "a, \"b c\"", " x "];

	private static readonly string[] Hrefs = ["https://mermaid.js.org/", "https://example.com/a?b=c&d=e", "/relative"];

	private static readonly Gen<string> Name = GenText.Line.Select(t => GenText.Without(t, ":"));

	public static Gen<GanttDocument> Document { get; } =
		Gen.Select(
			Gen.Int[0, Formats.Length - 1],
			Gen.Int[0, 12],
			Gen.Int[0, 3],
			Gen.Int[0, 2],
			Gen.UInt,
			GenText.Line.OrNull(),
			Settings(),
			Gen.Select(GenText.Line.OrNull(), GenText.Lines.OrNull()),
			(format, taskCount, sectionCount, clickCount, seed, title, settings, accessibility) =>
				Build(Formats[format], taskCount, sectionCount, clickCount, seed, title, settings, accessibility))
		.SelectMany(document => Gen.Select(Name.Array[0, 16], GenText.Line.Array[0, 4], (names, sections) => Named(document, names, sections)))
		.SelectMany(document => Gen.Select(Gen.UInt, GenText.Line, (seed, text) => Annotated(document, seed, text)));

	private static Gen<GanttSettings> Settings() =>
		Gen.Select(
			Gen.Select(Gen.Int[-1, AxisFormats.Length - 1], Gen.Int[-1, TickIntervals.Length - 1], Gen.Int[-1, TodayMarkers.Length - 1], Gen.Bool),
			Gen.Int[-1, 6],
			Gen.Int[-1, 1],
			Gen.Int[0, Excludes.Length],
			Gen.Bool,
			(formats, weekday, weekend, excludes, includes) => new GanttSettings(
				formats.Item1 < 0 ? null : AxisFormats[formats.Item1],
				formats.Item2 < 0 ? null : TickIntervals[formats.Item2],
				formats.Item3 < 0 ? null : TodayMarkers[formats.Item3],
				formats.Item4,
				weekday < 0 ? null : (DayOfWeek)weekday,
				weekend < 0 ? null : weekend == 0 ? DayOfWeek.Friday : DayOfWeek.Saturday,
				excludes,
				includes));

	private sealed record GanttSettings(
		string? AxisFormat,
		string? TickInterval,
		string? TodayMarker,
		bool InclusiveEndDates,
		DayOfWeek? Weekday,
		DayOfWeek? WeekendStart,
		int Excludes,
		bool Includes);

	/// <summary>
	/// The chart with placeholder names, which <see cref="Named"/> replaces. The tasks' data comes from a seeded
	/// random source, because each task's data depends on the ids before it.
	/// </summary>
	private static GanttDocument Build(
		string format,
		int taskCount,
		int sectionCount,
		int clickCount,
		uint seed,
		string? title,
		GanttSettings settings,
		(string? Title, string? Description) accessibility)
	{
		var random = new Random((int)seed);
		var document = new GanttDocument
		{
			DiagramTitle = title,
			DateFormat = format.Length == 0 ? null : format,
			AxisFormat = settings.AxisFormat,
			TickInterval = settings.TickInterval,
			TodayMarker = settings.TodayMarker,
			InclusiveEndDates = settings.InclusiveEndDates,
			Weekday = settings.Weekday,
			WeekendStart = settings.WeekendStart,
			AccessibilityTitle = accessibility.Title,
			AccessibilityDescription = accessibility.Description,
		};
		for (var i = 0; i < settings.Excludes; i++)
		{
			document.Excludes.Add(Excludes[(i + (int)(seed % 3)) % Excludes.Length]);
		}

		if (settings.Includes)
		{
			document.Includes.Add("2024-01-13");
		}

		var ids = new List<string>();
		var sectionsLeft = sectionCount;
		var clicksLeft = clickCount;
		for (var i = 0; i < taskCount; i++)
		{
			if (sectionsLeft > 0 && random.Next(3) == 0)
			{
				document.Statements.Add(new GanttSection("section"));
				sectionsLeft--;
			}

			document.Statements.Add(new GanttTask("task", Data(random, format, i == 0, ids, i)));
			if (clicksLeft > 0 && ids.Count > 0 && random.Next(4) == 0)
			{
				document.Statements.Add(Click(random, ids));
				clicksLeft--;
			}
		}

		if (clicksLeft > 0)
		{
			document.Statements.Add(Click(random, ids.Count > 0 ? ids : ["t0"]));
		}

		return document;
	}

	private static GanttClick Click(Random random, List<string> ids)
	{
		var target = ids[random.Next(ids.Count)];
		if (random.Next(3) == 0 && ids.Count > 1)
		{
			target = string.Concat(target, ",", ids[random.Next(ids.Count)]);
		}

		var kind = random.Next(3);
		return new GanttClick(target)
		{
			Callback = kind == 1 ? null : Callbacks[random.Next(Callbacks.Length)],
			CallbackArguments = kind == 1 ? null : CallbackArguments[random.Next(CallbackArguments.Length)],
			Href = kind == 0 ? null : Hrefs[random.Next(Hrefs.Length)],
		};
	}

	/// <summary>A task's data: tags, then the end alone, a start and an end, or an id, a start and an end.</summary>
	private static string Data(Random random, string format, bool first, List<string> ids, int index)
	{
		var items = new List<string>();
		foreach (var tag in Tags)
		{
			if (random.Next(6) == 0)
			{
				items.Add(random.Next(2) == 0 ? tag : $" {tag}");
			}
		}

		var shape = first ? 1 + random.Next(2) : random.Next(3);
		var day = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddDays(random.Next(60));
		string? start = null;
		if (shape > 0)
		{
			start = ids.Count > 0 && random.Next(3) == 0
				? "after " + string.Join(' ', Enumerable.Range(0, 1 + random.Next(2)).Select(_ => ids[random.Next(ids.Count)]))
				: Date(day, format);
		}

		string end;
		var roll = random.Next(6);
		if (roll == 0 && start is not null && !start.StartsWith("after", StringComparison.Ordinal))
		{
			end = Date(day.AddDays(1 + random.Next(20)), format);
		}
		else if (roll == 1 && ids.Count > 0)
		{
			end = "until " + ids[random.Next(ids.Count)];
		}
		else
		{
			var unit = Units[random.Next(Units.Length)];
			var amount = unit switch
			{
				"M" or "y" => 1,
				"w" => 1 + random.Next(3),
				_ => 1 + random.Next(30),
			};
			end = random.Next(8) == 0 ? $"{amount}.5{unit}" : $"{amount}{unit}";
		}

		if (shape == 2)
		{
			var id = random.Next(4) == 0 ? $"id-{index}_x" : $"t{index}";
			items.Add(id);
			ids.Add(id);
		}

		if (start is not null)
		{
			items.Add(start);
		}

		items.Add(end);
		return string.Join(random.Next(2) == 0 ? ", " : ",", items);
	}

	private static string Date(DateTime day, string format) => format switch
	{
		"YYYY-MM-DD HH:mm" => day.AddHours(day.Day % 24).ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
		"DD/MM/YYYY" => day.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
		_ => day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
	};

	/// <summary>The chart with the generated task and section names in place of the placeholders.</summary>
	private static GanttDocument Named(GanttDocument document, string[] names, string[] sections)
	{
		var named = new GanttDocument
		{
			DiagramTitle = document.DiagramTitle,
			DateFormat = document.DateFormat,
			AxisFormat = document.AxisFormat,
			TickInterval = document.TickInterval,
			TodayMarker = document.TodayMarker,
			InclusiveEndDates = document.InclusiveEndDates,
			Weekday = document.Weekday,
			WeekendStart = document.WeekendStart,
			AccessibilityTitle = document.AccessibilityTitle,
			AccessibilityDescription = document.AccessibilityDescription,
		};
		named.Excludes.AddRange(document.Excludes);
		named.Includes.AddRange(document.Includes);
		var task = 0;
		var section = 0;
		foreach (var statement in document.Statements)
		{
			named.Statements.Add(statement switch
			{
				GanttTask t => new GanttTask(names.Length > 0 ? names[task++ % names.Length] : "Task", t.Data),
				GanttSection => new GanttSection(sections.Length > 0 ? sections[section++ % sections.Length] : "Section"),
				_ => statement,
			});
		}

		return named;
	}

	/// <summary>The chart with annotations above some statements and above the keyword line, on every second seed.</summary>
	private static GanttDocument Annotated(GanttDocument document, uint seed, string text)
	{
		if (seed % 2 == 0)
		{
			return document;
		}

		var random = new Random((int)seed);
		document.DiagramAnnotations = Pick(random, new("asof", Date(new DateTime(2024, 2, 1, 12, 0, 0, DateTimeKind.Utc), document.DateFormat ?? "")), new("subtitle", text), new("look", "mermaid"), new("note", text), new("source", text), new("source", "The plan"));
		foreach (var statement in document.Statements)
		{
			statement.Annotations = statement is GanttTask task
				? Pick(random, OfTask(task, text, document.DateFormat ?? ""))
				: Pick(random, new MermaidAnnotation("note", text));
		}

		return document;
	}

	/// <summary>The annotations the parser refuses none of: a <c>vert</c> task takes only notes, and a milestone's plan is a date.</summary>
	private static MermaidAnnotation[] OfTask(GanttTask task, string text, string format)
	{
		var items = task.Data.Split(',', StringSplitOptions.TrimEntries);
		if (items.Contains("vert"))
		{
			return [new("note", text), new("note", "Ask @ada first")];
		}

		var plan = items.Contains("milestone") ? Date(new DateTime(2024, 1, 20, 0, 0, 0, DateTimeKind.Utc), format) : "10d";
		return [new("owner", "Ada"), new("progress", "45%"), new("note", text), new("planned", plan), new("wait", text), new("note", "Ask @ada first")];
	}

	private static MermaidAnnotation[] Pick(Random random, params MermaidAnnotation[] annotations) => [.. annotations.Where(_ => random.Next(3) == 0)];
}
