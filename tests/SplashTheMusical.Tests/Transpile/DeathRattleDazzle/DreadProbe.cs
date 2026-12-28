using System.Text;
using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Tests.Transpile.DeathRattleDazzle;

/// <summary>
/// Runs <see cref="DreadDiagramLayout.Run"/> on a few small diagrams and gives every number of each result as lines of
/// text, so that InauguralSwim's TypeScript, Dart and Java of src/SplashTheMusical.Layout/DeathRattleDazzle can be held to .NET's
/// lines. It calls only the engine and keeps to InauguralSwim's subset, which refuses a double's text, so
/// <see cref="Number"/> writes each double itself.
/// </summary>
/// <remarks>
/// The diagrams take the engine's paths: a group in a group with a cycle, a labelled edge, an edge from a node to
/// itself, an edge that ends on a group and a node of six edges that leave as one line, in each of the four
/// directions with every rule of ours on; the same by levels with a margin; a chain of decisions that takes a
/// one-sided layout; a tree that is centred; a tree with two pairs and a node that no edge joins to it, which are
/// packed into the room beside its first ranks; edges with a label at each end; and one diagram with the rules off and curved routes, as mermaid 13 lays
/// it out. One scratch serves every layout, as a host's does. Some sizes are not
/// multiples of a power of 2, so some numbers are written as bits.
/// </remarks>
internal static class DreadProbe
{
	public static List<string> Lines()
	{
		var lines = new List<string>();
		var scratch = new DreadScratch();
		Add(lines, "nested-tb", Nested(DreadDirection.Down, false), scratch);
		Add(lines, "nested-bt", Nested(DreadDirection.Up, false), scratch);
		Add(lines, "nested-lr", Nested(DreadDirection.Right, false), scratch);
		Add(lines, "nested-rl", Nested(DreadDirection.Left, false), scratch);
		Add(lines, "levels-tb", Nested(DreadDirection.Down, true), scratch);
		Add(lines, "levels-lr", Nested(DreadDirection.Right, true), scratch);
		Add(lines, "stairs", Stairs(), scratch);
		Add(lines, "tree", Tree(), scratch);
		Add(lines, "parts", Parts(), scratch);
		Add(lines, "ends-tb", Ends(DreadDirection.Down), scratch);
		Add(lines, "ends-lr", Ends(DreadDirection.Right), scratch);
		Add(lines, "plain", Plain(), scratch);
		return lines;
	}

	// The rules and the separation that the layout dread lays out with.
	private static DreadDiagram Ours(int nodes, int groups, int edges, int direction)
	{
		var d = new DreadDiagram(nodes, groups, edges);
		d.Direction = direction;
		d.Routing = DreadCrossings.Stepped;
		d.HeadRoom = 7;
		d.EdgeSpacing = 24;
		d.Centre = true;
		d.EndsInLine = true;
		d.Narrow = true;
		d.Pack = true;
		d.Square = true;
		d.ChoosePull = true;
		d.Metrics.PortPitch = 24;
		d.Metrics.MinPitch = 24;
		d.Metrics.TrackPitch = 24;
		d.Metrics.TrackSpread = 24;
		return d;
	}

	/// <summary>
	/// Node 0 leaves six edges as one line, to nodes 1 to 6. Nodes 2 and 3 are in the outer group and 4 and 5 in the
	/// inner one, which has a direction of its own. Nodes 6, 7 and 8 close a cycle, the edge from 6 to 7 has a label,
	/// 8 loops to itself with a label, and 9 points at the outer group.
	/// </summary>
	private static DreadDiagram Nested(int direction, bool levels)
	{
		var d = Ours(10, 2, 13, direction);
		d.Levels = levels;
		d.GroupMargin = levels ? 10 : 0;
		Node(d, 0, 300.5, 40, -1);
		Node(d, 1, 60, 30, -1);
		Node(d, 2, 80, 30.3, 0);
		Node(d, 3, 60, 30, 0);
		Node(d, 4, 50, 44, 1);
		Node(d, 5, 90, 36, 1);
		Node(d, 6, 70, 30, -1);
		Node(d, 7, 70, 30, -1);
		Node(d, 8, 66.6, 30, -1);
		Node(d, 9, 70, 30, -1);
		d.NodeSpan[4] = 0;
		d.NodeSpanSideways[4] = 0;
		Group(d, 0, -1, 20, 110.4, 24);
		Group(d, 1, 0, 20, 60, 24);
		d.GroupDirection[1] = direction == DreadDirection.Down ? DreadDirection.Right : DreadDirection.Down;
		for (var e = 0; e < 6; e++)
		{
			Edge(d, e, 0, e + 1);
			d.EdgeSourceShared[e] = true;
		}

		Edge(d, 6, 6, 7);
		Edge(d, 7, 7, 8);
		Edge(d, 8, 8, 6);
		Edge(d, 9, 8, 8);
		Edge(d, 10, 9, 10);
		Edge(d, 11, 4, 5);
		Edge(d, 12, 3, 7);
		d.EdgeLabelWidth[6] = 56;
		d.EdgeLabelHeight[6] = 28;
		d.EdgeLabelWidth[9] = 33.3;
		d.EdgeLabelHeight[9] = 17;
		d.EdgeMinLen[12] = 2;
		return d;
	}

	/// <summary>A chain of five decisions, each with a way out to one side, and a long edge from the first to the last.</summary>
	private static DreadDiagram Stairs()
	{
		var d = Ours(11, 0, 11, DreadDirection.Down);
		for (var i = 0; i < 11; i++)
		{
			Node(d, i, 150, i % 2 == 0 ? 110 : 44, -1);
			if (i % 2 == 0)
			{
				d.NodeSpan[i] = 0;
				d.NodeSpanSideways[i] = 0;
			}
		}

		for (var i = 0; i < 5; i++)
		{
			Edge(d, 2 * i, 2 * i, (2 * i) + 1);
			Edge(d, (2 * i) + 1, 2 * i, (2 * i) + 2);
		}

		Edge(d, 10, 0, 10);
		return d;
	}

	/// <summary>A root of three children, the first with four children of its own and the last with two.</summary>
	private static DreadDiagram Tree()
	{
		var d = Ours(10, 0, 9, DreadDirection.Down);
		for (var i = 0; i < 10; i++)
		{
			Node(d, i, i == 9 ? 210 : 100, 40, -1);
		}

		Edge(d, 0, 0, 1);
		Edge(d, 1, 0, 2);
		Edge(d, 2, 0, 3);
		Edge(d, 3, 1, 4);
		Edge(d, 4, 1, 5);
		Edge(d, 5, 1, 6);
		Edge(d, 6, 1, 7);
		Edge(d, 7, 3, 8);
		Edge(d, 8, 3, 9);
		return d;
	}

	/// <summary>
	/// A pair, then node 2 over node 3, which is over node 4 with six children and over node 11, with a long edge
	/// from 2 to 12 under 11, then a pair and a node alone. The long edge runs down the right of the tree, so the two
	/// parts after the tree move to the room on its left, over the six children, and the pair before it stays there.
	/// </summary>
	private static DreadDiagram Parts()
	{
		var d = Ours(16, 0, 13, DreadDirection.Down);
		for (var i = 0; i < 16; i++)
		{
			Node(d, i, i == 15 ? 77.7 : 100, 40, -1);
		}

		Edge(d, 0, 0, 1);
		Edge(d, 1, 2, 3);
		Edge(d, 2, 3, 4);
		for (var i = 0; i < 6; i++)
		{
			Edge(d, 3 + i, 4, 5 + i);
		}

		Edge(d, 9, 3, 11);
		Edge(d, 10, 11, 12);
		Edge(d, 11, 2, 12);
		Edge(d, 12, 13, 14);
		return d;
	}

	/// <summary>Three nodes in a row of edges that carry a label at each end, one with a label in the middle too.</summary>
	private static DreadDiagram Ends(int direction)
	{
		var d = Ours(4, 0, 4, direction);
		Node(d, 0, 120, 60, -1);
		Node(d, 1, 120, 60, -1);
		Node(d, 2, 120, 60, -1);
		Node(d, 3, 120, 60, -1);
		Edge(d, 0, 0, 1);
		Edge(d, 1, 0, 2);
		Edge(d, 2, 1, 3);
		Edge(d, 3, 2, 3);
		for (var e = 0; e < 4; e++)
		{
			d.EdgeStartLabelWidth[e] = 18;
			d.EdgeStartLabelHeight[e] = 14;
			d.EdgeEndLabelWidth[e] = 26.5;
			d.EdgeEndLabelHeight[e] = 14;
			d.EdgeEndMarker[e] = 10;
			d.EdgeEndMarkerWidth[e] = 8;
		}

		d.EdgeLabelWidth[1] = 44;
		d.EdgeLabelHeight[1] = 20;
		return d;
	}

	/// <summary>A group and a cycle with none of our rules and curved routes, as mermaid 13 lays a diagram out.</summary>
	private static DreadDiagram Plain()
	{
		var d = new DreadDiagram(6, 1, 7);
		d.Direction = DreadDirection.Down;
		d.Routing = DreadCrossings.Curved;
		d.HeadRoom = 7;
		d.Padding = 8;
		Node(d, 0, 152, 45, -1);
		Node(d, 1, 152, 66.3, 0);
		Node(d, 2, 171, 45, 0);
		Node(d, 3, 152, 45, -1);
		Node(d, 4, 110, 45, -1);
		Node(d, 5, 152, 45, -1);
		Group(d, 0, -1, 20, 101.92, 24);
		Edge(d, 0, 0, 1);
		Edge(d, 1, 0, 2);
		Edge(d, 2, 1, 3);
		Edge(d, 3, 2, 3);
		Edge(d, 4, 3, 4);
		Edge(d, 5, 4, 0);
		Edge(d, 6, 0, 5);
		d.EdgeLabelWidth[2] = 42.797;
		d.EdgeLabelHeight[2] = 21;
		return d;
	}

	private static void Node(DreadDiagram d, int v, double width, double height, int group)
	{
		d.NodeWidth[v] = width;
		d.NodeHeight[v] = height;
		d.NodeParent[v] = group;
	}

	private static void Group(DreadDiagram d, int g, int parent, double padding, double titleWidth, double titleHeight)
	{
		d.GroupParent[g] = parent;
		d.GroupPadTop[g] = padding;
		d.GroupPadRight[g] = padding;
		d.GroupPadBottom[g] = padding;
		d.GroupPadLeft[g] = padding;
		d.GroupTitleWidth[g] = titleWidth;
		d.GroupTitleHeight[g] = titleHeight;
	}

	private static void Edge(DreadDiagram d, int e, int source, int target)
	{
		d.EdgeSource[e] = source;
		d.EdgeTarget[e] = target;
	}

	private static void Add(List<string> lines, string name, DreadDiagram d, DreadScratch scratch)
	{
		DreadDiagramLayout.Run(d, scratch);
		var text = Start(name, "size");
		Number(text, d.Width);
		text.Append(' ');
		Number(text, d.Height);
		lines.Add(text.ToString());
		for (var v = 0; v < d.NodeCount; v++)
		{
			text = Start(name, "node");
			text.Append(v);
			text.Append(' ');
			Number(text, d.NodeX[v]);
			text.Append(' ');
			Number(text, d.NodeY[v]);
			lines.Add(text.ToString());
		}

		for (var g = 0; g < d.GroupCount; g++)
		{
			text = Start(name, "group");
			text.Append(g);
			text.Append(' ');
			Number(text, d.GroupX[g]);
			text.Append(' ');
			Number(text, d.GroupY[g]);
			text.Append(' ');
			Number(text, d.GroupWidth[g]);
			text.Append(' ');
			Number(text, d.GroupHeight[g]);
			text.Append(" title ");
			Number(text, d.GroupTitleX[g]);
			text.Append(' ');
			Number(text, d.GroupTitleY[g]);
			lines.Add(text.ToString());
		}

		for (var e = 0; e < d.EdgeCount; e++)
		{
			text = Start(name, "edge");
			text.Append(e);
			text.Append(" sides ");
			text.Append(d.EdgeSourceSide[e]);
			text.Append(' ');
			text.Append(d.EdgeTargetSide[e]);
			var route = d.EdgeRoute[e];
			for (var k = 0; k < route.Count; k += 3)
			{
				text.Append(' ');
				Number(text, route.Values[k]);
				text.Append(',');
				Number(text, route.Values[k + 1]);
				text.Append(route.Values[k + 2] == 1 ? 'h' : 'v');
			}

			if (d.EdgeLabelWidth[e] > 0)
			{
				text.Append(" label ");
				Number(text, d.EdgeLabelX[e]);
				text.Append(' ');
				Number(text, d.EdgeLabelY[e]);
			}

			if (d.EdgeStartLabelWidth[e] > 0)
			{
				text.Append(" start ");
				Number(text, d.EdgeStartLabelX[e]);
				text.Append(' ');
				Number(text, d.EdgeStartLabelY[e]);
			}

			if (d.EdgeEndLabelWidth[e] > 0)
			{
				text.Append(" end ");
				Number(text, d.EdgeEndLabelX[e]);
				text.Append(' ');
				Number(text, d.EdgeEndLabelY[e]);
			}

			lines.Add(text.ToString());
		}
	}

	private static StringBuilder Start(string name, string kind)
	{
		var text = new StringBuilder();
		text.Append("pele ");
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
