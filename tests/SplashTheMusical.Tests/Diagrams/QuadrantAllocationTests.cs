using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Quadrant;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The quadrant parser rents its text, tokens and tables from the array pool, so a parse allocates only the document
/// it returns. <see cref="AssemblyReferenceTests.CoreDoesNotReferenceRegularExpressions"/> holds the parser to no Regex.
/// </summary>
// A test running beside a measurement can take the array pool's arrays, start a background collection that the
// thread's byte count includes, or end the measurement's no-GC region.
[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
public class QuadrantAllocationTests
{
	private const string Source = "quadrantChart\n  title T\n  x-axis Low --> High\n  quadrant-1 Q\n  A:::c: [0.3, 0.6] radius: 10\n  classDef c color: #fff, radius: 10\n";

	private static object? Sink;

	[VerifyTest]
	public void ParsingAllocatesOnlyTheModel()
	{
		var context = new DiagramParseContext("quadrantChart", 0, ResourceLimits.Default, []);
		QuadrantDocument? parsed = null;
		var parse = Allocations.Measure(() => parsed = QuadrantParser.Parse(Source, context));
		var model = Allocations.Measure(() => Sink = Model());

		DocumentDump.Lines(parsed!).Should().Equal(DocumentDump.Lines((QuadrantDocument)Sink!));
		context.Diagnostics.Should().BeEmpty();
		parse.Should().Be(model);
	}

	/// <summary>The document <see cref="Source"/> parses to, built with the strings and lists the parser makes.</summary>
	private static QuadrantDocument Model()
	{
		var radius = Copy("radius: 10");
		var pointStyles = new List<string>(1);
		ReadOnlySpan<string> pointStyle = [radius];
		pointStyles.AddRange(pointStyle);
		var classStyles = new List<string>(2);
		ReadOnlySpan<string> classStyle = [Copy("color: #fff"), radius];
		classStyles.AddRange(classStyle);
		var document = new QuadrantDocument { DiagramTitle = Copy("T") };
		ReadOnlySpan<QuadrantStatement> statements =
		[
			new QuadrantAxis(QuadrantAxisKind.X, Copy("Low")) { Arrow = true, End = Copy("High") },
			new QuadrantLabel(1, Copy("Q")),
			new QuadrantPoint(Copy("A"), Copy("0.3"), Copy("0.6")) { ClassName = Copy("c"), Styles = pointStyles },
			new QuadrantClassDef(Copy("c"), classStyles),
		];
		document.Statements.AddRange(statements);
		return document;
	}

	private static string Copy(string text) => new(text.AsSpan());
}
