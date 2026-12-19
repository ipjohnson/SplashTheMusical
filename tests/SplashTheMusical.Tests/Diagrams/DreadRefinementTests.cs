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
			Id = "step", Source = 0, Target = 3,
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
}
