using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Mindmap;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The mindmap parser rents its text, tokens and node table from the array pool, so a parse allocates only the document
/// it returns. <see cref="AssemblyReferenceTests.CoreDoesNotReferenceRegularExpressions"/> holds the parser to no Regex.
/// </summary>
// A test running beside a measurement can take the array pool's arrays, start a background collection that the
// thread's byte count includes, or end the measurement's no-GC region.
[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
public class MindmapAllocationTests
{
	private const string Source = "mindmap\n  root((Plans))\n    Work\n      ship[Ship it]\n      ::icon(fa fa-ship)\n    Home\n    :::warm\n";

	private static object? Sink;

	[VerifyTest]
	public void ParsingAllocatesOnlyTheModel()
	{
		var context = new DiagramParseContext("mindmap", 0, ResourceLimits.Default, []);
		MindmapDocument? parsed = null;
		var parse = Allocations.Measure(() => parsed = MindmapParser.Parse(Source, context));
		var model = Allocations.Measure(() => Sink = Model());

		DocumentDump.Lines(parsed!).Should().Equal(DocumentDump.Lines((MindmapDocument)Sink!));
		context.Diagnostics.Should().BeEmpty();
		parse.Should().Be(model);
	}

	/// <summary>The document <see cref="Source"/> parses to, built with the strings and lists the parser makes.</summary>
	private static MindmapDocument Model()
	{
		var root = new MindmapNode(Copy("Plans"), MindmapShape.Circle, Copy("root")) { Level = 0 };
		root.Children.Capacity = 2;
		var work = Copy("Work");
		var workNode = new MindmapNode(work, MindmapShape.Default, work) { Level = 2 };
		workNode.Children.Capacity = 1;
		root.Children.Add(workNode);
		workNode.Children.Add(new MindmapNode(Copy("Ship it"), MindmapShape.Rect, Copy("ship")) { Level = 4, Icon = Copy("fa fa-ship") });
		var home = Copy("Home");
		root.Children.Add(new MindmapNode(home, MindmapShape.Default, home) { Level = 2, Class = Copy("warm") });
		return new MindmapDocument { Root = root };
	}

	private static string Copy(string text) => new(text.AsSpan());
}
