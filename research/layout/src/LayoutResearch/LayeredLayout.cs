namespace LayoutResearch;

/// <summary>
/// The general path, for diagrams the tree path does not take: cycles, edges past a tree, and groups. It draws every
/// edge as an orthogonal trace with a port and a track of its own.
/// </summary>
/// <remarks>
/// <para>
/// Why it is built this way. Real diagrams are small: 8 nodes at the median and 45 at the 99th percentile of 21,806
/// flowcharts. So the order in each rank is found by search on the crossing count itself, where a general engine uses a
/// heuristic, and work limits keep the few crowded diagrams bounded.
/// </para>
/// <para>
/// The stages, in order, and where each comes from. No paper was open while this was written. A citation names where the
/// idea is published, from memory, and should be checked before it is relied on.
/// </para>
/// <list type="number">
/// <item>Cycles. A depth-first walk turns each edge that closes a cycle. Turning the back edges of a depth-first search
/// is the cycle removal of Gansner, Koutsofios, North and Vo, "A technique for drawing directed graphs", 1993. Walking
/// in declared order is ours: 85% of real edges already run from an earlier-declared node to a later one.</item>
/// <item>Ranks. The longest path from a source, the plainest ranking of the layered method of Sugiyama, Tagawa and Toda,
/// "Methods for visual understanding of hierarchical system structures", 1981. Two adjustments are ours: a source moves
/// next to its nearest target, and the end points of one group share the group's last rank. The ranking makes more
/// dummy items than a ranking that minimises edge length would, which is the main cost on dense diagrams.</item>
/// <item>Dummy items. An edge gets an item in every rank it passes, from the 1981 paper. Compaction is ours: edges that
/// leave one node with one line style may share those items, and so one line.</item>
/// <item>Groups. A group is a band across its ranks with a border item at each side in every rank, so nothing foreign
/// lies inside its frame. Border items are known from compound graph layout, such as Sander, "Layout of compound
/// directed graphs", 1996. This code follows the idea and not that paper's method. Only the outermost groups are bands.
/// </item>
/// <item>Order. Ours: each block is walked to every place of its rank one swap at a time, and the best place is kept.
/// A swap changes only the crossings between the two blocks that trade places, so only those are counted. A crowded
/// diagram starts from barycentre sweeps, the ordering heuristic of the 1981 paper. The crossings of a long channel are
/// counted as inversions with a binary indexed tree, after Barth, Jünger and Mutzel, "Simple and efficient bilayer cross
/// counting", 2002.</item>
/// <item>The swap rule. Ours: two edges that share an end and cross further on trade places up to the crossing.</item>
/// <item>Ports. Ours: each edge has a port of its own on its node's side, in the order of what it leads to, and the node
/// grows to hold them. The owner picked ports of their own over a shared trunk on every row of the first sheet.</item>
/// <item>Cross coordinates. Each rank is stacked, bands are pushed until their borders line up, and each item slides
/// toward the median of what it joins. Aligning to the median of neighbours is in the 1993 paper. This stage is simple,
/// and it is why few edges come out straight.</item>
/// <item>Tracks. Each jog between two ranks takes a track that no overlapping jog shares, the idea of the left-edge
/// algorithm of channel routing, Hashimoto and Stevens, "Wire routing by optimizing channel assignment within large
/// apertures", 1971. The order that keeps two jogs from crossing, and the rule that a jog leaving a line turns off
/// before one arriving on it, are ours.</item>
/// <item>The slide rules of <see cref="Cleanup"/>, ours, run last.</item>
/// </list>
/// <para>
/// What it does not do: frames for nested groups, labels in a top-to-bottom diagram with wide text, self loops, edges
/// that end on a group, and node shapes other than their box. <see cref="Scorer"/> finds a label touching something in
/// about 3% of diagrams and two traces on one line in about 0.3%.
/// </para>
/// <para>
/// It is research code. It allocates lists and closures freely and keeps counters in static fields, so it is not
/// thread safe. A production version needs flat arrays, no statics, and limits that scale with the diagram.
/// </para>
/// </remarks>
static class LayeredLayout
{
	private const int NodeKind = 0;
	private const int DummyKind = 1;
	private const int TopKind = 2;
	private const int BottomKind = 3;

	private sealed class Item
	{
		public int Kind;
		public int Node = -1;
		public int Group = -1;
		public int Rank;
		public double Key;
		public double Breadth;
		public double Start;
		public List<int> In = [];
		public List<int> Out = [];

		public double Centre => Start + Breadth / 2;

		public double End => Start + Breadth;
	}

	private sealed class Seg
	{
		public int From;
		public int To;
		public int Edge;
		public double FromPort;
		public double ToPort;
		public double LabelBreadth;
		public double LabelDepth;
		public int Track = -1;
	}

	public static (Diagram Drawn, Drawing Drawing) Layout(Diagram d, bool refine = false, bool slides = true, double compaction = 0, bool swaps = true, double nodeGap = 40, double rankGap = 50, double pitch = 12)
	{
		var n = d.Nodes.Count;
		var horizontal = d.Horizontal;

		// The top-level group of each node, as an index into groupIds, or -1.
		var nodeIndex = new Dictionary<string, int>(StringComparer.Ordinal);
		for (var i = 0; i < n; i++)
		{
			nodeIndex[d.Nodes[i].Id] = i;
		}

		var parentOf = new Dictionary<string, string>(StringComparer.Ordinal);
		var byId = new Dictionary<string, Group>(StringComparer.Ordinal);
		foreach (var g in d.GroupList)
		{
			byId[g.Id] = g;
			foreach (var m in g.Members)
			{
				parentOf[m] = g.Id;
			}
		}

		var groupIds = new List<string>();
		var group = new int[n];
		for (var i = 0; i < n; i++)
		{
			group[i] = -1;
			var id = d.Nodes[i].Id;
			var guard = 0;
			string? outermost = null;
			while (parentOf.TryGetValue(id, out var up) && guard++ < 64)
			{
				id = up;
				outermost = up;
			}

			if (outermost is not null)
			{
				var at = groupIds.IndexOf(outermost);
				if (at < 0)
				{
					at = groupIds.Count;
					groupIds.Add(outermost);
				}

				group[i] = at;
			}
		}

		var groups = groupIds.Count;

		// Cycles: a depth-first walk in declared order turns each edge that closes a cycle.
		var order = new List<int>();
		for (var i = 0; i < n; i++)
		{
			order.Add(i);
		}

		double Declared(int v) => d.Nodes[v].Declared < 0 ? 1e9 + v : d.Nodes[v].Declared;
		order.Sort((a, b) => Declared(a).CompareTo(Declared(b)));
		var outEdges = new List<int>[n];
		for (var i = 0; i < n; i++)
		{
			outEdges[i] = [];
		}

		var m2 = d.Edges.Count;
		var turned = new bool[m2];
		var skipped = new bool[m2];
		for (var e = 0; e < m2; e++)
		{
			if (d.Edges[e].From == d.Edges[e].To)
			{
				skipped[e] = true;
			}
			else
			{
				outEdges[d.Edges[e].From].Add(e);
			}
		}

		var state = new int[n];
		void Visit(int v)
		{
			state[v] = 1;
			foreach (var e in outEdges[v])
			{
				var w = d.Edges[e].To;
				if (state[w] == 1)
				{
					turned[e] = true;
				}
				else if (state[w] == 0)
				{
					Visit(w);
				}
			}

			state[v] = 2;
		}

		foreach (var v in order)
		{
			if (state[v] == 0)
			{
				Visit(v);
			}
		}

		(int A, int B) Ends(int e) => turned[e] ? (d.Edges[e].To, d.Edges[e].From) : (d.Edges[e].From, d.Edges[e].To);

		// Ranks: the longest path from a source, then each source moves next to its nearest target, and the end points
		// of a group share the group's last rank.
		var rank = new int[n];
		var indeg = new int[n];
		var succ = new List<int>[n];
		for (var i = 0; i < n; i++)
		{
			succ[i] = [];
		}

		for (var e = 0; e < m2; e++)
		{
			if (!skipped[e])
			{
				var (a, b) = Ends(e);
				succ[a].Add(b);
				indeg[b]++;
			}
		}

		var left = (int[])indeg.Clone();
		var queue = new Queue<int>();
		foreach (var v in order)
		{
			if (left[v] == 0)
			{
				queue.Enqueue(v);
			}
		}

		while (queue.Count > 0)
		{
			var v = queue.Dequeue();
			foreach (var w in succ[v])
			{
				rank[w] = Math.Max(rank[w], rank[v] + 1);
				if (--left[w] == 0)
				{
					queue.Enqueue(w);
				}
			}
		}

		for (var v = 0; v < n; v++)
		{
			if (indeg[v] == 0 && succ[v].Count > 0)
			{
				var nearest = int.MaxValue;
				foreach (var w in succ[v])
				{
					nearest = Math.Min(nearest, rank[w]);
				}

				rank[v] = nearest - 1;
			}
		}

		for (var g = 0; g < groups; g++)
		{
			var last = int.MinValue;
			for (var v = 0; v < n; v++)
			{
				if (group[v] == g && succ[v].Count == 0)
				{
					last = Math.Max(last, rank[v]);
				}
			}

			for (var v = 0; v < n; v++)
			{
				if (group[v] == g && succ[v].Count == 0)
				{
					rank[v] = last;
				}
			}
		}

		var lowest = int.MaxValue;
		var highest = int.MinValue;
		for (var v = 0; v < n; v++)
		{
			lowest = Math.Min(lowest, rank[v]);
		}

		for (var v = 0; v < n; v++)
		{
			rank[v] -= lowest;
			highest = Math.Max(highest, rank[v]);
		}

		var ranks = highest + 1;
		var groupFirst = new int[groups];
		var groupLast = new int[groups];
		var groupKey = new double[groups];
		for (var g = 0; g < groups; g++)
		{
			groupFirst[g] = int.MaxValue;
			groupLast[g] = int.MinValue;
			groupKey[g] = double.MaxValue;
		}

		for (var v = 0; v < n; v++)
		{
			if (group[v] >= 0)
			{
				groupFirst[group[v]] = Math.Min(groupFirst[group[v]], rank[v]);
				groupLast[group[v]] = Math.Max(groupLast[group[v]], rank[v]);
				groupKey[group[v]] = Math.Min(groupKey[group[v]], Declared(v));
			}
		}

		// Items and segments.
		var items = new List<Item>();
		var segs = new List<Seg>();
		var nodeItem = new int[n];
		for (var v = 0; v < n; v++)
		{
			nodeItem[v] = items.Count;
			items.Add(new Item { Kind = NodeKind, Node = v, Group = group[v], Rank = rank[v], Key = Declared(v), Breadth = horizontal ? d.Nodes[v].Height : d.Nodes[v].Width });
		}

		bool Spans(int g, int r) => g >= 0 && r >= groupFirst[g] && r <= groupLast[g];
		// Compaction: edges that leave one node with one line style and pass the same ranks may share one line there, and
		// part where the first of them ends. An edge joins when it would share at least a least number of ranks. At
		// compaction 1 that number is one rank, at lower values it rises toward the longest shared run in the diagram,
		// and at 0 no edge joins.
		var passing = new Dictionary<(int Source, string Line, int Rank), int>();
		for (var e = 0; e < m2; e++)
		{
			if (!skipped[e])
			{
				var (a, b) = Ends(e);
				for (var r = rank[a] + 1; r < rank[b]; r++)
				{
					passing[(a, d.Edges[e].Line, r)] = passing.GetValueOrDefault((a, d.Edges[e].Line, r)) + 1;
				}
			}
		}

		var sharedRun = new int[m2];
		var longestRun = 0;
		for (var e = 0; e < m2; e++)
		{
			if (!skipped[e])
			{
				var (a, b) = Ends(e);
				for (var r = rank[a] + 1; r < rank[b]; r++)
				{
					sharedRun[e] += passing[(a, d.Edges[e].Line, r)] > 1 ? 1 : 0;
				}

				longestRun = Math.Max(longestRun, sharedRun[e]);
			}
		}

		var leastRun = compaction <= 0 ? int.MaxValue : 1 + (int)Math.Ceiling((1 - Math.Min(compaction, 1)) * Math.Max(longestRun - 1, 0));
		var joined = new bool[m2];
		var trunkItem = new Dictionary<(int Source, string Line, int Rank), int>();
		var trunkSeg = new Dictionary<(int From, int To), int>();

		var chains = new List<int>?[m2];
		for (var e = 0; e < m2; e++)
		{
			if (skipped[e])
			{
				continue;
			}

			var (a, b) = Ends(e);
			var chain = new List<int>();
			var previous = nodeItem[a];
			joined[e] = sharedRun[e] >= leastRun;
			for (var r = rank[a] + 1; r < rank[b]; r++)
			{
				// A passing edge runs inside a group's band when both its ends are in the group, or when one end is and
				// the rank is one the group spans.
				var inside = group[a] == group[b] && group[a] >= 0 ? group[a] : Spans(group[b], r) ? group[b] : Spans(group[a], r) ? group[a] : -1;
				if (joined[e] && trunkItem.TryGetValue((a, d.Edges[e].Line, r), out var trunk))
				{
					if (!trunkSeg.TryGetValue((previous, trunk), out var link))
					{
						segs.Add(new Seg { From = previous, To = trunk, Edge = e });
						link = segs.Count - 1;
						trunkSeg[(previous, trunk)] = link;
					}

					chain.Add(link);
					previous = trunk;
					continue;
				}

				items.Add(new Item { Kind = DummyKind, Group = inside, Rank = r, Key = Declared(a) + 0.001 * (1 + e), Breadth = pitch });
				segs.Add(new Seg { From = previous, To = items.Count - 1, Edge = e });
				chain.Add(segs.Count - 1);
				if (joined[e])
				{
					trunkItem[(a, d.Edges[e].Line, r)] = items.Count - 1;
					trunkSeg[(previous, items.Count - 1)] = segs.Count - 1;
				}

				previous = items.Count - 1;
			}

			var lastSeg = new Seg { From = previous, To = nodeItem[b], Edge = e };
			if (d.Edges[e].Label.Length > 0)
			{
				lastSeg.LabelBreadth = horizontal ? d.Edges[e].LabelHeight : d.Edges[e].LabelWidth;
				lastSeg.LabelDepth = horizontal ? d.Edges[e].LabelWidth : d.Edges[e].LabelHeight;
			}

			segs.Add(lastSeg);
			chain.Add(segs.Count - 1);
			chains[e] = chain;
		}

		for (var s = 0; s < segs.Count; s++)
		{
			items[segs[s].From].Out.Add(s);
			items[segs[s].To].In.Add(s);
		}

		// Each rank is a list of blocks: a loose item, or -(g + 1) for the band of group g, whose own items are in inner.
		var top = new List<int>[ranks];
		var inner = new List<int>[ranks, Math.Max(groups, 1)];
		var borderTop = new int[ranks, Math.Max(groups, 1)];
		var borderBottom = new int[ranks, Math.Max(groups, 1)];
		for (var r = 0; r < ranks; r++)
		{
			top[r] = [];
			for (var g = 0; g < groups; g++)
			{
				inner[r, g] = [];
				if (Spans(g, r))
				{
					top[r].Add(-(g + 1));
					borderTop[r, g] = items.Count;
					items.Add(new Item { Kind = TopKind, Group = g, Rank = r, Breadth = 34 });
					borderBottom[r, g] = items.Count;
					items.Add(new Item { Kind = BottomKind, Group = g, Rank = r, Breadth = 12 });
				}
			}
		}

		for (var i = 0; i < items.Count; i++)
		{
			var item = items[i];
			if (item.Kind is NodeKind or DummyKind)
			{
				if (item.Group >= 0)
				{
					inner[item.Rank, item.Group].Add(i);
				}
				else
				{
					top[item.Rank].Add(i);
				}
			}
		}

		double BlockKey(int block) => block >= 0 ? items[block].Key : groupKey[-block - 1];
		for (var r = 0; r < ranks; r++)
		{
			top[r].Sort((a, b) => BlockKey(a).CompareTo(BlockKey(b)) is var c and not 0 ? c : a.CompareTo(b));
			for (var g = 0; g < groups; g++)
			{
				inner[r, g].Sort((a, b) => items[a].Key.CompareTo(items[b].Key) is var c and not 0 ? c : a.CompareTo(b));
			}
		}

		var flat = new List<int>[ranks];
		var pos = new int[items.Count];
		var segsOfRank = new List<int>[ranks];
		for (var r = 0; r < ranks; r++)
		{
			segsOfRank[r] = [];
		}

		for (var s = 0; s < segs.Count; s++)
		{
			segsOfRank[items[segs[s].From].Rank].Add(s);
		}

		for (var r = 0; r < ranks; r++)
		{
			flat[r] = [];
		}

		void FlattenRank(int r)
		{
			var list = flat[r];
			list.Clear();
			foreach (var block in top[r])
			{
				if (block >= 0)
				{
					list.Add(block);
				}
				else
				{
					var g = -block - 1;
					list.Add(borderTop[r, g]);
					list.AddRange(inner[r, g]);
					list.Add(borderBottom[r, g]);
				}
			}

			for (var i = 0; i < list.Count; i++)
			{
				pos[list[i]] = i;
			}
		}

		void Flatten()
		{
			for (var r = 0; r < ranks; r++)
			{
				FlattenRank(r);
			}
		}

		var segFrom = new int[segs.Count];
		var segTo = new int[segs.Count];
		for (var s = 0; s < segs.Count; s++)
		{
			segFrom[s] = segs[s].From;
			segTo[s] = segs[s].To;
		}

		// The cost of an order is the sum over the channels, plus a charge for two groups whose bands swap sides between
		// ranks. A channel costs its crossings, and how far apart the two ends of each segment sit, which only breaks ties.
		// A move inside one rank changes only the two channels beside it, so only those are counted again.
		// For the sorted count of a long channel.
		var mostSegs = 0;
		for (var r = 0; r < ranks; r++)
		{
			mostSegs = Math.Max(mostSegs, segsOfRank[r].Count);
		}

		var sortKeys = new long[mostSegs];
		var tree = Array.Empty<int>();

		double ChannelCost(int r)
		{
			if (r < 0 || r + 1 >= ranks)
			{
				return 0;
			}

			var list = segsOfRank[r];
			var middle = (flat[r].Count - 1) / 2.0;
			var middleNext = (flat[r + 1].Count - 1) / 2.0;
			var cost = 0.0;
			if (list.Count <= 48)
			{
				Compared += (long)list.Count * list.Count / 2;
				for (var i = 0; i < list.Count; i++)
				{
					var from = pos[segFrom[list[i]]];
					var to = pos[segTo[list[i]]];
					cost += 0.02 * Math.Abs((from - middle) - (to - middleNext));
					for (var j = i + 1; j < list.Count; j++)
					{
						if ((from - pos[segFrom[list[j]]]) * (to - pos[segTo[list[j]]]) < 0)
						{
							cost += 1;
						}
					}
				}

				return cost;
			}

			// A long channel: two segments cross when their order differs at the two ends, so the crossings are the
			// inversions of the far ends once the segments are sorted by their near ends. A binary indexed tree counts
			// them. Segments with the same near end are counted against the tree before any of them enters it, so they
			// never count each other, and equal far ends are not inversions.
			Compared += list.Count * 12L;
			var width = flat[r + 1].Count;
			if (tree.Length < width + 1)
			{
				tree = new int[width + 1];
			}

			Array.Clear(tree, 0, width + 1);
			var closeness = 0.0;
			for (var i = 0; i < list.Count; i++)
			{
				var from = pos[segFrom[list[i]]];
				var to = pos[segTo[list[i]]];
				closeness += Math.Abs((from - middle) - (to - middleNext));
				sortKeys[i] = ((long)from << 32) | (uint)to;
			}

			Array.Sort(sortKeys, 0, list.Count);
			long crossings = 0;
			var entered = 0;
			for (var i = 0; i < list.Count;)
			{
				var j = i;
				while (j < list.Count && sortKeys[j] >> 32 == sortKeys[i] >> 32)
				{
					var to = (int)(sortKeys[j] & 0xffffffff);
					var atOrBefore = 0;
					for (var x = to + 1; x > 0; x -= x & -x)
					{
						atOrBefore += tree[x];
					}

					crossings += entered - atOrBefore;
					j++;
				}

				for (var k = i; k < j; k++)
				{
					for (var x = (int)(sortKeys[k] & 0xffffffff) + 1; x <= width; x += x & -x)
					{
						tree[x]++;
					}
				}

				entered += j - i;
				i = j;
			}

			return 0.02 * closeness + crossings;
		}

		double GroupCost()
		{
			var cost = 0.0;
			for (var g = 0; g < groups; g++)
			{
				for (var h = g + 1; h < groups; h++)
				{
					var seen = 0;
					for (var r = Math.Max(groupFirst[g], groupFirst[h]); r <= Math.Min(groupLast[g], groupLast[h]); r++)
					{
						var side = pos[borderTop[r, g]] < pos[borderTop[r, h]] ? 1 : -1;
						if (seen != 0 && side != seen)
						{
							cost += 1e9;
						}

						seen = side;
					}
				}
			}

			return cost;
		}

		var channel = new double[ranks];
		double Cost()
		{
			Flatten();
			var cost = GroupCost();
			for (var r = 0; r < ranks; r++)
			{
				channel[r] = ChannelCost(r);
				cost += channel[r];
			}

			return cost;
		}

		IEnumerable<(int Rank, List<int> List)> Lists()
		{
			for (var r = 0; r < ranks; r++)
			{
				yield return (r, top[r]);
				for (var g = 0; g < groups; g++)
				{
					if (Spans(g, r))
					{
						yield return (r, inner[r, g]);
					}
				}
			}
		}

		// The search: move one block to another place in its list, keep the move when the cost falls, and stop when no
		// move helps. Ties keep the declared order the lists started in.
		Steps = 0;
		Trades = 0;
		Compared = 0;
		Checked = 0;
		var phase = System.Diagnostics.Stopwatch.StartNew();
		var best = Cost();
		var middleOf = new double[ranks];
		var longest = 0;
		for (var r = 0; r < ranks; r++)
		{
			middleOf[r] = (flat[r].Count - 1) / 2.0;
			longest = Math.Max(longest, flat[r].Count);
		}

		Ranks = ranks;
		Items = items.Count;
		Longest = longest;

		var upper = new List<int>();
		var lower = new List<int>();
		var costs = new double[longest + 1];
		void ItemsOf(int block, int r, List<int> into)
		{
			into.Clear();
			if (block >= 0)
			{
				into.Add(block);
				return;
			}

			var g = -block - 1;
			into.Add(borderTop[r, g]);
			into.AddRange(inner[r, g]);
			into.Add(borderBottom[r, g]);
		}

		double Closeness(List<int> of, int r)
		{
			var sum = 0.0;
			foreach (var it in of)
			{
				foreach (var s in items[it].Out)
				{
					sum += Math.Abs((pos[it] - middleOf[r]) - (pos[segTo[s]] - middleOf[r + 1]));
				}

				foreach (var s in items[it].In)
				{
					sum += Math.Abs((pos[segFrom[s]] - middleOf[r - 1]) - (pos[it] - middleOf[r]));
				}
			}

			return 0.02 * sum;
		}

		// Swaps the blocks at k and k + 1 of a list of rank r and gives the change in cost. Two neighbours that trade
		// places change only the crossings between their own segments, so nothing else is counted.
		double SwapStep(int r, List<int> list, int k)
		{
			Steps++;
			ItemsOf(list[k], r, upper);
			ItemsOf(list[k + 1], r, lower);
			var delta = 0.0;
			foreach (var a in upper)
			{
				foreach (var b in lower)
				{
					foreach (var sa in items[a].Out)
					{
						var ta = pos[segTo[sa]];
						foreach (var sb in items[b].Out)
						{
							var tb = pos[segTo[sb]];
							delta += ta < tb ? 1 : ta > tb ? -1 : 0;
						}
					}

					foreach (var sa in items[a].In)
					{
						var fa = pos[segFrom[sa]];
						foreach (var sb in items[b].In)
						{
							var fb = pos[segFrom[sb]];
							delta += fa < fb ? 1 : fa > fb ? -1 : 0;
						}
					}
				}
			}

			var bands = groups > 1 && list[k] < 0 && list[k + 1] < 0;
			delta -= Closeness(upper, r) + Closeness(lower, r) + (bands ? GroupCost() : 0);
			foreach (var it in upper)
			{
				pos[it] += lower.Count;
			}

			foreach (var it in lower)
			{
				pos[it] -= upper.Count;
			}

			(list[k], list[k + 1]) = (list[k + 1], list[k]);
			delta += Closeness(upper, r) + Closeness(lower, r) + (bands ? GroupCost() : 0);
			return delta;
		}

		var every = new List<(int Rank, List<int> List)>();
		foreach (var entry in Lists())
		{
			every.Add(entry);
		}

		// A crowded diagram starts from sweeps: each rank in turn is sorted by where its blocks' neighbours sit in the rank
		// before it, down and then up, and the best order seen is kept. That is the barycentre method of Sugiyama, Tagawa
		// and Toda, 1981. It is cheap, so the search that follows has less to do and gets a smaller allowance of steps. A
		// diagram with few items skips this and is searched in full.
		var stepLimit = StepLimit;
		if (items.Count > CrowdedItems)
		{
			stepLimit = Math.Min(StepLimit, CrowdedStepLimit);
			var keys = new Dictionary<int, double>();
			var kept = new List<int>[every.Count];
			void Keep()
			{
				for (var i = 0; i < every.Count; i++)
				{
					kept[i] = [.. every[i].List];
				}
			}

			double Middle(int block, int r, bool fromPrevious, int index, int count)
			{
				ItemsOf(block, r, upper);
				var sum = 0.0;
				var seen = 0;
				foreach (var it in upper)
				{
					foreach (var seg in fromPrevious ? items[it].In : items[it].Out)
					{
						sum += pos[fromPrevious ? segFrom[seg] : segTo[seg]];
						seen++;
					}
				}

				// A block with no neighbour on that side keeps its place among the others.
				var other = flat[fromPrevious ? r - 1 : r + 1].Count;
				return seen > 0 ? sum / seen : count > 1 ? (double)index / (count - 1) * Math.Max(other - 1, 0) : 0;
			}

			void Sweep(bool down)
			{
				for (var step = 1; step < ranks; step++)
				{
					var r = down ? step : ranks - 1 - step;
					foreach (var (rank, list) in every)
					{
						if (rank != r || list.Count < 2)
						{
							continue;
						}

						keys.Clear();
						for (var i = 0; i < list.Count; i++)
						{
							keys[list[i]] = Middle(list[i], r, down, i, list.Count) + i * 1e-7;
						}

						list.Sort((a, b) => keys[a].CompareTo(keys[b]));
					}

					FlattenRank(r);
				}
			}

			Keep();
			for (var sweep = 0; sweep < 12; sweep++)
			{
				Sweep(sweep % 2 == 0);
				var cost = Cost();
				if (cost < best - 1e-9)
				{
					best = cost;
					Keep();
				}
			}

			for (var i = 0; i < every.Count; i++)
			{
				every[i].List.Clear();
				every[i].List.AddRange(kept[i]);
			}

			best = Cost();
		}

		for (var round = 0; round < 40; round++)
		{
			var improved = false;
			foreach (var (r, list) in every)
			{
				var n1 = list.Count;
				for (var i = 0; i < n1 && Steps < stepLimit; i++)
				{
					// The cost with the block at every place of its list, found by walking it there one swap at a time.
					// A block is walked at most Reach places each way. In a rank no longer than that, it reaches every place.
					var block = list[i];
					var running = best;
					var low = Math.Max(0, i - Reach);
					var high = Math.Min(n1 - 1, i + Reach);
					for (var k = i; k > low; k--)
					{
						running += SwapStep(r, list, k - 1);
						costs[k - 1] = running;
					}

					list.RemoveAt(low);
					list.Insert(i, block);
					FlattenRank(r);
					running = best;
					for (var k = i; k < high; k++)
					{
						running += SwapStep(r, list, k);
						costs[k + 1] = running;
					}

					list.RemoveAt(high);
					list.Insert(i, block);
					var bestAt = i;
					for (var j = low; j <= high; j++)
					{
						if (j != i && costs[j] < best - 1e-9)
						{
							best = costs[j];
							bestAt = j;
						}
					}

					if (bestAt != i)
					{
						list.RemoveAt(i);
						list.Insert(bestAt, block);
						improved = true;
					}

					FlattenRank(r);
				}
			}

			if (!improved || Steps >= stepLimit)
			{
				break;
			}
		}

		// The swap rule: two edges that leave one node side by side and cross further on trade places from the node up to
		// the crossing, and two that enter one node trade places from the crossing on. No single move finds this, because
		// moving one item only moves the crossing along. A trade is kept when the cost falls.
		List<int> ListOf(int item) => items[item].Group >= 0 ? inner[items[item].Rank, items[item].Group] : top[items[item].Rank];

		bool Trade(int x, int y)
		{
			var list = ListOf(x);
			if (!ReferenceEquals(list, ListOf(y)))
			{
				return false;
			}

			var i = list.IndexOf(x);
			var j = list.IndexOf(y);
			if (i < 0 || j < 0)
			{
				return false;
			}

			(list[i], list[j]) = (list[j], list[i]);
			return true;
		}

		// The items of each edge, from its source outward and from its target outward.
		var fromSourcePath = new List<int>?[m2];
		var fromTargetPath = new List<int>?[m2];
		for (var e = 0; e < m2; e++)
		{
			if (chains[e] is { } chain)
			{
				var forward = new List<int>(chain.Count);
				var backward = new List<int>(chain.Count);
				for (var k = 0; k < chain.Count; k++)
				{
					forward.Add(segs[chain[k]].To);
					backward.Add(segs[chain[chain.Count - 1 - k]].From);
				}

				fromSourcePath[e] = forward;
				fromTargetPath[e] = backward;
			}
		}

		// The edges that leave each node and the edges that enter it, in edge order, so the rule looks only at pairs that
		// share an end.
		var leaving = new List<int>[n];
		var entering = new List<int>[n];
		for (var v = 0; v < n; v++)
		{
			leaving[v] = [];
			entering[v] = [];
		}

		for (var e = 0; e < m2; e++)
		{
			if (chains[e] is not null)
			{
				leaving[Ends(e).A].Add(e);
				entering[Ends(e).B].Add(e);
			}
		}

		var touched = new List<int>();
		var affected = new List<int>();
		var fresh = new double[ranks];
		var marked = new bool[ranks + 1];

		bool TryTrade(int e1, int e2, bool fromSource)
		{
			var p1 = (fromSource ? fromSourcePath : fromTargetPath)[e1]!;
			var p2 = (fromSource ? fromSourcePath : fromTargetPath)[e2]!;
			var first = Math.Sign(pos[p1[0]] - pos[p2[0]]);
			var flip = -1;
			for (var k = 1; first != 0 && k < Math.Min(p1.Count, p2.Count); k++)
			{
				var sign = Math.Sign(pos[p1[k]] - pos[p2[k]]);
				if (sign == 0)
				{
					break;
				}

				if (sign != first)
				{
					flip = k;
					break;
				}
			}

			if (flip < 0)
			{
				return false;
			}

			var traded = 0;
			var whole = true;
			for (var k = 0; k < flip && whole; k++)
			{
				whole = items[p1[k]].Kind == DummyKind && items[p2[k]].Kind == DummyKind && Trade(p1[k], p2[k]);
				traded += whole ? 1 : 0;
			}

			if (!whole)
			{
				for (var k = 0; k < traded; k++)
				{
					Trade(p1[k], p2[k]);
				}

				return false;
			}

			// A trade moves items in a few ranks, so only the channels beside those ranks are counted again.
			Trades++;
			touched.Clear();
			affected.Clear();
			for (var k = 0; k < traded; k++)
			{
				var r = items[p1[k]].Rank;
				touched.Add(r);
				FlattenRank(r);
			}

			foreach (var r in touched)
			{
				for (var q = r - 1; q <= r; q++)
				{
					if (q >= 0 && !marked[q])
					{
						marked[q] = true;
						affected.Add(q);
					}
				}
			}

			var cost = best;
			foreach (var q in affected)
			{
				marked[q] = false;
				fresh[q] = ChannelCost(q);
				cost += fresh[q] - channel[q];
			}

			if (cost < best - 1e-9)
			{
				best = cost;
				foreach (var q in affected)
				{
					channel[q] = fresh[q];
				}

				Swaps++;
				return true;
			}

			for (var k = 0; k < traded; k++)
			{
				Trade(p1[k], p2[k]);
			}

			foreach (var r in touched)
			{
				FlattenRank(r);
			}

			return false;
		}

		bool Uncross()
		{
			for (var e1 = 0; e1 < m2; e1++)
			{
				if (chains[e1] is null)
				{
					continue;
				}

				// The later edges that share this edge's source or its target, in edge order, the source side first.
				var bySource = leaving[Ends(e1).A];
				var byTarget = entering[Ends(e1).B];
				var i = bySource.BinarySearch(e1) + 1;
				var j = byTarget.BinarySearch(e1) + 1;
				while (i < bySource.Count || j < byTarget.Count)
				{
					if (++Checked > CheckLimit || Trades >= TradeLimit || Compared > CompareLimit)
					{
						return false;
					}

					var fromSource = j >= byTarget.Count || (i < bySource.Count && bySource[i] <= byTarget[j]);
					var e2 = fromSource ? bySource[i++] : byTarget[j++];
					if (TryTrade(e1, e2, fromSource))
					{
						return true;
					}
				}
			}

			return false;
		}

		Cost();

		SearchMs = phase.Elapsed.TotalMilliseconds;
		phase.Restart();
		Swaps = 0;
		for (var round = 0; swaps && round < 100 && Uncross(); round++)
		{
		}

		SwapMs = phase.Elapsed.TotalMilliseconds;
		phase.Restart();

		// Everything after the order is fixed: ports, coordinates, tracks and routes. It can run again on a changed order.
		(Diagram Drawn, Drawing Drawing) Build()
		{
			foreach (var seg in segs)
			{
				seg.Track = -1;
			}

			for (var v = 0; v < n; v++)
			{
				items[nodeItem[v]].Breadth = horizontal ? d.Nodes[v].Height : d.Nodes[v].Width;
			}

			Flatten();

			// Ports: each side's ports follow the order of the items they lead to, and the node grows to hold them.
			Comparison<int> byTarget = (a, b) => pos[segs[a].To].CompareTo(pos[segs[b].To]);
			Comparison<int> bySource = (a, b) => pos[segs[a].From].CompareTo(pos[segs[b].From]);
			foreach (var item in items)
			{
				if (item.Kind != NodeKind)
				{
					continue;
				}

				item.Out.Sort(byTarget);
				item.In.Sort(bySource);
				var k = item.Out.Count;
				var step = k > 1 ? Math.Clamp((item.Breadth - 16) / (k - 1), pitch, 20) : 0;
				for (var i = 0; i < k; i++)
				{
					segs[item.Out[i]].FromPort = (i - (k - 1) / 2.0) * step;
				}

				var at = 0.0;
				var offsets = new double[item.In.Count];
				for (var i = 1; i < item.In.Count; i++)
				{
					var a = segs[item.In[i - 1]].LabelBreadth;
					var b = segs[item.In[i]].LabelBreadth;
					at += Math.Max(pitch, a + b > 0 ? (a + b) / 2 + 6 : 0);
					offsets[i] = at;
				}

				for (var i = 0; i < item.In.Count; i++)
				{
					segs[item.In[i]].ToPort = offsets[i] - at / 2;
				}

				item.Breadth = Math.Max(item.Breadth, Math.Max((k - 1) * step, at) + 16);
			}

			// Cross coordinates: stack each rank, push every band down until its two borders line up across its ranks, then
			// slide each item toward the items it joins, as far as its neighbours leave room.
			double Gap(Item a, Item b) => b.Kind == TopKind ? 30
				: a.Kind == TopKind ? 4
				: b.Kind == BottomKind ? 4
				: a.Kind == BottomKind ? 30
				: a.Kind == DummyKind && b.Kind == DummyKind ? pitch
				: a.Kind == DummyKind || b.Kind == DummyKind ? 22
				: nodeGap;
			for (var r = 0; r < ranks; r++)
			{
				for (var i = 0; i < flat[r].Count; i++)
				{
					var item = items[flat[r][i]];
					item.Start = i == 0 ? 0 : items[flat[r][i - 1]].End + Gap(items[flat[r][i - 1]], item);
				}
			}

			void Align(int[,] border)
			{
				for (var g = 0; g < groups; g++)
				{
					var line = double.NegativeInfinity;
					for (var r = groupFirst[g]; r <= groupLast[g]; r++)
					{
						line = Math.Max(line, items[border[r, g]].Start);
					}

					for (var r = groupFirst[g]; r <= groupLast[g]; r++)
					{
						var delta = line - items[border[r, g]].Start;
						if (delta > 1e-9)
						{
							for (var i = pos[border[r, g]]; i < flat[r].Count; i++)
							{
								items[flat[r][i]].Start += delta;
							}
						}
					}
				}
			}

			for (var round = 0; round < 50; round++)
			{
				Align(borderTop);
				Align(borderBottom);
			}

			var wanted = new List<double>();
			void Slide(int r, bool fromPrevious, bool downward)
			{
				var list = flat[r];
				for (var step = 0; step < list.Count; step++)
				{
					var i = downward ? step : list.Count - 1 - step;
					var item = items[list[i]];
					if (item.Kind is TopKind or BottomKind)
					{
						continue;
					}

					wanted.Clear();
					foreach (var s in fromPrevious ? item.In : item.Out)
					{
						var seg = segs[s];
						wanted.Add(fromPrevious ? items[seg.From].Centre + seg.FromPort - seg.ToPort : items[seg.To].Centre + seg.ToPort - seg.FromPort);
					}

					if (wanted.Count == 0)
					{
						continue;
					}

					wanted.Sort();
					var centre = wanted.Count % 2 == 1 ? wanted[wanted.Count / 2] : (wanted[wanted.Count / 2 - 1] + wanted[wanted.Count / 2]) / 2;
					var low = i == 0 ? double.NegativeInfinity : items[list[i - 1]].End + Gap(items[list[i - 1]], item);
					var high = i == list.Count - 1 ? double.PositiveInfinity : items[list[i + 1]].Start - Gap(item, items[list[i + 1]]) - item.Breadth;
					if (low <= high)
					{
						item.Start = Math.Clamp(centre - item.Breadth / 2, low, high);
					}
				}
			}

			// The dummies of one long edge move to one line together, when every rank they pass has room there.
			void Straighten()
			{
				for (var e = 0; e < m2; e++)
				{
					if (chains[e] is not { Count: > 1 } chain)
					{
						continue;
					}

					var low = double.NegativeInfinity;
					var high = double.PositiveInfinity;
					for (var k = 0; k + 1 < chain.Count; k++)
					{
						var item = items[segs[chain[k]].To];
						var list = flat[item.Rank];
						var i = pos[segs[chain[k]].To];
						low = Math.Max(low, i == 0 ? double.NegativeInfinity : items[list[i - 1]].End + Gap(items[list[i - 1]], item));
						high = Math.Min(high, i == list.Count - 1 ? double.PositiveInfinity : items[list[i + 1]].Start - Gap(item, items[list[i + 1]]) - item.Breadth);
					}

					if (low > high)
					{
						continue;
					}

					var first = segs[chain[0]];
					var last = segs[chain[^1]];
					var fromSource = items[first.From].Centre + first.FromPort - pitch / 2;
					var fromTarget = items[last.To].Centre + last.ToPort - pitch / 2;
					var start = fromSource >= low && fromSource <= high ? fromSource : fromTarget >= low && fromTarget <= high ? fromTarget : Math.Clamp(fromSource, low, high);
					for (var k = 0; k + 1 < chain.Count; k++)
					{
						items[segs[chain[k]].To].Start = start;
					}
				}
			}

			for (var round = 0; round < 12; round++)
			{
				Straighten();
				for (var r = 1; r < ranks; r++)
				{
					Slide(r, true, round % 2 == 0);
					Slide(r, true, round % 2 != 0);
				}

				for (var r = ranks - 2; r >= 0; r--)
				{
					Slide(r, false, round % 2 == 0);
					Slide(r, false, round % 2 != 0);
				}
			}

			Straighten();

			// Flow coordinates: a rank is as deep as its deepest node, and the channel after it holds one track for each jog
			// that would otherwise share a line, then room for the labels of the edges that end in the next rank.
			var depth = new double[n];
			var levelDepth = new double[ranks];
			for (var v = 0; v < n; v++)
			{
				depth[v] = horizontal ? d.Nodes[v].Width : d.Nodes[v].Height;
				levelDepth[rank[v]] = Math.Max(levelDepth[rank[v]], depth[v]);
			}

			double FromY(Seg s) => items[s.From].Centre + s.FromPort;
			double ToY(Seg s) => items[s.To].Centre + s.ToPort;
			var levelStart = new double[ranks];
			var trackBase = new double[ranks];
			Comparison<int> upward = (a, b) => FromY(segs[a]).CompareTo(FromY(segs[b]));
			Comparison<int> downward = (a, b) => FromY(segs[b]).CompareTo(FromY(segs[a]));
			var ups = new List<int>();
			var downs = new List<int>();
			for (var r = 0; r + 1 < ranks; r++)
			{
				ups.Clear();
				downs.Clear();
				var labelZone = 0.0;
				foreach (var s in segsOfRank[r])
				{
					var seg = segs[s];
					labelZone = Math.Max(labelZone, seg.LabelDepth > 0 ? seg.LabelDepth + 8 : 0);
					if (ToY(seg) < FromY(seg) - 1e-6)
					{
						ups.Add(s);
					}
					else if (ToY(seg) > FromY(seg) + 1e-6)
					{
						downs.Add(s);
					}
				}

				// Of two jogs that go up, the upper takes the earlier track, and of two that go down, the lower does. That
				// order keeps two edges that do not swap sides from crossing in the channel. The branches that leave one
				// shared line are one net and take one track together.
				ups.Sort(upward);
				downs.Sort(downward);
				var sequence = new List<int>(ups);
				sequence.AddRange(downs);
				var nets = new List<(int Key, double Low, double High, List<int> Members)>();
				foreach (var s in sequence)
				{
					var seg = segs[s];
					var key = items[seg.From].Kind == DummyKind && items[seg.From].Out.Count > 1 ? seg.From : -(s + 1);
					var low = Math.Min(FromY(seg), ToY(seg));
					var high = Math.Max(FromY(seg), ToY(seg));
					var at = -1;
					for (var k = 0; k < nets.Count && at < 0; k++)
					{
						at = nets[k].Key == key ? k : -1;
					}

					if (at < 0)
					{
						nets.Add((key, low, high, [s]));
					}
					else
					{
						nets[at].Members.Add(s);
						nets[at] = (key, Math.Min(nets[at].Low, low), Math.Max(nets[at].High, high), nets[at].Members);
					}
				}

				// A net that leaves a line turns off before a net that arrives on the same line comes in, or the two would
				// share a stretch of it. After a net moves up, the scan goes on from where it moved to: every pair before
				// that place was already looked at and is unchanged.
				var movesLeft = nets.Count;
				for (var i = 0; i < nets.Count && movesLeft > 0; i++)
				{
					for (var j = i + 1; j < nets.Count && movesLeft > 0; j++)
					{
						var leavesFirst = false;
						foreach (var x in nets[j].Members)
						{
							foreach (var y in nets[i].Members)
							{
								leavesFirst |= Math.Abs(FromY(segs[x]) - ToY(segs[y])) < pitch / 2 && Math.Abs(FromY(segs[y]) - ToY(segs[x])) >= pitch / 2;
							}
						}

						if (leavesFirst)
						{
							var net = nets[j];
							nets.RemoveAt(j);
							nets.Insert(i, net);
							movesLeft--;
							j = i;
						}
					}
				}

				var tracks = 0;
				var netTrack = new int[nets.Count];
				for (var i = 0; i < nets.Count; i++)
				{
					var track = 0;
					for (var j = 0; j < i; j++)
					{
						if (Math.Min(nets[i].High, nets[j].High) - Math.Max(nets[i].Low, nets[j].Low) > -pitch / 2)
						{
							track = Math.Max(track, netTrack[j] + 1);
						}
					}

					netTrack[i] = track;
					foreach (var s in nets[i].Members)
					{
						segs[s].Track = track;
					}

					tracks = Math.Max(tracks, track + 1);
				}

				trackBase[r] = levelStart[r] + levelDepth[r] + rankGap / 2;
				levelStart[r + 1] = levelStart[r] + levelDepth[r] + rankGap + Math.Max(tracks - 1, 0) * pitch + labelZone;
			}

			var total = levelStart[ranks - 1] + levelDepth[ranks - 1];
			var minCross = double.PositiveInfinity;
			var maxCross = double.NegativeInfinity;
			foreach (var item in items)
			{
				minCross = Math.Min(minCross, item.Start);
				maxCross = Math.Max(maxCross, item.End);
			}

			Point Page(double c, double t)
			{
				var along = d.Reversed ? total - t : t;
				return horizontal ? new Point(along, c - minCross) : new Point(c - minCross, along);
			}

			var drawn = new Diagram { Id = d.Id, Repo = d.Repo, Direction = d.Direction, Edges = d.Edges, GroupList = d.GroupList, Groups = d.Groups };
			var drawing = new Drawing
			{
				X = new double[n],
				Y = new double[n],
				Routes = [],
				Labels = [],
				Width = horizontal ? total : maxCross - minCross,
				Height = horizontal ? maxCross - minCross : total,
			};
			for (var v = 0; v < n; v++)
			{
				var item = items[nodeItem[v]];
				var node = d.Nodes[v];
				drawn.Nodes.Add(new Node
				{
					Id = node.Id,
					Label = node.Label,
					Shape = node.Shape,
					Declared = node.Declared,
					Width = horizontal ? node.Width : item.Breadth,
					Height = horizontal ? item.Breadth : node.Height,
				});
				var at = Page(item.Centre, levelStart[rank[v]] + levelDepth[rank[v]] / 2);
				drawing.X[v] = at.X;
				drawing.Y[v] = at.Y;
			}

			List<Point> points = [];
			void Add(double c, double t)
			{
				var p = Page(c, t);
				if (points.Count > 0 && Math.Abs(points[^1].X - p.X) < 1e-6 && Math.Abs(points[^1].Y - p.Y) < 1e-6)
				{
					return;
				}

				if (points.Count > 1)
				{
					var a = points[^2];
					var b = points[^1];
					if ((Math.Abs(a.X - b.X) < 1e-6 && Math.Abs(b.X - p.X) < 1e-6) || (Math.Abs(a.Y - b.Y) < 1e-6 && Math.Abs(b.Y - p.Y) < 1e-6))
					{
						points[^1] = p;
						return;
					}
				}

				points.Add(p);
			}

			for (var e = 0; e < m2; e++)
			{
				if (chains[e] is not { } chain)
				{
					continue;
				}

				points = [];

				foreach (var s in chain)
				{
					var seg = segs[s];
					var from = items[seg.From];
					var to = items[seg.To];
					var r = from.Rank;
					var startT = from.Kind == NodeKind ? levelStart[r] + levelDepth[r] / 2 + depth[from.Node] / 2 : levelStart[r];
					var endT = to.Kind == NodeKind ? levelStart[r + 1] + levelDepth[r + 1] / 2 - depth[to.Node] / 2 : levelStart[r + 1] + levelDepth[r + 1];
					Add(FromY(seg), startT);
					if (seg.Track >= 0)
					{
						var at = trackBase[r] + seg.Track * pitch;
						Add(FromY(seg), at);
						Add(ToY(seg), at);
					}

					Add(ToY(seg), endT);
					if (seg.LabelDepth > 0)
					{
						var centre = Page(ToY(seg), levelStart[r + 1] - 10 - seg.LabelDepth / 2);
						drawing.Labels.Add(new LabelBox(e, centre.X, centre.Y, d.Edges[e].LabelWidth, d.Edges[e].LabelHeight));
					}
				}

				if (turned[e])
				{
					points.Reverse();
				}

				drawing.Routes.Add(new Route(e, d.Edges[e].From, points));
			}

			for (var g = 0; g < groups; g++)
			{
				var first = double.PositiveInfinity;
				var last = double.NegativeInfinity;
				for (var v = 0; v < n; v++)
				{
					if (group[v] == g)
					{
						var centre = levelStart[rank[v]] + levelDepth[rank[v]] / 2;
						first = Math.Min(first, centre - depth[v] / 2 - 16);
						last = Math.Max(last, centre + depth[v] / 2 + 16);
					}
				}

				var a = Page(items[borderTop[groupFirst[g], g]].Start, first);
				var b = Page(items[borderBottom[groupFirst[g], g]].End, last);
				var label = byId[groupIds[g]].Label;
				var width = Math.Abs(a.X - b.X);
				var title = label.Length * 13 * 0.56 + 24;
				if (title > width)
				{
					if (groupLast[g] == ranks - 1 && horizontal && !d.Reversed)
					{
						width = title;
					}
					else
					{
						label = label[..Math.Max(1, (int)((width - 30) / (13 * 0.56)))] + "…";
					}
				}

				var frame = new Frame(label, Math.Min(a.X, b.X), Math.Min(a.Y, b.Y), width, Math.Abs(a.Y - b.Y));
				drawing.Frames.Add(frame);
				drawing.Width = Math.Max(drawing.Width, frame.X + frame.Width);
				drawing.Height = Math.Max(drawing.Height, frame.Y + frame.Height);
			}

			return (drawn, drawing);
		}

		var result = Build();
		BuildMs = phase.Elapsed.TotalMilliseconds;
		phase.Restart();
		Trials = 0;
		if (!refine)
		{
			if (slides)
			{
				var kept = new HashSet<int>();
				for (var e = 0; e < m2; e++)
				{
					if (joined[e])
					{
						kept.Add(e);
					}
				}

				Slides = Cleanup.Apply(result.Drawn, result.Drawing, pitch, kept: kept, workLimit: items.Count > CrowdedItems ? CrowdedSlideWork : 0);
			}

			SlideMs = phase.Elapsed.TotalMilliseconds;

			return result;
		}

		// The second pass: the same moves as the search, but each one is judged on the finished drawing by the scorer,
		// so it sees bends and detours that the crossing count between two ranks cannot.
		double Judge((Diagram Drawn, Drawing Drawing) r)
		{
			var score = Scorer.Measure(r.Drawn, null, r.Drawing);
			return (score.PassesGate ? 0 : 1e6) + score.Crossings * 6 + score.Bends + score.Length / 40;
		}

		var judged = Judge(result);
		for (var round = 0; round < 4; round++)
		{
			var improved = false;
			foreach (var (_, list) in Lists())
			{
				for (var i = 0; i < list.Count; i++)
				{
					var bestAt = i;
					var block = list[i];
					for (var j = 0; j < list.Count; j++)
					{
						if (j == i)
						{
							continue;
						}

						list.RemoveAt(i);
						list.Insert(j, block);
						if (Cost() < 1e9)
						{
							Trials++;
							var trial = Judge(Build());
							if (trial < judged - 1e-9)
							{
								judged = trial;
								bestAt = j;
							}
						}

						list.RemoveAt(j);
						list.Insert(i, block);
					}

					if (bestAt != i)
					{
						list.RemoveAt(i);
						list.Insert(bestAt, block);
						improved = true;
					}
				}
			}

			if (!improved)
			{
				break;
			}
		}

		return Build();
	}

	/// <summary>The number of drawings the second pass of the last call built and judged.</summary>
	public static int Trials;

	/// <summary>The number of slides the last call kept.</summary>
	public static int Slides;

	/// <summary>The number of trades the swap rule of the last call kept.</summary>
	public static int Swaps;

	/// <summary>
	/// The work each search stage may do on one diagram. A stage that reaches its limit stops and keeps the best order it
	/// has. The limits count steps and not time, so the same diagram always gives the same drawing.
	/// </summary>
	/// <summary>The number of items above which a diagram is crowded, and the steps its search may then take.</summary>
	public static int CrowdedItems = 1500;

	public static long CrowdedStepLimit = 300_000;

	/// <summary>The work the slide rules may do on a crowded diagram.</summary>
	public static long CrowdedSlideWork = 5_000_000;

	/// <summary>How many places a block is walked each way in its rank when the search looks for a better place.</summary>
	public static int Reach = 1_000_000;

	public static long StepLimit = 2_000_000, TradeLimit = 400, CheckLimit = 20_000_000, CompareLimit = 400_000_000;

	/// <summary>How many swaps the search of the last call scored, and how many trades its swap rule scored.</summary>
	public static long Steps, Trades;

	/// <summary>How many pairs of segments the full cost of the last call compared, and how many pairs of edges its swap rule looked at.</summary>
	public static long Compared, Checked;

	/// <summary>The ranks, the items and the longest rank of the last call.</summary>
	public static int Ranks, Items, Longest;

	/// <summary>The time the last call spent in each stage, in milliseconds.</summary>
	public static double SearchMs, SwapMs, BuildMs, SlideMs;
}
