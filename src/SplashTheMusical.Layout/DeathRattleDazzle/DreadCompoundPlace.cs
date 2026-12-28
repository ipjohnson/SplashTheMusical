namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// Lays out every level, innermost first so a group's size is known when its parent is laid out, then puts the
/// levels in the plane and joins each edge's parts into one route. It follows <c>compound-place.ts</c> of
/// <c>@mermaid-js/core</c> 13.0.0, MIT, which is that part of pele's <c>compound.ts</c>.
/// </summary>
internal static class DreadCompoundPlace
{
	/// <summary>Lays every level out and puts the results in the plane.</summary>
	public static void Place(DreadCompoundState c)
	{
		RankParents(c);
		for (var q = c.LevelCount - 1; q >= 0; q--)
		{
			var level = c.Order[q];
			FitLevel(c, level, q);
			PlaceInBox(c, level);
			if (level.Id >= 0)
			{
				c.Graph.Width[level.Id] = level.BoxWidth;
				c.Graph.Height[level.Id] = level.BoxHeight;
			}
			else
			{
				c.Graph.TotalWidth = level.BoxWidth;
				c.Graph.TotalHeight = level.BoxHeight;
			}
		}

		OffsetLevels(c);
		for (var q = 0; q < c.LevelCount; q++)
		{
			var level = c.Order[q];
			for (var i = 0; i < level.EdgeCount; i++)
			{
				RouteInPlane(c, level, q, level.Edges[i], i);
			}

			for (var i = 0; i < level.OwnCount; i++)
			{
				RouteInPlane(c, level, q, level.Own[i], -1);
			}
		}
	}

	/// <summary>Sets the hints of every group's far ports from the routes. True where some are out of order.</summary>
	public static bool HintPorts(DreadCompoundState c)
	{
		var again = false;
		for (var q = 0; q < c.LevelCount; q++)
		{
			if (c.Order[q].Id >= 0 && HintLevel(c, c.Order[q]))
			{
				again = true;
			}
		}

		return again;
	}

	// Ranks the members of a level first, to find which side of a group each edge crosses.
	private static void RankParents(DreadCompoundState c)
	{
		var g = c.Graph;
		for (var q = 0; q < c.LevelCount; q++)
		{
			var level = c.Order[q];
			for (var i = 0; i < level.PortCount; i++)
			{
				var port = level.Ports[i];
				var inner = c.PortInner[port];
				if (g.IsGroup[inner] && c.EndpointBelow(inner, c.PortEdge[port], c.PortOut[port]))
				{
					c.PortSide[c.PortOf(c.LevelOf[inner], c.PortEdge[port], c.PortOut[port])] = c.PortSide[port];
				}
			}

			if (level.EdgeCount == 0)
			{
				continue;
			}

			var needed = false;
			for (var i = 0; i < level.EdgeCount; i++)
			{
				var e = level.Edges[i];
				var a = level.EdgeFrom[i];
				var b = level.EdgeTo[i];
				if ((g.IsGroup[a] && g.Source[e] != a) || (g.IsGroup[b] && g.Target[e] != b))
				{
					needed = true;
				}
			}

			if (!needed)
			{
				continue;
			}

			var layer = DreadCompoundLayer.BuildLayer(c, level, q, false);
			DreadCycles.Run(layer, c.Scratch);
			var start = DreadDirection.StartSide(level.Direction);
			var end = DreadDirection.Opposite(start);
			for (var i = 0; i < level.EdgeCount; i++)
			{
				var e = level.Edges[i];
				var a = level.EdgeFrom[i];
				var b = level.EdgeTo[i];
				var aAbove = !layer.EdgeTurned[i];
				if (g.IsGroup[a] && g.Source[e] != a)
				{
					c.PortSide[c.PortOf(c.LevelOf[a], e, true)] = aAbove ? end : start;
				}

				if (g.IsGroup[b] && g.Target[e] != b)
				{
					c.PortSide[c.PortOf(c.LevelOf[b], e, false)] = aAbove ? start : end;
				}
			}
		}
	}

	// Lays out the level's content and sizes its box: wide enough for the content, the group's least width and the
	// labels of its edges to its own members, and tall enough for its padding and the band of those labels.
	private static void FitLevel(DreadCompoundState c, DreadCompoundLevel level, int levelIndex)
	{
		var g = c.Graph;
		var group = level.Id;
		var vertical = DreadDirection.Vertical(level.Direction);
		var layer = DreadCompoundLayer.BuildLayer(c, level, levelIndex, true);
		if (c.Levels)
		{
			DreadCompoundLayer.KeyByLevel(c, level, layer);
			var kept = c.Options.Copy();
			kept.KeepOrder = true;
			DreadLayout.Run(layer, kept, c.Scratch);
		}
		else
		{
			DreadLayout.Run(layer, c.Options, c.Scratch);
		}

		level.Layer = layer;
		level.Vertical = vertical;
		level.Flip = level.Direction == DreadDirection.Up || level.Direction == DreadDirection.Left;
		level.LayerHeight = layer.Height;
		level.ContentWidth = vertical ? layer.Width : layer.Height;
		level.ContentHeight = vertical ? layer.Height : layer.Width;
		level.PadTop = group >= 0 ? g.PadTop[group] : 0;
		level.BoxWidth = Math.Max(level.ContentWidth + (2 * (group >= 0 ? g.PadX[group] : 0)), group >= 0 ? g.MinWidth[group] : 0);
		level.BoxHeight = 0;
		level.OffX = 0;
		level.OffY = 0;
		var below = false;
		for (var i = 0; i < level.PortCount; i++)
		{
			if (c.PortBelow[level.Ports[i]])
			{
				below = true;
			}
		}

		var bandHeight = DreadCompoundOwn.Band(c, level) + (below ? c.Options.PortSep : 0);
		level.BoxHeight = level.ContentHeight + level.PadTop + bandHeight + (group >= 0 ? g.PadBottom[group] : 0);
		level.OffX = (level.BoxWidth - level.ContentWidth) / 2;
		level.OffY = level.PadTop + bandHeight;
	}

	// Puts the level's items, edges and ports in its box.
	private static void PlaceInBox(DreadCompoundState c, DreadCompoundLevel level)
	{
		var g = c.Graph;
		var layer = level.Layer!;
		for (var i = 0; i < level.ItemCount; i++)
		{
			var item = level.Items[i];
			g.X[item] = level.BoxX(layer.NodeX[i], layer.NodeY[i]);
			g.Y[item] = level.BoxY(layer.NodeX[i], layer.NodeY[i]);
		}

		for (var i = 0; i < level.EdgeCount; i++)
		{
			var e = level.Edges[i];
			if (g.LabelWidth[e] > 0)
			{
				g.LabelX[e] = level.BoxX(layer.EdgeLabelX[i], layer.EdgeLabelY[i]);
				g.LabelY[e] = level.BoxY(layer.EdgeLabelX[i], layer.EdgeLabelY[i]);
			}
		}

		var k = level.EdgeCount;
		for (var i = 0; i < level.PortCount; i++)
		{
			if (level.Dummies[i] >= 0)
			{
				DummyPortRoute(c, level, level.Ports[i], k++);
			}
			else
			{
				StraightPortRoute(c, level, level.Ports[i]);
			}
		}
	}

	// The route of a port that has an item of the layer: the route the flat layout found, to the box's border.
	private static void DummyPortRoute(DreadCompoundState c, DreadCompoundLevel level, int port, int layerEdge)
	{
		var layer = level.Layer!;
		var route = c.PortRoute[port];
		var axis = level.Vertical ? 0 : 1;
		route.Clear();
		for (var i = layer.EdgePointStart[layerEdge]; i < layer.EdgePointStart[layerEdge + 1]; i += 2)
		{
			route.Push(level.BoxX(layer.Points[i], layer.Points[i + 1]), level.BoxY(layer.Points[i], layer.Points[i + 1]), axis);
		}

		var at = c.PortOut[port] ? route.Count - 3 : 0;
		var bx = route.Values[at];
		var by = route.Values[at + 1];
		var side = c.PortSide[port];
		if (side == DreadDirection.SideTop)
		{
			var blocked = c.PortBelow[port] && level.Id >= 0
				&& DreadCompoundOwn.UnderTopTitle(c.Graph, level.Id, level.BoxWidth, bx - (level.BoxWidth / 2), c.Metrics.EndLabelAcross);
			by = blocked ? level.PadTop : 0;
		}
		else if (side == DreadDirection.SideBottom)
		{
			by = level.BoxHeight;
		}
		else if (side == DreadDirection.SideLeft)
		{
			bx = 0;
		}
		else
		{
			bx = level.BoxWidth;
		}

		if (c.PortOut[port])
		{
			route.Push(bx, by, axis);
		}
		else
		{
			route.Unshift(bx, by, axis);
		}

		c.PortX[port] = bx;
		c.PortY[port] = by;
	}

	// The route of a port on a side the ranks do not run through: straight from its item to the border.
	private static void StraightPortRoute(DreadCompoundState c, DreadCompoundLevel level, int port)
	{
		var g = c.Graph;
		var item = c.PortInner[port];
		var side = c.PortSide[port];
		double ix;
		double iy;
		if (g.IsGroup[item] && c.EndpointBelow(item, c.PortEdge[port], c.PortOut[port]))
		{
			// A group that holds the edge's end is left at the group's own port.
			var inner = c.PortOf(c.LevelOf[item], c.PortEdge[port], c.PortOut[port]);
			ix = g.X[item] + (c.PortX[inner] - (g.Width[item] / 2));
			iy = g.Y[item] + (c.PortY[inner] - (g.Height[item] / 2));
		}
		else if (side == DreadDirection.SideTop)
		{
			ix = g.X[item];
			iy = g.Y[item] - (g.Height[item] / 2);
		}
		else if (side == DreadDirection.SideBottom)
		{
			ix = g.X[item];
			iy = g.Y[item] + (g.Height[item] / 2);
		}
		else if (side == DreadDirection.SideLeft)
		{
			ix = g.X[item] - (g.Width[item] / 2);
			iy = g.Y[item];
		}
		else
		{
			ix = g.X[item] + (g.Width[item] / 2);
			iy = g.Y[item];
		}

		var bx = side == DreadDirection.SideLeft ? 0 : side == DreadDirection.SideRight ? level.BoxWidth : ix;
		var by = side == DreadDirection.SideTop ? 0 : side == DreadDirection.SideBottom ? level.BoxHeight : iy;
		var axis = side == DreadDirection.SideTop || side == DreadDirection.SideBottom ? 0 : 1;
		c.PortX[port] = bx;
		c.PortY[port] = by;
		var route = c.PortRoute[port];
		route.Clear();
		if (c.PortOut[port])
		{
			route.Push(ix, iy, axis);
			route.Push(bx, by, axis);
		}
		else
		{
			route.Push(bx, by, axis);
			route.Push(ix, iy, axis);
		}
	}

	// Moves each group's items by the group's own place, outermost first.
	private static void OffsetLevels(DreadCompoundState c)
	{
		var g = c.Graph;
		for (var q = 0; q < c.LevelCount; q++)
		{
			var level = c.Order[q];
			for (var i = 0; i < level.ItemCount; i++)
			{
				var item = level.Items[i];
				g.X[item] += level.X;
				g.Y[item] += level.Y;
				if (g.IsGroup[item])
				{
					var child = c.Order[c.LevelOf[item]];
					child.X = g.X[item] - (g.Width[item] / 2);
					child.Y = g.Y[item] - (g.Height[item] / 2);
				}
			}
		}
	}

	// An edge of `level` as one route in the plane: out of its source's groups, across the level, and into its
	// target's. For an edge between the level's group and its own member, `layerEdge` is -1 and the level's port is
	// the part across the level.
	private static void RouteInPlane(DreadCompoundState c, DreadCompoundLevel level, int levelIndex, int e, int layerEdge)
	{
		var g = c.Graph;
		var route = g.Route[e];
		route.Clear();
		for (var at = g.Source[e]; at != level.Id && g.Parent[at] != level.Id; at = g.Parent[at])
		{
			var above = c.LevelIndexAround(at);
			route.AppendRoute(c.PortRoute[c.PortOf(above, e, true)], c.Order[above].X, c.Order[above].Y);
		}

		if (layerEdge >= 0)
		{
			var layer = level.Layer!;
			var axis = level.Vertical ? 0 : 1;
			for (var i = layer.EdgePointStart[layerEdge]; i < layer.EdgePointStart[layerEdge + 1]; i += 2)
			{
				var lx = layer.Points[i];
				var ly = layer.Points[i + 1];
				route.Append(level.BoxX(lx, ly) + level.X, level.BoxY(lx, ly) + level.Y, axis);
			}
		}
		else
		{
			route.AppendRoute(c.PortRoute[c.PortOf(levelIndex, e, g.Source[e] != level.Id)], level.X, level.Y);
		}

		// The levels the edge enters, outermost first.
		var depth = 0;
		for (var at = g.Target[e]; at != level.Id && g.Parent[at] != level.Id; at = g.Parent[at])
		{
			depth++;
		}

		for (var k = depth; k > 0; k--)
		{
			var at = g.Target[e];
			for (var s = 1; s < k; s++)
			{
				at = g.Parent[at];
			}

			var above = c.LevelIndexAround(at);
			route.AppendRoute(c.PortRoute[c.PortOf(above, e, false)], c.Order[above].X, c.Order[above].Y);
		}

		if (g.LabelWidth[e] > 0)
		{
			g.LabelX[e] += level.X;
			g.LabelY[e] += level.Y;
		}
	}

	// Where, in the group's box, the route of `port` goes on past the straight run out of the port, as an offset
	// across the flow, or NaN where there is no such turn.
	private static double HintOf(DreadCompoundState c, DreadCompoundLevel level, int port)
	{
		var g = c.Graph;
		var vertical = DreadDirection.Vertical(level.Direction);
		var route = g.Route[c.PortEdge[port]];
		var r = route.Values;
		var bx = level.X + c.PortX[port];
		var by = level.Y + c.PortY[port];
		var at = -1;
		for (var k = 0; k < route.Count && (at < 0 || c.PortOut[port]); k += 3)
		{
			if (Math.Abs(r[k] - bx) < 0.01 && Math.Abs(r[k + 1] - by) < 0.01)
			{
				at = k;
			}
		}

		if (at < 0)
		{
			return double.NaN;
		}

		var a = vertical ? 0 : 1;
		var step = c.PortOut[port] ? 3 : -3;
		var next = at + step;
		while (next >= 0 && next < route.Count && Math.Abs(r[next + a] - r[at + a]) < DreadCrossings.InLine)
		{
			next += step;
		}

		if (next < 0 || next >= route.Count)
		{
			return double.NaN;
		}

		return r[next + a] - (vertical ? g.X[level.Id] - (g.Width[level.Id] / 2) : g.Y[level.Id] - (g.Height[level.Id] / 2));
	}

	// Sets the hints of the ports on the far side of the level's group, and says whether two of them are out of
	// order against the order they are in.
	private static bool HintLevel(DreadCompoundState c, DreadCompoundLevel level)
	{
		var vertical = DreadDirection.Vertical(level.Direction);
		var end = DreadDirection.Opposite(DreadDirection.StartSide(level.Direction));
		var seen = 0;
		var at = c.Arena.Doubles(level.PortCount);
		var hints = c.Arena.Doubles(level.PortCount);
		var order = c.Arena.Ints(level.PortCount);
		for (var i = 0; i < level.PortCount; i++)
		{
			var port = level.Ports[i];
			if (c.PortSide[port] != end)
			{
				continue;
			}

			var hint = HintOf(c, level, port);
			if (double.IsNaN(hint))
			{
				continue;
			}

			c.PortHint[port] = hint;
			at[seen] = vertical ? c.PortX[port] : c.PortY[port];
			hints[seen] = hint;
			order[seen] = seen;
			seen++;
		}

		DreadSort.StableByKey(order, 0, seen, at, c.Arena.Ints(seen));
		for (var i = 1; i < seen; i++)
		{
			if (hints[order[i - 1]] > hints[order[i]])
			{
				return true;
			}
		}

		return false;
	}
}
