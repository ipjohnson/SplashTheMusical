using System.Text;
using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Tests.Transpile.DeathRattleDazzle;

/// <summary>
/// Runs <see cref="DreadLayout.Run"/> on a few small graphs and gives every number of each result as lines of text, so
/// that InauguralSwim's TypeScript, Dart and Java of src/SplashTheMusical.Layout/DeathRattleDazzle can be held to
/// .NET's lines. It calls only the engine and keeps to InauguralSwim's subset, which refuses a double's text, so
/// <see cref="Number"/> writes each double itself.
/// </summary>
/// <remarks>
/// The graphs take both paths of the engine: a forest of an outward and an inward tree for the tree path, and for the
/// layered path a graph with a cycle, a group in a group, a labelled edge, a self loop, an edge that ends on a group
/// and a node of five outgoing edges, at compaction 0, 0.5 and 1 in each of the four directions, and a graph of every
/// kind of edge the research code has no case of, top to bottom and left to right. One scratch serves
/// every layout, as a host's does. Two sizes are not multiples of a power of 2, so some numbers are written as bits.
/// </remarks>
internal static class DreadProbe
{
	public static List<string> Lines()
	{
		var lines = new List<string>();
		var scratch = new DreadScratch();
		var options = new DreadOptions();
		Add(lines, "tree-tb", DreadLayout.Run(Forest(DreadDirection.TopToBottom), scratch, options));
		Add(lines, "tree-rl", DreadLayout.Run(Forest(DreadDirection.RightToLeft), scratch, options));
		Add(lines, "layered-tb-0", DreadLayout.Run(Layered(DreadDirection.TopToBottom, 0), scratch, options));
		Add(lines, "layered-tb-1", DreadLayout.Run(Layered(DreadDirection.TopToBottom, 1), scratch, options));
		Add(lines, "layered-lr-0", DreadLayout.Run(Layered(DreadDirection.LeftToRight, 0), scratch, options));
		Add(lines, "layered-lr-1", DreadLayout.Run(Layered(DreadDirection.LeftToRight, 1), scratch, options));
		Add(lines, "layered-bt-0.5", DreadLayout.Run(Layered(DreadDirection.BottomToTop, 0.5), scratch, options));
		Add(lines, "layered-rl-1", DreadLayout.Run(Layered(DreadDirection.RightToLeft, 1), scratch, options));
		Add(lines, "whole-tb", DreadLayout.Run(Whole(DreadDirection.TopToBottom), scratch, options));
		Add(lines, "whole-lr", DreadLayout.Run(Whole(DreadDirection.LeftToRight), scratch, options));
		return lines;
	}

	/// <summary>
	/// A root of three children, one of which has a child, beside a node that three nodes point to, with a label on an
	/// edge of each tree.
	/// </summary>
	private static DreadInput Forest(DreadDirection direction)
	{
		var input = new DreadInput(8, 6, 0, 0, 0);
		input.Direction = direction;
		Node(input, 0, 120, 40);
		Node(input, 1, 60, 30);
		Node(input, 2, 80, 30);
		Node(input, 3, 60, 30);
		Node(input, 4, 50, 44);
		Node(input, 5, 90, 36);
		Node(input, 6, 70, 30);
		Node(input, 7, 70, 30);
		Edge(input, 0, 0, 1);
		Edge(input, 1, 0, 2);
		Edge(input, 2, 0, 3);
		Edge(input, 3, 2, 4);
		Edge(input, 4, 6, 5);
		Edge(input, 5, 7, 5);
		Label(input, 1, 40, 20);
		Label(input, 4, 33.3, 17);
		input.NodeDeclared[5] = -1;
		return input;
	}

	/// <summary>
	/// Nodes 1, 2 and 3 close a cycle, 2 and 3 are in the outer group and 4 in the inner one, the edge from 1 to 2 has a
	/// label, 5 loops to itself, 6 points at the outer group, and 0 leaves five edges, two of which pass the same ranks
	/// and so share a line as compaction rises.
	/// </summary>
	private static DreadInput Layered(DreadDirection direction, double compaction)
	{
		var input = new DreadInput(7, 11, 2, 0, 0);
		input.Direction = direction;
		input.Compaction = compaction;
		Node(input, 0, 100, 40);
		Node(input, 1, 60, 30);
		Node(input, 2, 80, 30);
		Node(input, 3, 60, 36);
		Node(input, 4, 50, 30);
		Node(input, 5, 70.3, 30);
		Node(input, 6, 64, 30);
		input.GroupParent[1] = 0;
		input.GroupPadding[0] = 8;
		input.GroupPadding[1] = 6;
		input.GroupTitleWidth[0] = 48;
		input.GroupTitleHeight[0] = 18;
		input.NodeGroup[2] = 0;
		input.NodeGroup[3] = 0;
		input.NodeGroup[4] = 1;
		Edge(input, 0, 0, 1);
		Edge(input, 1, 1, 2);
		Edge(input, 2, 2, 3);
		Edge(input, 3, 3, 1);
		Edge(input, 4, 3, 4);
		Edge(input, 5, 0, 5);
		Edge(input, 6, 0, 6);
		Edge(input, 7, 0, 4);
		Edge(input, 8, 5, 5);
		input.EdgeSource[9] = 6;
		input.EdgeTargetGroup[9] = 0;
		Edge(input, 10, 0, 3);
		Label(input, 1, 40, 16);
		input.EdgeLine[6] = 1;
		return input;
	}

	/// <summary>
	/// Every kind of edge the research code has no case of: node 1 loops to itself with a label, nodes 3 and 0 share a
	/// rank with an edge between them, two edges join 0 and 2 one each way, one edge is invisible, one has a least length
	/// of 3, one has labels at its head and tail, and edges end on group 0, which holds 2 and 4, on group 1 inside it, on
	/// group 2, which holds nothing, and loop on group 0's frame.
	/// </summary>
	private static DreadInput Whole(DreadDirection direction)
	{
		var input = new DreadInput(6, 14, 3, 1, 0);
		input.Direction = direction;
		Node(input, 0, 90, 36);
		Node(input, 1, 70, 30);
		Node(input, 2, 80, 30);
		Node(input, 3, 60, 30);
		Node(input, 4, 64.3, 36);
		Node(input, 5, 72, 30);
		input.GroupParent[1] = 0;
		input.GroupPadding[0] = 8;
		input.GroupPadding[1] = 6;
		input.GroupPadding[2] = 6;
		input.GroupTitleWidth[0] = 40;
		input.GroupTitleHeight[0] = 16;
		input.GroupTitleWidth[2] = 36;
		input.GroupTitleHeight[2] = 14;
		input.NodeGroup[2] = 0;
		input.NodeGroup[4] = 1;
		Edge(input, 0, 0, 1);
		Edge(input, 1, 1, 1);
		Edge(input, 2, 0, 2);
		Edge(input, 3, 2, 0);
		Edge(input, 4, 3, 0);
		Edge(input, 5, 1, 5);
		Edge(input, 6, 0, 5);
		Edge(input, 7, 2, 4);
		input.EdgeSource[8] = 5;
		input.EdgeTargetGroup[8] = 0;
		input.EdgeSourceGroup[9] = 1;
		input.EdgeTarget[9] = 5;
		input.EdgeSourceGroup[10] = 0;
		input.EdgeTargetGroup[10] = 2;
		input.EdgeSource[11] = 4;
		input.EdgeTargetGroup[11] = 0;
		input.EdgeSourceGroup[12] = 0;
		input.EdgeTargetGroup[12] = 0;
		Edge(input, 13, 3, 4);
		input.EdgeInvisible[5] = true;
		input.EdgeMinLength[6] = 3;
		input.SameRankFirst[0] = 3;
		input.SameRankSecond[0] = 0;
		Label(input, 1, 30, 14);
		Label(input, 7, 26.6, 14);
		var head = 7 * DreadInput.LabelSlots + DreadInput.HeadLabel;
		input.LabelShown[head] = true;
		input.LabelWidth[head] = 18;
		input.LabelHeight[head] = 12;
		var tail = 7 * DreadInput.LabelSlots + DreadInput.TailLabel;
		input.LabelShown[tail] = true;
		input.LabelWidth[tail] = 22;
		input.LabelHeight[tail] = 12;
		return input;
	}

	private static void Node(DreadInput input, int v, double width, double height)
	{
		input.NodeWidth[v] = width;
		input.NodeHeight[v] = height;
	}

	private static void Edge(DreadInput input, int e, int source, int target)
	{
		input.EdgeSource[e] = source;
		input.EdgeTarget[e] = target;
	}

	private static void Label(DreadInput input, int e, double width, double height)
	{
		var label = e * DreadInput.LabelSlots + DreadInput.CentreLabel;
		input.LabelShown[label] = true;
		input.LabelWidth[label] = width;
		input.LabelHeight[label] = height;
	}

	/// <summary>Adds a line for the drawing's size, each node, each edge's route and labels, and each group.</summary>
	private static void Add(List<string> lines, string name, DreadResult result)
	{
		var text = Start(name, "size");
		Number(text, result.Width);
		text.Append(' ');
		Number(text, result.Height);
		lines.Add(text.ToString());

		for (var v = 0; v < result.NodeCount; v++)
		{
			text = Start(name, "node");
			text.Append(v);
			text.Append(' ');
			Number(text, result.NodeX[v]);
			text.Append(' ');
			Number(text, result.NodeY[v]);
			text.Append(' ');
			Number(text, result.NodeWidth[v]);
			text.Append(' ');
			Number(text, result.NodeHeight[v]);
			lines.Add(text.ToString());
		}

		for (var e = 0; e < result.EdgeCount; e++)
		{
			text = Start(name, "edge");
			text.Append(e);
			text.Append(" owner ");
			text.Append(result.RouteOwner[e]);
			for (var i = 0; i < result.RouteLength[e]; i++)
			{
				text.Append(' ');
				Number(text, result.PointX(e, i));
				text.Append(',');
				Number(text, result.PointY(e, i));
			}

			lines.Add(text.ToString());

			for (var slot = 0; slot < DreadInput.LabelSlots; slot++)
			{
				var label = e * DreadInput.LabelSlots + slot;
				if (result.LabelPlaced[label])
				{
					text = Start(name, "label");
					text.Append(e);
					text.Append(' ');
					text.Append(slot);
					text.Append(' ');
					Number(text, result.LabelX[label]);
					text.Append(' ');
					Number(text, result.LabelY[label]);
					lines.Add(text.ToString());
				}
			}
		}

		for (var g = 0; g < result.GroupCount; g++)
		{
			text = Start(name, "group");
			text.Append(g);
			if (result.GroupFramed[g])
			{
				text.Append(' ');
				Number(text, result.GroupLeft[g]);
				text.Append(' ');
				Number(text, result.GroupTop[g]);
				text.Append(' ');
				Number(text, result.GroupWidth[g]);
				text.Append(' ');
				Number(text, result.GroupHeight[g]);
			}
			else
			{
				text.Append(" unframed");
			}

			lines.Add(text.ToString());
		}
	}

	private static StringBuilder Start(string name, string kind)
	{
		var text = new StringBuilder();
		text.Append("dread ");
		text.Append(name);
		text.Append(' ');
		text.Append(kind);
		text.Append(' ');
		return text;
	}

	/// <summary>
	/// Writes <paramref name="value"/> as its exact decimal when it is a multiple of 2^-20 below 2^31, and otherwise as
	/// <c>x</c> and the 16 hex digits of its bits, so two runtimes give one text exactly when they give one double.
	/// </summary>
	/// <remarks>
	/// A fraction of at most 20 bits times 10 stays exact, so each digit is exact and the digits end within 20.
	/// </remarks>
	private static void Number(StringBuilder text, double value)
	{
		var bits = BitConverter.DoubleToInt64Bits(value);
		var size = Math.Abs(value);
		var scaled = size * 1048576;
		if (size < 2147483648.0 && Math.Floor(scaled) == scaled)
		{
			if (bits < 0)
			{
				text.Append('-');
			}

			var whole = Math.Floor(size);
			text.Append((int)whole);
			var fraction = size - whole;
			if (fraction > 0)
			{
				text.Append('.');
				while (fraction > 0)
				{
					fraction *= 10;
					var digit = Math.Floor(fraction);
					text.Append((char)('0' + (int)digit));
					fraction -= digit;
				}
			}

			return;
		}

		text.Append('x');
		for (var shift = 60; shift >= 0; shift -= 4)
		{
			var nibble = (int)((bits >> shift) & 15);
			text.Append((char)(nibble < 10 ? '0' + nibble : 'a' + nibble - 10));
		}
	}
}
