namespace LayoutResearch;

/// <summary>What the scorer reads from one finished drawing. It reads geometry only, so it scores any layout.</summary>
/// <remarks>
/// <para>
/// Why these measures. With no other engine to match, "better" has to be defined. The gate is a set of faults a drawing
/// must not have. The scores follow the research on what makes a diagram readable: Purchase, "Which aesthetic has the
/// greatest effect on human understanding?", 1997, found crossings by far the most important and bends second.
/// Purchase, "Metrics for graph drawing aesthetics", 2002, defines measures of this kind. Movement after an edit follows
/// the mental map of Misue, Eades, Lai and Sugiyama, "Layout adjustment and the mental map", 1995. These were read as
/// search summaries or cited from memory, not in full.
/// </para>
/// <para>
/// The scores are reported apart and never summed, because they pull against each other. The weights between them are
/// not settled. They are meant to be fitted to the owner's picks between pairs of drawings.
/// </para>
/// <para>
/// A node is treated as its box, whatever its shape. The scorer compares every segment with every other, so it is
/// slow on drawings with tens of thousands of segments.
/// </para>
/// </remarks>
sealed class Score
{
	// The gate: each is a count of faults, and a drawing passes with all at zero.
	public int NodeOverlaps;
	public int TracesThroughNodes;
	public int TracesOnOneLine;
	public int SlantedSegments;
	public int EndsOffBorder;
	public int LabelHits;

	// Reading cost.
	public int Crossings;
	public int Bends;
	public int Edges;
	public int StraightEdges;
	public int AgainstFlow;
	public double Length;

	/// <summary>The length of trace drawn, with a stretch that siblings share counted once.</summary>
	public double Ink;

	// Shape.
	public double Area;
	public double NodeArea;
	public double Width;
	public double Height;
	public int Parents;
	public int CentredParents;

	// Agreement with the source.
	public int SiblingPairs;
	public int SiblingPairsInDeclaredOrder;

	public bool PassesGate => NodeOverlaps + TracesThroughNodes + TracesOnOneLine + SlantedSegments + EndsOffBorder + LabelHits == 0;
}

/// <summary>Measures a finished drawing: the gate's faults, the reading cost, the shape and the agreement with the source.</summary>
static class Scorer
{
	private const double Eps = 0.01;

	private readonly record struct Segment(Point A, Point B, int Route, int Owner, int Edge)
	{
		public bool Horizontal => Math.Abs(A.Y - B.Y) < Eps;

		public bool Vertical => Math.Abs(A.X - B.X) < Eps;

		public double MinX => Math.Min(A.X, B.X);

		public double MaxX => Math.Max(A.X, B.X);

		public double MinY => Math.Min(A.Y, B.Y);

		public double MaxY => Math.Max(A.Y, B.Y);
	}

	public static Score Measure(Diagram d, Forest? f, Drawing g)
	{
		var s = new Score { Width = g.Width, Height = g.Height, Area = g.Width * g.Height, Edges = g.Routes.Count };
		var n = d.Nodes.Count;
		for (var i = 0; i < n; i++)
		{
			s.NodeArea += d.Nodes[i].Width * d.Nodes[i].Height;
			for (var j = i + 1; j < n; j++)
			{
				if (Math.Abs(g.X[i] - g.X[j]) < (d.Nodes[i].Width + d.Nodes[j].Width) / 2 - Eps
					&& Math.Abs(g.Y[i] - g.Y[j]) < (d.Nodes[i].Height + d.Nodes[j].Height) / 2 - Eps)
				{
					s.NodeOverlaps++;
				}
			}
		}

		var segments = new List<Segment>();
		for (var r = 0; r < g.Routes.Count; r++)
		{
			var route = g.Routes[r];
			var e = d.Edges[route.Edge];
			var p = route.Points;
			s.Bends += p.Count - 2;
			if (p.Count == 2)
			{
				s.StraightEdges++;
			}

			if (!OnBorder(p[0], g.X[e.From], g.Y[e.From], d.Nodes[e.From]) || !OnBorder(p[^1], g.X[e.To], g.Y[e.To], d.Nodes[e.To]))
			{
				s.EndsOffBorder++;
			}

			var along = d.Horizontal ? g.X[e.To] - g.X[e.From] : g.Y[e.To] - g.Y[e.From];
			if ((d.Reversed ? -along : along) <= Eps)
			{
				s.AgainstFlow++;
			}

			for (var i = 0; i + 1 < p.Count; i++)
			{
				var segment = new Segment(p[i], p[i + 1], r, route.Owner, route.Edge);
				if (!segment.Horizontal && !segment.Vertical)
				{
					s.SlantedSegments++;
				}

				s.Length += Math.Abs(p[i].X - p[i + 1].X) + Math.Abs(p[i].Y - p[i + 1].Y);
				segments.Add(segment);
				for (var v = 0; v < n; v++)
				{
					if (v != e.From && v != e.To && Hits(segment, g.X[v], g.Y[v], d.Nodes[v].Width, d.Nodes[v].Height))
					{
						s.TracesThroughNodes++;
					}
				}
			}
		}

		for (var i = 0; i < segments.Count; i++)
		{
			for (var j = i + 1; j < segments.Count; j++)
			{
				var a = segments[i];
				var b = segments[j];
				if (a.Route == b.Route)
				{
					continue;
				}

				var overlap = Overlap(a, b);
				if (overlap > Eps)
				{
					if (a.Owner != b.Owner)
					{
						s.TracesOnOneLine++;
						if (Environment.GetEnvironmentVariable("LAYOUT_DEBUG") == "1")
						{
							Console.WriteLine($"    one line: {d.Nodes[d.Edges[a.Edge].From].Id}->{d.Nodes[d.Edges[a.Edge].To].Id} ({a.A.X:0},{a.A.Y:0})-({a.B.X:0},{a.B.Y:0}) with {d.Nodes[d.Edges[b.Edge].From].Id}->{d.Nodes[d.Edges[b.Edge].To].Id} ({b.A.X:0},{b.A.Y:0})-({b.B.X:0},{b.B.Y:0})");
						}
					}
				}
				else if (Crosses(a, b))
				{
					s.Crossings++;
				}
			}
		}

		s.Ink = Ink(segments);

		foreach (var label in g.Labels)
		{
			for (var v = 0; v < n; v++)
			{
				if (Math.Abs(label.X - g.X[v]) < (label.Width + d.Nodes[v].Width) / 2 - Eps && Math.Abs(label.Y - g.Y[v]) < (label.Height + d.Nodes[v].Height) / 2 - Eps)
				{
					s.LabelHits++;
				}
			}

			foreach (var other in g.Labels)
			{
				if (other.Edge > label.Edge && Math.Abs(label.X - other.X) < (label.Width + other.Width) / 2 - Eps && Math.Abs(label.Y - other.Y) < (label.Height + other.Height) / 2 - Eps)
				{
					s.LabelHits++;
				}
			}

			foreach (var segment in segments)
			{
				if (segment.Edge != label.Edge && Hits(segment, label.X, label.Y, label.Width, label.Height))
				{
					s.LabelHits++;
				}
			}
		}

		for (var v = 0; f is not null && v < n; v++)
		{
			var kids = f.Children[v];
			if (kids.Count < 2)
			{
				continue;
			}

			s.Parents++;
			var min = double.PositiveInfinity;
			var max = double.NegativeInfinity;
			foreach (var k in kids)
			{
				var at = d.Horizontal ? g.Y[k] : g.X[k];
				min = Math.Min(min, at);
				max = Math.Max(max, at);
			}

			if (Math.Abs((d.Horizontal ? g.Y[v] : g.X[v]) - (min + max) / 2) < 1)
			{
				s.CentredParents++;
			}

			for (var i = 0; i < kids.Count; i++)
			{
				for (var j = i + 1; j < kids.Count; j++)
				{
					var a = d.Nodes[kids[i]].Declared;
					var b = d.Nodes[kids[j]].Declared;
					if (a < 0 || b < 0 || a == b)
					{
						continue;
					}

					s.SiblingPairs++;
					var first = a < b ? kids[i] : kids[j];
					var second = a < b ? kids[j] : kids[i];
					if ((d.Horizontal ? g.Y[first] < g.Y[second] : g.X[first] < g.X[second]))
					{
						s.SiblingPairsInDeclaredOrder++;
					}
				}
			}
		}

		return s;
	}

	/// <summary>The length of line drawn: the union of the segments on each horizontal and each vertical line.</summary>
	private static double Ink(List<Segment> segments)
	{
		var lines = new Dictionary<(bool Horizontal, long At), List<(double From, double To)>>();
		foreach (var s in segments)
		{
			var key = s.Horizontal ? (true, (long)Math.Round(s.A.Y * 100)) : (false, (long)Math.Round(s.A.X * 100));
			if (!lines.TryGetValue(key, out var list))
			{
				lines[key] = list = [];
			}

			list.Add(s.Horizontal ? (s.MinX, s.MaxX) : (s.MinY, s.MaxY));
		}

		var total = 0.0;
		foreach (var list in lines.Values)
		{
			list.Sort();
			var from = list[0].From;
			var to = list[0].To;
			for (var i = 1; i < list.Count; i++)
			{
				if (list[i].From > to)
				{
					total += to - from;
					(from, to) = list[i];
				}
				else
				{
					to = Math.Max(to, list[i].To);
				}
			}

			total += to - from;
		}

		return total;
	}

	private static bool OnBorder(Point p, double x, double y, Node node)
	{
		var dx = Math.Abs(p.X - x);
		var dy = Math.Abs(p.Y - y);
		var inside = dx <= node.Width / 2 + Eps && dy <= node.Height / 2 + Eps;
		return inside && (Math.Abs(dx - node.Width / 2) < Eps || Math.Abs(dy - node.Height / 2) < Eps);
	}

	/// <summary>Whether the segment passes through the inside of the box.</summary>
	private static bool Hits(Segment s, double x, double y, double width, double height) =>
		s.MaxX > x - width / 2 + Eps && s.MinX < x + width / 2 - Eps && s.MaxY > y - height / 2 + Eps && s.MinY < y + height / 2 - Eps;

	/// <summary>The length two segments share when they lie on one line.</summary>
	private static double Overlap(Segment a, Segment b)
	{
		if (a.Horizontal && b.Horizontal && Math.Abs(a.A.Y - b.A.Y) < Eps)
		{
			return Math.Min(a.MaxX, b.MaxX) - Math.Max(a.MinX, b.MinX);
		}

		if (a.Vertical && b.Vertical && Math.Abs(a.A.X - b.A.X) < Eps)
		{
			return Math.Min(a.MaxY, b.MaxY) - Math.Max(a.MinY, b.MinY);
		}

		return 0;
	}

	/// <summary>Whether two segments cross at a point inside both.</summary>
	private static bool Crosses(Segment a, Segment b)
	{
		if (a.Horizontal && b.Vertical)
		{
			return b.A.X > a.MinX + Eps && b.A.X < a.MaxX - Eps && a.A.Y > b.MinY + Eps && a.A.Y < b.MaxY - Eps;
		}

		if (a.Vertical && b.Horizontal)
		{
			return Crosses(b, a);
		}

		return false;
	}
}
