namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The layered path's item stage: an item for each node, a dummy item in every rank an edge passes, a segment between
/// each two items an edge joins in neighbouring ranks, a border item at each side of a band in every rank it spans, and
/// an item for each group that holds no node and lies in a band. Compaction lets edges of one tail and one line style
/// share their dummies, and so one line.
/// </summary>
/// <remarks>
/// <para>
/// It is the part of <c>LayeredLayout.Layout</c> in the research code of ipjohnson/SplashTheMusical#824 that follows the
/// ranks, up to the border items. A dummy in every rank an edge passes is the virtual node of section 3 of Gansner,
/// Koutsofios, North and Vo, "A technique for drawing directed graphs", IEEE Transactions on Software Engineering 19(3),
/// 1993, which makes every edge join neighbouring ranks. The border items are the research code's way to keep a group's
/// frame clear, the aim of Sander, "Layout of compound directed graphs", Technical Report A/03/96, Universität des
/// Saarlandes, 1996, and are not taken from that report. Compaction is the research code's own.
/// </para>
/// <para>
/// The rest is our own. A dummy lies in the deepest band of its edge's head that spans its rank, below the band that
/// holds both ends, or else in the deepest such band of its tail, or else in the band that holds both ends, which is
/// the research code's choice when no group is nested. A border item is as broad as the research code makes it, or
/// broader when the group's padding, and in a graph whose ranks run across the page its title above, need more room
/// between the frame and the band's items. A group that holds no node and lies in a band is an item of its frame's
/// size in the band's first rank, keyed past every node so it starts at the end of its list.
/// </para>
/// <para>
/// An edge's label at its head and at its tail sit beside its last and its first segment, and those segments carry their
/// sizes, so the later stages keep room for them. This is our own.
/// </para>
/// <para>
/// Compaction. Edges of one tail and one line style that pass the same ranks may share one dummy in each of them, and
/// part where the first of them ends. An edge joins when it would share at least a least number of ranks. At compaction
/// 1 that number is one rank, at lower values it rises toward the longest shared run in the graph, and at 0 no edge
/// joins. When frames are kept clear, an edge parts from the shared dummies at the first that lies in a band that holds
/// neither of its ends, and goes on with dummies of its own, which is our own. Either way the stage counts such edges in
/// <see cref="DreadScratch.Unfit"/>.
/// </para>
/// <para>
/// The research code keys its counts and its shared dummies by tail, line style and rank in dictionaries. Here the edges
/// of one tail and line style are a share, named by its first edge, whose ranks after the tail are a run of
/// <see cref="DreadScratch.Passing"/> and <see cref="DreadScratch.TrunkSegment"/>. A joined edge meets the shared dummies
/// in the ranks right after its tail, and meets them from the dummy before, so the segment into a shared dummy is the one
/// its first edge made, which the research code also finds.
/// </para>
/// </remarks>
internal static class DreadItems
{
	/// <summary>The breadth of the border item at the start of a band, which the research code gives it.</summary>
	private const double TopBorderBreadth = 34;

	/// <summary>The breadth of the border item at the end of a band, which the research code gives it.</summary>
	private const double BottomBorderBreadth = 12;

	/// <summary>The key of the item of a group that holds no node, past every node's, so it starts at the end of its band.</summary>
	private const double EmptyKey = 4e9;

	/// <summary>
	/// Makes the items and segments of the ranks the rank stage left in <paramref name="scratch"/>. Throws
	/// <see cref="DreadTooLargeException"/>, before it allocates for them, when the graph would make more items or more
	/// slots of the groups' tables of borders than <see cref="DreadOptions.MostItems"/>.
	/// </summary>
	public static void Run(DreadInput input, DreadScratch scratch, DreadOptions options)
	{
		var n = input.NodeCount;
		var m = input.EdgeCount;
		var bands = scratch.BandCount;
		var ranks = scratch.RankCount;
		var rank = scratch.NodeRank;
		var tail = scratch.EdgeTail;
		var head = scratch.EdgeHead;
		var skipped = scratch.EdgeSkipped;
		var horizontal = input.Direction == DreadDirection.LeftToRight || input.Direction == DreadDirection.RightToLeft;

		// Each edge has a segment for each rank it crosses, and each band two border items in each of its ranks. The
		// counts are longs, so a graph too large for an int's count is refused and not wrapped.
		long counted = n;
		for (var e = 0; e < m; e++)
		{
			scratch.Check.Tick();
			if (!skipped[e])
			{
				counted += rank[head[e]] - rank[tail[e]] - 1;
			}
		}

		for (var b = 0; b < bands; b++)
		{
			counted += 2L * (scratch.BandLast[b] - scratch.BandFirst[b] + 1);
		}

		var empties = 0;
		for (var g = 0; g < input.GroupCount; g++)
		{
			scratch.Check.Tick();
			empties += IsEmptyInBand(input, scratch, g) ? 1 : 0;
		}

		counted += empties;
		if (counted > options.MostItems)
		{
			throw new DreadTooLargeException("items", counted, options.MostItems);
		}

		var slots = (long)ranks * bands;
		if (slots > options.MostItems)
		{
			throw new DreadTooLargeException("slots of the groups' borders", slots, options.MostItems);
		}

		scratch.ChainStart = DreadScratch.Ints(scratch.ChainStart, m + 1);
		var chainStart = scratch.ChainStart;
		var segments = 0;
		var dummies = 0;
		for (var e = 0; e < m; e++)
		{
			scratch.Check.Tick();
			chainStart[e] = segments;
			if (!skipped[e])
			{
				segments += rank[head[e]] - rank[tail[e]];
				dummies += rank[head[e]] - rank[tail[e]] - 1;
			}
		}

		chainStart[m] = segments;
		var borders = 0;
		for (var b = 0; b < bands; b++)
		{
			borders += 2 * (scratch.BandLast[b] - scratch.BandFirst[b] + 1);
		}

		var most = n + dummies + borders + empties;
		scratch.NodeItem = DreadScratch.Ints(scratch.NodeItem, n);
		scratch.ItemKind = DreadScratch.Ints(scratch.ItemKind, most);
		scratch.ItemNode = DreadScratch.Ints(scratch.ItemNode, most);
		scratch.ItemBand = DreadScratch.Ints(scratch.ItemBand, most);
		scratch.ItemRank = DreadScratch.Ints(scratch.ItemRank, most);
		scratch.ItemKey = DreadScratch.Doubles(scratch.ItemKey, most);
		scratch.ItemBreadth = DreadScratch.Doubles(scratch.ItemBreadth, most);
		scratch.SegmentFrom = DreadScratch.Ints(scratch.SegmentFrom, segments);
		scratch.SegmentTo = DreadScratch.Ints(scratch.SegmentTo, segments);
		scratch.SegmentEdge = DreadScratch.Ints(scratch.SegmentEdge, segments);
		scratch.SegmentLabelBreadth = DreadScratch.Doubles(scratch.SegmentLabelBreadth, segments);
		scratch.SegmentLabelDepth = DreadScratch.Doubles(scratch.SegmentLabelDepth, segments);
		scratch.SegmentNearFromBreadth = DreadScratch.Doubles(scratch.SegmentNearFromBreadth, segments);
		scratch.SegmentNearFromDepth = DreadScratch.Doubles(scratch.SegmentNearFromDepth, segments);
		scratch.SegmentNearToBreadth = DreadScratch.Doubles(scratch.SegmentNearToBreadth, segments);
		scratch.SegmentNearToDepth = DreadScratch.Doubles(scratch.SegmentNearToDepth, segments);
		scratch.SegmentFromMarker = DreadScratch.Doubles(scratch.SegmentFromMarker, segments);
		scratch.SegmentToMarker = DreadScratch.Doubles(scratch.SegmentToMarker, segments);
		scratch.Chain = DreadScratch.Ints(scratch.Chain, segments);
		scratch.EdgeJoined = DreadScratch.Bools(scratch.EdgeJoined, m);
		scratch.BorderTop = DreadScratch.Ints(scratch.BorderTop, ranks * bands);
		scratch.BorderBottom = DreadScratch.Ints(scratch.BorderBottom, ranks * bands);
		scratch.ItemCount = 0;
		scratch.SegmentCount = 0;
		scratch.Unfit = 0;

		for (var v = 0; v < n; v++)
		{
			scratch.NodeItem[v] = AddItem(
				scratch,
				DreadItemKind.Node,
				v,
				scratch.NodeBand[v],
				rank[v],
				scratch.NodeKey[v],
				horizontal ? input.NodeHeight[v] : input.NodeWidth[v]);
		}

		var leastRun = Compaction(input, scratch);
		var share = scratch.EdgeShare;
		var trunk = scratch.TrunkSegment;
		var band = scratch.NodeBand;
		for (var e = 0; e < m; e++)
		{
			scratch.Check.Tick();
			scratch.EdgeJoined[e] = false;
			if (skipped[e])
			{
				continue;
			}

			var a = tail[e];
			var b = head[e];
			var common = Common(scratch, band[a], band[b]);
			var at = chainStart[e];
			var run = scratch.ShareStart[share[e]];
			var previous = scratch.NodeItem[a];
			var joined = scratch.EdgeSharedRun[e] >= leastRun;
			var parted = false;
			scratch.EdgeJoined[e] = joined;
			for (var r = rank[a] + 1; r < rank[b]; r++)
			{
				// A passing edge runs inside the deepest band of its head that the rank is one of, below the band that
				// holds both its ends, or else of its tail, or else inside the band that holds both ends.
				var inside = Deepest(scratch, band[b], common, r);
				inside = inside >= 0 ? inside : Deepest(scratch, band[a], common, r);
				inside = inside >= 0 ? inside : common;
				var k = run + r - rank[a] - 1;
				if (joined && !parted && trunk[k] >= 0 && !Fits(scratch, scratch.ItemBand[scratch.SegmentTo[trunk[k]]], band[a], band[b]))
				{
					// The shared dummy lies in a band that holds neither end of this edge, so the edge parts here when
					// frames are kept clear.
					scratch.Unfit++;
					parted = scratch.ClearFrames;
				}

				if (joined && !parted && trunk[k] >= 0)
				{
					scratch.Chain[at++] = trunk[k];
					previous = scratch.SegmentTo[trunk[k]];
					continue;
				}

				var dummy = AddItem(scratch, DreadItemKind.Dummy, -1, inside, r, scratch.NodeKey[a] + 0.001 * (1 + e), input.Pitch);
				var link = AddSegment(scratch, previous, dummy, e, 0, 0);
				scratch.Chain[at++] = link;
				if (joined && !parted)
				{
					trunk[k] = link;
				}

				previous = dummy;
			}

			var label = e * DreadInput.LabelSlots + DreadInput.CentreLabel;
			var shown = input.LabelShown[label];
			var width = shown ? input.LabelWidth[label] : 0;
			var height = shown ? input.LabelHeight[label] : 0;
			scratch.Chain[at] = AddSegment(scratch, previous, scratch.NodeItem[b], e, horizontal ? height : width, horizontal ? width : height);
			Near(input, scratch, e, horizontal);
		}

		for (var r = 0; r < ranks; r++)
		{
			for (var b = 0; b < bands; b++)
			{
				var slot = r * bands + b;
				if (Spans(scratch, b, r))
				{
					var g = scratch.BandGroup[b];
					var padding = input.GroupPadding[g];
					var title = horizontal ? input.GroupTitleHeight[g] : 0;
					var top = Math.Max(TopBorderBreadth, padding + title - DreadCross.BorderGap);
					var bottom = Math.Max(BottomBorderBreadth, padding - DreadCross.BorderGap);
					scratch.BorderTop[slot] = AddItem(scratch, DreadItemKind.Top, -1, b, r, 0, top);
					scratch.BorderBottom[slot] = AddItem(scratch, DreadItemKind.Bottom, -1, b, r, 0, bottom);
				}
				else
				{
					scratch.BorderTop[slot] = -1;
					scratch.BorderBottom[slot] = -1;
				}
			}
		}

		for (var g = 0; g < input.GroupCount; g++)
		{
			scratch.Check.Tick();
			if (IsEmptyInBand(input, scratch, g))
			{
				var b = scratch.GroupBand[input.GroupParent[g]];
				AddItem(scratch, DreadItemKind.Group, g, b, scratch.BandFirst[b], EmptyKey + g, horizontal ? scratch.EmptyHeight[g] : scratch.EmptyWidth[g]);
			}
		}

		LinkItems(scratch);
	}

	/// <summary>
	/// Gives the first segment of edge <paramref name="e"/> the size of the label at its tail in the ranks and the length
	/// of the marker there, and its last segment the size of the label at its head in the ranks and the length of the
	/// marker there, which are its source's and target's, or the other way round for an edge the cycle stage turned. A
	/// segment that compaction shares keeps the larger.
	/// </summary>
	private static void Near(DreadInput input, DreadScratch scratch, int e, bool horizontal)
	{
		var turned = scratch.EdgeTurned[e];
		var first = scratch.Chain[scratch.ChainStart[e]];
		var last = scratch.Chain[scratch.ChainStart[e + 1] - 1];
		var from = e * DreadInput.LabelSlots + (turned ? DreadInput.HeadLabel : DreadInput.TailLabel);
		var to = e * DreadInput.LabelSlots + (turned ? DreadInput.TailLabel : DreadInput.HeadLabel);
		var fromMarker = turned ? input.EdgeTargetMarker[e] : input.EdgeSourceMarker[e];
		var toMarker = turned ? input.EdgeSourceMarker[e] : input.EdgeTargetMarker[e];
		scratch.SegmentFromMarker[first] = Math.Max(scratch.SegmentFromMarker[first], fromMarker);
		scratch.SegmentToMarker[last] = Math.Max(scratch.SegmentToMarker[last], toMarker);
		if (input.LabelShown[from])
		{
			scratch.SegmentNearFromBreadth[first] = Math.Max(scratch.SegmentNearFromBreadth[first], horizontal ? input.LabelHeight[from] : input.LabelWidth[from]);
			scratch.SegmentNearFromDepth[first] = Math.Max(scratch.SegmentNearFromDepth[first], horizontal ? input.LabelWidth[from] : input.LabelHeight[from]);
		}

		if (input.LabelShown[to])
		{
			scratch.SegmentNearToBreadth[last] = Math.Max(scratch.SegmentNearToBreadth[last], horizontal ? input.LabelHeight[to] : input.LabelWidth[to]);
			scratch.SegmentNearToDepth[last] = Math.Max(scratch.SegmentNearToDepth[last], horizontal ? input.LabelWidth[to] : input.LabelHeight[to]);
		}
	}

	/// <summary>Whether group <paramref name="g"/> holds no node and its parent is a band, so it is an item of that band.</summary>
	public static bool IsEmptyInBand(DreadInput input, DreadScratch scratch, int g)
	{
		var parent = input.GroupParent[g];
		return scratch.GroupBand[g] < 0 && parent >= 0 && scratch.GroupBand[parent] >= 0;
	}

	/// <summary>The deepest band that holds both <paramref name="x"/> and <paramref name="y"/>, or -1.</summary>
	private static int Common(DreadScratch scratch, int x, int y)
	{
		for (var p = x; p >= 0; p = scratch.BandParent[p])
		{
			for (var q = y; q >= 0; q = scratch.BandParent[q])
			{
				scratch.Check.Tick();
				if (p == q)
				{
					return p;
				}
			}
		}

		return -1;
	}

	/// <summary>
	/// Whether a dummy in band <paramref name="dummy"/> may carry an edge whose ends lie in bands
	/// <paramref name="tail"/> and <paramref name="head"/>: it lies in no band, or in one that holds an end.
	/// </summary>
	private static bool Fits(DreadScratch scratch, int dummy, int tail, int head) =>
		dummy < 0 || DreadCost.Holds(scratch, dummy, tail) || DreadCost.Holds(scratch, dummy, head);

	/// <summary>
	/// The deepest of <paramref name="band"/> and the bands that hold it, up to and not counting <paramref name="stop"/>,
	/// that spans rank <paramref name="r"/>, or -1.
	/// </summary>
	private static int Deepest(DreadScratch scratch, int band, int stop, int r)
	{
		for (var b = band; b >= 0 && b != stop; b = scratch.BandParent[b])
		{
			scratch.Check.Tick();
			if (Spans(scratch, b, r))
			{
				return b;
			}
		}

		return -1;
	}

	/// <summary>
	/// Counts, for each edge, the ranks it passes that another edge of its tail and line style passes too, and gives the
	/// least such count an edge needs to join, which is <see cref="int.MaxValue"/> at compaction 0. It leaves each edge's
	/// share in <see cref="DreadScratch.EdgeShare"/>, its count in <see cref="DreadScratch.EdgeSharedRun"/>, and no shared
	/// dummy in <see cref="DreadScratch.TrunkSegment"/>.
	/// </summary>
	private static int Compaction(DreadInput input, DreadScratch scratch)
	{
		var n = input.NodeCount;
		var m = input.EdgeCount;
		var rank = scratch.NodeRank;
		var tail = scratch.EdgeTail;
		var head = scratch.EdgeHead;
		var line = input.EdgeLine;
		var tailStart = scratch.TailStart;
		var tailEdges = scratch.TailEdges;
		scratch.EdgeShare = DreadScratch.Ints(scratch.EdgeShare, m);
		scratch.EdgeSharedRun = DreadScratch.Ints(scratch.EdgeSharedRun, m);
		scratch.ShareStart = DreadScratch.Ints(scratch.ShareStart, m);
		var share = scratch.EdgeShare;
		var sharedRun = scratch.EdgeSharedRun;
		var shareStart = scratch.ShareStart;

		// The share of an edge is the first edge of its tail and line style. Its run holds the ranks its longest edge
		// passes, and the longest length is kept in the count until the run's place is known.
		for (var v = 0; v < n; v++)
		{
			for (var t = tailStart[v]; t < tailStart[v + 1]; t++)
			{
				scratch.Check.Tick();
				var e = tailEdges[t];
				share[e] = e;
				sharedRun[e] = 0;
				for (var f = tailStart[v]; f < t; f++)
				{
					if (line[tailEdges[f]] == line[e])
					{
						share[e] = tailEdges[f];
						break;
					}
				}
			}
		}

		for (var e = 0; e < m; e++)
		{
			scratch.Check.Tick();
			if (!scratch.EdgeSkipped[e])
			{
				sharedRun[share[e]] = Math.Max(sharedRun[share[e]], rank[head[e]] - rank[tail[e]] - 1);
			}
		}

		var total = 0;
		for (var e = 0; e < m; e++)
		{
			scratch.Check.Tick();
			if (!scratch.EdgeSkipped[e] && share[e] == e)
			{
				shareStart[e] = total;
				total += sharedRun[e];
			}
		}

		scratch.Passing = DreadScratch.Ints(scratch.Passing, total);
		scratch.TrunkSegment = DreadScratch.Ints(scratch.TrunkSegment, total);
		var passing = scratch.Passing;
		Array.Clear(passing, 0, total);
		Array.Fill(scratch.TrunkSegment, -1, 0, total);
		for (var e = 0; e < m; e++)
		{
			scratch.Check.Tick();
			if (!scratch.EdgeSkipped[e])
			{
				var run = shareStart[share[e]];
				for (var r = rank[tail[e]] + 1; r < rank[head[e]]; r++)
				{
					passing[run + r - rank[tail[e]] - 1]++;
				}
			}
		}

		var longestRun = 0;
		for (var e = 0; e < m; e++)
		{
			scratch.Check.Tick();
			if (scratch.EdgeSkipped[e])
			{
				continue;
			}

			var run = shareStart[share[e]];
			var shared = 0;
			for (var r = rank[tail[e]] + 1; r < rank[head[e]]; r++)
			{
				shared += passing[run + r - rank[tail[e]] - 1] > 1 ? 1 : 0;
			}

			sharedRun[e] = shared;
			longestRun = Math.Max(longestRun, shared);
		}

		var compaction = input.Compaction;
		return compaction <= 0 ? int.MaxValue : 1 + (int)Math.Ceiling((1 - Math.Min(compaction, 1)) * Math.Max(longestRun - 1, 0));
	}

	/// <summary>Fills each item's segments in and out, in the order of the segments' index.</summary>
	private static void LinkItems(DreadScratch scratch)
	{
		var items = scratch.ItemCount;
		var segments = scratch.SegmentCount;
		scratch.ItemInStart = DreadScratch.Ints(scratch.ItemInStart, items + 1);
		scratch.ItemOutStart = DreadScratch.Ints(scratch.ItemOutStart, items + 1);
		scratch.ItemIn = DreadScratch.Ints(scratch.ItemIn, segments);
		scratch.ItemOut = DreadScratch.Ints(scratch.ItemOut, segments);
		var inStart = scratch.ItemInStart;
		var outStart = scratch.ItemOutStart;
		Array.Clear(inStart, 0, items + 1);
		Array.Clear(outStart, 0, items + 1);
		for (var s = 0; s < segments; s++)
		{
			scratch.Check.Tick();
			outStart[scratch.SegmentFrom[s] + 1]++;
			inStart[scratch.SegmentTo[s] + 1]++;
		}

		for (var i = 0; i < items; i++)
		{
			outStart[i + 1] += outStart[i];
			inStart[i + 1] += inStart[i];
		}

		// The starts count on while they place each segment, and step back one item after.
		for (var s = 0; s < segments; s++)
		{
			scratch.Check.Tick();
			scratch.ItemOut[outStart[scratch.SegmentFrom[s]]++] = s;
			scratch.ItemIn[inStart[scratch.SegmentTo[s]]++] = s;
		}

		for (var i = items; i > 0; i--)
		{
			outStart[i] = outStart[i - 1];
			inStart[i] = inStart[i - 1];
		}

		outStart[0] = 0;
		inStart[0] = 0;
	}

	private static bool Spans(DreadScratch scratch, int band, int r) =>
		band >= 0 && r >= scratch.BandFirst[band] && r <= scratch.BandLast[band];

	private static int AddItem(DreadScratch scratch, int kind, int node, int band, int r, double key, double breadth)
	{
		var i = scratch.ItemCount;
		scratch.ItemKind[i] = kind;
		scratch.ItemNode[i] = node;
		scratch.ItemBand[i] = band;
		scratch.ItemRank[i] = r;
		scratch.ItemKey[i] = key;
		scratch.ItemBreadth[i] = breadth;
		scratch.ItemCount = i + 1;
		return i;
	}

	private static int AddSegment(DreadScratch scratch, int from, int to, int edge, double labelBreadth, double labelDepth)
	{
		var s = scratch.SegmentCount;
		scratch.SegmentFrom[s] = from;
		scratch.SegmentTo[s] = to;
		scratch.SegmentEdge[s] = edge;
		scratch.SegmentLabelBreadth[s] = labelBreadth;
		scratch.SegmentLabelDepth[s] = labelDepth;
		scratch.SegmentNearFromBreadth[s] = 0;
		scratch.SegmentNearFromDepth[s] = 0;
		scratch.SegmentNearToBreadth[s] = 0;
		scratch.SegmentNearToDepth[s] = 0;
		scratch.SegmentFromMarker[s] = 0;
		scratch.SegmentToMarker[s] = 0;
		scratch.SegmentCount = s + 1;
		return s;
	}
}
