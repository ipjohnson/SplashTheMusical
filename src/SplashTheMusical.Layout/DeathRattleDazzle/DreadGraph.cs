namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The graph the order, place and route stages work on: the level's nodes, with a bend or a label in every rank an edge
/// passes, and every edge cut into segments that each cross one gap between two ranks. <see cref="DreadItems"/> builds it.
/// </summary>
/// <remarks>
/// It is the <c>Graph</c> of pele's <c>layered.ts</c> with the arrays its <c>layered</c> keeps beside it. A buffer may
/// be longer than its count, so a stage reads <see cref="N"/>, <see cref="Segments"/> and <see cref="MaxRank"/> and
/// never a buffer's length.
/// </remarks>
internal sealed class DreadGraph
{
	/// <summary>The number of items: the level's nodes, then the bends and labels.</summary>
	public int N { get; set; }

	/// <summary>The number of the level's nodes, which are the first items.</summary>
	public int Real { get; set; }

	public int MaxRank { get; set; }

	/// <summary>The number of the level's edges.</summary>
	public int EdgeCount { get; set; }

	/// <summary>The number of segments.</summary>
	public int Segments { get; set; }

	/// <summary>The ranks an edge of least length 1 spans, 1 or 2.</summary>
	public int Step { get; set; }

	/// <summary>Each item's size across the flow.</summary>
	public double[] W { get; set; } = [];

	public double[] H { get; set; } = [];

	/// <summary>How far each item's room reaches left of its place.</summary>
	public double[] Left { get; set; } = [];

	public double[] Right { get; set; } = [];

	/// <summary>Each item's <see cref="DreadKind"/>.</summary>
	public int[] Kind { get; set; } = [];

	public int[] Rank { get; set; } = [];

	/// <summary>The place each item starts from, or NaN.</summary>
	public double[] Key { get; set; } = [];

	/// <summary>The item each segment leaves, in the rank above.</summary>
	public int[] From { get; set; } = [];

	/// <summary>The item each segment reaches, in the rank below.</summary>
	public int[] To { get; set; } = [];

	/// <summary>Where each segment leaves its upper item, from the item's place.</summary>
	public double[] FromOffset { get; set; } = [];

	public double[] ToOffset { get; set; } = [];

	/// <summary>Whether each segment's upper end is held at its offset.</summary>
	public byte[] FromHeld { get; set; } = [];

	public byte[] ToHeld { get; set; } = [];

	/// <summary>1 for a segment whose upper end takes one place with its neighbours on the side that are marked too.</summary>
	public byte[] FromShared { get; set; } = [];

	public byte[] ToShared { get; set; } = [];

	/// <summary>Whether a node shares a side out between its ends, so <see cref="FromEnd"/> and <see cref="ToEnd"/> are set.</summary>
	public bool HasEnds { get; set; }

	/// <summary>What each segment's upper end is to its node: <see cref="DreadItems.Held"/>, <see cref="DreadItems.Leaves"/> or <see cref="DreadItems.Arrives"/>.</summary>
	public byte[] FromEnd { get; set; } = [];

	public byte[] ToEnd { get; set; } = [];

	/// <summary>The segments that leave each item are <see cref="SuccEdges"/> from <c>SuccStart[item]</c> to <c>SuccStart[item + 1]</c>.</summary>
	public int[] SuccStart { get; set; } = [];

	public int[] SuccEdges { get; set; } = [];

	public int[] PredStart { get; set; } = [];

	public int[] PredEdges { get; set; } = [];

	/// <summary>The items of rank r are <see cref="Order"/> from <c>LayerStart[r]</c> to <c>LayerStart[r + 1]</c>.</summary>
	public int[] LayerStart { get; set; } = [];

	public int[] Order { get; set; } = [];

	/// <summary>Each item's place in its rank, from 0.</summary>
	public int[] Pos { get; set; } = [];

	/// <summary>Whether an edge meets a node off its middle.</summary>
	public bool Offsets { get; set; }

	/// <summary>1 for a rank whose order is given and not changed.</summary>
	public byte[] Fixed { get; set; } = [];

	/// <summary>Whether the items of a group stay together, so <see cref="Group"/> is set.</summary>
	public bool HasGroups { get; set; }

	/// <summary>The group of each item, or -1. A bend has the innermost group that holds both ends of its edge.</summary>
	public int[] Group { get; set; } = [];

	public int[] GroupParent { get; set; } = [];

	public int GroupCount { get; set; }

	/// <summary>The ranks each edge spans.</summary>
	public int[] Span { get; set; } = [];

	/// <summary>1 for an edge drawn as one direct line, with no bend, because the graph has too many.</summary>
	public byte[] Direct { get; set; } = [];

	/// <summary>The first bend or label of each edge, or -1. An edge's bends follow each other, one in every rank.</summary>
	public int[] FirstBend { get; set; } = [];

	/// <summary>The item of each edge's label, or -1.</summary>
	public int[] LabelItem { get; set; } = [];

	public int[] FirstSegment { get; set; } = [];

	public int[] LastSegment { get; set; } = [];

	/// <summary>Which way the edges with a label in each rank head: 1 down, 2 up, 3 both.</summary>
	public byte[] Heads { get; set; } = [];

	/// <summary>The crossings the order stage ended with.</summary>
	public int Crossings { get; set; }

	/// <summary>The crossings of the order the items were given in.</summary>
	public int Declared { get; set; }

	/// <summary>The numbers its buffers have room for, which a host that keeps it between layouts reads to bound what it keeps.</summary>
	public long Size =>
		W.Length + H.Length + Left.Length + Right.Length + Kind.Length + Rank.Length + Key.Length
		+ From.Length + To.Length + FromOffset.Length + ToOffset.Length + FromHeld.Length + ToHeld.Length
		+ FromShared.Length + ToShared.Length + FromEnd.Length + ToEnd.Length + SuccStart.Length
		+ SuccEdges.Length + PredStart.Length + PredEdges.Length + LayerStart.Length + Order.Length
		+ Pos.Length + Fixed.Length + Group.Length + GroupParent.Length + Span.Length + Direct.Length
		+ FirstBend.Length + LabelItem.Length + FirstSegment.Length + LastSegment.Length + Heads.Length;
}
