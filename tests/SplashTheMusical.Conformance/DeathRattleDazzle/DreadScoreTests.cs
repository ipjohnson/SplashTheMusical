using SplashTheMusical.Diagrams;
using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Conformance.DeathRattleDazzle;

/// <summary>Each measure of <see cref="DreadScore"/> on a drawing made by hand for it.</summary>
public class DreadScoreTests
{
	[VerifyTest]
	public void CrossingsCountPerPairAndOncePerPointAsDrawn()
	{
		// Two traces share the line x = 50 and a third crosses it there, and a fourth trace crosses the third at x = 150.
		var drawing = new Drawing(8, 4);
		drawing.Edge(0, 1, 2, (50, 0), (50, 100));
		drawing.Edge(1, 2, 3, (50, 20), (50, 80));
		drawing.Edge(2, 4, 5, (0, 50), (200, 50));
		drawing.Edge(3, 6, 7, (150, 0), (150, 100));

		var score = drawing.Score();

		score.Crossings.Should().Be(3);
		score.CrossingsDrawn.Should().Be(2);
	}

	[VerifyTest]
	public void BendsCountTurnsPerTraceAndOncePerPointAsDrawn()
	{
		// Two traces leave one port together and turn at one point, and a third has a point on a straight run.
		var drawing = new Drawing(5, 3);
		drawing.Edge(0, 0, 1, (0, 0), (0, 50), (100, 50));
		drawing.Edge(1, 0, 2, (0, 0), (0, 50), (-100, 50));
		drawing.Edge(2, 3, 4, (300, 0), (300, 25), (300, 50));

		var score = drawing.Score();

		score.Bends.Should().Be(2);
		score.BendsDrawn.Should().Be(1);
	}

	[VerifyTest]
	public void AStraightEdgeIsOneWhoseTraceDoesNotTurn()
	{
		var drawing = new Drawing(4, 2);
		drawing.Edge(0, 0, 1, (0, 0), (0, 25), (0, 50));
		drawing.Edge(1, 2, 3, (100, 0), (100, 20), (120, 20), (120, 50));

		var score = drawing.Score();

		score.Edges.Should().Be(2);
		score.StraightEdges.Should().Be(1);
	}

	[VerifyTest]
	[Row(0, 1)]
	[Row(1, 2)]
	[Row(2, 1)]
	[Row(3, 2)]
	public void AnEdgeAgainstTheFlowEndsNoFurtherAlongTheDirection(int direction, int against)
	{
		// Node 1 is below node 0 and node 2 beside it, on its right.
		var drawing = new Drawing(3, 2, (DreadDirection)direction);
		drawing.Node(0, 0, 0);
		drawing.Node(1, 0, 100);
		drawing.Node(2, 100, 0);
		drawing.Edge(0, 0, 1, (0, 10), (0, 90));
		drawing.Edge(1, 0, 2, (20, 0), (80, 0));

		drawing.Score().AgainstFlow.Should().Be(against);
	}

	[VerifyTest]
	public void TheLineDrawnCountsAStretchTwoTracesShareOnce()
	{
		var drawing = new Drawing(3, 2);
		drawing.Edge(0, 0, 1, (0, 0), (0, 100), (50, 100));
		drawing.Edge(1, 0, 2, (0, 0), (0, 100), (-30, 100));

		var score = drawing.Score();

		score.Length.Should().BeApproximately(280, 1e-9);
		score.Ink.Should().BeApproximately(180, 1e-9);
	}

	[VerifyTest]
	public void TheShapeIsTheSizeAndTheNodesOwnArea()
	{
		var drawing = new Drawing(2, 0);
		drawing.Result.Width = 200;
		drawing.Result.Height = 100;
		drawing.Node(0, 20, 20, 40, 20);
		drawing.Node(1, 120, 60, 20, 10);

		var score = drawing.Score();

		(score.Width, score.Height, score.Area, score.NodeArea).Should().Be((200.0, 100.0, 20_000.0, 1000.0));
	}

	[VerifyTest]
	public void ALabelTouchesANodeAnotherTraceOrAnotherLabel()
	{
		// Edge 0's label is clear, edge 1's lies on node 4, edge 2's lies on edge 3's trace and edge 3 has no label.
		var drawing = new Drawing(8, 4);
		drawing.Node(4, 500, 500, 40, 20);
		drawing.Edge(0, 0, 1, (0, 0), (0, 100));
		drawing.Edge(1, 2, 3, (200, 0), (200, 100));
		drawing.Edge(2, 5, 6, (300, 0), (300, 100));
		drawing.Edge(3, 6, 7, (280, 50), (400, 50));
		drawing.Label(0, 20, 50);
		drawing.Label(1, 500, 505);
		drawing.Label(2, 300, 50);

		var score = drawing.Score();

		score.LabelledEdges.Should().Be(3);
		score.LabelsTouching.Should().Be(2);
	}

	[VerifyTest]
	public void TwoLabelsThatOverlapBothTouch()
	{
		var drawing = new Drawing(4, 2);
		drawing.Edge(0, 0, 1, (0, 0), (0, 100));
		drawing.Edge(1, 2, 3, (100, 0), (100, 100));
		drawing.Label(0, 45, 50);
		drawing.Label(1, 55, 50);

		drawing.Score().LabelsTouching.Should().Be(2);
	}

	[VerifyTest]
	[Row(0, 1)]
	[Row(2, 0)]
	public void SiblingsKeepTheirDeclaredOrderAcrossTheFlow(int direction, int inOrder)
	{
		// Node 0 leads to nodes 1 and 2. Node 1 is left of node 2 and below it.
		var drawing = new Drawing(3, 3, (DreadDirection)direction);
		drawing.Node(0, 50, 0);
		drawing.Node(1, 0, 100);
		drawing.Node(2, 100, 50);
		drawing.Edge(0, 0, 1, (50, 0), (0, 100));
		drawing.Edge(1, 0, 2, (50, 0), (100, 50));
		drawing.Edge(2, 0, 2, (50, 0), (100, 50));

		var score = drawing.Score();

		score.SiblingPairs.Should().Be(1);
		score.SiblingPairsInDeclaredOrder.Should().Be(inOrder);
	}

	[VerifyTest]
	public void AnInvisibleEdgeIsNotScored()
	{
		var drawing = new Drawing(4, 2);
		drawing.Edge(0, 0, 1, (50, 0), (50, 100));
		drawing.Edge(1, 2, 3, (0, 50), (100, 50));
		drawing.Input.EdgeInvisible[1] = true;

		var score = drawing.Score();

		(score.Edges, score.Crossings, score.Length).Should().Be((1, 0, 100.0));
	}

	[VerifyTest]
	public void StabilityIsHowFarTheOtherNodesMoveAgainstTheFirstWhenTheLastLeafGoes()
	{
		// a leads to b and c, and c to d, the last leaf. Without d, b moves 10 px right of a and c stays.
		var graph = Graph("a", "b", "c", "d");
		Edge(graph, 0, 1);
		Edge(graph, 0, 2);
		Edge(graph, 2, 3);
		Place(graph, ("a", 0, 0), ("b", -50, 100), ("c", 50, 100), ("d", 50, 200));
		string[]? laidOut = null;

		var moved = DreadScore.Stability(graph, smaller =>
		{
			laidOut = [.. smaller.Nodes.Select(n => n.Id)];
			Place(smaller, ("a", 100, 0), ("b", 60, 100), ("c", 150, 100));
		});

		VerifyEquivalent(NotNull(laidOut), new[] { "a", "b", "c" });
		moved.HasValue.Should().BeTrue();
		var (share, mean) = moved!.Value;
		share.Should().Be(0.5);
		mean.Should().BeApproximately(5, 1e-9);
	}

	[VerifyTest]
	public void StabilityNeedsThreeNodesAndALeaf()
	{
		var two = Graph("a", "b");
		Edge(two, 0, 1);
		var cycle = Graph("a", "b", "c");
		Edge(cycle, 0, 1);
		Edge(cycle, 1, 2);
		Edge(cycle, 2, 0);

		DreadScore.Stability(two, _ => Fail("laid out")).Should().BeNull();
		DreadScore.Stability(cycle, _ => Fail("laid out")).Should().BeNull();
	}

	[VerifyTest]
	public void TheGraphWithoutALeafKeepsTheRestOfItsInputs()
	{
		var graph = Graph("a", "b", "c");
		graph.Groups.Add(new LayoutGroup { Id = "g", Nodes = [1, 2], Padding = 8, LabelWidth = 30, LabelHeight = 12 });
		Edge(graph, 0, 2);
		Edge(graph, 0, 1);
		graph.Edges[0].Labels.Add(new LayoutLabel { Width = 20, Height = 10 });
		graph.SameRank.Add(new LayoutNodePair(0, 2));
		graph.SameRank.Add(new LayoutNodePair(1, 2));

		var smaller = DreadScore.Without(graph, 1, out var map);

		VerifyEquivalent(map, new[] { 0, -1, 1 });
		VerifyEquivalent(smaller.Groups[0].Nodes, new List<int> { 1 });
		(smaller.Edges.Count, smaller.Edges[0].Target, smaller.Edges[0].Labels.Count).Should().Be((1, 1, 1));
		VerifyEquivalent(smaller.SameRank, new List<LayoutNodePair> { new(0, 1) });
	}

	private static LayoutGraph Graph(params string[] ids)
	{
		var graph = new LayoutGraph();
		foreach (var id in ids)
		{
			graph.Nodes.Add(new LayoutNode { Id = id, Width = 40, Height = 20 });
		}

		return graph;
	}

	private static void Edge(LayoutGraph graph, int source, int target) =>
		graph.Edges.Add(new LayoutEdge { Id = $"e{graph.Edges.Count}", Source = source, Target = target });

	private static void Place(LayoutGraph graph, params (string Id, double X, double Y)[] places)
	{
		foreach (var (id, x, y) in places)
		{
			var node = graph.Nodes.Single(n => n.Id == id);
			(node.X, node.Y) = (x, y);
		}
	}

	/// <summary>A drawing made by hand: nodes of 10 by 10 at the origin unless placed, and labels of 20 by 10.</summary>
	private sealed class Drawing
	{
		public Drawing(int nodes, int edges, DreadDirection direction = DreadDirection.TopToBottom)
		{
			Input = new DreadInput(nodes, edges, 0, 0, 0) { Direction = direction };
			Result.Reset(nodes, edges, 0);
			for (var v = 0; v < nodes; v++)
			{
				Node(v, -1000 - (100 * v), -1000, 10, 10);
			}
		}

		public DreadInput Input { get; }

		public DreadResult Result { get; } = new();

		public void Node(int v, double x, double y, double width = 10, double height = 10)
		{
			(Input.NodeWidth[v], Input.NodeHeight[v]) = (width, height);
			(Result.NodeX[v], Result.NodeY[v], Result.NodeWidth[v], Result.NodeHeight[v]) = (x, y, width, height);
		}

		public void Edge(int e, int source, int target, params (double X, double Y)[] points)
		{
			(Input.EdgeSource[e], Input.EdgeTarget[e]) = (source, target);
			foreach (var (x, y) in points)
			{
				Result.AddPoint(e, x, y);
			}
		}

		public void Label(int e, double x, double y)
		{
			var at = (e * DreadInput.LabelSlots) + DreadInput.CentreLabel;
			(Input.LabelShown[at], Input.LabelWidth[at], Input.LabelHeight[at]) = (true, 20, 10);
			(Result.LabelPlaced[at], Result.LabelX[at], Result.LabelY[at]) = (true, x, y);
		}

		public DreadScore Score() => DreadScore.Measure(Input, Result);
	}
}
