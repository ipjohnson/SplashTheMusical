using AwesomeAssertions;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Gantt;

namespace SplashTheMusical.Tests.Diagrams;

public class GanttParserTests
{
	[Test]
	public void ReadsSettingsSectionsAndTasks()
	{
		var document = Parse("""
			gantt
			    title A Gantt Diagram
			    dateFormat YYYY-MM-DD
			    axisFormat %d/%m
			    tickInterval 1week
			    todayMarker stroke-width:5px,stroke:#0f0
			    inclusiveEndDates
			    weekday monday
			    weekend friday
			    excludes weekends
			    includes 2014-01-11
			    section Section
			        A task          :a1, 2014-01-01, 30d
			        Another task    :after a1, 20d
			    section Another
			        another task    : 24d
			""");

		(document.DiagramType, document.DiagramTitle, document.DateFormat, document.AxisFormat, document.TickInterval)
			.Should().Be(("gantt", "A Gantt Diagram", "YYYY-MM-DD", "%d/%m", "1week"));
		document.TodayMarker.Should().Be("stroke-width:5px,stroke:#0f0");
		(document.InclusiveEndDates, document.Weekday, document.WeekendStart).Should().Be((true, DayOfWeek.Monday, DayOfWeek.Friday));
		document.Excludes.Should().Equal("weekends");
		document.Includes.Should().Equal("2014-01-11");
		document.Statements.Select(Line).Should().Equal(
			"section Section",
			"task A task          |a1, 2014-01-01, 30d",
			"task Another task    |after a1, 20d",
			"section Another",
			"task another task    | 24d");
	}

	[Test]
	public void KeepsTheLastSettingAndEveryExcludes()
	{
		var document = Parse("gantt\ndateFormat YYYY\ntitle One\ndateFormat  DD-MM\ntitle Two\nexcludes weekends\nexcludes 2024-01-01, friday\n");

		(document.DateFormat, document.DiagramTitle).Should().Be((" DD-MM", "Two"));
		document.Excludes.Should().Equal("weekends", "2024-01-01, friday");
	}

	[Test]
	public void ReadsEachClickForm()
	{
		var document = Parse("""
			gantt
			a :t1, 2024-01-01, 1d
			click t1 call cb()
			click t1 call cb("x", y)
			click t1 href "https://a.org"
			click t1 call cb(z) href "https://b.org"
			click t1,t2 href "https://c.org" call cb(w)
			""");

		document.Statements.OfType<GanttClick>().Select(c => $"{c.Ids}|{c.Callback}|{c.CallbackArguments}|{c.Href}").Should().Equal(
			"t1|cb||",
			"t1|cb|\"x\", y|",
			"t1|||https://a.org",
			"t1|cb|z|https://b.org",
			"t1,t2|cb|w|https://c.org");
	}

	[Test]
	public void ReadsKeywordsInAnyCaseAndSkipsComments()
	{
		var document = Parse("GANTT\n%% a comment\nTitle T\nSECTION S\nx%% the rest of a line that starts with one character\nb :1d\n");

		document.DiagramTitle.Should().Be("T");
		document.Statements.Select(Line).Should().Equal("section S", "task b |1d");
	}

	[Test]
	public void ReadsTheAccessibilityStatements()
	{
		var document = Parse("gantt\naccTitle:  The title \naccDescr {\n  line one\n  line two\n}\n");

		document.AccessibilityTitle.Should().Be("The title");
		document.AccessibilityDescription.Should().Be("line one\n  line two");
	}

	[Test]
	public void KeepsEntityCodesAsWritten()
	{
		var document = Parse("gantt\nsection #35; and #quot;\nTask #9829; :a, 2024-01-01, 1d\n");

		document.Statements.Select(Line).Should().Equal("section #35; and #quot;", "task Task #9829; |a, 2024-01-01, 1d");
	}

	[Test]
	public void DataEndsAtAHashOrASemicolon()
	{
		var document = Parse("gantt\na :x, 2024-01-01, 1d;b :2d\n");

		document.Statements.Select(Line).Should().Equal("task a |x, 2024-01-01, 1d", "task ;b |2d");
	}

	[Test]
	[Arguments("gantt\na :\n", "a name with no data")]
	[Arguments("gantt\ntopAxis\n", "topAxis, whose action calls yy.TopAxis")]
	[Arguments("gantt\na :done, crit\n", "data of only tags")]
	[Arguments("gantt\n2024-01-01 task :1d\n", "a name that starts with a date")]
	[Arguments("gantt\ncall me :1d\n", "a name that starts with call")]
	[Arguments("gantt\naccDescription text\n", "accDescription")]
	[Arguments("gantt\nclick a\n", "a click with no callback or link")]
	[Arguments("gantt\nclick a call cb\n", "a callback with no parentheses up to the end")]
	[Arguments("gantt\naccDescr { x\n", "an accessibility description with no closing brace")]
	public void RefusesWhatMermaidRefuses(string source, string reason)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var document = GanttParser.Parse(source, new DiagramParseContext("gantt", 0, ResourceLimits.Default, diagnostics));

		document.Should().BeNull(reason);
		diagnostics.Should().ContainSingle(d => d.Severity == DiagnosticSeverity.Error);
	}

	[Test]
	public void AcceptsAnEmptyChart() => Parse("gantt").Statements.Should().BeEmpty();

	private static GanttDocument Parse(string source)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var document = GanttParser.Parse(source, new DiagramParseContext("gantt", 0, ResourceLimits.Default, diagnostics));
		diagnostics.Should().BeEmpty();
		return document!;
	}

	private static string Line(GanttStatement statement) => statement switch
	{
		GanttSection section => $"section {section.Name}",
		GanttTask task => $"task {task.Name}|{task.Data}",
		GanttClick click => $"click {click.Ids}",
		_ => "other",
	};
}
