using System.Diagnostics;
using SplashTheMusical.Benchmarks;
using SplashTheMusical.Layout.Layered;

namespace SplashTheMusical.Tests.Layout;

/// <summary>
/// The layered engine's S1 cycle breaking and S2 layering. The cases named on a test are corpus cases whose ELK layout
/// the test's expectation is read from.
/// </summary>
public class LayeredLayeringTests
{
	private static readonly LayeredGraphOptions Root = new(LayeredDirection.Down, LayeredHierarchy.IncludeChildren, 40);

	private static readonly LayeredGraphOptions Subgraph = new(LayeredDirection.Down, LayeredHierarchy.IncludeChildren, 24);

	private static LayeredNode Leaf(string id, bool firstLayer = false) => new(id, 10, 10, [], FirstLayer: firstLayer);

	private static LayeredEdge Edge(string source, string target, double labelWidth = 0, LabelPlacement placement = LabelPlacement.Center) =>
		new(source + "-" + target, source, target, labelWidth > 0 ? [new LayeredLabel(labelWidth, 20, placement, true)] : []);

	private static LayeredGraph Build(IEnumerable<LayeredNode> nodes, params LayeredEdge[] edges) =>
		LayeredGraph.Build(new LayeredInput(new LayeredNode("root", 0, 0, [.. nodes], Root), edges));

	private static LayeredGraph Build(string nodes, params LayeredEdge[] edges) =>
		Build(nodes.Split(' ').Select(id => Leaf(id)), edges);

	private static string Reversed(LayeredGraph graph)
	{
		CycleBreaking.Run(graph);
		return string.Join(' ', graph.Edges.Where(e => e.Reversed).Select(e => e.Id));
	}

	/// <summary>The leaves of each layer in model order, layers apart by <c>|</c>.</summary>
	private static string Layers(LayeredGraph graph)
	{
		CycleBreaking.Run(graph);
		Layering.Run(graph);
		return string.Join(" | ", Enumerable.Range(0, graph.Nodes.Count)
			.Where(graph.IsLeaf)
			.GroupBy(i => graph.Nodes[i].Layer)
			.OrderBy(g => g.Key)
			.Select(g => $"{g.Key}: {string.Join(' ', g.Select(i => graph.Nodes[i].Id))}"));
	}

	[VerifyTest]
	public void ReversesTheEdgeThatClosesACycle()
	{
		var graph = Build("a b c", Edge("a", "b"), Edge("b", "c"), Edge("c", "a"));

		Reversed(graph).Should().Be("c-a");
	}

	[VerifyTest]
	public void StartsFromTheSourcesBeforeTheOtherNodes()
	{
		// From b in model order the search would reverse c-b. Starting from the source a it reaches c first.
		var graph = Build("b c a", Edge("b", "c"), Edge("c", "b"), Edge("a", "c"));

		Reversed(graph).Should().Be("b-c");
	}

	[VerifyTest]
	public void StartsAGraphWithoutSourcesFromItsFirstNode()
	{
		var graph = Build("b a", Edge("a", "b"), Edge("b", "a"));

		Reversed(graph).Should().Be("a-b");
	}

	[VerifyTest]
	public void FollowsEachNodesEdgesInModelOrder()
	{
		var graph = Build("a b c", Edge("a", "c"), Edge("a", "b"), Edge("c", "b"), Edge("b", "c"));

		Reversed(graph).Should().Be("b-c");
	}

	[VerifyTest]
	public void LeavesSelfLoopsAndAcyclicGraphsAsTheyAre()
	{
		var graph = Build("a b c", Edge("a", "b"), Edge("a", "c"), Edge("b", "c"), Edge("c", "c"));

		Reversed(graph).Should().Be("");
	}

	/// <summary>flowchart/e2e-flowchart-visual-check-should-keep-the-true-entry-on-top-when-a-back-edge-feeds-it-79.</summary>
	[VerifyTest]
	public void ReversesTheEdgesIntoANodePinnedToTheFirstLayer()
	{
		var nodes = new[] { Leaf("san_francisco"), Leaf("stockholm", firstLayer: true), Leaf("new_york"), Leaf("decide"), Leaf("end_decision"), Leaf("format_json") };
		var graph = Build(
			nodes,
			Edge("stockholm", "new_york"),
			Edge("new_york", "san_francisco"),
			Edge("san_francisco", "decide"),
			Edge("decide", "end_decision"),
			Edge("end_decision", "format_json", 23),
			Edge("end_decision", "stockholm", 20));

		Reversed(graph).Should().Be("end_decision-stockholm");
		Layers(graph).Should().Be("0: stockholm | 1: new_york | 2: san_francisco | 3: decide | 4: end_decision | 6: format_json");
	}

	[VerifyTest]
	public void AnEdgeToASubgraphEndsOnItsFirstLeaf()
	{
		var subgraph = new LayeredNode("S", 0, 0, [new LayeredNode("T", 0, 0, [Leaf("y")], Subgraph), Leaf("x")], Subgraph);
		var graph = Build([Leaf("a"), subgraph], Edge("a", "S"), Edge("y", "a"));

		graph.Nodes[graph.Edges[0].Head].Id.Should().Be("x");
		graph.Nodes[graph.Edges[1].Tail].Id.Should().Be("y");
		Reversed(graph).Should().Be("");
	}

	[VerifyTest]
	public void BreaksTheCyclesOfALongChainWithoutRecursion()
	{
		var ids = Enumerable.Range(0, 100_000).Select(i => "n" + i).ToList();
		var graph = Build(
			ids.Select(id => Leaf(id)),
			[.. ids.Skip(1).Select((id, i) => Edge(ids[i], id)), Edge(ids[^1], ids[0])]);

		Reversed(graph).Should().Be(ids[^1] + "-" + ids[0]);
	}

	[VerifyTest]
	public void PutsEachNodeOneLayerAfterItsPredecessors()
	{
		var graph = Build("a b c d", Edge("a", "b"), Edge("b", "c"), Edge("a", "d"), Edge("d", "c"));

		Layers(graph).Should().Be("0: a | 1: b d | 2: c");
	}

	/// <summary>The probe file <c>label-layer.txt</c>: a sized centre label adds a layer, an empty one or an end label does not.</summary>
	[VerifyTest]
	public void ASizedCentreLabelTakesALayer()
	{
		Layers(Build("a b", Edge("a", "b", 30))).Should().Be("0: a | 2: b");
		Layers(Build("a b", Edge("a", "b"))).Should().Be("0: a | 1: b");
		Layers(Build("a b", Edge("a", "b", 30, LabelPlacement.Head))).Should().Be("0: a | 1: b");
	}

	[VerifyTest]
	public void LayersAReversedEdgeFromItsTarget()
	{
		var graph = Build("a b c", Edge("a", "b"), Edge("b", "c"), Edge("c", "a"));

		Layers(graph).Should().Be("0: a | 1: b | 2: c");
	}

	[VerifyTest]
	public void ShortensLongEdgesAsNetworkSimplexDoes()
	{
		// Longest path puts b in layer 0. Network simplex pulls it next to c, which shortens b-c from 2 to 1.
		var graph = Build("a x c b", Edge("a", "x"), Edge("x", "c"), Edge("b", "c"));

		Layers(graph).Should().Be("0: a | 1: x b | 2: c");
	}

	/// <summary>state/mermaider-spec-state-order-workflow, where Cancelled moves from the layer of Refunded to that of Shipped's label.</summary>
	[VerifyTest]
	public void MovesANodeWithAsManyEdgesInAsOutToTheFeasibleLayerWithFewestNodes()
	{
		var graph = Build(
			"root_start Pending Confirmed Cancelled Shipped Returned Delivered Refunded root_end",
			Edge("root_start", "Pending"),
			Edge("Pending", "Confirmed", 70),
			Edge("Pending", "Cancelled", 50),
			Edge("Confirmed", "Shipped", 40),
			Edge("Shipped", "Delivered", 60),
			Edge("Delivered", "root_end"),
			Edge("Cancelled", "root_end"),
			Edge("Shipped", "Returned", 60),
			Edge("Returned", "Refunded", 50),
			Edge("Refunded", "root_end"));

		Layers(graph).Should().Be("0: root_start | 1: Pending | 3: Confirmed | 4: Cancelled | 5: Shipped | 7: Returned | 8: Delivered | 9: Refunded | 10: root_end");
	}

	[VerifyTest]
	public void StartsEachConnectedPartAtTheFirstLayer()
	{
		var graph = Build("a b c d e", Edge("a", "b"), Edge("c", "d"), Edge("d", "e"));

		Layers(graph).Should().Be("0: a c | 1: b d | 2: e");
	}

	[VerifyTest]
	public void RefusesToLayerACycle()
	{
		var graph = Build("a b", Edge("a", "b"), Edge("b", "a"));

		var thrown = Throws<LayeredException>(() => Layering.Run(graph));

		thrown.Message.Should().Contain("form a cycle");
	}

	/// <summary>
	/// The 5,000-node flowchart-shaped graph <see cref="DagreLimitTests"/> holds the dagre port to, with a back edge on
	/// every 97th node, held to the same deadline in the same way: the fastest of three runs, and twice the deadline on
	/// a CI runner. The time covers <see cref="Ordering"/> too.
	/// </summary>
	[VerifyTest]
	[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
	[Trait("Category", "Deadline")]
	public void LayersAndOrdersFiveThousandNodesInsideTheDefaultDeadline()
	{
		var flowchart = DagreGraphs.Flowchart(5_000);
		var edges = flowchart.Edges
			.Select((e, i) => new LayeredEdge("e" + i, e.V, e.W, e.Width > 0 ? [new LayeredLabel(e.Width, e.Height, LabelPlacement.Center, true)] : []))
			.ToList();
		for (var i = 97; i < flowchart.Nodes.Count; i += 97)
		{
			edges.Add(new LayeredEdge("back" + i, flowchart.Nodes[i].Id, flowchart.Nodes[i - 50].Id, []));
		}

		var graph = Build(flowchart.Nodes.Select(n => new LayeredNode(n.Id, n.Width, n.Height, [])), [.. edges]);
		var fastest = TimeSpan.MaxValue;
		for (var run = 0; run < 3; run++)
		{
			var stopwatch = Stopwatch.StartNew();
			CycleBreaking.Run(graph);
			Layering.Run(graph);
			Ordering.Run(graph);
			stopwatch.Stop();
			fastest = stopwatch.Elapsed < fastest ? stopwatch.Elapsed : fastest;
		}

		var deadline = ResourceLimits.Default.RenderDeadline!.Value;
		if (Environment.GetEnvironmentVariable("CI") == "true")
		{
			deadline *= 2;
		}

		graph.Edges.Where(e => e.Tail != e.Head).All(e => graph.Nodes[e.To].Layer - graph.Nodes[e.From].Layer >= Layering.MinimumLength(e)).Should().BeTrue();
		graph.Edges.Any(e => e.Reversed).Should().BeTrue();
		graph.Layers.Sum(l => l.Count).Should().Be(flowchart.Nodes.Count + graph.Dummies.Count);
		(fastest < deadline).Should().BeTrue($"{fastest}");
	}
}
