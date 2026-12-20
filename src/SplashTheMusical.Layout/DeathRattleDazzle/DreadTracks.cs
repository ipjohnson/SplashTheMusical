namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The layered path's flow coordinates and tracks. A rank is as deep as its deepest node. The channel after it holds a
/// track for each jog that would otherwise share a line with an overlapping one, and then room for the labels of the
/// edges that end in the next rank. A channel widens where the frames that end before it or start after it need more
/// room than half the rank gap, so a frame reaches no track and no frame of another rank.
/// </summary>
/// <remarks>
/// <para>
/// It is the part of <c>LayeredLayout.Layout</c> in the research code of ipjohnson/SplashTheMusical#824 from the comment
/// that begins "Flow coordinates" up to the routes. A jog is the run across the flow that a segment makes between two
/// ranks when its ends do not line up. Giving each jog a track that no overlapping jog shares is the channel
/// assignment of Hashimoto and Stevens, "Wire routing by optimizing channel assignment within large apertures",
/// Proceedings of the 8th Design Automation Workshop, 1971, which puts wire segments, taken as intervals, in the fewest
/// channels with no two overlapping in one, and which later work calls the left-edge algorithm. The room for frames is
/// our own. A channel keeps the research code's size while every frame beside it
/// keeps no more than half the rank gap less <see cref="FrameGap"/> beyond its nodes, as the research code's 16 does.
/// </para>
/// <para>
/// A channel also keeps room before its tracks for the labels at the tails of the edges that leave its rank, and its
/// label zone holds the labels at their heads, which sit beside their traces. A rank is as deep as the labels of its
/// nodes' self loops. These are our own, and a graph with no such label keeps the research code's channels.
/// </para>
/// <para>
/// Each zone also holds the marker at the end its labels sit by, from <see cref="DreadInput.EdgeSourceMarker"/> and
/// <see cref="DreadInput.EdgeTargetMarker"/>, so <see cref="DreadRoutes"/> can leave a label lift between a label and
/// the marker. A label zone is deep enough too that a label on a segment that starts at a node keeps a label lift
/// beyond the marker there. This is our own, and a graph with no marker keeps the channels it had without it while its
/// rank gap is at least 12.
/// </para>
/// <para>
/// The order in which jogs take tracks is the research code's own. Of two jogs that go up, the upper takes the earlier
/// track, and of two that go down, the lower does, which keeps two edges that do not swap sides from crossing in the
/// channel. The branches that leave one shared dummy are one net and take one track together. A net that leaves a line
/// turns off before a net that arrives on the same line comes in, or the two would share a stretch of it.
/// </para>
/// <para>
/// The research code keeps its nets in a list of tuples and finds a net by a scan of its keys. Here a net is an index
/// with its jogs in a linked run of <see cref="DreadScratch.NextJog"/>, a shared dummy finds its net through
/// <see cref="DreadScratch.ItemNet"/>, and the order of the nets is <see cref="DreadScratch.NetOrder"/>. The jogs are
/// sorted by <see cref="DreadSort"/> as .NET sorts them, and a jog that goes down is sorted by its negated place, which
/// orders it as the research code's reversed comparison does.
/// </para>
/// <para>
/// The research code orders the nets with no limit, and on a dense graph that order takes time that grows faster than
/// the square of a channel's nets. Here the nets stop moving once the layout has compared
/// <see cref="DreadOptions.NetChecks"/> pairs of jogs, a limit of our own under which every diagram of up to 100 nodes
/// of the research data set keeps its coordinates.
/// </para>
/// </remarks>
internal static class DreadTracks
{
	/// <summary>How far the two ends of a segment may lie apart across the flow and still count as one line.</summary>
	private const double Straight = 1e-6;

	/// <summary>The room a label's channel keeps beyond the label's depth.</summary>
	private const double LabelRoom = 8;

	/// <summary>The room between a rank and the label at the tail of an edge that leaves it.</summary>
	public const double LabelLift = 10;

	/// <summary>The least room between a frame and a track, or the frame of a group of the next rank. It is our own.</summary>
	private const double FrameGap = 4;

	// Shared with the final routing pass. On each side of a centred label, leave room
	// for the turn and for a straight run long enough to hold either edge's marker.
	public const double PairHalfBreadth = 14;
	public const double PairMinSpare = 32;
	public const double PairTurn = 22;
	public const double PairLabelGap = 14;
	public const double PairMarkerGap = 4;

	public static void Run(DreadInput input, DreadScratch scratch, DreadOptions options)
	{
		var n = input.NodeCount;
		var ranks = scratch.RankCount;
		var segments = scratch.SegmentCount;
		var items = scratch.ItemCount;
		var pitch = input.Pitch;
		var rankGap = input.RankGap;
		var rank = scratch.NodeRank;
		var netLimit = options.NetChecks(items);
		scratch.NetChecks = 0;
		scratch.LevelDepth = DreadScratch.Doubles(scratch.LevelDepth, ranks);
		scratch.LevelStart = DreadScratch.Doubles(scratch.LevelStart, ranks);
		scratch.TrackBase = DreadScratch.Doubles(scratch.TrackBase, ranks);
		scratch.SegmentTrack = DreadScratch.Ints(scratch.SegmentTrack, segments);
		scratch.Jogs = DreadScratch.Ints(scratch.Jogs, segments);
		scratch.NetLow = DreadScratch.Doubles(scratch.NetLow, segments);
		scratch.NetHigh = DreadScratch.Doubles(scratch.NetHigh, segments);
		scratch.NetFirst = DreadScratch.Ints(scratch.NetFirst, segments);
		scratch.NetLast = DreadScratch.Ints(scratch.NetLast, segments);
		scratch.NextJog = DreadScratch.Ints(scratch.NextJog, segments);
		scratch.NetOrder = DreadScratch.Ints(scratch.NetOrder, segments);
		scratch.NetTrack = DreadScratch.Ints(scratch.NetTrack, segments);
		scratch.ItemNet = DreadScratch.Ints(scratch.ItemNet, items);
		scratch.SortBlocks = DreadScratch.Ints(scratch.SortBlocks, segments);
		scratch.SortKeys = DreadScratch.Doubles(scratch.SortKeys, segments);
		var levelDepth = scratch.LevelDepth;
		var levelStart = scratch.LevelStart;
		var track = scratch.SegmentTrack;
		Array.Clear(levelDepth, 0, ranks);
		Array.Clear(levelStart, 0, ranks);
		Array.Clear(scratch.TrackBase, 0, ranks);
		Array.Fill(track, -1, 0, segments);
		Array.Fill(scratch.ItemNet, -1, 0, items);
		for (var v = 0; v < n; v++)
		{
			levelDepth[rank[v]] = Math.Max(levelDepth[rank[v]], Depth(input, v));
		}

		for (var i = 0; i < items; i++)
		{
			scratch.Check.Tick();
			if (scratch.ItemKind[i] == DreadItemKind.Group)
			{
				var r = scratch.ItemRank[i];
				levelDepth[r] = Math.Max(levelDepth[r], GroupDepth(input, scratch, scratch.ItemNode[i]));
			}
		}

		LoopDepths(input, scratch);
		Rooms(input, scratch);

		for (var r = 0; r + 1 < ranks; r++)
		{
			scratch.Check.Tick();
			var labelZone = 0.0;
			var tailZone = 0.0;
			var reach = 0.0;
			for (var x = scratch.RankSegmentStart[r]; x < scratch.RankSegmentStart[r + 1]; x++)
			{
				scratch.Check.Tick();
				var s = scratch.RankSegments[x];
				var depth = Math.Max(scratch.SegmentLabelDepth[s], scratch.SegmentNearToDepth[s]);
				labelZone = Math.Max(labelZone, depth > 0 ? depth + scratch.SegmentToMarker[s] + LabelRoom : 0);
				reach = Math.Max(reach, depth > 0 ? depth + scratch.SegmentToMarker[s] + 2 * LabelLift + scratch.SegmentFromMarker[s] : 0);
				if (options.ReservePairSpace && scratch.SegmentLabelDepth[s] > 0 && scratch.EdgeTurned[scratch.SegmentEdge[s]])
				{
					reach = Math.Max(reach, PairReach(input, scratch, s));
				}

				var tail = scratch.SegmentNearFromDepth[s];
				tailZone = Math.Max(tailZone, tail > 0 ? tail + scratch.SegmentFromMarker[s] + LabelLift + LabelRoom : 0);
			}

			var jogs = SortJogs(scratch, r, true, 0);
			jogs = SortJogs(scratch, r, false, jogs);
			MakeNets(scratch, jogs);
			OrderNets(scratch, pitch, netLimit);
			var tracks = AssignTracks(scratch, pitch);
			var after = Math.Max(0, scratch.RankRoomAfter[r] + FrameGap - rankGap / 2);
			var before = Math.Max(0, scratch.RankRoomBefore[r + 1] + FrameGap - rankGap / 2);

			// A label at the end of a segment that starts at a node keeps a label lift beyond the marker there too.
			labelZone = Math.Max(labelZone, reach - rankGap - Math.Max(tracks - 1, 0) * pitch - after - before - tailZone);
			scratch.TrackBase[r] = levelStart[r] + levelDepth[r] + rankGap / 2 + after + tailZone;
			levelStart[r + 1] = levelStart[r] + levelDepth[r] + rankGap + Math.Max(tracks - 1, 0) * pitch + labelZone + after + before + tailZone;
		}

		EndRoom(input, scratch);
	}

	// Cycle breaking puts a reply beside its request. The ordinary label zone only counts
	// the marker at the far end, so it can be too short when the reply has the wider label.
	// Use the existing incidence lists to check that this pair alone occupies both faces.
	private static double PairReach(DreadInput input, DreadScratch scratch, int reply)
	{
		var from = scratch.SegmentFrom[reply];
		var to = scratch.SegmentTo[reply];
		var first = scratch.ItemOutStart[from];
		if (scratch.ItemKind[from] != DreadItemKind.Node || scratch.ItemKind[to] != DreadItemKind.Node
			|| scratch.ItemOutStart[from + 1] - first != 2 || scratch.ItemInStart[to + 1] - scratch.ItemInStart[to] != 2
			|| Math.Abs(DreadCross.Centre(scratch, from) - DreadCross.Centre(scratch, to)) >= 0.01)
		{
			return 0;
		}

		var request = scratch.ItemOut[first] == reply ? scratch.ItemOut[first + 1] : scratch.ItemOut[first];
		if (scratch.SegmentTo[request] != to || scratch.EdgeTurned[scratch.SegmentEdge[request]] || scratch.SegmentLabelDepth[request] <= 0)
		{
			return 0;
		}

		var horizontal = input.Direction == DreadDirection.LeftToRight || input.Direction == DreadDirection.RightToLeft;
		var breadth = horizontal ? input.NodeHeight : input.NodeWidth;
		if (Math.Min(breadth[scratch.ItemNode[from]], breadth[scratch.ItemNode[to]]) < 2 * PairHalfBreadth)
		{
			return 0;
		}

		var marker = Math.Max(Math.Max(scratch.SegmentFromMarker[request], scratch.SegmentToMarker[request]),
			Math.Max(scratch.SegmentFromMarker[reply], scratch.SegmentToMarker[reply]));
		var run = marker + PairMarkerGap;
		if (run > PairTurn)
		{
			return 0;
		}

		// A deeper neighbour in either rank already contributes space between these two faces.
		var inset = (scratch.LevelDepth[scratch.ItemRank[from]] - Depth(input, scratch.ItemNode[from])
			+ scratch.LevelDepth[scratch.ItemRank[to]] - Depth(input, scratch.ItemNode[to])) / 2;
		var label = Math.Max(scratch.SegmentLabelDepth[request], scratch.SegmentLabelDepth[reply]);
		return label + 2 * Math.Max(PairMinSpare, run + PairLabelGap) - inset;
	}

	/// <summary>
	/// Deepens each rank to hold the labels of its nodes' self loops, which sit beside their node at its centre along the
	/// ranks, so no such label reaches a channel.
	/// </summary>
	private static void LoopDepths(DreadInput input, DreadScratch scratch)
	{
		var horizontal = input.Direction == DreadDirection.LeftToRight || input.Direction == DreadDirection.RightToLeft;
		for (var e = 0; e < input.EdgeCount; e++)
		{
			scratch.Check.Tick();
			var v = input.EdgeSource[e];
			if (v < 0 || v != input.EdgeTarget[e] || scratch.EdgeFrameLoop[e] >= 0)
			{
				continue;
			}

			var r = scratch.NodeRank[v];
			for (var slot = 0; slot < DreadInput.LabelSlots; slot++)
			{
				var label = e * DreadInput.LabelSlots + slot;
				if (input.LabelShown[label])
				{
					scratch.LevelDepth[r] = Math.Max(scratch.LevelDepth[r], horizontal ? input.LabelWidth[label] : input.LabelHeight[label]);
				}
			}
		}
	}

	/// <summary>
	/// Counts the edges inside each rank in <see cref="DreadScratch.RankFlats"/>, which <see cref="DreadRoutes"/> runs in
	/// the half of the rank gap after their rank, and gives the drawing that half beyond its last rank when an edge lies
	/// inside the last rank.
	/// </summary>
	private static void EndRoom(DreadInput input, DreadScratch scratch)
	{
		var ranks = scratch.RankCount;
		scratch.RankFlats = DreadScratch.Ints(scratch.RankFlats, ranks);
		Array.Clear(scratch.RankFlats, 0, ranks);
		scratch.EndRoom = 0;
		for (var e = 0; e < input.EdgeCount; e++)
		{
			scratch.Check.Tick();
			if (IsFlat(input, scratch, e))
			{
				var r = scratch.NodeRank[input.EdgeSource[e]];
				scratch.RankFlats[r]++;
				if (r == ranks - 1)
				{
					scratch.EndRoom = input.RankGap / 2;
				}
			}
		}
	}

	/// <summary>Whether edge <paramref name="e"/> joins two nodes of one class, so it lies inside their rank.</summary>
	public static bool IsFlat(DreadInput input, DreadScratch scratch, int e)
	{
		var from = input.EdgeSource[e];
		var to = input.EdgeTarget[e];
		return from >= 0 && to >= 0 && from != to && scratch.NodeClass[from] == scratch.NodeClass[to];
	}

	/// <summary>
	/// The room each band's frame keeps before and after its members along the ranks, and the most room the frames that
	/// start and end in each rank keep. A band keeps its padding, and its title on the side that is the top of the page,
	/// beyond its own nodes, and beyond the frame of each band it holds. It keeps at least the research code's
	/// <see cref="DreadRoutes.FrameRoom"/> beyond its own nodes.
	/// </summary>
	private static void Rooms(DreadInput input, DreadScratch scratch)
	{
		var bands = scratch.BandCount;
		var ranks = scratch.RankCount;
		scratch.BandRoomBefore = DreadScratch.Doubles(scratch.BandRoomBefore, bands);
		scratch.BandRoomAfter = DreadScratch.Doubles(scratch.BandRoomAfter, bands);
		scratch.RankRoomBefore = DreadScratch.Doubles(scratch.RankRoomBefore, ranks);
		scratch.RankRoomAfter = DreadScratch.Doubles(scratch.RankRoomAfter, ranks);
		var before = scratch.BandRoomBefore;
		var after = scratch.BandRoomAfter;
		for (var b = 0; b < bands; b++)
		{
			scratch.Check.Tick();
			before[b] = Math.Max(DreadRoutes.FrameRoom, TitleBefore(input, scratch, b));
			after[b] = Math.Max(DreadRoutes.FrameRoom, TitleAfter(input, scratch, b));
		}

		// A band comes after the band that holds it, so each band's room is whole before it adds to its parent's.
		for (var b = bands - 1; b >= 0; b--)
		{
			scratch.Check.Tick();
			var parent = scratch.BandParent[b];
			if (parent >= 0)
			{
				before[parent] = Math.Max(before[parent], before[b] + TitleBefore(input, scratch, parent));
				after[parent] = Math.Max(after[parent], after[b] + TitleAfter(input, scratch, parent));
			}
		}

		Array.Clear(scratch.RankRoomBefore, 0, ranks);
		Array.Clear(scratch.RankRoomAfter, 0, ranks);
		for (var b = 0; b < bands; b++)
		{
			scratch.Check.Tick();
			var first = scratch.BandFirst[b];
			var last = scratch.BandLast[b];
			scratch.RankRoomBefore[first] = Math.Max(scratch.RankRoomBefore[first], before[b]);
			scratch.RankRoomAfter[last] = Math.Max(scratch.RankRoomAfter[last], after[b]);
		}
	}

	/// <summary>
	/// The padding of band <paramref name="b"/>'s group, and its title's height when the start of the ranks is the top
	/// of the page.
	/// </summary>
	public static double TitleBefore(DreadInput input, DreadScratch scratch, int b)
	{
		var g = scratch.BandGroup[b];
		return input.GroupPadding[g] + (input.Direction == DreadDirection.TopToBottom ? input.GroupTitleHeight[g] : 0);
	}

	/// <summary>
	/// The padding of band <paramref name="b"/>'s group, and its title's height when the end of the ranks is the top of
	/// the page.
	/// </summary>
	public static double TitleAfter(DreadInput input, DreadScratch scratch, int b)
	{
		var g = scratch.BandGroup[b];
		return input.GroupPadding[g] + (input.Direction == DreadDirection.BottomToTop ? input.GroupTitleHeight[g] : 0);
	}

	/// <summary>The depth along the ranks of the frame of group <paramref name="g"/>, which holds no node.</summary>
	public static double GroupDepth(DreadInput input, DreadScratch scratch, int g)
	{
		var horizontal = input.Direction == DreadDirection.LeftToRight || input.Direction == DreadDirection.RightToLeft;
		return horizontal ? scratch.EmptyWidth[g] : scratch.EmptyHeight[g];
	}

	/// <summary>The depth of node <paramref name="v"/> along the ranks.</summary>
	public static double Depth(DreadInput input, int v)
	{
		var horizontal = input.Direction == DreadDirection.LeftToRight || input.Direction == DreadDirection.RightToLeft;
		return horizontal ? input.NodeWidth[v] : input.NodeHeight[v];
	}

	/// <summary>Where <paramref name="s"/> leaves its item across the flow.</summary>
	public static double FromY(DreadScratch scratch, int s) => DreadCross.Centre(scratch, scratch.SegmentFrom[s]) + scratch.SegmentFromPort[s];

	/// <summary>Where <paramref name="s"/> enters its item across the flow.</summary>
	public static double ToY(DreadScratch scratch, int s) => DreadCross.Centre(scratch, scratch.SegmentTo[s]) + scratch.SegmentToPort[s];

	/// <summary>
	/// Writes the jogs of the channel after rank <paramref name="r"/> that go up, or down, to <see cref="DreadScratch.Jogs"/>
	/// from <paramref name="at"/>, in the order they take tracks, and gives where they end.
	/// </summary>
	private static int SortJogs(DreadScratch scratch, int r, bool up, int at)
	{
		var sortBlocks = scratch.SortBlocks;
		var sortKeys = scratch.SortKeys;
		var count = 0;
		for (var x = scratch.RankSegmentStart[r]; x < scratch.RankSegmentStart[r + 1]; x++)
		{
			scratch.Check.Tick();
			var s = scratch.RankSegments[x];
			var from = FromY(scratch, s);
			var to = ToY(scratch, s);
			if (up ? to < from - Straight : to > from + Straight)
			{
				sortBlocks[count] = s;
				sortKeys[count] = up ? from : -from;
				count++;
			}
		}

		DreadSort.Sort(sortBlocks, sortKeys, count, false);
		Array.Copy(sortBlocks, 0, scratch.Jogs, at, count);
		return at + count;
	}

	/// <summary>
	/// Gathers the first <paramref name="count"/> of <see cref="DreadScratch.Jogs"/> into nets, numbered in the order
	/// their first jog comes, which is their first order.
	/// </summary>
	private static void MakeNets(DreadScratch scratch, int count)
	{
		var nets = 0;
		var itemNet = scratch.ItemNet;
		for (var x = 0; x < count; x++)
		{
			scratch.Check.Tick();
			var s = scratch.Jogs[x];
			var from = scratch.SegmentFrom[s];
			var shared = scratch.ItemKind[from] == DreadItemKind.Dummy && scratch.ItemOutStart[from + 1] - scratch.ItemOutStart[from] > 1;
			var a = FromY(scratch, s);
			var b = ToY(scratch, s);
			var low = Math.Min(a, b);
			var high = Math.Max(a, b);
			scratch.NextJog[s] = -1;
			var net = shared ? itemNet[from] : -1;
			if (net < 0)
			{
				net = nets++;
				scratch.NetLow[net] = low;
				scratch.NetHigh[net] = high;
				scratch.NetFirst[net] = s;
				scratch.NetLast[net] = s;
				scratch.NetOrder[net] = net;
				if (shared)
				{
					itemNet[from] = net;
				}

				continue;
			}

			scratch.NextJog[scratch.NetLast[net]] = s;
			scratch.NetLast[net] = s;
			scratch.NetLow[net] = Math.Min(scratch.NetLow[net], low);
			scratch.NetHigh[net] = Math.Max(scratch.NetHigh[net], high);
		}

		for (var x = 0; x < count; x++)
		{
			scratch.Check.Tick();
			itemNet[scratch.SegmentFrom[scratch.Jogs[x]]] = -1;
		}

		scratch.NetCount = nets;
	}

	/// <summary>
	/// Moves each net that leaves a line another net before it arrives on to just before that net. After a move the
	/// scan goes on from the moved net, because every pair before it was looked at and is unchanged. A net moves at most
	/// as many times in all as there are nets, and no net moves once the layout has compared
	/// <paramref name="limit"/> pairs of jogs.
	/// </summary>
	private static void OrderNets(DreadScratch scratch, double pitch, long limit)
	{
		var nets = scratch.NetCount;
		var order = scratch.NetOrder;
		var movesLeft = nets;
		for (var i = 0; i < nets && movesLeft > 0 && scratch.NetChecks < limit; i++)
		{
			for (var j = i + 1; j < nets && movesLeft > 0 && scratch.NetChecks < limit; j++)
			{
				scratch.Check.Tick();
				var leavesFirst = false;
				for (var x = scratch.NetFirst[order[j]]; x >= 0; x = scratch.NextJog[x])
				{
					for (var y = scratch.NetFirst[order[i]]; y >= 0; y = scratch.NextJog[y])
					{
						scratch.NetChecks++;
						leavesFirst |= Math.Abs(FromY(scratch, x) - ToY(scratch, y)) < pitch / 2 && Math.Abs(FromY(scratch, y) - ToY(scratch, x)) >= pitch / 2;
					}
				}

				if (leavesFirst)
				{
					DreadBlocks.Move(order, 0, j, i);
					movesLeft--;
					j = i;
				}
			}
		}
	}

	/// <summary>
	/// Gives each net, in its order, the first track past every earlier net it overlaps, and its jogs that track. Gives
	/// the number of tracks the channel holds.
	/// </summary>
	private static int AssignTracks(DreadScratch scratch, double pitch)
	{
		var nets = scratch.NetCount;
		var order = scratch.NetOrder;
		var netTrack = scratch.NetTrack;
		var tracks = 0;
		for (var i = 0; i < nets; i++)
		{
			var net = order[i];
			var track = 0;
			for (var j = 0; j < i; j++)
			{
				scratch.Check.Tick();
				var other = order[j];
				if (Math.Min(scratch.NetHigh[net], scratch.NetHigh[other]) - Math.Max(scratch.NetLow[net], scratch.NetLow[other]) > -pitch / 2)
				{
					track = Math.Max(track, netTrack[j] + 1);
				}
			}

			netTrack[i] = track;
			for (var x = scratch.NetFirst[net]; x >= 0; x = scratch.NextJog[x])
			{
				scratch.SegmentTrack[x] = track;
			}

			tracks = Math.Max(tracks, track + 1);
		}

		return tracks;
	}
}
