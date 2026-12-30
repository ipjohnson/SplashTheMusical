using SplashTheMusical.Layout.Swimlane;

namespace SplashTheMusical.Tests.Layout.Swimlane;

public class SwimlaneLayoutTests
{
	// Node 22's localeCompare sort of the same strings.
	private static readonly string[] V8Order =
	[
		"__swimlane_default__", "_x", "-x", "0", "10", "9", "a", "A", "a b", "a_b", "a-b", "a.b", "a'b", "a\"b", "a\\b", "a`b", "a1",
		"A1", "a10", "a2", "ab", "aB", "Ab", "AB", "b", "B", "edge-label-A-B-L_A_B_0", "L_A_B_0", "L-A-B", "placeholder-10",
		"placeholder-2", "x,y", "x;y", "x:y", "x!y", "x?y", "x(y", "x[y", "x{y", "x@y", "x*y", "x/y", "x&y", "x#y", "x%y", "x^y",
		"x+y", "x<y", "x=y", "x>y", "x|y", "x~y", "x$y", "z", "Z",
	];

	[VerifyTest]
	public void CollationSortsAsV8()
	{
		var shuffled = V8Order.Reverse().ToList();
		shuffled.Sort(JsCollation.Compare);

		shuffled.Should().Equal(V8Order);
	}

	[VerifyTest]
	public void CollationEqualsOnlyTheSameString()
	{
		JsCollation.Compare("ab", "ab").Should().Be(0);
		JsCollation.Compare("Ab", "aB").Should().Be(1);
		JsCollation.Compare("a-b", "ab").Should().Be(-1);
	}

	private static SwimlaneGraph OneLane()
	{
		var graph = new SwimlaneGraph();
		graph.Nodes.Add(new SwimlaneNode { Id = "L", IsGroup = true, Padding = 8 });
		graph.Nodes.Add(new SwimlaneNode { Id = "A", ParentId = "L", Width = 100, Height = 40 });
		graph.Nodes.Add(new SwimlaneNode { Id = "B", ParentId = "L", Width = 100, Height = 40 });
		graph.Edges.Add(new SwimlaneEdge { Id = "e", Start = "A", End = "B" });
		return graph;
	}

	/// <summary>The left, right, top and bottom of <paramref name="lane"/>'s title band.</summary>
	private static double[] TitleEdges(SwimlaneNode lane)
	{
		var band = NotNull(lane.TitleRect);
		return [band.Left, band.Right, band.Top, band.Bottom];
	}

	[VerifyTest]
	public void PlacesAChainInOneLane()
	{
		var graph = OneLane();

		SwimlaneLayout.Place(graph, new SwimlaneOptions { NodeGap = 50, LayerGap = 50 }).Should().BeTrue();

		var (lane, a, b) = (graph.Nodes[0], graph.Nodes[1], graph.Nodes[2]);
		new[] { a.X, a.Y, b.X, b.Y }.Should().Equal([0, 20, 0, 110]);
		// The lane is the nodes' width with 20 on each side, and their height with the 36 of a header above and below.
		new[] { lane.X, lane.Y, lane.Width, lane.Height }.Should().Equal([0, 65, 140, 202]);
		TitleEdges(lane).Should().Equal([-70, 70, -36, -15]);
	}

	[VerifyTest]
	public void BottomToTopMirrorsTheRanks()
	{
		var graph = OneLane();

		SwimlaneLayout.Place(graph, new SwimlaneOptions { NodeGap = 50, LayerGap = 50, Direction = "BT" }).Should().BeTrue();

		var (lane, a, b) = (graph.Nodes[0], graph.Nodes[1], graph.Nodes[2]);
		new[] { a.Y, b.Y, lane.Y }.Should().Equal([110, 20, 65]);
		TitleEdges(lane).Should().Equal([-70, 70, 145, 166]);
	}

	[VerifyTest]
	public void TitleBandRisesAboveAnEdgeAcrossIt()
	{
		var graph = OneLane();
		SwimlaneLayout.Place(graph, new SwimlaneOptions { NodeGap = 50, LayerGap = 50 });
		graph.Edges[0].Points = [new SwimlanePoint(-60, -20), new SwimlanePoint(60, -20)];

		SwimlaneTitleBands.Apply(graph, "TB");

		// The band ends at -15, so the edge at -20 lifts it by 5 and the clearance of 4.
		var lane = graph.Nodes[0];
		new[] { lane.Y, lane.Height }.Should().Equal([65 - 4.5, 202 + 9]);
		TitleEdges(lane).Should().Equal([-70, 70, -45, -24]);
	}
}
