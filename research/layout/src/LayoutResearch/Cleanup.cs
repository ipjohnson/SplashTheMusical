namespace LayoutResearch;

/// <summary>
/// Small rules applied to a finished drawing, one trace at a time, with nothing laid out again. Each rule slides one
/// inner segment of a trace sideways. A segment between two turns that go back on each other is a detour, and it
/// slides inward to shorten it. A segment between two turns that go the same way is a step, and it slides until one
/// of the turns is gone. A slide is kept only when the trace stays clear of every node, label and other trace, crosses
/// no more traces than before, and ends shorter or with fewer bends. The rules are our own.
/// </summary>
static class Cleanup
{
	private const double Eps = 0.01;

	/// <summary>How many times the last call tried a trace.</summary>
	public static long Tries;

	/// <summary>The most traces one call tries. It counts tries and not time, so a diagram always gives the same drawing.</summary>
	public static long TryLimit = 20_000;

	/// <summary>How many points of other traces the last call looked at, and the most one call may.</summary>
	public static long Work, WorkLimit = 100_000_000;

	public static int Apply(Diagram d, Drawing g, double pitch = 12, double stub = 14, double clearance = 8, HashSet<int>? kept = null, long workLimit = 0)
	{
		var moves = 0;
		Tries = 0;
		Work = 0;
		var n = d.Nodes.Count;

		// The frames each node lies in, so a trace is kept out of a frame it neither starts nor ends in.
		var inFrame = new bool[n, Math.Max(g.Frames.Count, 1)];
		for (var v = 0; v < n; v++)
		{
			for (var f = 0; f < g.Frames.Count; f++)
			{
				var frame = g.Frames[f];
				inFrame[v, f] = g.X[v] > frame.X && g.X[v] < frame.X + frame.Width && g.Y[v] > frame.Y && g.Y[v] < frame.Y + frame.Height;
			}
		}

		var labelOf = new Dictionary<int, LabelBox>();
		foreach (var label in g.Labels)
		{
			labelOf[label.Edge] = label;
		}

		bool Horizontal(Point a, Point b) => Math.Abs(a.Y - b.Y) < Eps;

		// The box around each trace. A check against another trace starts with its box, which rules most of them out.
		var boxes = new (double MinX, double MinY, double MaxX, double MaxY)[g.Routes.Count];
		void Box(int r)
		{
			var box = (MinX: double.PositiveInfinity, MinY: double.PositiveInfinity, MaxX: double.NegativeInfinity, MaxY: double.NegativeInfinity);
			foreach (var p in g.Routes[r].Points)
			{
				box = (Math.Min(box.MinX, p.X), Math.Min(box.MinY, p.Y), Math.Max(box.MaxX, p.X), Math.Max(box.MaxY, p.Y));
			}

			boxes[r] = box;
		}

		for (var r = 0; r < g.Routes.Count; r++)
		{
			Box(r);
		}

		bool Near(int r, Point a, Point b, double grow) =>
			Math.Max(a.X, b.X) + grow >= boxes[r].MinX && Math.Min(a.X, b.X) - grow <= boxes[r].MaxX
			&& Math.Max(a.Y, b.Y) + grow >= boxes[r].MinY && Math.Min(a.Y, b.Y) - grow <= boxes[r].MaxY;

		bool HitsBox(Point a, Point b, double x, double y, double width, double height, double grow) =>
			Math.Max(a.X, b.X) > x - width / 2 - grow + Eps && Math.Min(a.X, b.X) < x + width / 2 + grow - Eps
			&& Math.Max(a.Y, b.Y) > y - height / 2 - grow + Eps && Math.Min(a.Y, b.Y) < y + height / 2 + grow - Eps;

		// Whether one segment of the trace may lie from a to b.
		bool Clear(int routeIndex, Point a, Point b, bool end)
		{
			var route = g.Routes[routeIndex];
			var e = d.Edges[route.Edge];
			for (var v = 0; v < n; v++)
			{
				// The first and last segments touch their own node, so only the others are held clear of it.
				if (end && (v == e.From || v == e.To))
				{
					continue;
				}

				if (HitsBox(a, b, g.X[v], g.Y[v], d.Nodes[v].Width, d.Nodes[v].Height, clearance))
				{
					return false;
				}
			}

			foreach (var label in g.Labels)
			{
				if (label.Edge != route.Edge && HitsBox(a, b, label.X, label.Y, label.Width, label.Height, 3))
				{
					return false;
				}
			}

			for (var f = 0; f < g.Frames.Count; f++)
			{
				var frame = g.Frames[f];
				if (!inFrame[e.From, f] && !inFrame[e.To, f]
					&& HitsBox(a, b, frame.X + frame.Width / 2, frame.Y + frame.Height / 2, frame.Width, frame.Height, 0))
				{
					return false;
				}
			}

			var horizontal = Horizontal(a, b);
			for (var r = 0; r < g.Routes.Count; r++)
			{
				if (r == routeIndex || !Near(r, a, b, pitch))
				{
					continue;
				}

				var other = g.Routes[r].Points;
				Work += other.Count;
				for (var i = 0; i + 1 < other.Count; i++)
				{
					if (Horizontal(other[i], other[i + 1]) != horizontal)
					{
						continue;
					}

					var apart = horizontal ? Math.Abs(other[i].Y - a.Y) : Math.Abs(other[i].X - a.X);
					var overlap = horizontal
						? Math.Min(Math.Max(a.X, b.X), Math.Max(other[i].X, other[i + 1].X)) - Math.Max(Math.Min(a.X, b.X), Math.Min(other[i].X, other[i + 1].X))
						: Math.Min(Math.Max(a.Y, b.Y), Math.Max(other[i].Y, other[i + 1].Y)) - Math.Max(Math.Min(a.Y, b.Y), Math.Min(other[i].Y, other[i + 1].Y));
					if (apart < pitch - Eps && overlap > -pitch / 2)
					{
						return false;
					}
				}
			}

			return true;
		}

		int Crossings(int routeIndex, List<Point> points)
		{
			var count = 0;
			for (var i = 0; i + 1 < points.Count; i++)
			{
				var a = points[i];
				var b = points[i + 1];
				var horizontal = Horizontal(a, b);
				for (var r = 0; r < g.Routes.Count; r++)
				{
					if (r == routeIndex || !Near(r, a, b, 0))
					{
						continue;
					}

					var other = g.Routes[r].Points;
					Work += other.Count;
					for (var j = 0; j + 1 < other.Count; j++)
					{
						var c = other[j];
						var e = other[j + 1];
						if (Horizontal(c, e) == horizontal)
						{
							continue;
						}

						var (h1, h2, v1, v2) = horizontal ? (a, b, c, e) : (c, e, a, b);
						if (v1.X > Math.Min(h1.X, h2.X) + Eps && v1.X < Math.Max(h1.X, h2.X) - Eps && h1.Y > Math.Min(v1.Y, v2.Y) + Eps && h1.Y < Math.Max(v1.Y, v2.Y) - Eps)
						{
							count++;
						}
					}
				}
			}

			return count;
		}

		double Length(List<Point> points)
		{
			var sum = 0.0;
			for (var i = 0; i + 1 < points.Count; i++)
			{
				sum += Math.Abs(points[i].X - points[i + 1].X) + Math.Abs(points[i].Y - points[i + 1].Y);
			}

			return sum;
		}

		List<Point> Simplify(List<Point> points, List<Point> result)
		{
			result.Clear();
			foreach (var p in points)
			{
				if (result.Count > 0 && Math.Abs(result[^1].X - p.X) < Eps && Math.Abs(result[^1].Y - p.Y) < Eps)
				{
					continue;
				}

				if (result.Count > 1)
				{
					var a = result[^2];
					var b = result[^1];
					if ((Math.Abs(a.X - b.X) < Eps && Math.Abs(b.X - p.X) < Eps) || (Math.Abs(a.Y - b.Y) < Eps && Math.Abs(b.Y - p.Y) < Eps))
					{
						result[^1] = p;
						continue;
					}
				}

				result.Add(p);
			}

			return result;
		}

		var known = new Dictionary<(Point, Point, bool), bool>();
		var targets = new List<double>();
		var moved = new List<Point>();
		var simplified = new List<Point>();
		var stale = new bool[g.Routes.Count];
		Array.Fill(stale, true);

		bool Try(int routeIndex)
		{
			Tries++;
			var route = g.Routes[routeIndex];

			// A trace that shares a line with others stays as it is, so the shared line is not pulled apart.
			if (kept is not null && kept.Contains(route.Edge))
			{
				return false;
			}

			var p = route.Points;
			var before = -1;
			var length = Length(p);

			// Whether a segment is clear does not change while this trace is tried, and most segments of a candidate are
			// segments of the trace as it is, so each answer is kept.
			known.Clear();
			for (var i = 1; i + 2 < p.Count; i++)
			{
				var horizontal = Horizontal(p[i], p[i + 1]);
				var at = horizontal ? p[i].Y : p[i].X;
				var previous = horizontal ? p[i - 1].Y : p[i - 1].X;
				var next = horizontal ? p[i + 2].Y : p[i + 2].X;
				targets.Clear();
				if ((previous - at) * (next - at) > 0)
				{
					// A detour: slide toward the nearer end, and when that is blocked, as far toward it as is free.
					var nearer = Math.Abs(previous - at) <= Math.Abs(next - at) ? previous : next;
					for (var t = nearer; Math.Abs(t - at) > pitch / 2 && targets.Count < 4096; t += Math.Sign(at - nearer) * pitch)
					{
						targets.Add(t);
					}
				}
				else
				{
					// A step: slide to either end, which removes that turn.
					targets.Add(previous);
					targets.Add(next);
				}

				foreach (var target in targets)
				{
					// The first and last segments keep a stub, so a trace still leaves and enters its node squarely, and
					// the last one keeps room for its label.
					var room = stub;
					if (i + 2 == p.Count - 1 && labelOf.TryGetValue(route.Edge, out var label))
					{
						room = Math.Max(stub, (Horizontal(p[^2], p[^1]) ? label.Width : label.Height) + 16);
					}

					if ((i == 1 && Math.Abs(target - previous) < stub) || (i + 2 == p.Count - 1 && Math.Abs(target - next) < room))
					{
						continue;
					}

					moved.Clear();
					moved.AddRange(p);
					moved[i] = horizontal ? new Point(p[i].X, target) : new Point(target, p[i].Y);
					moved[i + 1] = horizontal ? new Point(p[i + 1].X, target) : new Point(target, p[i + 1].Y);
					var result = Simplify(moved, simplified);
					if (result.Count < 2 || (result.Count >= p.Count && Length(result) > length - 0.5))
					{
						continue;
					}

					var clear = true;
					for (var k = 0; clear && k + 1 < result.Count; k++)
					{
						var key = (result[k], result[k + 1], k == 0 || k + 2 == result.Count);
						if (!known.TryGetValue(key, out clear))
						{
							clear = Clear(routeIndex, key.Item1, key.Item2, key.Item3);
							known[key] = clear;
						}
					}

					if (!clear)
					{
						continue;
					}

					if (before < 0)
					{
						before = Crossings(routeIndex, p);
					}

					if (Crossings(routeIndex, result) > before)
					{
						continue;
					}

					var was = boxes[routeIndex];
					g.Routes[routeIndex] = route with { Points = new List<Point>(result) };
					Box(routeIndex);

					// Only a trace near where this one was or is can now be tried with another outcome.
					var now = boxes[routeIndex];
					for (var r = 0; r < boxes.Length; r++)
					{
						var b = boxes[r];
						stale[r] |= (b.MaxX + pitch >= was.MinX && b.MinX - pitch <= was.MaxX && b.MaxY + pitch >= was.MinY && b.MinY - pitch <= was.MaxY)
							|| (b.MaxX + pitch >= now.MinX && b.MinX - pitch <= now.MaxX && b.MaxY + pitch >= now.MinY && b.MinY - pitch <= now.MaxY);
					}

					return true;
				}
			}

			return false;
		}

		for (var round = 0; round < 200; round++)
		{
			var changed = false;
			for (var r = 0; r < g.Routes.Count; r++)
			{
				// A trace that failed, with nothing near it changed since, would fail the same way again.
				if (!stale[r])
				{
					continue;
				}

				while (Tries < TryLimit && Work < (workLimit > 0 ? workLimit : WorkLimit) && Try(r))
				{
					changed = true;
					moves++;
				}

				stale[r] = false;
			}

			if (!changed)
			{
				break;
			}
		}

		return moves;
	}
}
