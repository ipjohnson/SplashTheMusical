using CsCheck;
using SplashTheMusical.Benchmarks;
using SplashTheMusical.Conformance;
using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Tests.Layout.DeathRattleDazzle;

/// <summary>
/// <see cref="DreadLayout.Run"/> on what the research code's data never had and a <c>LayoutGraph</c> may hold: a self
/// loop, an edge that ends on a group, two edges between one pair, an invisible edge, a least length, a same-rank pair,
/// labels at an edge's head and tail, and the edge cases of each. Each is drawn on a graph made by hand, and random
/// graphs with all of them and groups up to four deep give finite drawings that pass the gate's geometry and frame rules.
/// </summary>
public class DreadWholeTests
{
	private const string PicturesVariable = "STM_DREAD_PICTURES";

	private const double Eps = 0.01;

	public static IEnumerable<int> Directions() => [0, 1, 2, 3];

	[VerifyTest]
	[RowSource(nameof(Directions))]
	public void ASelfLoopLeavesItsNodeAndComesBackClearOfEverythingWithItsLabel(int direction)
	{
		var input = SelfLoop((DreadDirection)direction);

		var result = DreadLayout.Run(input, new DreadScratch(), new DreadOptions());

		DreadGate.Measure(input, result).ToString().Should().Be(Clean);
		result.RouteLength[1].Should().Be(4);
		OnBorder(result, 1, 1, 0).Should().BeTrue();
		OnBorder(result, 1, 1, 3).Should().BeTrue();
		result.RouteOwner[1].Should().Be(1);
		result.LabelPlaced[1 * DreadInput.LabelSlots + DreadInput.CentreLabel].Should().BeTrue();
		result.RouteLength[3].Should().Be(4);
	}

	[VerifyTest]
	[RowSource(nameof(Directions))]
	public void AnEdgeThatEndsOnAGroupEndsOnTheBorderOfItsFrame(int direction)
	{
		var input = GroupEnds((DreadDirection)direction);

		var result = DreadLayout.Run(input, new DreadScratch(), new DreadOptions());

		var gate = DreadGate.Measure(input, result);
		gate.EndsOffBorder.Should().Be(0, $"{gate}");
		gate.NodeOverlaps.Should().Be(0, $"{gate}");
		gate.TracesThroughNodes.Should().Be(0, $"{gate}");
		gate.SlantedSegments.Should().Be(0, $"{gate}");
		FrameFaults(gate).Should().Be(0, $"{gate}");
		for (var e = 0; e < input.EdgeCount; e++)
		{
			result.RouteLength[e].Should().BeGreaterThanOrEqualTo(2, $"edge {e}");
		}
	}

	[VerifyTest]
	public void AnEdgeFromAGroupToANodeOutsideItLeavesItsFrame()
	{
		var input = GroupEnds(DreadDirection.TopToBottom);

		var result = DreadLayout.Run(input, new DreadScratch(), new DreadOptions());

		// Edge 1 leaves group 0, which does not hold node 4, so its first point is on the frame and its last on node 4.
		var first = (result.PointX(1, 0), result.PointY(1, 0));
		var last = result.RouteLength[1] - 1;
		OnFrame(result, 0, first.Item1, first.Item2).Should().BeTrue();
		OnBorder(result, 1, 4, last).Should().BeTrue();
	}

	[VerifyTest]
	public void TwoEdgesBetweenOnePairInEitherDirectionEachHaveATraceOfTheirOwn()
	{
		var input = DreadTreeTests.Graph(
			DreadDirection.TopToBottom,
			[(80, 36, 0), (80, 36, 1)],
			[(0, 1, 0, 0), (0, 1, 0, 0), (1, 0, 0, 0)]);

		var result = DreadLayout.Run(input, new DreadScratch(), new DreadOptions());

		DreadGate.Measure(input, result).ToString().Should().Be(Clean);
		var routes = new HashSet<string>();
		for (var e = 0; e < 3; e++)
		{
			result.RouteLength[e].Should().BeGreaterThanOrEqualTo(2);
			routes.Add(Route(result, e));
		}

		routes.Count.Should().Be(3);
	}

	[VerifyTest]
	public void AnInvisibleEdgePlacesItsEnds()
	{
		var input = DreadTreeTests.Graph(DreadDirection.TopToBottom, [(80, 36, 0), (80, 36, 1), (80, 36, 2)], [(0, 1, 0, 0), (1, 2, 0, 0)]);
		input.EdgeInvisible[1] = true;

		var result = DreadLayout.Run(input, new DreadScratch(), new DreadOptions());

		result.NodeY[2].Should().BeGreaterThan(result.NodeY[1]);
		result.NodeY[1].Should().BeGreaterThan(result.NodeY[0]);
	}

	[VerifyTest]
	public void ALeastLengthPutsItsEndsThatManyRanksApart()
	{
		var input = DreadTreeTests.Graph(
			DreadDirection.TopToBottom,
			[(80, 36, 0), (80, 36, 1), (80, 36, 2), (80, 36, 3)],
			[(0, 1, 0, 0), (1, 2, 0, 0), (0, 3, 0, 0)]);
		input.EdgeMinLength[2] = 3;
		var scratch = new DreadScratch();

		var result = DreadLayout.Run(input, scratch, new DreadOptions());

		(scratch.NodeRank[3] - scratch.NodeRank[0]).Should().BeGreaterThanOrEqualTo(3);
		result.NodeY[3].Should().BeGreaterThan(result.NodeY[2]);
		DreadGate.Measure(input, result).ToString().Should().Be(Clean);
	}

	[VerifyTest]
	public void ALeastLengthOfZeroIsOneRank()
	{
		var input = DreadTreeTests.Graph(DreadDirection.LeftToRight, [(80, 36, 0), (80, 36, 1)], [(0, 1, 0, 0)]);
		input.EdgeMinLength[0] = 0;

		var result = DreadLayout.Run(input, new DreadScratch(), new DreadOptions());

		result.NodeX[1].Should().BeGreaterThan(result.NodeX[0]);
	}

	[VerifyTest]
	[RowSource(nameof(Directions))]
	public void ASameRankPairSharesARankWithTheFirstBeforeTheSecond(int direction)
	{
		// Node 3 would lie a rank after node 0, and the pair puts it in node 0's rank, before it.
		var input = new DreadInput(4, 2, 0, 1, 0) { Direction = (DreadDirection)direction };
		for (var v = 0; v < 4; v++)
		{
			input.NodeWidth[v] = 80;
			input.NodeHeight[v] = 36;
		}

		(input.EdgeSource[0], input.EdgeTarget[0]) = (0, 1);
		(input.EdgeSource[1], input.EdgeTarget[1]) = (2, 3);
		(input.SameRankFirst[0], input.SameRankSecond[0]) = (3, 0);
		var scratch = new DreadScratch();

		var result = DreadLayout.Run(input, scratch, new DreadOptions());

		scratch.NodeRank[3].Should().Be(scratch.NodeRank[0]);
		var horizontal = direction >= 2;
		(horizontal ? result.NodeY[3] : result.NodeX[3]).Should().BeLessThan(horizontal ? result.NodeY[0] : result.NodeX[0]);
		DreadGate.Measure(input, result).ToString().Should().Be(Clean);
	}

	[VerifyTest]
	[RowSource(nameof(Directions))]
	public void AnEdgeBetweenTheNodesOfAPairRunsInsideTheirRank(int direction)
	{
		var input = new DreadInput(3, 2, 0, 1, 0) { Direction = (DreadDirection)direction };
		for (var v = 0; v < 3; v++)
		{
			input.NodeWidth[v] = 80;
			input.NodeHeight[v] = 36;
		}

		(input.EdgeSource[0], input.EdgeTarget[0]) = (0, 1);
		(input.EdgeSource[1], input.EdgeTarget[1]) = (0, 2);
		(input.SameRankFirst[0], input.SameRankSecond[0]) = (0, 1);
		var scratch = new DreadScratch();

		var result = DreadLayout.Run(input, scratch, new DreadOptions());

		scratch.NodeRank[1].Should().Be(scratch.NodeRank[0]);
		result.RouteLength[0].Should().Be(4);
		OnBorder(result, 0, 0, 0).Should().BeTrue();
		OnBorder(result, 0, 1, 3).Should().BeTrue();
		DreadGate.Measure(input, result).ToString().Should().Be(Clean);
	}

	[VerifyTest]
	[RowSource(nameof(Directions))]
	public void HeadAndTailLabelsSitBesideTheirEndsClearOfTheNodes(int direction)
	{
		var input = DreadTreeTests.Graph(
			(DreadDirection)direction,
			[(80, 36, 0), (80, 36, 1), (80, 36, 2)],
			[(0, 1, 30, 14), (0, 2, 0, 0), (2, 1, 0, 0)]);
		Label(input, 0, DreadInput.HeadLabel, 24, 14);
		Label(input, 0, DreadInput.TailLabel, 18, 14);
		Label(input, 2, DreadInput.HeadLabel, 20, 14);

		var result = DreadLayout.Run(input, new DreadScratch(), new DreadOptions());

		DreadGate.Measure(input, result).ToString().Should().Be(Clean);
		var head = 0 * DreadInput.LabelSlots + DreadInput.HeadLabel;
		var tail = 0 * DreadInput.LabelSlots + DreadInput.TailLabel;
		result.LabelPlaced[head].Should().BeTrue();
		result.LabelPlaced[tail].Should().BeTrue();
		var last = result.RouteLength[0] - 1;
		Distance(result, head, result.PointX(0, last), result.PointY(0, last)).Should().BeLessThan(Distance(result, head, result.PointX(0, 0), result.PointY(0, 0)));
		Distance(result, tail, result.PointX(0, 0), result.PointY(0, 0)).Should().BeLessThan(Distance(result, tail, result.PointX(0, last), result.PointY(0, last)));
	}

	[VerifyTest]
	public void AGraphWithNoNodeAndAnEdgeBetweenGroupsFramesBoth()
	{
		var input = new DreadInput(0, 1, 2, 0, 0);
		for (var g = 0; g < 2; g++)
		{
			input.GroupTitleWidth[g] = 50;
			input.GroupTitleHeight[g] = 18;
		}

		(input.EdgeSourceGroup[0], input.EdgeTargetGroup[0]) = (0, 1);

		var result = DreadLayout.Run(input, new DreadScratch(), new DreadOptions());

		var gate = DreadGate.Measure(input, result);
		gate.ToString().Should().Be(Clean);
		result.RouteLength[0].Should().BeGreaterThanOrEqualTo(2);
	}

	[VerifyTest]
	public void AGraphWithNoNodeGivesAnEmptyDrawing()
	{
		var result = DreadLayout.Run(new DreadInput(0, 0, 0, 0, 0), new DreadScratch(), new DreadOptions());

		result.Width.Should().Be(0);
		result.Height.Should().Be(0);
	}

	[VerifyTest]
	[RowSource(nameof(Directions))]
	public void ANodeWithNoEdgeAndAGroupWithNoMemberAreDrawn(int direction)
	{
		var input = new DreadInput(3, 1, 2, 0, 0) { Direction = (DreadDirection)direction };
		for (var v = 0; v < 3; v++)
		{
			input.NodeWidth[v] = 80;
			input.NodeHeight[v] = 36;
		}

		input.NodeGroup[0] = 0;
		(input.EdgeSource[0], input.EdgeTarget[0]) = (0, 1);
		input.GroupTitleWidth[1] = 40;
		input.GroupTitleHeight[1] = 16;

		var result = DreadLayout.Run(input, new DreadScratch(), new DreadOptions());

		DreadGate.Measure(input, result).ToString().Should().Be(Clean);
		result.GroupFramed[1].Should().BeTrue();
	}

	[VerifyTest]
	[RowSource(nameof(Directions))]
	public void AnEdgeWhoseTwoEndsAreOneGroupLoopsOnItsFrame(int direction)
	{
		// Group 0 holds node 0, and group 1 holds nothing. Each has an edge from itself to itself.
		var input = new DreadInput(2, 3, 2, 0, 0) { Direction = (DreadDirection)direction };
		for (var v = 0; v < 2; v++)
		{
			input.NodeWidth[v] = 80;
			input.NodeHeight[v] = 36;
		}

		input.NodeGroup[0] = 0;
		input.GroupPadding[0] = 8;
		input.GroupTitleWidth[0] = 40;
		input.GroupTitleHeight[0] = 16;
		input.GroupTitleWidth[1] = 40;
		input.GroupTitleHeight[1] = 16;
		(input.EdgeSource[0], input.EdgeTarget[0]) = (0, 1);
		(input.EdgeSourceGroup[1], input.EdgeTargetGroup[1]) = (0, 0);
		(input.EdgeSourceGroup[2], input.EdgeTargetGroup[2]) = (1, 1);

		var result = DreadLayout.Run(input, new DreadScratch(), new DreadOptions());

		var gate = DreadGate.Measure(input, result);
		gate.EndsOffBorder.Should().Be(0, $"{gate}");
		gate.NodeOverlaps.Should().Be(0, $"{gate}");
		gate.TracesThroughNodes.Should().Be(0, $"{gate}");
		gate.SlantedSegments.Should().Be(0, $"{gate}");
		FrameFaults(gate).Should().Be(0, $"{gate}");
		result.RouteLength[1].Should().Be(4);
		result.RouteLength[2].Should().Be(4);
	}

	[VerifyTest]
	public void TheTreePathTakesNoLeastLengthAndNoEndLabel()
	{
		var input = DreadTreeTests.Graph(DreadDirection.TopToBottom, [(80, 36, 0), (80, 36, 1)], [(0, 1, 0, 0)]);
		var forest = new DreadForest();
		forest.Classify(input).Should().Be(DreadForestKind.Rooted);

		input.EdgeMinLength[0] = 2;
		forest.Classify(input).Should().Be(DreadForestKind.LeastLength);

		input.EdgeMinLength[0] = 1;
		Label(input, 0, DreadInput.TailLabel, 20, 14);
		forest.Classify(input).Should().Be(DreadForestKind.EndLabels);
	}

	/// <summary>
	/// Random graphs with every kind of edge above and groups up to four deep: the layout throws nothing, every value is
	/// finite, and the gate finds no node overlap, no trace through a node, no slanted segment and no frame fault but a
	/// trace through a frame, which <see cref="DreadFramesTests"/> records. A new scratch and a used one give the same
	/// bits.
	/// </summary>
	[VerifyTest]
	public void RandomGraphsWithEveryKindOfEdgeGiveFiniteDrawingsThatPassTheGatesGeometry() =>
		Gen.Select(Gen.Int[1, 24], Gen.Int[0, 3], Gen.Int[0, 2], Gen.Int).Sample((nodes, direction, compaction, seed) =>
		{
			var input = Whole(nodes, direction, compaction / 2.0, seed);
			var used = new DreadScratch();
			DreadLayout.Run(Whole(25 - nodes, 3 - direction, 1 - compaction / 2.0, seed ^ 1), used, new DreadOptions());

			var result = DreadLayout.Run(input, new DreadScratch(), new DreadOptions());
			var gate = DreadGate.Measure(input, result);
			var problems = DreadLayeredTests.NotFinite(input, result);
			var whole = DreadLayeredTests.Whole(input, result);

			problems.Should().BeEmpty($"{string.Join('\n', problems)}");
			gate.NodeOverlaps.Should().Be(0, $"{gate}");
			gate.TracesThroughNodes.Should().Be(0, $"{gate}");
			gate.SlantedSegments.Should().Be(0, $"{gate}");
			FrameFaults(gate).Should().Be(0, $"{gate}");
			LineAssert.Equal(DreadLayeredTests.Whole(input, DreadLayout.Run(input, used, new DreadOptions())).Split('\n'), whole.Split('\n'));
		});

	/// <summary>
	/// Writes a self loop and edges that end on groups, top to bottom and left to right, as SVG to
	/// .artifacts/death-rattle-dazzle when <c>STM_DREAD_PICTURES=1</c>, and checks the pictures either way.
	/// </summary>
	[VerifyTest]
	[Row("self-loop", 0)]
	[Row("self-loop", 2)]
	[Row("group-ends", 0)]
	[Row("group-ends", 2)]
	public void APictureOfAWholeGraphIsAnSvg(string name, int direction)
	{
		var input = name == "self-loop" ? SelfLoop((DreadDirection)direction) : GroupEnds((DreadDirection)direction);
		var result = DreadLayout.Run(input, new DreadScratch(), new DreadOptions());

		var svg = DreadFramesTests.Picture(input, result);

		svg.Should().StartWith("<svg");
		if (Environment.GetEnvironmentVariable(PicturesVariable) is { Length: > 0 })
		{
			var folder = Path.Combine(Repository.Root(), ".artifacts", "death-rattle-dazzle");
			Directory.CreateDirectory(folder);
			File.WriteAllText(Path.Combine(folder, $"{name}-{(DreadDirection)direction}.svg"), svg);
		}
	}

	private static readonly string Clean =
		"node overlaps 0, traces through nodes 0, traces on one line 0, slanted segments 0, ends off border 0, label hits 0, labels on markers 0, "
		+ "nodes outside frames 0, foreign nodes in frames 0, frame overlaps 0, crowded frames 0, traces through frames 0, empty frames off size 0";

	/// <summary>The frame faults of the gate but a trace through a frame.</summary>
	private static int FrameFaults(DreadGate gate) =>
		gate.NodesOutsideFrames + gate.ForeignNodesInFrames + gate.FrameOverlaps + gate.CrowdedFrames + gate.EmptyFramesOffSize;

	/// <summary>A chain of three nodes whose middle one has a labelled self loop, and whose last has two loops.</summary>
	private static DreadInput SelfLoop(DreadDirection direction)
	{
		var input = DreadTreeTests.Graph(
			direction,
			[(80, 36, 0), (90, 40, 1), (80, 36, 2)],
			[(0, 1, 0, 0), (1, 1, 40, 14), (1, 2, 0, 0), (2, 2, 0, 0), (2, 2, 0, 0)]);
		return input;
	}

	/// <summary>
	/// Group 0 holds nodes 1 and 2 and group 1, which holds node 3. Node 0 points at group 0, group 0 at node 4, node 3 at
	/// group 0, which holds it, group 1 at group 0, which holds it, and group 0 at group 2, which holds nothing.
	/// </summary>
	private static DreadInput GroupEnds(DreadDirection direction)
	{
		var input = new DreadInput(5, 7, 3, 0, 0) { Direction = direction };
		for (var v = 0; v < 5; v++)
		{
			input.NodeWidth[v] = 80;
			input.NodeHeight[v] = 36;
		}

		input.GroupParent[1] = 0;
		for (var g = 0; g < 3; g++)
		{
			input.GroupPadding[g] = 8;
			input.GroupTitleWidth[g] = 50;
			input.GroupTitleHeight[g] = 18;
		}

		input.NodeGroup[1] = 0;
		input.NodeGroup[2] = 0;
		input.NodeGroup[3] = 1;
		(input.EdgeSource[0], input.EdgeTargetGroup[0]) = (0, 0);
		(input.EdgeSourceGroup[1], input.EdgeTarget[1]) = (0, 4);
		(input.EdgeSource[2], input.EdgeTargetGroup[2]) = (3, 0);
		(input.EdgeSourceGroup[3], input.EdgeTargetGroup[3]) = (1, 0);
		(input.EdgeSourceGroup[4], input.EdgeTargetGroup[4]) = (0, 2);
		(input.EdgeSource[5], input.EdgeTarget[5]) = (1, 2);
		(input.EdgeSource[6], input.EdgeTarget[6]) = (2, 3);
		input.Validate();
		return input;
	}

	/// <summary>
	/// A random graph of <paramref name="count"/> nodes, as <see cref="DreadFramesTests.NestedGraph"/> makes one, with self
	/// loops, edges that end on groups, repeated and reversed edges, invisible edges, least lengths from 0 to 3, same-rank
	/// pairs and labels at heads and tails added.
	/// </summary>
	internal static DreadInput Whole(int count, int direction, double compaction, int seed)
	{
		var nested = DreadFramesTests.NestedGraph(count, direction, compaction, seed);
		var random = new Random(seed ^ 0x3a7d);
		var groups = nested.GroupCount;
		var extra = new List<(int From, int To, int FromGroup, int ToGroup)>();
		var wanted = random.Next(count + 3);
		for (var k = 0; k < wanted; k++)
		{
			var kind = random.Next(groups > 0 ? 6 : 3);
			var a = random.Next(count);
			var b = random.Next(count);
			var g = groups > 0 ? random.Next(groups) : -1;
			var h = groups > 0 ? random.Next(groups) : -1;
			extra.Add(kind switch
			{
				0 => (a, a, -1, -1),
				1 => nested.EdgeCount > 0 ? (nested.EdgeTarget[random.Next(nested.EdgeCount)], a, -1, -1) : (a, b, -1, -1),
				2 => (a, b, -1, -1),
				3 => (a, -1, -1, g),
				4 => (-1, a, g, -1),
				_ => (-1, -1, g, h),
			});
		}

		var pairs = count > 1 ? random.Next(3) : 0;
		var input = new DreadInput(count, nested.EdgeCount + extra.Count, groups, pairs, 0) { Direction = nested.Direction, Compaction = compaction };
		for (var v = 0; v < count; v++)
		{
			input.NodeWidth[v] = nested.NodeWidth[v];
			input.NodeHeight[v] = nested.NodeHeight[v];
			input.NodeDeclared[v] = nested.NodeDeclared[v];
			input.NodeGroup[v] = nested.NodeGroup[v];
		}

		for (var g = 0; g < groups; g++)
		{
			input.GroupParent[g] = nested.GroupParent[g];
			input.GroupPadding[g] = nested.GroupPadding[g];
			input.GroupTitleWidth[g] = nested.GroupTitleWidth[g];
			input.GroupTitleHeight[g] = nested.GroupTitleHeight[g];
		}

		for (var e = 0; e < input.EdgeCount; e++)
		{
			if (e < nested.EdgeCount)
			{
				input.EdgeSource[e] = nested.EdgeSource[e];
				input.EdgeTarget[e] = nested.EdgeTarget[e];
				input.EdgeLine[e] = nested.EdgeLine[e];
				for (var slot = 0; slot < DreadInput.LabelSlots; slot++)
				{
					var label = e * DreadInput.LabelSlots + slot;
					input.LabelShown[label] = nested.LabelShown[label];
					input.LabelWidth[label] = nested.LabelWidth[label];
					input.LabelHeight[label] = nested.LabelHeight[label];
				}
			}
			else
			{
				var (from, to, fromGroup, toGroup) = extra[e - nested.EdgeCount];
				(input.EdgeSource[e], input.EdgeTarget[e], input.EdgeSourceGroup[e], input.EdgeTargetGroup[e]) = (from, to, fromGroup, toGroup);
			}

			input.EdgeInvisible[e] = random.Next(8) == 0;
			input.EdgeMinLength[e] = random.Next(5) == 0 ? random.Next(4) : 1;
			if (random.Next(5) == 0)
			{
				Label(input, e, DreadInput.HeadLabel, 12 + random.Next(30), 12 + random.Next(8));
			}

			if (random.Next(5) == 0)
			{
				Label(input, e, DreadInput.TailLabel, 12 + random.Next(30), 12 + random.Next(8));
			}
		}

		for (var p = 0; p < pairs; p++)
		{
			input.SameRankFirst[p] = random.Next(count);
			input.SameRankSecond[p] = random.Next(count);
		}

		input.Validate();
		return input;
	}

	private static void Label(DreadInput input, int e, int slot, double width, double height)
	{
		var label = e * DreadInput.LabelSlots + slot;
		input.LabelShown[label] = true;
		input.LabelWidth[label] = width;
		input.LabelHeight[label] = height;
	}

	/// <summary>Whether point <paramref name="i"/> of edge <paramref name="e"/>'s route lies on the border of node <paramref name="v"/>.</summary>
	private static bool OnBorder(DreadResult result, int e, int v, int i)
	{
		var dx = Math.Abs(result.PointX(e, i) - result.NodeX[v]);
		var dy = Math.Abs(result.PointY(e, i) - result.NodeY[v]);
		var w = result.NodeWidth[v] / 2;
		var h = result.NodeHeight[v] / 2;
		return dx <= w + Eps && dy <= h + Eps && (Math.Abs(dx - w) < Eps || Math.Abs(dy - h) < Eps);
	}

	private static bool OnFrame(DreadResult result, int g, double x, double y)
	{
		var left = result.GroupLeft[g];
		var top = result.GroupTop[g];
		var right = left + result.GroupWidth[g];
		var bottom = top + result.GroupHeight[g];
		var inside = x >= left - Eps && x <= right + Eps && y >= top - Eps && y <= bottom + Eps;
		return inside && (Math.Abs(x - left) < Eps || Math.Abs(x - right) < Eps || Math.Abs(y - top) < Eps || Math.Abs(y - bottom) < Eps);
	}

	private static double Distance(DreadResult result, int label, double x, double y) =>
		Math.Abs(result.LabelX[label] - x) + Math.Abs(result.LabelY[label] - y);

	private static string Route(DreadResult result, int e)
	{
		var points = new List<string>();
		for (var i = 0; i < result.RouteLength[e]; i++)
		{
			points.Add($"{result.PointX(e, i)},{result.PointY(e, i)}");
		}

		return string.Join(' ', points);
	}
}
