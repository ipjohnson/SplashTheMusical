using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Pie;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The pie parser rents its text, tokens and values from the array pool, so a parse allocates only the document it
/// returns. <see cref="AssemblyReferenceTests.CoreDoesNotReferenceRegularExpressions"/> holds the parser to no Regex.
/// </summary>
// A test running beside a measurement can take the array pool's arrays, start a background collection that the
// thread's byte count includes, or end the measurement's no-GC region.
[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
public class PieAllocationTests
{
	// No #name; entity code: FlowchartText.Prepare's ContainsAnyExceptInRange call allocates 96 bytes for each one.
	private const string Source = "pie showData\n  title Pets  adopted\n  accTitle: a title\n  accDescr {\n    one\n    two\n  }\n  \"Dogs\" : 386\n  \"Cats\\n&amp;\" : 85.5\n  \"Dogs\" : 1\n";

	private static object? Sink;

	[VerifyTest]
	public void ParsingAllocatesOnlyTheModel()
	{
		var context = new DiagramParseContext("pie", 0, ResourceLimits.Default, []);
		PieDocument? parsed = null;
		var parse = Allocations.Measure(() => parsed = PieParser.Parse(Source, context));
		var model = Allocations.Measure(() => Sink = Model());

		DocumentDump.Lines(parsed!).Should().Equal(DocumentDump.Lines((PieDocument)Sink!));
		context.Diagnostics.Should().BeEmpty();
		parse.Should().Be(model);
	}

	/// <summary>The document <see cref="Source"/> parses to, built with the strings and lists the parser makes.</summary>
	private static PieDocument Model()
	{
		var document = new PieDocument
		{
			ShowData = true,
			DiagramTitle = Copy("Pets adopted"),
			AccessibilityTitle = Copy("a title"),
			AccessibilityDescription = Copy("one\ntwo"),
		};
		ReadOnlySpan<PieSection> sections = [new PieSection(Copy("Dogs"), 386), new PieSection(Copy("Cats\n&amp;"), 85.5), new PieSection(Copy("Dogs"), 1)];
		document.Sections.AddRange(sections);
		return document;
	}

	private static string Copy(string text) => new(text.AsSpan());
}
