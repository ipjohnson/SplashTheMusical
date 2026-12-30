namespace SplashTheMusical.Layout.Swimlane;

/// <summary>
/// The last passes of mermaid's <c>postProcessSwimlaneLayout</c>, <c>liftTopLaneTitleBandsAboveRails</c> and
/// <c>shiftLeftLaneTitleBandsLeftOfRails</c> of <c>direction/materializedGeometry.ts</c>, each run twice. A lane's
/// title band is a header, not an obstacle the router avoids, so when a routed edge runs across a band every lane grows
/// by the overlap and a clearance, upward in a top-to-bottom layout and leftward in a left-to-right one.
/// </summary>
internal static class SwimlaneTitleBands
{
	private const double Clearance = 4;
	private const double Epsilon = 1e-3;
	private const double MinShared = 8;

	public static void Apply(SwimlaneGraph layout, string direction)
	{
		LiftTopBands(layout, direction);
		ShiftLeftBands(layout, direction);
		LiftTopBands(layout, direction);
		ShiftLeftBands(layout, direction);
	}

	private readonly struct Segment(SwimlanePoint a, SwimlanePoint b, bool horizontal, bool vertical)
	{
		public SwimlanePoint A { get; } = a;

		public SwimlanePoint B { get; } = b;

		public bool Horizontal { get; } = horizontal;

		public bool Vertical { get; } = vertical;
	}

	private static List<Segment> Segments(SwimlaneEdge edge)
	{
		var segments = new List<Segment>();
		var points = new List<SwimlanePoint>();
		foreach (var point in edge.Points ?? [])
		{
			if (points.Count == 0 || !(Math.Abs(points[^1].X - point.X) < Epsilon && Math.Abs(points[^1].Y - point.Y) < Epsilon))
			{
				points.Add(point);
			}
		}

		for (var i = 0; i < points.Count - 1; i++)
		{
			var a = points[i];
			var b = points[i + 1];
			var horizontal = Math.Abs(a.Y - b.Y) < Epsilon && Math.Abs(a.X - b.X) > Epsilon;
			var vertical = Math.Abs(a.X - b.X) < Epsilon && Math.Abs(a.Y - b.Y) > Epsilon;
			if (horizontal || vertical)
			{
				segments.Add(new Segment(a, b, horizontal, vertical));
			}
		}

		return segments;
	}

	private static double Overlap(double a1, double a2, double b1, double b2) =>
		Math.Max(0, Math.Min(Math.Max(a1, a2), Math.Max(b1, b2)) - Math.Max(Math.Min(a1, a2), Math.Min(b1, b2)));

	private static SwimlaneRect? ValidRect(SwimlaneNode node) =>
		node.TitleRect is { } r && double.IsFinite(r.Left) && double.IsFinite(r.Right) && double.IsFinite(r.Top) && double.IsFinite(r.Bottom)
			&& r.Right > r.Left && r.Bottom > r.Top
			? r
			: null;

	private static List<SwimlaneNode> UniqueNodes(SwimlaneGraph layout)
	{
		var byId = new Dictionary<string, SwimlaneNode>(StringComparer.Ordinal);
		var order = new List<string>();
		foreach (var node in layout.Nodes)
		{
			if (!byId.ContainsKey(node.Id))
			{
				order.Add(node.Id);
			}

			byId[node.Id] = node;
		}

		var nodes = new List<SwimlaneNode>(order.Count);
		foreach (var id in order)
		{
			nodes.Add(byId[id]);
		}

		return nodes;
	}

	private static void LiftTopBands(SwimlaneGraph layout, string direction)
	{
		var upper = direction.ToUpperInvariant();
		if (upper is "LR" or "RL" or "BT")
		{
			return;
		}

		var nodes = UniqueNodes(layout);
		var model = new SwimlaneLanes(nodes);
		var lanes = new List<(SwimlaneNode Node, SwimlaneRect Rect)>();
		foreach (var node in nodes)
		{
			if (!model.IsLane(node.Id) || ValidRect(node) is not { } rect || node.Y is not { } y || node.Height is not { } height
				|| !double.IsFinite(y) || !double.IsFinite(height) || height <= 0)
			{
				continue;
			}

			var titleHeight = rect.Bottom - rect.Top;
			if (titleHeight <= 0 || rect.Right - rect.Left < titleHeight)
			{
				continue;
			}

			lanes.Add((node, rect));
		}

		if (lanes.Count == 0)
		{
			return;
		}

		var topDelta = 0.0;
		foreach (var edge in layout.Edges)
		{
			if (edge.IsLayoutOnly)
			{
				continue;
			}

			foreach (var segment in Segments(edge))
			{
				foreach (var (_, rect) in lanes)
				{
					var y = segment.A.Y;
					if (segment.Horizontal && y >= rect.Top - Epsilon && y <= rect.Bottom + Epsilon
						&& Overlap(segment.A.X, segment.B.X, rect.Left, rect.Right) >= MinShared)
					{
						topDelta = Math.Max(topDelta, rect.Bottom - y + Clearance);
					}
				}
			}
		}

		if (topDelta <= Epsilon)
		{
			return;
		}

		foreach (var (node, rect) in lanes)
		{
			node.Y = node.Y!.Value - topDelta / 2;
			node.Height = node.Height!.Value + topDelta;
			var lifted = rect with { Top = rect.Top - topDelta, Bottom = rect.Bottom - topDelta };
			node.TitleRect = lifted;
		}
	}

	private static void ShiftLeftBands(SwimlaneGraph layout, string direction)
	{
		if (direction.ToUpperInvariant() != "LR")
		{
			return;
		}

		var nodes = UniqueNodes(layout);
		var model = new SwimlaneLanes(nodes);
		var lanes = new List<(SwimlaneNode Node, SwimlaneRect Rect)>();
		foreach (var node in nodes)
		{
			if (!model.IsLane(node.Id) || ValidRect(node) is not { } rect || node.X is not { } x || node.Width is not { } width
				|| !double.IsFinite(x) || !double.IsFinite(width) || width <= 0)
			{
				continue;
			}

			var titleWidth = rect.Right - rect.Left;
			if (titleWidth <= 0 || rect.Bottom - rect.Top < titleWidth)
			{
				continue;
			}

			lanes.Add((node, rect));
		}

		if (lanes.Count == 0)
		{
			return;
		}

		var leftDelta = 0.0;
		foreach (var edge in layout.Edges)
		{
			if (edge.IsLayoutOnly)
			{
				continue;
			}

			foreach (var segment in Segments(edge))
			{
				foreach (var (_, rect) in lanes)
				{
					if (segment.Vertical && segment.A.X >= rect.Left - Epsilon && segment.A.X <= rect.Right + Epsilon
						&& Overlap(segment.A.Y, segment.B.Y, rect.Top, rect.Bottom) >= MinShared)
					{
						leftDelta = Math.Max(leftDelta, rect.Right - segment.A.X + Clearance);
					}
					else if (segment.Horizontal && segment.A.Y >= rect.Top - Epsilon && segment.A.Y <= rect.Bottom + Epsilon
						&& Overlap(segment.A.X, segment.B.X, rect.Left, rect.Right) >= MinShared)
					{
						leftDelta = Math.Max(leftDelta, rect.Right - Math.Min(segment.A.X, segment.B.X) + Clearance);
					}
				}
			}
		}

		if (leftDelta <= Epsilon)
		{
			return;
		}

		foreach (var (node, rect) in lanes)
		{
			node.X = node.X!.Value - leftDelta / 2;
			node.Width = node.Width!.Value + leftDelta;
			var shifted = rect with { Left = rect.Left - leftDelta, Right = rect.Right - leftDelta };
			node.TitleRect = shifted;
		}
	}
}
