using System.Globalization;
using CsCheck;
using SplashTheMusical.Conformance;
using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Tests.Layout.DeathRattleDazzle;

/// <summary>
/// <see cref="DreadTree"/>: graphs made by hand give the coordinates the research code of ipjohnson/SplashTheMusical#824
/// gives them, random rooted forests pass the gate with no crossing, and a used scratch gives a new one's drawing.
/// </summary>
/// <remarks>
/// The expected lines of the hand-made graphs were printed by the research code's <c>TreeLayout.Layout</c> with
/// <c>Options("spine in the middle, own ports", SiblingOrder.ContinuingMiddle, ParentPlace.Spine, false)</c>, a node gap
/// of 40, a rank gap of 50 and a pitch of 12, each double in its round-trip form.
/// </remarks>
public class DreadTreeTests
{
	[VerifyTest]
	public void AnOnlyContinuingChildMovesToTheMiddleUnderItsParent()
	{
		var input = Graph(
			DreadDirection.TopToBottom,
			[(120, 40, 0), (60, 30, 10), (80, 30, 5), (60, 30, 30), (70, 30, 40), (50, 30, 50)],
			[(0, 1, 0, 0), (0, 2, 40, 20), (0, 3, 0, 0), (2, 4, 0, 0), (2, 5, 0, 0)]);

		LineAssert.Equal(
			Describe(DreadTree.Run(input, new DreadScratch())),
			"size 280 228",
			"node 0 140 20",
			"node 1 30 133",
			"node 2 140 133",
			"node 3 250 133",
			"node 4 90 213",
			"node 5 190 213",
			"route 0 owner 0: 120, 40, 120, 65, 30, 65, 30, 118",
			"route 1 owner 0: 140, 40, 140, 118",
			"route 2 owner 0: 160, 40, 160, 65, 250, 65, 250, 118",
			"route 3 owner 2: 130, 148, 130, 173, 90, 173, 90, 198",
			"route 4 owner 2: 150, 148, 150, 173, 190, 173, 190, 198",
			"label 1 140 98");
	}

	[VerifyTest]
	public void AnInwardTreeIsTurnedOverWithItsRootLast()
	{
		var input = Graph(
			DreadDirection.LeftToRight,
			[(90, 40, 0), (70, 36, 1), (110, 30, 2), (60, 30, 3)],
			[(1, 0, 0, 0), (2, 0, 52, 21), (3, 1, 0, 0)]);

		LineAssert.Equal(
			Describe(DreadTree.Run(input, new DreadScratch())),
			"size 420 106",
			"node 0 375 28",
			"node 1 165 18",
			"node 2 165 91",
			"node 3 30 18",
			"route 0 owner 0: 200, 18, 330, 18",
			"route 1 owner 0: 220, 91, 305, 91, 305, 38, 330, 38",
			"route 2 owner 1: 60, 18, 130, 18",
			"label 1 256 91");
	}

	[VerifyTest]
	public void TreesFollowTheFirstNodeTheAuthorDeclaredInThem()
	{
		var input = Graph(
			DreadDirection.BottomToTop,
			[(60, 30, 30), (60, 30, 40), (100, 50, 0), (40, 30, 1), (40, 30, 2)],
			[(0, 1, 0, 0), (2, 3, 0, 0), (2, 4, 30, 18)]);

		LineAssert.Equal(
			Describe(DreadTree.Run(input, new DreadScratch())),
			"size 240 156",
			"node 0 210 141",
			"node 1 210 61",
			"node 2 60 131",
			"node 3 20 15",
			"node 4 100 15",
			"route 0 owner 0: 210, 126, 210, 76",
			"route 1 owner 2: 50, 106, 50, 81, 20, 81, 20, 30",
			"route 2 owner 2: 70, 106, 70, 81, 100, 81, 100, 30",
			"label 2 100 49");
	}

	[VerifyTest]
	public void TracesThatTurnTheSameWayTakeTracksAPitchApart()
	{
		var input = Graph(
			DreadDirection.RightToLeft,
			[(30, 30, 0), (100, 40, 1), (100, 40, -1), (100, 40, 3), (100, 40, 2)],
			[(0, 1, 0, 0), (0, 2, 0, 0), (0, 3, 0, 0), (0, 4, 0, 0)]);

		LineAssert.Equal(
			Describe(DreadTree.Run(input, new DreadScratch())),
			"size 192 280",
			"node 0 177 140",
			"node 1 50 20",
			"node 2 50 260",
			"node 3 50 180",
			"node 4 50 100",
			"route 0 owner 0: 162, 135, 137, 135, 137, 20, 100, 20",
			"route 1 owner 0: 162, 145, 137, 145, 137, 260, 100, 260",
			"route 2 owner 0: 162, 141.66666666666666, 125, 141.66666666666666, 125, 180, 100, 180",
			"route 3 owner 0: 162, 138.33333333333334, 125, 138.33333333333334, 125, 100, 100, 100");
	}

	[VerifyTest]
	public void AGraphOfNoNodesIsAnEmptyDrawing()
	{
		var result = DreadTree.Run(new DreadInput(0, 0, 0, 0, 0), new DreadScratch());

		result.Width.Should().Be(0);
		result.Height.Should().Be(0);
		result.PointCount.Should().Be(0);
	}

	[VerifyTest]
	public void AGraphThatIsNotARootedForestIsRefused()
	{
		var input = DreadForestTests.Edges(3, (0, 1), (1, 2), (2, 0));

		Throws<ArgumentException>(() => DreadTree.Run(input, new DreadScratch()));
	}

	[VerifyTest]
	public void AGraphThatDoesNotValidateIsRefused()
	{
		var input = DreadForestTests.Edges(2, (0, 1));
		input.NodeWidth[0] = -1;

		Throws<ArgumentException>(() => DreadTree.Run(input, new DreadScratch()));
	}

	[VerifyTest]
	public void TwoLayoutsGiveTheSameBitsWithANewScratchAndAUsedOne()
	{
		var input = Graph(
			DreadDirection.TopToBottom,
			[(120, 40, 0), (60, 30, 10), (80, 30, 5), (60, 30, 30), (70, 30, 40), (50, 30, 50)],
			[(0, 1, 0, 0), (0, 2, 40, 20), (0, 3, 0, 0), (2, 4, 0, 0), (2, 5, 0, 0)]);
		var used = new DreadScratch();
		DreadTree.Run(RandomForest(40, 3, 7), used);

		var fromNew = Whole(DreadTree.Run(input, new DreadScratch()));
		var fromUsed = Whole(DreadTree.Run(input, used));
		var again = Whole(DreadTree.Run(input, used));

		LineAssert.Equal(fromUsed, fromNew);
		LineAssert.Equal(again, fromNew);
	}

	[VerifyTest]
	public void TheScratchCountsTheBuffersOfTheForestTestAndTheTreePath()
	{
		var scratch = new DreadScratch();

		var result = DreadTree.Run(RandomForest(30, 0, 5), scratch);

		scratch.Forest.Size.Should().BeGreaterThan(0);
		scratch.Tree.Size.Should().BeGreaterThan(0);
		scratch.Size.Should().Be(result.Size + scratch.Forest.Size + scratch.Tree.Size);
	}

	[VerifyTest]
	public void RandomRootedForestsPassTheGateWithNoCrossing() =>
		Gen.Select(Gen.Int[1, 40], Gen.Int[0, 3], Gen.Int).Sample((nodes, direction, seed) =>
		{
			var input = RandomForest(nodes, direction, seed);
			var used = new DreadScratch();
			DreadTree.Run(RandomForest(41 - nodes, 3 - direction, seed ^ 1), used);

			var result = DreadTree.Run(input, new DreadScratch());
			var gate = DreadGate.Measure(input, result);
			var crossings = Crossings(input, result);
			var routed = 0;
			for (var e = 0; e < input.EdgeCount; e++)
			{
				routed += result.RouteLength[e] >= 2 ? 1 : 0;
			}

			gate.Passes.Should().BeTrue($"{gate}");
			crossings.Should().Be(0);
			routed.Should().Be(input.EdgeCount);
			LineAssert.Equal(Whole(DreadTree.Run(input, used)), Whole(result));
		});

	/// <summary>
	/// A graph of nodes of a width, a height and a declared order, and edges with a centre label of a width and a height,
	/// or none when the width is 0. It validates.
	/// </summary>
	internal static DreadInput Graph(
		DreadDirection direction,
		(double Width, double Height, int Declared)[] nodes,
		(int From, int To, double LabelWidth, double LabelHeight)[] edges)
	{
		var input = new DreadInput(nodes.Length, edges.Length, 0, 0, 0) { Direction = direction };
		for (var v = 0; v < nodes.Length; v++)
		{
			input.NodeWidth[v] = nodes[v].Width;
			input.NodeHeight[v] = nodes[v].Height;
			input.NodeDeclared[v] = nodes[v].Declared;
		}

		for (var e = 0; e < edges.Length; e++)
		{
			input.EdgeSource[e] = edges[e].From;
			input.EdgeTarget[e] = edges[e].To;
			if (edges[e].LabelWidth > 0)
			{
				var label = e * DreadInput.LabelSlots + DreadInput.CentreLabel;
				input.LabelShown[label] = true;
				input.LabelWidth[label] = edges[e].LabelWidth;
				input.LabelHeight[label] = edges[e].LabelHeight;
			}
		}

		input.Validate();
		return input;
	}

	/// <summary>
	/// A rooted forest of <paramref name="count"/> nodes from <paramref name="seed"/>: nodes in a shuffled order, edges in
	/// another, each tree outward or inward, node and label sizes from 10 to 160, and some nodes not declared.
	/// </summary>
	private static DreadInput RandomForest(int count, int direction, int seed)
	{
		var random = new Random(seed);
		var place = Shuffled(random, count);
		var parent = new int[count];
		var root = new int[count];
		var inward = new bool[count];
		var edges = new List<(int From, int To, double LabelWidth, double LabelHeight)>();
		for (var i = 0; i < count; i++)
		{
			parent[i] = i > 0 && random.Next(5) != 0 ? random.Next(i) : -1;
			root[i] = parent[i] < 0 ? i : root[parent[i]];
			inward[i] = parent[i] < 0 ? random.Next(2) == 0 : inward[parent[i]];
			if (parent[i] >= 0)
			{
				var labelled = random.Next(3) == 0;
				var from = place[inward[i] ? i : parent[i]];
				var to = place[inward[i] ? parent[i] : i];
				edges.Add((from, to, labelled ? random.Next(10, 121) : 0, labelled ? random.Next(14, 41) : 0));
			}
		}

		var nodes = new (double Width, double Height, int Declared)[count];
		for (var i = 0; i < count; i++)
		{
			nodes[place[i]] = (random.Next(10, 161), random.Next(10, 81), random.Next(6) == 0 ? -1 : random.Next(200));
		}

		var order = Shuffled(random, edges.Count);
		var shuffled = new (int From, int To, double LabelWidth, double LabelHeight)[edges.Count];
		for (var e = 0; e < edges.Count; e++)
		{
			shuffled[order[e]] = edges[e];
		}

		return Graph((DreadDirection)direction, nodes, shuffled);
	}

	private static int[] Shuffled(Random random, int count)
	{
		var items = new int[count];
		for (var i = 0; i < count; i++)
		{
			items[i] = i;
		}

		random.Shuffle(items);
		return items;
	}

	/// <summary>The drawing in the lines the research code's coordinates were printed in.</summary>
	private static List<string> Describe(DreadResult result)
	{
		var lines = new List<string> { $"size {Text(result.Width)} {Text(result.Height)}" };
		for (var v = 0; v < result.NodeCount; v++)
		{
			lines.Add($"node {v} {Text(result.NodeX[v])} {Text(result.NodeY[v])}");
		}

		for (var e = 0; e < result.EdgeCount; e++)
		{
			if (result.RouteLength[e] > 0)
			{
				var points = new List<string>();
				for (var i = 0; i < result.RouteLength[e]; i++)
				{
					points.Add($"{Text(result.PointX(e, i))}, {Text(result.PointY(e, i))}");
				}

				lines.Add($"route {e} owner {result.RouteOwner[e]}: {string.Join(", ", points)}");
			}
		}

		for (var e = 0; e < result.EdgeCount; e++)
		{
			for (var slot = 0; slot < DreadInput.LabelSlots; slot++)
			{
				var label = e * DreadInput.LabelSlots + slot;
				if (result.LabelPlaced[label])
				{
					lines.Add($"label {e}{(slot == DreadInput.CentreLabel ? "" : $" slot {slot}")} {Text(result.LabelX[label])} {Text(result.LabelY[label])}");
				}
			}
		}

		return lines;
	}

	/// <summary>
	/// The drawing's lines with the node sizes as drawn. A double's round-trip text is one text per bits, so two drawings
	/// of the same lines have the same bits.
	/// </summary>
	private static List<string> Whole(DreadResult result)
	{
		var lines = Describe(result);
		for (var v = 0; v < result.NodeCount; v++)
		{
			lines.Add($"node {v} size {Text(result.NodeWidth[v])} {Text(result.NodeHeight[v])}");
		}

		return lines;
	}

	private static string Text(double value) => value.ToString("R", CultureInfo.InvariantCulture);

	/// <summary>The pairs of a horizontal and a vertical segment of two edges that cross inside both.</summary>
	private static int Crossings(DreadInput input, DreadResult result)
	{
		const double Eps = 0.01;
		var crossings = 0;
		for (var a = 0; a < input.EdgeCount; a++)
		{
			for (var b = 0; b < input.EdgeCount; b++)
			{
				if (a == b)
				{
					continue;
				}

				for (var i = 0; i + 1 < result.RouteLength[a]; i++)
				{
					var hy = result.PointY(a, i);
					if (Math.Abs(hy - result.PointY(a, i + 1)) >= Eps)
					{
						continue;
					}

					var hMin = Math.Min(result.PointX(a, i), result.PointX(a, i + 1));
					var hMax = Math.Max(result.PointX(a, i), result.PointX(a, i + 1));
					for (var j = 0; j + 1 < result.RouteLength[b]; j++)
					{
						var vx = result.PointX(b, j);
						if (Math.Abs(vx - result.PointX(b, j + 1)) >= Eps)
						{
							continue;
						}

						var vMin = Math.Min(result.PointY(b, j), result.PointY(b, j + 1));
						var vMax = Math.Max(result.PointY(b, j), result.PointY(b, j + 1));
						if (vx > hMin + Eps && vx < hMax - Eps && hy > vMin + Eps && hy < vMax - Eps)
						{
							crossings++;
						}
					}
				}
			}
		}

		return crossings;
	}
}
