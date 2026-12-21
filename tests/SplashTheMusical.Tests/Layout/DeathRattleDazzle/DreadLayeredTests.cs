using System.Text;
using CsCheck;
using SplashTheMusical.Conformance;
using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Tests.Layout.DeathRattleDazzle;

/// <summary>
/// <see cref="DreadLayered"/>: the layered path gives the drawing the research code of ipjohnson/SplashTheMusical#824
/// gives with <c>slides: false</c>, which <see cref="DreadLayeredResearch"/> holds, for graphs made by hand in each
/// direction and seeded random graphs. Random graphs laid out with the default options, and so with the slide rules,
/// give finite drawings with no node overlap, no trace through a node and no slanted segment, and a used scratch gives
/// a new one's bits.
/// </summary>
public class DreadLayeredTests
{
	/// <summary>
	/// The graphs whose research text <see cref="DreadLayeredResearch"/> holds, but for those with a group inside a group
	/// or a group that holds no node, which the path frames where the research code does not, and those with a self loop,
	/// which the path draws beside its node where the research code leaves it out, and those of <see cref="PiledShifts"/>.
	/// </summary>
	public static IEnumerable<string> Cases()
	{
		foreach (var name in DreadLayeredResearch.Names)
		{
			var input = DreadOrderTests.Parse(DreadLayeredSpecs.Of(name)).Input;
			if (!DreadOrderTests.Nested(input) && !HasEmptyGroup(input) && !HasSelfLoop(input) && !PiledShifts.Contains(name))
			{
				yield return name;
			}
		}
	}

	/// <summary>
	/// The graphs where the research code's band alignment moves an item that had room by its border's shift, which
	/// <see cref="DreadCross"/> moves only as far as its gap needs, so the drawing is not the research code's.
	/// </summary>
	public static IReadOnlyList<string> PiledShifts { get; } = ["random 37"];

	public static IEnumerable<string> PiledShiftCases() => PiledShifts;

	[VerifyTest]
	[RowSource(nameof(PiledShiftCases))]
	public void AGraphOfPiledShiftsIsNotTheResearchCodesDrawing(string name)
	{
		var (input, options) = DreadOrderTests.Parse(DreadLayeredSpecs.Of(name));
		var scratch = new DreadScratch();

		var text = Describe(name, input, DreadLayered.Run(input, scratch, options), scratch);

		text.Should().NotBe(DreadLayeredResearch.Of(name), "a graph the path draws as the research code does leaves the list");
	}

	/// <summary>Whether an edge of <paramref name="input"/> leaves and enters one node.</summary>
	internal static bool HasSelfLoop(DreadInput input)
	{
		for (var e = 0; e < input.EdgeCount; e++)
		{
			if (input.EdgeSource[e] >= 0 && input.EdgeSource[e] == input.EdgeTarget[e])
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>Whether a group of <paramref name="input"/> holds no node.</summary>
	internal static bool HasEmptyGroup(DreadInput input)
	{
		var held = new bool[input.GroupCount];
		for (var v = 0; v < input.NodeCount; v++)
		{
			if (input.NodeGroup[v] >= 0)
			{
				held[input.NodeGroup[v]] = true;
			}
		}

		return Array.IndexOf(held, false) >= 0;
	}

	[VerifyTest]
	[RowSource(nameof(Cases))]
	public void ThePathGivesTheResearchCodesDrawing(string name)
	{
		var (input, options) = DreadOrderTests.Parse(DreadLayeredSpecs.Of(name));
		var scratch = new DreadScratch();

		var text = Describe(name, input, DreadLayered.Run(input, scratch, options), scratch);

		LineAssert.Equal(text.Split('\n'), DreadLayeredResearch.Of(name).Split('\n'));
	}

	[VerifyTest]
	[RowSource(nameof(Cases))]
	public void AUsedScratchGivesWhatANewOneGives(string name)
	{
		var used = new DreadScratch();
		foreach (var other in new[] { "random 4 crowded", "hand group LR", "random 9", "hand fan TB 1" })
		{
			var (otherInput, otherOptions) = DreadOrderTests.Parse(DreadLayeredSpecs.Of(other));
			DreadLayered.Run(otherInput, used, otherOptions);
		}

		var (input, options) = DreadOrderTests.Parse(DreadLayeredSpecs.Of(name));
		var fresh = new DreadScratch();

		var fromUsed = Whole(input, DreadLayered.Run(input, used, options));
		var fromNew = Whole(input, DreadLayered.Run(input, fresh, options));
		var again = Whole(input, DreadLayered.Run(input, fresh, options));

		LineAssert.Equal(fromUsed.Split('\n'), fromNew.Split('\n'));
		LineAssert.Equal(again.Split('\n'), fromNew.Split('\n'));
	}

	[VerifyTest]
	public void RandomGraphsGiveFiniteDrawingsThatPassTheGatesGeometry() =>
		Gen.Select(Gen.Int[1, 30], Gen.Int[0, 3], Gen.Int[0, 2], Gen.Int).Sample((nodes, direction, compaction, seed) =>
		{
			var input = RandomGraph(nodes, direction, compaction / 2.0, seed);
			var used = new DreadScratch();
			DreadLayered.Run(RandomGraph(31 - nodes, 3 - direction, 1 - compaction / 2.0, seed ^ 1), used, new DreadOptions());

			var result = DreadLayered.Run(input, new DreadScratch(), new DreadOptions());
			var gate = DreadGate.Measure(input, result);
			var problems = NotFinite(input, result);

			problems.Should().BeEmpty($"{string.Join('\n', problems)}");
			gate.NodeOverlaps.Should().Be(0, $"{gate}");
			gate.TracesThroughNodes.Should().Be(0, $"{gate}");
			gate.SlantedSegments.Should().Be(0, $"{gate}");
			gate.EndsOffBorder.Should().Be(0, $"{gate}");
			LineAssert.Equal(Whole(input, DreadLayered.Run(input, used, new DreadOptions())).Split('\n'), Whole(input, result).Split('\n'));
		});

	[VerifyTest]
	public void CompactionOneSharesALineThatCompactionZeroKeepsApart()
	{
		var apart = Lay("hand fan TB 0");
		var shared = Lay("hand fan TB 1");

		// Edges 3 and 4 leave node 0 with one line style and pass the same three ranks.
		Start(shared, 3, 4).Should().Be(Start(shared, 4, 4));
		Start(apart, 3, 2).Should().NotBe(Start(apart, 4, 2));
		Start(shared, 5, 2).Should().NotBe(Start(shared, 3, 2));
	}

	[VerifyTest]
	public void ANodeGrowsToHoldAPortForEachEdge()
	{
		var input = DreadTreeTests.Graph(
			DreadDirection.TopToBottom,
			[(20, 30, 0), (60, 30, 1), (60, 30, 2), (60, 30, 3), (60, 30, 4)],
			[(0, 1, 0, 0), (0, 2, 0, 0), (0, 3, 0, 0), (0, 4, 0, 0), (1, 2, 0, 0)]);

		var result = DreadLayered.Run(input, new DreadScratch(), new DreadOptions());

		// Four ports a pitch apart and 16 of margin, where the node's own width is 20.
		result.NodeWidth[0].Should().Be(3 * 12 + 16);
		result.NodeHeight[0].Should().Be(30);
		var starts = new double[4];
		for (var e = 0; e < 4; e++)
		{
			result.PointY(e, 0).Should().Be(30);
			starts[e] = result.PointX(e, 0);
		}

		Array.Sort(starts);
		for (var i = 1; i < 4; i++)
		{
			(starts[i] - starts[i - 1]).Should().Be(12);
		}
	}

	[VerifyTest]
	public void APitchOverTwentyKeepsPortsAPitchApart()
	{
		var input = DreadTreeTests.Graph(
			DreadDirection.TopToBottom,
			[(200, 30, 0), (60, 30, 1), (60, 30, 2), (60, 30, 3)],
			[(0, 1, 0, 0), (0, 2, 0, 0), (0, 3, 0, 0), (1, 2, 0, 0)]);
		input.Pitch = 30;

		var result = DreadLayered.Run(input, new DreadScratch(), new DreadOptions());

		var starts = new[] { result.PointX(0, 0), result.PointX(1, 0), result.PointX(2, 0) }.Order().ToArray();
		(starts[1] - starts[0]).Should().Be(30);
		(starts[2] - starts[1]).Should().Be(30);
	}

	[VerifyTest]
	public void ASelfLoopAndAnEdgeToAGroupGetARoute()
	{
		var input = new DreadInput(3, 4, 1, 0, 0);
		input.NodeGroup[2] = 0;
		(input.EdgeSource[0], input.EdgeTarget[0]) = (0, 1);
		(input.EdgeSource[1], input.EdgeTarget[1]) = (1, 1);
		(input.EdgeSource[2], input.EdgeTargetGroup[2]) = (0, 0);
		(input.EdgeSource[3], input.EdgeTarget[3]) = (1, 2);
		for (var v = 0; v < 3; v++)
		{
			input.NodeWidth[v] = 60;
			input.NodeHeight[v] = 30;
		}

		var result = DreadLayered.Run(input, new DreadScratch(), new DreadOptions());

		result.RouteLength[0].Should().BeGreaterThanOrEqualTo(2);
		result.RouteLength[1].Should().Be(4);
		result.RouteLength[2].Should().BeGreaterThanOrEqualTo(2);
		result.RouteLength[3].Should().BeGreaterThanOrEqualTo(2);
		result.GroupFramed[0].Should().BeTrue();
	}

	[VerifyTest]
	public void AGraphOfNoNodesGivesAnEmptyDrawing()
	{
		var result = DreadLayered.Run(new DreadInput(0, 0, 0, 0, 0), new DreadScratch(), new DreadOptions());

		result.NodeCount.Should().Be(0);
		result.PointCount.Should().Be(0);
		result.Width.Should().Be(0);
		result.Height.Should().Be(0);
	}

	[VerifyTest]
	public void AGraphTheInputRefusesIsRefused()
	{
		var (input, options) = DreadOrderTests.Parse(DreadLayeredSpecs.Of("hand chain"));
		input.NodeWidth[1] = double.NaN;

		Throws<ArgumentException>(() => DreadLayered.Run(input, new DreadScratch(), options));
	}

	[VerifyTest]
	public void ANegativeLimitIsRefused()
	{
		var (input, _) = DreadOrderTests.Parse(DreadLayeredSpecs.Of("hand chain"));

		Throws<ArgumentException>(() => DreadLayered.Run(input, new DreadScratch(), new DreadOptions { StepLimit = -2 }));
	}

	/// <summary>
	/// The drawing in <paramref name="result"/>, in the text the research code was printed in: its size, each node's
	/// centre and size, each route with its owner, each label's centre and each band's frame, in full for a graph made by
	/// hand and as a digest for a seeded one.
	/// </summary>
	internal static string Describe(string name, DreadInput input, DreadResult result, DreadScratch scratch)
	{
		var b = new StringBuilder();
		DreadLayeredSpecs.Line(b, "size", result.Width, result.Height);
		for (var v = 0; v < input.NodeCount; v++)
		{
			DreadLayeredSpecs.Line(b, $"node {v}", result.NodeX[v], result.NodeY[v], result.NodeWidth[v], result.NodeHeight[v]);
		}

		for (var e = 0; e < input.EdgeCount; e++)
		{
			if (result.RouteLength[e] > 0)
			{
				DreadLayeredSpecs.Line(b, $"route {e} {result.RouteOwner[e]}", Points(result, e));
			}
		}

		for (var e = 0; e < input.EdgeCount; e++)
		{
			var label = e * DreadInput.LabelSlots + DreadInput.CentreLabel;
			if (result.LabelPlaced[label])
			{
				DreadLayeredSpecs.Line(b, $"label {e}", result.LabelX[label], result.LabelY[label]);
			}
		}

		for (var band = 0; band < scratch.BandCount; band++)
		{
			var g = scratch.BandGroup[band];
			DreadLayeredSpecs.Line(b, $"frame {g}", result.GroupLeft[g], result.GroupTop[g], result.GroupWidth[g], result.GroupHeight[g]);
		}

		return DreadLayeredSpecs.Shorten(name, b.ToString());
	}

	/// <summary>Every value of a drawing, in full, to compare two drawings bit for bit.</summary>
	internal static string Whole(DreadInput input, DreadResult result)
	{
		var b = new StringBuilder();
		DreadLayeredSpecs.Line(b, "size", result.Width, result.Height);
		for (var v = 0; v < input.NodeCount; v++)
		{
			DreadLayeredSpecs.Line(b, $"node {v}", result.NodeX[v], result.NodeY[v], result.NodeWidth[v], result.NodeHeight[v]);
		}

		for (var e = 0; e < input.EdgeCount; e++)
		{
			DreadLayeredSpecs.Line(b, $"route {e} {result.RouteOwner[e]}", Points(result, e));
		}

		for (var label = 0; label < input.EdgeCount * DreadInput.LabelSlots; label++)
		{
			DreadLayeredSpecs.Line(b, $"label {label} {result.LabelPlaced[label]}", result.LabelX[label], result.LabelY[label]);
		}

		for (var g = 0; g < input.GroupCount; g++)
		{
			DreadLayeredSpecs.Line(b, $"frame {g} {result.GroupFramed[g]}", result.GroupLeft[g], result.GroupTop[g], result.GroupWidth[g], result.GroupHeight[g]);
		}

		return b.ToString();
	}

	/// <summary>The points of edge <paramref name="e"/>'s route, as x and y in turn.</summary>
	private static double[] Points(DreadResult result, int e)
	{
		var points = new double[2 * result.RouteLength[e]];
		for (var i = 0; i < result.RouteLength[e]; i++)
		{
			points[2 * i] = result.PointX(e, i);
			points[2 * i + 1] = result.PointY(e, i);
		}

		return points;
	}

	/// <summary>The first <paramref name="count"/> points of edge <paramref name="e"/>'s route as text.</summary>
	private static string Start(DreadResult result, int e, int count) =>
		string.Join(' ', Points(result, e)[..(2 * count)].Select(DreadLayeredSpecs.D));

	private static DreadResult Lay(string name)
	{
		var (input, options) = DreadOrderTests.Parse(DreadLayeredSpecs.Of(name));
		return DreadLayered.Run(input, new DreadScratch(), options);
	}

	/// <summary>Each value of the drawing that is not finite, by what it is.</summary>
	internal static List<string> NotFinite(DreadInput input, DreadResult result)
	{
		var problems = new List<string>();
		void Check(string what, double value)
		{
			if (!double.IsFinite(value))
			{
				problems.Add($"{what} is {value}");
			}
		}

		Check("width", result.Width);
		Check("height", result.Height);
		for (var v = 0; v < input.NodeCount; v++)
		{
			Check($"node {v} x", result.NodeX[v]);
			Check($"node {v} y", result.NodeY[v]);
			Check($"node {v} width", result.NodeWidth[v]);
			Check($"node {v} height", result.NodeHeight[v]);
		}

		for (var i = 0; i < 2 * result.PointCount; i++)
		{
			Check($"point {i / 2}", result.Points[i]);
		}

		for (var label = 0; label < input.EdgeCount * DreadInput.LabelSlots; label++)
		{
			Check($"label {label} x", result.LabelX[label]);
			Check($"label {label} y", result.LabelY[label]);
		}

		for (var g = 0; g < input.GroupCount; g++)
		{
			Check($"group {g} left", result.GroupLeft[g]);
			Check($"group {g} top", result.GroupTop[g]);
			Check($"group {g} width", result.GroupWidth[g]);
			Check($"group {g} height", result.GroupHeight[g]);
		}

		return problems;
	}

	/// <summary>
	/// A graph of <paramref name="count"/> nodes from <paramref name="seed"/> with up to three groups, none nested, and
	/// up to twice as many edges as nodes, without self loops and without an end on a group: node sizes from 20 to 160,
	/// some edges labelled, two line styles, and some nodes not declared.
	/// </summary>
	internal static DreadInput RandomGraph(int count, int direction, double compaction, int seed)
	{
		var random = new Random(seed);
		var groups = random.Next(4);
		var edges = new List<(int From, int To)>();
		var wanted = count > 1 ? random.Next(2 * count + 1) : 0;
		for (var k = 0; k < wanted; k++)
		{
			var from = random.Next(count);
			var to = random.Next(count - 1);
			edges.Add((from, to >= from ? to + 1 : to));
		}

		var input = new DreadInput(count, edges.Count, groups, 0, 0) { Direction = (DreadDirection)direction, Compaction = compaction };
		var declared = Enumerable.Range(0, count).OrderBy(_ => random.Next()).ToArray();
		for (var v = 0; v < count; v++)
		{
			input.NodeWidth[v] = 20 + random.Next(141);
			input.NodeHeight[v] = 20 + random.Next(61);
			input.NodeDeclared[v] = random.Next(8) == 0 ? -1 : 10 * declared[v];
			input.NodeGroup[v] = groups > 0 && random.Next(3) == 0 ? random.Next(groups) : -1;
		}

		for (var e = 0; e < edges.Count; e++)
		{
			input.EdgeSource[e] = edges[e].From;
			input.EdgeTarget[e] = edges[e].To;
			input.EdgeLine[e] = random.Next(2);
			if (random.Next(4) == 0)
			{
				var label = e * DreadInput.LabelSlots + DreadInput.CentreLabel;
				input.LabelShown[label] = true;
				input.LabelWidth[label] = 20 + random.Next(60);
				input.LabelHeight[label] = 12 + random.Next(10);
			}
		}

		input.Validate();
		return input;
	}
}
