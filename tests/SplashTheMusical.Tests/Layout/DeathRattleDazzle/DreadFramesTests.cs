using System.Globalization;
using CsCheck;
using SplashTheMusical.Benchmarks;
using SplashTheMusical.Conformance;
using SplashTheMusical.Layout.DeathRattleDazzle;
using SplashTheMusical.Rendering;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Layout.DeathRattleDazzle;

/// <summary>
/// The frames <see cref="DreadLayout"/> draws for groups at every depth: every group of graphs made by hand and of random
/// graphs with groups up to four deep has a frame that <see cref="DreadGate"/>'s frame rules pass, a frame inside a
/// frame keeps its parent's padding and title, and a group with no member is as big as its title. No trace passes a
/// frame whose group holds neither of its ends, but on a graph that <see cref="DreadFrameOracle"/> finds no order of its
/// ranks for, such as three groups on the same ranks with an edge between each pair.
/// </summary>
public class DreadFramesTests
{
	private const string PicturesVariable = "STM_DREAD_PICTURES";

	public static IEnumerable<(string, int)> Hands()
	{
		foreach (var name in new[] { "nested", "siblings" })
		{
			for (var direction = 0; direction < 4; direction++)
			{
				yield return (name, direction);
			}
		}
	}

	[VerifyTest]
	[RowSource(nameof(Hands))]
	public void EveryGroupOfAHandGraphHasAFrameThatHoldsOnlyItsMembers(string name, int direction)
	{
		var input = Hand(name, (DreadDirection)direction);

		var result = DreadLayout.Run(input, new DreadScratch(), new DreadOptions());

		var gate = DreadGate.Measure(input, result);
		gate.ToString().Should().Be(Clean, $"{name} {(DreadDirection)direction}");
		for (var g = 0; g < input.GroupCount; g++)
		{
			result.GroupFramed[g].Should().BeTrue($"group {g}");
		}
	}

	[VerifyTest]
	[Row(0)]
	[Row(1)]
	[Row(2)]
	[Row(3)]
	public void AFrameInsideAFrameKeepsItsParentsPaddingAndTitle(int direction)
	{
		var input = Hand("nested", (DreadDirection)direction);

		var result = DreadLayout.Run(input, new DreadScratch(), new DreadOptions());

		// Group 1 is inside group 0, whose padding is 8 and whose title is 20 high.
		(result.GroupTop[1] - result.GroupTop[0]).Should().BeGreaterThanOrEqualTo(28 - 0.01);
		(result.GroupLeft[1] - result.GroupLeft[0]).Should().BeGreaterThanOrEqualTo(8 - 0.01);
		(result.GroupLeft[0] + result.GroupWidth[0] - result.GroupLeft[1] - result.GroupWidth[1]).Should().BeGreaterThanOrEqualTo(8 - 0.01);
		(result.GroupTop[0] + result.GroupHeight[0] - result.GroupTop[1] - result.GroupHeight[1]).Should().BeGreaterThanOrEqualTo(8 - 0.01);
	}

	[VerifyTest]
	public void AGroupWithNoMemberIsAsBigAsItsTitle()
	{
		var input = Hand("nested", DreadDirection.TopToBottom);

		var result = DreadLayout.Run(input, new DreadScratch(), new DreadOptions());

		// Group 4 holds nothing and lies in group 0, and group 5 holds nothing and lies in no group.
		result.GroupWidth[4].Should().Be(input.GroupTitleWidth[4]);
		result.GroupHeight[4].Should().Be(input.GroupTitleHeight[4]);
		result.GroupWidth[5].Should().Be(input.GroupTitleWidth[5]);
		result.GroupHeight[5].Should().Be(input.GroupTitleHeight[5]);
	}

	[VerifyTest]
	public void AGraphOfGroupsWithoutNodesFramesEachGroup()
	{
		var input = new DreadInput(0, 0, 4, 0, 0);
		input.GroupParent[1] = 0;
		input.GroupParent[2] = 0;
		input.GroupParent[3] = 2;
		for (var g = 0; g < 4; g++)
		{
			input.GroupPadding[g] = 8;
			input.GroupTitleWidth[g] = 30 + 10 * g;
			input.GroupTitleHeight[g] = 16;
		}

		var result = DreadLayout.Run(input, new DreadScratch(), new DreadOptions());

		DreadGate.Measure(input, result).ToString().Should().Be(Clean);

		// Group 2 holds 3 and is 8 + 60 + 8 wide and 16 + 8 + 16 + 8 high. Group 0 holds 1 and 2 side by side a node gap
		// apart.
		result.GroupWidth[2].Should().Be(76);
		result.GroupHeight[2].Should().Be(48);
		result.GroupWidth[0].Should().Be(8 + 40 + 40 + 76 + 8);
		result.GroupHeight[0].Should().Be(16 + 8 + 48 + 8);
		result.Width.Should().Be(172);
		result.Height.Should().Be(80);
	}

	[VerifyTest]
	public void EachGroupOfAChainOfSeventyIsFramedInsideTheOneBefore()
	{
		var input = new DreadInput(3, 2, 70, 0, 0);
		for (var g = 0; g < 70; g++)
		{
			input.GroupParent[g] = g - 1;
			input.GroupPadding[g] = 4;
			input.GroupTitleWidth[g] = 40;
			input.GroupTitleHeight[g] = 12;
		}

		for (var v = 0; v < 3; v++)
		{
			input.NodeWidth[v] = 60;
			input.NodeHeight[v] = 30;
		}

		input.NodeGroup[0] = 69;
		input.NodeGroup[1] = 30;
		(input.EdgeSource[0], input.EdgeTarget[0]) = (1, 0);
		(input.EdgeSource[1], input.EdgeTarget[1]) = (2, 1);

		var result = DreadLayout.Run(input, new DreadScratch(), new DreadOptions());

		DreadGate.Measure(input, result).ToString().Should().Be(Clean);
	}

	[VerifyTest]
	public void AHostCheckStopsTheWalkOfADeepNesting()
	{
		// Each of 2000 nodes lies 2000 groups deep, so each walk out to its outermost group is long.
		var input = new DreadInput(2000, 0, 2000, 0, 0);
		for (var g = 1; g < input.GroupCount; g++)
		{
			input.GroupParent[g] = g - 1;
		}

		for (var v = 0; v < input.NodeCount; v++)
		{
			input.NodeWidth[v] = 40;
			input.NodeHeight[v] = 20;
			input.NodeGroup[v] = input.GroupCount - 1;
		}

		var calls = 0;
		var check = new DreadCheck(() =>
		{
			calls++;
			if (calls == 3)
			{
				throw new StoppedException();
			}
		});

		Throws<StoppedException>(() => DreadLayout.Run(input, new DreadScratch(), new DreadOptions(), check));

		calls.Should().Be(3);
	}

	[VerifyTest]
	[Row("nested", 0)]
	[Row("siblings", 2)]
	public void ACheckThatDoesNotThrowChangesNoCoordinateOfANestedGraph(string name, int direction)
	{
		var input = Hand(name, (DreadDirection)direction);
		var calls = 0;
		var check = new DreadCheck(() => calls++);

		var checkedHash = DreadFixtureTests.Hash(DreadLayout.Run(input, new DreadScratch(), new DreadOptions(), check));
		var plainHash = DreadFixtureTests.Hash(DreadLayout.Run(input, new DreadScratch(), new DreadOptions()));

		checkedHash.Should().Be(plainHash);
		calls.Should().BeGreaterThan(0);
	}

	[VerifyTest]
	public void MoreGroupsThanTheItemBoundGetTheException()
	{
		var input = new DreadInput(1, 0, 11, 0, 0);

		var thrown = Throws<DreadTooLargeException>(() => DreadLayout.Run(input, new DreadScratch(), new DreadOptions { MostItems = 10 }));

		thrown.What.Should().Be("groups");
		thrown.Count.Should().Be(11);
	}

	/// <summary>
	/// A slide of this graph ran a trace back over itself, and the research code's simplification of the trace kept a
	/// point that did not turn, which the next slide moved into a slanted segment.
	/// </summary>
	[VerifyTest]
	public void ASlideThatRunsATraceBackOverItselfLeavesNoSlantedSegment()
	{
		var input = NestedGraph(29, 0, 0, 11908);

		var gate = DreadGate.Measure(input, DreadLayout.Run(input, new DreadScratch(), new DreadOptions()));

		gate.SlantedSegments.Should().Be(0, $"{gate}");
	}

	/// <summary>
	/// Every frame rule holds on random graphs. A trace passes a frame whose group holds neither of its ends only on a
	/// graph whose ranks have no order that keeps every trace out of such frames, which
	/// <see cref="DreadFrameOracle"/> finds by trying them all.
	/// </summary>
	[VerifyTest]
	public void RandomGraphsWithGroupsUpToFourDeepPassTheFrameRules() =>
		Gen.Select(Gen.Int[1, 30], Gen.Int[0, 3], Gen.Int[0, 2], Gen.Int).Sample((nodes, direction, compaction, seed) =>
		{
			var input = NestedGraph(nodes, direction, compaction / 2.0, seed);
			var used = new DreadScratch();
			DreadLayout.Run(NestedGraph(31 - nodes, 3 - direction, 1 - compaction / 2.0, seed ^ 1), used, new DreadOptions());

			var scratch = new DreadScratch();
			var result = DreadLayout.Run(input, scratch, new DreadOptions());
			var gate = DreadGate.Measure(input, result);
			var whole = DreadLayeredTests.Whole(input, result);
			if (gate.TracesThroughFrames > 0)
			{
				DreadFrameOracle.Avoidable(scratch).Should().Be(false, $"{gate}");
			}

			gate.NodesOutsideFrames.Should().Be(0, $"{gate}");
			gate.ForeignNodesInFrames.Should().Be(0, $"{gate}");
			gate.FrameOverlaps.Should().Be(0, $"{gate}");
			gate.CrowdedFrames.Should().Be(0, $"{gate}");
			gate.EmptyFramesOffSize.Should().Be(0, $"{gate}");
			gate.NodeOverlaps.Should().Be(0, $"{gate}");
			gate.TracesThroughNodes.Should().Be(0, $"{gate}");
			gate.SlantedSegments.Should().Be(0, $"{gate}");
			LineAssert.Equal(DreadLayeredTests.Whole(input, DreadLayout.Run(input, used, new DreadOptions())).Split('\n'), whole.Split('\n'));
		});

	/// <summary>
	/// The exception to the rule that a trace enters a frame only when the frame's group holds one of its ends. Three
	/// groups lie on the same two ranks with an edge between each pair, so whichever group lies in the middle, the edge
	/// between the other two passes its frame, and no order of the ranks avoids it.
	/// </summary>
	[VerifyTest]
	[Row(0)]
	[Row(1)]
	[Row(2)]
	[Row(3)]
	public void ThreeGroupsOnTheSameRanksJoinedInPairsPutOneTraceThroughAFrame(int direction)
	{
		var input = Triangle((DreadDirection)direction);
		var scratch = new DreadScratch();

		var gate = DreadGate.Measure(input, DreadLayout.Run(input, scratch, new DreadOptions()));

		gate.EdgesThroughFrames.Should().Be(1, $"{gate}");
		DreadFrameOracle.Avoidable(scratch).Should().Be(false);
		scratch.SidesCut.Should().BeTrue();
		gate.ToString().Should().Be(Clean.Replace("traces through frames 0", $"traces through frames {gate.TracesThroughFrames}", StringComparison.Ordinal));
	}

	/// <summary>
	/// Three groups on two ranks whose keys put the third between the two that an edge joins: the research code's order
	/// passes the third's frame, and the group order puts the joined groups side by side.
	/// </summary>
	[VerifyTest]
	[Row(0)]
	[Row(2)]
	public void TheGroupOrderPutsTwoJoinedGroupsSideBySide(int direction)
	{
		var input = Keyed((DreadDirection)direction);

		var research = DreadGate.Measure(input, DreadLayout.Run(input, new DreadScratch(), new DreadOptions { ClearFrames = false }));
		var scratch = new DreadScratch();
		var gate = DreadGate.Measure(input, DreadLayout.Run(input, scratch, new DreadOptions()));

		research.TracesThroughFrames.Should().BeGreaterThan(0);
		gate.ToString().Should().Be(Clean);
		scratch.ClearFrames.Should().BeTrue();
		scratch.SideOrders.Should().Be(0);
	}

	/// <summary>
	/// Random graphs of the seeds named, whose research drawing passes a foreign frame, each by the way the engine
	/// clears it: the sides alone, the sides after a second order of the groups, an edge that parts from a shared dummy
	/// in a foreign group, and the cuts for a graph no order clears, which pass fewer frames than the research code.
	/// </summary>
	[VerifyTest]
	[Row(1645, "clauses")]
	[Row(1360, "orders")]
	[Row(1046, "parting")]
	[Row(514, "cut")]
	public void EachWayOfClearingFramesTakesItsGraph(int seed, string way)
	{
		var input = Seeded(seed);

		var research = DreadGate.Measure(input, DreadLayout.Run(input, new DreadScratch(), new DreadOptions { ClearFrames = false }));
		var scratch = new DreadScratch();
		var gate = DreadGate.Measure(input, DreadLayout.Run(input, scratch, new DreadOptions()));

		research.TracesThroughFrames.Should().BeGreaterThan(0);
		scratch.ClearFrames.Should().BeTrue();
		scratch.SidesCut.Should().Be(way == "cut");
		(scratch.SideOrders > 0).Should().Be(way == "orders" || way == "cut");
		(scratch.Unfit > 0).Should().Be(way == "parting");
		if (way == "cut")
		{
			DreadFrameOracle.Avoidable(scratch).Should().Be(false);
			gate.TracesThroughFrames.Should().BeLessThan(research.TracesThroughFrames);
		}
		else
		{
			gate.TracesThroughFrames.Should().Be(0, $"{gate}");
		}
	}

	/// <summary>A graph whose research drawing passes no foreign frame keeps that drawing, and its stages run once.</summary>
	[VerifyTest]
	[Row("nested", 0)]
	[Row("siblings", 2)]
	public void AGraphWhoseResearchDrawingPassesNoFrameKeepsIt(string name, int direction)
	{
		var input = Hand(name, (DreadDirection)direction);
		var scratch = new DreadScratch();

		var cleared = DreadFixtureTests.Hash(DreadLayout.Run(input, scratch, new DreadOptions()));
		var research = DreadFixtureTests.Hash(DreadLayout.Run(input, new DreadScratch(), new DreadOptions { ClearFrames = false }));

		cleared.Should().Be(research);
		scratch.ClearFrames.Should().BeFalse();
	}

	/// <summary>
	/// When the sides' work runs out, each item keeps the side of its key and the cuts do not run, and the layout still
	/// ends with a drawing that every other rule passes.
	/// </summary>
	[VerifyTest]
	public void SidesWhoseWorkRunsOutKeepTheSidesOfTheirKeys()
	{
		var input = Seeded(1645);
		var scratch = new DreadScratch();

		var gate = DreadGate.Measure(input, DreadLayout.Run(input, scratch, new DreadOptions { SideWorkLimit = 0 }));

		scratch.ClearFrames.Should().BeTrue();
		scratch.SidesCut.Should().BeTrue();
		Array.IndexOf(scratch.SidesMoved, true, 0, scratch.BandCount + 1).Should().Be(-1);
		gate.ToString().Should().Be(Clean.Replace("traces through frames 0", $"traces through frames {gate.TracesThroughFrames}", StringComparison.Ordinal));
	}

	/// <summary>
	/// Eight groups on two ranks, the first joined to each of the others, which no order clears, have more orders than
	/// the engine tries, so it tries none and places the sides by the cuts, and the group order moves one group at a time.
	/// </summary>
	[VerifyTest]
	public void GroupsWithTooManyOrdersGoToTheCuts()
	{
		var input = new DreadInput(16, 15, 8, 0, 0);
		for (var g = 0; g < 8; g++)
		{
			input.GroupPadding[g] = 8;
			input.GroupTitleWidth[g] = 40;
			input.GroupTitleHeight[g] = 16;
			input.NodeGroup[2 * g] = g;
			input.NodeGroup[2 * g + 1] = g;
			(input.EdgeSource[g], input.EdgeTarget[g]) = (2 * g, 2 * g + 1);
		}

		for (var v = 0; v < 16; v++)
		{
			input.NodeWidth[v] = 50;
			input.NodeHeight[v] = 30;
		}

		for (var g = 1; g < 8; g++)
		{
			(input.EdgeSource[7 + g], input.EdgeTarget[7 + g]) = (0, 2 * g + 1);
		}

		var scratch = new DreadScratch();
		var gate = DreadGate.Measure(input, DreadLayout.Run(input, scratch, new DreadOptions()));

		scratch.SideOrders.Should().Be(0);
		scratch.SidesCut.Should().BeTrue();
		DreadFrameOracle.Avoidable(scratch).Should().Be(false);
		gate.ToString().Should().Be(Clean.Replace("traces through frames 0", $"traces through frames {gate.TracesThroughFrames}", StringComparison.Ordinal));
	}

	[VerifyTest]
	public void ANegativeSideWorkLimitIsRefused()
	{
		var input = Hand("nested", DreadDirection.TopToBottom);

		Throws<ArgumentException>(() => DreadLayout.Run(input, new DreadScratch(), new DreadOptions { SideWorkLimit = -1 }));
	}

	/// <summary>
	/// Writes the two graphs made by hand, top to bottom and left to right, as SVG to .artifacts/death-rattle-dazzle
	/// when <c>STM_DREAD_PICTURES=1</c>, and checks the pictures through <see cref="SvgDocuments"/> either way.
	/// </summary>
	[VerifyTest]
	[Row("nested", 0)]
	[Row("siblings", 2)]
	public void APictureOfAHandGraphIsAnSvg(string name, int direction)
	{
		var input = Hand(name, (DreadDirection)direction);
		var result = DreadLayout.Run(input, new DreadScratch(), new DreadOptions());

		var svg = Picture(input, result);

		svg.Should().StartWith("<svg");
		if (Environment.GetEnvironmentVariable(PicturesVariable) is { Length: > 0 })
		{
			var folder = Path.Combine(Repository.Root(), ".artifacts", "death-rattle-dazzle");
			Directory.CreateDirectory(folder);
			File.WriteAllText(Path.Combine(folder, $"{name}-{(DreadDirection)direction}.svg"), svg);
		}
	}

	/// <summary>
	/// No trace of a grouped flowchart of the coordinates fixture passes the frame of a group that holds neither of its
	/// ends, at compaction 0, 0.5 and 1, but on a graph whose ranks <see cref="DreadFrameOracle"/> finds no order for.
	/// </summary>
	[VerifyTest]
	public void NoTraceOfAGroupedFixtureFlowchartPassesAForeignFrame()
	{
		var specs = DreadFixtureTests.Graphs(File.ReadAllText(Path.Combine(Repository.Root(), "tests", "SplashTheMusical.Tests", "Fixtures", "DeathRattleDazzle", "graphs.txt")));
		var problems = new List<string>();
		var grouped = 0;
		foreach (var spec in specs)
		{
			var input = DreadOrderTests.Parse(spec).Input;
			if (input.GroupCount == 0)
			{
				continue;
			}

			grouped++;
			foreach (var compaction in new[] { 0, 0.5, 1 })
			{
				input.Compaction = compaction;
				var scratch = new DreadScratch();
				var gate = DreadGate.Measure(input, DreadLayout.Run(input, scratch, new DreadOptions()));
				if (gate.TracesThroughFrames > 0 && DreadFrameOracle.Avoidable(scratch) != false)
				{
					problems.Add($"{spec[6..spec.IndexOf(" |", StringComparison.Ordinal)]} at compaction {compaction}: {gate}");
				}
			}
		}

		grouped.Should().BeGreaterThan(0);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	/// <summary>
	/// Writes a flowchart of the corpus as the research code's order draws it and as the engine draws it with frames kept
	/// clear, as SVG to .artifacts/death-rattle-dazzle when <c>STM_DREAD_PICTURES=1</c>, and checks that the research
	/// drawing passes a foreign frame and the engine's does not.
	/// </summary>
	[VerifyTest]
	[Row("docs-flowchart-099")]
	[Row("gh-yahorbarkouski-semantic-mermaid-1")]
	public void APictureOfAFlowchartBeforeAndAfterIsAnSvg(string name)
	{
		var specs = DreadFixtureTests.Graphs(File.ReadAllText(Path.Combine(Repository.Root(), "tests", "SplashTheMusical.Tests", "Fixtures", "DeathRattleDazzle", "graphs.txt")));
		var input = DreadOrderTests.Parse(specs.Find(spec => spec.StartsWith($"graph {name} |", StringComparison.Ordinal)) ?? throw new ArgumentException(name)).Input;
		var before = DreadLayout.Run(input, new DreadScratch(), new DreadOptions { ClearFrames = false });
		var beforeSvg = Picture(input, before);
		var beforeGate = DreadGate.Measure(input, before);
		var after = DreadLayout.Run(input, new DreadScratch(), new DreadOptions());
		var afterSvg = Picture(input, after);

		beforeGate.TracesThroughFrames.Should().BeGreaterThan(0);
		DreadGate.Measure(input, after).ToString().Should().Be(Clean);
		if (Environment.GetEnvironmentVariable(PicturesVariable) is { Length: > 0 })
		{
			var folder = Path.Combine(Repository.Root(), ".artifacts", "death-rattle-dazzle");
			Directory.CreateDirectory(folder);
			File.WriteAllText(Path.Combine(folder, $"{name}-before.svg"), beforeSvg);
			File.WriteAllText(Path.Combine(folder, $"{name}-after.svg"), afterSvg);
		}
	}

	private static readonly string NoFrameFault =
		"nodes outside frames 0, foreign nodes in frames 0, frame overlaps 0, crowded frames 0, traces through frames 0, empty frames off size 0";

	private static readonly string Clean =
		"node overlaps 0, traces through nodes 0, traces on one line 0, slanted segments 0, ends off border 0, label hits 0, labels on markers 0, " + NoFrameFault;

	/// <summary>
	/// A graph made by hand. <c>nested</c> has groups three deep inside group 0, a group beside group 0, a group with no
	/// member in group 0 and one in no group, and a loose node. <c>siblings</c> has three groups side by side inside
	/// one, two of which hold a group each, and edges between them.
	/// </summary>
	internal static DreadInput Hand(string name, DreadDirection direction)
	{
		// Each group is its parent, padding, title width and title height. Each node its width, height and group.
		(int Parent, double Padding, double TitleWidth, double TitleHeight)[] groups;
		(double Width, double Height, int Group)[] nodes;
		(int From, int To, double LabelWidth)[] edges;
		if (name == "nested")
		{
			groups = [(-1, 8, 70, 20), (0, 8, 50, 18), (1, 6, 40, 16), (-1, 8, 60, 20), (0, 8, 45, 16), (-1, 8, 55, 18)];
			nodes = [(80, 36, -1), (90, 40, 0), (70, 36, 1), (60, 30, 2), (60, 30, 2), (80, 36, 3), (70, 36, 3), (90, 40, 0)];
			edges = [(0, 1, 0), (1, 2, 30), (2, 3, 0), (3, 4, 0), (0, 5, 0), (5, 6, 40), (4, 6, 0), (1, 7, 0), (4, 7, 0)];
		}
		else
		{
			groups = [(-1, 10, 80, 20), (0, 8, 50, 18), (0, 8, 50, 18), (0, 8, 50, 18), (1, 6, 40, 16), (3, 6, 40, 16)];
			nodes = [(80, 36, -1), (70, 36, 1), (70, 36, 4), (70, 36, 2), (70, 36, 2), (70, 36, 5), (70, 36, 3), (80, 36, -1)];
			edges = [(0, 1, 0), (1, 2, 0), (2, 3, 0), (3, 4, 30), (4, 5, 0), (5, 6, 0), (1, 6, 0), (6, 7, 0), (0, 3, 0)];
		}

		var input = new DreadInput(nodes.Length, edges.Length, groups.Length, 0, 0) { Direction = direction };
		for (var g = 0; g < groups.Length; g++)
		{
			(input.GroupParent[g], input.GroupPadding[g], input.GroupTitleWidth[g], input.GroupTitleHeight[g]) = groups[g];
		}

		for (var v = 0; v < nodes.Length; v++)
		{
			(input.NodeWidth[v], input.NodeHeight[v], input.NodeGroup[v]) = nodes[v];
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
				input.LabelHeight[label] = 14;
			}
		}

		input.Validate();
		return input;
	}

	/// <summary>The random graph of <see cref="NestedGraph"/> whose size, direction and compaction come from <paramref name="seed"/> too.</summary>
	internal static DreadInput Seeded(int seed)
	{
		var random = new Random(seed);
		var count = 1 + random.Next(30);
		var direction = random.Next(4);
		return NestedGraph(count, direction, random.Next(3) / 2.0, seed);
	}

	/// <summary>
	/// Three groups of two nodes on two ranks, each node of the first rank joined to the node of its group below, and an
	/// edge from the first group to each other and from the second to the third.
	/// </summary>
	internal static DreadInput Triangle(DreadDirection direction)
	{
		var input = new DreadInput(6, 6, 3, 0, 0) { Direction = direction };
		for (var g = 0; g < 3; g++)
		{
			input.GroupPadding[g] = 8;
			input.GroupTitleWidth[g] = 50;
			input.GroupTitleHeight[g] = 16;
			input.NodeGroup[2 * g] = g;
			input.NodeGroup[2 * g + 1] = g;
			input.EdgeSource[g] = 2 * g;
			input.EdgeTarget[g] = 2 * g + 1;
		}

		for (var v = 0; v < 6; v++)
		{
			input.NodeWidth[v] = 60;
			input.NodeHeight[v] = 30;
		}

		(input.EdgeSource[3], input.EdgeTarget[3]) = (0, 3);
		(input.EdgeSource[4], input.EdgeTarget[4]) = (2, 5);
		(input.EdgeSource[5], input.EdgeTarget[5]) = (0, 5);
		input.Validate();
		return input;
	}

	/// <summary>
	/// Three groups of two nodes on two ranks, declared so the order of their keys is the third, the second and the
	/// first, with an edge from the first group to the third.
	/// </summary>
	internal static DreadInput Keyed(DreadDirection direction)
	{
		var input = new DreadInput(6, 4, 3, 0, 0) { Direction = direction };
		int[] declared = [50, 60, 20, 25, 0, 5];
		for (var g = 0; g < 3; g++)
		{
			input.GroupPadding[g] = 8;
			input.GroupTitleWidth[g] = 50;
			input.GroupTitleHeight[g] = 16;
			input.NodeGroup[2 * g] = g;
			input.NodeGroup[2 * g + 1] = g;
			input.EdgeSource[g] = 2 * g;
			input.EdgeTarget[g] = 2 * g + 1;
		}

		for (var v = 0; v < 6; v++)
		{
			input.NodeWidth[v] = 60;
			input.NodeHeight[v] = 30;
			input.NodeDeclared[v] = declared[v];
		}

		(input.EdgeSource[3], input.EdgeTarget[3]) = (0, 5);
		input.Validate();
		return input;
	}

	/// <summary>
	/// A random graph of <paramref name="count"/> nodes, as <see cref="DreadLayeredTests.RandomGraph"/> makes one, with up
	/// to six groups nested up to four deep, each with a padding and a title, some of which hold no node.
	/// </summary>
	internal static DreadInput NestedGraph(int count, int direction, double compaction, int seed)
	{
		var plain = DreadLayeredTests.RandomGraph(count, direction, compaction, seed);
		var random = new Random(seed ^ 0x5eed);
		var groups = random.Next(7);
		var input = new DreadInput(count, plain.EdgeCount, groups, 0, 0) { Direction = plain.Direction, Compaction = compaction };
		var depth = new int[groups];
		for (var g = 0; g < groups; g++)
		{
			var parent = g > 0 && random.Next(3) != 0 ? random.Next(g) : -1;
			parent = parent >= 0 && depth[parent] < 4 ? parent : -1;
			input.GroupParent[g] = parent;
			depth[g] = parent >= 0 ? depth[parent] + 1 : 1;
			input.GroupPadding[g] = 4 * random.Next(5);
			input.GroupTitleWidth[g] = 20 + random.Next(100);
			input.GroupTitleHeight[g] = random.Next(2) == 0 ? 0 : 14 + random.Next(10);
		}

		for (var v = 0; v < count; v++)
		{
			input.NodeWidth[v] = plain.NodeWidth[v];
			input.NodeHeight[v] = plain.NodeHeight[v];
			input.NodeDeclared[v] = plain.NodeDeclared[v];
			input.NodeGroup[v] = groups > 0 && random.Next(4) != 0 ? random.Next(groups) : -1;
		}

		for (var e = 0; e < plain.EdgeCount; e++)
		{
			input.EdgeSource[e] = plain.EdgeSource[e];
			input.EdgeTarget[e] = plain.EdgeTarget[e];
			input.EdgeLine[e] = plain.EdgeLine[e];
			for (var slot = 0; slot < DreadInput.LabelSlots; slot++)
			{
				var label = e * DreadInput.LabelSlots + slot;
				input.LabelShown[label] = plain.LabelShown[label];
				input.LabelWidth[label] = plain.LabelWidth[label];
				input.LabelHeight[label] = plain.LabelHeight[label];
			}
		}

		input.Validate();
		return input;
	}

	/// <summary>The drawing as an SVG: each frame with its group's number at its top, each node, each route and each label.</summary>
	internal static string Picture(DreadInput input, DreadResult result)
	{
		var margin = 40.0;
		var left = -margin;
		var top = -margin;
		for (var g = 0; g < result.GroupCount; g++)
		{
			left = Math.Min(left, result.GroupLeft[g] - margin);
			top = Math.Min(top, result.GroupTop[g] - margin);
		}

		return SvgDocuments.Write(writer =>
		{
			writer.StartElement("svg");
			writer.WriteAttribute("viewBox", $"{left} {top} {result.Width + margin - left} {result.Height + margin - top}");
			writer.WriteAttribute("font-family", "sans-serif");
			writer.WriteAttribute("font-size", "11");
			for (var g = 0; g < result.GroupCount; g++)
			{
				Rect(writer, result.GroupLeft[g], result.GroupTop[g], result.GroupWidth[g], result.GroupHeight[g], "#f4f6fb", "#6b7a99");
				Rect(writer, result.GroupLeft[g] + input.GroupPadding[g], result.GroupTop[g], Math.Min(input.GroupTitleWidth[g], result.GroupWidth[g]), input.GroupTitleHeight[g], "#dfe5f2", "none");
				Text(writer, result.GroupLeft[g] + input.GroupPadding[g] + 2, result.GroupTop[g] + 12, $"group {g}");
			}

			for (var e = 0; e < result.EdgeCount; e++)
			{
				if (result.RouteLength[e] < 2)
				{
					continue;
				}

				var d = new System.Text.StringBuilder();
				for (var i = 0; i < result.RouteLength[e]; i++)
				{
					d.Append(CultureInfo.InvariantCulture, $"{(i == 0 ? 'M' : 'L')}{result.PointX(e, i)} {result.PointY(e, i)} ");
				}

				writer.StartElement("path");
				writer.WriteAttribute("d", d.ToString().TrimEnd());
				writer.WriteAttribute("fill", "none");
				writer.WriteAttribute("stroke", "#333333");
				writer.EndElement();
			}

			for (var label = 0; label < result.EdgeCount * DreadInput.LabelSlots; label++)
			{
				if (result.LabelPlaced[label] && input.LabelShown[label])
				{
					Rect(writer, result.LabelX[label] - input.LabelWidth[label] / 2, result.LabelY[label] - input.LabelHeight[label] / 2, input.LabelWidth[label], input.LabelHeight[label], "#fff7d6", "#c9a227");
				}
			}

			for (var v = 0; v < result.NodeCount; v++)
			{
				Rect(writer, result.NodeX[v] - result.NodeWidth[v] / 2, result.NodeY[v] - result.NodeHeight[v] / 2, result.NodeWidth[v], result.NodeHeight[v], "#ffffff", "#2f4b7c");
				Text(writer, result.NodeX[v] - 12, result.NodeY[v] + 4, $"n{v}");
			}

			writer.EndElement();
		});
	}

	private static void Rect(SvgWriter writer, double x, double y, double width, double height, string fill, string stroke)
	{
		writer.StartElement("rect");
		writer.WriteAttribute("x", x);
		writer.WriteAttribute("y", y);
		writer.WriteAttribute("width", width);
		writer.WriteAttribute("height", height);
		writer.WriteAttribute("fill", fill);
		writer.WriteAttribute("stroke", stroke);
		writer.EndElement();
	}

	/// <summary>The exception a host's check throws to stop a layout.</summary>
	private sealed class StoppedException : Exception
	{
	}

	private static void Text(SvgWriter writer, double x, double y, string text)
	{
		writer.StartElement("text");
		writer.WriteAttribute("x", x);
		writer.WriteAttribute("y", y);
		writer.WriteText(text);
		writer.EndElement();
	}
}
