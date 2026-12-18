using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Tests.Layout.DeathRattleDazzle;

/// <summary>
/// <see cref="DreadInput"/>'s defaults and <see cref="DreadInput.Validate"/>: a graph of two nodes in a group, an edge
/// from the group to a node with all three labels, an outline and a same-rank pair is valid, and each fault of the
/// rows makes it throw with its message.
/// </summary>
public class DreadInputTests
{
	[VerifyTest]
	public void ANewInputHasTheDocumentedDefaults()
	{
		var input = new DreadInput(3, 2, 2, 1, 0);

		input.Direction.Should().Be(DreadDirection.TopToBottom);
		input.NodeGap.Should().Be(40);
		input.RankGap.Should().Be(50);
		input.Pitch.Should().Be(12);
		input.Compaction.Should().Be(0);
		VerifyEquivalent(input.NodeGroup, new[] { -1, -1, -1 });
		VerifyEquivalent(input.NodeDeclared, new[] { 0, 1, 2 });
		VerifyEquivalent(input.NodeOutline, new[] { 0, 0, 0, 0 });
		VerifyEquivalent(input.EdgeSource, new[] { -1, -1 });
		VerifyEquivalent(input.EdgeTarget, new[] { -1, -1 });
		VerifyEquivalent(input.EdgeSourceGroup, new[] { -1, -1 });
		VerifyEquivalent(input.EdgeTargetGroup, new[] { -1, -1 });
		VerifyEquivalent(input.EdgeMinLength, new[] { 1, 1 });
		VerifyEquivalent(input.EdgeSourceMarker, new[] { 0.0, 0.0 });
		VerifyEquivalent(input.EdgeTargetMarker, new[] { 0.0, 0.0 });
		input.LabelShown.Length.Should().Be(6);
		input.LabelWidth.Length.Should().Be(6);
		VerifyEquivalent(input.GroupParent, new[] { -1, -1 });
		VerifyEquivalent(input.GroupDirection, new[] { -1, -1 });
		input.SameRankFirst.Length.Should().Be(1);
		input.Outline.Length.Should().Be(0);
	}

	[VerifyTest]
	[Row(-1, 0, 0, 0, 0)]
	[Row(0, -1, 0, 0, 0)]
	[Row(0, 0, -1, 0, 0)]
	[Row(0, 0, 0, -1, 0)]
	[Row(0, 0, 0, 0, -1)]
	public void ANegativeCountThrows(int nodes, int edges, int groups, int sameRank, int outlinePoints)
	{
		var thrown = Throws<ArgumentException>(() => new DreadInput(nodes, edges, groups, sameRank, outlinePoints));

		thrown.Message.Should().Be("A count of a DeathRattleDazzle graph is negative.");
	}

	[VerifyTest]
	public void AValidGraphPasses()
	{
		var input = Valid();

		input.Validate();

		input.EdgeSourceGroup[0].Should().Be(0);
	}

	public static IEnumerable<string> Faults() =>
	[
		"direction",
		"node gap",
		"pitch",
		"compaction below",
		"compaction above",
		"compaction NaN",
		"node width",
		"node height",
		"node group",
		"outline order",
		"outline of two",
		"outline cover",
		"outline short",
		"outline point",
		"edge with no source",
		"edge with two sources",
		"edge with no target",
		"edge target out of range",
		"least length",
		"source marker",
		"target marker",
		"label size",
		"group parent after",
		"group parent itself",
		"group padding",
		"group direction",
		"same rank",
	];

	[VerifyTest]
	[RowSource(nameof(Faults))]
	public void AFaultThrowsWithItsMessage(string fault)
	{
		var input = Valid();
		var message = Break(input, fault);

		var thrown = Throws<ArgumentException>(input.Validate);

		thrown.Message.Should().Be(message);
	}

	/// <summary>
	/// Two nodes in group 1, which group 0 holds, node 0 an outline of a triangle, an edge from group 0 to node 1 with
	/// all three labels, an edge from node 0 to node 1, and the pair of nodes 0 and 1 on one rank.
	/// </summary>
	private static DreadInput Valid()
	{
		var input = new DreadInput(2, 2, 2, 1, 3)
		{
			Direction = DreadDirection.LeftToRight,
			Compaction = 0.5,
		};
		for (var v = 0; v < 2; v++)
		{
			input.NodeWidth[v] = 40;
			input.NodeHeight[v] = 20;
			input.NodeGroup[v] = 1;
		}

		input.NodeOutline[1] = 3;
		input.NodeOutline[2] = 3;
		double[] triangle = [0, -10, 20, 10, -20, 10];
		triangle.CopyTo(input.Outline, 0);

		input.EdgeSourceGroup[0] = 0;
		input.EdgeTarget[0] = 1;
		input.EdgeSource[1] = 0;
		input.EdgeTarget[1] = 1;
		input.EdgeLine[1] = 2;
		input.EdgeMinLength[1] = 2;
		for (var slot = 0; slot < DreadInput.LabelSlots; slot++)
		{
			input.LabelShown[slot] = true;
			input.LabelWidth[slot] = 30;
			input.LabelHeight[slot] = 14;
		}

		input.GroupParent[1] = 0;
		input.GroupPadding[0] = 8;
		input.GroupTitleWidth[0] = 60;
		input.GroupTitleHeight[0] = 20;
		input.GroupDirection[1] = (int)DreadDirection.TopToBottom;
		input.SameRankFirst[0] = 0;
		input.SameRankSecond[0] = 1;
		return input;
	}

	/// <summary>Makes the fault in the valid graph, and gives the message it throws with.</summary>
	private static string Break(DreadInput input, string fault)
	{
		switch (fault)
		{
			case "direction":
				input.Direction = (DreadDirection)4;
				return "The direction is not a DreadDirection.";
			case "node gap":
				input.NodeGap = -1;
				return "A gap or the pitch is negative or not finite.";
			case "pitch":
				input.Pitch = double.PositiveInfinity;
				return "A gap or the pitch is negative or not finite.";
			case "compaction below":
				input.Compaction = -0.1;
				return "The compaction is outside 0 to 1.";
			case "compaction above":
				input.Compaction = 1.5;
				return "The compaction is outside 0 to 1.";
			case "compaction NaN":
				input.Compaction = double.NaN;
				return "The compaction is outside 0 to 1.";
			case "node width":
				input.NodeWidth[1] = -1;
				return "Node 1 has a size that is negative or not finite.";
			case "node height":
				input.NodeHeight[0] = double.NaN;
				return "Node 0 has a size that is negative or not finite.";
			case "node group":
				input.NodeGroup[0] = 2;
				return "Node 0 is in group 2, which is not a group.";
			case "outline order":
				input.NodeOutline[1] = 4;
				return "Node 0 has an outline outside the outline points.";
			case "outline of two":
				input.NodeOutline[1] = 2;
				return "Node 0 has an outline of 2 points, which is not a polygon.";
			case "outline cover":
				input.NodeOutline[2] = 2;
				return "Node 1 has an outline outside the outline points.";
			case "outline short":
				input.NodeOutline[1] = 0;
				input.NodeOutline[2] = 0;
				return "The node outlines do not cover the outline points from the first to the last.";
			case "outline point":
				input.Outline[3] = double.NaN;
				return "Outline point 1 is not finite.";
			case "edge with no source":
				input.EdgeSourceGroup[0] = -1;
				return "Edge 0 does not leave exactly one node or one group.";
			case "edge with two sources":
				input.EdgeSource[0] = 0;
				return "Edge 0 does not leave exactly one node or one group.";
			case "edge with no target":
				input.EdgeTarget[1] = -1;
				return "Edge 1 does not enter exactly one node or one group.";
			case "edge target out of range":
				input.EdgeTarget[1] = 2;
				return "Edge 1 does not enter exactly one node or one group.";
			case "least length":
				input.EdgeMinLength[1] = -1;
				return "Edge 1 has a negative least length.";
			case "source marker":
				input.EdgeSourceMarker[0] = -1;
				return "Edge 0 has a marker length that is negative or not finite.";
			case "target marker":
				input.EdgeTargetMarker[1] = double.PositiveInfinity;
				return "Edge 1 has a marker length that is negative or not finite.";
			case "label size":
				input.LabelHeight[DreadInput.LabelSlots + DreadInput.TailLabel] = -2;
				return "Edge 1 has a label of slot 2 with a size that is negative or not finite.";
			case "group parent after":
				input.GroupParent[0] = 1;
				return "Group 0 is held by group 1, which is not a group before it.";
			case "group parent itself":
				input.GroupParent[1] = 1;
				return "Group 1 is held by group 1, which is not a group before it.";
			case "group padding":
				input.GroupTitleHeight[1] = double.NegativeInfinity;
				return "Group 1 has a padding or a title size that is negative or not finite.";
			case "group direction":
				input.GroupDirection[0] = 4;
				return "Group 0 has a direction that is not a DreadDirection.";
			case "same rank":
				input.SameRankSecond[0] = 5;
				return "Same-rank pair 0 names a node that is not a node.";
			default:
				throw new ArgumentException($"No fault {fault}.");
		}
	}
}
