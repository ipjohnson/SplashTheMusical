using System.Globalization;
using System.Text;
using SplashTheMusical.Conformance;
using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Tests.Layout.DeathRattleDazzle;

/// <summary>
/// The first stages of the layered path, <see cref="DreadBands"/>, <see cref="DreadCycles"/>, <see cref="DreadRanks"/>
/// and <see cref="DreadItems"/>, give the research code's turned edges, ranks, bands, items, segments, joined edges and
/// chains, which <see cref="DreadLayersResearch"/> holds, for three graphs at compaction 0, 0.5 and 1. A used scratch
/// gives what a new one does, and an edge the research code does not take is left out.
/// </summary>
/// <remarks>
/// The mixed graph has a cycle, nested groups, long edges, a self loop, a node that is not declared and labels, left to
/// right. The fan graph has one source with long edges of two line styles and a group at the end, top to bottom. The
/// steps graph has joined edges whose shared dummies grow, from two sources, bottom to top. The research code bands the
/// nodes of the mixed graph's inner group with its outer group, so its text holds the graph with those nodes moved to
/// the outer group, and the bands of the graph as it is are checked apart.
/// </remarks>
public class DreadLayersTests
{
	private const int Solid = 0;
	private const int Dotted = 1;
	private const int Thick = 2;

	/// <summary>Each graph's name and a compaction.</summary>
	public static IEnumerable<string> Cases() =>
		["mixed 0", "mixed 0.5", "mixed 1", "fan 0", "fan 0.5", "fan 1", "steps 0", "steps 0.5", "steps 1"];

	[VerifyTest]
	[RowSource(nameof(Cases))]
	public void TheStagesGiveTheResearchCodesValues(string row)
	{
		var (graph, compaction) = Case(row);
		var (input, names) = Graph(graph, compaction);
		Flatten(input);

		var scratch = Lay(input, new DreadScratch());

		LineAssert.Equal(Describe(input, scratch, names).Split('\n'), DreadLayersResearch.Of(graph, compaction).Split('\n'));
	}

	[VerifyTest]
	public void EveryGroupThatHoldsANodeAtAnyDepthIsABandInsideItsParents()
	{
		var (input, _) = Graph("mixed", 0);

		var s = Lay(input, new DreadScratch());

		// Node 2 is in side, node 3 in outer and nodes 4, 5 and 8 in inner, which is inside outer.
		s.BandCount.Should().Be(3);
		VerifyEquivalent(s.BandGroup[..3], new[] { 2, 0, 1 });
		VerifyEquivalent(s.BandParent[..3], new[] { -1, -1, 1 });
		VerifyEquivalent(s.NodeBand[..9], new[] { -1, -1, 0, 1, 2, 2, -1, -1, 2 });
		s.BandFirst[1].Should().Be(Math.Min(s.NodeRank[3], s.BandFirst[2]));
		s.BandLast[1].Should().Be(Math.Max(s.NodeRank[3], s.BandLast[2]));
	}

	/// <summary>
	/// Moves the nodes of each group inside a group to its outermost group, and makes the inner groups outermost groups
	/// of no node, which is the graph the research code lays out, because it bands a node with its outermost group.
	/// </summary>
	private static void Flatten(DreadInput input)
	{
		for (var v = 0; v < input.NodeCount; v++)
		{
			var g = input.NodeGroup[v];
			while (g >= 0 && input.GroupParent[g] >= 0)
			{
				g = input.GroupParent[g];
			}

			input.NodeGroup[v] = g;
		}

		Array.Fill(input.GroupParent, -1);
	}

	[VerifyTest]
	[RowSource(nameof(Cases))]
	public void AUsedScratchGivesWhatANewOneGives(string row)
	{
		var used = new DreadScratch();
		foreach (var other in Cases())
		{
			var (graph, compaction) = Case(other);
			Lay(Graph(graph, 1 - compaction).Input, used);
		}

		Lay(Wide(), used);
		var (input, names) = Graph(Case(row).Graph, Case(row).Compaction);

		var fromUsed = Describe(input, Lay(input, used), names);
		var fromNew = Describe(input, Lay(input, new DreadScratch()), names);

		LineAssert.Equal(fromUsed.Split('\n'), fromNew.Split('\n'));
	}

	[VerifyTest]
	public void TwoRunsWithOneScratchGiveTheSameValues()
	{
		var (input, names) = Graph("mixed", 0.5);
		var scratch = new DreadScratch();

		var first = Describe(input, Lay(input, scratch), names);
		var second = Describe(input, Lay(input, scratch), names);

		LineAssert.Equal(second.Split('\n'), first.Split('\n'));
	}

	[VerifyTest]
	public void AnEdgeThatEndsOnAGroupIsSkippedAsASelfLoopIs()
	{
		var (plain, names) = Graph("mixed", 0.5);
		var input = Mixed(0.5, extra: 2);
		input.EdgeSourceGroup[11] = 0;
		input.EdgeTarget[11] = 0;
		input.EdgeSource[12] = 1;
		input.EdgeTargetGroup[12] = 2;
		input.Validate();

		var scratch = Lay(input, new DreadScratch());

		scratch.EdgeSkipped[11].Should().BeTrue();
		scratch.EdgeSkipped[12].Should().BeTrue();
		var expected = Describe(plain, Lay(plain, new DreadScratch()), names).Replace("skipped: 8", "skipped: 8 11 12");
		LineAssert.Equal(Describe(input, scratch, names).Split('\n'), expected.Split('\n'));
	}

	[VerifyTest]
	public void AGraphOfNoNodesHasNoRankAndNoItem()
	{
		var input = new DreadInput(0, 0, 1, 0, 0);
		var scratch = Lay(input, new DreadScratch());

		scratch.BandCount.Should().Be(0);
		scratch.RankCount.Should().Be(0);
		scratch.ItemCount.Should().Be(0);
		scratch.SegmentCount.Should().Be(0);
	}

	[VerifyTest]
	public void NodesOfOneKeyAreInTheOrderOfTheirIndexAndUndeclaredOnesComeLast()
	{
		var input = new DreadInput(20, 0, 0, 0, 0);
		for (var v = 0; v < 20; v++)
		{
			input.NodeDeclared[v] = v < 2 ? -1 : v % 2 == 0 ? 7 : 3;
		}

		var scratch = Lay(input, new DreadScratch());

		VerifyEquivalent(scratch.NodeOrder[..20], new[] { 3, 5, 7, 9, 11, 13, 15, 17, 19, 2, 4, 6, 8, 10, 12, 14, 16, 18, 0, 1 });
	}

	[VerifyTest]
	public void EveryGroupOfADeepChainIsABandInsideTheBandBeforeIt()
	{
		var input = new DreadInput(2, 1, 70, 0, 0);
		for (var g = 1; g < 70; g++)
		{
			input.GroupParent[g] = g - 1;
		}

		input.NodeGroup[0] = 69;
		input.NodeGroup[1] = 63;
		input.EdgeSource[0] = 1;
		input.EdgeTarget[0] = 0;
		input.Validate();

		var scratch = Lay(input, new DreadScratch());

		scratch.BandCount.Should().Be(70);
		VerifyEquivalent(scratch.BandGroup[..70], Enumerable.Range(0, 70).ToArray());
		VerifyEquivalent(scratch.BandParent[..70], Enumerable.Range(-1, 70).ToArray());
		VerifyEquivalent(scratch.NodeBand[..2], new[] { 69, 63 });
	}

	/// <summary>Starts a layout of <paramref name="input"/> on <paramref name="scratch"/> and runs the stages in order.</summary>
	internal static DreadScratch Lay(DreadInput input, DreadScratch scratch, DreadOptions? options = null)
	{
		scratch.Start(input);
		DreadBands.Run(input, scratch);
		DreadCycles.Run(input, scratch);
		DreadRanks.Run(input, scratch);
		DreadItems.Run(input, scratch, options ?? new DreadOptions());
		return scratch;
	}

	/// <summary>
	/// What the stages left in <paramref name="s"/>, in the text the research code was printed in, with each band named
	/// by its group's name in <paramref name="names"/>.
	/// </summary>
	internal static string Describe(DreadInput input, DreadScratch s, string[] names)
	{
		var n = input.NodeCount;
		var m = input.EdgeCount;
		var b = new StringBuilder();
		b.Append("turned:");
		for (var e = 0; e < m; e++)
		{
			if (s.EdgeTurned[e])
			{
				b.Append(' ').Append(e);
			}
		}

		b.Append("\nskipped:");
		for (var e = 0; e < m; e++)
		{
			if (s.EdgeSkipped[e])
			{
				b.Append(' ').Append(e);
			}
		}

		b.Append("\nranks: ").Append(s.RankCount);
		b.Append("\nrank: ").AppendJoin(' ', s.NodeRank[..n]);
		b.Append("\nband: ").AppendJoin(' ', s.NodeBand[..n]);
		for (var g = 0; g < s.BandCount; g++)
		{
			b.Append($"\nband {g}: {names[s.BandGroup[g]]} ranks {s.BandFirst[g]} to {s.BandLast[g]} key {D(s.BandKey[g])}");
		}

		b.Append("\nnode item: ").AppendJoin(' ', s.NodeItem[..n]);
		for (var i = 0; i < s.ItemCount; i++)
		{
			var into = s.ItemIn[s.ItemInStart[i]..s.ItemInStart[i + 1]];
			var outOf = s.ItemOut[s.ItemOutStart[i]..s.ItemOutStart[i + 1]];
			b.Append($"\nitem {i}: kind {s.ItemKind[i]} node {s.ItemNode[i]} band {s.ItemBand[i]} rank {s.ItemRank[i]} key {D(s.ItemKey[i])} ");
			b.Append($"breadth {D(s.ItemBreadth[i])} in [{string.Join(' ', into)}] out [{string.Join(' ', outOf)}]");
		}

		for (var i = 0; i < s.SegmentCount; i++)
		{
			b.Append($"\nseg {i}: {s.SegmentFrom[i]} to {s.SegmentTo[i]} edge {s.SegmentEdge[i]} ");
			b.Append($"label {D(s.SegmentLabelBreadth[i])} by {D(s.SegmentLabelDepth[i])}");
		}

		b.Append("\njoined:");
		for (var e = 0; e < m; e++)
		{
			if (s.EdgeJoined[e])
			{
				b.Append(' ').Append(e);
			}
		}

		for (var e = 0; e < m; e++)
		{
			if (!s.EdgeSkipped[e])
			{
				b.Append($"\nchain {e}: ").AppendJoin(' ', s.Chain[s.ChainStart[e]..s.ChainStart[e + 1]]);
			}
		}

		for (var r = 0; r < s.RankCount; r++)
		{
			for (var g = 0; g < s.BandCount; g++)
			{
				if (s.BorderTop[r * s.BandCount + g] >= 0)
				{
					b.Append($"\nborder {r} {g}: {s.BorderTop[r * s.BandCount + g]} {s.BorderBottom[r * s.BandCount + g]}");
				}
			}
		}

		return b.ToString();
	}

	private static (string Graph, double Compaction) Case(string row)
	{
		var space = row.IndexOf(' ', StringComparison.Ordinal);
		return (row[..space], double.Parse(row[(space + 1)..], CultureInfo.InvariantCulture));
	}

	private static string D(double value) => value.ToString("R", CultureInfo.InvariantCulture);

	private static (DreadInput Input, string[] Names) Graph(string name, double compaction) => name switch
	{
		"mixed" => (Valid(Mixed(compaction, 0)), ["outer", "inner", "side"]),
		"fan" => (Fan(compaction), ["end"]),
		"steps" => (Steps(compaction), []),
		_ => throw new ArgumentException($"No graph {name}."),
	};

	/// <summary>The mixed graph, with <paramref name="extra"/> edges after its own that have no ends yet.</summary>
	private static DreadInput Mixed(double compaction, int extra)
	{
		int[] declared = [0, 10, 20, 30, 40, 50, -1, 5, 60];
		var input = new DreadInput(9, 11 + extra, 3, 0, 0) { Direction = DreadDirection.LeftToRight, Compaction = compaction };
		for (var v = 0; v < 9; v++)
		{
			input.NodeDeclared[v] = declared[v];
			input.NodeWidth[v] = 60 + 10 * v;
			input.NodeHeight[v] = 30 + 2 * v;
		}

		Edges(input, [(0, 1), (1, 2), (2, 0), (0, 3), (3, 4), (4, 5), (0, 5), (6, 5), (7, 7), (7, 2), (3, 8)]);
		input.EdgeLine[7] = Dotted;
		Label(input, 4, 30, 14);
		Label(input, 6, 40, 15);
		input.GroupParent[1] = 0;
		input.NodeGroup[2] = 2;
		input.NodeGroup[3] = 0;
		input.NodeGroup[4] = 1;
		input.NodeGroup[5] = 1;
		input.NodeGroup[8] = 1;
		return input;
	}

	private static DreadInput Fan(double compaction)
	{
		var input = new DreadInput(5, 9, 1, 0, 0) { Direction = DreadDirection.TopToBottom, Compaction = compaction };
		Sizes(input, 50, 20);
		Edges(input, [(0, 1), (1, 2), (2, 3), (3, 4), (0, 4), (0, 3), (0, 2), (0, 4), (1, 4)]);
		input.EdgeLine[7] = Dotted;
		input.NodeGroup[3] = 0;
		input.NodeGroup[4] = 0;
		input.Validate();
		return input;
	}

	private static DreadInput Steps(double compaction)
	{
		var input = new DreadInput(6, 12, 0, 0, 0) { Direction = DreadDirection.BottomToTop, Compaction = compaction };
		Sizes(input, 40, 20);
		Edges(input, [(0, 1), (1, 2), (2, 3), (3, 4), (4, 5), (0, 2), (0, 4), (0, 3), (1, 5), (1, 4), (0, 5), (0, 5)]);
		Label(input, 6, 24, 12);
		input.EdgeLine[10] = Dotted;
		input.EdgeLine[11] = Thick;
		input.Validate();
		return input;
	}

	/// <summary>A wider and longer graph than the others, so a scratch it used has more room than they need.</summary>
	private static DreadInput Wide()
	{
		var input = new DreadInput(30, 40, 4, 0, 0) { Compaction = 1 };
		Sizes(input, 70, 40);
		for (var e = 0; e < 40; e++)
		{
			input.EdgeSource[e] = e % 30;
			input.EdgeTarget[e] = (e * 7 + 3) % 30;
			input.EdgeLine[e] = e % 3 == 0 ? Dotted : Solid;
			if (input.EdgeSource[e] == input.EdgeTarget[e])
			{
				input.EdgeTarget[e] = (input.EdgeTarget[e] + 1) % 30;
			}
		}

		for (var v = 0; v < 30; v += 3)
		{
			input.NodeGroup[v] = v % 4;
		}

		input.Validate();
		return input;
	}

	private static DreadInput Valid(DreadInput input)
	{
		input.Validate();
		return input;
	}

	private static void Sizes(DreadInput input, double width, double height)
	{
		Array.Fill(input.NodeWidth, width);
		Array.Fill(input.NodeHeight, height);
	}

	private static void Edges(DreadInput input, (int From, int To)[] edges)
	{
		for (var e = 0; e < edges.Length; e++)
		{
			input.EdgeSource[e] = edges[e].From;
			input.EdgeTarget[e] = edges[e].To;
			input.EdgeLine[e] = Solid;
		}
	}

	private static void Label(DreadInput input, int edge, double width, double height)
	{
		var at = edge * DreadInput.LabelSlots + DreadInput.CentreLabel;
		input.LabelShown[at] = true;
		input.LabelWidth[at] = width;
		input.LabelHeight[at] = height;
	}
}
