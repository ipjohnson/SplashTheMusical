using SplashTheMusical.Config;
using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Diagrams;

/// <summary>
/// The layout <c>dread</c>: the engine of <c>src/SplashTheMusical.Layout/DeathRattleDazzle</c> behind the seam a host's
/// <see cref="ILayoutEngine"/> uses. <c>docs/decisions/dread-on-pele.md</c> has the plan.
/// </summary>
/// <remarks>
/// It gives the engine the whole graph, groups and all, with right-angle routes. The nodes and edges go in the order
/// the author declared them, which the stages read as their order. A group's frame keeps its padding round its
/// members and its title's height above them. A node's edges may meet its side only
/// where its outline lies on that side of its box, so the lines of a diamond or a circle meet it at its point. It
/// does not read <see cref="LayoutGraph.SameRank"/> yet.
/// </remarks>
internal sealed class DreadLayoutEngine : ILayoutEngine
{
	/// <summary>The room a node keeps clear at each end of the side its edges meet.</summary>
	private const double SideClear = 12;

	/// <summary>The room between two lines side by side when the config's <c>dread.separation</c> does not set it.</summary>
	internal const double Separation = 24;

	private readonly bool _levels;

	private DreadLayoutEngine(bool levels) => _levels = levels;

	public static DreadLayoutEngine Instance { get; } = new(false);

	/// <summary>
	/// The engine for the layout <c>dread.levels</c>: each level's order is decided on its own members alone, so
	/// a group that opens or is drawn as one node leaves the order of every level as it was.
	/// </summary>
	public static DreadLayoutEngine Levels { get; } = new(true);

	public string Name => _levels ? GraphLayoutChoice.DreadLevels : GraphLayoutChoice.Dread;

	public void Layout(LayoutGraph graph, CancellationToken cancellationToken = default) => LayoutWith(graph, null, null, false, null, cancellationToken);

	/// <summary>Lays out <paramref name="graph"/> with the settings of the config's <paramref name="dread"/> block, or with none of them without it.</summary>
	public void LayoutWith(LayoutGraph graph, DreadConfig? dread, CancellationToken cancellationToken) => LayoutWith(graph, null, dread, false, null, cancellationToken);

	/// <summary>
	/// Lays out <paramref name="graph"/> with the buffers <paramref name="pool"/> keeps for the engine, which a render
	/// rents from its <see cref="MermaidBufferPool"/>, or with new ones without it. With <paramref name="byLevels"/>
	/// each level's order is decided on its own, as <see cref="Levels"/> always does, which a render with collapse in
	/// play asks for. The engine chooses the place of every end that <paramref name="ports"/> does not hold.
	/// </summary>
	public void LayoutWith(LayoutGraph graph, Layout.Dagre.DagreScratch? pool, DreadConfig? dread, bool byLevels, LayoutPorts? ports, CancellationToken cancellationToken)
	{
		var levels = _levels || byLevels;
		ArgumentNullException.ThrowIfNull(graph);
		cancellationToken.ThrowIfCancellationRequested();

		// What the layout is given and what it makes are of the arena the render's buffers keep, so a render of the
		// diagram that was drawn last makes nothing new here.
		var buffers = pool?.Engine(static () => new DreadBuffers()) as DreadBuffers ?? new DreadBuffers();
		var scratch = buffers.Scratch;
		var arena = scratch.Arena;
		arena.Reset();

		// The stages read the order of the nodes and edges as the order the author wrote them in.
		var nodes = ByDeclared(graph.Nodes.Count, graph, edges: false, arena);
		var edges = ByDeclared(graph.Edges.Count, graph, edges: true, arena);
		var place = arena.Ints(graph.Nodes.Count);
		for (var i = 0; i < nodes.Length; i++)
		{
			place[nodes[i]] = i;
		}

		var d = new DreadDiagram(graph.Nodes.Count, graph.Groups.Count, graph.Edges.Count, arena)
		{
			Direction = (int)graph.Direction,
			NodeSpacing = graph.NodeSpacing,
			RankSpacing = graph.RankSpacing,
			Routing = DreadCrossings.Stepped,
			HeadRoom = 7,
			Centre = dread?.Centre ?? true,
			EndsInLine = dread?.InLine ?? true,
			Narrow = dread?.Narrow ?? true,
			Pack = dread?.Pack ?? true,
			Levels = levels,
			Square = true,
			ChoosePull = true,
			GroupMargin = levels && dread?.Levels.Margin is { } margin && double.IsFinite(margin) && margin > 0 ? margin : 0,
		};
		Separate(d, dread?.Separation);
		for (var i = 0; i < nodes.Length; i++)
		{
			var node = graph.Nodes[nodes[i]];
			d.NodeWidth[i] = node.Width;
			d.NodeHeight[i] = node.Height;
			d.NodeParent[i] = node.Group;
			d.NodeSpan[i] = Span(node, vertical: true);
			d.NodeSpanSideways[i] = Span(node, vertical: false);
		}

		// The levels layout's strip is room between a frame and its members, beyond the group's padding.
		var strip = levels && dread?.Levels.Strip is { } given && double.IsFinite(given) && given > 0 ? given : 0;
		for (var j = 0; j < graph.Groups.Count; j++)
		{
			var group = graph.Groups[j];
			d.GroupParent[j] = group.Group;
			d.GroupDirection[j] = group.Direction is { } direction ? (int)direction : DreadDirection.None;
			d.GroupPadTop[j] = group.Padding + strip;
			d.GroupPadRight[j] = group.Padding + strip;
			d.GroupPadBottom[j] = group.Padding + strip;
			d.GroupPadLeft[j] = group.Padding + strip;
			d.GroupTitleWidth[j] = group.LabelWidth;
			d.GroupTitleHeight[j] = group.LabelHeight;
		}

		for (var e = 0; e < edges.Length; e++)
		{
			var edge = graph.Edges[edges[e]];
			d.EdgeSource[e] = edge.Source >= 0 ? place[edge.Source] : graph.Nodes.Count + edge.SourceGroup;
			d.EdgeTarget[e] = edge.Target >= 0 ? place[edge.Target] : graph.Nodes.Count + edge.TargetGroup;
			d.EdgeMinLen[e] = edge.MinLength;
			d.EdgeHeads[e] = 1 | (edge.SourceMarker > 0 ? 2 : 0);
			d.EdgeStartMarker[e] = edge.SourceMarker;
			d.EdgeEndMarker[e] = edge.TargetMarker;
			foreach (var label in edge.Labels)
			{
				if (label.Width <= 0)
				{
					// An edge with no text has a label of no size, which takes no room.
					continue;
				}

				if (label.Placement == LayoutLabelPlacement.Center)
				{
					// The label is drawn in a tag, which is larger than its text by the patch.
					d.EdgeLabelWidth[e] = label.Width + Flowchart.EdgeLabelTag.PatchX;
					d.EdgeLabelHeight[e] = label.Height + Flowchart.EdgeLabelTag.PatchY;
				}
				else if (label.Placement == LayoutLabelPlacement.Tail)
				{
					d.EdgeStartLabelWidth[e] = label.Width;
					d.EdgeStartLabelHeight[e] = label.Height;
				}
				else
				{
					d.EdgeEndLabelWidth[e] = label.Width;
					d.EdgeEndLabelHeight[e] = label.Height;
				}
			}
		}

		var held = ports is null ? null : Hold(ports, nodes, edges, arena);
		Share(graph, edges, d, dread);
		scratch.Check = cancellationToken.CanBeCanceled ? new DreadCheck(cancellationToken.ThrowIfCancellationRequested) : null;
		try
		{
			DreadDiagramLayout.Run(d, scratch, held);
		}
		finally
		{
			buffers.Release();
		}

		cancellationToken.ThrowIfCancellationRequested();
		for (var i = 0; i < nodes.Length; i++)
		{
			graph.Nodes[nodes[i]].X = d.NodeX[i];
			graph.Nodes[nodes[i]].Y = d.NodeY[i];
		}

		for (var j = 0; j < graph.Groups.Count; j++)
		{
			var group = graph.Groups[j];
			group.X = d.GroupX[j];
			group.Y = d.GroupY[j];
			group.Width = d.GroupWidth[j];
			group.Height = d.GroupHeight[j];
		}

		for (var e = 0; e < edges.Length; e++)
		{
			var edge = graph.Edges[edges[e]];
			var route = d.EdgeRoute[e];
			edge.Points.Clear();
			for (var k = 0; k < route.Count; k += 3)
			{
				edge.Points.Add(new LayoutPoint(route.Values[k], route.Values[k + 1]));
			}

			foreach (var label in edge.Labels)
			{
				if (label.Placement == LayoutLabelPlacement.Center)
				{
					label.X = d.EdgeLabelX[e];
					label.Y = d.EdgeLabelY[e];
				}
				else if (label.Placement == LayoutLabelPlacement.Tail)
				{
					label.X = d.EdgeStartLabelX[e];
					label.Y = d.EdgeStartLabelY[e];
				}
				else
				{
					label.X = d.EdgeEndLabelX[e];
					label.Y = d.EdgeEndLabelY[e];
				}
			}
		}

		graph.Width = d.Width;
		graph.Height = d.Height;
	}

	private static DreadHeldEnds Hold(LayoutPorts ports, int[] nodes, int[] edges, DreadArena arena)
	{
		var (before, after) = (arena.Doubles(nodes.Length), arena.Doubles(nodes.Length));
		for (var i = 0; i < nodes.Length; i++)
		{
			before[i] = ports.RoomBefore[nodes[i]];
			after[i] = ports.RoomAfter[nodes[i]];
		}

		var (source, target) = (arena.Doubles(edges.Length), arena.Doubles(edges.Length));
		for (var e = 0; e < edges.Length; e++)
		{
			source[e] = ports.SourceAt[edges[e]];
			target[e] = ports.TargetAt[edges[e]];
		}

		return new DreadHeldEnds(before, after, source, target);
	}

	/// <summary>
	/// Gives every pair of lines side by side one separation: the ends on one side of a node, the edges that pass a
	/// rank, and the tracks of a gap. A side with too little room for it keeps its ends apart by what it has, as
	/// <see cref="DreadMetrics.Separate"/> says. This is our own, from the owner's comment of 2026-12-23 that a lane of
	/// separation left on each trace makes a drawing easy to follow.
	/// </summary>
	private static void Separate(DreadDiagram d, double? given)
	{
		var separation = given is { } value && double.IsFinite(value) && value >= 0 ? value : Separation;
		if (separation == 0)
		{
			return;
		}

		d.EdgeSpacing = separation;
		d.Metrics.Separate(separation);
	}

	/// <summary>The number <c>dread.compaction</c> lowers when the config's <c>dread.trunk</c> sets none.</summary>
	internal const int CompactionTrunk = 6;

	/// <summary>
	/// Marks the edges that share an end. The edges that leave one node with one line style and no label leave it as
	/// one line when there are as many as the config's <c>dread.trunk</c>, which <c>dread.compaction</c> lowers, down
	/// to 2 at 1. With <c>dread.joinTargets</c> two or more such edges that enter one node enter it as one line.
	/// Without <c>dread.trunk</c> and <c>dread.compaction</c> none share: the owner's picks of 2026-12-26 chose the
	/// drawing without a shared line in every pair that differed, and the owner then chose "Off by default".
	/// </summary>
	private static void Share(LayoutGraph graph, int[] edges, DreadDiagram d, DreadConfig? dread)
	{
		var trunk = dread?.Trunk is { } given && double.IsFinite(given) && given > 0 ? (int)given : 0;
		var compaction = dread?.Compaction is { } value && double.IsFinite(value) ? Math.Clamp(value, 0, 1) : 0;
		var from = trunk > 0 ? trunk : int.MaxValue;
		if (compaction > 0)
		{
			from = Math.Max(2, (int)Math.Ceiling((trunk > 0 ? trunk : CompactionTrunk) * (1 - compaction)));
		}

		var joins = dread?.JoinTargets ?? false;
		if (from == int.MaxValue && !joins)
		{
			return;
		}

		var leaving = new Dictionary<(int Node, int Line), int>();
		var entering = new Dictionary<(int Node, int Line), int>();
		for (var e = 0; e < edges.Length; e++)
		{
			var edge = graph.Edges[edges[e]];
			if (!Plain(edge))
			{
				continue;
			}

			if (edge.Source >= 0)
			{
				leaving[(edge.Source, edge.Line)] = leaving.GetValueOrDefault((edge.Source, edge.Line)) + 1;
			}

			if (edge.Target >= 0)
			{
				entering[(edge.Target, edge.Line)] = entering.GetValueOrDefault((edge.Target, edge.Line)) + 1;
			}
		}

		for (var e = 0; e < edges.Length; e++)
		{
			var edge = graph.Edges[edges[e]];
			if (!Plain(edge))
			{
				continue;
			}

			d.EdgeSourceShared[e] = edge.Source >= 0 && leaving[(edge.Source, edge.Line)] >= from;
			d.EdgeTargetShared[e] = joins && edge.Target >= 0 && entering[(edge.Target, edge.Line)] >= 2;
		}
	}

	// An edge that may share an end: one STM draws, between two different ends, with no label.
	private static bool Plain(LayoutEdge edge)
	{
		if (edge.Invisible || (edge.Source >= 0 && edge.Source == edge.Target))
		{
			return false;
		}

		foreach (var label in edge.Labels)
		{
			if (label.Width > 0)
			{
				return false;
			}
		}

		return true;
	}

	// The indexes of the graph's nodes, or of its edges, in the order the author declared them in. One whose place STM
	// does not give comes after every declared one, in the order of its index.
	private static int[] ByDeclared(int count, LayoutGraph graph, bool edges, DreadArena arena)
	{
		var keys = arena.Doubles(count);
		var order = arena.Ints(count);
		long undeclared = 0;
		for (var i = 0; i < count; i++)
		{
			undeclared = Math.Max(undeclared, (edges ? graph.Edges[i].Declared : graph.Nodes[i].Declared) + 1L);
		}

		for (var i = 0; i < count; i++)
		{
			var declared = edges ? graph.Edges[i].Declared : graph.Nodes[i].Declared;
			keys[i] = declared >= 0 ? declared : undeclared + i;
			order[i] = i;
		}

		// The sort keeps the order of the indexes among equal keys.
		DreadSort.StableByKey(order, 0, count, keys, arena.Ints(count));
		return order;
	}

	/// <summary>
	/// How much of the side its edges meet a node shares out between them: the part of its outline that lies on that
	/// side of its box, less <see cref="SideClear"/> at each end, taking the shorter of the two sides. It is 0 for a
	/// shape that meets its box at a point.
	/// </summary>
	internal static double Span(LayoutNode node, bool vertical)
	{
		var side = vertical ? node.Width : node.Height;
		if (node.Outline is { Count: > 0 } outline)
		{
			var first = double.PositiveInfinity;
			var last = double.NegativeInfinity;
			foreach (var point in outline)
			{
				var along = vertical ? point.Y : point.X;
				first = Math.Min(first, along);
				last = Math.Max(last, along);
			}

			side = Math.Min(Flat(outline, vertical, first), Flat(outline, vertical, last));
		}

		return Math.Max(0, side - (2 * SideClear));
	}

	// The length of the outline's part that lies on the side of its box at `at` along the flow.
	private static double Flat(IReadOnlyList<LayoutPoint> outline, bool vertical, double at)
	{
		var from = double.PositiveInfinity;
		var to = double.NegativeInfinity;
		foreach (var point in outline)
		{
			if (Math.Abs((vertical ? point.Y : point.X) - at) > 0.5)
			{
				continue;
			}

			var across = vertical ? point.X : point.Y;
			from = Math.Min(from, across);
			to = Math.Max(to, across);
		}

		return to >= from ? to - from : 0;
	}

	/// <summary>The engine's buffers, kept in a render's pooled <see cref="Layout.Dagre.DagreScratch"/>. They hold numbers alone, and the check of the layout under way.</summary>
	internal sealed class DreadBuffers : Layout.Dagre.IEngineScratch
	{
		public DreadScratch Scratch { get; } = new();

		// The scratch counts numbers of at most 8 bytes each, and the pool takes a slot for 64.
		public long Size => (Scratch.Size + 7) / 8;

		public bool HoldsNoGraph => Scratch.Check is null;

		public void Release() => Scratch.Check = null;
	}
}
