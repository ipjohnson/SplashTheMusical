namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The item stage: makes a bend in every rank an edge passes and an item for each label, cuts the edges into segments,
/// and gives every rank its first order.
/// </summary>
/// <remarks>
/// It follows the part of <c>layOut</c> in <c>layered.ts</c> of <c>@mermaid-js/core</c> 13.0.0, MIT, between <c>rank</c>
/// and <c>reduceCrossings</c>, with <c>reachOf</c>, <c>sortLayer</c> and <c>sortNeighbours</c>. The bends are the
/// virtual nodes of section 3 of Gansner, Koutsofios, North and Vo, "A technique for drawing directed graphs", IEEE
/// Transactions on Software Engineering 19(3), 1993. A label as an item of a rank, and the first order from a
/// depth-first walk, are pele's.
/// </remarks>
internal static class DreadItems
{
	/// <summary>An end that stays where its offset puts it.</summary>
	public const byte Held = 0;

	/// <summary>An end that may move along the side of the node its edge leaves.</summary>
	public const byte Leaves = 1;

	/// <summary>An end that may move along the side of the node its edge arrives at.</summary>
	public const byte Arrives = 2;

	/// <summary>Past this many bends, the longest edges are drawn as one direct line, so a huge graph stays within time and memory.</summary>
	public const int MostBends = 20000;

	public static void Build(DreadLevel level, DreadOptions options, DreadScratch scratch, int step)
	{
		var g = scratch.Graph;
		var real = level.NodeCount;
		var m = level.EdgeCount;
		g.Real = real;
		g.Step = step;
		g.Span = DreadScratch.Ints(g.Span, m);
		g.Direct = DreadScratch.Bytes(g.Direct, m);
		var span = g.Span;
		var direct = g.Direct;
		Array.Clear(direct, 0, m);
		var bends = 0;
		for (var ei = 0; ei < m; ei++)
		{
			span[ei] = Math.Abs(level.NodeRank[level.EdgeHead[ei]] - level.NodeRank[level.EdgeTail[ei]]);
			if (span[ei] > 1)
			{
				bends += span[ei] - 1;
			}
		}

		if (bends > MostBends)
		{
			bends = DrawLongestDirect(scratch, span, direct, m, bends);
		}

		var n = real + bends;
		g.N = n;
		g.W = DreadScratch.Doubles(g.W, n);
		g.H = DreadScratch.Doubles(g.H, n);
		g.Kind = DreadScratch.Ints(g.Kind, n);
		g.Rank = DreadScratch.Ints(g.Rank, n);
		g.Key = DreadScratch.Doubles(g.Key, n);
		var w = g.W;
		var h = g.H;
		var kind = g.Kind;
		var rank = g.Rank;
		var key = g.Key;
		Array.Clear(w, 0, n);
		Array.Clear(h, 0, n);
		var maxRank = 0;
		for (var i = 0; i < n; i++)
		{
			key[i] = double.NaN;
		}

		var spans = false;
		for (var i = 0; i < real; i++)
		{
			w[i] = level.NodeWidth[i];
			h[i] = level.NodeHeight[i];
			kind[i] = level.NodeKind[i];
			rank[i] = level.NodeRank[i];
			key[i] = level.NodeKey[i];
			if (rank[i] > maxRank)
			{
				maxRank = rank[i];
			}

			if (level.NodeSpan[i] > 0 && kind[i] == DreadKind.Node)
			{
				spans = true;
			}
		}

		g.MaxRank = maxRank;
		var segments = 0;
		for (var ei = 0; ei < m; ei++)
		{
			if (direct[ei] == 0)
			{
				segments += span[ei];
			}
		}

		g.Segments = segments;
		g.HasEnds = spans;
		g.From = DreadScratch.Ints(g.From, segments);
		g.To = DreadScratch.Ints(g.To, segments);
		g.FromOffset = DreadScratch.Doubles(g.FromOffset, segments);
		g.ToOffset = DreadScratch.Doubles(g.ToOffset, segments);
		g.FromHeld = DreadScratch.Bytes(g.FromHeld, segments);
		g.ToHeld = DreadScratch.Bytes(g.ToHeld, segments);
		g.FromEnd = DreadScratch.Bytes(g.FromEnd, segments);
		g.ToEnd = DreadScratch.Bytes(g.ToEnd, segments);
		g.FromShared = DreadScratch.Bytes(g.FromShared, segments);
		g.ToShared = DreadScratch.Bytes(g.ToShared, segments);
		g.FirstBend = DreadScratch.Ints(g.FirstBend, m);
		g.LabelItem = DreadScratch.Ints(g.LabelItem, m);
		g.FirstSegment = DreadScratch.Ints(g.FirstSegment, m);
		g.LastSegment = DreadScratch.Ints(g.LastSegment, m);
		g.Heads = DreadScratch.Bytes(g.Heads, maxRank + 1);
		var ef = g.From;
		var et = g.To;
		var efd = g.FromOffset;
		var etd = g.ToOffset;
		Array.Clear(efd, 0, segments);
		Array.Clear(etd, 0, segments);
		Array.Clear(g.FromHeld, 0, segments);
		Array.Clear(g.ToHeld, 0, segments);
		Array.Clear(g.FromEnd, 0, segments);
		Array.Clear(g.ToEnd, 0, segments);
		Array.Clear(g.FromShared, 0, segments);
		Array.Clear(g.ToShared, 0, segments);
		Array.Clear(g.Heads, 0, maxRank + 1);
		var offsets = false;
		var next = real;
		var ce = 0;
		for (var ei = 0; ei < m; ei++)
		{
			g.FirstBend[ei] = -1;
			g.LabelItem[ei] = -1;
			g.FirstSegment[ei] = -1;
			g.LastSegment[ei] = -1;
			if (direct[ei] == 1)
			{
				continue;
			}

			var turned = level.EdgeTurned[ei];
			var a = turned ? level.EdgeHead[ei] : level.EdgeTail[ei];
			var b = turned ? level.EdgeTail[ei] : level.EdgeHead[ei];
			var aDx = turned ? level.EdgeHeadOffset[ei] : level.EdgeTailOffset[ei];
			var bDx = turned ? level.EdgeTailOffset[ei] : level.EdgeHeadOffset[ei];
			var aHeld = turned ? level.EdgeHeadHeld[ei] : level.EdgeTailHeld[ei];
			var bHeld = turned ? level.EdgeTailHeld[ei] : level.EdgeHeadHeld[ei];
			if (aDx != 0 || bDx != 0)
			{
				offsets = true;
			}

			var ra = rank[a];
			var rb = rank[b];
			var labelRank = -1;
			if (level.EdgeLabelWidth[ei] > 0)
			{
				// The label goes halfway along. An edge that passes ranks of nodes has its label in one of those, beside
				// the nodes: the one halfway, or of the two either side of halfway, the one nearer the node the edge
				// starts from. An edge between two neighbouring ranks has its label in the rank between them.
				labelRank = ra + ((rb - ra) >> 1);
				if (step == 2 && rb - ra >= 4)
				{
					if ((labelRank & 1) == 1)
					{
						labelRank += turned ? 1 : -1;
					}
				}
				else if (step == 2 && (labelRank & 1) == 0)
				{
					labelRank += turned ? 1 : -1;
				}
			}

			var prev = a;
			if (rb - ra > 1)
			{
				g.FirstBend[ei] = next;
			}

			g.FirstSegment[ei] = ce;
			g.FromHeld[ce] = aHeld ? (byte)1 : (byte)0;
			g.FromShared[ce] = (turned ? level.EdgeHeadShared[ei] : level.EdgeTailShared[ei]) ? (byte)1 : (byte)0;
			if (spans && !aHeld)
			{
				g.FromEnd[ce] = turned ? Arrives : Leaves;
			}

			for (var r = ra + 1; r < rb; r++)
			{
				var d = next++;
				rank[d] = r;
				key[d] = key[a] + ((key[b] - key[a]) * (r - ra) / (rb - ra));
				if (r == labelRank)
				{
					w[d] = level.EdgeLabelWidth[ei];
					h[d] = level.EdgeLabelHeight[ei];
					kind[d] = DreadKind.Label;
					g.LabelItem[ei] = d;
					var heads = level.EdgeHeads[ei];
					if (heads == 1 || heads == 2)
					{
						g.Heads[r] |= (heads == 2) != turned ? (byte)2 : (byte)1;
					}
					else
					{
						g.Heads[r] |= 3;
					}
				}
				else
				{
					kind[d] = DreadKind.Bend;
				}

				ef[ce] = prev;
				et[ce] = d;
				efd[ce] = prev == a ? aDx : 0;
				ce++;
				prev = d;
			}

			ef[ce] = prev;
			et[ce] = b;
			efd[ce] = prev == a ? aDx : 0;
			etd[ce] = bDx;
			g.ToHeld[ce] = bHeld ? (byte)1 : (byte)0;
			g.ToShared[ce] = (turned ? level.EdgeTailShared[ei] : level.EdgeHeadShared[ei]) ? (byte)1 : (byte)0;
			if (spans && !bHeld)
			{
				g.ToEnd[ce] = turned ? Leaves : Arrives;
			}

			g.LastSegment[ei] = ce;
			ce++;
		}

		g.Offsets = offsets;
		Groups(level, options, g, m);
		Neighbours(scratch, g);
		FirstOrder(level, scratch, g);
		Reach(level, g);
	}

	/// <summary>Gives each item its place in its rank from <see cref="DreadGraph.Order"/>.</summary>
	public static void SetPositions(DreadGraph g)
	{
		for (var r = 0; r <= g.MaxRank; r++)
		{
			var s = g.LayerStart[r];
			for (var i = s; i < g.LayerStart[r + 1]; i++)
			{
				g.Pos[g.Order[i]] = i - s;
			}
		}
	}

	/// <summary>
	/// Puts each item's segments in the order of where their other ends sit in the next or the previous rank, ties by
	/// segment, once the order of the items is final. The place and end stages read the lists in that order.
	/// </summary>
	public static void SortNeighbours(DreadScratch scratch, DreadGraph g)
	{
		scratch.Fill = DreadScratch.Ints(scratch.Fill, g.Segments);
		var key = scratch.Fill;
		for (var e = 0; e < g.Segments; e++)
		{
			key[e] = g.Pos[g.To[e]];
		}

		for (var v = 0; v < g.N; v++)
		{
			if (g.SuccStart[v + 1] - g.SuccStart[v] > 1)
			{
				SortRange(g.SuccEdges, g.SuccStart[v], g.SuccStart[v + 1], key);
			}
		}

		for (var e = 0; e < g.Segments; e++)
		{
			key[e] = g.Pos[g.From[e]];
		}

		for (var v = 0; v < g.N; v++)
		{
			if (g.PredStart[v + 1] - g.PredStart[v] > 1)
			{
				SortRange(g.PredEdges, g.PredStart[v], g.PredStart[v + 1], key);
			}
		}
	}

	/// <summary>
	/// Sorts the items of a rank by <paramref name="key"/> and keeps the order of equal keys. It does nothing and gives
	/// false for a rank of fewer than two items or with a key that is not a number.
	/// </summary>
	public static bool SortLayer(DreadScratch scratch, DreadGraph g, int rank, double[] key)
	{
		var s = g.LayerStart[rank];
		var e = g.LayerStart[rank + 1];
		if (e - s < 2)
		{
			return false;
		}

		for (var i = s; i < e; i++)
		{
			if (double.IsNaN(key[g.Order[i]]))
			{
				return false;
			}
		}

		scratch.Spare = DreadScratch.Ints(scratch.Spare, e - s);
		DreadSort.StableByKey(g.Order, s, e, key, scratch.Spare);
		return true;
	}

	private static void SortRange(int[] list, int from, int to, int[] key)
	{
		for (var i = from + 1; i < to; i++)
		{
			var item = list[i];
			var k = key[item];
			var j = i - 1;
			while (j >= from && (key[list[j]] > k || (key[list[j]] == k && list[j] > item)))
			{
				list[j + 1] = list[j];
				j--;
			}

			list[j + 1] = item;
		}
	}

	private static int DrawLongestDirect(DreadScratch scratch, int[] span, byte[] direct, int m, int bends)
	{
		scratch.Fill = DreadScratch.Ints(scratch.Fill, m);
		scratch.Spare = DreadScratch.Ints(scratch.Spare, m);
		scratch.Keys = DreadScratch.Doubles(scratch.Keys, m);
		var longest = scratch.Fill;
		var count = 0;
		for (var ei = 0; ei < m; ei++)
		{
			scratch.Keys[ei] = -span[ei];
			if (span[ei] > 1)
			{
				longest[count++] = ei;
			}
		}

		DreadSort.StableByKey(longest, 0, count, scratch.Keys, scratch.Spare);
		for (var k = 0; k < count && bends > MostBends; k++)
		{
			direct[longest[k]] = 1;
			bends -= span[longest[k]] - 1;
		}

		return bends;
	}

	// A bend belongs to the innermost group that holds both ends of its edge.
	private static void Groups(DreadLevel level, DreadOptions options, DreadGraph g, int m)
	{
		var of = options.GroupOf;
		var parent = options.GroupParent;
		g.HasGroups = of is not null && parent is not null;
		if (of is null || parent is null)
		{
			g.GroupCount = 0;
			return;
		}

		g.GroupCount = parent.Length;
		g.GroupParent = parent;
		g.Group = DreadScratch.Ints(g.Group, g.N);
		for (var i = 0; i < g.Real; i++)
		{
			g.Group[i] = of[i];
		}

		for (var ei = 0; ei < m; ei++)
		{
			if (g.FirstBend[ei] < 0)
			{
				continue;
			}

			var group = Shared(parent, of[level.EdgeTail[ei]], of[level.EdgeHead[ei]]);
			var end = g.FirstBend[ei] + g.Span[ei] - 1;
			for (var d = g.FirstBend[ei]; d < end; d++)
			{
				g.Group[d] = group;
			}
		}
	}

	private static int Depth(int[] parent, int group)
	{
		var d = 0;
		for (; group >= 0; group = parent[group])
		{
			d++;
		}

		return d;
	}

	private static int Shared(int[] parent, int x, int y)
	{
		var dx = Depth(parent, x);
		var dy = Depth(parent, y);
		for (; dx > dy; dx--)
		{
			x = parent[x];
		}

		for (; dy > dx; dy--)
		{
			y = parent[y];
		}

		while (x != y)
		{
			x = parent[x];
			y = parent[y];
		}

		return x;
	}

	private static void Neighbours(DreadScratch scratch, DreadGraph g)
	{
		var n = g.N;
		var segments = g.Segments;
		g.SuccStart = DreadScratch.Ints(g.SuccStart, n + 1);
		g.PredStart = DreadScratch.Ints(g.PredStart, n + 1);
		g.SuccEdges = DreadScratch.Ints(g.SuccEdges, segments);
		g.PredEdges = DreadScratch.Ints(g.PredEdges, segments);
		scratch.Fill = DreadScratch.Ints(scratch.Fill, n);
		scratch.Cursor = DreadScratch.Ints(scratch.Cursor, n);
		var succStart = g.SuccStart;
		var predStart = g.PredStart;
		Array.Clear(succStart, 0, n + 1);
		Array.Clear(predStart, 0, n + 1);
		for (var e = 0; e < segments; e++)
		{
			succStart[g.From[e] + 1]++;
			predStart[g.To[e] + 1]++;
		}

		for (var i = 0; i < n; i++)
		{
			succStart[i + 1] += succStart[i];
			predStart[i + 1] += predStart[i];
		}

		var sf = scratch.Fill;
		var pf = scratch.Cursor;
		Array.Copy(succStart, sf, n);
		Array.Copy(predStart, pf, n);
		for (var e = 0; e < segments; e++)
		{
			g.SuccEdges[sf[g.From[e]]++] = e;
			g.PredEdges[pf[g.To[e]]++] = e;
		}
	}

	// A depth-first walk from the top, so subtrees start out together. Then a rank where every item has a key takes
	// the keys' order, pinned nodes go to the ends of their ranks, and a rank of ports with hints keeps their order.
	private static void FirstOrder(DreadLevel level, DreadScratch scratch, DreadGraph g)
	{
		var n = g.N;
		var real = g.Real;
		var maxRank = g.MaxRank;
		g.LayerStart = DreadScratch.Ints(g.LayerStart, maxRank + 2);
		g.Order = DreadScratch.Ints(g.Order, n);
		g.Pos = DreadScratch.Ints(g.Pos, n);
		g.Fixed = DreadScratch.Bytes(g.Fixed, maxRank + 1);
		scratch.Fill = DreadScratch.Ints(scratch.Fill, maxRank + 1);
		scratch.Cursor = DreadScratch.Ints(scratch.Cursor, n);
		scratch.State = DreadScratch.Bytes(scratch.State, n);
		scratch.Stack = DreadScratch.Ints(scratch.Stack, n + g.Segments + 1);
		scratch.Keys = DreadScratch.Doubles(scratch.Keys, n);
		var layerStart = g.LayerStart;
		var order = g.Order;
		var fill = scratch.Fill;
		var byRank = scratch.Cursor;
		var visited = scratch.State;
		var stack = scratch.Stack;
		Array.Clear(layerStart, 0, maxRank + 2);
		Array.Clear(visited, 0, n);
		Array.Clear(g.Fixed, 0, maxRank + 1);
		for (var i = 0; i < n; i++)
		{
			layerStart[g.Rank[i] + 1]++;
		}

		for (var r = 0; r <= maxRank; r++)
		{
			layerStart[r + 1] += layerStart[r];
		}

		Array.Copy(layerStart, fill, maxRank + 1);
		for (var i = 0; i < n; i++)
		{
			byRank[fill[g.Rank[i]]++] = i;
		}

		Array.Copy(layerStart, fill, maxRank + 1);
		for (var k = 0; k < n; k++)
		{
			if (visited[byRank[k]] == 1)
			{
				continue;
			}

			var top = 0;
			stack[top++] = byRank[k];
			while (top > 0)
			{
				var v = stack[--top];
				if (visited[v] == 1)
				{
					continue;
				}

				visited[v] = 1;
				order[fill[g.Rank[v]]++] = v;
				for (var j = g.SuccStart[v + 1] - 1; j >= g.SuccStart[v]; j--)
				{
					var next = g.To[g.SuccEdges[j]];
					if (visited[next] == 0)
					{
						stack[top++] = next;
					}
				}
			}
		}

		for (var r = 0; r <= maxRank; r++)
		{
			SortLayer(scratch, g, r, g.Key);
		}

		var keys = scratch.Keys;
		var pinned = false;
		for (var i = 0; i < n; i++)
		{
			keys[i] = i < real ? level.NodePin[i] : 0;
			if (keys[i] != 0)
			{
				pinned = true;
			}
		}

		if (pinned)
		{
			for (var r = 0; r <= maxRank; r++)
			{
				scratch.Spare = DreadScratch.Ints(scratch.Spare, layerStart[r + 1] - layerStart[r]);
				DreadSort.StableByKey(order, layerStart[r], layerStart[r + 1], keys, scratch.Spare);
			}
		}

		for (var i = 0; i < n; i++)
		{
			keys[i] = i < real && (g.Kind[i] == DreadKind.StartPort || g.Kind[i] == DreadKind.EndPort) ? level.NodeHint[i] : double.NaN;
		}

		if (SortLayer(scratch, g, 0, keys))
		{
			g.Fixed[0] = 1;
		}

		if (SortLayer(scratch, g, maxRank, keys))
		{
			g.Fixed[maxRank] = 1;
		}

		SetPositions(g);
	}

	/// <summary>
	/// Puts the nodes of each rank in the order of their keys, in the places of the rank that nodes hold, and leaves
	/// every bend and label where it is. A rank with a node that has no key is left as it is.
	/// </summary>
	public static void KeepKeyOrder(DreadLevel level, DreadScratch scratch, DreadGraph g)
	{
		var order = g.Order;
		var layerStart = g.LayerStart;
		scratch.Spare = DreadScratch.Ints(scratch.Spare, g.N);
		scratch.Stack = DreadScratch.Ints(scratch.Stack, g.N);
		var nodes = scratch.Stack;
		for (var r = 0; r <= g.MaxRank; r++)
		{
			var count = 0;
			var keyed = true;
			for (var i = layerStart[r]; i < layerStart[r + 1]; i++)
			{
				var v = order[i];
				if (v < g.Real && g.Kind[v] == DreadKind.Node)
				{
					keyed &= !double.IsNaN(level.NodeKey[v]);
					nodes[count++] = v;
				}
			}

			if (!keyed || count < 2)
			{
				continue;
			}

			DreadSort.StableByKey(nodes, 0, count, level.NodeKey, scratch.Spare);
			var next = 0;
			for (var i = layerStart[r]; i < layerStart[r + 1]; i++)
			{
				var v = order[i];
				if (v < g.Real && g.Kind[v] == DreadKind.Node)
				{
					order[i] = nodes[next++];
				}
			}
		}

		SetPositions(g);
	}

	private static void Reach(DreadLevel level, DreadGraph g)
	{
		g.Left = DreadScratch.Doubles(g.Left, g.N);
		g.Right = DreadScratch.Doubles(g.Right, g.N);
		for (var i = 0; i < g.N; i++)
		{
			var half = g.W[i] / 2;
			var bias = i < g.Real ? level.NodeBias[i] : 0;
			g.Left[i] = half - bias;
			g.Right[i] = half + bias;
		}
	}
}
