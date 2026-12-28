namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The rank stage: the longest path from the sources, then up to eight passes that move a node toward the side it has
/// more edges on, as far as its nearest neighbour there allows. Ports take the rank before the first and after the last.
/// </summary>
/// <remarks>
/// It follows <c>rank</c> of <c>layered.ts</c> in pele 1.13.0, MIT, which <c>@mermaid-js/core</c> 13.0.0 keeps. The
/// longest path is the initial ranking <c>init_rank</c> of section 2.3 of Gansner, Koutsofios, North and Vo, "A
/// technique for drawing directed graphs", IEEE Transactions on Software Engineering 19(3), 1993. The passes are pele's.
/// </remarks>
internal static class DreadRanks
{
	private const int Passes = 8;

	/// <summary>
	/// How many ranks an edge of least length 1 spans: 2 when an edge has a label or two edges join the same two nodes,
	/// so every edge has a rank between its ends for a label or a bend, and 1 otherwise.
	/// </summary>
	public static int Step(DreadLevel level, DreadScratch scratch)
	{
		var n = level.NodeCount;
		var m = level.EdgeCount;
		for (var i = 0; i < m; i++)
		{
			if (level.EdgeLabelWidth[i] > 0)
			{
				return 2;
			}
		}

		scratch.Start = DreadScratch.Ints(scratch.Start, n + 1);
		scratch.Fill = DreadScratch.Ints(scratch.Fill, n);
		scratch.Out = DreadScratch.Ints(scratch.Out, m);
		scratch.Stamp = DreadScratch.Ints(scratch.Stamp, n);
		var start = scratch.Start;
		var fill = scratch.Fill;
		var others = scratch.Out;
		var stamp = scratch.Stamp;
		Array.Clear(start, 0, n + 1);
		Array.Clear(stamp, 0, n);
		for (var i = 0; i < m; i++)
		{
			start[Math.Min(level.EdgeTail[i], level.EdgeHead[i]) + 1]++;
		}

		for (var i = 0; i < n; i++)
		{
			start[i + 1] += start[i];
		}

		Array.Copy(start, fill, n);
		for (var i = 0; i < m; i++)
		{
			others[fill[Math.Min(level.EdgeTail[i], level.EdgeHead[i])]++] = Math.Max(level.EdgeTail[i], level.EdgeHead[i]);
		}

		for (var a = 0; a < n; a++)
		{
			for (var k = start[a]; k < start[a + 1]; k++)
			{
				if (stamp[others[k]] == a + 1)
				{
					return 2;
				}

				stamp[others[k]] = a + 1;
			}
		}

		return 1;
	}

	public static void Run(DreadLevel level, DreadScratch scratch, int step)
	{
		var n = level.NodeCount;
		var m = level.EdgeCount;
		var kind = level.NodeKind;
		scratch.From = DreadScratch.Ints(scratch.From, m);
		scratch.To = DreadScratch.Ints(scratch.To, m);
		scratch.Length = DreadScratch.Ints(scratch.Length, m);
		scratch.OutStart = DreadScratch.Ints(scratch.OutStart, n + 1);
		scratch.InStart = DreadScratch.Ints(scratch.InStart, n + 1);
		scratch.OutEdges = DreadScratch.Ints(scratch.OutEdges, m);
		scratch.InEdges = DreadScratch.Ints(scratch.InEdges, m);
		scratch.Fill = DreadScratch.Ints(scratch.Fill, n);
		scratch.Cursor = DreadScratch.Ints(scratch.Cursor, n);
		scratch.Rank = DreadScratch.Ints(scratch.Rank, n);
		scratch.InDegree = DreadScratch.Ints(scratch.InDegree, n);
		scratch.Topo = DreadScratch.Ints(scratch.Topo, n);
		var from = scratch.From;
		var to = scratch.To;
		var len = scratch.Length;
		var outStart = scratch.OutStart;
		var inStart = scratch.InStart;
		var outE = scratch.OutEdges;
		var inE = scratch.InEdges;
		var r = scratch.Rank;
		var indeg = scratch.InDegree;
		var topo = scratch.Topo;
		Array.Clear(outStart, 0, n + 1);
		Array.Clear(inStart, 0, n + 1);
		for (var i = 0; i < m; i++)
		{
			var a = level.EdgeTurned[i] ? level.EdgeHead[i] : level.EdgeTail[i];
			var b = level.EdgeTurned[i] ? level.EdgeTail[i] : level.EdgeHead[i];
			from[i] = a;
			to[i] = b;
			len[i] = (int)(Math.Max(1, level.EdgeMinLen[i]) * step);
			outStart[a + 1]++;
			inStart[b + 1]++;
		}

		for (var i = 0; i < n; i++)
		{
			outStart[i + 1] += outStart[i];
			inStart[i + 1] += inStart[i];
		}

		var outFill = scratch.Fill;
		var inFill = scratch.Cursor;
		Array.Copy(outStart, outFill, n);
		Array.Copy(inStart, inFill, n);
		for (var i = 0; i < m; i++)
		{
			outE[outFill[from[i]]++] = i;
			inE[inFill[to[i]]++] = i;
		}

		// Start ports go above every node later, so they do not push their targets down a rank.
		for (var i = 0; i < n; i++)
		{
			r[i] = kind[i] == DreadKind.StartPort ? -step : 0;
			indeg[i] = inStart[i + 1] - inStart[i];
		}

		var count = 0;
		for (var i = 0; i < n; i++)
		{
			if (indeg[i] == 0)
			{
				topo[count++] = i;
			}
		}

		for (var q = 0; q < count; q++)
		{
			var v = topo[q];
			for (var k = outStart[v]; k < outStart[v + 1]; k++)
			{
				var ei = outE[k];
				var w = to[ei];
				if (r[v] + len[ei] > r[w])
				{
					r[w] = r[v] + len[ei];
				}

				if (--indeg[w] == 0)
				{
					topo[count++] = w;
				}
			}
		}

		// The longest path leaves a loosely joined node far from its neighbours.
		for (var pass = 0; pass < Passes; pass++)
		{
			var changed = false;
			for (var q = count - 1; q >= 0; q--)
			{
				var v = topo[q];
				var ins = inStart[v + 1] - inStart[v];
				var outs = outStart[v + 1] - outStart[v];
				if (ins == outs)
				{
					continue;
				}

				int next;
				if (outs > ins)
				{
					next = int.MaxValue;
					for (var k = outStart[v]; k < outStart[v + 1]; k++)
					{
						var ei = outE[k];
						next = Math.Min(next, r[to[ei]] - len[ei]);
					}
				}
				else
				{
					next = int.MinValue;
					for (var k = inStart[v]; k < inStart[v + 1]; k++)
					{
						var ei = inE[k];
						next = Math.Max(next, r[from[ei]] + len[ei]);
					}
				}

				if (next != r[v])
				{
					r[v] = next;
					changed = true;
				}
			}

			if (!changed)
			{
				break;
			}
		}

		var any = false;
		var min = 0;
		var max = 0;
		var startPorts = false;
		for (var i = 0; i < n; i++)
		{
			if (kind[i] == DreadKind.StartPort)
			{
				startPorts = true;
			}

			if (kind[i] == DreadKind.StartPort || kind[i] == DreadKind.EndPort)
			{
				continue;
			}

			if (!any || r[i] < min)
			{
				min = r[i];
			}

			if (!any || r[i] > max)
			{
				max = r[i];
			}

			any = true;
		}

		for (var i = 0; i < n; i++)
		{
			if (kind[i] == DreadKind.StartPort)
			{
				r[i] = min - step;
			}
			else if (kind[i] == DreadKind.EndPort)
			{
				r[i] = max + step;
			}
		}

		if (startPorts)
		{
			min -= step;
		}

		for (var i = 0; i < n; i++)
		{
			level.NodeRank[i] = r[i] - min;
		}
	}
}
