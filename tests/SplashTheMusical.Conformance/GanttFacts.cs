using System.Globalization;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Gantt;

namespace SplashTheMusical.Conformance;

/// <summary>
/// <c>extract.mjs</c>'s gantt extractor over <see cref="GanttDb"/>, the port of <c>ganttDb.js</c>: the title, each
/// section, and each task with its section, the id the data gives, its start and end, and its tags. A task's times
/// are UTC wall-clock times, resolved on the oracle page's day, 2000-01-01. Text is what the extractor's
/// <c>decode</c> makes of the db's.
/// </summary>
internal static class GanttFacts
{
	/// <summary>The oracle page's <c>Date.now()</c>.</summary>
	public static readonly double OracleNow = JsDate.Utc(2000, 0, 1);

	private static readonly string[] Tags = ["done", "active", "crit", "milestone"];

	public static void Add(List<string> facts, GanttDocument document, string svg)
	{
		var db = GanttDb.Resolve(document, OracleNow);
		var shown = new List<string>();
		if (db.Title.Length > 0)
		{
			facts.Add(ConfigLines.Line("title", Decode(db.Title)));
			shown.Add(Decode(db.Title));
		}

		foreach (var section in db.Sections)
		{
			facts.Add(ConfigLines.Line("section", Decode(section)));
			shown.Add(Decode(section));
		}

		foreach (var task in db.Tasks)
		{
			var tags = string.Join(',', Tags.Where(t => t switch
			{
				"done" => task.Done,
				"active" => task.Active,
				"crit" => task.Crit,
				_ => task.Milestone,
			}));
			var id = task.Id is null || IsGeneratedId(task.Id) ? "" : task.Id;
			facts.Add(ConfigLines.Line("task", Decode(task.Section), Decode(task.Name), id, Time(task.StartTime), Time(task.EndTime), tags));
			shown.Add(Decode(task.Name));
		}

		ErFacts.Labels(facts, shown, svg);
	}

	/// <summary><c>/^task\d+$/</c>.</summary>
	private static bool IsGeneratedId(string id) =>
		id.Length > 4 && id.StartsWith("task", StringComparison.Ordinal) && id.AsSpan(4).IndexOfAnyExceptInRange('0', '9') < 0;

	/// <summary>The extractor's <c>time</c>: <c>new Date(d)</c> as year, month, day, hours and minutes.</summary>
	private static string Time(double? time)
	{
		var t = time ?? double.NaN;
		return string.Create(
			CultureInfo.InvariantCulture,
			$"{JsDate.YearText(t)}-{Pad(JsDate.Month(t) + 1)}-{Pad(JsDate.Date(t))} {Pad(JsDate.Hours(t))}:{Pad(JsDate.Minutes(t))}");
	}

	private static string Pad(double value) => JsNumber.ToString(value).PadLeft(2, '0');

	/// <summary>
	/// The extractor's <c>decode</c>, which turns only a <c>br</c> start tag into a space before it sets the text as
	/// HTML. The HTML parser reads an end tag <c>&lt;/br&gt;</c> as an empty <c>br</c> element, which adds no text.
	/// </summary>
	private static string Decode(string text)
	{
		var at = text.IndexOf("</br", StringComparison.OrdinalIgnoreCase);
		while (at >= 0)
		{
			var end = text.IndexOf('>', at);
			if (end < 0)
			{
				break;
			}

			var after = text[at + 4];
			if (after is '>' or '/' || char.IsWhiteSpace(after))
			{
				text = string.Concat(text.AsSpan(0, at), text.AsSpan(end + 1));
			}
			else
			{
				at++;
			}

			at = text.IndexOf("</br", at, StringComparison.OrdinalIgnoreCase);
		}

		return FlowchartLabels.HtmlTextOf(text);
	}
}
