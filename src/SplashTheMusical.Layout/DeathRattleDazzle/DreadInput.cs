namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The graph DeathRattleDazzle lays out, as flat arrays with nodes, edges and groups as indexes. It holds sizes and no
/// position.
/// </summary>
/// <remarks>
/// <para>
/// What it holds is the union of two models: the research code's <c>Diagram</c>, from ipjohnson/SplashTheMusical#824,
/// and the core's <c>LayoutGraph</c>, which a host's engine is given. The core's graph lives outside this folder, and
/// InauguralSwim transpiles this folder as a unit of its own, so the engine has a model of its own. It is flat because
/// every target writes an array of ints or doubles as a typed array, and an object per node as an allocation.
/// </para>
/// <para>
/// <see cref="NodeDeclared"/> is the order the author wrote each node in, which the research code uses to pick roots
/// and to break every tie. It is an array of its own, and not the node's index, so a test can give the research code's
/// offsets. A negative value is a node the author did not declare, which sorts after every declared one.
/// <see cref="EdgeDeclared"/> is the same for edges, and the cycle stage turns the edge declared last of each cycle.
/// </para>
/// <para>
/// The research code reads no node's id, label, shape or end marker, and so this model holds none of them. A node's
/// outline is the core's <see cref="NodeOutline"/>, which a later stage may route to in place of the node's box.
/// </para>
/// <para>The model is our own. No paper is behind it.</para>
/// </remarks>
internal sealed class DreadInput
{
	/// <summary>The slot of an edge's centre label in <see cref="LabelShown"/>, <see cref="LabelWidth"/> and <see cref="LabelHeight"/>.</summary>
	public const int CentreLabel = 0;

	/// <summary>The slot of the label at an edge's target.</summary>
	public const int HeadLabel = 1;

	/// <summary>The slot of the label at an edge's source.</summary>
	public const int TailLabel = 2;

	/// <summary>The slots of labels each edge has, so edge <c>e</c>'s label of slot <c>s</c> is at <c>e * LabelSlots + s</c>.</summary>
	public const int LabelSlots = 3;

	/// <summary>
	/// A graph of <paramref name="nodes"/> nodes, <paramref name="edges"/> edges, <paramref name="groups"/> groups,
	/// <paramref name="sameRank"/> pairs of nodes that share a rank and <paramref name="outlinePoints"/> points of node
	/// outlines. Each node is in no group, has no outline and is declared in its index's place, each edge has no end, a
	/// least length of 1, no label and is declared in its index's place, and each group is at the top with no direction of its own.
	/// </summary>
	public DreadInput(int nodes, int edges, int groups, int sameRank, int outlinePoints)
	{
		if (nodes < 0 || edges < 0 || groups < 0 || sameRank < 0 || outlinePoints < 0)
		{
			throw new ArgumentException("A count of a DeathRattleDazzle graph is negative.");
		}

		NodeCount = nodes;
		EdgeCount = edges;
		GroupCount = groups;
		SameRankCount = sameRank;
		OutlinePointCount = outlinePoints;

		NodeWidth = new double[nodes];
		NodeHeight = new double[nodes];
		NodeGroup = new int[nodes];
		NodeDeclared = new int[nodes];
		NodeOutline = new int[nodes + 1];
		Outline = new double[2 * outlinePoints];
		Array.Fill(NodeGroup, -1);
		for (var v = 0; v < nodes; v++)
		{
			NodeDeclared[v] = v;
		}

		EdgeSource = new int[edges];
		EdgeTarget = new int[edges];
		EdgeDeclared = new int[edges];
		EdgeSourceGroup = new int[edges];
		EdgeTargetGroup = new int[edges];
		EdgeLine = new int[edges];
		EdgeMinLength = new int[edges];
		EdgeInvisible = new bool[edges];
		EdgeSourceMarker = new double[edges];
		EdgeTargetMarker = new double[edges];
		LabelShown = new bool[edges * LabelSlots];
		LabelWidth = new double[edges * LabelSlots];
		LabelHeight = new double[edges * LabelSlots];
		Array.Fill(EdgeSource, -1);
		Array.Fill(EdgeTarget, -1);
		Array.Fill(EdgeSourceGroup, -1);
		Array.Fill(EdgeTargetGroup, -1);
		Array.Fill(EdgeMinLength, 1);
		for (var e = 0; e < edges; e++)
		{
			EdgeDeclared[e] = e;
		}

		GroupParent = new int[groups];
		GroupPadding = new double[groups];
		GroupTitleWidth = new double[groups];
		GroupTitleHeight = new double[groups];
		GroupDirection = new int[groups];
		Array.Fill(GroupParent, -1);
		Array.Fill(GroupDirection, -1);

		SameRankFirst = new int[sameRank];
		SameRankSecond = new int[sameRank];
	}

	public DreadDirection Direction { get; set; }

	/// <summary>The least space between two neighbours of a rank. 40 is the research code's.</summary>
	public double NodeGap { get; set; } = 40;

	/// <summary>The space between two ranks before their tracks and labels. 50 is the research code's.</summary>
	public double RankGap { get; set; } = 50;

	/// <summary>The space between two parallel traces. 12 is the research code's layered path's.</summary>
	public double Pitch { get; set; } = 12;

	/// <summary>
	/// How readily edges that leave one node with one line style share a line, from 0, never, to 1, over one rank.
	/// </summary>
	public double Compaction { get; set; }

	public int NodeCount { get; }

	public int EdgeCount { get; }

	public int GroupCount { get; }

	public int SameRankCount { get; }

	/// <summary>The points of every node's outline, counted once each.</summary>
	public int OutlinePointCount { get; }

	public double[] NodeWidth { get; }

	public double[] NodeHeight { get; }

	/// <summary>The group that holds each node directly, or -1.</summary>
	public int[] NodeGroup { get; }

	/// <summary>The order the author declared each node in, or a negative value for a node the author did not declare.</summary>
	public int[] NodeDeclared { get; }

	/// <summary>
	/// The first point of each node's outline in <see cref="Outline"/>, and the end of the last at index
	/// <see cref="NodeCount"/>, so node <c>v</c>'s points are from <c>NodeOutline[v]</c> to <c>NodeOutline[v + 1]</c>.
	/// A node of no points is its box. One of points is a polygon of three or more.
	/// </summary>
	public int[] NodeOutline { get; }

	/// <summary>The points of the outlines around their node's centre, as x and y in turn.</summary>
	public double[] Outline { get; }

	/// <summary>The node each edge leaves, or -1 when it leaves the group of <see cref="EdgeSourceGroup"/>.</summary>
	public int[] EdgeSource { get; }

	/// <summary>The node each edge enters, or -1 when it enters the group of <see cref="EdgeTargetGroup"/>.</summary>
	public int[] EdgeTarget { get; }

	/// <summary>The order the author declared each edge in, or a negative value for an edge the author did not declare.</summary>
	public int[] EdgeDeclared { get; }

	/// <summary>The group whose border each edge leaves, or -1 when it leaves the node of <see cref="EdgeSource"/>.</summary>
	public int[] EdgeSourceGroup { get; }

	/// <summary>The group whose border each edge enters, or -1 when it enters the node of <see cref="EdgeTarget"/>.</summary>
	public int[] EdgeTargetGroup { get; }

	/// <summary>
	/// The line style of each edge. Compaction compares the values and lets only edges of one value share a line, so a
	/// dotted line never merges with a solid one. What a value means is the caller's.
	/// </summary>
	public int[] EdgeLine { get; }

	/// <summary>The least number of ranks between each edge's ends.</summary>
	public int[] EdgeMinLength { get; }

	/// <summary>Whether each edge is drawn with no line, such as a flowchart's <c>~~~</c>.</summary>
	public bool[] EdgeInvisible { get; }

	/// <summary>
	/// How far along each edge's trace, back from its source, the marker drawn there reaches, such as an arrowhead, or
	/// 0 for none. Every label of the edge keeps this room and a label lift from that end.
	/// </summary>
	public double[] EdgeSourceMarker { get; }

	/// <summary>How far along each edge's trace, back from its target, the marker drawn there reaches, or 0 for none.</summary>
	public double[] EdgeTargetMarker { get; }

	/// <summary>Whether each edge has the label of each slot, at <c>e * LabelSlots + slot</c>.</summary>
	public bool[] LabelShown { get; }

	public double[] LabelWidth { get; }

	public double[] LabelHeight { get; }

	/// <summary>The group that holds each group, or -1. A group comes after the group that holds it.</summary>
	public int[] GroupParent { get; }

	/// <summary>The space between each group's frame and its members.</summary>
	public double[] GroupPadding { get; }

	/// <summary>The width of the title drawn at the top of each group's frame, or 0 when it has none.</summary>
	public double[] GroupTitleWidth { get; }

	public double[] GroupTitleHeight { get; }

	/// <summary>The <see cref="DreadDirection"/> of each group's own ranks, or -1 when it has none of its own.</summary>
	public int[] GroupDirection { get; }

	/// <summary>The first node of each pair that shares a rank.</summary>
	public int[] SameRankFirst { get; }

	/// <summary>The second node of each pair that shares a rank.</summary>
	public int[] SameRankSecond { get; }

	/// <summary>The value of <see cref="NodePin"/> for a node of the first rank.</summary>
	public const int PinFirst = 1;

	/// <summary>The value of <see cref="NodePin"/> for a node of the last rank.</summary>
	public const int PinLast = 2;

	/// <summary>
	/// The value of <see cref="NodePlace"/>, <see cref="EdgeSourcePort"/> and <see cref="EdgeTargetPort"/> for a place
	/// the engine picks, which is not a number.
	/// </summary>
	public const double Free = double.NaN;

	/// <summary>Whether the graph is laid out with the layered path even when it is a forest of rooted trees.</summary>
	public bool Layered { get; set; }

	/// <summary>
	/// <see cref="PinFirst"/> for each node that is held in the first rank, <see cref="PinLast"/> for each that is held in
	/// the last, and 0 for the others, or null when no node is pinned. The pinned nodes of a side have their rank to
	/// themselves, stand a <see cref="Pitch"/> apart, and take ports a pitch apart with no room beyond them, so a pinned
	/// node is where the lines of one connection cross the frame around the graph. No edge enters a node pinned first
	/// and none leaves a node pinned last. The layered path alone reads it, so a caller sets <see cref="Layered"/> too.
	/// The work graph of <see cref="DreadEnds"/> does not carry the pins, the given ports or the held places, so a graph
	/// with an edge that ends on a group is laid out without them.
	/// </summary>
	public int[]? NodePin { get; set; }

	/// <summary>
	/// Whether each node keeps its size and takes the places of <see cref="EdgeSourcePort"/> and
	/// <see cref="EdgeTargetPort"/> for the ends of its edges, or null when no node does.
	/// </summary>
	public bool[]? NodePortsGiven { get; set; }

	/// <summary>
	/// Where each edge leaves its source across the rank, from the node's centre, or <see cref="Free"/> for a place the engine picks,
	/// or null. It is read only for a source of <see cref="NodePortsGiven"/>.
	/// </summary>
	public double[]? EdgeSourcePort { get; set; }

	/// <summary>Where each edge enters its target across the rank, from the node's centre, as <see cref="EdgeSourcePort"/> is.</summary>
	public double[]? EdgeTargetPort { get; set; }

	/// <summary>
	/// The place across its rank each node is held to, from 0 for the first of the rank to 1 for the last, or
	/// <see cref="Free"/> for a node the order search places freely, or null. Each place a node sits from its held place costs
	/// <see cref="PlaceWeight"/> crossings.
	/// </summary>
	public double[]? NodePlace { get; set; }

	/// <summary>The cost, in crossings, of one place between a node and the place <see cref="NodePlace"/> holds it to.</summary>
	public double PlaceWeight { get; set; }

	/// <summary>
	/// Throws <see cref="ArgumentException"/>, naming the first fault, when the graph is not one the engine takes: an
	/// index out of range, an edge end that is neither one node nor one group, a group before the group that holds it,
	/// a size or a marker length that is negative or not finite, a compaction outside 0 to 1, or an outline that is not a polygon.
	/// </summary>
	public void Validate()
	{
		if (Direction < DreadDirection.TopToBottom || Direction > DreadDirection.RightToLeft)
		{
			throw new ArgumentException("The direction is not a DreadDirection.");
		}

		if (!IsSize(NodeGap) || !IsSize(RankGap) || !IsSize(Pitch))
		{
			throw new ArgumentException("A gap or the pitch is negative or not finite.");
		}

		if (!(Compaction >= 0 && Compaction <= 1))
		{
			throw new ArgumentException("The compaction is outside 0 to 1.");
		}

		for (var v = 0; v < NodeCount; v++)
		{
			if (!IsSize(NodeWidth[v]) || !IsSize(NodeHeight[v]))
			{
				throw new ArgumentException($"Node {v} has a size that is negative or not finite.");
			}

			if (NodeGroup[v] < -1 || NodeGroup[v] >= GroupCount)
			{
				throw new ArgumentException($"Node {v} is in group {NodeGroup[v]}, which is not a group.");
			}

			var from = NodeOutline[v];
			var to = NodeOutline[v + 1];
			if (from < 0 || to < from || to > OutlinePointCount)
			{
				throw new ArgumentException($"Node {v} has an outline outside the outline points.");
			}

			if (to > from && to - from < 3)
			{
				throw new ArgumentException($"Node {v} has an outline of {to - from} points, which is not a polygon.");
			}
		}

		if (NodeOutline[0] != 0 || NodeOutline[NodeCount] != OutlinePointCount)
		{
			throw new ArgumentException("The node outlines do not cover the outline points from the first to the last.");
		}

		for (var i = 0; i < Outline.Length; i++)
		{
			if (!double.IsFinite(Outline[i]))
			{
				throw new ArgumentException($"Outline point {i / 2} is not finite.");
			}
		}

		for (var e = 0; e < EdgeCount; e++)
		{
			if (!IsEnd(EdgeSource[e], EdgeSourceGroup[e]))
			{
				throw new ArgumentException($"Edge {e} does not leave exactly one node or one group.");
			}

			if (!IsEnd(EdgeTarget[e], EdgeTargetGroup[e]))
			{
				throw new ArgumentException($"Edge {e} does not enter exactly one node or one group.");
			}

			if (EdgeMinLength[e] < 0)
			{
				throw new ArgumentException($"Edge {e} has a negative least length.");
			}

			if (!IsSize(EdgeSourceMarker[e]) || !IsSize(EdgeTargetMarker[e]))
			{
				throw new ArgumentException($"Edge {e} has a marker length that is negative or not finite.");
			}

			for (var slot = 0; slot < LabelSlots; slot++)
			{
				var label = e * LabelSlots + slot;
				if (!IsSize(LabelWidth[label]) || !IsSize(LabelHeight[label]))
				{
					throw new ArgumentException($"Edge {e} has a label of slot {slot} with a size that is negative or not finite.");
				}
			}
		}

		for (var g = 0; g < GroupCount; g++)
		{
			if (GroupParent[g] < -1 || GroupParent[g] >= g)
			{
				throw new ArgumentException($"Group {g} is held by group {GroupParent[g]}, which is not a group before it.");
			}

			if (!IsSize(GroupPadding[g]) || !IsSize(GroupTitleWidth[g]) || !IsSize(GroupTitleHeight[g]))
			{
				throw new ArgumentException($"Group {g} has a padding or a title size that is negative or not finite.");
			}

			if (GroupDirection[g] < -1 || GroupDirection[g] > (int)DreadDirection.RightToLeft)
			{
				throw new ArgumentException($"Group {g} has a direction that is not a DreadDirection.");
			}
		}

		for (var p = 0; p < SameRankCount; p++)
		{
			if (!IsNode(SameRankFirst[p]) || !IsNode(SameRankSecond[p]))
			{
				throw new ArgumentException($"Same-rank pair {p} names a node that is not a node.");
			}
		}

		if ((NodePin is not null && NodePin.Length != NodeCount) || (NodePortsGiven is not null && NodePortsGiven.Length != NodeCount)
			|| (NodePlace is not null && NodePlace.Length != NodeCount))
		{
			throw new ArgumentException("The pins, the given ports or the held places are not one for each node.");
		}

		if ((EdgeSourcePort is not null && EdgeSourcePort.Length != EdgeCount) || (EdgeTargetPort is not null && EdgeTargetPort.Length != EdgeCount))
		{
			throw new ArgumentException("The given ports are not one for each edge.");
		}

		if (!(PlaceWeight >= 0) || !double.IsFinite(PlaceWeight))
		{
			throw new ArgumentException("The weight of a held place is negative or not finite.");
		}

		if (NodePin is not null)
		{
			for (var v = 0; v < NodeCount; v++)
			{
				if (NodePin[v] < 0 || NodePin[v] > PinLast)
				{
					throw new ArgumentException($"Node {v} has a pin that is not 0, PinFirst or PinLast.");
				}
			}

			for (var e = 0; e < EdgeCount; e++)
			{
				if ((EdgeTarget[e] >= 0 && NodePin[EdgeTarget[e]] == PinFirst) || (EdgeSource[e] >= 0 && NodePin[EdgeSource[e]] == PinLast))
				{
					throw new ArgumentException($"Edge {e} enters a node pinned first or leaves a node pinned last.");
				}
			}
		}
	}

	private static bool IsSize(double value) => value >= 0 && double.IsFinite(value);

	private bool IsNode(int v) => v >= 0 && v < NodeCount;

	private bool IsEnd(int node, int group) =>
		node >= 0 ? group == -1 && node < NodeCount : node == -1 && group >= 0 && group < GroupCount;
}
