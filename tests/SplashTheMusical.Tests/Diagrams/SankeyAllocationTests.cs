using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Sankey;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The sankey parser rents its text, tokens, names and links from the array pool, so a parse allocates only the
/// document it returns, with one string per distinct node text. <see cref="AssemblyReferenceTests.CoreDoesNotReferenceRegularExpressions"/>
/// holds the parser to no Regex.
/// </summary>
// A test running beside a measurement can take the array pool's arrays, start a background collection that the
// thread's byte count includes, or end the measurement's no-GC region.
[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
public class SankeyAllocationTests
{
	private const string Source = "sankey-beta\n\n  Solar,Grid,59.901\nGrid,\"Homes, \"\"heated\"\"\",113.726\n%% comment\nSolar , Grid ,1e3\nWind,Grid,abc\n";

	private static object? Sink;

	[VerifyTest]
	public void ParsingAllocatesOnlyTheModel()
	{
		var context = new DiagramParseContext("sankey", 0, ResourceLimits.Default, []);
		SankeyDocument? parsed = null;
		var parse = Allocations.Measure(() => parsed = SankeyParser.Parse(Source, context));
		var model = Allocations.Measure(() => Sink = Model());

		DocumentDump.Lines(parsed!).Should().Equal(DocumentDump.Lines((SankeyDocument)Sink!));
		context.Diagnostics.Should().BeEmpty();
		parse.Should().Be(model);
	}

	/// <summary>The document <see cref="Source"/> parses to, built with the strings and list the parser makes.</summary>
	private static SankeyDocument Model()
	{
		var solar = Copy("Solar");
		var grid = Copy("Grid");
		ReadOnlySpan<SankeyLink> links =
		[
			new(solar, grid, 59.901),
			new(grid, Copy("Homes, \"heated\""), 113.726),
			new(solar, grid, 1000),
			new(Copy("Wind"), grid, double.NaN),
		];
		var document = new SankeyDocument { Beta = true };
		document.Links.AddRange(links);
		return document;
	}

	private static string Copy(string text) => new(text.AsSpan());
}
