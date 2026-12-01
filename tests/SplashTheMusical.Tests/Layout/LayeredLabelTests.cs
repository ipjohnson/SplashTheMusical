using System.Globalization;
using SplashTheMusical.Layout.Layered;

namespace SplashTheMusical.Tests.Layout;

/// <summary>
/// The layered engine's S7 self loops and S8 labels after the stages before them. Each expectation is ELK's layout of
/// the same graph, from a layout of the probe file <c>labels.txt</c> or <c>self-loop.txt</c> in
/// <c>tests/SplashTheMusical.Conformance/Fixtures/elk-probes</c>, which <c>mise run elk-probe</c> prints.
/// </summary>
public class LayeredLabelTests
{
	private static LayeredNode Node(string id, double width = 60, double height = 40) => new(id, width, height, []);

	private static LayeredEdge Edge(string id, string source, string target, params LayeredLabel[] labels) =>
		new(id, source, target, labels);

	private static LayeredLabel Centre(double width, double height = 21) => new(width, height, LabelPlacement.Center, true);

	private static LayeredLabel Head(double width, double height) => new(width, height, LabelPlacement.Head, false);

	private static LayeredLabel Tail(double width, double height) => new(width, height, LabelPlacement.Tail, false);

	/// <summary>
	/// Lays the nodes and edges out under a root with mermaid's spacing base of 40 through every stage up to S8, and
	/// returns the graph's layout.
	/// </summary>
	private static LayeredLayout Lay(LayeredDirection direction, LayeredNode[] nodes, params LayeredEdge[] edges)
	{
		var root = new LayeredNode("root", 0, 0, nodes, new LayeredGraphOptions(direction, LayeredHierarchy.IncludeChildren, 40, PortsSurrounding: 12));
		var graph = LayeredGraph.Build(new LayeredInput(root, edges));
		CycleBreaking.Run(graph);
		Layering.Run(graph);
		Ordering.Run(graph);
		var geometry = Placement.Run(graph);
		Routing.Run(graph, geometry);
		SelfLoops.Run(graph, geometry);
		SplashTheMusical.Layout.Layered.Labels.Run(graph, geometry);
		return graph.ToLayout();
	}

	private static LayeredLayout Lay(LayeredNode[] nodes, params LayeredEdge[] edges) => Lay(LayeredDirection.Down, nodes, edges);

	private static string Box(LayeredBox box) => $"{Round(box.X)},{Round(box.Y)} {Round(box.Width)}x{Round(box.Height)}";

	private static string Labels(LayeredLayout layout, string edge) => string.Join("; ", layout.Edges[edge].Labels.Select(Box));

	private static string Points(LayeredLayout layout, string edge) => string.Join(" ", layout.Edges[edge].Points.Select(p => $"{Round(p.X)},{Round(p.Y)}"));

	private static string Round(double value) => Math.Round(value, 2).ToString(CultureInfo.InvariantCulture);

	[Test]
	public void RoutesASelfLoopOnTheSideBeforeItsNode()
	{
		// self-loop.txt, layout 1.
		var layout = Lay([Node("a"), Node("b")], Edge("e0", "a", "b"), Edge("e1", "a", "a"));

		Verify(() => Box(layout.Nodes["a"]) == "32,12 60x40");
		Verify(() => Points(layout, "e1") == "32,29.33 12,29.33 12,34.67 32,34.67");
	}

	[Test]
	public void NestsTheLoopsOfOneNodeInModelOrder()
	{
		// self-loop.txt, layout 2.
		var layout = Lay([Node("a")], Edge("e0", "a", "a"), Edge("e1", "a", "a"));

		Verify(() => Points(layout, "e0") == "52,30.4 32,30.4 32,33.6 52,33.6");
		Verify(() => Points(layout, "e1") == "52,27.2 12,27.2 12,36.8 52,36.8");
	}

	[Test]
	public void StacksTheLabelsOfASelfLoopBesideIt()
	{
		// labels.txt, layout 3: the stack of three labels is longer than the node, which moves down by the difference's half.
		var layout = Lay([Node("a", 80, 60)], Edge("e0", "a", "a", Centre(40), Tail(6, 16.5), Head(28, 28.5)));

		Verify(() => Box(layout.Nodes["a"]) == "76,15 80x60");
		Verify(() => Points(layout, "e0") == "76,39 56,39 56,51 76,51");
		Verify(() => Labels(layout, "e0") == "12,12 40x21; 46,33 6x16.5; 24,49.5 28x28.5");
	}

	[Test]
	public void PutsTheLabelOfALongEdgeOnItsFirstDummyOfTwo()
	{
		// labels.txt, layout 1.
		var layout = Lay([Node("a"), Node("b"), Node("c"), Node("d")], Edge("e0", "a", "b"), Edge("e1", "b", "c"), Edge("e2", "c", "d"), Edge("e3", "a", "d", Centre(50)));

		Verify(() => Labels(layout, "e3") == "112,101.5 50x21");
	}

	[Test]
	public void CentresALabelOnItsLayerWithTheHeadLabelsOfItsNodes()
	{
		// labels.txt, layout 2: the layer of b starts with e0's head label, and e2's label is centred on both.
		var layout = Lay([Node("a"), Node("b"), Node("c")], Edge("e0", "a", "b", Head(18, 28.5)), Edge("e1", "b", "c"), Edge("e2", "a", "c", Centre(50)));

		Verify(() => Box(layout.Nodes["b"]) == "12,124.5 60x40");
		Verify(() => Labels(layout, "e0") == "47,92 18x28.5");
		Verify(() => Labels(layout, "e2") == "112,117.75 50x21");
	}

	[Test]
	public void StacksHeadLabelsThatWouldOverlap()
	{
		// labels.txt, layout 4: the two ends on c are 3.33 apart, so e1's head label sits beyond e0's.
		var layout = Lay([Node("a"), Node("b"), Node("c", 30)], Edge("e0", "a", "c", Head(16, 28.5)), Edge("e1", "b", "c", Head(16, 28.5)));

		Verify(() => Box(layout.Nodes["c"]) == "77,153 30x40");
		Verify(() => Labels(layout, "e0") == "95.33,120.5 16x28.5");
		Verify(() => Labels(layout, "e1") == "98.67,92 16x28.5");
	}

	[Test]
	public void PlacesLabelsAndLoopsOfAGraphLaidOutRight()
	{
		// labels.txt, layout 5.
		var layout = Lay(LayeredDirection.Right, [Node("a"), Node("b")], Edge("e0", "a", "b", Centre(50), Tail(6, 16.5)), Edge("e1", "b", "b", Centre(30)));

		Verify(() => Box(layout.Nodes["b"]) == "212,57 60x40");
		Verify(() => Labels(layout, "e0") == "122,66 50x21; 76,82 6x16.5");
		Verify(() => Points(layout, "e1") == "236,57 236,37 248,37 248,57");
		Verify(() => Labels(layout, "e1") == "227,12 30x21");
	}

	[Test]
	public void GivesALabelWithoutASizeTheEmptyBox()
	{
		var layout = Lay([Node("a"), Node("b")], Edge("e0", "a", "b", Centre(0, 0)), Edge("e1", "a", "a", Centre(0, 0)));

		Verify(() => Labels(layout, "e0") == "0,0 0x0");
		Verify(() => Labels(layout, "e1") == "0,0 0x0");
	}

	[Test]
	public void StacksEndLabelsOnlyWhereTheyOverlap()
	{
		var offsets = SplashTheMusical.Layout.Layered.Labels.Stack([(0, 10, 20), (20, 10, 20), (5, 10, 15), (8, 4, 6)]);

		Verify(() => string.Join(" ", offsets) == "4 4 24 39");
	}
}
