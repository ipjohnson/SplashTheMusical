using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Diagrams;

/// <summary>
/// Finishes Dread routes after the ports have been put on the measured boxes. Along increases in the direction
/// of flow. Across increases to the right on a vertical graph and down on a horizontal one.
/// </summary>
internal readonly partial struct DreadRefinement(LayoutGraph graph, DreadCheck? check)
{
	internal bool CanSpreadPairs { get; } = EligibleForPairs(graph);

	private readonly LayoutGraph _graph = graph;
	private readonly DreadCheck? _check = check;
	private readonly bool _horizontal = graph.Direction is LayoutDirection.LeftToRight or LayoutDirection.RightToLeft;
	private readonly int _sign = graph.Direction is LayoutDirection.RightToLeft or LayoutDirection.BottomToTop ? -1 : 1;

	private double Along(LayoutPoint p) => _sign * (_horizontal ? p.X : p.Y);
	private double Across(LayoutPoint p) => _horizontal ? p.Y : p.X;
	private LayoutPoint Point(double along, double across) => _horizontal ? new(_sign * along, across) : new(across, _sign * along);
	private double Length(LayoutLabel label) => _horizontal ? label.Width : label.Height;
	private double Depth(LayoutLabel label) => _horizontal ? label.Height : label.Width;
	private static bool Same(double a, double b) => Math.Abs(a - b) < 0.01;
	private static bool Named(LayoutEdge edge) => !edge.Invisible && edge.Labels is
		[{ Placement: LayoutLabelPlacement.Center, Width: > 0, Height: > 0 }];

	public void Apply()
	{
		var edges = _graph.Edges;
		// Bound both the temporary intervals and the pairwise scans. A clearance attempt checks at most
		// three segments per edge, even if the same route runs through several labels.
		if (edges.Count is < 2 or > 256)
		{
			return;
		}

		long items = _graph.Nodes.Count + _graph.Groups.Count;
		var named = false;
		foreach (var edge in edges)
		{
			items += edge.Points.Count + edge.Labels.Count;
			named |= Named(edge);
		}

		if (!named || items * edges.Count > 250_000)
		{
			return;
		}

		Align();
		if (_graph.Groups.Count == 0)
		{
			ClearLabels();
			SpreadPairs();
		}

		_check?.Now();
	}

	private readonly record struct Run(int Edge, double Rank, double Low, double High);

	// Only the straight run carrying the label is eligible. Leave room at both turns and for both markers.
	private bool Interval(LayoutEdge edge, out double low, out double high)
	{
		var label = edge.Labels[0];
		var p = new LayoutPoint(label.X, label.Y);
		var points = edge.Points;
		for (var i = 1; i < points.Count; i++)
		{
			var a = points[i - 1];
			var b = points[i];
			if (Same(Across(a), Across(p)) && Same(Across(b), Across(p)) && Along(a) <= Along(p) && Along(p) <= Along(b))
			{
				low = Along(a) + Length(label) / 2 + (i == 1 ? Math.Max(8, edge.SourceMarker + 4) : 8);
				high = Along(b) - Length(label) / 2 - (i == points.Count - 1 ? Math.Max(15, edge.TargetMarker + 4) : 8);
				return low <= high;
			}
		}

		low = high = 0;
		return false;
	}

	private void Align()
	{
		Span<Run> runs = stackalloc Run[_graph.Edges.Count];
		var count = 0;
		for (var i = 0; i < _graph.Edges.Count; i++)
		{
			var edge = _graph.Edges[i];
			if (Named(edge) && edge.Target >= 0 && edge.Source >= 0 && edge.Source != edge.Target && Interval(edge, out var low, out var high))
			{
				var target = _graph.Nodes[edge.Target];
				runs[count++] = new Run(i, Along(new(target.X, target.Y)), low, high);
			}
		}

		// Gather one target rank at a time. Validate the entire row before moving any label.
		while (count > 1)
		{
			var first = runs[0];
			var low = first.Low;
			var high = first.High;
			var min = double.PositiveInfinity;
			var max = double.NegativeInfinity;
			var end = 0;
			for (var i = 0; i < count; i++)
			{
				_check?.Tick();
				var run = runs[i];
				if (i == 0 || Same(run.Rank, first.Rank))
				{
					var label = _graph.Edges[run.Edge].Labels[0];
					var along = Along(new(label.X, label.Y));
					min = Math.Min(min, along);
					max = Math.Max(max, along);
					low = Math.Max(low, run.Low);
					high = Math.Min(high, run.High);
					runs[i] = runs[end];
					runs[end++] = run;
				}
			}

			var middle = (low + high) / 2;
			if (end > 1 && low <= high && max - min >= 2 && RowClear(runs[..end], middle))
			{
				for (var i = 0; i < end; i++)
				{
					var label = _graph.Edges[runs[i].Edge].Labels[0];
					Move(label, Point(middle, Across(new(label.X, label.Y))));
				}
			}

			runs = runs[end..];
			count -= end;
		}
	}

	private static void Move(LayoutLabel label, LayoutPoint point) => (label.X, label.Y) = (point.X, point.Y);

	private bool RowClear(ReadOnlySpan<Run> row, double middle)
	{
		for (var i = 0; i < row.Length; i++)
		{
			var edge = _graph.Edges[row[i].Edge];
			var label = edge.Labels[0];
			var lane = Across(new(label.X, label.Y));
			var point = Point(middle, lane);
			for (var j = 0; j < i; j++)
			{
				var other = _graph.Edges[row[j].Edge].Labels[0];
				if (Math.Abs(lane - Across(new(other.X, other.Y))) < (Depth(label) + Depth(other)) / 2 + 2)
				{
					return false;
				}
			}

			foreach (var frame in _graph.Groups)
			{
				// A label may move within a frame or outside it, never across its border or into its title.
				var dx = Math.Abs(point.X - frame.X);
				var dy = Math.Abs(point.Y - frame.Y);
				var inside = Math.Abs(label.X - frame.X) < frame.Width / 2 && Math.Abs(label.Y - frame.Y) < frame.Height / 2;
				if (inside ? dx + label.Width / 2 > frame.Width / 2 || dy + label.Height / 2 > frame.Height / 2
					|| point.Y - label.Height / 2 < frame.Y - frame.Height / 2 + frame.LabelHeight
					: dx < (frame.Width + label.Width) / 2 && dy < (frame.Height + label.Height) / 2)
				{
					return false;
				}
			}

			if (!Free(point, point, edge, label.Width, label.Height))
			{
				return false;
			}
		}

		return true;
	}

	// An orthogonal segment and a centred label are both axis-aligned rectangles. Require a clear
	// destination, including the other edges' terminal labels. A label can cover its own line.
	private bool Free(LayoutPoint a, LayoutPoint b, LayoutEdge owner, double width = 0, double height = 0)
	{
		foreach (var node in _graph.Nodes)
		{
			_check?.Tick();
			if (DreadSlides.HitsBox(a.X, a.Y, b.X, b.Y, node.X, node.Y, node.Width + width, node.Height + height, 0))
			{
				return false;
			}
		}

		foreach (var edge in _graph.Edges)
		{
			if (edge == owner)
			{
				continue;
			}

			foreach (var label in edge.Labels)
			{
				if (label.Width > 0 && label.Height > 0 &&
					DreadSlides.HitsBox(a.X, a.Y, b.X, b.Y, label.X, label.Y, label.Width + width, label.Height + height, 2))
				{
					return false;
				}
			}

			for (var i = 1; i < edge.Points.Count; i++)
			{
				_check?.Tick();
				if (Meets(a, b, edge.Points[i - 1], edge.Points[i], width, height))
				{
					return false;
				}
			}
		}

		return true;
	}

	private void ClearLabels()
	{
		foreach (var edge in _graph.Edges)
		{
			if (edge.Invisible || edge.Source == edge.Target || edge.Points.Count < 4 || edge.Labels.Count > 1)
			{
				continue;
			}

			foreach (var other in _graph.Edges)
			{
				if (edge != other && Named(other) && TrySlide(edge, other.Labels[0]))
				{
					break;
				}
			}
		}
	}

	// Return true after the first obstruction, even if the proposed slide is unsafe. Only move an inner
	// run between two turns. Keeping the order of the adjacent runs preserves both bends and endpoints.
	private bool TrySlide(LayoutEdge edge, LayoutLabel label)
	{
		var points = edge.Points;
		var centre = new LayoutPoint(label.X, label.Y);
		for (var i = 2; i < points.Count - 1; i++)
		{
			_check?.Tick();
			var a = points[i - 1];
			var b = points[i];
			var lane = Across(a);
			if (!Same(lane, Across(b)) || !DreadSlides.HitsBox(a.X, a.Y, b.X, b.Y, label.X, label.Y, label.Width, label.Height, 0))
			{
				continue;
			}

			var before = points[i - 2];
			var after = points[i + 1];
			var next = Across(centre) + (lane < Across(centre) ? -1 : 1) * (Depth(label) / 2 + 10);
			var start = Point(Along(a), next);
			var end = Point(Along(b), next);
			if (Same(Along(before), Along(a)) && Same(Along(after), Along(b))
				&& (lane - Across(before)) * (next - Across(before)) > 0 && (lane - Across(after)) * (next - Across(after)) > 0
				&& Math.Abs(next - Across(before)) >= (i == 2 ? edge.SourceMarker + 4 : 4)
				&& Math.Abs(next - Across(after)) >= (i == points.Count - 2 ? edge.TargetMarker + 4 : 4)
				&& SweepClear(edge, i, a, end)
				&& Free(before, start, edge) && Free(start, end, edge) && Free(end, after, edge))
			{
				points[i - 1] = start;
				points[i] = end;
			}

			return true;
		}

		return false;
	}

	// The rectangle swept from the old lane to the new one must leave the route's own label
	// and all non-adjacent parts of the same line untouched.
	private bool SweepClear(LayoutEdge edge, int at, LayoutPoint a, LayoutPoint b)
	{
		foreach (var label in edge.Labels)
		{
			if (label.Width > 0 && label.Height > 0 && DreadSlides.HitsBox(a.X, a.Y, b.X, b.Y, label.X, label.Y, label.Width, label.Height, 2))
			{
				return false;
			}
		}

		for (var i = 1; i < edge.Points.Count; i++)
		{
			_check?.Tick();
			if (Math.Abs(i - at) > 1 && Meets(a, b, edge.Points[i - 1], edge.Points[i], 0, 0))
			{
				return false;
			}
		}

		return true;
	}

	private static bool Meets(LayoutPoint a, LayoutPoint b, LayoutPoint p, LayoutPoint q, double width, double height) =>
		DreadSlides.HitsBox(a.X, a.Y, b.X, b.Y, (p.X + q.X) / 2, (p.Y + q.Y) / 2, Math.Abs(p.X - q.X) + width, Math.Abs(p.Y - q.Y) + height, 2);
}
