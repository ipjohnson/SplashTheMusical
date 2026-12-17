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
/// frame keeps its parent's padding and title, and a group with no member is as big as its title. On random graphs a
/// trace may pass a frame whose group holds neither of its ends, which the hand graphs do not.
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
	/// Every frame rule but one holds on random graphs. A trace may still pass a frame whose group holds neither of its
	/// ends, because a band covers each channel between two ranks it spans, so the trace between two groups on either
	/// side of it crosses it, and no order avoids that when three groups on the same ranks are joined in pairs. The
	/// research code's outermost bands do the same, and a later step of ipjohnson/SplashTheMusical#824 takes it on.
	/// </summary>
	[VerifyTest]
	public void RandomGraphsWithGroupsUpToFourDeepPassTheFrameRules() =>
		Gen.Select(Gen.Int[1, 30], Gen.Int[0, 3], Gen.Int[0, 2], Gen.Int).Sample((nodes, direction, compaction, seed) =>
		{
			var input = NestedGraph(nodes, direction, compaction / 2.0, seed);
			var used = new DreadScratch();
			DreadLayout.Run(NestedGraph(31 - nodes, 3 - direction, 1 - compaction / 2.0, seed ^ 1), used, new DreadOptions());

			var result = DreadLayout.Run(input, new DreadScratch(), new DreadOptions());
			var gate = DreadGate.Measure(input, result);
			var whole = DreadLayeredTests.Whole(input, result);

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

	private static readonly string NoFrameFault =
		"nodes outside frames 0, foreign nodes in frames 0, frame overlaps 0, crowded frames 0, traces through frames 0, empty frames off size 0";

	private static readonly string Clean =
		"node overlaps 0, traces through nodes 0, traces on one line 0, slanted segments 0, ends off border 0, label hits 0, " + NoFrameFault;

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
