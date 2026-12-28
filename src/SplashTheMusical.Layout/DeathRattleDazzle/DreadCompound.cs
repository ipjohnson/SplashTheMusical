namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// A diagram whose nodes may be nested in groups, as the group layout takes it and gives it back. An item is a node
/// or a group, and a group's members name it as their parent. Sizes and places are in the plane, x across and y down.
/// </summary>
/// <remarks>
/// The fields are those of <c>CNode</c> and <c>CEdge</c> in <c>compound-state.ts</c> of <c>@mermaid-js/core</c>
/// 13.0.0, MIT, which follow <c>compound.ts</c> of pele 1.13.0, MIT, as arrays.
/// </remarks>
internal sealed class DreadCompound
{
	public DreadCompound(int items, int edges, DreadArena arena)
	{
		ItemCount = items;
		EdgeCount = edges;
		Width = arena.Doubles(items);
		Height = arena.Doubles(items);
		Parent = arena.Ints(items);
		IsGroup = arena.Bools(items);
		Direction = arena.Ints(items);
		PadX = arena.Doubles(items);
		PadTop = arena.Doubles(items);
		PadBottom = arena.Doubles(items);
		MinWidth = arena.Doubles(items);
		TitleLow = arena.Bools(items);
		TitleSide = arena.Ints(items);
		Seq = arena.Ints(items);
		Span = arena.Doubles(items);
		LoopWidth = arena.Doubles(items);
		LoopHeight = arena.Doubles(items);
		BiasX = arena.Doubles(items);
		BiasY = arena.Doubles(items);
		X = arena.Doubles(items);
		Y = arena.Doubles(items);
		for (var i = 0; i < items; i++)
		{
			Parent[i] = -1;
			Direction[i] = DreadDirection.None;
		}

		Source = arena.Ints(edges);
		Target = arena.Ints(edges);
		MinLen = arena.Ints(edges);
		LabelWidth = arena.Doubles(edges);
		LabelHeight = arena.Doubles(edges);
		Heads = arena.Ints(edges);
		SourceOffset = arena.Doubles(edges);
		TargetOffset = arena.Doubles(edges);
		SourceShared = arena.Bools(edges);
		TargetShared = arena.Bools(edges);
		StartRoomAcross = arena.Doubles(edges);
		StartRoomDown = arena.Doubles(edges);
		EndRoomAcross = arena.Doubles(edges);
		EndRoomDown = arena.Doubles(edges);
		Route = new DreadRoute[edges];
		LabelX = arena.Doubles(edges);
		LabelY = arena.Doubles(edges);
		for (var i = 0; i < edges; i++)
		{
			MinLen[i] = 1;
			Heads[i] = 1;
			SourceOffset[i] = double.NaN;
			TargetOffset[i] = double.NaN;
			Route[i] = arena.Route();
		}
	}

	public int ItemCount { get; }

	public int EdgeCount { get; }

	/// <summary>Each item's width. The layout writes a group's.</summary>
	public double[] Width { get; }

	public double[] Height { get; }

	/// <summary>The group each item is in, or -1.</summary>
	public int[] Parent { get; }

	public bool[] IsGroup { get; }

	/// <summary>The <see cref="DreadDirection"/> a group names for its members, or <see cref="DreadDirection.None"/>.</summary>
	public int[] Direction { get; }

	/// <summary>The room a group keeps between its sides and its members.</summary>
	public double[] PadX { get; }

	/// <summary>The room a group keeps above its members, with its title's height when the title is at the top.</summary>
	public double[] PadTop { get; }

	public double[] PadBottom { get; }

	/// <summary>The least width of a group, which its title and its room at the sides give.</summary>
	public double[] MinWidth { get; }

	/// <summary>Whether a group's title is in its bottom padding.</summary>
	public bool[] TitleLow { get; }

	/// <summary>-1 for a title at the left, 1 for one at the right and 0 for one in the middle.</summary>
	public int[] TitleSide { get; }

	/// <summary>The item's place in the order the author declared. A group takes the least of its members'.</summary>
	public int[] Seq { get; }

	/// <summary>How much of the side its edges meet may be shared out between them.</summary>
	public double[] Span { get; }

	/// <summary>The room kept round the item's box for its edges to itself, across and down.</summary>
	public double[] LoopWidth { get; }

	public double[] LoopHeight { get; }

	/// <summary>How far the item's box lies from the middle of the room laid out for it.</summary>
	public double[] BiasX { get; }

	public double[] BiasY { get; }

	/// <summary>The middle of each item, which the layout writes.</summary>
	public double[] X { get; }

	public double[] Y { get; }

	public int[] Source { get; }

	public int[] Target { get; }

	public int[] MinLen { get; }

	public double[] LabelWidth { get; }

	public double[] LabelHeight { get; }

	/// <summary>The ends with an arrowhead: 1 the target, 2 the source, 3 both and 0 neither.</summary>
	public int[] Heads { get; }

	/// <summary>Where the edge is held on its source across the flow, from the node's middle, or NaN.</summary>
	public double[] SourceOffset { get; }

	public double[] TargetOffset { get; }

	/// <summary>Whether the edge leaves the middle of its source's side, where the other edges that share it leave too.</summary>
	public bool[] SourceShared { get; }

	public bool[] TargetShared { get; }

	/// <summary>The room a label at the edge's source end takes along a level that runs across, or 0 for none.</summary>
	public double[] StartRoomAcross { get; }

	/// <summary>The room a label at the edge's source end takes along a level that runs down, or 0 for none.</summary>
	public double[] StartRoomDown { get; }

	public double[] EndRoomAcross { get; }

	public double[] EndRoomDown { get; }

	/// <summary>Each edge's route, which the layout writes.</summary>
	public DreadRoute[] Route { get; }

	/// <summary>The middle of each edge's label, which the layout writes.</summary>
	public double[] LabelX { get; }

	public double[] LabelY { get; }

	/// <summary>The size of the whole layout, which the layout writes.</summary>
	public double TotalWidth { get; set; }

	public double TotalHeight { get; set; }
}
