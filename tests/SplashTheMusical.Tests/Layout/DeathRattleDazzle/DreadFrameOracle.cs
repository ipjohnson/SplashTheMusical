using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Tests.Layout.DeathRattleDazzle;

/// <summary>
/// Whether any order of the items of the ranks a layout left in its <see cref="DreadScratch"/> keeps every segment out
/// of the bands that hold neither end of its edge. It is the judge of the exception to the gate's rule that a trace
/// enters a frame only when the frame's group holds one of its ends: some graphs have no such order on their ranks.
/// </summary>
/// <remarks>
/// It tries every order of the siblings of every band, and for each decides by 2-satisfiability, with Tarjan's strongly
/// connected components, whether the items that lie in a band's own list can take sides of its bands that pass none.
/// It shares no code with <see cref="DreadClauses"/>, which decides the same with other means in the engine, and it
/// takes the ranks, the dummies and the bands each dummy lies in as the engine made them.
/// </remarks>
internal static class DreadFrameOracle
{
	/// <summary>
	/// Whether some order keeps every segment of the layout in <paramref name="s"/> out of foreign bands, or null when
	/// the siblings have more than <paramref name="mostOrders"/> orders.
	/// </summary>
	public static bool? Avoidable(DreadScratch s, int mostOrders = 100_000)
	{
		var bands = s.BandCount;
		var children = new List<int>[bands + 1];
		for (var p = 0; p <= bands; p++)
		{
			children[p] = [];
		}

		for (var b = 0; b < bands; b++)
		{
			children[s.BandParent[b] + 1].Add(b);
		}

		var contexts = Enumerable.Range(0, bands + 1).Where(p => children[p].Count >= 2).ToList();
		long combos = 1;
		foreach (var p in contexts)
		{
			for (var i = 2; i <= children[p].Count; i++)
			{
				combos *= i;
			}

			if (combos > mostOrders)
			{
				return null;
			}
		}

		var perms = contexts.Select(p => Permutations(children[p]).ToList()).ToList();
		var pos = new int[bands];
		for (var p = 0; p <= bands; p++)
		{
			for (var i = 0; i < children[p].Count; i++)
			{
				pos[children[p][i]] = i;
			}
		}

		var index = new int[contexts.Count];
		while (true)
		{
			for (var c = 0; c < contexts.Count; c++)
			{
				var perm = perms[c][index[c]];
				for (var i = 0; i < perm.Count; i++)
				{
					pos[perm[i]] = i;
				}
			}

			if (Satisfiable(s, children, pos))
			{
				return true;
			}

			var k = 0;
			while (k < contexts.Count && ++index[k] == perms[k].Count)
			{
				index[k] = 0;
				k++;
			}

			if (k == contexts.Count)
			{
				return false;
			}
		}
	}

	private static IEnumerable<List<int>> Permutations(List<int> items)
	{
		if (items.Count <= 1)
		{
			yield return [.. items];
			yield break;
		}

		for (var i = 0; i < items.Count; i++)
		{
			var rest = items.Where((_, j) => j != i).ToList();
			foreach (var p in Permutations(rest))
			{
				p.Insert(0, items[i]);
				yield return p;
			}
		}
	}

	private static bool Holds(DreadScratch s, int b, int inner)
	{
		for (var x = inner; x >= 0; x = s.BandParent[x])
		{
			if (x == b)
			{
				return true;
			}
		}

		return false;
	}

	private static int Under(DreadScratch s, int band, int parent)
	{
		var child = -1;
		for (var b = band; ; b = s.BandParent[b])
		{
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

	private static bool Satisfiable(DreadScratch s, List<int>[] children, int[] pos)
	{
		var bands = s.BandCount;
		var varStart = new int[s.ItemCount];
		var vars = 0;
		for (var i = 0; i < s.ItemCount; i++)
		{
			varStart[i] = -1;
			var kind = s.ItemKind[i];
			if (kind == DreadItemKind.Top || kind == DreadItemKind.Bottom)
			{
				continue;
			}

			var k = children[s.ItemBand[i] + 1].Count;
			if (k > 0)
			{
				varStart[i] = vars;
				vars += k;
			}
		}

		var graph = new List<int>[2 * vars];
		for (var v = 0; v < 2 * vars; v++)
		{
			graph[v] = [];
		}

		var contradiction = false;
		void Imply(int a, int b)
		{
			graph[a].Add(b);
			graph[b ^ 1].Add(a ^ 1);
		}

		// Literal 2v is "left of", 2v+1 is "right of". A side is a literal >= 0, or -1 for a constant left, -2 for right.
		int Side(int item, int f)
		{
			var child = f;
			var ctx = s.BandParent[f];
			while (true)
			{
				var u = Under(s, s.ItemBand[item], ctx);
				if (u == -2)
				{
					child = ctx;
					ctx = s.BandParent[ctx];
					continue;
				}

				if (u == -1)
				{
					return 2 * (varStart[item] + pos[child]);
				}

				return pos[u] < pos[child] ? -1 : -2;
			}
		}

		for (var i = 0; i < s.ItemCount; i++)
		{
			if (varStart[i] < 0)
			{
				continue;
			}

			var k = children[s.ItemBand[i] + 1].Count;
			for (var t = 0; t + 1 < k; t++)
			{
				Imply(2 * (varStart[i] + t), 2 * (varStart[i] + t + 1));
			}
		}

		for (var seg = 0; seg < s.SegmentCount; seg++)
		{
			var a = s.SegmentFrom[seg];
			var c = s.SegmentTo[seg];
			var r = s.ItemRank[a];
			var e = s.SegmentEdge[seg];
			for (var f = 0; f < bands; f++)
			{
				if (s.BandFirst[f] > r || s.BandLast[f] <= r || Holds(s, f, s.NodeBand[s.EdgeTail[e]]) || Holds(s, f, s.NodeBand[s.EdgeHead[e]]))
				{
					continue;
				}

				var sa = Side(a, f);
				var sc = Side(c, f);
				if (sa < 0 && sc < 0)
				{
					contradiction |= sa != sc;
				}
				else if (sa >= 0 && sc >= 0)
				{
					Imply(sa, sc);
					Imply(sc, sa);
				}
				else
				{
					var lit = sa >= 0 ? sa : sc;
					var constant = sa >= 0 ? sc : sa;
					// constant -1: left, so lit must be true.
					if (constant == -1)
					{
						graph[lit ^ 1].Add(lit);
					}
					else
					{
						graph[lit].Add(lit ^ 1);
					}
				}
			}
		}

		if (contradiction)
		{
			return false;
		}

		var n = 2 * vars;
		var idx = new int[n];
		var low = new int[n];
		var comp = new int[n];
		var on = new bool[n];
		Array.Fill(idx, -1);
		var stack = new Stack<int>();
		var counter = 0;
		var comps = 0;
		void Visit(int v)
		{
			idx[v] = low[v] = counter++;
			stack.Push(v);
			on[v] = true;
			foreach (var w in graph[v])
			{
				if (idx[w] < 0)
				{
					Visit(w);
					low[v] = Math.Min(low[v], low[w]);
				}
				else if (on[w])
				{
					low[v] = Math.Min(low[v], idx[w]);
				}
			}

			if (low[v] == idx[v])
			{
				int w;
				do
				{
					w = stack.Pop();
					on[w] = false;
					comp[w] = comps;
				}
				while (w != v);
				comps++;
			}
		}

		for (var v = 0; v < n; v++)
		{
			if (idx[v] < 0)
			{
				Visit(v);
			}
		}

		for (var v = 0; v < vars; v++)
		{
			if (comp[2 * v] == comp[2 * v + 1])
			{
				return false;
			}
		}

		return true;
	}
}
