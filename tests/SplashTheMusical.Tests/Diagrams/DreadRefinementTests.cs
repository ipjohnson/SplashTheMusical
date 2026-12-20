using SplashTheMusical.Diagrams;

namespace SplashTheMusical.Tests.Diagrams;

public class DreadRefinementTests
{
	private static LayoutNode Box(string id, double x, double y) => new() { Id = id, X = x, Y = y, Width = 40, Height = 40 };

	private static LayoutGraph Parallel() => new()
	{
		Direction = LayoutDirection.LeftToRight,
		Nodes = [Box("a", 20, 20), Box("b", 240, 20), Box("c", 20, 100), Box("d", 240, 100)],
		Edges =
		[
			new LayoutEdge
			{
				Id = "ab", Source = 0, Target = 1, TargetMarker = 20,
				Points = [new(40, 20), new(220, 20)],
				Labels = [new LayoutLabel { X = 85, Y = 20, Width = 60, Height = 20 }],
			},
			new LayoutEdge
			{
				Id = "cd", Source = 2, Target = 3,
				Points = [new(40, 100), new(220, 100)],
				Labels = [new LayoutLabel { X = 160, Y = 100, Width = 40, Height = 20 }],
			},
		],
	};

	[VerifyTest]
	public void AlignsOnTheCommonRunWithRoomForTheLargerMarker()
	{
		var graph = Parallel();
		new DreadRefinement(graph, null).Apply();

		foreach (var edge in graph.Edges)
		{
			// Intersection of the safe intervals is [78, 166].
			edge.Labels[0].X.Should().Be(122);
			edge.Labels[0].Y.Should().Be(edge.Points[0].Y);
			edge.Points.Should().HaveCount(2);
		}
	}

	[VerifyTest]
	public void ABlockedRowKeepsBothLabelsInPlace()
	{
		var graph = Parallel();
		graph.Edges.Add(new LayoutEdge { Id = "cross", Source = 0, Target = 3, Points = [new(122, 70), new(122, 130)] });
		new DreadRefinement(graph, null).Apply();

		graph.Edges[0].Labels[0].X.Should().Be(85);
		graph.Edges[1].Labels[0].X.Should().Be(160);
	}

	[VerifyTest]
	[Row(false)]
	[Row(true)]
	public void SlidesAnInnerRunOnlyWhenTheNewLaneIsFree(bool blocked)
	{
		var graph = Parallel();
		var route = new LayoutEdge
		{
			Id = "step",
			Source = 0,
			Target = 3,
			Points = [new(40, 104), new(60, 104), new(60, 108), new(200, 108), new(200, 155), new(240, 155)],
		};
		graph.Edges.Add(route);
		if (blocked)
		{
			graph.Nodes.Add(Box("obstacle", 140, 135));
		}

		new DreadRefinement(graph, null).Apply();

		var lane = blocked ? 108 : 120;
		VerifyEquivalent(route.Points, new LayoutPoint[] { new(40, 104), new(60, 104), new(60, lane), new(200, lane), new(200, 155), new(240, 155) });
	}

	[VerifyTest]
	public void ALabelAtTheHeadStaysWithItsMarker()
	{
		var graph = Parallel();
		graph.Edges[1].Labels.Add(new LayoutLabel { Placement = LayoutLabelPlacement.Head, X = 205, Y = 90, Width = 10, Height = 10 });
		new DreadRefinement(graph, null).Apply();

		graph.Edges[0].Labels[0].X.Should().Be(85);
		graph.Edges[1].Labels[0].X.Should().Be(160);
		graph.Edges[1].Labels[1].X.Should().Be(205);
	}

	private static LayoutGraph Pair() => new()
	{
		Direction = LayoutDirection.LeftToRight,
		Nodes = [Box("a", 20, 60), Box("b", 240, 60)],
		Edges =
		[
			new LayoutEdge
			{
				Id = "forward", Source = 0, Target = 1,
				Points = [new(40, 50), new(220, 50)],
				Labels = [new LayoutLabel { X = 90, Y = 50, Width = 40, Height = 12 }],
			},
			new LayoutEdge
			{
				Id = "reverse", Source = 1, Target = 0,
				Points = [new(220, 70), new(40, 70)],
				Labels = [new LayoutLabel { X = 170, Y = 70, Width = 40, Height = 12 }],
			},
		],
	};

	[VerifyTest]
	[Row(8, 10, 6)]
	[Row(9, 10, 2)]
	[Row(8, 11, 2)]
	public void ExtraBendsAreLimitedByBothNodesAndEdges(int nodes, int edges, int points)
	{
		var graph = Pair();
		while (graph.Nodes.Count < nodes)
		{
			graph.Nodes.Add(Box($"n{graph.Nodes.Count}", graph.Nodes.Count * 100, 200));
		}

		while (graph.Edges.Count < edges)
		{
			var y = 180 + graph.Edges.Count * 4;
			graph.Edges.Add(new LayoutEdge { Id = $"e{y}", Source = 2, Target = 3, Points = [new(220, y), new(280, y)] });
		}

		new DreadRefinement(graph, null).Apply();

		graph.Edges[0].Points.Should().HaveCount(points);
		graph.Edges[1].Points.Should().HaveCount(points);
	}

	[VerifyTest]
	[Row(2, 40, 104)]
	[Row(2, 20, 98)]
	[Row(9, 40, 98)]
	public void OnlyAnEligiblePairReservesExtraSpace(int count, int height, double expectedGap)
	{
		var graph = Pair();
		graph.Nodes.Clear();
		for (var i = 0; i < count; i++)
		{
			graph.Nodes.Add(new LayoutNode { Id = $"n{i}", Width = 40, Height = height });
		}

		DreadLayoutEngine.Instance.Layout(graph);

		// Without markers the 40px label needs 32px either side for the paired bends.
		// A graph that cannot use them keeps the normal 50px rank gap and 8px label room.
		(graph.Nodes[1].X - graph.Nodes[0].X - 40).Should().Be(expectedGap);
	}

	[VerifyTest]
	public void AnObstacleOnTheReturnLaneRestoresBothRoutesAndLabels()
	{
		var graph = Pair();
		graph.Nodes.Add(Box("below", 130, 97));
		new DreadRefinement(graph, null).Apply();

		VerifyEquivalent(graph.Edges[0].Points, new LayoutPoint[] { new(40, 50), new(220, 50) });
		VerifyEquivalent(graph.Edges[1].Points, new LayoutPoint[] { new(220, 70), new(40, 70) });
		graph.Edges[0].Labels[0].X.Should().Be(90);
		graph.Edges[1].Labels[0].X.Should().Be(170);
	}

	[VerifyTest]
	public void AFrameKeepsTheOriginalRoutes()
	{
		var graph = Pair();
		graph.Groups.Add(new LayoutGroup { Id = "frame", Nodes = [0, 1], X = 130, Y = 60, Width = 300, Height = 120 });
		new DreadRefinement(graph, null).Apply();

		graph.Edges[0].Points.Should().HaveCount(2);
		graph.Edges[1].Points.Should().HaveCount(2);
		graph.Groups[0].Width.Should().Be(300);
	}
}
