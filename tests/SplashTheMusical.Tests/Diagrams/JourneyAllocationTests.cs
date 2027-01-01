using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Journey;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The journey parser rents its text, tokens and lists from the array pool, keeps one string for equal scores and
/// people, and gives the title and the accessibility text of their last statements once the parse succeeds, so a
/// parse allocates only the document it returns.
/// <see cref="AssemblyReferenceTests.CoreDoesNotReferenceRegularExpressions"/> holds the parser to no Regex.
/// </summary>
// A test running beside a measurement can take the array pool's arrays, start a background collection that the
// thread's byte count includes, or end the measurement's no-GC region.
[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
public class JourneyAllocationTests
{
	private const string Source =
		"journey\n  title Day\n  title My working day\n  accTitle: Day\n  accDescr: The steps\n  section Go to work\n  Make tea: 5: Me\n"
		+ "  Do work #35; : 1: Me, Cat\n  section Go home\n  Sit down: 5:\n  Rest: 5\n";

	private static object? Sink;

	[VerifyTest]
	public void ParsingAllocatesOnlyTheModel()
	{
		var context = new DiagramParseContext("journey", 0, ResourceLimits.Default, []);
		JourneyDocument? parsed = null;
		var parse = Allocations.Measure(() => parsed = JourneyParser.Parse(Source, context));
		var model = Allocations.Measure(() => Sink = Model());

		DocumentDump.Lines(parsed!).Should().Equal(DocumentDump.Lines((JourneyDocument)Sink!));
		context.Diagnostics.Should().BeEmpty();
		parse.Should().Be(model);
	}

	[VerifyTest]
	public void CommentsThatAreNoAnnotationsAllocateNothing()
	{
		const string Commented = "%% a comment\n" + Source + "  %% @2 is no word\n  %% mail ada@example.org\n  %%\n";
		var context = new DiagramParseContext("journey", 0, ResourceLimits.Default, []);
		var commented = new DiagramParseContext("journey", Commented.IndexOf("journey", StringComparison.Ordinal), ResourceLimits.Default, []);

		var without = Allocations.Measure(() => Sink = JourneyParser.Parse(Source, context));
		var with = Allocations.Measure(() => Sink = JourneyParser.Parse(Commented, commented));

		commented.Diagnostics.Should().BeEmpty();
		with.Should().Be(without);
	}

	/// <summary>The document <see cref="Source"/> parses to, built with the strings and lists the parser makes.</summary>
	private static JourneyDocument Model()
	{
		var document = new JourneyDocument
		{
			DiagramTitle = Copy("My working day"),
			AccessibilityTitle = Copy("Day"),
			AccessibilityDescription = Copy("The steps"),
		};
		var five = Copy("5");
		var me = Copy("Me");
		var tea = new JourneyTask(Copy("Make tea"), five);
		ReadOnlySpan<string> teaPeople = [me];
		tea.People.AddRange(teaPeople);
		var work = new JourneyTask(Copy("Do work #35; "), Copy("1"));
		ReadOnlySpan<string> workPeople = [me, Copy("Cat")];
		work.People.AddRange(workPeople);
		var sit = new JourneyTask(Copy("Sit down"), five);
		ReadOnlySpan<string> sitPeople = [""];
		sit.People.AddRange(sitPeople);
		ReadOnlySpan<JourneyStatement> statements =
		[
			new JourneySection(Copy("Go to work")),
			tea,
			work,
			new JourneySection(Copy("Go home")),
			sit,
			new JourneyTask(Copy("Rest"), five),
		];
		document.Statements.AddRange(statements);
		return document;
	}

	private static string Copy(string text) => new(text.AsSpan());
}
