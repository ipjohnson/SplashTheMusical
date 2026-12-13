using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Kanban;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The kanban parser rents its text, tokens and tables from the array pool, so a parse allocates only the document it
/// returns, and each distinct id once. A <c>@{ }</c> block is read as YAML into a value the model does not keep, so the
/// source has none. <see cref="AssemblyReferenceTests.CoreDoesNotReferenceRegularExpressions"/> holds the parser to no
/// Regex.
/// </summary>
// A test running beside a measurement can take the array pool's arrays, start a background collection that the
// thread's byte count includes, or end the measurement's no-GC region.
[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
public class KanbanAllocationTests
{
	private const string Source = "kanban\n  todo[To do]\n    docs[Write docs]\n    ::icon(star)\n    :::urgent\n    b\n  todo[Again]\n    (Round)\n";

	private static object? Sink;

	[VerifyTest]
	public void ParsingAllocatesOnlyTheModel()
	{
		var context = new DiagramParseContext("kanban", 0, ResourceLimits.Default, []);
		KanbanDocument? parsed = null;
		var parse = Allocations.Measure(() => parsed = KanbanParser.Parse(Source, context));
		var model = Allocations.Measure(() => Sink = Model());

		DocumentDump.Lines(parsed!).Should().Equal(DocumentDump.Lines((KanbanDocument)Sink!));
		context.Diagnostics.Should().BeEmpty();
		parse.Should().Be(model);
	}

	/// <summary>The document <see cref="Source"/> parses to, built with the strings and lists the parser makes.</summary>
	private static KanbanDocument Model()
	{
		var todo = Copy("todo");
		var document = new KanbanDocument();
		ReadOnlySpan<KanbanNode> nodes =
		[
			new KanbanNode(2, todo, Copy("To do")) { Shape = KanbanNodeShape.Rect },
			new KanbanNode(4, Copy("docs"), Copy("Write docs")) { Shape = KanbanNodeShape.Rect, Icon = Copy("star"), CssClasses = Copy("urgent") },
			new KanbanNode(4, Copy("b")),
			new KanbanNode(2, todo, Copy("Again")) { Shape = KanbanNodeShape.Rect },
			new KanbanNode(4, null, Copy("Round")) { Shape = KanbanNodeShape.RoundedRect },
		];
		document.Nodes.AddRange(nodes);
		return document;
	}

	private static string Copy(string text) => new(text.AsSpan());
}
