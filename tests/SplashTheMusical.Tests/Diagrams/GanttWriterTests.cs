using AwesomeAssertions;
using SplashTheMusical.Diagrams.Gantt;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

public class GanttWriterTests
{
	[Test]
	public void WritesTheSettingsThenTheStatements()
	{
		var document = new GanttDocument
		{
			DiagramTitle = "Release",
			DateFormat = "YYYY-MM-DD",
			AxisFormat = "%d/%m",
			InclusiveEndDates = true,
			Weekday = DayOfWeek.Monday,
			WeekendStart = DayOfWeek.Friday,
			Excludes = ["weekends", "2024-01-10"],
			AccessibilityTitle = "Plan",
			Statements =
			[
				new GanttSection("Build"),
				new GanttTask("Design ", "d1, 2024-01-01, 5d"),
				new GanttClick("d1") { Callback = "open", CallbackArguments = "\"x\"", Href = "https://a.org" },
				new GanttClick("d1") { Callback = "open" },
			],
		};

		Mermaid.Default.Write(document).Should().Be("""
			gantt
			  title Release
			  dateFormat YYYY-MM-DD
			  axisFormat %d/%m
			  inclusiveEndDates
			  weekday monday
			  weekend friday
			  excludes weekends
			  excludes 2024-01-10
			  accTitle: Plan
			  section Build
			  Design :d1, 2024-01-01, 5d
			  click d1 call open("x") href "https://a.org"
			  click d1 call open()

			""".Replace("\r", "", StringComparison.Ordinal));
	}

	[Test]
	public void ReadsBackWhatItWrites()
	{
		var source = "gantt\n  dateFormat  HH:mm\n  section #35; S\n  A task   :done, a, 10:00, 2h\n  click a href \"/x\"\n  b :after a, 30m\n";
		var document = Mermaid.Default.Parse(source);

		var written = Mermaid.Default.Write(document);

		DocumentDump.Lines(Mermaid.Default.Parse(written)).Should().Equal(DocumentDump.Lines(document));
	}

	[Test]
	[Arguments("section of the plan", "a name that reads as a section")]
	[Arguments("call home", "a name that reads as a callback")]
	[Arguments("a%b", "a name whose second character is a %")]
	[Arguments("a: b", "a name with a colon")]
	public void RefusesANameThatReadsAsSomethingElse(string name, string reason)
	{
		var document = new GanttDocument { Statements = [new GanttTask(name, "1d")] };

		var write = () => Mermaid.Default.Write(document);

		write.Should().Throw<ArgumentException>(reason);
	}

	[Test]
	[Arguments("a, 2024-01-01; 1d")]
	[Arguments("a, 2024-01-01 # 1d")]
	[Arguments("a\n1d")]
	public void RefusesDataThatEndsEarly(string data)
	{
		var document = new GanttDocument { Statements = [new GanttTask("x", data)] };

		var write = () => Mermaid.Default.Write(document);

		write.Should().Throw<ArgumentException>();
	}

	[Test]
	public void TheBuilderWritesTheDataItems()
	{
		var document = new GanttBuilder()
			.Title("Release")
			.DateFormat("YYYY-MM-DD")
			.Section("Build")
			.Task("Design", "2024-01-01", "5d", id: "design")
			.Task("Implement", "after design", "10d", tags: "crit")
			.Task("Test", null, "2d")
			.Build();

		document.Statements.OfType<GanttTask>().Select(t => t.Data).Should().Equal("design, 2024-01-01, 5d", "crit, after design, 10d", "2d");
		Mermaid.Default.Write(document).Should().Contain("\n  Implement:crit, after design, 10d\n");
	}

	[Test]
	public void TheBuilderRefusesAnIdWithoutAStart()
	{
		var task = () => new GanttBuilder().Task("a", null, "1d", id: "a");

		task.Should().Throw<ArgumentException>();
	}
}
