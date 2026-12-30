namespace SplashTheMusical.Layout.Swimlane;

/// <summary>
/// The direction transforms of mermaid's <c>direction/lrTransform.ts</c>. The layout runs top to bottom. LR and RL
/// turn the ranks onto the x axis, stretched by <see cref="FlowAxisStretch"/>, and size the lanes as rows across the
/// whole width with a title band on the left. RL then mirrors x, and BT mirrors y. mermaid 12.3.0's diagrams anchor no
/// node, so the anchor footprints are left out.
/// </summary>
internal static class SwimlaneDirections
{
	private const double LaneTitleBand = 36;

	/// <summary>
	/// <c>flowAxisStretch</c>: the average width over the average height of the nodes that are neither groups nor edge
	/// labels, and at least 1.
	/// </summary>
	public static double FlowAxisStretch(List<SwimlaneNode> nodes)
	{
		var count = 0;
		var totalWidth = 0.0;
		var totalHeight = 0.0;
		foreach (var n in nodes)
		{
			if (!n.IsGroup && !n.IsEdgeLabel)
			{
				count++;
				totalWidth += n.Width ?? 0;
				totalHeight += n.Height ?? 0;
			}
		}

		if (count == 0)
		{
			return 1;
		}

		var averageWidth = totalWidth / count;
		var averageHeight = totalHeight / count;
		return averageHeight > 0 ? Math.Max(1, averageWidth / averageHeight) : 1;
	}

	/// <summary><c>applyBtDirectionTransform</c>.</summary>
	public static bool ApplyBottomToTop(SwimlaneGraph layout) =>
		!HasContent(layout.Nodes) || MirrorAxis(layout, horizontal: false);

	public static bool HasContent(List<SwimlaneNode> nodes)
	{
		foreach (var n in nodes)
		{
			if (!n.IsGroup)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary><c>mirrorAxis</c>: every node and edge point reflected across the middle of the nodes' centres.</summary>
	public static bool MirrorAxis(SwimlaneGraph layout, bool horizontal)
	{
		var min = double.PositiveInfinity;
		var max = double.NegativeInfinity;
		foreach (var node in layout.Nodes)
		{
			if (node.IsGroup)
			{
				continue;
			}

			if ((horizontal ? node.X : node.Y) is { } value)
			{
				min = JsMin(min, value);
				max = JsMax(max, value);
			}
		}

		if (!double.IsFinite(min) || !double.IsFinite(max))
		{
			return false;
		}

		double Mirror(double value) => min + max - value;
		foreach (var node in layout.Nodes)
		{
			if (horizontal)
			{
				if (node.X is { } nx)
				{
					node.X = Mirror(nx);
				}
			}
			else if (node.Y is { } ny)
			{
				node.Y = Mirror(ny);
			}

			if (node.TitleRect is { } rect)
			{
				if (horizontal)
				{
					var mirrored = rect with { Left = Mirror(rect.Right), Right = Mirror(rect.Left) };
					node.TitleRect = mirrored;
				}
				else
				{
					var mirrored = rect with { Top = Mirror(rect.Bottom), Bottom = Mirror(rect.Top) };
					node.TitleRect = mirrored;
				}
			}
		}

		foreach (var edge in layout.Edges)
		{
			if (edge.Points is { } points)
			{
				foreach (var point in points)
				{
					if (horizontal)
					{
						point.X = Mirror(point.X);
					}
					else
					{
						point.Y = Mirror(point.Y);
					}
				}
			}
		}

		return true;
	}

	private readonly struct Bounds(double minX, double maxX, double minY, double maxY)
	{
		public double MinX { get; } = minX;

		public double MaxX { get; } = maxX;

		public double MinY { get; } = minY;

		public double MaxY { get; } = maxY;
	}

	private static Bounds? BoundsOf(List<SwimlaneNode> children)
	{
		var minX = double.PositiveInfinity;
		var maxX = double.NegativeInfinity;
		var minY = double.PositiveInfinity;
		var maxY = double.NegativeInfinity;
		foreach (var child in children)
		{
			if (child.X is not { } cx || child.Y is not { } cy)
			{
				continue;
			}

			var w = child.Width ?? 0;
			var h = child.Height ?? 0;
			minX = JsMin(minX, cx - (w / 2));
			maxX = JsMax(maxX, cx + (w / 2));
			minY = JsMin(minY, cy - (h / 2));
			maxY = JsMax(maxY, cy + (h / 2));
		}

		return double.IsPositiveInfinity(minX) || double.IsPositiveInfinity(minY) ? null : new Bounds(minX, maxX, minY, maxY);
	}

	private static int GroupDepth(SwimlaneNode group, Dictionary<string, SwimlaneNode> byId)
	{
		var seen = new HashSet<string>(StringComparer.Ordinal) { group.Id };
		var depth = 0;
		var parentId = group.ParentId;
		while (!string.IsNullOrEmpty(parentId) && !seen.Contains(parentId))
		{
			if (byId.GetValueOrDefault(parentId) is not { IsGroup: true } parent)
			{
				break;
			}

			seen.Add(parentId);
			depth++;
			parentId = parent.ParentId;
		}

		return depth;
	}

	/// <summary>
	/// <c>applyLrDirectionTransform</c>: false when no node outside the groups has a position, which ends mermaid's
	/// post-processing.
	/// </summary>
	public static bool ApplyLeftToRight(SwimlaneGraph layout, string direction)
	{
		var nodes = layout.Nodes;
		var contentNodes = new List<SwimlaneNode>();
		foreach (var n in nodes)
		{
			if (!n.IsGroup)
			{
				contentNodes.Add(n);
			}
		}

		var minX = double.PositiveInfinity;
		var minY = double.PositiveInfinity;
		foreach (var n in contentNodes)
		{
			var x0 = n.X ?? 0;
			var y0 = n.Y ?? 0;
			if (x0 < minX)
			{
				minX = x0;
			}

			if (y0 < minY)
			{
				minY = y0;
			}
		}

		if (!double.IsFinite(minX) || !double.IsFinite(minY))
		{
			return false;
		}

		var stretch = FlowAxisStretch(contentNodes);
		foreach (var n in contentNodes)
		{
			var x0 = n.X ?? 0;
			var y0 = n.Y ?? 0;
			n.X = ((y0 - minY) * stretch) + LaneTitleBand;
			n.Y = x0 - minX;
		}

		foreach (var edge in layout.Edges)
		{
			if (edge.Points is { } points)
			{
				foreach (var point in points)
				{
					var x0 = point.X;
					var y0 = point.Y;
					point.X = ((y0 - minY) * stretch) + LaneTitleBand;
					point.Y = x0 - minX;
				}
			}
		}

		var byId = new Dictionary<string, SwimlaneNode>(StringComparer.Ordinal);
		foreach (var node in nodes)
		{
			byId[node.Id] = node;
		}

		var nested = new List<SwimlaneNode>();
		var depths = new Dictionary<SwimlaneNode, int>();
		foreach (var n in nodes)
		{
			if (n.IsGroup && !string.IsNullOrEmpty(n.ParentId))
			{
				nested.Add(n);
				depths.Add(n, GroupDepth(n, byId));
			}
		}

		Dagre.JsSort.Sort(nested, (a, b) => depths[b] - depths[a]);
		foreach (var group in nested)
		{
			var children = new List<SwimlaneNode>();
			foreach (var n in nodes)
			{
				if (n.ParentId == group.Id)
				{
					children.Add(n);
				}
			}

			if (BoundsOf(children) is { } bounds)
			{
				var pad = group.Padding ?? 20;
				group.X = (bounds.MinX + bounds.MaxX) / 2;
				group.Y = (bounds.MinY + bounds.MaxY) / 2;
				group.Width = Math.Max(0, bounds.MaxX - bounds.MinX) + pad;
				group.Height = Math.Max(0, bounds.MaxY - bounds.MinY) + pad;
			}
		}

		var lanes = new SwimlaneLanes(nodes);
		var laneNodes = new List<SwimlaneNode>();
		foreach (var n in nodes)
		{
			if (lanes.IsLane(n.Id))
			{
				laneNodes.Add(n);
			}
		}

		if (laneNodes.Count == 0)
		{
			if (direction == "RL")
			{
				MirrorAxis(layout, horizontal: true);
			}

			return true;
		}

		var childrenByLane = new Dictionary<string, List<SwimlaneNode>>(StringComparer.Ordinal);
		foreach (var n in nodes)
		{
			if (lanes.IsLane(n.Id) || lanes.LaneIdOf(n.Id) is not { } laneId)
			{
				continue;
			}

			if (!childrenByLane.TryGetValue(laneId, out var bucket))
			{
				bucket = [];
				childrenByLane[laneId] = bucket;
			}

			bucket.Add(n);
		}

		var maxPad = 0.0;
		foreach (var lane in laneNodes)
		{
			if ((lane.Padding ?? 0) > maxPad)
			{
				maxPad = lane.Padding ?? 0;
			}
		}

		var laneBounds = new List<(SwimlaneNode Lane, double ContentTop, double ContentBottom, double CenterY)>();
		var globalMinX = double.PositiveInfinity;
		var globalMaxX = double.NegativeInfinity;
		foreach (var lane in laneNodes)
		{
			if (BoundsOf(childrenByLane.GetValueOrDefault(lane.Id) ?? []) is not { } bounds)
			{
				continue;
			}

			globalMinX = JsMin(globalMinX, bounds.MinX);
			globalMaxX = JsMax(globalMaxX, bounds.MaxX);
			laneBounds.Add((lane, bounds.MinY, bounds.MaxY, (bounds.MinY + bounds.MaxY) / 2));
		}

		if (double.IsPositiveInfinity(globalMinX) || double.IsNegativeInfinity(globalMaxX))
		{
			return true;
		}

		var horizontalMargin = Math.Max(maxPad, 10);
		var bodyWidth = Math.Max(0, globalMaxX - globalMinX) + (2 * horizontalMargin);
		var laneWidth = LaneTitleBand + bodyWidth;
		var bodyLeft = ((globalMinX + globalMaxX) / 2) - (bodyWidth / 2);
		var laneLeft = bodyLeft - LaneTitleBand;
		var centerX = laneLeft + (laneWidth / 2);
		var verticalMargin = Math.Max(maxPad, LaneTitleBand);

		Dagre.JsSort.Sort(laneBounds, (a, b) => a.CenterY - b.CenterY);
		for (var i = 0; i < laneBounds.Count; i++)
		{
			var current = laneBounds[i];
			var laneTop = i == 0 ? current.ContentTop - verticalMargin : (laneBounds[i - 1].ContentBottom + current.ContentTop) / 2;
			var laneBottom = i == laneBounds.Count - 1
				? current.ContentBottom + verticalMargin
				: (current.ContentBottom + laneBounds[i + 1].ContentTop) / 2;
			current.Lane.X = centerX;
			current.Lane.Y = (laneTop + laneBottom) / 2;
			current.Lane.Width = laneWidth;
			current.Lane.Height = Math.Max(0, laneBottom - laneTop);
			current.Lane.ContentTop = current.ContentTop;
			current.Lane.TitleRect = new SwimlaneRect(laneLeft, laneLeft + LaneTitleBand, laneTop, laneBottom);
		}

		if (direction == "RL")
		{
			MirrorAxis(layout, horizontal: true);
		}

		return true;
	}

	public static double JsMin(double a, double b) => double.IsNaN(a) || double.IsNaN(b) ? double.NaN : Math.Min(a, b);

	public static double JsMax(double a, double b) => double.IsNaN(a) || double.IsNaN(b) ? double.NaN : Math.Max(a, b);
}
