using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Tests.Layout.DeathRattleDazzle;

/// <summary>
/// <see cref="DreadHolds"/>, what the levels layout asks of the layered path: <see cref="DreadHolds.NodePin"/>,
/// <see cref="DreadHolds.NodePortsGiven"/> with the places of <see cref="DreadHolds.EdgeSourcePort"/> and
/// <see cref="DreadHolds.EdgeTargetPort"/>, and <see cref="DreadHolds.NodePlace"/>.
/// </summary>
public class DreadPinsTests
{
	private const double Eps = 1e-6;

	[VerifyTest]
	public void APinnedNodeHasTheFirstOrLastRankToItself()
	{
		// enter -> a -> b -> leave, and c -> b, where c is a source that stands beside a.
		var input = Graph(5, [(3, 0), (0, 1), (2, 1), (1, 4)]);
		input.NodeWidth[3] = 0;
		input.NodeHeight[3] = 0;
		input.NodeWidth[4] = 0;
		input.NodeHeight[4] = 0;
		var holds = new DreadHolds { NodePin = [0, 0, 0, DreadHolds.PinFirst, DreadHolds.PinLast] };

		var result = DreadLayout.Run(input, new DreadScratch(), new DreadOptions(), null, holds);
		var gate = DreadGate.Measure(input, result);

		for (var v = 0; v < 3; v++)
		{
			result.NodeY[3].Should().BeLessThan(result.NodeY[v] - (input.NodeHeight[v] / 2));
			result.NodeY[4].Should().BeGreaterThan(result.NodeY[v] + (input.NodeHeight[v] / 2));
		}

		gate.SlantedSegments.Should().Be(0, $"{gate}");
		gate.TracesThroughNodes.Should().Be(0, $"{gate}");
	}

	[VerifyTest]
	public void ASourceThatWouldShareTheFirstRankMovesOn()
	{
		// enter -> a, and b -> a: without the pin b and enter are both sources of the rank before a.
		var input = Graph(3, [(2, 0), (1, 0)]);
		input.NodeWidth[2] = 0;
		input.NodeHeight[2] = 0;
		var holds = new DreadHolds { NodePin = [0, 0, DreadHolds.PinFirst] };
		var scratch = new DreadScratch();

		DreadLayout.Run(input, scratch, new DreadOptions(), null, holds);

		scratch.NodeRank[2].Should().Be(0);
		scratch.NodeRank[1].Should().Be(1);
		scratch.NodeRank[0].Should().Be(2);
	}

	[VerifyTest]
	public void TheLegsOfAPinnedNodeMeetItAPitchApart()
	{
		// a, b and c each lead to the one node pinned last.
		var input = Graph(4, [(0, 3), (1, 3), (2, 3)]);
		input.NodeWidth[3] = 2 * input.Pitch;
		input.NodeHeight[3] = 0;
		var holds = new DreadHolds { NodePin = [0, 0, 0, DreadHolds.PinLast] };

		var result = DreadLayout.Run(input, new DreadScratch(), new DreadOptions(), null, holds);

		var ends = new List<double>();
		for (var e = 0; e < 3; e++)
		{
			ends.Add(result.PointX(e, result.RouteLength[e] - 1));
			result.PointY(e, result.RouteLength[e] - 1).Should().BeApproximately(result.NodeY[3], Eps);
		}

		ends.Sort();
		(ends[1] - ends[0]).Should().BeApproximately(input.Pitch, Eps);
		(ends[2] - ends[1]).Should().BeApproximately(input.Pitch, Eps);
		result.NodeWidth[3].Should().BeApproximately(2 * input.Pitch, Eps);
	}

	[VerifyTest]
	public void TwoPinnedNodesStandAPitchApart()
	{
		var input = Graph(3, [(1, 0), (2, 0)]);
		input.NodeWidth[1] = 0;
		input.NodeHeight[1] = 0;
		input.NodeWidth[2] = 0;
		input.NodeHeight[2] = 0;
		var holds = new DreadHolds { NodePin = [0, DreadHolds.PinFirst, DreadHolds.PinFirst] };

		var result = DreadLayout.Run(input, new DreadScratch(), new DreadOptions(), null, holds);

		Math.Abs(result.NodeX[1] - result.NodeX[2]).Should().BeApproximately(input.Pitch, Eps);
	}

	[VerifyTest]
	public void AGivenPortIsWhereTheRouteMeetsItsNode()
	{
		// a -> box -> c from left to right, where box keeps its size and names both places.
		var input = Graph(3, [(0, 1), (1, 2)]);
		input.Direction = DreadDirection.LeftToRight;
		input.NodeWidth[1] = 100;
		input.NodeHeight[1] = 300;
		var holds = new DreadHolds { NodePortsGiven = [false, true, false], EdgeTargetPort = [60, DreadHolds.Free], EdgeSourcePort = [DreadHolds.Free, -90] };

		var result = DreadLayout.Run(input, new DreadScratch(), new DreadOptions(), null, holds);
		var gate = DreadGate.Measure(input, result);

		result.NodeWidth[1].Should().BeApproximately(100, Eps);
		result.NodeHeight[1].Should().BeApproximately(300, Eps);
		result.PointX(0, result.RouteLength[0] - 1).Should().BeApproximately(result.NodeX[1] - 50, Eps);
		result.PointY(0, result.RouteLength[0] - 1).Should().BeApproximately(result.NodeY[1] + 60, Eps);
		result.PointX(1, 0).Should().BeApproximately(result.NodeX[1] + 50, Eps);
		result.PointY(1, 0).Should().BeApproximately(result.NodeY[1] - 90, Eps);
		gate.SlantedSegments.Should().Be(0, $"{gate}");
	}

	[VerifyTest]
	public void AHeldPlaceOrdersARank()
	{
		// a -> b and a -> c: b is declared first and stands first, until the places hold c before it.
		var free = Graph(3, [(0, 1), (0, 2)]);
		var held = Graph(3, [(0, 1), (0, 2)]);
		var holds = new DreadHolds { NodePlace = [DreadHolds.Free, 1, 0], PlaceWeight = 1000 };

		var before = DreadLayout.Run(free, new DreadScratch(), new DreadOptions(), null, new DreadHolds());
		var (b, c) = (before.NodeX[1], before.NodeX[2]);
		var after = DreadLayout.Run(held, new DreadScratch(), new DreadOptions(), null, holds);

		b.Should().BeLessThan(c);
		after.NodeX[2].Should().BeLessThan(after.NodeX[1]);
	}

	[VerifyTest]
	public void HoldsDrawATreeWithTheLayeredPath()
	{
		var tree = new DreadScratch();
		var layered = new DreadScratch();
		var input = Graph(2, [(0, 1)]);

		DreadLayout.Run(input, tree, new DreadOptions());
		DreadLayout.Run(input, layered, new DreadOptions(), null, new DreadHolds());

		tree.RankCount.Should().Be(0);
		layered.RankCount.Should().Be(2);
	}

	[VerifyTest]
	public void APinOutsideItsValuesThrows()
	{
		var input = Graph(2, [(0, 1)]);
		var holds = new DreadHolds { NodePin = [0, 3] };

		Throws<ArgumentException>(() => holds.Validate(input)).Message.Should().Be("Node 1 has a pin that is not 0, PinFirst or PinLast.");
	}

	[VerifyTest]
	public void AnEdgeIntoANodePinnedFirstThrows()
	{
		var input = Graph(2, [(0, 1)]);
		var holds = new DreadHolds { NodePin = [0, DreadHolds.PinFirst] };

		Throws<ArgumentException>(() => holds.Validate(input)).Message.Should().Be("Edge 0 enters a node pinned first or leaves a node pinned last.");
	}

	[VerifyTest]
	public void PinsThatAreNotOneForEachNodeThrow()
	{
		var input = Graph(2, [(0, 1)]);
		var holds = new DreadHolds { NodePin = [0] };

		Throws<ArgumentException>(() => holds.Validate(input)).Message.Should().Be("The pins, the given ports or the held places are not one for each node.");
	}

	[VerifyTest]
	public void HoldsOfAGraphWithAGroupThrow()
	{
		var input = new DreadInput(1, 0, 1, 0, 0);

		Throws<ArgumentException>(() => new DreadHolds().Validate(input)).Message.Should().Be("A graph with holds has a group.");
	}

	private static DreadInput Graph(int nodes, (int From, int To)[] edges)
	{
		var input = new DreadInput(nodes, edges.Length, 0, 0, 0);
		for (var v = 0; v < nodes; v++)
		{
			input.NodeWidth[v] = 80;
			input.NodeHeight[v] = 40;
		}

		for (var e = 0; e < edges.Length; e++)
		{
			input.EdgeSource[e] = edges[e].From;
			input.EdgeTarget[e] = edges[e].To;
		}

		return input;
	}
}
