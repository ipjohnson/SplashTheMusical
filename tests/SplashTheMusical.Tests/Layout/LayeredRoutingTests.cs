using SplashTheMusical.Layout.Layered;

namespace SplashTheMusical.Tests.Layout;

/// <summary>
/// The layered engine's S4 ports and S6 routing after the stages before them. Each expectation is ELK's route of the
/// same graph, from a layout of the probe file <c>routing.txt</c> or <c>order-tie.txt</c> in
/// <c>tests/SplashTheMusical.Conformance/Fixtures/elk-probes</c>, which <c>mise run elk-probe</c> prints.
/// </summary>
public class LayeredRoutingTests
{
	private static LayeredNode Node(string id, double width = 60, double height = 40) => new(id, width, height, []);

	private static LayeredEdge Edge(string id, string source, string target, params LayeredLabel[] labels) =>
		new(id, source, target, labels);

	/// <summary>
	/// Lays the nodes and edges out under a root with mermaid's spacing base of 40 and gives each edge's route, rounded
	/// to 0.01. When <paramref name="order"/> is given, each layer is put in the order of its ids first, which is ELK's
	/// order where the engine's ordering differs from it.
	/// </summary>
	private static string Route(LayeredDirection direction, LayeredNode[] nodes, LayeredEdge[] edges, string[]? order = null)
	{
		var root = new LayeredNode("root", 0, 0, nodes, new LayeredGraphOptions(direction, LayeredHierarchy.IncludeChildren, 40, PortsSurrounding: 12));
		var graph = LayeredGraph.Build(new LayeredInput(root, edges));
		CycleBreaking.Run(graph);
		Layering.Run(graph);
		Ordering.Run(graph);
		if (order is not null)
		{
			foreach (var layer in graph.Layers)
			{
				layer.Sort((a, b) => Array.IndexOf(order, graph.Nodes[a].Id).CompareTo(Array.IndexOf(order, graph.Nodes[b].Id)));
			}
		}

		Routing.Run(graph, Placement.Run(graph));
		return string.Join("; ", graph.Edges.Select(e => $"{e.Id} {string.Join(" ", e.Route!.Points.Select(p => $"{Round(p.X)},{Round(p.Y)}"))}"));
	}

	private static string Route(LayeredNode[] nodes, params LayeredEdge[] edges) => Route(LayeredDirection.Down, nodes, edges);

	private static string Round(double value) => Math.Round(value, 2).ToString(System.Globalization.CultureInfo.InvariantCulture);

	private static Routing.Jog Jog(int link, double start, double end) => new(link, start, end);

	[VerifyTest]
	public void RunsALongEdgeStraightFromItsSourceWhenItsDummiesHaveRoom()
	{
		// flowchart/e2e-flowchart-nightly-check-shape-themes-01-connect-all-shapes-with-each-other, where ELK routes
		// L_n11_n33_0 straight down from n11 and jogs once before n33. One of the four alignments leaves its first dummy a
		// block of its own, which Brandes–Köpf's straightening moves under n11's end.
		var ids = new[] { "n00", "n11", "n22", "n33", "n44" };
		var nodes = new[] { Node("n00", 192, 192), Node("n11", 152, 130.5), Node("n22", 160.125, 75), Node("n33", 213, 213), Node("n44", 30, 30) };
		var edges = ids.SelectMany((a, i) => ids.Skip(i + 1).Select(b => Edge($"{a}-{b}", a, b))).ToArray();
		var root = new LayeredNode("root", 0, 0, nodes, new LayeredGraphOptions(LayeredDirection.Down, LayeredHierarchy.IncludeChildren, 40, PortsSurrounding: 12));
		var graph = LayeredGraph.Build(new LayeredInput(root, edges));
		CycleBreaking.Run(graph);
		Layering.Run(graph);
		Ordering.Run(graph);
		Routing.Run(graph, Placement.Run(graph));

		var points = graph.Edges.Single(e => e.Id == "n11-n33").Route!.Points;
		points.Should().HaveCount(4);
		Math.Abs(points[0].X - points[1].X).Should().BeLessThan(0.01);
	}

	[VerifyTest]
	[Row(58, 2, "e0 82,52 82,72 42,72 42,92; e1 102,52 102,72 142,72 142,92")]
	[Row(100, 2, "e0 82,52 82,72 42,72 42,92; e1 102,52 102,72 142,72 142,92")]
	[Row(58, 3, "e0 123,52 123,72 42,72 42,92; e1 142,52 142,92; e2 161,52 161,72 242,72 242,92")]
	[Row(6, 3, "e0 149,52 149,92 42,92 42,112; e1 142,52 142,112; e2 135,52 135,72 242,72 242,112")]
	public void CentresTheEndsOfACenterPortsNode(double width, int count, string expected)
	{
		// port-center.txt, layouts 7, 12, 8 and 23: half the base apart round the centre, or spread from 10 to the
		// width less 10 when that does not fit.
		var targets = Enumerable.Range(0, count).Select(i => Node($"t{i}")).ToArray();
		var nodes = targets.Prepend(new LayeredNode("s", width, 40, [], CenterPorts: true)).ToArray();
		var edges = targets.Select((t, i) => Edge($"e{i}", "s", t.Id)).ToArray();

		var routes = Route(nodes, edges);

		routes.Should().Be(expected);
	}

	[VerifyTest]
	public void GivesTwoJogsWhoseRunsDoNotOverlapOneTrack()
	{
		// order-tie.txt, layout 2, whose second layer ELK orders b, c.
		var routes = Route(LayeredDirection.Down, [Node("a"), Node("c"), Node("b")], [Edge("e0", "a", "b"), Edge("e1", "a", "c")], ["a", "b", "c"]);

		routes.Should().Be("e0 85.33,52 85.33,72 42,72 42,92; e1 98.67,52 98.67,72 142,72 142,92");
	}

	[VerifyTest]
	public void RunsStraightThroughACentreLabelNarrowerThanThePortInset()
	{
		// routing.txt, layout 1.
		var routes = Route([Node("a"), Node("b")], Edge("e0", "a", "b", new LayeredLabel(10, 18, LabelPlacement.Center, true)));

		routes.Should().Be("e0 42,52 42,150");
	}

	[VerifyTest]
	public void StartsAReversedEdgeAtItsSource()
	{
		// routing.txt, layout 2.
		var routes = Route([Node("a"), Node("b", 100)], Edge("e0", "a", "b"), Edge("e1", "b", "a"));

		routes.Should().Be("e0 55.33,52 55.33,72 48.67,72 48.67,92; e1 75.33,92 75.33,72 68.67,72 68.67,52");
	}

	[VerifyTest]
	public void MirrorsTheRoutesOfAGraphLaidOutUp()
	{
		// routing.txt, layout 3, whose second layer ELK orders b, c.
		var routes = Route(LayeredDirection.Up, [Node("a"), Node("c"), Node("b")], [Edge("e0", "a", "b"), Edge("e1", "a", "c")], ["a", "b", "c"]);

		routes.Should().Be("e0 85.33,92 85.33,72 42,72 42,52; e1 98.67,92 98.67,72 142,72 142,52");
	}

	[VerifyTest]
	public void SplitsTheLaterOfTwoJogsThatWouldRunAlongEachOther()
	{
		// routing.txt, layout 4, whose second layer ELK orders d, c.
		var routes = Route(
			LayeredDirection.Down,
			[Node("a"), Node("b"), Node("c"), Node("d")],
			[Edge("e1", "b", "d"), Edge("e0", "a", "c"), Edge("e2", "a", "d"), Edge("e3", "b", "c")],
			["a", "b", "d", "c"]);

		routes.Should().Be("e1 135.33,52 135.33,72 92,72 92,112 48.67,112 48.67,132; e0 48.67,52 48.67,92 135.33,92 135.33,132; e2 35.33,52 35.33,132; e3 148.67,52 148.67,132");
	}

	[VerifyTest]
	public void SplitsTheJogFromTheLaterNodeWhateverTheEdgeOrder()
	{
		// routing.txt, layout 5: b to c is split though a to d comes first in model order.
		var routes = Route([Node("a", 152, 45), Node("b", 152, 45), Node("c", 152, 45), Node("d", 152, 45)], Edge("e0", "a", "c"), Edge("e1", "a", "d"), Edge("e2", "b", "c"), Edge("e3", "b", "d"));

		routes.Should().Be("e0 66,57 66,137; e1 110,57 110,97 258,97 258,137; e2 258,57 258,77 184,77 184,117 110,117 110,137; e3 302,57 302,137");
	}

	[VerifyTest]
	public void PutsTheJogThatCrossesFewerEndsFirst()
	{
		// The first jog's end is inside the second's run, and the second's start inside the first's: with the first on
		// the earlier track both cross, and with the second there neither does.
		var plan = Routing.Tracks([Jog(0, 40, 228), Jog(1, 168, 230)], 20);

		plan.Count.Should().Be(2);
		plan.Track[0].Should().Be(1);
		plan.Track[1].Should().Be(0);
	}

	[VerifyTest]
	public void PutsTheLaterJogFirstOnATie()
	{
		// state/docs-stateDiagram-001: each order crosses one end, and ELK puts edge5, the later jog, on the earlier track.
		var plan = Routing.Tracks([Jog(0, 12, 73), Jog(1, 101, 71)], 20);

		plan.Count.Should().Be(2);
		plan.Track[0].Should().Be(1);
		plan.Track[1].Should().Be(0);
		plan.Split.All(s => s < 0).Should().BeTrue();
	}

	[VerifyTest]
	public void GivesJogsWhoseRunsDoNotOverlapOneTrack()
	{
		var plan = Routing.Tracks([Jog(0, 85, 42), Jog(1, 99, 142)], 20);

		plan.Count.Should().Be(1);
		plan.Track.All(t => t == 0).Should().BeTrue();
	}

	[VerifyTest]
	public void GivesJogsWhoseRunsDoNotOverlapButWouldLieAlongEachOtherTwoTracks()
	{
		// flowchart/e2e-flowchart-nightly-check-shape-themes-07-connect-all-shapes-with-each-other: n00's jog to n22 ends
		// 9.5 before its jog to n33 starts, and ELK routes the jog to n33 on the first track and the one to n22 on the
		// second. Its jog to n11, which leaves the other way, shares the first.
		var plan = Routing.Tracks([Jog(0, 128.5, 88), Jog(1, 161, 184), Jog(2, 193.5, 214.25)], 20);

		plan.Count.Should().Be(2);
		plan.Track[0].Should().Be(0);
		plan.Track[1].Should().Be(1);
		plan.Track[2].Should().Be(0);
	}

	[VerifyTest]
	public void KeepsTwoJogsWhoseRunsAreHalfTheEdgeSpacingApartUnsplit()
	{
		// state/e2e-state-diagram-v2-nightly-check-basic-states-neo-look-neo-theme: edge7 and edge2 would run 17.4 and
		// 7.7 apart, and ELK routes both on one track each, edge7 first.
		var plan = Routing.Tracks([Jog(0, 180.6, 257), Jog(1, 239.6, 188.33)], 20);

		plan.Count.Should().Be(2);
		plan.Track[0].Should().Be(0);
		plan.Track[1].Should().Be(1);
		plan.Split.All(s => s < 0).Should().BeTrue();
	}
}
