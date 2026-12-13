using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.TreeView;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The tree view parser rents its text, box-drawing output, tokens and open nodes from the array pool, so a parse
/// allocates only the document it returns. <see cref="AssemblyReferenceTests.CoreDoesNotReferenceRegularExpressions"/>
/// holds the parser to no Regex.
/// </summary>
// A test running beside a measurement can take the array pool's arrays, start a background collection that the
// thread's byte count includes, or end the measurement's no-GC region.
[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
public class TreeViewAllocationTests
{
	private const string Source = "treeView-beta\ntitle Repo\nsrc/\n  index.ts ## entry\n  App.tsx :::hot icon(logos:react)\nREADME.md\n";

	private const string BoxSource = "treeView-beta\n├── src/\n│   └── index.ts icon()\n└── README.md\n";

	private static object? Sink;

	[VerifyTest]
	public void ParsingAllocatesOnlyTheModel()
	{
		var context = new DiagramParseContext("treeView", 0, ResourceLimits.Default, []);
		TreeViewDocument? parsed = null;
		var parse = Allocations.Measure(() => parsed = TreeViewParser.Parse(Source, context));
		var model = Allocations.Measure(() => Sink = Model());

		DocumentDump.Lines(parsed!).Should().Equal(DocumentDump.Lines((TreeViewDocument)Sink!));
		context.Diagnostics.Should().BeEmpty();
		parse.Should().Be(model);
	}

	[VerifyTest]
	public void ParsingBoxDrawnRowsAllocatesOnlyTheModel()
	{
		var context = new DiagramParseContext("treeView", 0, ResourceLimits.Default, []);
		TreeViewDocument? parsed = null;
		var parse = Allocations.Measure(() => parsed = TreeViewParser.Parse(BoxSource, context));
		var model = Allocations.Measure(() => Sink = BoxModel());

		DocumentDump.Lines(parsed!).Should().Equal(DocumentDump.Lines((TreeViewDocument)Sink!));
		context.Diagnostics.Should().BeEmpty();
		parse.Should().Be(model);
	}

	/// <summary>The document <see cref="Source"/> parses to, built with the strings and lists the parser makes.</summary>
	private static TreeViewDocument Model()
	{
		var document = new TreeViewDocument { DiagramTitle = Copy("Repo") };
		var src = new TreeViewNode(Copy("src"), TreeViewNodeType.Directory);
		document.Nodes.Add(src);
		src.Children.Add(new TreeViewNode(Copy("index.ts")) { Description = Copy("entry") });
		src.Children.Add(new TreeViewNode(Copy("App.tsx")) { CssClass = Copy("hot"), Icon = Copy("logos:react") });
		document.Nodes.Add(new TreeViewNode(Copy("README.md")));
		return document;
	}

	/// <summary>The document <see cref="BoxSource"/> parses to. <c>icon()</c> reads as the constant <c>none</c>.</summary>
	private static TreeViewDocument BoxModel()
	{
		var document = new TreeViewDocument();
		var src = new TreeViewNode(Copy("src"), TreeViewNodeType.Directory);
		document.Nodes.Add(src);
		src.Children.Add(new TreeViewNode(Copy("index.ts")) { Icon = "none" });
		document.Nodes.Add(new TreeViewNode(Copy("README.md")));
		return document;
	}

	private static string Copy(string text) => new(text.AsSpan());
}
