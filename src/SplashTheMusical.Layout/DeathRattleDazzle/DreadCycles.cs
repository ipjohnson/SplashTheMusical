namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The cycle stage: turns the edges that close a cycle, so every edge runs from a lower rank to a higher one. An edge
/// into a start port or out of an end port is turned first, since a port stands before or after everything.
/// </summary>
/// <remarks>
/// It follows <c>orient</c> of <c>layered.ts</c> in <c>@mermaid-js/core</c> 13.0.0, MIT, which is pele's with the order
/// of its roots changed: a depth-first search from the sources, in the order their first edge was written, then from
/// the nodes not yet reached, in declared order. The search turns each edge that runs back to a node still on its path.
/// </remarks>
internal static class DreadCycles
{
	public static void Run(DreadLevel level, DreadScratch scratch)
	{
		var n = level.NodeCount;
		var m = level.EdgeCount;
		var kind = level.NodeKind;
		var tail = level.EdgeTail;
		var head = level.EdgeHead;
		var turned = level.EdgeTurned;
		scratch.Start = DreadScratch.Ints(scratch.Start, n + 1);
		scratch.Fed = DreadScratch.Bytes(scratch.Fed, n);
		var start = scratch.Start;
		var fed = scratch.Fed;
		Array.Clear(start, 0, n + 1);
		Array.Clear(fed, 0, n);
		for (var i = 0; i < m; i++)
		{
			turned[i] = kind[head[i]] == DreadKind.StartPort || kind[tail[i]] == DreadKind.EndPort;
			if (!turned[i])
			{
				start[tail[i] + 1]++;
				fed[head[i]] = 1;
			}
		}

		for (var i = 0; i < n; i++)
		{
			start[i + 1] += start[i];
		}

		scratch.Out = DreadScratch.Ints(scratch.Out, start[n]);
		scratch.Fill = DreadScratch.Ints(scratch.Fill, n);
		scratch.Cursor = DreadScratch.Ints(scratch.Cursor, n);
		scratch.State = DreadScratch.Bytes(scratch.State, n);
		scratch.Stack = DreadScratch.Ints(scratch.Stack, n);
		var edges = scratch.Out;
		var fill = scratch.Fill;
		var cursor = scratch.Cursor;
		var state = scratch.State;
		var stack = scratch.Stack;
		Array.Copy(start, fill, n);
		Array.Copy(start, cursor, n);
		Array.Clear(state, 0, n);
		for (var i = 0; i < m; i++)
		{
			if (!turned[i])
			{
				edges[fill[tail[i]]++] = i;
			}
		}

		for (var k = 0; k < m + n; k++)
		{
			var root = k < m ? tail[k] : k - m;
			if (state[root] != 0 || (k < m && fed[root] == 1))
			{
				continue;
			}

			var top = 0;
			stack[top++] = root;
			state[root] = 1;
			while (top > 0)
			{
				var v = stack[top - 1];
				if (cursor[v] < start[v + 1])
				{
					var e = edges[cursor[v]++];
					var w = head[e];
					if (state[w] == 1)
					{
						turned[e] = true;
					}
					else if (state[w] == 0)
					{
						state[w] = 1;
						stack[top++] = w;
					}
				}
				else
				{
					state[v] = 2;
					top--;
				}
			}
		}
	}
}
