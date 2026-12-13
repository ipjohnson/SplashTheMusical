using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Agentflow;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The agentflow parser rents its text, tokens and lists from the array pool and interns ids, so a parse allocates only
/// the document it returns. <see cref="AssemblyReferenceTests.CoreDoesNotReferenceRegularExpressions"/> holds the
/// parser to no Regex.
/// </summary>
// A test running beside a measurement can take the array pool's arrays, start a background collection that the
// thread's byte count includes, or end the measurement's no-GC region.
[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
public class AgentflowAllocationTests
{
	private const string Source =
		"agentflow-beta LR\n  connector db[\"Store\"]\n  flow f[\"Review\"]\n    a[\"Gather\"] --> b{Clean?}\n  end\n  b --x|no| a\n  a -.- db\n";

	private static object? Sink;

	[VerifyTest]
	public void ParsingAllocatesOnlyTheModel()
	{
		var context = new DiagramParseContext("agentflow", 0, ResourceLimits.Default, []);
		AgentflowDocument? parsed = null;
		var parse = Allocations.Measure(() => parsed = AgentflowParser.Parse(Source, context));
		var model = Allocations.Measure(() => Sink = Model());

		DocumentDump.Lines(parsed!).Should().Equal(DocumentDump.Lines((AgentflowDocument)Sink!));
		context.Diagnostics.Should().BeEmpty();
		parse.Should().Be(model);
	}

	/// <summary>The document <see cref="Source"/> parses to, built with the strings and lists the parser makes.</summary>
	private static AgentflowDocument Model()
	{
		var db = Copy("db");
		var a = Copy("a");
		var b = Copy("b");
		var flow = new AgentflowFlow(Copy("f")) { Title = Copy("Review"), LabelType = AgentflowLabelType.String };
		flow.Nodes.Add(b);
		flow.Nodes.Add(a);
		var document = new AgentflowDocument { Direction = "LR" };
		ReadOnlySpan<AgentflowNode> nodes =
		[
			new AgentflowNode(db) { IsConnector = true, Label = Copy("Store") },
			new AgentflowNode(a) { Label = Copy("Gather"), LabelType = AgentflowLabelType.String, Shape = "square" },
			new AgentflowNode(b) { Label = Copy("Clean?"), Shape = "diamond" },
		];
		ReadOnlySpan<AgentflowEdge> edges =
		[
			new AgentflowEdge(a, b, Copy("L_a_b_0")),
			new AgentflowEdge(b, a, Copy("L_b_a_0")) { Kind = AgentflowEdgeKind.Failure, Label = Copy("no") },
			new AgentflowEdge(a, db, Copy("L_a_db_0")) { Kind = AgentflowEdgeKind.Reference },
		];
		ReadOnlySpan<AgentflowFlow> flows = [flow];
		document.Nodes.AddRange(nodes);
		document.Edges.AddRange(edges);
		document.Flows.AddRange(flows);
		document.Classes.AddRange(ReadOnlySpan<AgentflowClass>.Empty);
		return document;
	}

	private static string Copy(string text) => new(text.AsSpan());
}
