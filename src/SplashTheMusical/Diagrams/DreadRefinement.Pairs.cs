using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Diagrams;

internal readonly partial struct DreadRefinement
{
	private const double PortOffset = 6;
	private const double Turn = DreadTracks.PairTurn;

	private double Rank(int index)
	{
		var node = _graph.Nodes[index];
		return Along(new(node.X, node.Y));
	}

	private double Lane(int index)
	{
		var node = _graph.Nodes[index];
		return Across(new(node.X, node.Y));
	}

	private double Half(int index)
	{
		var node = _graph.Nodes[index];
		return (_horizontal ? node.Height : node.Width) / 2;
	}

	private double Face(int index, int side)
	{
		var node = _graph.Nodes[index];
		return Rank(index) + side * (_horizontal ? node.Width : node.Height) / 2;
	}

	private LayoutEdge? Link(int source, int target)
	{
		foreach (var edge in _graph.Edges)
		{
			if (edge.Source == source && edge.Target == target)
			{
				return edge;
			}
		}

		return null;
	}

	// A fork or an opposing pair must have its side of the box to itself.
	private bool Room(int node, int side, int expected)
	{
		foreach (var edge in _graph.Edges)
		{
			if ((edge.Source == node && side * (Rank(edge.Target) - Rank(node)) > 0)
				|| (edge.Target == node && side * (Rank(edge.Source) - Rank(node)) > 0))
			{
				expected--;
			}
		}

		return expected == 0;
	}

	private static bool EligibleForPairs(LayoutGraph graph)
	{
		if (graph.Nodes.Count > 8 || graph.Edges.Count is < 2 or > 10 || graph.Groups.Count != 0)
		{
			return false;
		}

		foreach (var edge in graph.Edges)
		{
			if (edge.Invisible || edge.Source < 0 || edge.Target < 0 || edge.Source == edge.Target
				|| edge.Labels.Count > 1 || edge.Labels is [{ Placement: not LayoutLabelPlacement.Center }])
			{
				return false;
			}
		}

		return true;
	}

	private void SpreadPairs()
	{
		if (!CanSpreadPairs)
		{
			return;
		}

		foreach (var edge in _graph.Edges)
		{
			if (edge.Points.Count is < 2 or > 12)
			{
				return;
			}

			// A small graph can still be crowded. Preserve the minimal routing when a label
			// already touches an unrelated line, another label or a node.
			if (Named(edge))
			{
				var label = edge.Labels[0];
				var centre = new LayoutPoint(label.X, label.Y);
				if (!Free(centre, centre, edge, label.Width, label.Height))
				{
					return;
				}
			}
		}

		for (var n = 0; n < _graph.Nodes.Count; n++)
		{
			if (Half(n) < DreadTracks.PairHalfBreadth || !Room(n, 1, 2))
			{
				continue;
			}

			LayoutEdge? first = null;
			LayoutEdge? second = null;
			foreach (var edge in _graph.Edges)
			{
				if (edge.Source == n && Named(edge) && Face(n, 1) < Face(edge.Target, -1))
				{
					second = first;
					first = edge;
				}
			}

			if (first == null)
			{
				continue;
			}

			if (second == null)
			{
				var reverse = Link(first.Target, n);
				if (reverse != null && Named(reverse) && Room(first.Target, -1, 2))
				{
					Opposite(first, reverse);
				}
			}
			else if (first.Target != second.Target)
			{
				if (Rank(first.Target) >= Rank(second.Target))
				{
					(first, second) = (second, first);
				}

				Fork(first, second);
			}
		}
	}

	private void Opposite(LayoutEdge forward, LayoutEdge reverse)
	{
		var source = forward.Source;
		var target = forward.Target;
		var start = Face(source, 1);
		var end = Face(target, -1);
		var axis = Lane(source);
		var a = forward.Labels[0];
		var b = reverse.Labels[0];
		var spare = (end - start - Math.Max(Length(a), Length(b))) / 2;
		if (spare < DreadTracks.PairMinSpare || Half(target) < DreadTracks.PairHalfBreadth || !Same(axis, Lane(target)))
		{
			return;
		}

		var turn = Math.Min(Turn, spare - DreadTracks.PairLabelGap);
		var spread = Math.Max(Math.Max(Depth(a), Depth(b)) / 2 + 9, Math.Min(32, Math.Min(Half(source), Half(target))));
		var middle = (start + end) / 2;
		var top = axis - spread;
		var bottom = axis + spread;
		var up = axis - PortOffset;
		var down = axis + PortOffset;
		TryPair(forward, Point(middle, top),
			[Point(start, up), Point(start + turn, up), Point(start + turn, top), Point(end - turn, top), Point(end - turn, up), Point(end, up)],
			reverse, Point(middle, bottom),
			[Point(end, down), Point(end - turn, down), Point(end - turn, bottom), Point(start + turn, bottom), Point(start + turn, down), Point(start, down)]);
	}

	private void Fork(LayoutEdge near, LayoutEdge far)
	{
		var source = near.Source;
		var branch = near.Target;
		var target = far.Target;
		var start = Face(source, 1);
		var end = Face(branch, -1);
		var axis = Lane(source);
		var lane = Lane(branch);
		var side = Math.Sign(lane - axis);
		var width = Math.Max(Length(near.Labels[0]), Length(far.Labels[0]));
		if (Math.Abs(lane - axis) <= PortOffset || !Room(branch, -1, 1) || end - start < width + 50)
		{
			return;
		}

		var turn = start + Turn;
		var middle = (turn + end - 6) / 2;
		var exit = axis + side * PortOffset;
		var other = axis - side * PortOffset;
		var finish = Face(target, -1);
		ReadOnlySpan<LayoutPoint> shortRoute = [Point(start, exit), Point(turn, exit), Point(turn, lane), Point(end, lane)];
		var join = Link(branch, target);
		if (join == null)
		{
			// Two siblings on the same rank, on opposite sides of their parent.
			var farLane = Lane(target);
			if (Same(Rank(branch), Rank(target)) && Room(target, -1, 1) && side * (farLane - axis) < -PortOffset && finish >= middle + width / 2 + 15)
			{
				TryPair(near, Point(middle, lane), shortRoute, far, Point(middle, farLane),
					[Point(start, other), Point(turn, other), Point(turn, farLane), Point(finish, farLane)]);
			}

			return;
		}

		// One branch passes through an intermediate node. Turn the bypass back towards the join
		// halfway across the final gap, keeping the two incoming markers apart.
		var leave = Face(branch, 1);
		if (Named(join) || !Room(branch, 1, 1) || !Room(target, -1, 2) || !Same(Lane(target), axis)
			|| finish - leave < 44 || Half(target) < DreadTracks.PairHalfBreadth || Math.Abs(lane - axis) <= 8)
		{
			return;
		}

		var bypass = axis - side * Math.Max(Math.Abs(lane - axis), Math.Min(Half(target), Half(branch)));
		if (Math.Abs(bypass - lane) < Half(branch) + 10)
		{
			return;
		}

		var bend = (leave + finish) / 2;
		var arrival = axis - side * 8;
		var merge = axis + side * 8;
		TryPair(near, Point(middle, lane), shortRoute, far, Point(middle, bypass),
			[Point(start, other), Point(turn, other), Point(turn, bypass), Point(bend, bypass), Point(bend, arrival), Point(finish, arrival)],
			join, [Point(leave, lane), Point(bend, lane), Point(bend, merge), Point(finish, merge)]);
	}

	// Evaluate all the new lines and labels together. Save at most three short routes on the stack
	// so a blocked lane leaves both branches, their labels and the optional join exactly as they were.
	private void TryPair(LayoutEdge a, LayoutPoint labelA, ReadOnlySpan<LayoutPoint> routeA,
		LayoutEdge b, LayoutPoint labelB, ReadOnlySpan<LayoutPoint> routeB, LayoutEdge? join = null, ReadOnlySpan<LayoutPoint> routeJoin = default)
	{
		Span<LayoutPoint> oldA = stackalloc LayoutPoint[a.Points.Count];
		Span<LayoutPoint> oldB = stackalloc LayoutPoint[b.Points.Count];
		Span<LayoutPoint> oldJoin = stackalloc LayoutPoint[join?.Points.Count ?? 0];
		a.Points.CopyTo(oldA);
		b.Points.CopyTo(oldB);
		join?.Points.CopyTo(oldJoin);
		var oldLabelA = new LayoutPoint(a.Labels[0].X, a.Labels[0].Y);
		var oldLabelB = new LayoutPoint(b.Labels[0].X, b.Labels[0].Y);
		Replace(a, routeA, labelA);
		Replace(b, routeB, labelB);
		Replace(join, routeJoin, default);
		if (!ClearRoute(a) || !ClearRoute(b) || (join != null && !ClearRoute(join)))
		{
			Replace(a, oldA, oldLabelA);
			Replace(b, oldB, oldLabelB);
			Replace(join, oldJoin, default);
		}
	}

	private static void Replace(LayoutEdge? edge, ReadOnlySpan<LayoutPoint> route, LayoutPoint position)
	{
		if (edge == null)
		{
			return;
		}

		edge.Points.Clear();
		edge.Points.AddRange(route);
		if (Named(edge))
		{
			Move(edge.Labels[0], position);
		}
	}

	private bool ClearRoute(LayoutEdge edge)
	{
		var points = edge.Points;
		if (Math.Abs(Along(points[1]) - Along(points[0])) < edge.SourceMarker + DreadTracks.PairMarkerGap
			|| Math.Abs(Along(points[^1]) - Along(points[^2])) < edge.TargetMarker + DreadTracks.PairMarkerGap)
		{
			return false;
		}

		if (Named(edge))
		{
			var label = edge.Labels[0];
			var centre = new LayoutPoint(label.X, label.Y);
			if (!Free(centre, centre, edge, label.Width, label.Height)
				|| Math.Abs(Along(points[^1]) - Along(centre)) < Length(label) / 2 + edge.TargetMarker + DreadTracks.PairMarkerGap)
			{
				return false;
			}
		}

		for (var i = 1; i < points.Count; i++)
		{
			if (!Free(points[i - 1], points[i], edge))
			{
				return false;
			}
		}

		return true;
	}
}
