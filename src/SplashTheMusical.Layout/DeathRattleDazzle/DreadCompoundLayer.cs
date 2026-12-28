namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// Makes the flat layout's input for one level, and lays out every node at once to give the levels an order that
/// agrees across groups. It follows <c>compound-layer.ts</c> of <c>@mermaid-js/core</c> 13.0.0, MIT, which is that
/// part of pele's <c>compound.ts</c>.
/// </summary>
internal static class DreadCompoundLayer
{
	// How much the place at the next rank counts in a far port's hint: little enough that it only breaks ties
	// between places at the group's last rank.
	private const double NextRankWeight = 1e-6;

	/// <summary>
	/// The level for the flat layout, with a port item and an edge for each port on a side the ranks run through.
	/// <paramref name="sized"/> gives the items their boxes and the edges their labels, as against only the ranks.
	/// </summary>
	public static DreadLevel BuildLayer(DreadCompoundState c, DreadCompoundLevel level, int levelIndex, bool sized)
	{
		var g = c.Graph;
		var vertical = DreadDirection.Vertical(level.Direction);
		var start = DreadDirection.StartSide(level.Direction);
		var end = DreadDirection.Opposite(start);
		var dummies = 0;
		for (var i = 0; i < level.PortCount; i++)
		{
			var side = c.PortSide[level.Ports[i]];
			if (side == start || side == end)
			{
				dummies++;
			}
		}

		var layer = c.Arena.Level(level.ItemCount + dummies, level.EdgeCount + dummies);
		for (var i = 0; i < level.ItemCount; i++)
		{
			var item = level.Items[i];
			c.Local[item] = i;
			if (sized)
			{
				var sw = g.Width[item] + g.LoopWidth[item];
				var sh = g.Height[item] + g.LoopHeight[item];
				layer.NodeWidth[i] = vertical ? sw : sh;
				layer.NodeHeight[i] = vertical ? sh : sw;
				layer.NodeBias[i] = vertical ? g.BiasX[item] : g.BiasY[item];
			}

			layer.NodeSpan[i] = g.IsGroup[item]
				? Math.Min(g.Span[item], (vertical ? g.Width[item] : g.Height[item]) - (2 * g.PadX[item]))
				: g.Span[item];
			layer.NodeKey[i] = c.Keyed ? c.Key[item] : double.NaN;
		}

		for (var i = 0; i < level.EdgeCount; i++)
		{
			var e = level.Edges[i];
			var a = level.EdgeFrom[i];
			var b = level.EdgeTo[i];
			layer.EdgeTail[i] = c.Local[a];
			layer.EdgeHead[i] = c.Local[b];
			layer.EdgeMinLen[i] = g.MinLen[e];
			if (!sized)
			{
				continue;
			}

			layer.EdgeLabelWidth[i] = vertical ? g.LabelWidth[e] : g.LabelHeight[e];
			layer.EdgeLabelHeight[i] = vertical ? g.LabelHeight[e] : g.LabelWidth[e];
			layer.EdgeHeads[i] = g.Heads[e];
			var tailGiven = a == g.Source[e] && !double.IsNaN(g.SourceOffset[e]);
			var headGiven = b == g.Target[e] && !double.IsNaN(g.TargetOffset[e]);
			layer.EdgeTailOffset[i] = tailGiven ? g.SourceOffset[e] : EndOffset(c, level, true, a, e, true);
			layer.EdgeHeadOffset[i] = headGiven ? g.TargetOffset[e] : EndOffset(c, level, true, b, e, false);
			layer.EdgeTailHeld[i] = tailGiven || HeldEnd(c, a, e, true);
			layer.EdgePort[i] = tailGiven || headGiven;
			layer.EdgeHeadHeld[i] = headGiven || HeldEnd(c, b, e, false);
			layer.EdgeTailShared[i] = a == g.Source[e] && g.SourceShared[e];
			layer.EdgeHeadShared[i] = b == g.Target[e] && g.TargetShared[e];
			if (a == g.Source[e])
			{
				layer.EdgeTailEnd[i] = vertical ? g.StartRoomDown[e] : g.StartRoomAcross[e];
			}

			if (b == g.Target[e])
			{
				layer.EdgeHeadEnd[i] = vertical ? g.EndRoomDown[e] : g.EndRoomAcross[e];
			}
		}

		if (level.Dummies.Length < level.PortCount)
		{
			level.Dummies = c.Arena.Ints(level.PortCount);
		}

		var d = level.ItemCount;
		var k = level.EdgeCount;
		for (var i = 0; i < level.PortCount; i++)
		{
			var port = level.Ports[i];
			var side = c.PortSide[port];
			var inner = c.PortInner[port];
			var e = c.PortEdge[port];
			var leaves = c.PortOut[port];
			if (side != start && side != end)
			{
				level.Dummies[i] = -1;
				layer.NodePin[c.Local[inner]] = side == DreadDirection.SideTop || side == DreadDirection.SideLeft ? -1 : 1;
				continue;
			}

			level.Dummies[i] = d;
			layer.NodeKind[d] = side == start ? DreadKind.StartPort : DreadKind.EndPort;
			layer.NodeKey[d] = c.Keyed ? c.Key[leaves ? g.Target[e] : g.Source[e]] : double.NaN;
			layer.NodeHint[d] = double.IsNaN(c.PortHint[port]) && c.Keyed && c.FlatLayer is not null
				? FarHint(c, level, port)
				: c.PortHint[port];

			// An end the caller holds on the item itself stays where the caller put it.
			var item = leaves ? g.Source[e] : g.Target[e];
			var given = leaves ? g.SourceOffset[e] : g.TargetOffset[e];
			var held = sized && inner == item && !double.IsNaN(given);
			if (leaves)
			{
				layer.EdgeTail[k] = c.Local[inner];
				layer.EdgeHead[k] = d;
				layer.EdgeTailOffset[k] = held ? given : EndOffset(c, level, sized, inner, e, true);
				layer.EdgeTailHeld[k] = held || HeldEnd(c, inner, e, true);
				layer.EdgeTailShared[k] = sized && inner == g.Source[e] && g.SourceShared[e];
				if (sized && inner == g.Source[e])
				{
					layer.EdgeTailEnd[k] = vertical ? g.StartRoomDown[e] : g.StartRoomAcross[e];
				}
			}
			else
			{
				layer.EdgeTail[k] = d;
				layer.EdgeHead[k] = c.Local[inner];
				layer.EdgeHeadOffset[k] = held ? given : EndOffset(c, level, sized, inner, e, false);
				layer.EdgeHeadHeld[k] = held || HeldEnd(c, inner, e, false);
				layer.EdgeHeadShared[k] = sized && inner == g.Target[e] && g.TargetShared[e];
				if (sized && inner == g.Target[e])
				{
					layer.EdgeHeadEnd[k] = vertical ? g.EndRoomDown[e] : g.EndRoomAcross[e];
				}
			}

			d++;
			k++;
		}

		return layer;
	}

	/// <summary>
	/// Lays out the nodes of every group as one flat graph, with the edges between nodes, for the order alone. Each
	/// item then takes its place across the flow as its key, and a group the mean of its nodes'.
	/// </summary>
	public static void FlatLayout(DreadCompoundState c)
	{
		var g = c.Graph;
		var n = g.ItemCount;
		var vertical = DreadDirection.Vertical(c.RootDirection);
		var leaf = c.Arena.Ints(n);
		var group = c.Arena.Ints(n);
		var leaves = 0;
		var groups = 0;
		for (var i = 0; i < n; i++)
		{
			leaf[i] = -1;
			group[i] = -1;
			if (g.IsGroup[i])
			{
				group[i] = groups++;
			}
			else
			{
				leaf[i] = leaves++;
			}
		}

		var edgeOf = c.Arena.Ints(g.EdgeCount);
		var edges = 0;
		for (var e = 0; e < g.EdgeCount; e++)
		{
			edgeOf[e] = -1;
			if (g.Source[e] != g.Target[e] && leaf[g.Source[e]] >= 0 && leaf[g.Target[e]] >= 0)
			{
				edgeOf[e] = edges++;
			}
		}

		var flat = c.Arena.Level(leaves, edges);
		var of = c.Arena.Ints(leaves);
		var parent = c.Arena.Ints(groups);
		for (var i = 0; i < n; i++)
		{
			var p = g.Parent[i];
			if (g.IsGroup[i])
			{
				parent[group[i]] = p >= 0 ? group[p] : -1;
				continue;
			}

			var at = leaf[i];
			flat.NodeWidth[at] = vertical ? g.Width[i] : g.Height[i];
			flat.NodeHeight[at] = vertical ? g.Height[i] : g.Width[i];
			flat.NodeBias[at] = vertical ? g.BiasX[i] : g.BiasY[i];
			of[at] = p >= 0 ? group[p] : -1;
		}

		for (var e = 0; e < g.EdgeCount; e++)
		{
			var at = edgeOf[e];
			if (at < 0)
			{
				continue;
			}

			flat.EdgeTail[at] = leaf[g.Source[e]];
			flat.EdgeHead[at] = leaf[g.Target[e]];
			flat.EdgeMinLen[at] = g.MinLen[e];
			flat.EdgeLabelWidth[at] = vertical ? g.LabelWidth[e] : g.LabelHeight[e];
			flat.EdgeLabelHeight[at] = vertical ? g.LabelHeight[e] : g.LabelWidth[e];
		}

		var options = c.Options.Copy();
		options.GroupOf = of;
		options.GroupParent = parent;
		options.OrderOnly = true;
		DreadLayout.Run(flat, options, c.Scratch);
		c.FlatCrossings = Math.Min(c.Scratch.Graph.Crossings, c.Scratch.Graph.Declared);

		var sum = c.Arena.Doubles(n);
		var count = c.Arena.Ints(n);
		var last = c.Arena.Ints(n);
		for (var i = 0; i < n; i++)
		{
			last[i] = -1;
		}

		for (var i = 0; i < n; i++)
		{
			if (leaf[i] < 0)
			{
				continue;
			}

			c.Key[i] = flat.NodeX[leaf[i]];
			for (var p = g.Parent[i]; p >= 0; p = g.Parent[p])
			{
				sum[p] += c.Key[i];
				count[p]++;
				last[p] = Math.Max(last[p], flat.NodeRank[leaf[i]]);
			}
		}

		for (var i = 0; i < n; i++)
		{
			if (count[i] > 0)
			{
				c.Key[i] = sum[i] / count[i];
			}
		}

		c.FlatLayer = flat;
		c.FlatEdgeOf = edgeOf;
		c.FlatLast = last;
	}

	/// <summary>
	/// Gives the items of <paramref name="layer"/> the places across the flow that the level's members take when each
	/// is a box of no size and each pair of them that an edge joins is joined by one line with no label, laid out for
	/// the order alone. That layout reads nothing that changes when a group opens or is drawn as one node.
	/// </summary>
	public static void KeyByLevel(DreadCompoundState c, DreadCompoundLevel level, DreadLevel layer)
	{
		var g = c.Graph;
		var n = level.ItemCount;
		var joined = c.Arena.Bools(level.EdgeCount);
		var lines = 0;
		for (var i = 0; i < level.EdgeCount; i++)
		{
			var a = c.Local[level.EdgeFrom[i]];
			var b = c.Local[level.EdgeTo[i]];
			var first = true;
			for (var k = 0; k < i && first; k++)
			{
				var ka = c.Local[level.EdgeFrom[k]];
				var kb = c.Local[level.EdgeTo[k]];
				first = !((ka == a && kb == b) || (ka == b && kb == a));
			}

			joined[i] = first && a != b;
			lines += joined[i] ? 1 : 0;
		}

		var plain = c.Arena.Level(n, lines);
		var at = 0;
		for (var i = 0; i < level.EdgeCount; i++)
		{
			if (!joined[i])
			{
				continue;
			}

			plain.EdgeTail[at] = c.Local[level.EdgeFrom[i]];
			plain.EdgeHead[at] = c.Local[level.EdgeTo[i]];
			// The longest of the edges that join the two.
			var least = g.MinLen[level.Edges[i]];
			for (var k = i + 1; k < level.EdgeCount; k++)
			{
				var ka = c.Local[level.EdgeFrom[k]];
				var kb = c.Local[level.EdgeTo[k]];
				if ((ka == plain.EdgeTail[at] && kb == plain.EdgeHead[at]) || (ka == plain.EdgeHead[at] && kb == plain.EdgeTail[at]))
				{
					least = Math.Max(least, g.MinLen[level.Edges[k]]);
				}
			}

			plain.EdgeMinLen[at] = least;
			at++;
		}

		var options = c.Options.Copy();
		options.OrderOnly = true;
		options.GroupOf = null;
		options.GroupParent = null;
		DreadLayout.Run(plain, options, c.Scratch);
		for (var i = 0; i < n; i++)
		{
			layer.NodeKey[i] = plain.NodeX[i];
		}
	}

	// How far along the side of a group an edge's end sits from the group's middle, once sized.
	private static double EndOffset(DreadCompoundState c, DreadCompoundLevel level, bool sized, int item, int edge, bool leaves)
	{
		var g = c.Graph;
		if (!sized || !g.IsGroup[item] || !c.EndpointBelow(item, edge, leaves))
		{
			return 0;
		}

		var port = c.PortOf(c.LevelOf[item], edge, leaves);
		return DreadDirection.Vertical(level.Direction) ? c.PortX[port] - (g.Width[item] / 2) : c.PortY[port] - (g.Height[item] / 2);
	}

	private static bool HeldEnd(DreadCompoundState c, int item, int edge, bool leaves) => c.Graph.IsGroup[item] && c.EndpointBelow(item, edge, leaves);

	// Where the edge of a port on the far side of its group runs at the group's last rank in the flat layout, with
	// its place at the next rank to break ties. NaN for any other port.
	private static double FarHint(DreadCompoundState c, DreadCompoundLevel level, int port)
	{
		var flat = c.FlatLayer!;
		var e = c.PortEdge[port];
		var le = c.FlatEdgeOf[e];
		if (le < 0 || level.Id < 0 || !c.PortOut[port] || c.PortSide[port] != DreadDirection.Opposite(DreadDirection.StartSide(level.Direction)))
		{
			return double.NaN;
		}

		var points = flat.Points;
		var inside = c.Key[c.Graph.Source[e]];
		var outside = 0.0;
		var last = c.FlatLast[level.Id];
		for (var k = flat.EdgePointStart[le]; k < flat.EdgePointStart[le + 1]; k += 2)
		{
			if (points[k] == last)
			{
				inside = points[k + 1];
			}

			if (points[k] == last + 1)
			{
				outside = points[k + 1];
			}
		}

		return inside + (outside * NextRankWeight);
	}
}
