using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Diagrams;

/// <summary>
/// The pass of the config's <c>dread.joinTargets</c>, which runs after DeathRattleDazzle has routed a graph: the edges
/// that enter one node from one side, with one line style and no label, come together on one line before the node and
/// enter it at one port.
/// </summary>
/// <remarks>
/// <para>
/// Each edge keeps its route up to its last turn, runs on along the flow to a shared line across it, and follows that
/// line to the port, which is the middle one of the ports the edges had. Every edge on a shared line has the same
/// target, so the line hides no edge's end. The shared line takes the place of the edges' turn nearest the node, or a
/// place between it and the node, the first of them where no part of the new routes lies on a segment of an edge
/// outside the group. Edges with no such place stay as they are.
/// </para>
/// <para>
/// It moves no node and frees no room: the ports and the tracks the edges had stay empty, so the drawing keeps its
/// size. An edge with a label keeps its own line, because its label stands on the part it would share. The pass is our
/// own. It lives in the core, as <see cref="DreadRefinement"/> does, and <see cref="DreadLayout.Run"/> alone gives the
/// engine's drawing without it.
/// </para>
/// </remarks>
internal static class DreadJoins
{
	private const double Eps = 0.01;

	/// <summary>How near two lines that run the same way are to count as lying on each other.</summary>
	private const double Near = 4;

	/// <summary>The least room between a shared line and the node, which keeps the marker at the port clear of it.</summary>
	private const double LeastRoom = 10;

	/// <summary>Joins what it can and gives the number of edges that now share a line into their node.</summary>
	public static int Apply(LayoutGraph graph, DreadCheck? check)
	{
		ArgumentNullException.ThrowIfNull(graph);
		var horizontal = graph.Direction is LayoutDirection.LeftToRight or LayoutDirection.RightToLeft;
		var bundles = new Dictionary<string, List<int>>(StringComparer.Ordinal);
		var order = new List<string>();
		for (var e = 0; e < graph.Edges.Count; e++)
		{
			var edge = graph.Edges[e];
			var n = edge.Points.Count;
			if (edge.Target < 0 || edge.Source == edge.Target || edge.Invisible || n < 2 || Labelled(edge))
			{
				continue;
			}

			var port = edge.Points[n - 1];
			var before = edge.Points[n - 2];
			if (Math.Abs(Across(before, horizontal) - Across(port, horizontal)) > Eps || Math.Abs(Along(before, horizontal) - Along(port, horizontal)) < Eps)
			{
				continue;
			}

			var forward = Along(port, horizontal) > Along(before, horizontal) ? 1 : -1;
			var side = forward * (long)Math.Round(Along(port, horizontal) * 10);
			var key = $"{edge.Target}|{edge.Line}|{side}";
			if (!bundles.TryGetValue(key, out var list))
			{
				list = [];
				bundles[key] = list;
				order.Add(key);
			}

			list.Add(e);
		}

		var joined = 0;
		foreach (var key in order)
		{
			check?.Tick();
			var bundle = bundles[key];
			if (bundle.Count >= 2 && Join(graph, bundle, horizontal))
			{
				joined += bundle.Count;
			}
		}

		return joined;
	}

	private static bool Labelled(LayoutEdge edge)
	{
		foreach (var label in edge.Labels)
		{
			if (label.Width > 0)
			{
				return true;
			}
		}

		return false;
	}

	private static double Along(LayoutPoint p, bool horizontal) => horizontal ? p.X : p.Y;

	private static double Across(LayoutPoint p, bool horizontal) => horizontal ? p.Y : p.X;

	private static LayoutPoint Point(double along, double across, bool horizontal) => horizontal ? new LayoutPoint(along, across) : new LayoutPoint(across, along);

	/// <summary>Joins the edges of <paramref name="bundle"/>, which enter one node from one side, and gives whether a place for their shared line was found.</summary>
	private static bool Join(LayoutGraph graph, List<int> bundle, bool horizontal)
	{
		var count = bundle.Count;
		var keep = new int[count];
		var turn = new double[count];
		var level = new double[count];
		var ports = new double[count];
		var first = graph.Edges[bundle[0]].Points;
		var target = Along(first[^1], horizontal);
		var forward = target > Along(first[^2], horizontal) ? 1 : -1;
		for (var i = 0; i < count; i++)
		{
			var points = graph.Edges[bundle[i]].Points;
			var n = points.Count;
			ports[i] = Across(points[n - 1], horizontal);
			if (n >= 3 && Math.Abs(Along(points[n - 3], horizontal) - Along(points[n - 2], horizontal)) < Eps)
			{
				// The route turns across the flow before its last run: it keeps what comes before the turn.
				keep[i] = n - 2;
				turn[i] = Along(points[n - 2], horizontal);
				level[i] = Across(points[n - 3], horizontal);
			}
			else
			{
				keep[i] = n - 1;
				turn[i] = Along(points[n - 2], horizontal);
				level[i] = Across(points[n - 1], horizontal);
			}
		}

		// The ports in order, to take the middle one.
		for (var i = 1; i < count; i++)
		{
			var at = ports[i];
			var k = i - 1;
			while (k >= 0 && ports[k] > at)
			{
				ports[k + 1] = ports[k];
				k--;
			}

			ports[k + 1] = at;
		}

		var port = ports[count / 2];
		var innermost = turn[0];
		for (var i = 1; i < count; i++)
		{
			innermost = forward > 0 ? Math.Max(innermost, turn[i]) : Math.Min(innermost, turn[i]);
		}

		var marker = 0.0;
		foreach (var e in bundle)
		{
			marker = Math.Max(marker, graph.Edges[e].TargetMarker);
		}

		var least = Math.Max(LeastRoom, marker + 2);
		var room = Math.Abs(target - innermost);
		var candidates = new double[3];
		candidates[0] = innermost;
		candidates[1] = target - (forward * Math.Max(least, room / 2));
		candidates[2] = target - (forward * Math.Max(least, room * 0.75));
		foreach (var line in candidates)
		{
			if (forward * (target - line) < least - Eps)
			{
				continue;
			}

			var routes = new List<List<LayoutPoint>>();
			var clear = true;
			for (var i = 0; i < count && clear; i++)
			{
				var points = graph.Edges[bundle[i]].Points;
				if (forward * (line - turn[i]) < -Eps)
				{
					clear = false;
					break;
				}

				var route = new List<LayoutPoint>();
				for (var k = 0; k < keep[i]; k++)
				{
					Add(route, points[k]);
				}

				var from = route.Count;
				Add(route, Point(line, level[i], horizontal));
				Add(route, Point(line, port, horizontal));
				Add(route, Point(target, port, horizontal));
				for (var k = Math.Max(from - 1, 0); k + 1 < route.Count && clear; k++)
				{
					clear = Clear(graph, bundle, route[k], route[k + 1]);
				}

				routes.Add(route);
			}

			if (!clear)
			{
				continue;
			}

			for (var i = 0; i < count; i++)
			{
				var points = graph.Edges[bundle[i]].Points;
				points.Clear();
				points.AddRange(routes[i]);
			}

			return true;
		}

		return false;
	}

	private static void Add(List<LayoutPoint> route, LayoutPoint p)
	{
		if (route.Count > 0 && Math.Abs(route[^1].X - p.X) < Eps && Math.Abs(route[^1].Y - p.Y) < Eps)
		{
			return;
		}

		route.Add(p);
	}

	/// <summary>Whether the segment from <paramref name="a"/> to <paramref name="b"/> lies on no segment of an edge outside <paramref name="bundle"/>.</summary>
	private static bool Clear(LayoutGraph graph, List<int> bundle, LayoutPoint a, LayoutPoint b)
	{
		var upright = Math.Abs(a.X - b.X) < Eps;
		for (var e = 0; e < graph.Edges.Count; e++)
		{
			if (bundle.Contains(e))
			{
				continue;
			}

			var points = graph.Edges[e].Points;
			for (var k = 0; k + 1 < points.Count; k++)
			{
				var (c, d) = (points[k], points[k + 1]);
				if (upright && Math.Abs(c.X - d.X) < Eps && Math.Abs(c.X - a.X) < Near
					&& Math.Min(Math.Max(a.Y, b.Y), Math.Max(c.Y, d.Y)) - Math.Max(Math.Min(a.Y, b.Y), Math.Min(c.Y, d.Y)) > Eps)
				{
					return false;
				}

				if (!upright && Math.Abs(c.Y - d.Y) < Eps && Math.Abs(c.Y - a.Y) < Near
					&& Math.Min(Math.Max(a.X, b.X), Math.Max(c.X, d.X)) - Math.Max(Math.Min(a.X, b.X), Math.Min(c.X, d.X)) > Eps)
				{
					return false;
				}
			}
		}

		return true;
	}
}
