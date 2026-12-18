using CsCheck;
using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Tests.Layout.DeathRattleDazzle;

/// <summary>
/// Labels clear of the markers at their edges' ends, on graphs made by hand in each of the four directions, by the tree
/// path and by the layered path. <see cref="DreadGate.LabelsOnMarkers"/> holds each at zero, and each centre label stays
/// on its own trace and no label touches a node. A label that touches another edge's trace or label is the planned
/// label step's, and is not checked here.
/// </summary>
public class DreadMarkerTests
{
	/// <summary>The length of STM's state diagram arrowhead, <c>arrow_barb</c>.</summary>
	private const double Barb = 16;

	/// <summary>The length of STM's longest marker, an ER diagram's <c>zero_or_more</c>.</summary>
	private const double Longest = 36;

	public static IEnumerable<int> Directions() => [0, 1, 2, 3];

	[VerifyTest]
	[RowSource(nameof(Directions))]
	public void ATreeWithThreeLabelledChildrenKeepsEachLabelALabelLiftBeyondItsArrowhead(int direction)
	{
		// The state diagram of #877: a start, S1, and three labelled transitions out of S1.
		var input = DreadTreeTests.Graph(
			(DreadDirection)direction,
			[(14, 14, 0), (100, 40, 1), (100, 40, 2), (100, 40, 3), (100, 40, 4)],
			[(0, 1, 0, 0), (1, 2, 130, 44), (1, 3, 130, 44), (1, 4, 190, 22)]);
		Markers(input, 0, Barb);

		var result = Lay(input, tree: true);

		Clear(input, result);
		for (var e = 1; e < 4; e++)
		{
			Gap(input, result, e).Should().BeApproximately(DreadRoutes.LabelLift + Barb, 1e-9);
		}
	}

	[VerifyTest]
	[RowSource(nameof(Directions))]
	public void AnInwardTreeKeepsEachLabelClearOfTheArrowheadAtTheParent(int direction)
	{
		var input = DreadTreeTests.Graph(
			(DreadDirection)direction,
			[(80, 40, 0), (80, 40, 1), (80, 40, 2), (80, 40, 3)],
			[(1, 0, 60, 20), (2, 0, 60, 20), (3, 0, 90, 30)]);
		Markers(input, Barb, Longest);

		Clear(input, Lay(input, tree: true));
	}

	[VerifyTest]
	[RowSource(nameof(Directions))]
	public void LabelledEdgesIntoOneNodeKeepTheirLabelsClearOfTheirArrowheads(int direction)
	{
		// The accelerator-3 flowchart of #877 in small: two sources whose labelled edges enter one target.
		var input = DreadTreeTests.Graph(
			(DreadDirection)direction,
			[(120, 40, 0), (120, 40, 1), (120, 40, 2), (120, 40, 3)],
			[(0, 2, 170, 20), (0, 3, 170, 20), (1, 2, 80, 20), (1, 3, 80, 20)]);
		Markers(input, 0, 15);

		var result = Lay(input, tree: false);

		Clear(input, result);
		for (var e = 0; e < 4; e++)
		{
			Gap(input, result, e).Should().BeGreaterThanOrEqualTo(DreadRoutes.LabelLift + 15 - 1e-9);
		}
	}

	[VerifyTest]
	[RowSource(nameof(Directions))]
	public void ALabelledLongEdgeKeepsItsLabelClearOfBothMarkers(int direction)
	{
		var input = DreadTreeTests.Graph(
			(DreadDirection)direction,
			[(80, 40, 0), (80, 40, 1), (80, 40, 2), (80, 40, 3)],
			[(0, 1, 0, 0), (1, 2, 0, 0), (2, 3, 50, 20), (0, 3, 120, 30), (1, 3, 0, 0)]);
		Markers(input, 18, Longest);

		Clear(input, Lay(input, tree: false));
	}

	[VerifyTest]
	[RowSource(nameof(Directions))]
	public void AnEdgeTheCycleStageTurnedKeepsItsLabelClearOfBothMarkers(int direction)
	{
		var input = DreadTreeTests.Graph(
			(DreadDirection)direction,
			[(80, 40, 0), (80, 40, 1), (80, 40, 2)],
			[(0, 1, 60, 20), (1, 2, 60, 20), (2, 0, 90, 30)]);
		Markers(input, Longest, Barb);

		Clear(input, Lay(input, tree: false));
	}

	[VerifyTest]
	[RowSource(nameof(Directions))]
	public void ATightRankGapGrowsSoALabelClearsTheMarkerAtItsSource(int direction)
	{
		var input = DreadTreeTests.Graph(
			(DreadDirection)direction,
			[(80, 40, 0), (80, 40, 1), (80, 40, 2)],
			[(0, 1, 60, 20), (0, 2, 60, 20), (1, 2, 60, 20)]);
		input.RankGap = 4;
		Markers(input, Longest, Longest);

		Clear(input, Lay(input, tree: false));

		var single = DreadTreeTests.Graph((DreadDirection)direction, [(80, 40, 0), (80, 40, 1)], [(0, 1, 60, 20)]);
		single.RankGap = 4;
		Markers(single, Longest, Longest);

		Clear(single, Lay(single, tree: true));
	}

	[VerifyTest]
	[RowSource(nameof(Directions))]
	public void LabelsAtTheHeadAndTheTailKeepClearOfTheirMarkers(int direction)
	{
		var input = DreadTreeTests.Graph(
			(DreadDirection)direction,
			[(80, 40, 0), (80, 40, 1), (80, 40, 2)],
			[(0, 1, 60, 20), (2, 1, 0, 0), (0, 2, 0, 0)]);
		foreach (var slot in new[] { DreadInput.HeadLabel, DreadInput.TailLabel })
		{
			var label = slot;
			input.LabelShown[label] = true;
			input.LabelWidth[label] = 14;
			input.LabelHeight[label] = 18;
		}

		Markers(input, 18, Longest);

		Clear(input, Lay(input, tree: false));
	}

	[VerifyTest]
	[RowSource(nameof(Directions))]
	public void ALabelledEdgeToAGroupKeepsItsLabelClearOfTheMarkerOnTheFrame(int direction)
	{
		var input = new DreadInput(3, 2, 1, 0, 0) { Direction = (DreadDirection)direction };
		for (var v = 0; v < 3; v++)
		{
			input.NodeWidth[v] = 80;
			input.NodeHeight[v] = 40;
		}

		input.NodeGroup[1] = 0;
		input.NodeGroup[2] = 0;
		input.GroupPadding[0] = 8;
		input.GroupTitleWidth[0] = 50;
		input.GroupTitleHeight[0] = 20;
		input.EdgeSource[0] = 0;
		input.EdgeTargetGroup[0] = 0;
		input.EdgeSource[1] = 1;
		input.EdgeTarget[1] = 2;
		input.LabelShown[DreadInput.CentreLabel] = true;
		input.LabelWidth[DreadInput.CentreLabel] = 60;
		input.LabelHeight[DreadInput.CentreLabel] = 20;
		input.LabelShown[DreadInput.HeadLabel] = true;
		input.LabelWidth[DreadInput.HeadLabel] = 14;
		input.LabelHeight[DreadInput.HeadLabel] = 18;
		Markers(input, 0, Longest);

		Clear(input, Lay(input, tree: false));
	}

	[VerifyTest]
	public void WithoutMarkersALabelKeepsALabelLiftFromItsEnd()
	{
		var input = DreadTreeTests.Graph(DreadDirection.TopToBottom, [(80, 40, 0), (80, 40, 1)], [(0, 1, 60, 20)]);

		var result = Lay(input, tree: true);

		Gap(input, result, 0).Should().BeApproximately(DreadRoutes.LabelLift, 1e-9);
	}

	[VerifyTest]
	public void RandomGraphsWithMarkersKeepEveryLabelClearOfThem() =>
		Gen.Select(Gen.Int[2, 20], Gen.Int[0, 3], Gen.Int).Sample((nodes, direction, seed) =>
		{
			var input = DreadLayeredTests.RandomGraph(nodes, direction, 0, seed);
			var random = new Random(seed ^ 0x5eed);
			for (var e = 0; e < input.EdgeCount; e++)
			{
				input.EdgeSourceMarker[e] = random.Next(3) == 0 ? random.Next(37) : 0;
				input.EdgeTargetMarker[e] = random.Next(37);
			}

			var result = DreadLayout.Run(input, new DreadScratch(), new DreadOptions());
			var gate = DreadGate.Measure(input, result);

			gate.LabelsOnMarkers.Should().Be(0, $"{gate}");
			gate.NodeOverlaps.Should().Be(0, $"{gate}");
			gate.TracesThroughNodes.Should().Be(0, $"{gate}");
			gate.SlantedSegments.Should().Be(0, $"{gate}");
		});

	private static void Markers(DreadInput input, double source, double target)
	{
		for (var e = 0; e < input.EdgeCount; e++)
		{
			input.EdgeSourceMarker[e] = source;
			input.EdgeTargetMarker[e] = target;
		}
	}

	/// <summary>Lays out <paramref name="input"/>, which takes the tree path when <paramref name="tree"/> and the layered path otherwise.</summary>
	private static DreadResult Lay(DreadInput input, bool tree)
	{
		var scratch = new DreadScratch();
		var rooted = scratch.Forest.Classify(input) == DreadForestKind.Rooted;
		rooted.Should().Be(tree);
		return DreadLayout.Run(input, scratch, new DreadOptions());
	}

	/// <summary>Checks that the drawing has none of the faults a label can make, and each centre label lies on its own trace.</summary>
	private static void Clear(DreadInput input, DreadResult result)
	{
		var gate = DreadGate.Measure(input, result);
		gate.LabelsOnMarkers.Should().Be(0, $"{gate}");
		NodeHits(input, result).Should().Be(0);
		gate.NodeOverlaps.Should().Be(0, $"{gate}");
		gate.TracesThroughNodes.Should().Be(0, $"{gate}");
		gate.SlantedSegments.Should().Be(0, $"{gate}");
		gate.EndsOffBorder.Should().Be(0, $"{gate}");
		for (var e = 0; e < input.EdgeCount; e++)
		{
			var label = e * DreadInput.LabelSlots + DreadInput.CentreLabel;
			if (input.LabelShown[label])
			{
				result.LabelPlaced[label].Should().BeTrue();
				OnTrace(input, result, e).Should().BeTrue($"edge {e}'s label at {result.LabelX[label]}, {result.LabelY[label]}");
			}
		}
	}

	/// <summary>The pairs of a label and a node whose boxes overlap.</summary>
	private static int NodeHits(DreadInput input, DreadResult result)
	{
		var hits = 0;
		for (var label = 0; label < input.EdgeCount * DreadInput.LabelSlots; label++)
		{
			if (!input.LabelShown[label] || !result.LabelPlaced[label])
			{
				continue;
			}

			for (var v = 0; v < input.NodeCount; v++)
			{
				if (Math.Abs(result.LabelX[label] - result.NodeX[v]) < (input.LabelWidth[label] + result.NodeWidth[v]) / 2 - 0.01
					&& Math.Abs(result.LabelY[label] - result.NodeY[v]) < (input.LabelHeight[label] + result.NodeHeight[v]) / 2 - 0.01)
				{
					hits++;
				}
			}
		}

		return hits;
	}

	/// <summary>Whether edge <paramref name="e"/>'s trace passes through its centre label's box.</summary>
	private static bool OnTrace(DreadInput input, DreadResult result, int e)
	{
		var label = e * DreadInput.LabelSlots + DreadInput.CentreLabel;
		var x = result.LabelX[label];
		var y = result.LabelY[label];
		var halfWidth = input.LabelWidth[label] / 2;
		var halfHeight = input.LabelHeight[label] / 2;
		for (var i = 0; i + 1 < result.RouteLength[e]; i++)
		{
			var minX = Math.Min(result.PointX(e, i), result.PointX(e, i + 1));
			var maxX = Math.Max(result.PointX(e, i), result.PointX(e, i + 1));
			var minY = Math.Min(result.PointY(e, i), result.PointY(e, i + 1));
			var maxY = Math.Max(result.PointY(e, i), result.PointY(e, i + 1));
			if (maxX >= x - halfWidth && minX <= x + halfWidth && maxY >= y - halfHeight && minY <= y + halfHeight)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>The room along the last segment of edge <paramref name="e"/>'s trace between its end and its centre label's box.</summary>
	private static double Gap(DreadInput input, DreadResult result, int e)
	{
		var label = e * DreadInput.LabelSlots + DreadInput.CentreLabel;
		var count = result.RouteLength[e];
		var endX = result.PointX(e, count - 1);
		var endY = result.PointY(e, count - 1);
		var vertical = Math.Abs(endX - result.PointX(e, count - 2)) < 1e-9;
		return vertical
			? Math.Abs(result.LabelY[label] - endY) - input.LabelHeight[label] / 2
			: Math.Abs(result.LabelX[label] - endX) - input.LabelWidth[label] / 2;
	}
}
