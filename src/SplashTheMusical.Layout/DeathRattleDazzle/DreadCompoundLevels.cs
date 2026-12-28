namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// Makes the levels of a diagram's groups and sorts every edge into the level it runs in, with a port in each level
/// whose border it crosses. It follows <c>compound-levels.ts</c> of <c>@mermaid-js/core</c> 13.0.0, MIT, which is
/// that part of pele's <c>compound.ts</c>.
/// </summary>
internal static class DreadCompoundLevels
{
	private const int MostPorts = 40000;

	/// <summary>The levels, each item's depth, and the place each group takes from its members.</summary>
	public static void LevelsOf(DreadCompoundState c)
	{
		var g = c.Graph;
		var n = g.ItemCount;
		var parent = g.Parent;
		var childStart = c.Arena.Ints(n + 1);
		var childCount = c.Arena.Ints(n);
		var rootItems = c.Arena.Ints(n);
		var rootCount = 0;
		for (var i = 0; i < n; i++)
		{
			var p = parent[i];
			if (p >= 0 && p < n && p != i && g.IsGroup[p])
			{
				childStart[p + 1]++;
			}
			else
			{
				parent[i] = -1;
				rootItems[rootCount++] = i;
			}
		}

		for (var i = 0; i < n; i++)
		{
			childStart[i + 1] += childStart[i];
		}

		var children = c.Arena.Ints(childStart[n]);
		for (var i = 0; i < n; i++)
		{
			var p = parent[i];
			if (p >= 0)
			{
				children[childStart[p] + childCount[p]++] = i;
			}
		}

		var groups = 0;
		for (var i = 0; i < n; i++)
		{
			if (g.IsGroup[i])
			{
				groups++;
			}
		}

		c.Order = new DreadCompoundLevel[groups + 1];
		c.LevelCount = 0;
		MakeLevel(c, -1, c.RootDirection);
		var placed = c.Arena.Bools(n);
		Descend(c, 0, rootItems, rootCount, children, childStart, childCount, placed);

		// Groups that contain each other are not reached from the top, and are lifted out to it.
		for (var i = 0; i < n; i++)
		{
			if (placed[i])
			{
				continue;
			}

			var former = parent[i];
			var at = childStart[former];
			var kept = 0;
			for (var k = 0; k < childCount[former]; k++)
			{
				if (children[at + k] != i)
				{
					children[at + kept++] = children[at + k];
				}
			}

			childCount[former] = kept;
			parent[i] = -1;
			rootItems[rootCount++] = i;
			placed[i] = true;
			c.Depth[i] = 0;
			if (g.IsGroup[i])
			{
				var from = c.LevelCount;
				MakeLevel(c, i, g.Direction[i] != DreadDirection.None ? g.Direction[i] : c.RootDirection);
				Descend(c, from, rootItems, rootCount, children, childStart, childCount, placed);
			}
		}

		var seqKey = c.Arena.Doubles(n);
		var spare = c.Arena.Ints(n);
		for (var q = 0; q < c.LevelCount; q++)
		{
			var level = c.Order[q];
			if (level.Id < 0)
			{
				level.Items = rootItems;
				level.ItemCount = rootCount;
			}
			else
			{
				level.ItemCount = childCount[level.Id];
				level.Items = c.Arena.Ints(level.ItemCount);
				Array.Copy(children, childStart[level.Id], level.Items, 0, level.ItemCount);
			}
		}

		for (var q = c.LevelCount - 1; q > 0; q--)
		{
			var level = c.Order[q];
			if (level.ItemCount == 0)
			{
				continue;
			}

			var seq = g.Seq[level.Items[0]];
			for (var k = 1; k < level.ItemCount; k++)
			{
				seq = Math.Min(seq, g.Seq[level.Items[k]]);
			}

			g.Seq[level.Id] = seq;
		}

		for (var i = 0; i < n; i++)
		{
			seqKey[i] = g.Seq[i];
		}

		for (var q = 0; q < c.LevelCount; q++)
		{
			var level = c.Order[q];
			DreadSort.Ints(level.Items, 0, level.ItemCount);
			DreadSort.StableByKey(level.Items, 0, level.ItemCount, seqKey, spare);
		}
	}

	/// <summary>
	/// Every border an edge crosses costs a port. Past the budget, an edge is drawn between the groups that hold its
	/// ends, at the level they share.
	/// </summary>
	public static void BudgetPorts(DreadCompoundState c)
	{
		var g = c.Graph;
		var depth = c.Depth;
		var parent = g.Parent;
		var ports = 0;
		for (var e = 0; e < g.EdgeCount; e++)
		{
			var a = g.Source[e];
			var b = g.Target[e];
			var crossed = 0;
			for (; depth[a] > depth[b]; crossed++)
			{
				a = parent[a];
			}

			for (; depth[b] > depth[a]; crossed++)
			{
				b = parent[b];
			}

			for (; a != b && parent[a] != parent[b]; crossed += 2)
			{
				a = parent[a];
				b = parent[b];
			}

			if (a == b)
			{
				continue;
			}

			if (ports + crossed > MostPorts)
			{
				g.Source[e] = a;
				g.Target[e] = b;
			}
			else
			{
				ports += crossed;
			}
		}

		c.Budget = ports;
	}

	/// <summary>Sorts every edge into its level, with the ports it needs.</summary>
	public static void AssignEdges(DreadCompoundState c)
	{
		var g = c.Graph;
		var depth = c.Depth;
		var parent = g.Parent;
		var deepest = 0;
		for (var i = 0; i < g.ItemCount; i++)
		{
			deepest = Math.Max(deepest, depth[i]);
		}

		var aPath = c.Arena.Ints(deepest + 1);
		var bPath = c.Arena.Ints(deepest + 1);
		for (var e = 0; e < g.EdgeCount; e++)
		{
			g.Route[e].Clear();
			c.PathStart[2 * e] = c.PortCount;
			c.PathStart[(2 * e) + 1] = c.PortCount;
			if (g.Source[e] == g.Target[e])
			{
				c.Loops[c.LoopCount++] = e;
				continue;
			}

			var a = g.Source[e];
			var b = g.Target[e];
			var aCount = 0;
			var bCount = 0;
			while (depth[a] > depth[b])
			{
				aPath[aCount++] = a;
				a = parent[a];
			}

			while (depth[b] > depth[a])
			{
				bPath[bCount++] = b;
				b = parent[b];
			}

			if (a == b)
			{
				// An edge with a label between a group and its own member is drawn down from the group's top.
				if (g.LabelWidth[e] > 0)
				{
					c.Stray[c.StrayCount++] = e;
					continue;
				}

				c.Order[c.LevelOf[a]].AddOwn(e);
			}
			else
			{
				while (parent[a] != parent[b])
				{
					aPath[aCount++] = a;
					bPath[bCount++] = b;
					a = parent[a];
					b = parent[b];
				}

				c.LevelAround(a).AddEdge(e, a, b);
			}

			for (var k = 0; k < aCount; k++)
			{
				c.AddPort(c.LevelIndexAround(aPath[k]), e, aPath[k], true, a, b);
			}

			c.PathStart[(2 * e) + 1] = c.PortCount;
			for (var k = 0; k < bCount; k++)
			{
				c.AddPort(c.LevelIndexAround(bPath[k]), e, bPath[k], false, a, b);
			}
		}

		c.PathStart[2 * g.EdgeCount] = c.PortCount;
		for (var q = 0; q < c.LevelCount; q++)
		{
			var level = c.Order[q];
			level.Ports = c.Arena.Ints(level.PortCount);
			level.PortCount = 0;
		}

		for (var p = 0; p < c.PortCount; p++)
		{
			var level = c.Order[c.PortLevel[p]];
			level.Ports[level.PortCount++] = p;
		}
	}

	private static void MakeLevel(DreadCompoundState c, int id, int direction)
	{
		var level = new DreadCompoundLevel(c.Arena) { Id = id, Direction = direction };
		if (id >= 0)
		{
			c.LevelOf[id] = c.LevelCount;
		}

		c.Order[c.LevelCount++] = level;
	}

	// Adds a level for each group below the levels from `from` on, and sets the depth of each item.
	private static void Descend(DreadCompoundState c, int from, int[] rootItems, int rootCount, int[] children, int[] childStart, int[] childCount, bool[] placed)
	{
		var g = c.Graph;
		for (var q = from; q < c.LevelCount; q++)
		{
			var level = c.Order[q];
			var items = level.Id < 0 ? rootItems : children;
			var start = level.Id < 0 ? 0 : childStart[level.Id];
			var count = level.Id < 0 ? rootCount : childCount[level.Id];
			for (var k = 0; k < count; k++)
			{
				var item = items[start + k];
				placed[item] = true;
				c.Depth[item] = level.Id < 0 ? 0 : c.Depth[level.Id] + 1;
				if (g.IsGroup[item])
				{
					MakeLevel(c, item, g.Direction[item] != DreadDirection.None ? g.Direction[item] : level.Direction);
				}
			}
		}
	}
}
