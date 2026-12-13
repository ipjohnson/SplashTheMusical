using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Timeline;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The timeline parser rents its text, tokens and lists from the array pool, so a parse allocates only the document
/// it returns. <see cref="AssemblyReferenceTests.CoreDoesNotReferenceRegularExpressions"/> holds the parser to no Regex.
/// </summary>
// A test running beside a measurement can take the array pool's arrays, start a background collection that the
// thread's byte count includes, or end the measurement's no-GC region.
[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
public class TimelineAllocationTests
{
	private const string Source = "timeline\n  title T\n  accTitle: A\n  2001 : a\n  section S\n  2002 : b : c\n  2003\n";

	private static object? Sink;

	[VerifyTest]
	public void ParsingAllocatesOnlyTheModel()
	{
		var context = new DiagramParseContext("timeline", 0, ResourceLimits.Default, []);
		TimelineDocument? parsed = null;
		var parse = Allocations.Measure(() => parsed = TimelineParser.Parse(Source, context));
		var model = Allocations.Measure(() => Sink = Model());

		DocumentDump.Lines(parsed!).Should().Equal(DocumentDump.Lines((TimelineDocument)Sink!));
		context.Diagnostics.Should().BeEmpty();
		parse.Should().Be(model);
	}

	/// <summary>The document <see cref="Source"/> parses to, built with the strings and lists the parser makes.</summary>
	private static TimelineDocument Model()
	{
		var document = new TimelineDocument { DiagramTitle = Copy("T"), AccessibilityTitle = Copy("A") };
		var first = new TimelinePeriod(Copy("2001 "));
		ReadOnlySpan<string> firstEvents = [Copy("a")];
		first.Events.AddRange(firstEvents);
		ReadOnlySpan<TimelinePeriod> before = [first];
		document.Periods.AddRange(before);

		var section = new TimelineSection(Copy("S"));
		var second = new TimelinePeriod(Copy("2002 "));
		ReadOnlySpan<string> secondEvents = [Copy("b "), Copy("c")];
		second.Events.AddRange(secondEvents);
		var third = new TimelinePeriod(Copy("2003"));
		ReadOnlySpan<string> none = [];
		third.Events.AddRange(none);
		ReadOnlySpan<TimelinePeriod> periods = [second, third];
		section.Periods.AddRange(periods);
		ReadOnlySpan<TimelineSection> sections = [section];
		document.Sections.AddRange(sections);
		return document;
	}

	private static string Copy(string text) => new(text.AsSpan());
}
