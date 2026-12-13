using SplashTheMusical.Layout.Layered;

namespace SplashTheMusical.Tests.Layout;

/// <summary>
/// The layered engine's S9 on nested graphs: a run per container, its layering and ordering, and the sketch placement
/// that sizes the clusters. The expectations are ELK's layouts of the probe file
/// <c>tests/SplashTheMusical.Conformance/Fixtures/elk-probes/clusters.txt</c>, by layout number, or of the corpus case
/// named on the test.
/// </summary>
public class LayeredNestedTests
{
	private static readonly LayeredGraphOptions Root = new(LayeredDirection.Down, LayeredHierarchy.IncludeChildren, 40);

	private static readonly LayeredGraphOptions Cluster = new(LayeredDirection.Down, LayeredHierarchy.IncludeChildren, 24, Padding: new LayeredPadding(24, 24, 24, 24));

	private static LayeredNode Leaf(string id, double width = 60, double height = 40) => new(id, width, height, []);

	private static LayeredNode Group(string id, LayeredGraphOptions options, params LayeredNode[] children) => new(id, 0, 0, children, options);

	private static LayeredNode Group(string id, params LayeredNode[] children) => Group(id, Cluster, children);

	private static LayeredEdge Edge(string source, string target) => new(source + "-" + target, source, target, []);

	private static (LayeredGraph Graph, List<Hierarchy.Run> Runs) Laid(LayeredNode[] nodes, params LayeredEdge[] edges)
	{
		var graph = LayeredGraph.Build(new LayeredInput(new LayeredNode("root", 0, 0, nodes, Root), edges));
		var runs = Hierarchy.Runs(graph);
		Hierarchy.BreakCycles(graph, runs);
		Hierarchy.Layer(graph, runs);
		Hierarchy.Order(graph, runs);
		return (graph, runs);
	}

	/// <summary>Each child of a container by its layer in the container's run, then its place in the layer.</summary>
	private static string Layers(LayeredGraph graph, string container)
	{
		var node = graph.Nodes[graph.IndexOf(container)];
		return string.Join(" | ", node.Children
			.GroupBy(c => graph.Nodes[c].Layer)
			.OrderBy(g => g.Key)
			.Select(g => string.Join(' ', g.OrderBy(c => graph.Nodes[c].Order).Select(c => graph.Nodes[c].Id))));
	}

	[VerifyTest]
	public void LayersAClusterAsOneNodeOfItsParent()
	{
		// Layout 1: S holds the path X, Y, and C beside it takes the same layer of the root.
		var (graph, _) = Laid(
			[Leaf("A"), Group("S", Leaf("X"), Leaf("Y")), Leaf("C"), Leaf("B")],
			Edge("A", "X"), Edge("X", "Y"), Edge("Y", "B"), Edge("A", "C"), Edge("C", "B"));

		Layers(graph, "root").Should().Be("A | S C | B");
		Layers(graph, "S").Should().Be("X | Y");
	}

	[VerifyTest]
	public void PullsANodeWhoseEdgeLeavesTheClusterToItsLastLayer()
	{
		// Layout 7: V's only edge leaves S, so V shares the last layer with W.
		var (graph, _) = Laid(
			[Leaf("A"), Group("S", Leaf("X"), Leaf("Y"), Leaf("W"), Leaf("V")), Leaf("B")],
			Edge("A", "X"), Edge("X", "Y"), Edge("Y", "W"), Edge("V", "B"));

		graph.Nodes[graph.IndexOf("V")].Layer.Should().Be(2);
		graph.Nodes[graph.IndexOf("W")].Layer.Should().Be(2);
	}

	[VerifyTest]
	public void StartsTheNodesNoPortJoinsAtTheFirstLayer()
	{
		// Layout 10: I has no edge and P to Q none that crosses the border, so both start at layer 0.
		var (graph, _) = Laid(
			[Leaf("A"), Group("S", Leaf("X"), Leaf("Y"), Leaf("W"), Leaf("I"), Leaf("P"), Leaf("Q")), Leaf("B")],
			Edge("A", "X"), Edge("X", "Y"), Edge("Y", "W"), Edge("W", "B"), Edge("P", "Q"));

		int Layer(string id) => graph.Nodes[graph.IndexOf(id)].Layer;
		Layer("I").Should().Be(0);
		Layer("P").Should().Be(0);
		Layer("Q").Should().Be(1);
		Layer("W").Should().Be(2);
	}

	[VerifyTest]
	public void OrdersTheTargetsOfAClusterByThePlacesOfItsPorts()
	{
		// flowchart/e2e-flowchart-pr-check-3-layout-elk-subgraphs: the edge to Backend leaves Frontend first, so
		// Backend comes before Auth, though Auth comes first in model order.
		var (graph, _) = Laid(
			[Group("Auth", Leaf("E")), Group("Backend", Leaf("C")), Group("Frontend", Leaf("A"), Leaf("B"))],
			Edge("A", "B"), Edge("B", "C"), Edge("B", "E"));

		Layers(graph, "root").Should().Be("Frontend | Backend Auth");
	}

	[VerifyTest]
	public void LetsTheEdgesFromOneNodeIntoAClusterShareAPort()
	{
		// flowchart/mermaider-spec-flowchart-nested-subgraphs: the edges from LB enter Outer through one port, so the
		// clusters they reach tie and keep their model order.
		var (graph, _) = Laid(
			[Group("Outer", Group("Inner2", Leaf("B1")), Group("Inner1", Leaf("A1"))), Leaf("LB")],
			Edge("LB", "Inner1"), Edge("LB", "Inner2"));

		Layers(graph, "Outer").Should().Be("Inner2 Inner1");
	}

	[VerifyTest]
	public void PacksTheComponentsOfASeparateContainerInRows()
	{
		// The probe of three boxes 100 square in a container laid out on its own: two in the first row and one below.
		var separate = Cluster with { Hierarchy = LayeredHierarchy.SeparateChildren };
		var (graph, runs) = Laid(
			[Leaf("A"), Group("S", separate, Leaf("K1", 100, 100), Leaf("K2", 100, 100), Leaf("K3", 100, 100))],
			Edge("A", "S"));
		Hierarchy.Sketch(graph, runs);

		string Box(string id) => $"{graph.Nodes[graph.IndexOf(id)].X} {graph.Nodes[graph.IndexOf(id)].Y}";
		Box("K1").Should().Be("24 24");
		Box("K2").Should().Be("148 24");
		Box("K3").Should().Be("24 148");
		graph.Nodes[graph.IndexOf("S")].Width.Should().Be(272);
		graph.Nodes[graph.IndexOf("S")].Height.Should().Be(272);
	}

	[VerifyTest]
	public void GrowsABorderByItsPaddingHeaderAndMinimumWidth()
	{
		// flowchart/e2e-flowchart-visual-check-5064-should-render-when-subgraph-child-has-links-to-outside-node-and-subgraph:
		// In is 48 below the top of Sub, 24 of padding, the header 19 high and 5.
		var options = Cluster with { Header = (24.921875, 19), MinimumSize = (232.921875, 0) };
		var border = Hierarchy.Border(options, LayeredDirection.Down, 152, 45);

		border.Y.Should().Be(48);
		border.Height.Should().Be(117);
		border.Width.Should().Be(232.921875);
		border.X.Should().Be(24 + ((232.921875 - 200) / 2));
	}
}
