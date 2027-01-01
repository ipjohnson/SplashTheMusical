using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.XyChart;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The XY chart parser rents its text, tokens and lists from the array pool, so a parse allocates only the document it
/// returns. <see cref="AssemblyReferenceTests.CoreDoesNotReferenceRegularExpressions"/> holds the parser to no Regex.
/// </summary>
// A test running beside a measurement can take the array pool's arrays, start a background collection that the
// thread's byte count includes, or end the measurement's no-GC region.
[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
public class XyChartAllocationTests
{
	private const string Source = "xychart-beta horizontal\n  title \"Sales\"\n  accTitle: Revenue\n  x-axis Month [jan, \"feb\", mar]\n  y-axis \"Revenue\" 0 --> 10.5\n  bar [1, 2.5, -3]\n  line \"Target\" [4 \"high\", 5]\n";

	private static object? Sink;

	[VerifyTest]
	public void ParsingAllocatesOnlyTheModel()
	{
		var context = new DiagramParseContext("xychart", 0, ResourceLimits.Default, []);
		XyChartDocument? parsed = null;
		var parse = Allocations.Measure(() => parsed = XyChartParser.Parse(Source, context));
		var model = Allocations.Measure(() => Sink = Model());

		DocumentDump.Lines(parsed!).Should().Equal(DocumentDump.Lines((XyChartDocument)Sink!));
		context.Diagnostics.Should().BeEmpty();
		parse.Should().Be(model);
	}

	[VerifyTest]
	public void CommentsThatAreNoAnnotationsAllocateNothing()
	{
		const string Commented = "%% a comment\n" + Source + "  %% @2 is no word\n  %% mail ada@example.org\n  %%\n";
		var context = new DiagramParseContext("xychart", 0, ResourceLimits.Default, []);
		var commented = new DiagramParseContext("xychart", Commented.IndexOf("xychart", StringComparison.Ordinal), ResourceLimits.Default, []);

		var without = Allocations.Measure(() => Sink = XyChartParser.Parse(Source, context));
		var with = Allocations.Measure(() => Sink = XyChartParser.Parse(Commented, commented));

		commented.Diagnostics.Should().BeEmpty();
		with.Should().Be(without);
	}

	/// <summary>The document <see cref="Source"/> parses to, built with the strings and lists the parser makes.</summary>
	private static XyChartDocument Model()
	{
		var document = new XyChartDocument
		{
			Beta = true,
			Orientation = XyChartOrientation.Horizontal,
			DiagramTitle = Copy("Sales"),
			AccessibilityTitle = Copy("Revenue"),
		};
		ReadOnlySpan<string> categories = [Copy("jan"), Copy("feb"), Copy("mar")];
		ReadOnlySpan<XyChartPoint> bars = [new(1), new(2.5), new(-3)];
		ReadOnlySpan<XyChartPoint> line = [new(4, Copy("high")), new(5)];
		ReadOnlySpan<XyChartStatement> statements =
		[
			new XyChartAxis(XyChartAxisKind.X) { Title = Copy("Month"), Categories = List(categories) },
			new XyChartAxis(XyChartAxisKind.Y) { Title = Copy("Revenue"), Range = new XyChartRange(0, 10.5) },
			new XyChartPlot(XyChartPlotKind.Bar) { Title = null, Points = List(bars) },
			new XyChartPlot(XyChartPlotKind.Line) { Title = Copy("Target"), Points = List(line) },
		];
		document.Statements.AddRange(statements);
		return document;
	}

	private static List<T> List<T>(ReadOnlySpan<T> items)
	{
		var list = new List<T>(items.Length);
		list.AddRange(items);
		return list;
	}

	private static string Copy(string text) => new(text.AsSpan());
}
