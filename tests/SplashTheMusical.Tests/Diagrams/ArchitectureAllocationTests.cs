using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Architecture;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The architecture parser rents its text, tokens, lists and id table from the array pool, so a parse allocates only
/// the document it returns, with one string per distinct id and icon name.
/// <see cref="AssemblyReferenceTests.CoreDoesNotReferenceRegularExpressions"/> holds the parser to no Regex.
/// </summary>
// A test running beside a measurement can take the array pool's arrays, start a background collection that the
// thread's byte count includes, or end the measurement's no-GC region.
[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
public class ArchitectureAllocationTests
{
	// No #name; entity code: FlowchartText.Prepare's ContainsAnyExceptInRange call allocates 96 bytes for each one.
	private const string Source = "architecture-beta\n  title Cloud  view\n  accTitle: a title\n  group api(cloud)[API]\n  service db(database)[\"Data \\\"base\\\"\"] in api\n  service web \"W\\n\" [ Web ] in api\n  junction j in api\n  db:L <-[calls]- R:web\n  web:B --> T:j\n  align row db web j\n";

	private static object? Sink;

	[VerifyTest]
	public void ParsingAllocatesOnlyTheModel()
	{
		var context = new DiagramParseContext("architecture", 0, ResourceLimits.Default, []);
		ArchitectureDocument? parsed = null;
		var parse = Allocations.Measure(() => parsed = ArchitectureParser.Parse(Source, context));
		var model = Allocations.Measure(() => Sink = Model());

		DocumentDump.Lines(parsed!).Should().Equal(DocumentDump.Lines((ArchitectureDocument)Sink!));
		context.Diagnostics.Should().BeEmpty();
		parse.Should().Be(model);
	}

	/// <summary>The document <see cref="Source"/> parses to, built with the strings and lists the parser makes.</summary>
	private static ArchitectureDocument Model()
	{
		var api = Copy("api");
		var db = Copy("db");
		var web = Copy("web");
		var j = Copy("j");
		var document = new ArchitectureDocument
		{
			DiagramTitle = Copy("Cloud view"),
			AccessibilityTitle = Copy("a title"),
		};
		ReadOnlySpan<ArchitectureGroup> groups = [new ArchitectureGroup(api) { Icon = Copy("cloud"), Title = Copy("API") }];
		document.Groups.AddRange(groups);
		ReadOnlySpan<ArchitectureService> services =
		[
			new ArchitectureService(db) { Icon = Copy("database"), Title = Copy("Data \"base\""), Parent = api },
			new ArchitectureService(web) { IconText = Copy("W\n"), Title = Copy("Web"), Parent = api },
		];
		document.Services.AddRange(services);
		ReadOnlySpan<ArchitectureJunction> junctions = [new ArchitectureJunction(j) { Parent = api }];
		document.Junctions.AddRange(junctions);
		ReadOnlySpan<ArchitectureEdge> edges =
		[
			new ArchitectureEdge(db, ArchitectureDirection.Left, web, ArchitectureDirection.Right) { LhsInto = true, Title = Copy("calls") },
			new ArchitectureEdge(web, ArchitectureDirection.Bottom, j, ArchitectureDirection.Top) { RhsInto = true },
		];
		document.Edges.AddRange(edges);
		var alignment = new ArchitectureAlignment(ArchitectureAlignmentDirection.Row);
		ReadOnlySpan<string> members = [db, web, j];
		alignment.Members.AddRange(members);
		ReadOnlySpan<ArchitectureAlignment> alignments = [alignment];
		document.Alignments.AddRange(alignments);
		return document;
	}

	private static string Copy(string text) => new(text.AsSpan());
}
