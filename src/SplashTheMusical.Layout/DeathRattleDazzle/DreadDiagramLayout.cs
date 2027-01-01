namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The engine's entry: lays out a <see cref="DreadDiagram"/> of nodes, groups and edges, with a group's title in its
/// padding, an edge from a node to itself as a loop beside the node, and the margin round the drawing.
/// </summary>
/// <remarks>
/// It follows <c>run</c>, <c>compoundNodes</c>, <c>reserveLoop</c>, <c>selfLoop</c>, <c>sideOf</c> and
/// <c>endLabels</c> of <c>layered/index.ts</c>, <c>clearTitles</c> of <c>layered/titles.ts</c> and <c>markerRect</c>
/// of <c>layered/end-markers.ts</c> in <c>@mermaid-js/core</c> 13.0.0, MIT.
/// </remarks>
internal static class DreadDiagramLayout
{
	// A title's middle this close past a route counts as clear of it.
	private const double Slack = 0.5;

	/// <param name="held">The ends that the caller holds at a place of their node, or <c>null</c> for none.</param>
	public static void Run(DreadDiagram d, DreadScratch scratch, DreadHeldEnds? held = null)
	{
		var m = d.Metrics;
		var nodeCount = d.NodeCount;
		var items = nodeCount + d.GroupCount;
		if (!d.Pooled)
		{
			scratch.Arena.Reset();
		}

		var c = new DreadCompound(items, d.EdgeCount, scratch.Arena);
		for (var i = 0; i < nodeCount; i++)
		{
			c.Width[i] = d.NodeWidth[i];
			c.Height[i] = d.NodeHeight[i];
			c.Seq[i] = i;
			c.Parent[i] = d.NodeParent[i] >= 0 && d.NodeParent[i] < d.GroupCount ? nodeCount + d.NodeParent[i] : -1;
		}

		// The title sits in the padding of its side: half of that padding above it and half below.
		var bands = scratch.Arena.Doubles(d.GroupCount);
		for (var j = 0; j < d.GroupCount; j++)
		{
			var at = nodeCount + j;
			c.IsGroup[at] = true;
			c.Direction[at] = d.GroupDirection[j];
			c.PadX[at] = Math.Max(d.GroupPadLeft[j], d.GroupPadRight[j]);
			c.TitleLow[at] = d.GroupTitleLow[j];
			c.TitleSide[at] = d.GroupTitleSide[j];
			c.PadTop[at] = d.GroupPadTop[j] + (d.GroupTitleLow[j] ? 0 : d.GroupTitleHeight[j]);
			c.PadBottom[at] = d.GroupPadBottom[j] + (d.GroupTitleLow[j] ? d.GroupTitleHeight[j] : 0);
			bands[j] = d.GroupTitleLow[j] ? d.GroupPadBottom[j] : d.GroupPadTop[j];
			c.MinWidth[at] = d.GroupTitleWidth[j] + (2 * c.PadX[at]);
			c.Seq[at] = at;
			c.Span[at] = double.PositiveInfinity;
			c.LoopWidth[at] = 2 * d.GroupMargin;
			c.LoopHeight[at] = 2 * d.GroupMargin;
			c.Parent[at] = d.GroupParent[j] >= 0 && d.GroupParent[j] < d.GroupCount ? nodeCount + d.GroupParent[j] : -1;
		}

		for (var e = 0; e < d.EdgeCount; e++)
		{
			c.Source[e] = d.EdgeSource[e];
			c.Target[e] = d.EdgeTarget[e];
		}

		DreadCompoundLayout.InheritCrossedDirections(c, scratch.Arena);
		for (var i = 0; i < nodeCount; i++)
		{
			var sideways = Sideways(c, i, d.Direction);
			var span = sideways ? d.NodeSpanSideways[i] : d.NodeSpan[i];
			c.Span[i] = double.IsNaN(span) ? Math.Max(0, (sideways ? d.NodeHeight[i] : d.NodeWidth[i]) - (2 * DreadMetrics.Corner)) : span;
			if (held is not null)
			{
				Room(c, i, sideways, held.RoomBefore[i], held.RoomAfter[i]);
			}
		}

		for (var e = 0; held is not null && e < d.EdgeCount; e++)
		{
			c.SourceOffset[e] = held.SourceAt[e];
			c.TargetOffset[e] = held.TargetAt[e];
		}

		// An edge from an item to itself sits beside the item, across the flow, and the room laid out for the item
		// grows to hold it. A group keeps its own size with the room round it on both sides, so the loop stays inside
		// the group's parent. A node grows on the side the loop is drawn on, and the middle of its room moves that way.
		var loopSide = scratch.Arena.Ints(items);
		var loopCount = scratch.Arena.Ints(items);
		for (var e = 0; e < d.EdgeCount; e++)
		{
			var src = d.EdgeSource[e];
			if (src == d.EdgeTarget[e])
			{
				loopCount[src]++;
				var below = Sideways(c, src, d.Direction);
				var round = src >= nodeCount;
				var far = (loopCount[src] & 1) == 0;
				var label = below ? d.EdgeLabelHeight[e] : d.EdgeLabelWidth[e];
				var room = m.Loop + (label > 0 ? label + m.LoopGap : 0);
				var shift = (far ? -room : room) / 2;
				if (below && round)
				{
					c.LoopHeight[src] += 2 * room;
				}
				else if (round)
				{
					c.LoopWidth[src] += 2 * room;
				}
				else if (below)
				{
					c.Height[src] += room;
					c.BiasY[src] += shift;
				}
				else
				{
					c.Width[src] += room;
					c.BiasX[src] += shift;
				}

				loopSide[src] = below ? 2 : 1;
			}

			// A label at an end keeps its room from a label in the middle too.
			var gap = d.EdgeLabelWidth[e] > 0 || d.EdgeLabelHeight[e] > 0 ? m.EndLabelAlong : 0;
			c.MinLen[e] = (int)Math.Max(1, Math.Floor(d.EdgeMinLen[e] + 0.5));
			c.LabelWidth[e] = d.EdgeLabelWidth[e];
			c.LabelHeight[e] = d.EdgeLabelHeight[e];
			c.Heads[e] = d.EdgeHeads[e];
			c.SourceShared[e] = d.EdgeSourceShared[e] && src != d.EdgeTarget[e] && src < nodeCount;
			c.TargetShared[e] = d.EdgeTargetShared[e] && src != d.EdgeTarget[e] && d.EdgeTarget[e] < nodeCount;
			if (d.EdgeStartLabelWidth[e] > 0 || d.EdgeStartLabelHeight[e] > 0)
			{
				var along = m.EndLabelAlong + d.EdgeStartMarker[e] + gap;
				c.StartRoomAcross[e] = d.EdgeStartLabelWidth[e] + along;
				c.StartRoomDown[e] = d.EdgeStartLabelHeight[e] + along;
			}

			if (d.EdgeEndLabelWidth[e] > 0 || d.EdgeEndLabelHeight[e] > 0)
			{
				var along = m.EndLabelAlong + Math.Max(d.EdgeEndMarker[e], d.HeadRoom) + gap;
				c.EndRoomAcross[e] = d.EdgeEndLabelWidth[e] + along;
				c.EndRoomDown[e] = d.EdgeEndLabelHeight[e] + along;
			}
		}

		var options = new DreadOptions
		{
			NodeSep = d.NodeSpacing,
			EdgeSep = d.EdgeSpacing,
			RankSep = d.RankSpacing,
			Tracks = d.Routing == DreadCrossings.Stepped,
			Straight = d.Routing == DreadCrossings.Linear,
			HeadRoom = d.HeadRoom,
			Centre = d.Centre,
			EndsInLine = d.EndsInLine,
			Narrow = d.Narrow,
			Pack = d.Pack,
			ChoosePull = d.ChoosePull,
			Metrics = m,
		};
		DreadCompoundLayout.Run(c, d.Direction, options, scratch, d.Levels);

		var pad = d.Padding;
		for (var i = 0; i < nodeCount; i++)
		{
			d.NodeX[i] = c.X[i] + pad;
			d.NodeY[i] = c.Y[i] + pad;
		}

		for (var j = 0; j < d.GroupCount; j++)
		{
			var at = nodeCount + j;
			var x = c.X[at] + pad;
			var y = c.Y[at] + pad;
			d.GroupX[j] = x;
			d.GroupY[j] = y;
			d.GroupWidth[j] = c.Width[at];
			d.GroupHeight[j] = c.Height[at];
			d.GroupTitleX[j] = x + (c.TitleSide[at] * ((c.Width[at] / 2) - c.PadX[at] - (d.GroupTitleWidth[j] / 2)));
			d.GroupTitleY[j] = y + ((c.TitleLow[at] ? 1 : -1) * ((c.Height[at] / 2) - (bands[j] / 2) - (d.GroupTitleHeight[j] / 2)));
		}

		var loopSeen = scratch.Arena.Ints(items);
		var loopUsed = scratch.Arena.Doubles(2 * items);
		for (var e = 0; e < d.EdgeCount; e++)
		{
			var src = d.EdgeSource[e];
			var dst = d.EdgeTarget[e];
			var route = d.EdgeRoute[e];
			route.Clear();
			if (src == dst)
			{
				SelfLoop(d, e, src, loopSide[src] == 2, loopSeen[src]++, loopUsed);
				continue;
			}

			var from = c.Route[e];
			for (var p = 0; p + 2 < from.Count; p += 3)
			{
				route.Push(from.Values[p] + pad, from.Values[p + 1] + pad, from.Values[p + 2] == 1 ? 1 : 0);
			}

			if (d.Square && d.Routing == DreadCrossings.Stepped)
			{
				Square(route);
			}

			d.EdgeSourceSide[e] = SideOf(d, src, route, 0, DreadDirection.Opposite(DreadDirection.StartSide(d.Direction)));
			d.EdgeTargetSide[e] = SideOf(d, dst, route, route.Count - 3, DreadDirection.StartSide(d.Direction));
			if (c.LabelWidth[e] > 0 || c.LabelHeight[e] > 0)
			{
				d.EdgeLabelX[e] = c.LabelX[e] + pad;
				d.EdgeLabelY[e] = c.LabelY[e] + pad;
			}
		}

		d.Width = c.TotalWidth + (2 * pad);
		d.Height = c.TotalHeight + (2 * pad);
		ClearTitles(d, scratch.Arena);
		EndLabels(d, scratch.Arena);
	}

	// Keeps room beside a node, as for an edge from the node to itself: the node's room grows, and its middle moves
	// towards the side with more of it.
	private static void Room(DreadCompound c, int node, bool sideways, double before, double after)
	{
		if (sideways)
		{
			c.Height[node] += before + after;
			c.BiasY[node] += (after - before) / 2;
		}
		else
		{
			c.Width[node] += before + after;
			c.BiasX[node] += (after - before) / 2;
		}
	}

	private static double BoxX(DreadDiagram d, int item) => item < d.NodeCount ? d.NodeX[item] : d.GroupX[item - d.NodeCount];

	private static double BoxY(DreadDiagram d, int item) => item < d.NodeCount ? d.NodeY[item] : d.GroupY[item - d.NodeCount];

	private static double BoxWidth(DreadDiagram d, int item) => item < d.NodeCount ? d.NodeWidth[item] : d.GroupWidth[item - d.NodeCount];

	private static double BoxHeight(DreadDiagram d, int item) => item < d.NodeCount ? d.NodeHeight[item] : d.GroupHeight[item - d.NodeCount];

	// Whether the ranks round `item` run across: the direction of the nearest group round it that names one, or the
	// diagram's.
	private static bool Sideways(DreadCompound c, int item, int rootDirection)
	{
		var direction = DreadDirection.None;
		var steps = 0;
		for (var p = c.Parent[item]; p >= 0 && direction == DreadDirection.None && steps < c.ItemCount; p = c.Parent[p])
		{
			direction = c.Direction[p];
			steps++;
		}

		return !DreadDirection.Vertical(direction == DreadDirection.None ? rootDirection : direction);
	}

	// Where the part of a route inside a group meets the part outside it, the two may stand a fraction of a pixel
	// apart, which leaves a line of right angles with one segment that leans. mermaid 13 draws it so on two of the
	// corpus's flowcharts. The run after such a segment moves onto the line of the run before it, which is ours.
	private static void Square(DreadRoute route)
	{
		var r = route.Values;
		for (var k = 3; k < route.Count; k += 3)
		{
			var dx = r[k] - r[k - 3];
			var dy = r[k + 1] - r[k - 2];
			if (Math.Abs(dx) <= 0.01 || Math.Abs(dy) <= 0.01)
			{
				continue;
			}

			// The coordinate that is nearly level between the two points: y for a run across, x for a run down.
			var at = Math.Abs(dy) < Math.Abs(dx) ? 1 : 0;
			var off = at == 1 ? dy : dx;
			if (Math.Abs(off) >= 1)
			{
				continue;
			}

			var level = r[k + at];
			for (var j = k; j < route.Count && Math.Abs(r[j + at] - level) <= 0.01; j += 3)
			{
				r[j + at] -= off;
			}
		}
	}

	// The side of an item's box that the route's point at `at` lies on, or the nearest one.
	private static int SideOf(DreadDiagram d, int item, DreadRoute route, int at, int fallback)
	{
		if (at < 0 || at >= route.Count)
		{
			return fallback;
		}

		var dx = route.Values[at] - BoxX(d, item);
		var dy = route.Values[at + 1] - BoxY(d, item);
		var w = BoxWidth(d, item);
		var h = BoxHeight(d, item);
		var rx = w > 0 ? Math.Abs(dx) / (w / 2) : Math.Abs(dx);
		var ry = h > 0 ? Math.Abs(dy) / (h / 2) : Math.Abs(dy);
		if (rx < 1e-6 && ry < 1e-6)
		{
			return fallback;
		}

		if (ry >= rx)
		{
			return dy < 0 ? DreadDirection.SideTop : DreadDirection.SideBottom;
		}

		return dx < 0 ? DreadDirection.SideLeft : DreadDirection.SideRight;
	}

	// A loop out of one side of an item and back, beside it across the flow. An item's loops take its two sides in
	// turn: the `nth` takes the far side when `nth` is odd, and starts past the loops already on that side. Its ends
	// spread towards the corners.
	private static void SelfLoop(DreadDiagram d, int e, int item, bool below, int nth, double[] used)
	{
		var m = d.Metrics;
		var i = nth & 1;
		var s = 1 - (2 * i);
		var off = used[(2 * item) + i];
		var labelled = d.EdgeLabelWidth[e] > 0 || d.EdgeLabelHeight[e] > 0;
		var size = below ? d.EdgeLabelHeight[e] : d.EdgeLabelWidth[e];
		used[(2 * item) + i] = off + m.Loop + (labelled && size != 0 ? size + m.LoopGap : 0);
		var f = 0.5 - (0.25 / ((nth >> 1) + 1));
		var bx = BoxX(d, item);
		var by = BoxY(d, item);
		var bw = BoxWidth(d, item);
		var bh = BoxHeight(d, item);
		var route = d.EdgeRoute[e];
		if (below)
		{
			var y = by + (s * bh / 2);
			var reach = y + (s * (off + m.Loop));
			var x0 = bx - (bw * f);
			var x1 = bx + (bw * f);
			route.Push(x0, y, 0);
			route.Push(x0, reach, 0);
			route.Push(x1, reach, 1);
			route.Push(x1, y, 0);
			if (labelled)
			{
				d.EdgeLabelX[e] = bx;
				d.EdgeLabelY[e] = reach + (s * m.LoopGap) + (s * d.EdgeLabelHeight[e] / 2);
			}

			d.EdgeSourceSide[e] = s > 0 ? DreadDirection.SideBottom : DreadDirection.SideTop;
			d.EdgeTargetSide[e] = d.EdgeSourceSide[e];
			return;
		}

		var x = bx + (s * bw / 2);
		var far = x + (s * (off + m.Loop));
		var y0 = by - (bh * f);
		var y1 = by + (bh * f);
		route.Push(x, y0, 1);
		route.Push(far, y0, 1);
		route.Push(far, y1, 0);
		route.Push(x, y1, 1);
		if (labelled)
		{
			d.EdgeLabelX[e] = far + (s * m.LoopGap) + (s * d.EdgeLabelWidth[e] / 2);
			d.EdgeLabelY[e] = by;
		}

		d.EdgeSourceSide[e] = s > 0 ? DreadDirection.SideRight : DreadDirection.SideLeft;
		d.EdgeTargetSide[e] = d.EdgeSourceSide[e];
	}

	// Moves a group's title along its side where a route runs through it: to the nearest place clear of every route,
	// or else to the place with the most room.
	private static void ClearTitles(DreadDiagram d, DreadArena arena)
	{
		var gap = d.Metrics.EndLabelAcross;
		var segments = 0;
		for (var e = 0; e < d.EdgeCount; e++)
		{
			segments += Math.Max(0, (d.EdgeRoute[e].Count / 3) - 1);
		}

		var lo = arena.Doubles(segments);
		var hi = arena.Doubles(segments);
		var order = arena.Ints(segments);
		var spare = arena.Ints(segments);
		for (var j = 0; j < d.GroupCount; j++)
		{
			var width = d.GroupTitleWidth[j];
			var height = d.GroupTitleHeight[j];
			if (width <= 2 * Slack || height <= 2 * Slack)
			{
				continue;
			}

			var x = d.GroupTitleX[j];
			var y = d.GroupTitleY[j];
			var half = width / 2;
			var reach = gap + half;
			var taken = 0;
			for (var e = 0; e < d.EdgeCount; e++)
			{
				var r = d.EdgeRoute[e].Values;
				for (var p = 3; p < d.EdgeRoute[e].Count; p += 3)
				{
					var top = Math.Min(r[p - 2], r[p + 1]);
					var bottom = Math.Max(r[p - 2], r[p + 1]);
					if (top < y + (height / 2) - Slack && bottom > y - (height / 2) + Slack)
					{
						lo[taken] = Math.Min(r[p - 3], r[p]) - reach;
						hi[taken] = Math.Max(r[p - 3], r[p]) + reach;
						taken++;
					}
				}
			}

			if (!Hit(lo, hi, taken, x, gap + Slack))
			{
				continue;
			}

			var room = (d.GroupWidth[j] / 2) - Math.Max(d.GroupPadLeft[j], d.GroupPadRight[j]) - half;
			if (room < 0)
			{
				continue;
			}

			// The nearest end of a span that no span covers, the left one on a tie.
			var found = false;
			var best = 0.0;
			for (var k = 0; k < 2 * taken; k++)
			{
				var at = (k & 1) == 0 ? lo[k >> 1] : hi[k >> 1];
				if (Math.Abs(at - d.GroupX[j]) > room || Hit(lo, hi, taken, at, 0))
				{
					continue;
				}

				var nearer = Math.Abs(at - x) - Math.Abs(best - x);
				if (!found || nearer < 0 || (nearer == 0 && at < best))
				{
					found = true;
					best = at;
				}
			}

			d.GroupTitleX[j] = found ? best : BestClearance(lo, hi, taken, order, spare, gap, d.GroupX[j] - room, d.GroupX[j] + room, x);
		}
	}

	// The labels at the ends of edges, placed once the routes are final. Each sits beside the part of the route that
	// leaves its end's side, past the end's marker and off the line, on the side the route does not turn towards.
	// Where that would cover a label or a marker it takes the other side, and where both would, it moves further out
	// along the line on whichever side needs less. It never moves onto a node or a group's title.
	private static void EndLabels(DreadDiagram d, DreadArena arena)
	{
		var wanted = 0;
		for (var e = 0; e < d.EdgeCount; e++)
		{
			wanted += (HasStartLabel(d, e) ? 1 : 0) + (HasEndLabel(d, e) ? 1 : 0);
		}

		if (wanted == 0)
		{
			return;
		}

		var m = d.Metrics;
		var walls = new DreadRects(d.NodeCount + d.GroupCount, arena);
		for (var i = 0; i < d.NodeCount; i++)
		{
			walls.AddCentred(d.NodeX[i], d.NodeY[i], d.NodeWidth[i], d.NodeHeight[i]);
		}

		for (var j = 0; j < d.GroupCount; j++)
		{
			if (d.GroupTitleWidth[j] > 0 || d.GroupTitleHeight[j] > 0)
			{
				walls.AddCentred(d.GroupTitleX[j], d.GroupTitleY[j], d.GroupTitleWidth[j], d.GroupTitleHeight[j]);
			}
		}

		var taken = new DreadRects((3 * d.EdgeCount) + wanted, arena);
		var straight = d.Routing == DreadCrossings.Linear;
		for (var e = 0; e < d.EdgeCount; e++)
		{
			var route = d.EdgeRoute[e];
			if (d.EdgeLabelWidth[e] > 0 || d.EdgeLabelHeight[e] > 0)
			{
				taken.AddCentred(d.EdgeLabelX[e], d.EdgeLabelY[e], d.EdgeLabelWidth[e], d.EdgeLabelHeight[e]);
			}

			if (route.Count < 6)
			{
				continue;
			}

			if (d.EdgeStartMarker[e] > 0 || d.EdgeStartMarkerWidth[e] > 0)
			{
				AddMarker(taken, route, false, d.EdgeSourceSide[e], d.EdgeStartMarker[e], d.EdgeStartMarkerWidth[e], straight);
			}

			if (d.EdgeEndMarker[e] > 0 || d.EdgeEndMarkerWidth[e] > 0)
			{
				AddMarker(taken, route, true, d.EdgeTargetSide[e], d.EdgeEndMarker[e], d.EdgeEndMarkerWidth[e], straight);
			}
		}

		for (var e = 0; e < d.EdgeCount; e++)
		{
			var route = d.EdgeRoute[e];
			if (route.Count == 0)
			{
				continue;
			}

			if (HasStartLabel(d, e))
			{
				var along = m.EndLabelAlong + d.EdgeStartMarker[e];
				EndLabelAt(d, e, false, d.EdgeSourceSide[e], d.EdgeStartLabelWidth[e], d.EdgeStartLabelHeight[e], along, walls, taken);
				taken.AddCentred(d.EdgeStartLabelX[e], d.EdgeStartLabelY[e], d.EdgeStartLabelWidth[e], d.EdgeStartLabelHeight[e]);
			}

			if (HasEndLabel(d, e))
			{
				var along = m.EndLabelAlong + Math.Max(d.EdgeEndMarker[e], d.HeadRoom);
				EndLabelAt(d, e, true, d.EdgeTargetSide[e], d.EdgeEndLabelWidth[e], d.EdgeEndLabelHeight[e], along, walls, taken);
				taken.AddCentred(d.EdgeEndLabelX[e], d.EdgeEndLabelY[e], d.EdgeEndLabelWidth[e], d.EdgeEndLabelHeight[e]);
			}
		}
	}

	private static bool HasStartLabel(DreadDiagram d, int e) => d.EdgeStartLabelWidth[e] > 0 || d.EdgeStartLabelHeight[e] > 0;

	private static bool HasEndLabel(DreadDiagram d, int e) => d.EdgeEndLabelWidth[e] > 0 || d.EdgeEndLabelHeight[e] > 0;

	// The box a marker at an end of the route is drawn in: out along the first leg on straight routes, or else
	// straight out of the end's side, `width` across and centred on the line.
	private static void AddMarker(DreadRects taken, DreadRoute route, bool atEnd, int side, double length, double width, bool straight)
	{
		var r = route.Values;
		var a = atEnd ? route.Count - 3 : 0;
		var b = atEnd ? route.Count - 6 : 3;
		var ax = r[a];
		var ay = r[a + 1];
		var legX = r[b] - ax;
		var legY = r[b + 1] - ay;
		var leg = InauguralSwim.JsMath.Hypot(legX, legY);
		var along = straight && leg > 0;
		var dx = along ? legX / leg : side == DreadDirection.SideLeft ? -1 : side == DreadDirection.SideRight ? 1 : 0;
		var dy = along ? legY / leg : side == DreadDirection.SideTop ? -1 : side == DreadDirection.SideBottom ? 1 : 0;
		var h = width / 2;
		var x0 = ax - (dy * h);
		var x1 = ax + (dy * h);
		var x2 = ax + (dx * length) - (dy * h);
		var x3 = ax + (dx * length) + (dy * h);
		var y0 = ay + (dx * h);
		var y1 = ay - (dx * h);
		var y2 = ay + (dy * length) + (dx * h);
		var y3 = ay + (dy * length) - (dx * h);
		taken.Add(
			Math.Min(Math.Min(x0, x1), Math.Min(x2, x3)),
			Math.Min(Math.Min(y0, y1), Math.Min(y2, y3)),
			Math.Max(Math.Max(x0, x1), Math.Max(x2, x3)),
			Math.Max(Math.Max(y0, y1), Math.Max(y2, y3)));
	}

	// Places the label of size `width` by `height` at the source end of edge `e`, or at its target end when `atEnd`.
	private static void EndLabelAt(DreadDiagram d, int e, bool atEnd, int side, double width, double height, double along, DreadRects walls, DreadRects taken)
	{
		var route = d.EdgeRoute[e];
		var r = route.Values;
		var first = atEnd ? route.Count - 3 : 0;
		var step = atEnd ? -3 : 3;
		var px = r[first];
		var py = r[first + 1];
		var horizontal = side == DreadDirection.SideLeft || side == DreadDirection.SideRight;
		var sign = side == DreadDirection.SideTop || side == DreadDirection.SideLeft ? -1 : 1;
		var lean = 0;
		for (var k = first; k >= 0 && k < route.Count; k += step)
		{
			var off = horizontal ? r[k + 1] - py : r[k] - px;
			if (Math.Abs(off) > 1e-6)
			{
				lean = off > 0 ? 1 : -1;
				break;
			}
		}

		var deep = horizontal ? width : height;
		var wide = horizontal ? height : width;
		var across = d.Metrics.EndLabelAcross + (wide / 2);
		var near = lean > 0 ? -1 : 1;
		var a = PushFor(px, py, horizontal, sign, near, along, deep, across, width, height, walls, taken);
		var b = PushFor(px, py, horizontal, sign, -near, along, deep, across, width, height, walls, taken);
		var away = near;
		var push = 0.0;
		if (!double.IsNaN(a) && (double.IsNaN(b) || a <= b))
		{
			push = a;
		}
		else if (!double.IsNaN(b))
		{
			away = -near;
			push = b;
		}

		var reach = (horizontal ? px : py) + (sign * (along + push + (deep / 2)));
		var beside = (horizontal ? py : px) + (away * across);
		var x = horizontal ? reach : beside;
		var y = horizontal ? beside : reach;
		if (atEnd)
		{
			d.EdgeEndLabelX[e] = x;
			d.EdgeEndLabelY[e] = y;
		}
		else
		{
			d.EdgeStartLabelX[e] = x;
			d.EdgeStartLabelY[e] = y;
		}
	}

	// How far out along the line the label must move on side `away` to clear what is in its way, or NaN where that
	// runs into a wall.
	private static double PushFor(double px, double py, bool horizontal, int sign, int away, double along, double deep, double across, double width, double height, DreadRects walls, DreadRects taken)
	{
		var push = 0.0;
		for (var tries = 0; tries <= taken.Count; tries++)
		{
			var reach = (horizontal ? px : py) + (sign * (along + push + (deep / 2)));
			var beside = (horizontal ? py : px) + (away * across);
			var x = horizontal ? reach : beside;
			var y = horizontal ? beside : reach;
			var x0 = x - (width / 2);
			var y0 = y - (height / 2);
			var x1 = x + (width / 2);
			var y1 = y + (height / 2);
			if (walls.FirstHit(x0, y0, x1, y1) >= 0)
			{
				return double.NaN;
			}

			var hit = taken.FirstHit(x0, y0, x1, y1);
			if (hit < 0)
			{
				return push;
			}

			var lo = horizontal ? x0 : y0;
			var hi = horizontal ? x1 : y1;
			var hitLo = horizontal ? taken.X0[hit] : taken.Y0[hit];
			var hitHi = horizontal ? taken.X1[hit] : taken.Y1[hit];
			push += sign > 0 ? hitHi - lo : hi - hitLo;
		}

		return double.NaN;
	}

	private static bool Hit(double[] lo, double[] hi, int count, double at, double inside)
	{
		for (var k = 0; k < count; k++)
		{
			if (at > lo[k] + inside && at < hi[k] - inside)
			{
				return true;
			}
		}

		return false;
	}

	// The place between `from` and `to` with the most room from the routes, the nearest to `x` on a tie: the ends
	// and the middle of each gap between spans.
	private static double BestClearance(double[] lo, double[] hi, int count, int[] order, int[] spare, double gap, double from, double to, double x)
	{
		for (var k = 0; k < count; k++)
		{
			order[k] = k;
		}

		DreadSort.StableByKey(order, 0, count, lo, spare);
		var bestX = x;
		var bestClear = double.NegativeInfinity;
		for (var turn = 0; turn < 2; turn++)
		{
			var at = turn == 0 ? from : to;
			var clear = double.PositiveInfinity;
			for (var k = 0; k < count; k++)
			{
				clear = Math.Min(clear, Math.Max(lo[k] + gap - at, at - hi[k] + gap));
			}

			if (Better(clear, at, bestClear, bestX, x))
			{
				bestClear = clear;
				bestX = at;
			}
		}

		var reach = hi[order[0]] - gap;
		for (var k = 1; k < count; k++)
		{
			var start = lo[order[k]] + gap;
			var mid = (reach + start) / 2;
			if (mid > from && mid < to && Better((start - reach) / 2, mid, bestClear, bestX, x))
			{
				bestClear = (start - reach) / 2;
				bestX = mid;
			}

			reach = Math.Max(reach, hi[order[k]] - gap);
		}

		return bestX;
	}

	private static bool Better(double clear, double at, double bestClear, double bestX, double x)
	{
		if (!(clear >= -Slack))
		{
			return false;
		}

		var by = bestClear - clear;
		if (by == 0 || double.IsNaN(by))
		{
			by = Math.Abs(at - x) - Math.Abs(bestX - x);
		}

		if (by == 0 || double.IsNaN(by))
		{
			by = at - bestX;
		}

		return by < 0;
	}
}
