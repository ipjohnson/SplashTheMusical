using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Treemap;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The treemap parser rents its text, tokens, nodes and values from the array pool, so a parse allocates only the
/// document it returns. <see cref="AssemblyReferenceTests.CoreDoesNotReferenceRegularExpressions"/> holds the parser to
/// no Regex.
/// </summary>
// A test running beside a measurement can take the array pool's arrays, start a background collection that the
// thread's byte count includes, or end the measurement's no-GC region.
[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
public class TreemapAllocationTests
{
	// No #name; entity code: FlowchartText.Prepare's ContainsAnyExceptInRange call allocates 96 bytes for each one.
	private const string Source = "treemap-beta\n  title My  map\n  accTitle: a title\n  accDescr {\n    one\n    two\n  }\n\"Root\":::important\n  \"A\": 1,000.5\n  \"B\"\n    \"C\": 2:::leaf1\n'Other &amp;' , 3\nclassDef important fill:#f96\nclassDef leaf1;\n";

	private static object? Sink;

	[VerifyTest]
	public void ParsingAllocatesOnlyTheModel()
	{
		var context = new DiagramParseContext("treemap", 0, ResourceLimits.Default, []);
		TreemapDocument? parsed = null;
		var parse = Allocations.Measure(() => parsed = TreemapParser.Parse(Source, context));
		var model = Allocations.Measure(() => Sink = Model());

		DocumentDump.Lines(parsed!).Should().Equal(DocumentDump.Lines((TreemapDocument)Sink!));
		context.Diagnostics.Should().BeEmpty();
		parse.Should().Be(model);
	}

	/// <summary>The document <see cref="Source"/> parses to, built with the strings and lists the parser makes.</summary>
	private static TreemapDocument Model()
	{
		var document = new TreemapDocument
		{
			Beta = true,
			DiagramTitle = Copy("My map"),
			AccessibilityTitle = Copy("a title"),
			AccessibilityDescription = Copy("one\ntwo"),
		};
		var root = new TreemapNode(Copy("Root")) { ClassName = Copy("important") };
		var b = new TreemapNode(Copy("B"));
		ReadOnlySpan<TreemapNode> bChildren = [new TreemapNode(Copy("C"), 2) { ClassName = Copy("leaf1") }];
		b.Children.AddRange(bChildren);
		ReadOnlySpan<TreemapNode> rootChildren = [new TreemapNode(Copy("A"), 1000.5), b];
		root.Children.AddRange(rootChildren);
		ReadOnlySpan<TreemapNode> nodes = [root, new TreemapNode(Copy("Other &amp;"), 3)];
		document.Nodes.AddRange(nodes);
		ReadOnlySpan<TreemapClassDef> classDefs = [new TreemapClassDef(Copy("important"), Copy("fill:#f96")), new TreemapClassDef(Copy("leaf1"), "")];
		document.ClassDefs.AddRange(classDefs);
		return document;
	}

	private static string Copy(string text) => new(text.AsSpan());
}
