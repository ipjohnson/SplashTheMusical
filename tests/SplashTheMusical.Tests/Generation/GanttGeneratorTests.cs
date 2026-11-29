using AwesomeAssertions;
using CsCheck;
using SplashTheMusical.Diagrams.Gantt;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// <see cref="GanttGenerator"/> reaches every setting, tag, data form, start, end and <c>click</c> form, and the db
/// resolves each of its charts, as mermaid.js's renderer must to draw them.
/// </summary>
public class GanttGeneratorTests
{
	[Test]
	public void ReachesEverySettingTagAndDataForm()
	{
		var seen = new HashSet<string>(StringComparer.Ordinal);
		GanttGenerator.Document.Sample(document =>
		{
			var text = Mermaid.Default.Write(document);
			foreach (var form in new[] { "title ", "dateFormat ", "axisFormat ", "tickInterval ", "todayMarker ", "inclusiveEndDates", "weekday ", "weekend ", "excludes ", "includes ", "accTitle: ", "accDescr: ", "accDescr {", "section " })
			{
				if (text.Contains("\n  " + form, StringComparison.Ordinal))
				{
					seen.Add(form.Trim());
				}
			}

			var db = GanttDb.Resolve(document, 0);
			foreach (var task in db.Tasks)
			{
				seen.Add($"items {task.StartKind} {(task.Id is null || task.Id.StartsWith("task", StringComparison.Ordinal) ? "" : "id")}".TrimEnd());
				seen.Add(task.StartData?.StartsWith("after ", StringComparison.Ordinal) == true ? "after" : "start date");
				seen.Add(task.EndData!.StartsWith("until ", StringComparison.Ordinal) ? "until" : task.ManualEndTime ? "end date" : "duration " + task.EndData.TrimStart("0123456789.".ToCharArray()));
				foreach (var (tag, set) in new[] { ("active", task.Active), ("done", task.Done), ("crit", task.Crit), ("milestone", task.Milestone), ("vert", task.Vert) })
				{
					if (set)
					{
						seen.Add(tag);
					}
				}
			}

			foreach (var click in document.Statements.OfType<GanttClick>())
			{
				seen.Add(click is { Callback: not null, Href: not null } ? "click both" : click.Callback is not null ? "click call" : "click href");
				if (click.CallbackArguments is not null)
				{
					seen.Add("click arguments");
				}
			}
		}, iter: 2_000, threads: 1);

		seen.Should().Contain([
			"title", "dateFormat", "axisFormat", "tickInterval", "todayMarker", "inclusiveEndDates", "weekday", "weekend", "excludes", "includes",
			"accTitle:", "accDescr:", "accDescr {", "section",
			"items PreviousTaskEnd", "items StartDate", "items StartDate id", "after", "start date", "until", "end date",
			"duration d", "duration w", "duration h", "duration m", "duration s", "duration ms", "duration M", "duration y",
			"active", "done", "crit", "milestone", "vert", "click call", "click href", "click both", "click arguments",
		]);
	}
}
