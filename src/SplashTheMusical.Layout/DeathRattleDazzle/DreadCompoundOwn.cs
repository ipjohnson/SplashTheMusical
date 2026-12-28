namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The edges with a label between a group and one of its own members. Each runs down from the group's top into the
/// member's top, and their labels sit in a band of rows at the top of the group, below its title and right of every
/// such line. It follows <c>compound-own.ts</c> of <c>@mermaid-js/core</c> 13.0.0, MIT.
/// </summary>
internal static class DreadCompoundOwn
{
	/// <summary>Sets up the edges of <see cref="DreadCompoundState.Stray"/>, with the room their labels keep.</summary>
	public static void SetUp(DreadCompoundState c)
	{
		var g = c.Graph;
		var count = c.StrayCount;
		c.OwnEdge = c.Arena.Ints(count);
		c.OwnGroup = c.Arena.Ints(count);
		c.OwnMember = c.Arena.Ints(count);
		c.OwnFromGroup = c.Arena.Bools(count);
		c.OwnOffset = c.Arena.Doubles(count);
		c.OwnCount = count;
		for (var k = 0; k < count; k++)
		{
			var e = c.Stray[k];
			var fromGroup = c.Depth[g.Source[e]] < c.Depth[g.Target[e]];
			c.OwnEdge[k] = e;
			c.OwnGroup[k] = fromGroup ? g.Source[e] : g.Target[e];
			c.OwnMember[k] = fromGroup ? g.Target[e] : g.Source[e];
			c.OwnFromGroup[k] = fromGroup;
		}

		// The lines into one member stand a pitch apart round its middle.
		for (var k = 0; k < count; k++)
		{
			var lines = 0;
			var nth = 0;
			for (var o = 0; o < count; o++)
			{
				if (c.OwnMember[o] == c.OwnMember[k])
				{
					if (o < k)
					{
						nth++;
					}

					lines++;
				}
			}

			c.OwnOffset[k] = (nth - ((lines - 1) / 2.0)) * c.Metrics.PortPitch;
		}

		c.OwnGapX = Math.Max(c.Metrics.EndLabelAcross, c.Metrics.PortPitch / 2);
		c.OwnGapY = c.Metrics.LoopGap;
	}

	/// <summary>
	/// The height of the band for the labels of the level's group's edges to its own members, and widens the level's
	/// box for them right of the lines.
	/// </summary>
	public static double Band(DreadCompoundState c, DreadCompoundLevel level)
	{
		var g = c.Graph;
		var group = level.Id;
		if (group < 0)
		{
			return 0;
		}

		var height = 0.0;
		var widest = 0.0;
		var labelled = 0;
		var rightmost = double.NegativeInfinity;
		var layer = level.Layer!;
		for (var k = 0; k < c.OwnCount; k++)
		{
			if (c.OwnGroup[k] != group)
			{
				continue;
			}

			var e = c.OwnEdge[k];
			if (g.LabelWidth[e] > 0)
			{
				labelled++;
				height += g.LabelHeight[e] + c.OwnGapY;
				widest = Math.Max(widest, g.LabelWidth[e]);
			}

			// The member's middle in the box, through the item of this level that holds it.
			var m = c.OwnMember[k];
			var d = m;
			var x = 0.0;
			while (g.Parent[d] != group)
			{
				x += g.X[d] - (d == m ? 0 : g.Width[d] / 2);
				d = g.Parent[d];
			}

			var dx = LayerX(level, layer, level.IndexOf(d));
			var mid = d == m ? dx : dx - (g.Width[d] / 2) + x;
			rightmost = Math.Max(rightmost, mid + c.OwnOffset[k]);
		}

		if (labelled == 0)
		{
			return 0;
		}

		var crossing = c.Arena.Doubles(level.PortCount);
		var crossings = 0;
		for (var i = 0; i < level.PortCount; i++)
		{
			var port = level.Ports[i];
			if (c.PortSide[port] != DreadDirection.SideTop)
			{
				continue;
			}

			if (level.Dummies[i] >= 0)
			{
				crossing[crossings++] = LayerX(level, layer, level.Dummies[i]);
				continue;
			}

			var inner = c.PortInner[port];
			var at = LayerX(level, layer, level.IndexOf(inner));
			if (g.IsGroup[inner] && c.EndpointBelow(inner, c.PortEdge[port], c.PortOut[port]))
			{
				at += c.PortX[c.PortOf(c.LevelOf[inner], c.PortEdge[port], c.PortOut[port])] - (g.Width[inner] / 2);
			}

			crossing[crossings++] = at;
		}

		var right = ClearOf(rightmost + c.OwnGapX, widest, crossing, crossings, c.OwnGapX) + widest;
		level.BoxWidth = Math.Max(level.BoxWidth, (2 * (right + g.PadX[group])) - level.ContentWidth);
		return Math.Max(0, g.PadTop[group] + height - level.PadTop);
	}

	/// <summary>Whether a line down at <paramref name="offset"/> from the middle of a group <paramref name="width"/> wide touches its title at the top.</summary>
	public static bool UnderTopTitle(DreadCompound g, int group, double width, double offset, double clearance)
	{
		var title = Math.Max(0, g.MinWidth[group] - (2 * g.PadX[group])) / 2;
		var mid = g.TitleSide[group] * ((width / 2) - g.PadX[group] - title);
		return !g.TitleLow[group] && title > 0 && Math.Abs(offset - mid) < title + clearance;
	}

	/// <summary>The routes of the edges: down from the group's top, or from below its title where the title is in the way, to a place on the member's top where no other line ends.</summary>
	public static void PlaceEdges(DreadCompoundState c)
	{
		var g = c.Graph;
		var pitch = c.Metrics.PortPitch;
		var taken = c.Arena.Doubles(g.EdgeCount);
		for (var k = 0; k < c.OwnCount; k++)
		{
			var e = c.OwnEdge[k];
			var group = c.OwnGroup[k];
			var m = c.OwnMember[k];
			var top = g.Y[m] - (g.Height[m] / 2);
			var count = 0;
			for (var o = 0; o < g.EdgeCount; o++)
			{
				if (o == e || (g.Source[o] != m && g.Target[o] != m))
				{
					continue;
				}

				var route = g.Route[o];
				var at = g.Target[o] == m ? route.Count - 3 : 0;
				if (at >= 0 && at + 1 < route.Count && Math.Abs(route.Values[at + 1] - top) < 1e-6)
				{
					taken[count++] = route.Values[at];
				}
			}

			var want = g.X[m] + c.OwnOffset[k];
			var x = want;
			for (var turn = 0; turn < 2; turn++)
			{
				var step = turn == 0 ? pitch : -pitch;
				var tried = want;
				while (Near(taken, count, tried, pitch))
				{
					tried += step;
				}

				if (2 * Math.Abs(tried - g.X[m]) <= g.Width[m] - pitch)
				{
					x = tried;
					break;
				}
			}

			var frame = g.Y[group] - (g.Height[group] / 2);
			if (UnderTopTitle(g, group, g.Width[group], x - g.X[group], c.Metrics.EndLabelAcross))
			{
				frame += g.PadTop[group];
			}

			var own = g.Route[e];
			own.Clear();
			if (c.OwnFromGroup[k])
			{
				own.Push(x, frame, 0);
				own.Push(x, top, 0);
			}
			else
			{
				own.Push(x, top, 0);
				own.Push(x, frame, 0);
			}
		}
	}

	/// <summary>The labels of the edges: one a row in the band below the group's title, right of all its such lines.</summary>
	public static void PlaceLabels(DreadCompoundState c)
	{
		var g = c.Graph;
		var done = c.Arena.Bools(c.OwnCount);
		var crossing = c.Arena.Doubles(0);
		for (var first = 0; first < c.OwnCount; first++)
		{
			if (done[first])
			{
				continue;
			}

			var group = c.OwnGroup[first];
			var rightmost = double.NegativeInfinity;
			for (var k = first; k < c.OwnCount; k++)
			{
				if (c.OwnGroup[k] == group)
				{
					rightmost = Math.Max(rightmost, g.Route[c.OwnEdge[k]].Values[0]);
				}
			}

			var y = g.Y[group] - (g.Height[group] / 2) + g.PadTop[group];
			for (var k = first; k < c.OwnCount; k++)
			{
				if (c.OwnGroup[k] != group)
				{
					continue;
				}

				done[k] = true;
				var e = c.OwnEdge[k];
				if (g.LabelWidth[e] <= 0)
				{
					continue;
				}

				var count = 0;
				for (var pass = 0; pass < 2; pass++)
				{
					count = 0;
					for (var o = 0; o < g.EdgeCount; o++)
					{
						var r = g.Route[o].Values;
						for (var at = 3; at < g.Route[o].Count; at += 3)
						{
							if (Math.Abs(r[at] - r[at - 3]) > 1e-6)
							{
								continue;
							}

							var lo = Math.Min(r[at + 1], r[at - 2]);
							var hi = Math.Max(r[at + 1], r[at - 2]);
							if (lo < y + g.LabelHeight[e] - 1e-6 && hi > y + 1e-6)
							{
								if (pass == 1)
								{
									crossing[count] = r[at];
								}

								count++;
							}
						}
					}

					if (pass == 0 && crossing.Length < count)
					{
						crossing = c.Arena.Doubles(count);
					}
				}

				g.LabelX[e] = ClearOf(rightmost + c.OwnGapX, g.LabelWidth[e], crossing, count, c.OwnGapX) + (g.LabelWidth[e] / 2);
				g.LabelY[e] = y + (g.LabelHeight[e] / 2);
				y += g.LabelHeight[e] + c.OwnGapY;
			}
		}
	}

	// The left end of a run `w` long from `start` on, `gap` clear of every line at `xs`.
	private static double ClearOf(double start, double w, double[] xs, int count, double gap)
	{
		DreadSort.Doubles(xs, 0, count);
		var at = start;
		for (var i = 0; i < count; i++)
		{
			if (xs[i] > at - gap && xs[i] < at + w + gap)
			{
				at = xs[i] + gap;
			}
		}

		return at;
	}

	private static bool Near(double[] taken, int count, double x, double pitch)
	{
		for (var i = 0; i < count; i++)
		{
			if (Math.Abs(taken[i] - x) < pitch - 1e-6)
			{
				return true;
			}
		}

		return false;
	}

	// The place of an item of the layer across the level's box, before the content is moved into it.
	private static double LayerX(DreadCompoundLevel level, DreadLevel layer, int item) => level.Vertical ? layer.NodeX[item] : level.Across(layer.NodeY[item]);
}
