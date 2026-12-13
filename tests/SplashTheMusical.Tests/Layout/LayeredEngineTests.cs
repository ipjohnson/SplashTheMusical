using System.Diagnostics;
using SplashTheMusical.Layout.Layered;

namespace SplashTheMusical.Tests.Layout;

/// <summary>
/// The layered engine's skeleton. The expected boxes of the nested graphs are ELK's in the recordings named on each
/// test.
/// </summary>
public class LayeredEngineTests
{
	private static readonly LayeredGraphOptions Root = new(LayeredDirection.Down, LayeredHierarchy.IncludeChildren, 40);

	/// <summary>A subgraph's options as mermaid's flowchart glue gives them.</summary>
	private static LayeredGraphOptions Subgraph(double labelWidth, LayeredHierarchy hierarchy = LayeredHierarchy.IncludeChildren, LayeredDirection direction = LayeredDirection.Down) =>
		new(direction, hierarchy, 24, NodeNode: 50, Padding: new LayeredPadding(24, 24, 24, 24), MinimumSize: (labelWidth + 8, 0), Header: (labelWidth, 19));

	private static LayeredNode Leaf(string id, double width, double height) => new(id, width, height, []);

	private static LayeredInput Graph(LayeredGraphOptions options, params LayeredNode[] children) => new(new LayeredNode("root", 0, 0, children, options), []);

	private static LayeredEdge Edge(string source, string target) => new(source + "-" + target, source, target, []);

	[VerifyTest]
	public void PlacesNodesWithoutEdgesInOneLayerCentredAlongTheDirection()
	{
		var layout = LayeredEngine.Run(Graph(Root, Leaf("a", 186, 36), Leaf("b", 204, 91), Leaf("c", 10, 10)));

		layout.Nodes["a"].Should().Be(new LayeredBox(12, 39.5, 186, 36));
		layout.Nodes["b"].Should().Be(new LayeredBox(238, 12, 204, 91));
		layout.Nodes["c"].Should().Be(new LayeredBox(482, 52.5, 10, 10));
		layout.Nodes["root"].Should().Be(new LayeredBox(0, 0, 504, 115));
		layout.Edges.Count.Should().Be(0);
	}

	[VerifyTest]
	public void StacksNodesDownwardsInAGraphLaidOutRightOrLeft()
	{
		foreach (var direction in new[] { LayeredDirection.Right, LayeredDirection.Left })
		{
			var layout = LayeredEngine.Run(Graph(Root with { Direction = direction }, Leaf("a", 100, 40), Leaf("b", 60, 20)));

			layout.Nodes["a"].Should().Be(new LayeredBox(12, 12, 100, 40));
			layout.Nodes["b"].Should().Be(new LayeredBox(32, 92, 60, 20));
			layout.Nodes["root"].Should().Be(new LayeredBox(0, 0, 124, 124));
		}
	}

	/// <summary>flowchart/docs-flowchart-005: S1 to S8 on a flat graph with an edge.</summary>
	[VerifyTest]
	public void LaysOutAFlatGraphWithEdges()
	{
		var layout = LayeredEngine.Run(new LayeredInput(new LayeredNode("root", 0, 0, [Leaf("A", 152, 45), Leaf("B", 152, 45)], Root), [Edge("A", "B")]));

		layout.Nodes["A"].Should().Be(new LayeredBox(12, 12, 152, 45));
		layout.Nodes["B"].Should().Be(new LayeredBox(12, 97, 152, 45));
		layout.Nodes["root"].Should().Be(new LayeredBox(0, 0, 176, 154));
		layout.Edges["A-B"].Points.Should().Equal([new LayeredPoint(88, 57), new LayeredPoint(88, 97)]);
	}

	/// <summary>flowchart/e2e-flowchart-nightly-check-8326-should-merge-repeated-subgraph-id-with-nested-subgraph.</summary>
	[VerifyTest]
	public void GrowsNestedSubgraphsByTheirPaddingAndHeader()
	{
		var inner = new LayeredNode("T", 0, 0, [Leaf("y", 152, 45)], Subgraph(8.5625));
		var outer = new LayeredNode("S", 0, 0, [inner], Subgraph(9.34375));
		var layout = LayeredEngine.Run(Graph(Root with { Direction = LayeredDirection.Right }, outer));

		layout.Nodes["y"].Should().Be(new LayeredBox(24, 48, 152, 45));
		layout.Nodes["T"].Should().Be(new LayeredBox(24, 48, 200, 117));
		layout.Nodes["S"].Should().Be(new LayeredBox(12, 12, 248, 189));
		layout.Nodes["root"].Should().Be(new LayeredBox(0, 0, 272, 213));
	}

	/// <summary>flowchart/e2e-flowchart-nightly-check-8326-should-merge-repeated-subgraph-ids.</summary>
	[VerifyTest]
	public void SpacesTheChildrenOfASubgraphInItsParentsRunByItsNodeSpacing()
	{
		var subgraph = new LayeredNode("S", 0, 0, [Leaf("x", 152, 45), Leaf("y", 152, 45)], Subgraph(9.34375));
		var layout = LayeredEngine.Run(Graph(Root with { Direction = LayeredDirection.Right }, subgraph));

		layout.Nodes["x"].Should().Be(new LayeredBox(24, 48, 152, 45));
		layout.Nodes["y"].Should().Be(new LayeredBox(24, 143, 152, 45));
		layout.Nodes["S"].Should().Be(new LayeredBox(12, 12, 200, 212));
	}

	/// <summary>er/parser-subgraph-008.</summary>
	[VerifyTest]
	public void SpacesTheChildrenOfASeparateSubgraphByItsSpacingBase()
	{
		var subgraph = new LayeredNode("WithRL", 0, 0, [Leaf("A", 100, 81), Leaf("B", 100, 81)], Subgraph(45.90625, LayeredHierarchy.SeparateChildren, LayeredDirection.Left));
		var layout = LayeredEngine.Run(Graph(Root, subgraph));

		layout.Nodes["A"].Should().Be(new LayeredBox(24, 48, 100, 81));
		layout.Nodes["B"].Should().Be(new LayeredBox(24, 153, 100, 81));
		layout.Nodes["WithRL"].Should().Be(new LayeredBox(12, 12, 148, 258));
		layout.Nodes["root"].Should().Be(new LayeredBox(0, 0, 172, 282));
	}

	/// <summary>agentflow/parser-agentflow-attachment-mapping-001, whose flow has an empty label.</summary>
	[VerifyTest]
	public void AnEmptyHeaderTakesNoSpace()
	{
		var subgraph = new LayeredNode("demo", 0, 0, [Leaf("helper", 150, 51)], Subgraph(0) with { Header = (0, 0) });
		var layout = LayeredEngine.Run(Graph(Root, subgraph));

		layout.Nodes["helper"].Should().Be(new LayeredBox(24, 24, 150, 51));
		layout.Nodes["demo"].Should().Be(new LayeredBox(12, 12, 198, 99));
	}

	[VerifyTest]
	public void ASubgraphNarrowerThanItsMinimumIsWidenedAroundItsChildren()
	{
		var subgraph = new LayeredNode("S", 0, 0, [Leaf("a", 20, 20)], Subgraph(100) with { MinimumSize = (108, 100) });
		var layout = LayeredEngine.Run(Graph(Root, subgraph));

		layout.Nodes["a"].Should().Be(new LayeredBox(44, 48, 20, 20));
		layout.Nodes["S"].Should().Be(new LayeredBox(12, 12, 108, 100));
	}

	[VerifyTest]
	public void AnEmptyGraphHasNoSize()
	{
		var layout = LayeredEngine.Run(Graph(Root));

		layout.Nodes.Count.Should().Be(1);
		layout.Nodes["root"].Should().Be(new LayeredBox(0, 0, 0, 0));
	}

	/// <summary>class/parser-classdiagram-090: the component of Class1 has its only source, Class09, last.</summary>
	[VerifyTest]
	public void OrdersComponentsByTheirFirstSource()
	{
		var nodes = new[] { "Class1", "Class02", "Class03", "Class04", "Class09" }.Select(id => Leaf(id, 10, 10)).ToArray();
		var graph = LayeredGraph.Build(new LayeredInput(
			new LayeredNode("root", 0, 0, nodes, Root),
			[Edge("Class1", "Class02"), Edge("Class03", "Class04"), Edge("Class09", "Class1")]));

		var components = ConnectedComponents.Run(graph, LayeredGraph.Root).Select(k => string.Join(' ', k.Select(i => graph.Nodes[i].Id))).ToList();

		string.Join(" | ", components).Should().Be("Class03 Class04 | Class1 Class02 Class09");
	}

	[VerifyTest]
	public void ACycleWithoutSourcesTakesThePlaceOfItsFirstLeaf()
	{
		var graph = LayeredGraph.Build(new LayeredInput(
			new LayeredNode("root", 0, 0, [Leaf("a", 1, 1), Leaf("b", 1, 1), Leaf("c", 1, 1), Leaf("d", 1, 1)], Root),
			[Edge("a", "b"), Edge("b", "a"), Edge("d", "c"), Edge("c", "c")]));

		var components = ConnectedComponents.Run(graph, LayeredGraph.Root).Select(k => string.Join(' ', k.Select(i => graph.Nodes[i].Id))).ToList();

		string.Join(" | ", components).Should().Be("a b | c d");
	}

	[VerifyTest]
	public void AnEdgeToANestedNodeJoinsTheComponentOfItsSubgraph()
	{
		var subgraph = new LayeredNode("S", 0, 0, [Leaf("x", 1, 1)], Subgraph(1));
		var graph = LayeredGraph.Build(new LayeredInput(
			new LayeredNode("root", 0, 0, [Leaf("a", 1, 1), Leaf("b", 1, 1), subgraph], Root),
			[Edge("b", "x")]));

		var components = ConnectedComponents.Run(graph, LayeredGraph.Root).Select(k => string.Join(' ', k.Select(i => graph.Nodes[i].Id))).ToList();

		string.Join(" | ", components).Should().Be("a | b S");
	}

	[VerifyTest]
	public void RefusesAGraphItCannotLayOut()
	{
		var shared = Leaf("a", 1, 1);
		var refused = new (string Why, LayeredInput Input)[]
		{
			("an edge to a missing node", new(new LayeredNode("root", 0, 0, [shared], Root), [Edge("a", "z")])),
			("two nodes with one id", Graph(Root, Leaf("a", 1, 1), Leaf("a", 2, 2))),
			("a node twice in the tree", Graph(Root, new LayeredNode("S", 0, 0, [shared], Subgraph(1)), new LayeredNode("T", 0, 0, [shared], Subgraph(1)))),
			("a root without options", new(new LayeredNode("root", 0, 0, [shared]), [])),
			("a subgraph without options", Graph(Root, new LayeredNode("S", 0, 0, [Leaf("b", 1, 1)]))),
			("a negative size", Graph(Root, Leaf("b", -1, 1))),
			("a size that is not a number", Graph(Root, Leaf("b", double.NaN, 1))),
			("two edges with one id", new(new LayeredNode("root", 0, 0, [Leaf("a", 1, 1), Leaf("b", 1, 1)], Root), [Edge("a", "b"), Edge("a", "b")])),
		};

		foreach (var (why, input) in refused)
		{
			Refuses(input).Should().BeTrue($"{why}");
		}
	}

	private static bool Refuses(LayeredInput input)
	{
		try
		{
			LayeredEngine.Run(input);
			return false;
		}
		catch (LayeredException)
		{
			return true;
		}
	}

	[VerifyTest]
	public void GivesTheSameLayoutOnEveryRun()
	{
		var input = Graph(Root, new LayeredNode("S", 0, 0, [Leaf("x", 30, 20), Leaf("y", 20, 30)], Subgraph(12)), Leaf("z", 5, 5));

		var first = LayeredEngine.Run(input);
		var second = LayeredEngine.Run(input);

		first.Nodes.OrderBy(p => p.Key, StringComparer.Ordinal).ToList().Should().Equal(second.Nodes.OrderBy(p => p.Key, StringComparer.Ordinal));
	}

	/// <summary>Five thousand nodes, half of them in a chain of subgraphs 2,500 deep, inside the dagre port's deadline.</summary>
	[VerifyTest]
	[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
	[Trait("Category", "Deadline")]
	public void LaysOutFiveThousandNodesInsideTheDefaultDeadline()
	{
		LayeredNode chain = Leaf("leaf", 10, 10);
		for (var i = 0; i < 2_499; i++)
		{
			chain = new LayeredNode("s" + i, 0, 0, [chain, Leaf("n" + i, 10, 10)], Subgraph(5));
		}

		var input = Graph(Root, [chain, .. Enumerable.Range(0, 2_500).Select(i => Leaf("r" + i, 20, 10))]);
		var stopwatch = Stopwatch.StartNew();
		var layout = LayeredEngine.Run(input);
		stopwatch.Stop();

		layout.Nodes.Count.Should().Be(1 + 2_499 + 2_500 + 2_500);
		(stopwatch.Elapsed < ResourceLimits.Default.RenderDeadline!.Value).Should().BeTrue($"{stopwatch.Elapsed}");
	}
}
