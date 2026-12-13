using SplashTheMusical.Layout.Layered;

namespace SplashTheMusical.Tests.Layout;

/// <summary>
/// The layered engine's S3 ordering. The cases named on a test are corpus cases whose ELK layout the test's expectation
/// is read from.
/// </summary>
public class LayeredOrderingTests
{
	private static readonly LayeredGraphOptions Root = new(LayeredDirection.Down, LayeredHierarchy.IncludeChildren, 40);

	private static LayeredEdge Edge(string source, string target, double labelWidth = 0) =>
		new(source + "-" + target, source, target, labelWidth > 0 ? [new LayeredLabel(labelWidth, 20, LabelPlacement.Center, true)] : []);

	private static LayeredGraph Build(string nodes, params LayeredEdge[] edges) =>
		LayeredGraph.Build(new LayeredInput(new LayeredNode("root", 0, 0, [.. nodes.Split(' ').Select(id => new LayeredNode(id, 10, 10, []))], Root), edges));

	/// <summary>Breaks cycles, layers and orders the graph, and gives its layers apart by <c>|</c>, a dummy as <c>*</c>.</summary>
	private static string Order(LayeredGraph graph)
	{
		CycleBreaking.Run(graph);
		Layering.Run(graph);
		Ordering.Run(graph);
		return Layers(graph);
	}

	private static string Layers(LayeredGraph graph) =>
		string.Join(" | ", graph.Layers.Select(l => string.Join(' ', l.Select(v => graph.IsDummy(v) ? "*" : graph.Nodes[v].Id))));

	[VerifyTest]
	public void GivesALongEdgeADummyInEachLayerItCrosses()
	{
		var graph = Build("a b c d", Edge("a", "b"), Edge("b", "c"), Edge("c", "d"), Edge("a", "d"));

		Order(graph).Should().Be("a | b * | c * | d");
		var edge = graph.Edges.Single(e => e.Id == "a-d");
		edge.Dummies.Should().HaveCount(2);
		edge.Dummies.Select(v => graph.Dummies[v - graph.Nodes.Count].Layer).Should().Equal(new[] { 1, 2 });
		graph.Dummies.All(d => graph.Layers[d.Layer][d.Order] == graph.Nodes.Count + graph.Dummies.IndexOf(d)).Should().BeTrue();
	}

	[VerifyTest]
	public void GivesALabelledEdgeADummyInItsLabelsLayer()
	{
		var graph = Build("a b", Edge("a", "b", labelWidth: 30));

		Order(graph).Should().Be("a | * | b");
	}

	[VerifyTest]
	public void SortsALayerByBarycenterToRemoveACrossing()
	{
		var graph = Build("a b c d", Edge("a", "d"), Edge("b", "c"));

		Order(graph).Should().Be("a b | d c");
		graph.Nodes[graph.IndexOf("d")].Order.Should().Be(0);
		graph.Nodes[graph.IndexOf("c")].Order.Should().Be(1);
	}

	[VerifyTest]
	public void OrdersVerticesWithEqualBarycentersByTheirEdgesModelOrder()
	{
		// order-tie.txt: ELK orders c b when the edges reach c first, and b c when they reach b first, whatever the nodes' order.
		Order(Build("a b c", Edge("a", "c"), Edge("a", "b"))).Should().Be("a | c b");
		Order(Build("a c b", Edge("a", "b"), Edge("a", "c"))).Should().Be("a | b c");
	}

	[VerifyTest]
	public void KeepsTheDummiesOfParallelEdgesTogetherAtTheFirstEdgesPlaceOnADownSweepTie()
	{
		// state/gh-automerge-automerge-repo-swift-1: closed --> handshake is reversed beside handshake --> closed, and ELK
		// puts both dummies before peered, though handshake --> peered comes between them in edge order.
		Order(Build(
			"new handshake closed peered",
			Edge("new", "handshake"),
			Edge("handshake", "closed"),
			Edge("handshake", "peered"),
			Edge("peered", "closed"),
			Edge("closed", "handshake"))).Should().Be("new | handshake | * * peered | closed");

		// Layouts 6 and 7 of parallel-ties.txt: an edge to another node keeps its place in edge order between them.
		Order(Build(
			"h c p q",
			new LayeredEdge("h-c-1", "h", "c", []),
			Edge("h", "p"),
			Edge("h", "q"),
			new LayeredEdge("h-c-2", "h", "c", []),
			Edge("p", "c"),
			Edge("q", "c"))).Should().Be("h | * * p q | c");
		Order(Build(
			"h c p q",
			Edge("h", "p"),
			new LayeredEdge("h-c-1", "h", "c", []),
			Edge("h", "q"),
			new LayeredEdge("h-c-2", "h", "c", []),
			Edge("p", "c"),
			Edge("q", "c"))).Should().Be("h | p * * q | c");
	}

	[VerifyTest]
	public void KeepsTheLayersOrderOnAnUpSweepTie()
	{
		// er/e2e-er-diagram-visual-check-complex-er-diagram-with-multiple-relationships-neo-look-redux-theme, whose labels
		// are left out: ELK keeps CUSTOMER --> ORDER's dummy between DELIVERY-ADDRESS and INVOICE, in edge order, though
		// on an up sweep all three have ORDER below them.
		var graph = Build(
			"CUSTOMER DELIVERY-ADDRESS ORDER INVOICE",
			Edge("CUSTOMER", "DELIVERY-ADDRESS"),
			Edge("CUSTOMER", "ORDER"),
			Edge("CUSTOMER", "INVOICE"),
			Edge("DELIVERY-ADDRESS", "ORDER"),
			Edge("INVOICE", "ORDER"));

		Order(graph).Should().Be("CUSTOMER | DELIVERY-ADDRESS * INVOICE | ORDER");
	}

	[VerifyTest]
	public void PutsAVertexWithoutNeighboursFirstOnADownSweepsTie()
	{
		// er/mermaider-db-erd-11-link-graph, whose labels are left out: DocumentationSet has no edge from above, and ELK
		// keeps it left of LinkRegistryEntry, though the barycenter of LinkRegistryEntry's edge ties with its place.
		var graph = Build(
			"DocumentationSet LinkManifest Registry LinkRegistry LinkRegistryEntry",
			Edge("DocumentationSet", "LinkManifest"),
			Edge("Registry", "LinkRegistry"),
			Edge("LinkRegistry", "LinkRegistryEntry"),
			Edge("LinkRegistryEntry", "LinkManifest"));

		Order(graph).Should().Be("Registry | LinkRegistry | DocumentationSet LinkRegistryEntry | LinkManifest");
	}

	[VerifyTest]
	public void LeavesAVertexWithoutNeighboursBelowInItsSlotOnAnUpSweep()
	{
		// usecase/e2e-usecase-nightly-check-04-labels-and-notes: ELK keeps note0 after Literal and Quoted, which have no
		// neighbour below, though note0's edge ties with the label's on an up sweep.
		var graph = Build(
			"Reviewer Literal Formatted Quoted note0 note1",
			Edge("Reviewer", "Formatted", labelWidth: 30),
			Edge("Reviewer", "Literal"),
			Edge("Reviewer", "Quoted"),
			Edge("note0", "Formatted"),
			Edge("note1", "Reviewer"));

		Order(graph).Should().Be("note1 | Reviewer | * Literal Quoted note0 | Formatted");
	}

	[VerifyTest]
	public void BreaksDownSweepTiesAgainstEdgeOrderWhenThatLeavesFewerCrossings()
	{
		// requirement/e2e-requirement-pr-check-sample: edge order puts traces before contains, both from test_req, and
		// leaves a crossing with satisfies. ELK puts contains first, with no crossing and test_req still first.
		var graph = Build(
			"test_req test_req2 test_req3 test_entity test_entity2",
			Edge("test_entity", "test_req2", labelWidth: 30),
			Edge("test_req", "test_req2", labelWidth: 30),
			Edge("test_req", "test_req3", labelWidth: 30),
			Edge("test_entity2", "test_req", labelWidth: 30));

		Order(graph).Should().Be("test_entity2 | * | test_req test_entity | * * * | test_req3 test_req2");
		graph.Layers[3].Select(v => graph.Dummies[v - graph.Nodes.Count].Edge.Id).Should().Equal(new[] { "test_req-test_req3", "test_req-test_req2", "test_entity-test_req2" });
	}

	[VerifyTest]
	public void PlacesFixedEndsAsPortsOfTheirNodeAndItsOwnEdgesAfterThem()
	{
		// usecase/e2e-usecase-pr-check-themed-elements-default-theme: Normal and note0 enter the container C at Login,
		// left of Reset, where Hollow enters, so they come before Hollow.
		var entered = Build("Normal Hollow C note0", Edge("Normal", "C"), Edge("Hollow", "C"), Edge("note0", "C"));
		entered.Edges[0].TargetOffset = -40;
		entered.Edges[1].TargetOffset = 40;
		entered.Edges[2].TargetOffset = -40;
		Order(entered).Should().Be("Normal note0 Hollow | C");

		// flowchart/e2e-flowchart-visual-check-3-a-link-with-correct-arrowhead-to-a-subgraph: P5, whose edge leaves the
		// container P itself, comes after P4 and P6, whose edges leave nodes inside it.
		var left = Build("P P5 P4 P6", Edge("P", "P5"), Edge("P", "P4"), Edge("P", "P6"));
		left.Edges[1].SourceOffset = -100;
		left.Edges[2].SourceOffset = 100;
		Order(left).Should().Be("P | P4 P6 P5");
	}

	[VerifyTest]
	public void OrdersEachComponentAloneInComponentOrder()
	{
		// The component of r comes first, because its source r comes before the other component's source q.
		var graph = Build("p r s q", Edge("q", "p"), Edge("r", "s"));

		Order(graph).Should().Be("r q | s p");
	}

	[VerifyTest]
	public void OrdersTheComponentsOfARunThatHoldAPortAsOne()
	{
		// usecase/docs-usecase-023: in the container's run, the ports of the edges from outside join Browse, Checkout and
		// Review, which have no edge between them, and ELK orders Browse before Checkout, both entered from Customer.
		var graph = Build(
			"Browse Checkout Payment Review p0 p1 p2 p3",
			Edge("p0", "Checkout"),
			Edge("p1", "Browse"),
			Edge("p2", "Review"),
			Edge("p3", "Checkout"),
			Edge("Checkout", "Payment"));
		foreach (var port in new[] { "p0", "p1", "p2", "p3" })
		{
			graph.Nodes[graph.IndexOf(port)].Port = LayeredPort.In;
		}

		Order(graph);
		Layers(graph).Should().EndWith("| Browse Checkout Review | Payment");
	}

	[VerifyTest]
	public void BreaksUpSweepTiesAgainstModelOrderWithoutModelOrder()
	{
		// state/e2e-state-diagram-pr-check-should-render-forks-in-composit-states and layouts 1 and 4 of the probe file
		// separate-ties.txt: in a separate container, ELK puts State3 before State2 between a fork and a join, and keeps
		// two sinks of one node in model order.
		static LayeredGraph Separate(string nodes, params LayeredEdge[] edges) =>
			LayeredGraph.Build(new LayeredInput(
				new LayeredNode("root", 0, 0, [.. nodes.Split(' ').Select(id => new LayeredNode(id, 10, 10, []))], Root with { Hierarchy = LayeredHierarchy.SeparateChildren }),
				edges));

		Order(Separate("fork State2 State3 join", Edge("fork", "State2"), Edge("fork", "State3"), Edge("State2", "join"), Edge("State3", "join"))).Should().Be("fork | State3 State2 | join");
		Order(Separate("a t1 t2", Edge("a", "t1"), Edge("a", "t2"))).Should().Be("a | t1 t2");
		Order(Build("fork State2 State3 join", Edge("fork", "State2"), Edge("fork", "State3"), Edge("State2", "join"), Edge("State3", "join"))).Should().Be("fork | State2 State3 | join");
	}

	[VerifyTest]
	public void LeavesAnEdgeWithinOneLayerOut()
	{
		var graph = Build("a b c", Edge("a", "b"), Edge("a", "c"));
		CycleBreaking.Run(graph);
		Layering.Run(graph);
		graph.Nodes[graph.IndexOf("c")].Layer = 0;
		Ordering.Run(graph);

		Layers(graph).Should().Be("a c | b");
		graph.Dummies.Should().BeEmpty();
	}

	[VerifyTest]
	public void RefusesAnEdgeThatEntersAnEarlierLayer()
	{
		var graph = Build("a b", Edge("a", "b"));
		CycleBreaking.Run(graph);
		Layering.Run(graph);
		graph.Nodes[graph.IndexOf("a")].Layer = 1;
		graph.Nodes[graph.IndexOf("b")].Layer = 0;

		var thrown = Throws<LayeredException>(() => Ordering.Run(graph));

		thrown.Message.Should().Contain("enters layer 0 from layer 1");
	}

	[VerifyTest]
	public void RunsAgainFromTheGraphsLayers()
	{
		var graph = Build("a b c d", Edge("a", "b"), Edge("b", "c"), Edge("c", "d"), Edge("a", "d"));
		var first = Order(graph);

		Order(graph).Should().Be(first);
		graph.Dummies.Should().HaveCount(2);
		graph.Edges.Single(e => e.Id == "a-d").Dummies.Should().HaveCount(2);
	}

	[VerifyTest]
	public void CountsTheCrossingsOfACompleteBipartiteGraph()
	{
		// Between two layers of three, every pair of edges whose upper ends and lower ends are in opposite orders crosses: 3 x 3.
		List<List<int>> order = [[0, 1, 2], [3, 4, 5]];
		var down = new List<int>?[6];
		for (var v = 0; v < 3; v++)
		{
			down[v] = [3, 4, 5];
		}

		Ordering.Crossings(order, down, new int[6]).Should().Be(9);
	}
}
