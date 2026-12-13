using SplashTheMusical.Layout.Layered;

namespace SplashTheMusical.Tests.Layout;

/// <summary>
/// The layered engine's S5 placement after S1, S2 and S3. Each expectation is ELK's layout of the same graph: a layout of
/// a probe file in <c>tests/SplashTheMusical.Conformance/Fixtures/elk-probes</c>, which <c>mise run elk-probe</c> prints,
/// or the recording of the corpus case the test names.
/// </summary>
public class LayeredPlacementTests
{
	private static readonly LayeredNode[] AlignmentNodes = [Node("x", 60, 100), Node("a", 60, 40), Node("b", 60, 40)];

	private static LayeredNode Node(string id, double width, double height) => new(id, width, height, []);

	private static LayeredEdge Edge(string source, string target, params LayeredLabel[] labels) =>
		new(source + "-" + target, source, target, labels);

	private static LayeredLabel Centre(double width, double height) => new(width, height, LabelPlacement.Center, true);

	private static LayeredGraph Run(LayeredNode root, params LayeredEdge[] edges)
	{
		var graph = LayeredGraph.Build(new LayeredInput(root, edges));
		CycleBreaking.Run(graph);
		Layering.Run(graph);
		Ordering.Run(graph);
		Placement.Run(graph);
		return graph;
	}

	/// <summary>
	/// Lays the nodes and edges out under a root with mermaid's spacing base of 40, and gives the root's size and each
	/// node's place, rounded to 0.01.
	/// </summary>
	private static string Place(LayeredDirection direction, LayeredNode[] nodes, params LayeredEdge[] edges)
	{
		var graph = Run(new LayeredNode("root", 0, 0, nodes, new LayeredGraphOptions(direction, LayeredHierarchy.IncludeChildren, 40, PortsSurrounding: 12)), edges);
		return string.Join(", ", graph.Nodes.Select(n => n.Id == "root" ? $"root {Round(n.Width)}x{Round(n.Height)}" : $"{n.Id} {Round(n.X)},{Round(n.Y)}"));
	}

	private static string Place(LayeredNode[] nodes, params LayeredEdge[] edges) => Place(LayeredDirection.Down, nodes, edges);

	private static string Round(double value) => Math.Round(value, 2).ToString(System.Globalization.CultureInfo.InvariantCulture);

	[VerifyTest]
	public void PutsANodeWithEdgesToTheNextLayerAtItsLayersFarSide()
	{
		// layer-alignment.txt, layout 1.
		var placed = Place(AlignmentNodes, Edge("x", "b"), Edge("a", "b"));

		placed.Should().Be("root 184x204, x 12,12, a 112,72, b 62,152");
	}

	[VerifyTest]
	public void PutsANodeWithEdgesFromThePreviousLayerAtItsLayersNearSide()
	{
		// layer-alignment.txt, layout 2.
		var placed = Place(AlignmentNodes, Edge("b", "x"), Edge("b", "a"));

		placed.Should().Be("root 184x204, x 12,92, a 112,92, b 62,12");
	}

	[VerifyTest]
	public void CentresANodeWithEdgesOnBothSidesInItsLayer()
	{
		// port-alignment.txt, layout 1.
		var placed = Place(
			[Node("x", 60, 100), Node("a", 60, 40), Node("p", 60, 40), Node("b", 60, 40)],
			Edge("p", "x"),
			Edge("x", "b"),
			Edge("p", "a"),
			Edge("a", "b"));

		placed.Should().Be("root 184x284, x 12,92, a 112,122, p 62,12, b 62,232");
	}

	[VerifyTest]
	public void AlignsTheEndsOfAnEdgeRatherThanTheCentresOfItsNodes()
	{
		// port-alignment.txt, layout 2: b sits over the second of e's two ends.
		var placed = Place(
			[Node("a", 60, 40), Node("b", 60, 40), Node("c", 60, 40), Node("d", 60, 40), Node("e", 60, 40)],
			Edge("a", "c"),
			Edge("a", "d"),
			Edge("a", "e"),
			Edge("b", "e"));

		placed.Should().Be("root 290.67x144, a 112,12, b 218.67,12, c 12,92, d 112,92, e 212,92");
	}

	[VerifyTest]
	public void GivesACentreLabelALayerOfItsOwn()
	{
		// label-layer.txt, layout 2.
		var placed = Place([Node("a", 60, 40), Node("b", 60, 40)], Edge("a", "b", Centre(50, 21)));

		placed.Should().Be("root 84x205, a 12,12, b 12,153");
	}

	[VerifyTest]
	public void KeepsACentreLabelANodesSpaceFromANode()
	{
		// label-layer.txt, layout 3: the label shares b's layer, 40 to its right.
		var placed = Place([Node("a", 60, 40), Node("b", 60, 40), Node("c", 60, 40)], Edge("a", "b"), Edge("a", "c", Centre(50, 21)));

		placed.Should().Be("root 179x224, a 59.5,12, b 12,92, c 107,172");
	}

	[VerifyTest]
	public void LaysTheLayersOutAlongEachDirection()
	{
		// layer-alignment.txt, layout 1, with elk.direction set.
		var right = Place(LayeredDirection.Right, AlignmentNodes, Edge("x", "b"), Edge("a", "b"));
		var up = Place(LayeredDirection.Up, AlignmentNodes, Edge("x", "b"), Edge("a", "b"));
		var left = Place(LayeredDirection.Left, AlignmentNodes, Edge("x", "b"), Edge("a", "b"));

		right.Should().Be("root 184x204, x 12,12, a 12,152, b 112,97");
		up.Should().Be("root 184x204, x 12,92, a 112,92, b 62,12");
		left.Should().Be("root 184x204, x 112,12, a 112,152, b 12,97");
	}

	[VerifyTest]
	public void PutsTheLoneEndOfAShortSideHalfThePortInsetFromItsStart()
	{
		// state/docs-stateDiagram-010: the edges leave the start circle and enter the end circle 10 from their left.
		var placed = Place([Node("start", 14, 14), Node("s1", 136, 37), Node("end", 14.013293266296387, 14)], Edge("start", "s1"), Edge("s1", "end"));

		placed.Should().Be("root 160x169, start 70,12, s1 12,66, end 70,143");
	}

	[VerifyTest]
	public void SplitsAJogWhenEitherOrderLaysItAlongAnother()
	{
		// flowchart/parser-flow-node-data-007: D to G and E to F cross between the layers, and ELK routes E to F on two
		// tracks round D to G's one, so the gap is 20 + 20 + 20 + 20.
		var placed = Place(
			[Node("D", 150, 51), Node("E", 150, 51), Node("F", 152, 45), Node("G", 150, 51)],
			Edge("D", "F"),
			Edge("D", "G"),
			Edge("E", "F"),
			Edge("E", "G"));

		placed.Should().Be("root 366x206, D 12.67,12, E 204,12, F 12,143, G 204,143");
	}

	[VerifyTest]
	public void MakesRoomForHeadAndTailLabels()
	{
		// class/parser-classdiagram-036: the tail labels below Student and the head labels above IdCard and Bike widen
		// the gaps on either side of the centre labels' layer.
		static LayeredLabel[] Labels(double centre) =>
		[
			Centre(centre, 21),
			new(6.125, 16.5, LabelPlacement.Tail, false),
			new(18.125, 28.5, LabelPlacement.Head, false),
		];

		var placed = Place(
			[Node("Student", 149.6484375, 114), Node("IdCard", 131.765625, 135), Node("Bike", 124.3828125, 135)],
			Edge("Student", "IdCard", Labels(42.015625)),
			Edge("Student", "Bike", Labels(30.359375)));

		placed.Should().Be("root 320.15x427, Student 87.1,12, IdCard 12,280, Bike 183.77,280");
	}

	[VerifyTest]
	public void MakesRoomForASelfLoopAndItsLabelBeforeTheNode()
	{
		// er/parser-erdiagram-004.
		var placed = Place([Node("NODE", 100, 81)], new LayeredEdge("loop", "NODE", "NODE", [Centre(49.046875, 21)]));

		placed.Should().Be("root 197.05x105, NODE 85.05,12");
	}

	[VerifyTest]
	public void PlacesComponentsInTheLayersTheyShare()
	{
		// er/parser-erdiagram-044: the lone node follows CUSTOMER by 40 in the first layer, inside the width of the
		// other component's wider second layer.
		var placed = Place(
			[Node("CUSTOMER", 119.859375, 81), Node("ADDRESS", 160, 102), Node("lone", 100, 81)],
			Edge("CUSTOMER", "ADDRESS", Centre(22.578125, 21)));

		placed.Should().Be("root 303.93x308, CUSTOMER 32.07,12, ADDRESS 12,194, lone 191.93,12");
	}

	[VerifyTest]
	public void SizesAContainerFromItsChildrenUntilS9()
	{
		var inner = new LayeredNode(
			"K",
			0,
			0,
			[Node("a", 60, 40), Node("b", 60, 40)],
			new LayeredGraphOptions(LayeredDirection.Down, LayeredHierarchy.IncludeChildren, 24, Padding: new LayeredPadding(24, 24, 24, 24)));
		var graph = Run(new LayeredNode("root", 0, 0, [inner], new LayeredGraphOptions(LayeredDirection.Down, LayeredHierarchy.IncludeChildren, 40, PortsSurrounding: 12)), Edge("a", "b"));

		var k = graph.Nodes[graph.IndexOf("K")];
		var a = graph.Nodes[graph.IndexOf("a")];
		k.X.Should().Be(-12);
		k.Y.Should().Be(-12);
		k.Width.Should().Be(108);
		k.Height.Should().Be(168);
		a.X.Should().Be(24);
		a.Y.Should().Be(24);
	}
}
