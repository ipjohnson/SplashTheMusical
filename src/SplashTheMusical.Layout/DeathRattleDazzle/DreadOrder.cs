namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The order stage: puts the items of each rank in an order with few crossings. It sweeps down and up the ranks placing
/// each item at the mean place of its neighbours, tries swaps of neighbours, and among orders that cross as little
/// keeps the one nearest the order the items were given in.
/// </summary>
/// <remarks>
/// It follows <c>reduceCrossings</c>, <c>groupArranger</c>, <c>crossed</c> and <c>sortByBary</c> of <c>layered.ts</c> in
/// <c>@mermaid-js/core</c> 13.0.0, MIT. The sweeps are the barycentric method of Sugiyama, Tagawa and Toda, "Methods for
/// visual understanding of hierarchical system structures", IEEE Transactions on Systems, Man, and Cybernetics 11(2),
/// 1981. Crossings are counted as inversions with an accumulator tree, as Barth, Jünger and Mutzel show in "Simple and
/// efficient bilayer cross counting", Graph Drawing 2002, LNCS 2528. The two runs, the swaps, the mirror image and the
/// choice by given order are pele's.
/// </remarks>
internal sealed class DreadOrder
{
	private const int MostSweeps = 24;

	/// <summary>Up to this many ends in a gap, crossings are counted pair by pair.</summary>
	private const int FewEnds = 16;

	/// <summary>A graph of at most this many items is swept twice and has its neighbours swapped.</summary>
	private const int Small = 600;

	private const int SwapPasses = 8;

	private DreadGraph _g = new();
	private int[] _keyed = [];
	private int[] _keySpare = [];

	/// <summary>
	/// The key of each node whose rank keeps the order of its nodes' keys, or null. With keys the sweeps and the swaps
	/// leave the nodes of a rank in that order and move only the bends and the labels between them, so the edges are
	/// ordered for the nodes as they stand.
	/// </summary>
	public double[]? Keys { get; set; }
	private int[] _pin = [];
	private bool _places;
	private int[] _place = [];
	private int[] _placeIn = [];
	private int[] _placeCount = [];
	private int[] _leaving = [];
	private int[] _arriving = [];
	private byte[] _mixed = [];
	private int[] _tree = [];
	private int[] _targets = [];
	private double[] _bary = [];
	private double[] _at = [];
	private int[] _moving = [];
	private int[] _spare = [];
	private int[] _best = [];
	private int[] _initial = [];
	private int[] _found = [];
	private int[] _chosen = [];
	private int[] _row = [];
	private int[] _depth = [];
	private double[] _groupSum = [];
	private int[] _groupCount = [];
	private int[] _groupFirst = [];
	private double[] _key = [];
	private int _rowStart;

	/// <summary>The host's way to stop the layout part way, which each sweep ticks for each rank, or null.</summary>
	public DreadCheck? Check { get; set; }

	public void Run(DreadLevel level, DreadGraph g)
	{
		_g = g;
		_pin = level.NodePin;
		g.Crossings = 0;
		g.Declared = 0;
		var n = g.N;
		var segments = g.Segments;
		var maxRank = g.MaxRank;
		var layerStart = g.LayerStart;
		var order = g.Order;
		var widest = 0;
		for (var r = 0; r <= maxRank; r++)
		{
			widest = Math.Max(widest, layerStart[r + 1] - layerStart[r]);
		}

		if (widest < 2)
		{
			return;
		}

		// With offsets, edges that reach one node at different offsets take separate places along it.
		_places = g.Offsets;
		_leaving = g.SuccEdges;
		if (_places)
		{
			Places();
		}

		var size = 1;
		while (size < (_places ? widest + segments : widest))
		{
			size <<= 1;
		}

		_tree = DreadScratch.Ints(_tree, 2 * size);
		_targets = DreadScratch.Ints(_targets, segments);
		_bary = DreadScratch.Doubles(_bary, n);
		_moving = DreadScratch.Ints(_moving, widest);
		_spare = DreadScratch.Ints(_spare, widest);
		_row = DreadScratch.Ints(_row, widest);
		_best = DreadScratch.Ints(_best, n);
		_initial = DreadScratch.Ints(_initial, n);
		_found = DreadScratch.Ints(_found, n);
		_chosen = DreadScratch.Ints(_chosen, n);
		if (Keys is not null)
		{
			for (var r = 0; r <= maxRank; r++)
			{
				KeepKeys(r);
			}
		}

		var declared = Count();
		g.Declared = declared;
		if (g.HasGroups)
		{
			Arranger();
			_at = DreadScratch.Doubles(_at, n);
			for (var r = 0; r <= maxRank; r++)
			{
				for (var i = layerStart[r]; i < layerStart[r + 1]; i++)
				{
					_at[order[i]] = i - layerStart[r];
				}

				Arrange(r, _at);
			}
		}

		var best = g.HasGroups ? Count() : declared;
		if (best == 0)
		{
			return;
		}

		Array.Copy(order, _best, n);

		// An order has to cross less than both the grouped and the ungrouped order it started from.
		var start = Math.Min(best, declared);

		// The sweeps run twice from the same start, down first and up first. They often end with as few crossings
		// either way, and then the order that keeps more of the nodes as they were given is the less surprising.
		Array.Copy(order, _initial, n);
		var small = n <= Small;
		var chosenIsBest = true;
		var chosenOut = int.MaxValue;
		for (var attempt = 0; attempt < (small ? 2 : 1); attempt++)
		{
			if (attempt > 0)
			{
				Array.Copy(_initial, order, n);
				DreadItems.SetPositions(g);
			}

			var found = start;
			Array.Copy(_initial, _found, n);
			var stale = 0;
			for (var i = 0; stale < 4 && i < MostSweeps; i++, stale++)
			{
				Sweep((i + attempt) % 2 == 0, i % 4 >= 2);
				var c = Count();
				if (c < found)
				{
					found = c;
					Array.Copy(order, _found, n);
					stale = 0;
					if (c == 0)
					{
						break;
					}
				}
			}

			Array.Copy(_found, order, n);
			if (small && found > 0)
			{
				DreadItems.SetPositions(g);
				Transpose();
				var c = Count();
				if (c < found)
				{
					found = c;
					Array.Copy(order, _found, n);
				}
			}

			var outOf = small ? OutOfOrder() : 0;
			if (attempt == 0 || found < best || (found == best && outOf < chosenOut))
			{
				best = found;
				Array.Copy(_found, _chosen, n);
				chosenIsBest = false;
				chosenOut = outOf;
			}
		}

		if (!chosenIsBest)
		{
			Array.Copy(_chosen, order, n);
			Array.Copy(_chosen, _best, n);
		}
		else
		{
			Array.Copy(_best, order, n);
		}

		DreadItems.SetPositions(g);

		// The grouped order that is kept may cross more than the ungrouped start, so it is counted again.
		if (g.HasGroups)
		{
			best = Count();
		}

		g.Crossings = best;

		// A drawing and its mirror image cross as often. Of those two, likewise, the one nearer the given order.
		if (!small)
		{
			return;
		}

		for (var i = 0; i < g.Real; i++)
		{
			if (_pin[i] != 0)
			{
				return;
			}
		}

		if (chosenOut == 0 || g.Fixed[0] == 1 || g.Fixed[maxRank] == 1 || Keys is not null)
		{
			return;
		}

		for (var r = 0; r <= maxRank; r++)
		{
			Array.Reverse(order, layerStart[r], layerStart[r + 1] - layerStart[r]);
		}

		DreadItems.SetPositions(g);
		if (Count() > best || OutOfOrder() >= chosenOut)
		{
			Array.Copy(_best, order, n);
		}
	}

	/// <summary>
	/// The pairs out of order in the first <paramref name="t"/> of <paramref name="targets"/>: the crossings of one gap,
	/// where <paramref name="places"/> is how many places its ends may take in the lower rank.
	/// </summary>
	internal static int Crossed(int[] targets, int t, int places, int[] tree)
	{
		var total = 0;
		if (t <= FewEnds)
		{
			for (var a = 1; a < t; a++)
			{
				var x = targets[a];
				for (var b = 0; b < a; b++)
				{
					if (targets[b] > x)
					{
						total++;
					}
				}
			}

			return total;
		}

		var leaves = 1;
		while (leaves < places)
		{
			leaves <<= 1;
		}

		Array.Clear(tree, 0, 2 * leaves);
		for (var k = 0; k < t; k++)
		{
			var i = targets[k] + leaves;
			tree[i]++;
			while (i > 1)
			{
				if ((i & 1) == 0)
				{
					total += tree[i + 1];
				}

				i >>= 1;
				tree[i]++;
			}
		}

		return total;
	}

	// The place of each segment's lower end among the places of its node, which do not depend on the order.
	private void Places()
	{
		var g = _g;
		var n = g.N;
		var segments = g.Segments;
		_place = DreadScratch.Ints(_place, segments);
		_placeIn = DreadScratch.Ints(_placeIn, segments);
		_placeCount = DreadScratch.Ints(_placeCount, n);
		_leaving = DreadScratch.Ints(_leaving == g.SuccEdges ? [] : _leaving, segments);
		_arriving = DreadScratch.Ints(_arriving, segments);
		_mixed = DreadScratch.Bytes(_mixed, n);
		_spare = DreadScratch.Ints(_spare, segments);
		Array.Clear(_placeIn, 0, segments);
		Array.Clear(_mixed, 0, n);
		Array.Copy(g.SuccEdges, _leaving, segments);
		Array.Copy(g.PredEdges, _arriving, segments);
		for (var v = 0; v < n; v++)
		{
			_placeCount[v] = 1;
			if (ByOffset(_arriving, g.PredStart[v], g.PredStart[v + 1], g.ToOffset))
			{
				for (var k = g.PredStart[v] + 1; k < g.PredStart[v + 1]; k++)
				{
					if (g.ToOffset[_arriving[k]] != g.ToOffset[_arriving[k - 1]])
					{
						_placeCount[v]++;
					}

					_placeIn[_arriving[k]] = _placeCount[v] - 1;
				}
			}

			if (ByOffset(_leaving, g.SuccStart[v], g.SuccStart[v + 1], g.FromOffset))
			{
				_mixed[v] = 1;
			}
		}
	}

	private bool ByOffset(int[] list, int from, int to, double[] offset)
	{
		for (var k = from + 1; k < to; k++)
		{
			if (offset[list[k]] == offset[list[from]])
			{
				continue;
			}

			DreadSort.StableByKey(list, from, to, offset, _spare);
			return true;
		}

		return false;
	}

	private int Count()
	{
		var g = _g;
		var layerStart = g.LayerStart;
		var order = g.Order;
		var targets = _targets;
		var total = 0;
		for (var r = 0; r < g.MaxRank; r++)
		{
			var southLen = layerStart[r + 2] - layerStart[r + 1];
			if (_places)
			{
				var next = 0;
				for (var i = layerStart[r + 1]; i < layerStart[r + 2]; i++)
				{
					var v = order[i];
					for (var k = g.PredStart[v]; k < g.PredStart[v + 1]; k++)
					{
						_place[g.PredEdges[k]] = next + _placeIn[g.PredEdges[k]];
					}

					next += _placeCount[v];
				}

				southLen = next;
			}

			if (southLen < 2)
			{
				continue;
			}

			var t = 0;
			for (var i = layerStart[r]; i < layerStart[r + 1]; i++)
			{
				var v = order[i];
				var from = g.SuccStart[v];
				var to = g.SuccStart[v + 1];
				var t0 = t;
				for (var k = from; k < to; k++)
				{
					targets[t++] = _places ? _place[_leaving[k]] : g.Pos[g.To[g.SuccEdges[k]]];
				}

				var d = t - t0;
				if (d < 2)
				{
					continue;
				}

				if (_places && _mixed[v] == 1)
				{
					// Edges of one offset are sorted by where they go, so a shared end is not counted as a crossing.
					for (var a = t0 + 1; a < t; a++)
					{
						var item = targets[a];
						var dx = g.FromOffset[_leaving[from + a - t0]];
						var b = a - 1;
						while (b >= t0 && g.FromOffset[_leaving[from + b - t0]] == dx && targets[b] > item)
						{
							targets[b + 1] = targets[b];
							b--;
						}

						targets[b + 1] = item;
					}
				}
				else if (d <= 12)
				{
					for (var a = t0 + 1; a < t; a++)
					{
						var item = targets[a];
						var b = a - 1;
						while (b >= t0 && targets[b] > item)
						{
							targets[b + 1] = targets[b];
							b--;
						}

						targets[b + 1] = item;
					}
				}
				else
				{
					DreadSort.Ints(targets, t0, t);
				}
			}

			total += Crossed(targets, t, southLen, _tree);
		}

		return total;
	}

	private void Sweep(bool down, bool biasRight)
	{
		var g = _g;
		var start = down ? g.PredStart : g.SuccStart;
		var list = down ? g.PredEdges : g.SuccEdges;
		var other = down ? g.From : g.To;
		var otherDx = down ? g.FromOffset : g.ToOffset;
		var layerStart = g.LayerStart;
		var order = g.Order;
		var pos = g.Pos;
		var bary = _bary;
		for (var step = 1; step <= g.MaxRank; step++)
		{
			Check?.Tick();
			var r = down ? step : g.MaxRank - step;
			if (g.Fixed[r] == 1)
			{
				continue;
			}

			var s = layerStart[r];
			var e = layerStart[r + 1];
			var movable = 0;
			for (var i = s; i < e; i++)
			{
				var v = order[i];
				var pin = v < g.Real ? _pin[v] : 0;
				if (pin != 0)
				{
					bary[v] = pin * 1e9;
					_moving[movable++] = v;
					continue;
				}

				var from = start[v];
				var to = start[v + 1];
				if (from == to)
				{
					if (g.HasGroups)
					{
						// An item with no neighbour in the rank beside it keeps its share of the way across.
						var across = down ? layerStart[r] - layerStart[r - 1] : layerStart[r + 2] - layerStart[r + 1];
						bary[v] = (double)((i - s) * across) / (e - s);
						continue;
					}

					bary[v] = -1;
					continue;
				}

				double sum = 0;
				for (var k = from; k < to; k++)
				{
					var u = other[list[k]];
					sum += pos[u];
					if (g.Offsets && g.W[u] > 0)
					{
						sum += otherDx[list[k]] / g.W[u];
					}
				}

				bary[v] = sum / (to - from);
				_moving[movable++] = v;
			}

			if (g.HasGroups)
			{
				Arrange(r, bary);
				continue;
			}

			if (movable < 2)
			{
				continue;
			}

			SortByBary(_moving, movable, bary, pos, biasRight, _spare);
			var next = 0;
			for (var i = s; i < e; i++)
			{
				if (bary[order[i]] != -1)
				{
					order[i] = _moving[next++];
				}
			}

			if (Keys is not null)
			{
				KeepKeys(r);
			}

			for (var i = s; i < e; i++)
			{
				pos[order[i]] = i - s;
			}
		}
	}

	// Puts the nodes of rank r in the order of their keys, in the places of the rank that nodes hold. A rank with a
	// node that has no key is left as it is.
	private void KeepKeys(int r)
	{
		var g = _g;
		var keys = Keys!;
		var s = g.LayerStart[r];
		var e = g.LayerStart[r + 1];
		_keyed = DreadScratch.Ints(_keyed, e - s);
		_keySpare = DreadScratch.Ints(_keySpare, g.N);
		var count = 0;
		for (var i = s; i < e; i++)
		{
			var v = g.Order[i];
			if (v < g.Real && g.Kind[v] == DreadKind.Node)
			{
				if (double.IsNaN(keys[v]))
				{
					return;
				}

				_keyed[count++] = v;
			}
		}

		if (count < 2)
		{
			return;
		}

		DreadSort.StableByKey(_keyed, 0, count, keys, _keySpare);
		var next = 0;
		for (var i = s; i < e; i++)
		{
			var v = g.Order[i];
			if (v < g.Real && g.Kind[v] == DreadKind.Node)
			{
				g.Order[i] = _keyed[next++];
			}
		}

		for (var i = s; i < e; i++)
		{
			g.Pos[g.Order[i]] = i - s;
		}
	}

	private static bool Before(int a, int b, double[] bary, int[] pos, bool right) =>
		bary[a] < bary[b] || (bary[a] == bary[b] && (right ? pos[a] > pos[b] : pos[a] < pos[b]));

	private static void SortByBary(int[] list, int count, double[] bary, int[] pos, bool right, int[] spare)
	{
		const int Run = 8;
		for (var s = 0; s < count; s += Run)
		{
			var end = Math.Min(count, s + Run);
			for (var i = s + 1; i < end; i++)
			{
				var item = list[i];
				var j = i - 1;
				while (j >= s && Before(item, list[j], bary, pos, right))
				{
					list[j + 1] = list[j];
					j--;
				}

				list[j + 1] = item;
			}
		}

		var from = list;
		var to = spare;
		for (var width = Run; width < count; width *= 2)
		{
			for (var s = 0; s < count; s += 2 * width)
			{
				var mid = Math.Min(count, s + width);
				var end = Math.Min(count, s + (2 * width));
				var i = s;
				var j = mid;
				var k = s;
				while (i < mid && j < end)
				{
					to[k++] = Before(from[j], from[i], bary, pos, right) ? from[j++] : from[i++];
				}

				while (i < mid)
				{
					to[k++] = from[i++];
				}

				while (j < end)
				{
					to[k++] = from[j++];
				}
			}

			var t = from;
			from = to;
			to = t;
		}

		if (from != list)
		{
			Array.Copy(from, list, count);
		}
	}

	// How many pairs of nodes in one rank are not in the order they were given.
	private int OutOfOrder()
	{
		var g = _g;
		var total = 0;
		for (var r = 0; r <= g.MaxRank; r++)
		{
			for (var i = g.LayerStart[r]; i < g.LayerStart[r + 1]; i++)
			{
				if (g.Order[i] >= g.Real)
				{
					continue;
				}

				for (var j = i + 1; j < g.LayerStart[r + 1]; j++)
				{
					if (g.Order[j] < g.Order[i])
					{
						total++;
					}
				}
			}
		}

		return total;
	}

	private double At(int e, bool up)
	{
		var g = _g;
		var u = up ? g.From[e] : g.To[e];
		return g.Offsets && g.W[u] > 0 ? g.Pos[u] + ((up ? g.FromOffset[e] : g.ToOffset[e]) / g.W[u]) : g.Pos[u];
	}

	// The crossings with a left of b less those with b left of a. Above 0, putting b left of a saves crossings.
	private int Saved(int a, int b)
	{
		var g = _g;
		var c = 0;
		for (var k = g.PredStart[a]; k < g.PredStart[a + 1]; k++)
		{
			var x = At(g.PredEdges[k], true);
			for (var j = g.PredStart[b]; j < g.PredStart[b + 1]; j++)
			{
				var y = At(g.PredEdges[j], true);
				if (x > y)
				{
					c++;
				}
				else if (y > x)
				{
					c--;
				}
			}
		}

		for (var k = g.SuccStart[a]; k < g.SuccStart[a + 1]; k++)
		{
			var x = At(g.SuccEdges[k], false);
			for (var j = g.SuccStart[b]; j < g.SuccStart[b + 1]; j++)
			{
				var y = At(g.SuccEdges[j], false);
				if (x > y)
				{
					c++;
				}
				else if (y > x)
				{
					c--;
				}
			}
		}

		return c;
	}

	// Swaps of two neighbours take out crossings the sweeps leave.
	private void Transpose()
	{
		var g = _g;
		for (var pass = 0; pass < SwapPasses; pass++)
		{
			var improved = false;
			for (var r = 0; r <= g.MaxRank; r++)
			{
				if (g.Fixed[r] == 1)
				{
					continue;
				}

				var s = g.LayerStart[r];
				for (var i = s; i + 1 < g.LayerStart[r + 1]; i++)
				{
					var a = g.Order[i];
					var b = g.Order[i + 1];
					var pinA = a < g.Real ? _pin[a] : 0;
					var pinB = b < g.Real ? _pin[b] : 0;
					if (pinA != pinB || (g.HasGroups && g.Group[a] != g.Group[b]))
					{
						continue;
					}

					// Two nodes of a rank that keeps its keys' order stay as they are.
					if (Keys is not null && a < g.Real && b < g.Real && g.Kind[a] == DreadKind.Node && g.Kind[b] == DreadKind.Node)
					{
						continue;
					}

					if (Saved(a, b) <= 0)
					{
						continue;
					}

					g.Order[i] = b;
					g.Order[i + 1] = a;
					g.Pos[b] = i - s;
					g.Pos[a] = i + 1 - s;
					improved = true;
				}
			}

			if (!improved)
			{
				break;
			}
		}
	}

	private void Arranger()
	{
		var g = _g;
		var groups = g.GroupCount;
		_depth = DreadScratch.Ints(_depth, groups);
		_groupSum = DreadScratch.Doubles(_groupSum, groups);
		_groupCount = DreadScratch.Ints(_groupCount, groups);
		_groupFirst = DreadScratch.Ints(_groupFirst, groups);
		Array.Clear(_depth, 0, groups);
		for (var group = 0; group < groups; group++)
		{
			for (var p = group; p >= 0; p = g.GroupParent[p])
			{
				_depth[group]++;
			}
		}
	}

	// Keeps the items of each group together in rank r, with the groups and the items in the order of their keys.
	private void Arrange(int r, double[] key)
	{
		var g = _g;
		var order = g.Order;
		var s = g.LayerStart[r];
		var e = g.LayerStart[r + 1];
		var odd = false;
		for (var i = s; i < e; i++)
		{
			for (var group = g.Group[order[i]]; group >= 0; group = g.GroupParent[group])
			{
				_groupSum[group] = 0;
				_groupCount[group] = 0;
			}
		}

		for (var i = s; i < e; i++)
		{
			var v = order[i];
			if (key[v] - key[v] != 0)
			{
				odd = true;
			}

			for (var group = g.Group[v]; group >= 0; group = g.GroupParent[group])
			{
				if (_groupCount[group] == 0)
				{
					_groupFirst[group] = i;
				}

				_groupSum[group] += key[v];
				_groupCount[group]++;
			}
		}

		_key = key;
		_rowStart = s;

		// A rank already in the order the sort would give is left as it is. Keys that are not finite always take the sort.
		var k = s + 1;
		while (k < e && Compare(order[k - 1], order[k]) < 0)
		{
			k++;
		}

		if (k < e || odd)
		{
			SortRow(s, e);
		}

		for (var i = s; i < e; i++)
		{
			g.Pos[order[i]] = i - s;
		}
	}

	// Two items are compared in the nearest group that holds both. A group stands for its items there, with their mean key.
	private double Compare(int a, int b)
	{
		var g = _g;
		var n = g.N;
		var ia = a;
		var ib = b;
		var ca = g.Group[a];
		var cb = g.Group[b];
		var da = ca < 0 ? 0 : _depth[ca];
		var db = cb < 0 ? 0 : _depth[cb];
		for (; da > db; da--)
		{
			ia = n + ca;
			ca = g.GroupParent[ca];
		}

		for (; db > da; db--)
		{
			ib = n + cb;
			cb = g.GroupParent[cb];
		}

		while (ca != cb)
		{
			ia = n + ca;
			ca = g.GroupParent[ca];
			ib = n + cb;
			cb = g.GroupParent[cb];
		}

		var byKey = (ia >= n ? _groupSum[ia - n] / _groupCount[ia - n] : _key[ia]) - (ib >= n ? _groupSum[ib - n] / _groupCount[ib - n] : _key[ib]);
		if (byKey != 0 && !double.IsNaN(byKey))
		{
			return byKey;
		}

		return (ia >= n ? _groupFirst[ia - n] : _rowStart + g.Pos[ia]) - (ib >= n ? _groupFirst[ib - n] : _rowStart + g.Pos[ib]);
	}

	// A stable merge sort of the rank by Compare.
	private void SortRow(int s, int e)
	{
		var order = _g.Order;
		var count = e - s;
		var row = _row;
		for (var width = 1; width < count; width *= 2)
		{
			for (var lo = 0; lo < count; lo += 2 * width)
			{
				var mid = Math.Min(count, lo + width);
				var end = Math.Min(count, lo + (2 * width));
				var i = lo;
				var j = mid;
				var k = lo;
				while (i < mid && j < end)
				{
					row[k++] = Compare(order[s + j], order[s + i]) < 0 ? order[s + j++] : order[s + i++];
				}

				while (i < mid)
				{
					row[k++] = order[s + i++];
				}

				while (j < end)
				{
					row[k++] = order[s + j++];
				}
			}

			Array.Copy(row, 0, order, s, count);
		}
	}

	/// <summary>The numbers its buffers have room for, which a host that keeps it between layouts reads to bound what it keeps.</summary>
	public long Size =>
		_pin.Length + _place.Length + _placeIn.Length + _placeCount.Length + _leaving.Length
		+ _arriving.Length + _mixed.Length + _tree.Length + _targets.Length + _bary.Length + _at.Length
		+ _moving.Length + _spare.Length + _best.Length + _initial.Length + _found.Length + _chosen.Length
		+ _row.Length + _depth.Length + _groupSum.Length + _groupCount.Length + _groupFirst.Length
		+ _key.Length;
}
