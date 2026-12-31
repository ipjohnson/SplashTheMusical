using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Gantt;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The gantt parser rents its text, tokens and lists from the array pool and gives each setting the text of its last
/// statement once the parse succeeds, so a parse allocates only the document it returns.
/// <see cref="AssemblyReferenceTests.CoreDoesNotReferenceRegularExpressions"/> holds the parser to no Regex.
/// </summary>
// A test running beside a measurement can take the array pool's arrays, start a background collection that the
// thread's byte count includes, or end the measurement's no-GC region.
[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
public class GanttAllocationTests
{
	private const string Source =
		"gantt\n  title Release\n  dateFormat YYYY-MM-DD\n  dateFormat DD-MM-YYYY\n  excludes weekends\n  weekday monday\n  accTitle: Plan\n"
		+ "  section Build\n  Design :d1, 2024-01-01, 5d\n  Test #35; :after d1, 2d\n  click d1 call open(\"x\") href \"https://a.org\"\n";

	private static object? Sink;

	[VerifyTest]
	public void ParsingAllocatesOnlyTheModel()
	{
		var context = new DiagramParseContext("gantt", 0, ResourceLimits.Default, []);
		GanttDocument? parsed = null;
		var parse = Allocations.Measure(() => parsed = GanttParser.Parse(Source, context));
		var model = Allocations.Measure(() => Sink = Model());

		DocumentDump.Lines(parsed!).Should().Equal(DocumentDump.Lines((GanttDocument)Sink!));
		context.Diagnostics.Should().BeEmpty();
		parse.Should().Be(model);
	}

	[VerifyTest]
	public void CommentsThatAreNoAnnotationsAllocateNothing()
	{
		const string Commented = "%% a comment\n" + Source + "  %% @2 is no word\n  %% mail ada@example.org\n  %%\n";
		var context = new DiagramParseContext("gantt", 0, ResourceLimits.Default, []);
		var commented = new DiagramParseContext("gantt", Commented.IndexOf("gantt", StringComparison.Ordinal), ResourceLimits.Default, []);

		var without = Allocations.Measure(() => Sink = GanttParser.Parse(Source, context));
		var with = Allocations.Measure(() => Sink = GanttParser.Parse(Commented, commented));

		commented.Diagnostics.Should().BeEmpty();
		with.Should().Be(without);
	}

	/// <summary>The document <see cref="Source"/> parses to, built with the strings and lists the parser makes.</summary>
	private static GanttDocument Model()
	{
		var document = new GanttDocument
		{
			DiagramTitle = Copy("Release"),
			DateFormat = Copy("DD-MM-YYYY"),
			Weekday = DayOfWeek.Monday,
			AccessibilityTitle = Copy("Plan"),
		};
		ReadOnlySpan<string> excludes = [Copy("weekends")];
		ReadOnlySpan<GanttStatement> statements =
		[
			new GanttSection(Copy("Build")),
			new GanttTask(Copy("Design "), Copy("d1, 2024-01-01, 5d")),
			new GanttTask(Copy("Test #35; "), Copy("after d1, 2d")),
			new GanttClick(Copy("d1")) { Callback = Copy("open"), CallbackArguments = Copy("\"x\""), Href = Copy("https://a.org") },
		];
		document.Excludes.AddRange(excludes);
		document.Statements.AddRange(statements);
		return document;
	}

	private static string Copy(string text) => new(text.AsSpan());
}
