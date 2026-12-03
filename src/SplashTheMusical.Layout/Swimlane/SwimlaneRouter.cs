namespace SplashTheMusical.Layout.Swimlane;

/// <summary>
/// The edge routes of mermaid's swimlane layout, in a reduced form of <c>orthogonalRouter/router.ts</c> and of the
/// label anchoring of <c>direction/labelAnchoring.ts</c>. Each edge leaves and enters its nodes at the centre of the face
/// <c>chooseOrthogonalSide</c> picks, and runs between them straight, with one bend or with a bend at the middle of
/// the gap, after the sibling side splitting and port spreading of the router's step 6. Its obstacle detours, track
/// assignment and crossing reduction, the diamond and hexagon face rules of steps 6.2b and 6.2c, and the cleanup
/// passes of <c>postProcessSwimlaneLayout</c>, are not ported.
/// </summary>
internal static class SwimlaneRouter
{
	private const double Epsilon = 1e-6;
	private const double VerticalBias = 3.0;
	private const double AnchorEpsilon = 1e-3;

	private enum Side
	{
		Top,
		Bottom,
		Left,
		Right,
	}

	/// <summary>
	/// Routes every edge but the layout-only ones and the self loops, top to bottom, and sets its points. A labelled
	/// edge is routed as one edge from its start to its end, as mermaid's router leaves the label out.
	/// </summary>
	public static void Route(SwimlaneGraph layout)
	{
		var byId = new Dictionary<string, SwimlaneNode>(StringComparer.Ordinal);
		foreach (var node in layout.Nodes)
		{
			byId[node.Id] = node;
		}

		// Step 6.1: the face each end of each edge looks at.
		var infos = new List<EdgeSides>();
		foreach (var edge in layout.Edges)
		{
			edge.Points = null;
			if (edge.IsLayoutOnly || edge.Start is not { } start || edge.End is not { } end || start == end
				|| !byId.TryGetValue(start, out var source) || !byId.TryGetValue(end, out var target))
			{
				continue;
			}

			var dx = (target.X ?? 0) - (source.X ?? 0);
			var dy = (target.Y ?? 0) - (source.Y ?? 0);
			infos.Add(new EdgeSides
			{
				Edge = edge,
				Source = source,
				Target = target,
				SourceSide = ChooseSide(source, Center(target), Side.Bottom),
				TargetSide = ChooseSide(target, Center(source), Side.Bottom),
				AbsDx = Math.Abs(dx),
				AbsDy = Math.Abs(dy),
				DxSign = Math.Sign(dx),
				DySign = Math.Sign(dy),
			});
		}

		SplitSiblings(infos);
		var offsets = PortOffsets(infos);
		foreach (var info in infos)
		{
			var from = Port(info.Source, info.SourceSide);
			var to = Port(info.Target, info.TargetSide);
			if (offsets.TryGetValue((info, true), out var sourceOffset))
			{
				from = Offset(from, info.SourceSide, sourceOffset);
			}

			if (offsets.TryGetValue((info, false), out var targetOffset))
			{
				to = Offset(to, info.TargetSide, targetOffset);
			}

			info.Edge.Points = Connect(from, info.SourceSide, to, info.TargetSide);
		}
	}

	private sealed class EdgeSides
	{
		public required SwimlaneEdge Edge { get; init; }

		public required SwimlaneNode Source { get; init; }

		public required SwimlaneNode Target { get; init; }

		public Side SourceSide { get; set; }

		public Side TargetSide { get; init; }

		public double AbsDx { get; init; }

		public double AbsDy { get; init; }

		public int DxSign { get; init; }

		public int DySign { get; init; }
	}

	/// <summary>
	/// Step 6.2, sibling side splitting: of the edges that leave a node by one face, each but the one that prefers the
	/// face most moves to its secondary face when that face carries fewer edges.
	/// </summary>
	private static void SplitSiblings(List<EdgeSides> infos)
	{
		var load = new Dictionary<(string, Side), int>();
		int Load(string id, Side side) => load.GetValueOrDefault((id, side));
		foreach (var info in infos)
		{
			load[(info.Source.Id, info.SourceSide)] = Load(info.Source.Id, info.SourceSide) + 1;
			load[(info.Target.Id, info.TargetSide)] = Load(info.Target.Id, info.TargetSide) + 1;
		}

		var groups = new List<List<(EdgeSides Info, int Index)>>();
		var groupByKey = new Dictionary<(string, Side), List<(EdgeSides, int)>>();
		for (var i = 0; i < infos.Count; i++)
		{
			var key = (infos[i].Source.Id, infos[i].SourceSide);
			if (!groupByKey.TryGetValue(key, out var group))
			{
				groupByKey[key] = group = [];
				groups.Add(group);
			}

			group.Add((infos[i], i));
		}

		foreach (var group in groups)
		{
			if (group.Count < 2)
			{
				continue;
			}

			var sorted = group.OrderByDescending(g => Strength(g.Info)).ThenBy(g => g.Index).ToList();
			for (var g = 1; g < sorted.Count; g++)
			{
				var info = sorted[g].Info;
				var id = info.Source.Id;
				var primaryLoad = Load(id, info.SourceSide);
				var secondary = Secondaries(info).Aggregate((best, side) => Load(id, side) < Load(id, best) ? side : best);
				var secondaryLoad = Load(id, secondary);
				if (secondaryLoad >= primaryLoad)
				{
					continue;
				}

				load[(id, info.SourceSide)] = primaryLoad - 1;
				load[(id, secondary)] = secondaryLoad + 1;
				info.SourceSide = secondary;
			}
		}

		static double Strength(EdgeSides info) => IsVertical(info.SourceSide)
			? (info.AbsDx == 0 ? double.PositiveInfinity : info.AbsDy / info.AbsDx)
			: (info.AbsDy == 0 ? double.PositiveInfinity : info.AbsDx / info.AbsDy);

		static Side[] Secondaries(EdgeSides info) => IsVertical(info.SourceSide)
			? (info.DxSign == 0 ? [Side.Right, Side.Left] : [info.DxSign > 0 ? Side.Right : Side.Left])
			: (info.DySign == 0 ? [Side.Bottom, Side.Top] : [info.DySign > 0 ? Side.Bottom : Side.Top]);
	}

	/// <summary>
	/// Step 6.3: the edges that leave or enter one face of a node spread along it in the order of their other ends,
	/// from 8 to 20 apart, within 0.3 of a diamond's face.
	/// </summary>
	private static Dictionary<(EdgeSides, bool), double> PortOffsets(List<EdgeSides> infos)
	{
		var groups = new List<(SwimlaneNode Node, Side Side, bool Source, List<(EdgeSides Info, double Opposite)> Members)>();
		var byKey = new Dictionary<(string, Side, bool), int>();
		void Add(SwimlaneNode node, Side side, bool source, EdgeSides info, double opposite)
		{
			if (!byKey.TryGetValue((node.Id, side, source), out var index))
			{
				byKey[(node.Id, side, source)] = index = groups.Count;
				groups.Add((node, side, source, []));
			}

			groups[index].Members.Add((info, opposite));
		}

		foreach (var info in infos)
		{
			Add(info.Source, info.SourceSide, true, info, IsVertical(info.SourceSide) ? info.Target.X ?? 0 : info.Target.Y ?? 0);
			Add(info.Target, info.TargetSide, false, info, IsVertical(info.TargetSide) ? info.Source.X ?? 0 : info.Source.Y ?? 0);
		}

		var offsets = new Dictionary<(EdgeSides, bool), double>();
		foreach (var (node, side, source, members) in groups)
		{
			if (members.Count < 2)
			{
				continue;
			}

			var sorted = members.OrderBy(m => m.Opposite).ToList();
			var sideLength = IsVertical(side) ? Size(node.Width) : Size(node.Height);
			var effective = node.Shape is "question" or "diamond" ? sideLength * 0.3 : sideLength;
			var spacing = Math.Min(20, Math.Min(effective / (sorted.Count - 1), Math.Max(8, effective / (sorted.Count + 1))));
			var start = -(spacing * (sorted.Count - 1)) / 2;
			for (var j = 0; j < sorted.Count; j++)
			{
				offsets[(sorted[j].Info, source)] = start + (j * spacing);
			}
		}

		return offsets;
	}

	private static double Size(double? value) => value is { } v && double.IsFinite(v) && v > 0 ? v : 10;

	private static SwimlanePoint Offset(SwimlanePoint port, Side side, double offset) =>
		IsVertical(side) ? new(port.X + offset, port.Y) : new(port.X, port.Y + offset);

	/// <summary>Moves the ends of every route onto the faces of its nodes, as <see cref="Snap"/> says.</summary>
	public static void SnapEnds(SwimlaneGraph layout)
	{
		var byId = new Dictionary<string, SwimlaneNode>(StringComparer.Ordinal);
		foreach (var node in layout.Nodes)
		{
			byId[node.Id] = node;
		}

		foreach (var edge in layout.Edges)
		{
			if (edge.IsLayoutOnly || edge.Points is not { Count: >= 2 } points)
			{
				continue;
			}

			if (edge.Start is { } start && byId.TryGetValue(start, out var source))
			{
				points[0] = Snap(points[0], points[1], source);
			}

			if (edge.End is { } end && byId.TryGetValue(end, out var target))
			{
				points[^1] = Snap(points[^1], points[^2], target);
			}
		}
	}

	/// <summary>
	/// The end of an axis-aligned last segment moved onto the face of its node that the segment leaves from, as
	/// <c>clipEdgeEndpointsToNodeBoundaries</c> does, after the direction transform has moved the nodes and points apart.
	/// </summary>
	private static SwimlanePoint Snap(SwimlanePoint end, SwimlanePoint inner, SwimlaneNode node)
	{
		var x = node.X ?? 0;
		var y = node.Y ?? 0;
		var halfWidth = Size(node.Width) / 2;
		var halfHeight = Size(node.Height) / 2;
		if (Math.Abs(end.X - inner.X) < AnchorEpsilon && Math.Abs(inner.X - x) <= halfWidth && Math.Abs(inner.Y - y) > halfHeight)
		{
			return new(inner.X, inner.Y > y ? y + halfHeight : y - halfHeight);
		}

		if (Math.Abs(end.Y - inner.Y) < AnchorEpsilon && Math.Abs(inner.Y - y) <= halfHeight && Math.Abs(inner.X - x) > halfWidth)
		{
			return new(inner.X > x ? x + halfWidth : x - halfWidth, inner.Y);
		}

		return end;
	}

	/// <summary>
	/// <c>anchorLabelsToPolyline</c> without its lane and overlap checks: each label node of a routed edge moves to the
	/// middle of the segment that best holds it, among the middle segments of a route of three or more.
	/// </summary>
	public static void AnchorLabels(SwimlaneGraph layout)
	{
		var byId = new Dictionary<string, SwimlaneNode>(StringComparer.Ordinal);
		foreach (var node in layout.Nodes)
		{
			byId[node.Id] = node;
		}

		foreach (var edge in layout.Edges)
		{
			if (edge.IsLayoutOnly || edge.LabelNodeId is not { } labelId || !byId.TryGetValue(labelId, out var label)
				|| edge.Points is not { Count: >= 2 } points)
			{
				continue;
			}

			var width = label.Width ?? 0;
			var height = label.Height ?? 0;
			if (width <= 0 || height <= 0)
			{
				continue;
			}

			var segments = new List<(int Index, double Length, bool Horizontal, double X, double Y)>();
			for (var i = 0; i < points.Count - 1; i++)
			{
				var a = points[i];
				var b = points[i + 1];
				var dx = Math.Abs(a.X - b.X);
				var dy = Math.Abs(a.Y - b.Y);
				if ((dx < AnchorEpsilon && dy < AnchorEpsilon) || (dx >= AnchorEpsilon && dy >= AnchorEpsilon))
				{
					continue;
				}

				segments.Add((i, dx + dy, dx >= AnchorEpsilon, (a.X + b.X) / 2, (a.Y + b.Y) / 2));
			}

			if (segments.Count == 0)
			{
				continue;
			}

			var middle = segments.Count >= 3 ? segments.Where(s => s.Index > 0 && s.Index < segments.Count - 1).ToList() : segments;
			var pool = middle.Count > 0 ? middle : segments;
			var horizontalLabel = width >= height;
			var best = pool
				.OrderBy(s => s.Horizontal == horizontalLabel ? 0 : 1)
				.ThenBy(s => s.Length >= (s.Horizontal ? width : height) + 2 ? 0 : 1)
				.ThenByDescending(s => s.Length)
				.First();
			label.X = best.X;
			label.Y = best.Y;
		}
	}

	private static SwimlanePoint Center(SwimlaneNode node) => new(node.X ?? 0, node.Y ?? 0);

	/// <summary><c>chooseOrthogonalSide</c>: the face towards the target, favouring the top and bottom three to one.</summary>
	private static Side ChooseSide(SwimlaneNode node, SwimlanePoint target, Side fallback)
	{
		var dx = target.X - (node.X ?? 0);
		var dy = target.Y - (node.Y ?? 0);
		var absDx = Math.Abs(dx);
		var absDy = Math.Abs(dy);
		if (absDx < Epsilon && absDy < Epsilon)
		{
			return fallback;
		}

		if (absDy > Epsilon && absDy * VerticalBias >= absDx)
		{
			return dy > 0 ? Side.Bottom : Side.Top;
		}

		return absDx > Epsilon ? (dx > 0 ? Side.Right : Side.Left) : fallback;
	}

	/// <summary><c>portForSide</c>: the centre of the face.</summary>
	private static SwimlanePoint Port(SwimlaneNode node, Side side)
	{
		var w = Size(node.Width);
		var h = Size(node.Height);
		var x = node.X ?? 0;
		var y = node.Y ?? 0;
		return side switch
		{
			Side.Top => new(x, y - (h / 2)),
			Side.Bottom => new(x, y + (h / 2)),
			Side.Left => new(x - (w / 2), y),
			_ => new(x + (w / 2), y),
		};
	}

	private static bool IsVertical(Side side) => side is Side.Top or Side.Bottom;

	private static List<SwimlanePoint> Connect(SwimlanePoint from, Side fromSide, SwimlanePoint to, Side toSide)
	{
		if (Math.Abs(from.X - to.X) < Epsilon || Math.Abs(from.Y - to.Y) < Epsilon)
		{
			return [from, to];
		}

		return (IsVertical(fromSide), IsVertical(toSide)) switch
		{
			(true, true) => [from, new(from.X, (from.Y + to.Y) / 2), new(to.X, (from.Y + to.Y) / 2), to],
			(false, false) => [from, new((from.X + to.X) / 2, from.Y), new((from.X + to.X) / 2, to.Y), to],
			(true, false) => [from, new(from.X, to.Y), to],
			_ => [from, new(to.X, from.Y), to],
		};
	}
}
