namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// One level of a diagram as the flat layout takes it and gives it back: the direct members of one group, or of the
/// top of the diagram, with the edges between them. Ranks run down the y axis, so a width is across the flow and a
/// height along it, and a caller turns the result for another direction.
/// </summary>
/// <remarks>
/// The fields are those of <c>LNode</c> and <c>LEdge</c> in <c>layered.ts</c> of pele 1.13.0 and of
/// <c>@mermaid-js/core</c> 13.0.0, both MIT, as arrays. What <c>DreadHolds</c> asks of today's engine is given
/// here: a node held in the first or last rank is a <see cref="DreadKind.StartPort"/> or <see cref="DreadKind.EndPort"/>,
/// a given port is an offset with <see cref="EdgeTailHeld"/> or <see cref="EdgeHeadHeld"/>, and a place across a rank
/// is <see cref="NodeKey"/>.
/// </remarks>
internal sealed class DreadLevel
{
	public DreadLevel(int nodes, int edges)
	{
		NodeCount = nodes;
		EdgeCount = edges;
		NodeWidth = new double[nodes];
		NodeHeight = new double[nodes];
		NodeKind = new int[nodes];
		NodePin = new int[nodes];
		NodeHint = new double[nodes];
		NodeKey = new double[nodes];
		NodeSpan = new double[nodes];
		NodeBias = new double[nodes];
		NodeX = new double[nodes];
		NodeY = new double[nodes];
		NodeRank = new int[nodes];
		for (var i = 0; i < nodes; i++)
		{
			NodeHint[i] = double.NaN;
			NodeKey[i] = double.NaN;
		}

		EdgeTail = new int[edges];
		EdgeHead = new int[edges];
		EdgeMinLen = new double[edges];
		EdgeLabelWidth = new double[edges];
		EdgeLabelHeight = new double[edges];
		EdgeTailOffset = new double[edges];
		EdgeHeadOffset = new double[edges];
		EdgeTailHeld = new bool[edges];
		EdgeHeadHeld = new bool[edges];
		EdgeTailShared = new bool[edges];
		EdgeHeadShared = new bool[edges];
		EdgeTailEnd = new double[edges];
		EdgeHeadEnd = new double[edges];
		EdgeHeads = new int[edges];
		EdgePort = new bool[edges];
		EdgeTurned = new bool[edges];
		EdgeLabelX = new double[edges];
		EdgeLabelY = new double[edges];
		EdgePointStart = new int[edges + 1];
		for (var i = 0; i < edges; i++)
		{
			EdgeMinLen[i] = 1;
			EdgeHeads[i] = 1;
		}
	}

	public int NodeCount { get; }

	public int EdgeCount { get; }

	/// <summary>Each node's size across the flow.</summary>
	public double[] NodeWidth { get; }

	/// <summary>Each node's size along the flow.</summary>
	public double[] NodeHeight { get; }

	/// <summary>Each node's <see cref="DreadKind"/>, which is a node or a port of the level.</summary>
	public int[] NodeKind { get; }

	/// <summary>-1 for a node held at the start of its rank, 1 for one held at its end, and 0 for the others.</summary>
	public int[] NodePin { get; }

	/// <summary>Where across the flow a port's edge goes on outside the level, or NaN. A port rank where every port has one keeps that order.</summary>
	public double[] NodeHint { get; }

	/// <summary>The place across the flow a node starts from, or NaN. It is read only for a rank where every node has one.</summary>
	public double[] NodeKey { get; }

	/// <summary>How much of the side its edges meet may be shared out between them. 0 keeps every end at its middle.</summary>
	public double[] NodeSpan { get; }

	/// <summary>How far the node's box lies from the line its place names, across the flow.</summary>
	public double[] NodeBias { get; }

	/// <summary>The node's place across the flow, which the layout writes.</summary>
	public double[] NodeX { get; }

	/// <summary>The node's place along the flow, which the layout writes.</summary>
	public double[] NodeY { get; }

	/// <summary>The node's rank from 0, which the layout writes.</summary>
	public int[] NodeRank { get; }

	public int[] EdgeTail { get; }

	public int[] EdgeHead { get; }

	/// <summary>The least number of ranks each edge spans. A value under 1 counts as 1.</summary>
	public double[] EdgeMinLen { get; }

	/// <summary>The size of each edge's label across the flow, or 0 for none.</summary>
	public double[] EdgeLabelWidth { get; }

	public double[] EdgeLabelHeight { get; }

	/// <summary>Where each edge leaves its tail across the flow, from the node's middle. The layout writes it unless <see cref="EdgeTailHeld"/>.</summary>
	public double[] EdgeTailOffset { get; }

	/// <summary>Where each edge meets its head, as <see cref="EdgeTailOffset"/> is.</summary>
	public double[] EdgeHeadOffset { get; }

	/// <summary>Whether the edge's end at its tail stays at <see cref="EdgeTailOffset"/>.</summary>
	public bool[] EdgeTailHeld { get; }

	public bool[] EdgeHeadHeld { get; }

	/// <summary>
	/// Whether the edge's end at its tail takes one place with the ends beside it on that side that are marked too,
	/// so those edges leave as one line. pele gives each end a place of its own while the side has room.
	/// </summary>
	public bool[] EdgeTailShared { get; }

	public bool[] EdgeHeadShared { get; }

	/// <summary>The room along the flow a label at the edge's tail end needs, or 0.</summary>
	public double[] EdgeTailEnd { get; }

	public double[] EdgeHeadEnd { get; }

	/// <summary>The ends with an arrowhead: 1 the head, 2 the tail, 3 both and 0 neither.</summary>
	public int[] EdgeHeads { get; }

	/// <summary>Whether the edge runs to a port of the level.</summary>
	public bool[] EdgePort { get; }

	/// <summary>Whether the layout draws the edge against its direction, which <see cref="DreadCycles"/> writes.</summary>
	public bool[] EdgeTurned { get; }

	public double[] EdgeLabelX { get; }

	public double[] EdgeLabelY { get; }

	/// <summary>The points of each edge's route are <see cref="Points"/> from <c>EdgePointStart[edge]</c> to <c>EdgePointStart[edge + 1]</c>, which the layout writes.</summary>
	public int[] EdgePointStart { get; }

	/// <summary>The routes' points, across the flow then along it. With <see cref="DreadOptions.OrderOnly"/> they are a rank then a place across the flow.</summary>
	public double[] Points { get; set; } = [];

	/// <summary>The size of the level across the flow, which the layout writes.</summary>
	public double Width { get; set; }

	/// <summary>The size of the level along the flow, which the layout writes.</summary>
	public double Height { get; set; }

	/// <summary>Makes the level as its constructor left it, for <see cref="DreadArena"/> to hand out again. <see cref="Points"/> keeps its room.</summary>
	public void Reset()
	{
		var n = NodeCount;
		var m = EdgeCount;
		Array.Clear(NodeWidth, 0, n);
		Array.Clear(NodeHeight, 0, n);
		Array.Clear(NodeKind, 0, n);
		Array.Clear(NodePin, 0, n);
		Array.Clear(NodeSpan, 0, n);
		Array.Clear(NodeBias, 0, n);
		Array.Clear(NodeX, 0, n);
		Array.Clear(NodeY, 0, n);
		Array.Clear(NodeRank, 0, n);
		for (var i = 0; i < n; i++)
		{
			NodeHint[i] = double.NaN;
			NodeKey[i] = double.NaN;
		}

		Array.Clear(EdgeTail, 0, m);
		Array.Clear(EdgeHead, 0, m);
		Array.Clear(EdgeLabelWidth, 0, m);
		Array.Clear(EdgeLabelHeight, 0, m);
		Array.Clear(EdgeTailOffset, 0, m);
		Array.Clear(EdgeHeadOffset, 0, m);
		Array.Clear(EdgeTailHeld, 0, m);
		Array.Clear(EdgeHeadHeld, 0, m);
		Array.Clear(EdgeTailShared, 0, m);
		Array.Clear(EdgeHeadShared, 0, m);
		Array.Clear(EdgeTailEnd, 0, m);
		Array.Clear(EdgeHeadEnd, 0, m);
		Array.Clear(EdgePort, 0, m);
		Array.Clear(EdgeTurned, 0, m);
		Array.Clear(EdgeLabelX, 0, m);
		Array.Clear(EdgeLabelY, 0, m);
		Array.Clear(EdgePointStart, 0, m + 1);
		for (var i = 0; i < m; i++)
		{
			EdgeMinLen[i] = 1;
			EdgeHeads[i] = 1;
		}

		Width = 0;
		Height = 0;
	}

	/// <summary>The numbers its arrays have room for.</summary>
	public long Size => (11L * NodeCount) + (19L * EdgeCount) + 1 + Points.Length;
}
