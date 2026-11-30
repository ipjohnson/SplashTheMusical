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

	[Test]
	public void GivesALongEdgeADummyInEachLayerItCrosses()
	{
		var graph = Build("a b c d", Edge("a", "b"), Edge("b", "c"), Edge("c", "d"), Edge("a", "d"));

		Verify(() => Order(graph) == "a | b * | c * | d");
		var edge = graph.Edges.Single(e => e.Id == "a-d");
		Verify(() => edge.Dummies.Count == 2);
		Verify(() => edge.Dummies.Select(v => graph.Dummies[v - graph.Nodes.Count].Layer).SequenceEqual(new[] { 1, 2 }));
		Verify(() => graph.Dummies.All(d => graph.Layers[d.Layer][d.Order] == graph.Nodes.Count + graph.Dummies.IndexOf(d)));
	}

	[Test]
	public void GivesALabelledEdgeADummyInItsLabelsLayer()
	{
		var graph = Build("a b", Edge("a", "b", labelWidth: 30));

		Verify(() => Order(graph) == "a | * | b");
	}

	[Test]
	public void SortsALayerByBarycenterToRemoveACrossing()
	{
		var graph = Build("a b c d", Edge("a", "d"), Edge("b", "c"));

		Verify(() => Order(graph) == "a b | d c");
		Verify(() => graph.Nodes[graph.IndexOf("d")].Order == 0);
		Verify(() => graph.Nodes[graph.IndexOf("c")].Order == 1);
	}

	[Test]
	public void KeepsTheModelOrderOfVerticesWithEqualBarycenters()
	{
		// order-tie.txt's first layout, whose edges reach c before b, is one ELK orders c b. The corpus fits model order better.
		var graph = Build("a b c", Edge("a", "c"), Edge("a", "b"));

		Verify(() => Order(graph) == "a | b c");
	}

	[Test]
	public void KeepsTheLastOrderWithTheFewestCrossings()
	{
		// requirement/e2e-requirement-nightly-check-a-complex-diagram-with-multiple-requirements-and-elements-neo-look-neo-theme:
		// every sweep after the first gives no crossing, and the last sweep, which goes up, puts sw_element first.
		var graph = Build(
			"sys_req func_req perf_req hw_element sw_element",
			Edge("hw_element", "sys_req"),
			Edge("sw_element", "func_req"),
			Edge("sys_req", "func_req"),
			Edge("sys_req", "perf_req"),
			Edge("func_req", "perf_req"));

		Verify(() => Order(graph) == "hw_element | sw_element sys_req | func_req * | perf_req");
	}

	[Test]
	public void OrdersALayerByTheLayerBelowOnAnUpSweep()
	{
		// class/mermaider-spec-class-complex-class-hierarchy, with ELK's layers: the down sweep puts Truck left of Car,
		// and the up sweep after it puts Car first again, under Engine, and Electric's long edge left of Vehicle.
		var graph = Build(
			"Vehicle Car Truck Electric Engine",
			Edge("Vehicle", "Car"),
			Edge("Vehicle", "Truck"),
			Edge("Electric", "Car"),
			Edge("Car", "Engine"));
		CycleBreaking.Run(graph);
		Layering.Run(graph);
		graph.Nodes[graph.IndexOf("Electric")].Layer = 0;
		graph.Nodes[graph.IndexOf("Vehicle")].Layer = 1;
		graph.Nodes[graph.IndexOf("Car")].Layer = 2;
		graph.Nodes[graph.IndexOf("Truck")].Layer = 2;
		graph.Nodes[graph.IndexOf("Engine")].Layer = 3;
		Ordering.Run(graph);

		Verify(() => Layers(graph) == "Electric | * Vehicle | Car Truck | Engine");
	}

	[Test]
	public void OrdersEachComponentAloneInComponentOrder()
	{
		// The component of r comes first, because its source r comes before the other component's source q.
		var graph = Build("p r s q", Edge("q", "p"), Edge("r", "s"));

		Verify(() => Order(graph) == "r q | s p");
	}

	[Test]
	public void LeavesAnEdgeWithinOneLayerOut()
	{
		var graph = Build("a b c", Edge("a", "b"), Edge("a", "c"));
		CycleBreaking.Run(graph);
		Layering.Run(graph);
		graph.Nodes[graph.IndexOf("c")].Layer = 0;
		Ordering.Run(graph);

		Verify(() => Layers(graph) == "a c | b");
		Verify(() => graph.Dummies.Count == 0);
	}

	[Test]
	public void RefusesAnEdgeThatEntersAnEarlierLayer()
	{
		var graph = Build("a b", Edge("a", "b"));
		CycleBreaking.Run(graph);
		Layering.Run(graph);
		graph.Nodes[graph.IndexOf("a")].Layer = 1;
		graph.Nodes[graph.IndexOf("b")].Layer = 0;

		var thrown = Throws<LayeredException>(() => Ordering.Run(graph));

		Verify(() => thrown.Message.Contains("enters layer 0 from layer 1", StringComparison.Ordinal));
	}

	[Test]
	public void RunsAgainFromTheGraphsLayers()
	{
		var graph = Build("a b c d", Edge("a", "b"), Edge("b", "c"), Edge("c", "d"), Edge("a", "d"));
		var first = Order(graph);

		Verify(() => Order(graph) == first);
		Verify(() => graph.Dummies.Count == 2);
		Verify(() => graph.Edges.Single(e => e.Id == "a-d").Dummies.Count == 2);
	}

	[Test]
	public void CountsTheCrossingsOfACompleteBipartiteGraph()
	{
		// Between two layers of three, every pair of edges whose upper ends and lower ends are in opposite orders crosses: 3 x 3.
		List<List<int>> order = [[0, 1, 2], [3, 4, 5]];
		var down = new List<int>?[6];
		for (var v = 0; v < 3; v++)
		{
			down[v] = [3, 4, 5];
		}

		Verify(() => Ordering.Crossings(order, down, new int[6]) == 9);
	}
}
