using System.Text;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Gantt;

/// <summary>
/// What the annotations above a task say, which <c>docs/enhanced-diagrams.md</c> gives: who does it, how far it is, what
/// was planned, what it waits for and its notes. An annotation that the parse refused says nothing.
/// </summary>
internal sealed class GanttDetails
{
	private GanttDetails(GanttDbTask task)
	{
		Notes = NotesOf(task.Annotations);
		foreach (var annotation in task.Annotations)
		{
			if (annotation.Ignored || annotation.Value is not { } value)
			{
				continue;
			}

			switch (annotation.Word)
			{
				case "owner":
					Owner = value;
					break;
				case "progress":
					if (AnnotationWords.Percentage(value) is { } percent)
					{
						Progress = percent / 100;
						ProgressText = value;
					}

					break;
				case "planned":
					Plan = value;
					break;
				case "wait":
					Wait = value;
					break;
				default:
					break;
			}
		}
	}

	public string? Owner { get; }

	/// <summary>How much of the task is done, from 0 to 1, or <c>null</c>.</summary>
	public double? Progress { get; }

	/// <summary>The progress as the source writes it, such as <c>45%</c>.</summary>
	public string? ProgressText { get; }

	/// <summary>What the task waits for.</summary>
	public string? Wait { get; }

	public List<string> Notes { get; }

	/// <summary>When the task was planned to end, as its bar would be drawn, or a milestone's planned time.</summary>
	public double? PlannedEnd { get; private set; }

	/// <summary>The plan against the task in words, such as <c>6 days over plan</c>.</summary>
	public string? Difference { get; private set; }

	private string? Plan { get; }

	/// <summary>The value of each <c>@note</c> that the parse did not refuse.</summary>
	public static List<string> NotesOf(IReadOnlyList<MermaidAnnotation> annotations)
	{
		ArgumentNullException.ThrowIfNull(annotations);
		var notes = new List<string>();
		foreach (var annotation in annotations)
		{
			if (annotation is { Word: "note", Ignored: false, Value: { } value })
			{
				notes.Add(value);
			}
		}

		return notes;
	}

	public static GanttDetails Of(GanttDbTask task, GanttDb db, Checkpoint checkpoint)
	{
		ArgumentNullException.ThrowIfNull(task);
		ArgumentNullException.ThrowIfNull(db);
		var details = new GanttDetails(task);
		if (details.Plan is not { } plan || task.StartTime is not { } start || !double.IsFinite(start))
		{
			return details;
		}

		if (task.Milestone)
		{
			if (db.TimeOf(plan) is { } time)
			{
				details.PlannedEnd = time;
				details.Difference = Words(WorkingTime(time, start, db, checkpoint), "after", "before");
			}

			return details;
		}

		if (task.EndTime is { } end && double.IsFinite(end) && db.EndOf(start, plan) is { } planned)
		{
			// A plan that ends before the task starts has no length to draw.
			details.PlannedEnd = Math.Max(start, planned.RenderEnd ?? planned.End);
			var length = GanttDb.ParseDuration(plan) is not null;
			details.Difference = Words(WorkingTime(planned.End, end, db, checkpoint), length ? "over" : "after", length ? "under" : "before");
		}

		return details;
	}

	/// <summary>The time from <paramref name="from"/> to <paramref name="to"/> without the excluded days. It is less than 0 when <paramref name="to"/> is first.</summary>
	private static double WorkingTime(double from, double to, GanttDb db, Checkpoint checkpoint)
	{
		if (db.Excludes.Count == 0)
		{
			return to - from;
		}

		var (first, last) = (Math.Min(from, to), Math.Max(from, to));
		var time = 0.0;
		for (var day = GanttTimeInterval.DayInterval.Floor(first); day < last; day += JsDate.MsPerDay)
		{
			checkpoint.Check();
			if (!db.IsInvalidDate(day))
			{
				time += Math.Min(last, day + JsDate.MsPerDay) - Math.Max(first, day);
			}
		}

		return to < from ? -time : time;
	}

	private static string Words(double time, string over, string under) =>
		time == 0 ? "as planned" : string.Concat(Length(Math.Abs(time)), " ", time > 0 ? over : under, " plan");

	/// <summary>A length of time in its largest unit and the one under it, such as <c>1 day 4 hours</c>.</summary>
	internal static string Length(double milliseconds)
	{
		ReadOnlySpan<double> sizes = [JsDate.MsPerDay, 3_600_000, 60_000, 1000, 1];
		ReadOnlySpan<string> names = ["day", "hour", "minute", "second", "millisecond"];
		var text = new StringBuilder();
		for (var i = 0; i < sizes.Length; i++)
		{
			var count = Math.Floor(milliseconds / sizes[i]);
			milliseconds -= count * sizes[i];
			var second = text.Length > 0;
			if (count > 0)
			{
				_ = text.Append(second ? " " : "").Append(JsNumber.ToString(count)).Append(' ').Append(names[i]).Append(count == 1 ? "" : "s");
			}

			if (second)
			{
				break;
			}
		}

		return text.Length > 0 ? text.ToString() : "less than a millisecond";
	}
}
