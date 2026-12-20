namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The side of each band an item of its parent's list starts on. Each item that lies in a band's own list, or in no
/// band, takes a gap between the bands its band holds directly, in their order from <see cref="DreadGroupOrder"/>, so
/// that the fewest segments pass a band that holds neither end of their edge. The order search starts from it, and
/// keeps it, because a pass costs more than any crossing.
/// </summary>
/// <remarks>
/// <para>
/// The order search moves one block at a time, and the items of a long edge, or a node and the edges it shares with
/// others, can only cross a band together. This stage is our own. A segment passes a band when its two ends lie on its
/// two sides, so the passes are a sum over the bands, and the items' sides of one band are a cut: the items on its near
/// side against those on its far side, where each segment that the cut separates, and that has a reason to keep to one
/// side, costs one pass. A minimum cut gives the sides of one band at the least cost, as a maximum flow gives the exact
/// best binary image in Greig, Porteous and Seheult, "Exact maximum a posteriori estimation for binary images", Journal
/// of the Royal Statistical Society Series B 51(2), 1989. The cut is found with the shortest augmenting paths of
/// Edmonds and Karp, "Theoretical improvements in algorithmic efficiency for network flow problems", Journal of the ACM
/// 19(2), 1972, each found breadth first.
/// </para>
/// <para>
/// The bands are cut from first to last, and an item on the near side of one band stays on the near side of every band
/// after it, so the sides make a gap. Each cut prefers by a small weight the side the item's key gave it, so an item
/// moves only to save a pass, and a list whose items all keep their gaps keeps the order of its keys. A segment asks
/// for a side when the band spans both ranks of its channel and holds neither end of its edge: of the item at its other
/// end, when that item lies in the same list, the band that holds that item, or the side its parent lies on when that
/// item lies outside the parent.
/// </para>
/// <para>
/// The clauses, the tries of the orders and the cuts of one layout stop after
/// <see cref="DreadOptions.SideWorkLimit"/> steps together, and a parent whose cuts did not finish keeps the order of
/// its keys.
/// </para>
/// </remarks>
internal static class DreadSides
{
	/// <summary>The capacity of a segment's ask in a cut, against 1 for the side of an item's key.</summary>
	private const int Pass = 1000;

	/// <summary>The capacity of an item's link to the near side once a band before has put it there.</summary>
	private const int Fixed = 1 << 29;

	/// <summary>The most passes over the lists, each of which places every list again from the gaps the last one left.</summary>
	private const int Passes = 4;

	/// <summary>The most orders of the siblings that are tried. It is our own.</summary>
	private const long MostOrders = 5040;


	/// <summary>Places the items of each list that has bands in their gaps. Runs after the lists are sorted by key.</summary>
	public static void Run(DreadScratch scratch)
	{
		var bands = scratch.BandCount;
		if (bands == 0)
		{
			return;
		}

		var items = scratch.ItemCount;
		scratch.ItemGap = DreadScratch.Ints(scratch.ItemGap, items);
		scratch.ItemStartGap = DreadScratch.Ints(scratch.ItemStartGap, items);
		scratch.BandItemStart = DreadScratch.Ints(scratch.BandItemStart, bands + 2);
		scratch.BandItems = DreadScratch.Ints(scratch.BandItems, items);
		scratch.SidesMoved = DreadScratch.Bools(scratch.SidesMoved, bands + 1);
		scratch.ItemUnit = DreadScratch.Ints(scratch.ItemUnit, items);
		scratch.UnitItem = DreadScratch.Ints(scratch.UnitItem, items);
		Array.Fill(scratch.ItemUnit, -1, 0, items);
		var start = scratch.BandItemStart;

		// The items of each band's own list, and of no band's at index 0, as runs of BandItems. The starts count on
		// while the items are placed, and step back one band after.
		Array.Clear(start, 0, bands + 2);
		for (var i = 0; i < items; i++)
		{
			scratch.Check.Tick();
			if (!IsBorder(scratch, i))
			{
				start[scratch.ItemBand[i] + 2]++;
			}
		}

		for (var p = 0; p <= bands; p++)
		{
			start[p + 1] += start[p];
		}

		for (var i = 0; i < items; i++)
		{
			scratch.Check.Tick();
			if (!IsBorder(scratch, i))
			{
				scratch.BandItems[start[scratch.ItemBand[i] + 1]++] = i;
			}
		}

		for (var p = bands + 1; p > 0; p--)
		{
			start[p] = start[p - 1];
		}

		start[0] = 0;
		scratch.SidesWork = 0;
		scratch.ItemCut = DreadScratch.Ints(scratch.ItemCut, items);
		for (var p = 0; p <= bands; p++)
		{
			StartGaps(scratch, p - 1);
		}

		Array.Clear(scratch.SidesMoved, 0, bands + 1);
		scratch.SideOrders = 0;
		scratch.SidesCut = false;
		if (!DreadClauses.Solve(scratch) && !Orders(scratch))
		{
			scratch.SidesCut = true;
			for (var p = 0; p <= bands; p++)
			{
				StartGaps(scratch, p - 1);
			}

			var moved = true;
			for (var pass = 0; pass < Passes && moved; pass++)
			{
				moved = false;
				for (var p = 0; p <= bands; p++)
				{
					moved |= Place(scratch, p - 1);
				}
			}
		}

		for (var p = 0; p <= bands; p++)
		{
			for (var x = start[p]; x < start[p + 1]; x++)
			{
				var item = scratch.BandItems[x];
				scratch.SidesMoved[p] |= scratch.GroupChildStart[p + 1] > scratch.GroupChildStart[p] && scratch.ItemGap[item] != scratch.ItemStartGap[item];
			}
		}

		for (var r = 0; r < scratch.RankCount; r++)
		{
			if (scratch.SidesMoved[0])
			{
				Reorder(scratch, scratch.TopList[r]);
			}

			for (var b = 0; b < bands; b++)
			{
				var list = scratch.InnerList[r * bands + b];
				if (list >= 0 && scratch.SidesMoved[b + 1])
				{
					Reorder(scratch, list);
				}
			}
		}
	}

	/// <summary>
	/// Tries the orders of the siblings other than the one <see cref="DreadGroupOrder"/> chose, every parent's in turn
	/// like the digits of a counter, until <see cref="DreadClauses"/> solves the clauses of one. Keeps that order, with
	/// the siblings' keys in it, and gives true, or leaves the chosen order and gives false when none solves or there
	/// are more than <see cref="MostOrders"/> of them.
	/// </summary>
	private static bool Orders(DreadScratch scratch)
	{
		var bands = scratch.BandCount;
		var start = scratch.GroupChildStart;
		var children = scratch.GroupChildren;
		scratch.GroupBase = DreadScratch.Ints(scratch.GroupBase, bands);
		scratch.GroupPerm = DreadScratch.Ints(scratch.GroupPerm, bands);
		scratch.GroupKeyAt = DreadScratch.Doubles(scratch.GroupKeyAt, bands);
		var orders = 1L;
		for (var p = 0; p <= bands; p++)
		{
			for (var i = 2; i <= start[p + 1] - start[p] && orders <= MostOrders; i++)
			{
				orders *= i;
			}
		}

		if (orders <= 1 || orders > MostOrders)
		{
			return false;
		}

		for (var x = 0; x < bands; x++)
		{
			scratch.GroupBase[x] = children[x];
			scratch.GroupKeyAt[x] = scratch.BandKey[children[x]];
		}

		for (var p = 0; p <= bands; p++)
		{
			for (var x = start[p]; x < start[p + 1]; x++)
			{
				scratch.GroupPerm[x] = x - start[p];
			}
		}

		while (NextOrder(scratch))
		{
			scratch.SideOrders++;
			Arrange(scratch);
			if (DreadClauses.Solve(scratch))
			{
				for (var p = 0; p <= bands; p++)
				{
					for (var x = start[p]; x < start[p + 1]; x++)
					{
						scratch.BandKey[children[x]] = scratch.GroupKeyAt[x];
						scratch.SidesMoved[p] |= children[x] != scratch.GroupBase[x];
					}
				}

				return true;
			}

			if (scratch.SidesWork > scratch.SideWorkLimit)
			{
				break;
			}
		}

		for (var p = 0; p <= bands; p++)
		{
			for (var x = start[p]; x < start[p + 1]; x++)
			{
				scratch.GroupPerm[x] = x - start[p];
			}
		}

		Arrange(scratch);
		return false;
	}

	/// <summary>Steps the orders of the siblings to the next, and gives false after the last.</summary>
	private static bool NextOrder(DreadScratch scratch)
	{
		var start = scratch.GroupChildStart;
		for (var p = 0; p <= scratch.BandCount; p++)
		{
			var count = start[p + 1] - start[p];
			if (count < 2)
			{
				continue;
			}

			if (DreadGroupOrder.Next(scratch.GroupPerm, start[p], count))
			{
				return true;
			}

			for (var x = start[p]; x < start[p + 1]; x++)
			{
				scratch.GroupPerm[x] = x - start[p];
			}
		}

		return false;
	}

	/// <summary>Puts the siblings of every parent in the order of <see cref="DreadScratch.GroupPerm"/>, and their places.</summary>
	private static void Arrange(DreadScratch scratch)
	{
		var start = scratch.GroupChildStart;
		for (var p = 0; p <= scratch.BandCount; p++)
		{
			for (var x = start[p]; x < start[p + 1]; x++)
			{
				var band = scratch.GroupBase[start[p] + scratch.GroupPerm[x]];
				scratch.GroupChildren[x] = band;
				scratch.GroupPlace[band] = x - start[p];
			}
		}
	}

	/// <summary>Gives each item of the list of <paramref name="parent"/> the gap of its key, as its start gap and its gap.</summary>
	private static void StartGaps(DreadScratch scratch, int parent)
	{
		var begin = scratch.GroupChildStart[parent + 1];
		var count = scratch.GroupChildStart[parent + 2] - begin;
		for (var x = scratch.BandItemStart[parent + 1]; x < scratch.BandItemStart[parent + 2]; x++)
		{
			scratch.Check.Tick();
			var item = scratch.BandItems[x];
			var gap = 0;
			while (gap < count && scratch.BandKey[scratch.GroupChildren[begin + gap]] <= scratch.ItemKey[item])
			{
				gap++;
			}

			scratch.ItemStartGap[item] = gap;
			scratch.ItemGap[item] = gap;
		}
	}

	/// <summary>
	/// Gives each item of the list of <paramref name="parent"/> its gap, and tells whether one moved from the gap it had.
	/// </summary>
	private static bool Place(DreadScratch scratch, int parent)
	{
		var childStart = scratch.GroupChildStart;
		var begin = childStart[parent + 1];
		var count = childStart[parent + 2] - begin;
		var first = scratch.BandItemStart[parent + 1];
		var end = scratch.BandItemStart[parent + 2];
		if (count == 0 || first == end || scratch.SidesWork > scratch.SideWorkLimit)
		{
			return false;
		}

		var loose = end - first;
		for (var x = first; x < end; x++)
		{
			var item = scratch.BandItems[x];
			scratch.ItemCut[item] = -1;
			scratch.ItemUnit[item] = x - first;
			scratch.UnitItem[x - first] = item;
		}

		var degree = 0;
		for (var x = first; x < end; x++)
		{
			var item = scratch.BandItems[x];
			degree += scratch.ItemOutStart[item + 1] - scratch.ItemOutStart[item] + scratch.ItemInStart[item + 1] - scratch.ItemInStart[item];
		}

		var nodes = loose + 2;
		var arcs = 2 * (loose + degree);
		scratch.FlowHead = DreadScratch.Ints(scratch.FlowHead, nodes);
		scratch.FlowVia = DreadScratch.Ints(scratch.FlowVia, nodes);
		scratch.FlowQueue = DreadScratch.Ints(scratch.FlowQueue, nodes);
		scratch.FlowNext = DreadScratch.Ints(scratch.FlowNext, arcs);
		scratch.FlowTo = DreadScratch.Ints(scratch.FlowTo, arcs);
		scratch.FlowCap = DreadScratch.Ints(scratch.FlowCap, arcs);
		var finished = true;
		for (var t = 0; t < count && finished; t++)
		{
			finished = Cut(scratch, parent, t, first, end);
		}

		var moved = false;
		for (var x = first; x < end; x++)
		{
			var item = scratch.BandItems[x];
			scratch.ItemUnit[item] = -1;
			var gap = !finished ? scratch.ItemGap[item] : scratch.ItemCut[item] < 0 ? count : scratch.ItemCut[item];
			moved |= gap != scratch.ItemGap[item];
			scratch.ItemGap[item] = gap;
		}

		return moved;
	}

	/// <summary>
	/// Cuts the items of the list of <paramref name="parent"/> by the sides of its band at place <paramref name="t"/>, and
	/// gives the items on its near side that had no gap the gap <paramref name="t"/>. Gives false when the work ran out.
	/// </summary>
	private static bool Cut(DreadScratch scratch, int parent, int t, int first, int end)
	{
		var band = scratch.GroupChildren[scratch.GroupChildStart[parent + 1] + t];
		var loose = end - first;
		var source = loose;
		var sink = loose + 1;
		scratch.FlowSource = source;
		Array.Fill(scratch.FlowHead, -1, 0, loose + 2);
		scratch.FlowArcs = 0;
		for (var x = first; x < end; x++)
		{
			scratch.Check.Tick();
			var item = scratch.BandItems[x];
			var node = x - first;
			if (scratch.ItemCut[item] >= 0)
			{
				Arc(scratch, source, node, Fixed, 0);
			}
			else if (scratch.ItemGap[item] <= t)
			{
				Arc(scratch, source, node, 1, 0);
			}
			else
			{
				Arc(scratch, node, sink, 1, 0);
			}

			for (var o = scratch.ItemOutStart[item]; o < scratch.ItemOutStart[item + 1]; o++)
			{
				var s = scratch.ItemOut[o];
				Ask(scratch, parent, t, band, node, scratch.SegmentTo[s], scratch.ItemRank[item], scratch.SegmentEdge[s]);
			}

			for (var i = scratch.ItemInStart[item]; i < scratch.ItemInStart[item + 1]; i++)
			{
				var s = scratch.ItemIn[i];
				Ask(scratch, parent, t, band, node, scratch.SegmentFrom[s], scratch.ItemRank[item] - 1, scratch.SegmentEdge[s]);
			}
		}

		if (!Flow(scratch, source, sink, loose + 2))
		{
			return false;
		}

		// The items the source still reaches lie on the near side of the band.
		var queue = scratch.FlowQueue;
		var via = scratch.FlowVia;
		Array.Fill(via, -2, 0, loose + 2);
		via[source] = -1;
		queue[0] = source;
		var tail = 1;
		for (var head = 0; head < tail; head++)
		{
			for (var a = scratch.FlowHead[queue[head]]; a >= 0; a = scratch.FlowNext[a])
			{
				scratch.Check.Tick();
				var to = scratch.FlowTo[a];
				if (scratch.FlowCap[a] > 0 && via[to] == -2)
				{
					via[to] = a;
					queue[tail++] = to;
				}
			}
		}

		for (var x = first; x < end; x++)
		{
			var item = scratch.BandItems[x];
			if (via[x - first] != -2 && scratch.ItemCut[item] < 0)
			{
				scratch.ItemCut[item] = t;
			}
		}

		return true;
	}

	/// <summary>
	/// Adds the ask of the segment of edge <paramref name="edge"/> in the channel after rank <paramref name="r"/> between
	/// the item of node <paramref name="node"/> of the cut and item <paramref name="other"/>, when the band at place
	/// <paramref name="t"/> spans the channel and holds neither end of the edge.
	/// </summary>
	private static void Ask(DreadScratch scratch, int parent, int t, int band, int node, int other, int r, int edge)
	{
		if (scratch.BandFirst[band] > r || scratch.BandLast[band] <= r)
		{
			return;
		}

		var under = Under(scratch, scratch.ItemBand[other], parent);
		if (under == band)
		{
			Inside(scratch, band, node, other, r, edge);
			return;
		}

		if (!DreadCost.IsForeign(scratch, band, edge))
		{
			return;
		}

		if (under == -1)
		{
			// Both items lie in the list, and the segment is met from both ends, so it asks once.
			var at = scratch.ItemUnit[other];
			if (at > node)
			{
				Arc(scratch, node, at, Pass, Pass);
			}

			return;
		}

		var near = under >= 0 ? scratch.GroupPlace[under] < t : OutsideNear(scratch, other, parent);
		if (near)
		{
			Arc(scratch, scratch.FlowSource, node, Pass, 0);
		}
		else
		{
			Arc(scratch, node, scratch.FlowSource + 1, Pass, 0);
		}
	}

	/// <summary>
	/// Adds the ask of a segment from the item of node <paramref name="node"/> of the cut into item
	/// <paramref name="other"/> inside <paramref name="band"/>: the side from which the segment passes fewer of the bands
	/// inside, by their order and the gaps the items inside had after the last pass.
	/// </summary>
	private static void Inside(DreadScratch scratch, int band, int node, int other, int r, int edge)
	{
		var near = 0;
		var far = 0;
		var level = scratch.ItemBand[other];
		var place = scratch.ItemGap[other];
		var child = -1;
		while (true)
		{
			var begin = scratch.GroupChildStart[level + 1];
			var count = scratch.GroupChildStart[level + 2] - begin;
			for (var j = 0; j < count; j++)
			{
				scratch.Check.Tick();
				var b = scratch.GroupChildren[begin + j];
				if (b != child && scratch.BandFirst[b] <= r && scratch.BandLast[b] > r && DreadCost.IsForeign(scratch, b, edge))
				{
					near += j < place ? 1 : 0;
					far += j < place ? 0 : 1;
				}
			}

			if (level == band)
			{
				break;
			}

			child = level;
			place = scratch.GroupPlace[level];
			level = scratch.BandParent[level];
		}

		if (near < far)
		{
			Arc(scratch, scratch.FlowSource, node, Pass * (far - near), 0);
		}
		else if (far < near)
		{
			Arc(scratch, node, scratch.FlowSource + 1, Pass * (near - far), 0);
		}
	}

	/// <summary>
	/// Whether item <paramref name="item"/>, which lies outside band <paramref name="parent"/>, lies before it, by the
	/// order of the siblings and the gaps of the list where the two part.
	/// </summary>
	private static bool OutsideNear(DreadScratch scratch, int item, int parent)
	{
		var child = parent;
		var above = scratch.BandParent[parent];
		while (true)
		{
			scratch.Check.Tick();
			var under = Under(scratch, scratch.ItemBand[item], above);
			if (under == -1)
			{
				return scratch.ItemGap[item] <= scratch.GroupPlace[child];
			}

			if (under >= 0)
			{
				return scratch.GroupPlace[under] < scratch.GroupPlace[child];
			}

			child = above;
			above = scratch.BandParent[above];
		}
	}

	/// <summary>
	/// The band held directly by <paramref name="parent"/> that is or holds <paramref name="band"/>: -1 when
	/// <paramref name="band"/> is the parent itself, and -2 when the parent does not hold it.
	/// </summary>
	public static int Under(DreadScratch scratch, int band, int parent)
	{
		var child = -1;
		for (var b = band; ; b = scratch.BandParent[b])
		{
			scratch.Check.Tick();
			if (b == parent)
			{
				return child;
			}

			if (b < 0)
			{
				return -2;
			}

			child = b;
		}
	}

	/// <summary>Adds an arc from <paramref name="from"/> to <paramref name="to"/> and its reverse, with their capacities.</summary>
	private static void Arc(DreadScratch scratch, int from, int to, int capacity, int back)
	{
		var a = scratch.FlowArcs;
		scratch.FlowTo[a] = to;
		scratch.FlowCap[a] = capacity;
		scratch.FlowNext[a] = scratch.FlowHead[from];
		scratch.FlowHead[from] = a;
		scratch.FlowTo[a + 1] = from;
		scratch.FlowCap[a + 1] = back;
		scratch.FlowNext[a + 1] = scratch.FlowHead[to];
		scratch.FlowHead[to] = a + 1;
		scratch.FlowArcs = a + 2;
	}

	/// <summary>
	/// Sends the most flow from <paramref name="source"/> to <paramref name="sink"/> along shortest augmenting paths, and
	/// gives false when the layout's work ran out first.
	/// </summary>
	private static bool Flow(DreadScratch scratch, int source, int sink, int nodes)
	{
		var queue = scratch.FlowQueue;
		var via = scratch.FlowVia;
		while (true)
		{
			Array.Fill(via, -2, 0, nodes);
			via[source] = -1;
			queue[0] = source;
			var tail = 1;
			for (var head = 0; head < tail && via[sink] == -2; head++)
			{
				for (var a = scratch.FlowHead[queue[head]]; a >= 0; a = scratch.FlowNext[a])
				{
					scratch.Check.Tick();
					scratch.SidesWork++;
					var to = scratch.FlowTo[a];
					if (scratch.FlowCap[a] > 0 && via[to] == -2)
					{
						via[to] = a;
						queue[tail++] = to;
					}
				}
			}

			if (scratch.SidesWork > scratch.SideWorkLimit)
			{
				return false;
			}

			if (via[sink] == -2)
			{
				return true;
			}

			var least = int.MaxValue;
			for (var v = sink; v != source; v = scratch.FlowTo[via[v] ^ 1])
			{
				least = Math.Min(least, scratch.FlowCap[via[v]]);
			}

			for (var v = sink; v != source; v = scratch.FlowTo[via[v] ^ 1])
			{
				scratch.FlowCap[via[v]] -= least;
				scratch.FlowCap[via[v] ^ 1] += least;
			}
		}
	}

	/// <summary>Sorts list <paramref name="l"/> so each item lies in its gap, in the order it had within the gap.</summary>
	private static void Reorder(DreadScratch scratch, int l)
	{
		var start = scratch.ListStart[l];
		var count = scratch.ListStart[l + 1] - start;
		var blocks = scratch.Blocks;
		for (var i = 0; i < count; i++)
		{
			var block = blocks[start + i];
			scratch.SortBlocks[i] = block;
			scratch.SortKeys[i] = block >= 0 ? scratch.ItemGap[block] + 0.4 * i / count : scratch.GroupPlace[-block - 1] + 0.5;
		}

		DreadSort.Sort(scratch.SortBlocks, scratch.SortKeys, count, false);
		Array.Copy(scratch.SortBlocks, 0, blocks, start, count);
	}

	private static bool IsBorder(DreadScratch scratch, int item) =>
		scratch.ItemKind[item] == DreadItemKind.Top || scratch.ItemKind[item] == DreadItemKind.Bottom;
}
