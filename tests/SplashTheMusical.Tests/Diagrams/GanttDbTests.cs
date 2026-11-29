using System.Globalization;
using AwesomeAssertions;
using SplashTheMusical.Diagrams.Gantt;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// <see cref="GanttDb"/> resolves dates as <c>ganttDb.js</c> does with dayjs and V8's <c>Date</c>. The expected times
/// are mermaid.js 12.3.0's in UTC on 2000-01-01, the oracle page's day.
/// </summary>
public class GanttDbTests
{
	private static readonly double Now = JsDate.Utc(2000, 0, 1, 15, 30);

	[Test]
	public void ResolvesDatesDurationsAndTheTaskBefore()
	{
		var tasks = Tasks("""
			gantt
			    dateFormat YYYY-MM-DD
			    section Section
			        A task          :a1, 2014-01-01, 30d
			        Another task    :after a1, 20d
			    section Another
			        Task in Another :2014-01-12, 12d
			        another task    :24d
			""");

		tasks.Should().Equal(
			"Section|A task|a1|2014-01-01 00:00|2014-01-31 00:00",
			"Section|Another task|task1|2014-01-31 00:00|2014-02-20 00:00",
			"Another|Task in Another|task2|2014-01-12 00:00|2014-01-24 00:00",
			"Another|another task|task3|2014-01-24 00:00|2014-02-17 00:00");
	}

	[Test]
	public void AfterTakesTheLatestEndAndUntilTheEarliestStart()
	{
		var tasks = Tasks("""
			gantt
			    dateFormat YYYY-MM-DD
			    a :a, 2024-01-01, 10d
			    b :b, 2024-01-05, 2d
			    c :c, after b a, until d b
			    d :d, 2024-01-03, 1d
			""");

		tasks[2].Should().Be("|c|c|2024-01-11 00:00|2024-01-03 00:00");
	}

	[Test]
	public void AForwardReferenceResolvesOnALaterPass()
	{
		var tasks = Tasks("gantt\ndateFormat YYYY-MM-DD\nlater :l, after first, 1d\nfirst :first, 2024-03-01, 2d\n");

		tasks[0].Should().Be("|later|l|2024-03-03 00:00|2024-03-04 00:00");
	}

	[Test]
	public void AnUnknownIdStartsToday()
	{
		Tasks("gantt\ndateFormat YYYY-MM-DD\na :a, after nobody, 1d\n")[0].Should().Be("|a|a|2000-01-01 00:00|2000-01-02 00:00");
	}

	[Test]
	public void ExcludedDaysMoveADurationsEnd()
	{
		var weekends = Tasks("gantt\ndateFormat YYYY-MM-DD\nexcludes weekends\na :a, 2024-01-04, 3d\n");
		var friday = Tasks("gantt\ndateFormat YYYY-MM-DD\nexcludes weekends\nweekend friday\na :a, 2024-01-04, 3d\n");
		var date = Tasks("gantt\ndateFormat YYYY-MM-DD\nexcludes weekends\na :a, 2024-01-04, 2024-01-07\n");
		var named = Tasks("gantt\ndateFormat YYYY-MM-DD\nexcludes Thursday 2024-01-08\nincludes 2024-01-11\na :a, 2024-01-03, 7d\n");

		weekends[0].Should().Be("|a|a|2024-01-04 00:00|2024-01-09 00:00");
		friday[0].Should().Be("|a|a|2024-01-04 00:00|2024-01-09 00:00");
		date[0].Should().Be("|a|a|2024-01-04 00:00|2024-01-07 00:00");
		named[0].Should().Be("|a|a|2024-01-03 00:00|2024-01-12 00:00");
	}

	[Test]
	public void InclusiveEndDatesAddADay() =>
		Tasks("gantt\ndateFormat YYYY-MM-DD\ninclusiveEndDates\na :a, 2024-01-01, 2024-01-03\n")[0].Should().Be("|a|a|2024-01-01 00:00|2024-01-04 00:00");

	[Test]
	[Arguments("1.5d", "2024-01-31 00:00", "2024-02-02 00:00")]
	[Arguments("1w", "2024-01-31 00:00", "2024-02-07 00:00")]
	[Arguments("1M", "2024-01-31 00:00", "2024-02-29 00:00")]
	[Arguments("1.9M", "2024-01-31 00:00", "2024-02-29 00:00")]
	[Arguments("1y", "2024-02-29 00:00", "2025-02-28 00:00")]
	[Arguments("90m", "2024-01-31 00:00", "2024-01-31 01:30")]
	[Arguments("1.5h", "2024-01-31 00:00", "2024-01-31 01:30")]
	[Arguments("3d ", "2024-01-31 00:00", "2024-02-03 00:00")]
	[Arguments("3days", "2024-01-31 00:00", "2024-01-31 00:00")]
	public void AddsDurationsAsDayjsDoes(string duration, string start, string end)
	{
		var task = Tasks($"gantt\ndateFormat YYYY-MM-DD\na :a, {start[..10]}, {duration}\n")[0];

		task.Should().Be($"|a|a|{start}|{end}");
	}

	[Test]
	public void ATimeOnlyFormatTakesTheDayFromNow() =>
		Tasks("gantt\ndateFormat HH:mm\na :a, 17:49, 2m\n")[0].Should().Be("|a|a|2000-01-01 17:49|2000-01-01 17:51");

	[Test]
	[Arguments("2019-09-1", "2019-09-01 00:00")]
	[Arguments("202-12-01", "202-12-01 00:00")]
	[Arguments("2014-01-01 10:30", "2014-01-01 10:30")]
	[Arguments("Jan 5 2014", "2014-01-05 00:00")]
	[Arguments("1/2/14", "2014-01-02 00:00")]
	[Arguments("2014-01-01T10:00:00Z", "2014-01-01 10:00")]
	[Arguments("Jan 5", "2001-01-05 00:00")]
	[Arguments("1/2", "2001-01-02 00:00")]
	[Arguments("2014-01-01 10:30 pm", "2014-01-01 22:30")]
	public void WithoutADateFormatV8ReadsTheDate(string start, string expected) =>
		Tasks($"gantt\na :a, {start}, 1h\n")[0].Should().StartWith($"|a|a|{expected}|");

	[Test]
	[Arguments("DD/MM/YYYY", "05/01/2024", "2024-01-05 00:00|2024-01-07 00:00")]
	[Arguments("DD/MM/YYYY", "5/1/2024", "2024-05-01 00:00|2024-05-03 00:00")]
	[Arguments("MMM Do YYYY", "Jan 1st 2024", "2024-01-01 00:00|2024-01-03 00:00")]
	[Arguments("MMM Do YYYY", "Feb 22nd 2024", "2024-02-22 00:00|2024-02-24 00:00")]
	[Arguments("D", "1", "2000-01-01 00:00|2000-01-03 00:00")]
	public void ReadsADateInTheFormatOrFallsBackToV8(string format, string start, string expected) =>
		Tasks($"gantt\ndateFormat {format}\na :a, {start}, 2d\n")[0].Should().Be($"|a|a|{expected}");

	[Test]
	public void ExcludedDaysMoveAnEndWithATime() =>
		Tasks("gantt\ndateFormat YYYY-MM-DD HH:mm:ss\nexcludes weekends\na :a, 2024-01-05 10:00:00, 2d\n")[0]
			.Should().Be("|a|a|2024-01-05 10:00|2024-01-09 10:00");

	[Test]
	public void ALowerCaseFormatFailsTheStrictParse() =>
		Tasks("gantt\ndateFormat yyyy-mm-dd\na :a, 2014-01-06, 2014-01-08\n")[0].Should().Be("|a|a|2014-01-06 00:00|2014-01-06 00:00");

	[Test]
	public void TimestampFormatsReadMilliseconds()
	{
		Tasks("gantt\ndateFormat x\na :000, 120\n")[0].Should().Be("|a|task1|1970-01-01 00:00|1970-01-01 00:00");
		Times("gantt\ndateFormat X\na :a, 60, 120\n").Should().Equal(60, 120_000);
	}

	[Test]
	[Arguments("gantt\na :1d\n", "a one-item task with no task before it")]
	[Arguments("gantt\ndateFormat YYYY-MM-DD\na :a, not a date, 1d\n", "a start that is no date")]
	[Arguments("gantt\na :a, 2024-01-01, 1d, extra\n", "data of four items")]
	[Arguments("gantt\ndateFormat YYYY-MM-DD\nexcludes monday tuesday wednesday thursday friday saturday sunday\na :a, 2024-01-01, 1d\n", "excludes of every day")]
	public void RefusesWhatTheDbThrowsOn(string source, string reason)
	{
		var document = (GanttDocument)Mermaid.Default.Parse(source);

		var resolve = () => GanttDb.Resolve(document, Now);

		resolve.Should().Throw<GanttScriptException>(reason);
	}

	[Test]
	public void ClicksReachOnlyTheTasksBeforeThem()
	{
		var document = (GanttDocument)Mermaid.Default.Parse("gantt\nclick b href \"/early\"\na :a, 2024-01-01, 1d\nb :b, 2024-01-01, 1d\nclick a,b href \"/late\"\n");

		var db = GanttDb.Resolve(document, Now);

		db.Links.Should().BeEquivalentTo(new Dictionary<string, string> { ["a"] = "/late", ["b"] = "/late" });
		db.Tasks.Select(t => t.Classes.Count).Should().Equal(1, 1);
	}

	[Test]
	public void FormatsAsDayjsDoes()
	{
		var time = JsDate.Utc(2024, 0, 7, 9, 5, 3, 42);

		GanttDayjs.Format(time, "YYYY-MM-DD HH:mm:ss.SSS").Should().Be("2024-01-07 09:05:03.042");
		GanttDayjs.Format(time, "dddd ddd dd d [at] h A Do MMM MMMM Q W GGGG").Should().Be("Sunday Sun Su 0 at 9 AM 7th Jan January 1 1 2024");
		GanttDayjs.Format(time, "").Should().Be("2024-01-07T09:05:03+00:00");
		GanttDayjs.Format(double.NaN, "YYYY").Should().Be("Invalid Date");
	}

	[Test]
	[Arguments("2024-1-5", "YYYY-M-D", "2024-01-05 00:00")]
	[Arguments("24-01-05", "YY-MM-DD", "2024-01-05 00:00")]
	[Arguments("2024-01-05 3 PM", "YYYY-MM-DD h A", "2024-01-05 15:00")]
	[Arguments("Q1 2024", "[Q]Q YYYY", "2024-01-01 00:00")]
	[Arguments("2024-01-05T10:00+02:00", "YYYY-MM-DDTHH:mmZ", "undefined")]
	[Arguments("1704412800", "X", "2024-01-05 00:00")]
	[Arguments("5th", "Do", "2000-01-05 00:00")]
	[Arguments("2024-01-05", "LL", "undefined")]
	public void ParsesStrictlyAsDayjsDoes(string text, string format, string expected)
	{
		var time = GanttDayjs.ParseStrict(text, format, Now);

		Time(double.IsNaN(time) ? null : time).Should().Be(expected);
	}

	private static List<string> Tasks(string source)
	{
		var db = GanttDb.Resolve((GanttDocument)Mermaid.Default.Parse(source), Now);
		return [.. db.Tasks.Select(t => string.Join('|', t.Section, t.Name.TrimEnd(), t.Id, Time(t.StartTime), Time(t.EndTime)))];
	}

	private static List<double> Times(string source)
	{
		var task = GanttDb.Resolve((GanttDocument)Mermaid.Default.Parse(source), Now).Tasks[0];
		return [task.StartTime!.Value, task.EndTime!.Value];
	}

	private static string Time(double? time) =>
		time is { } t
			? string.Create(CultureInfo.InvariantCulture, $"{JsDate.YearText(t)}-{JsDate.Month(t) + 1:00}-{JsDate.Date(t):00} {JsDate.Hours(t):00}:{JsDate.Minutes(t):00}")
			: "undefined";
}
