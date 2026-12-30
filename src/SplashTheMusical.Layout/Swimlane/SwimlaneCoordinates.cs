namespace SplashTheMusical.Layout.Swimlane;

/// <summary>
/// Phase 4 of mermaid's swimlane layout, <c>assignCoordinates</c> of <c>phase4.coordinates.ts</c>: lanes side by side
/// as columns as wide as their widest row, each layer a row as tall as its tallest node, and each edge label seeded
/// in the gap or row the layout keeps for it. mermaid also moves each long edge's dummies to the middle of its ends,
/// which no output reads, so that step is left out. A lane id is written as JavaScript writes a key, so the nodes
/// outside every lane share the key <c>null</c> with a lane of that name, as they do in mermaid.
/// </summary>
internal static class SwimlaneCoordinates
{
	private const double EdgeLabelClearance = 16;

	private sealed class RowLabel(string labelId, int rank, string? lane, bool before)
	{
		public string LabelId { get; } = labelId;

		public int Rank { get; } = rank;

		public string? Lane { get; } = lane;

		public bool Before { get; } = before;
	}

	private sealed class GapLabel(string labelId, string start, string end, int gap, bool crossesLanes)
	{
		public string LabelId { get; } = labelId;

		public string Start { get; } = start;

		public string End { get; } = end;

		public int Gap { get; } = gap;

		public bool CrossesLanes { get; } = crossesLanes;
	}

	private static string Key(string? lane) => lane ?? "null";

	/// <summary>The key of a column in a map, where JavaScript keeps <c>null</c> apart from every string.</summary>
	private static string ColumnKey(string? lane) => lane is null ? "\0" : "s" + lane;

	public static (Dictionary<string, double> X, Dictionary<string, double> Y) Assign(
		List<List<string>> layers, PhaseGraph gWithDummies, SwimlaneOptions options, List<string>? preferredLaneOrder)
	{
		var layerGap = options.LayerGap;
		var nodeGap = options.NodeGap;
		var laneGap = nodeGap * 2;
		var isHorizontal = options.Direction is "LR" or "RL";
		var x = new Dictionary<string, double>(StringComparer.Ordinal);
		var y = new Dictionary<string, double>(StringComparer.Ordinal);

		var labelById = new Dictionary<string, SwimlaneNode>(StringComparer.Ordinal);
		foreach (var node in gWithDummies.Layout.Nodes)
		{
			if (node.IsEdgeLabel)
			{
				labelById[node.Id] = node;
			}
		}

		SwimlaneNode? GetNode(string id) => labelById.GetValueOrDefault(id) ?? gWithDummies.NodeById.GetValueOrDefault(id);
		double Width(string id)
		{
			var node = GetNode(id);
			return node?.Width ?? 0;
		}

		double Height(string id)
		{
			var node = GetNode(id);
			return node?.Height ?? 0;
		}

		var topLaneOfNode = SwimlaneLanes.Resolver(gWithDummies);
		var labelLane = new Dictionary<string, string?>(StringComparer.Ordinal);
		string? TopLaneOf(string id) => labelLane.TryGetValue(id, out var lane) ? lane : topLaneOfNode(id);

		double SumWidths(List<string> ids)
		{
			var sum = 0.0;
			foreach (var id in ids)
			{
				sum += Width(id);
			}

			return sum;
		}

		List<string> InLane(List<string> layer, string? lane)
		{
			var ids = new List<string>();
			foreach (var id in layer)
			{
				if (TopLaneOf(id) == lane)
				{
					ids.Add(id);
				}
			}

			return ids;
		}
		var laneOrderGlobal = SwimlaneLanes.Order(gWithDummies, preferredLaneOrder);

		var lanesUsedSet = new HashSet<string>(StringComparer.Ordinal);
		var hasNullLane = false;
		foreach (var layer in layers)
		{
			foreach (var id in layer)
			{
				if (topLaneOfNode(id) is { } lane)
				{
					lanesUsedSet.Add(lane);
				}
				else
				{
					hasNullLane = true;
				}
			}
		}

		var lanesUsed = new List<string>();
		foreach (var lane in laneOrderGlobal)
		{
			if (lanesUsedSet.Contains(lane))
			{
				lanesUsed.Add(lane);
			}
		}

		var columns = new List<string?>();
		if (hasNullLane)
		{
			columns.Add(null);
		}

		columns.AddRange(lanesUsed);

		var rankOf = new Dictionary<string, int>(StringComparer.Ordinal);
		for (var li = 0; li < layers.Count; li++)
		{
			foreach (var id in layers[li])
			{
				rankOf[id] = li;
			}
		}

		var rowLabels = new List<RowLabel>();
		var gapLabels = new List<GapLabel>();
		var unrankedLabels = new List<(string LabelId, string Near)>();
		foreach (var edge in gWithDummies.Layout.Edges)
		{
			var labelId = edge.LabelNodeId;
			if (string.IsNullOrEmpty(labelId) || !labelById.ContainsKey(labelId) || edge.Start is null || edge.End is null)
			{
				continue;
			}

			var hasStart = rankOf.TryGetValue(edge.Start, out var rs);
			var hasEnd = rankOf.TryGetValue(edge.End, out var rt);
			if (!hasStart || !hasEnd)
			{
				unrankedLabels.Add((labelId, hasStart ? edge.Start : edge.End));
				continue;
			}

			labelLane[labelId] = topLaneOfNode(edge.End);
			if (rs == rt)
			{
				int Column(string id) => columns.IndexOf(topLaneOfNode(id));
				rowLabels.Add(new RowLabel(labelId, rt, topLaneOfNode(edge.End), edge.Start != edge.End && Column(edge.Start) < Column(edge.End)));
				continue;
			}

			var lo = Math.Min(rs, rt);
			var hi = Math.Max(rs, rt);
			gapLabels.Add(new GapLabel(labelId, edge.Start, edge.End, lo + (int)Math.Floor((hi - lo - 1) / 2.0),
				topLaneOfNode(edge.Start) != topLaneOfNode(edge.End)));
		}

		var layerHeights = new List<double>(layers.Count);
		foreach (var layer in layers)
		{
			var height = 0.0;
			foreach (var v in layer)
			{
				height = Math.Max(height, Height(v));
			}

			layerHeights.Add(height);
		}

		foreach (var label in rowLabels)
		{
			layerHeights[label.Rank] = Math.Max(layerHeights[label.Rank], Height(label.LabelId));
		}

		var extraLayerGaps = new double[layers.Count];
		if (isHorizontal)
		{
			for (var i = 0; i + 1 < layers.Count; i++)
			{
				var thisWidth = 0.0;
				foreach (var v in layers[i])
				{
					thisWidth = Math.Max(thisWidth, Width(v));
				}

				var nextWidth = 0.0;
				foreach (var v in layers[i + 1])
				{
					nextWidth = Math.Max(nextWidth, Width(v));
				}

				var normalSpacing = (layerHeights[i] / 2) + (layerHeights[i + 1] / 2);
				var requiredSpacing = (thisWidth + nextWidth) / 2;
				extraLayerGaps[i] = Math.Max(0, requiredSpacing - normalSpacing - layerGap);
			}
		}

		var flowStretch = isHorizontal ? SwimlaneDirections.FlowAxisStretch(gWithDummies.Layout.Nodes) : 1;
		var labelGapNeed = new double[layers.Count];
		foreach (var label in gapLabels)
		{
			var extent = isHorizontal ? Width(label.LabelId) : Height(label.LabelId);
			var need = (extent + (2 * EdgeLabelClearance)) / flowStretch;
			labelGapNeed[label.Gap] = Math.Max(labelGapNeed[label.Gap], need);
		}

		for (var gap = 0; gap < labelGapNeed.Length; gap++)
		{
			extraLayerGaps[gap] += labelGapNeed[gap];
		}

		var laneWidth = new Dictionary<string, double>(StringComparer.Ordinal);
		foreach (var lane in lanesUsed)
		{
			laneWidth[lane] = 0;
		}

		if (hasNullLane)
		{
			laneWidth["null"] = 0;
		}

		foreach (var layer in layers)
		{
			var perLane = new Dictionary<string, List<string>>(StringComparer.Ordinal);
			var nullIds = new List<string>();
			foreach (var id in layer)
			{
				if (TopLaneOf(id) is { } lane)
				{
					if (!perLane.TryGetValue(lane, out var ids))
					{
						ids = [];
						perLane[lane] = ids;
					}

					ids.Add(id);
				}
				else
				{
					nullIds.Add(id);
				}
			}

			foreach (var (lane, ids) in perLane)
			{
				var total = SumWidths(ids) + (nodeGap * Math.Max(0, ids.Count - 1));
				laneWidth[lane] = Math.Max(laneWidth.GetValueOrDefault(lane), total);
			}

			if (hasNullLane && nullIds.Count > 0)
			{
				var total = SumWidths(nullIds) + (nodeGap * Math.Max(0, nullIds.Count - 1));
				laneWidth["null"] = Math.Max(laneWidth.GetValueOrDefault("null"), total);
			}
		}

		var gapLabelGroups = new List<List<GapLabel>>();
		var gapLabelGroupByKey = new Dictionary<string, List<GapLabel>>(StringComparer.Ordinal);
		foreach (var label in gapLabels)
		{
			var key = $"{label.Gap}:{Key(TopLaneOf(label.LabelId))}";
			if (!gapLabelGroupByKey.TryGetValue(key, out var group))
			{
				group = [];
				gapLabelGroupByKey[key] = group;
				gapLabelGroups.Add(group);
			}

			group.Add(label);
		}

		foreach (var group in gapLabelGroups)
		{
			if (TopLaneOf(group[0].LabelId) is { } lane)
			{
				var span = 0.0;
				for (var i = 0; i < group.Count; i++)
				{
					span += Width(group[i].LabelId) + (i > 0 ? nodeGap : 0);
				}

				laneWidth[lane] = Math.Max(laneWidth.GetValueOrDefault(lane), span);
			}
		}

		string RowKey(int rank, string? lane, bool before) => $"{rank}:{Key(lane)}:{(before ? "before" : "after")}";
		var rowLabelSpans = new Dictionary<string, double>(StringComparer.Ordinal);
		foreach (var label in rowLabels)
		{
			var key = RowKey(label.Rank, label.Lane, label.Before);
			rowLabelSpans[key] = rowLabelSpans.GetValueOrDefault(key) + nodeGap + Width(label.LabelId);
		}

		foreach (var label in rowLabels)
		{
			var nodesWidth = 0.0;
			var i = 0;
			foreach (var id in layers[label.Rank])
			{
				if (TopLaneOf(id) != label.Lane)
				{
					continue;
				}

				nodesWidth += Width(id) + (i > 0 ? nodeGap : 0);
				i++;
			}

			var side = Math.Max(rowLabelSpans.GetValueOrDefault(RowKey(label.Rank, label.Lane, true)), rowLabelSpans.GetValueOrDefault(RowKey(label.Rank, label.Lane, false)));
			var key = Key(label.Lane);
			laneWidth[key] = Math.Max(laneWidth.GetValueOrDefault(key), nodesWidth + (2 * side));
		}

		var centerX = new Dictionary<string, double>(StringComparer.Ordinal);
		{
			var widths = new double[columns.Count];
			var widthSum = 0.0;
			for (var i = 0; i < columns.Count; i++)
			{
				widths[i] = laneWidth.GetValueOrDefault(Key(columns[i]));
				widthSum += widths[i];
			}

			var totalWidth = widthSum + (laneGap * Math.Max(0, columns.Count - 1));
			var cursor = -totalWidth / 2;
			for (var i = 0; i < columns.Count; i++)
			{
				centerX[ColumnKey(columns[i])] = cursor + (widths[i] / 2);
				cursor += widths[i];
				if (i < columns.Count - 1)
				{
					cursor += laneGap;
				}
			}
		}

		var gapCenterY = new double[layers.Count];
		var yOffset = 0.0;
		for (var li = 0; li < layers.Count; li++)
		{
			var layerHeight = layerHeights[li];
			foreach (var lane in columns)
			{
				var inLane = InLane(layers[li], lane);
				if (inLane.Count == 0)
				{
					continue;
				}

				var cx = centerX[ColumnKey(lane)];
				if (inLane.Count == 1)
				{
					x[inLane[0]] = cx;
					y[inLane[0]] = yOffset + (layerHeight / 2);
					continue;
				}

				var widths = new double[inLane.Count];
				var widthSum = 0.0;
				for (var i = 0; i < inLane.Count; i++)
				{
					widths[i] = Width(inLane[i]);
					widthSum += widths[i];
				}

				var total = widthSum + (nodeGap * (inLane.Count - 1));
				var start = cx - (total / 2);
				for (var i = 0; i < inLane.Count; i++)
				{
					x[inLane[i]] = start + (widths[i] / 2);
					y[inLane[i]] = yOffset + (layerHeight / 2);
					start += widths[i] + nodeGap;
				}
			}

			var gapSize = layerGap + extraLayerGaps[li];
			gapCenterY[li] = yOffset + layerHeight + (gapSize / 2);
			yOffset += layerHeight + gapSize;
		}

		double Get(Dictionary<string, double> values, string id) => values.TryGetValue(id, out var value) ? value : double.NaN;

		var rowEdge = new Dictionary<string, double>(StringComparer.Ordinal);
		foreach (var label in rowLabels)
		{
			var key = RowKey(label.Rank, label.Lane, label.Before);
			var inRow = InLane(layers[label.Rank], label.Lane);
			if (!rowEdge.ContainsKey(key))
			{
				var edge = label.Before ? double.PositiveInfinity : double.NegativeInfinity;
				foreach (var id in inRow)
				{
					edge = label.Before ? JsMin(edge, Get(x, id) - (Width(id) / 2)) : JsMax(edge, Get(x, id) + (Width(id) / 2));
				}

				rowEdge[key] = edge;
			}

			var w = Width(label.LabelId);
			var sign = label.Before ? -1 : 1;
			var at = rowEdge[key] + (sign * (nodeGap + (w / 2)));
			x[label.LabelId] = at;
			if (inRow.Count > 0)
			{
				y[label.LabelId] = Get(y, inRow[0]);
			}

			rowEdge[key] = at + (sign * (w / 2));
		}

		foreach (var group in gapLabelGroups)
		{
			var wanted = new double[group.Count];
			var order = new List<int>(group.Count);
			for (var i = 0; i < group.Count; i++)
			{
				var l = group[i];
				wanted[i] = l.CrossesLanes
					? Get(x, l.End)
					: ((x.TryGetValue(l.Start, out var s) ? s : 0) + (x.TryGetValue(l.End, out var e) ? e : 0)) / 2;
				order.Add(i);
			}

			Dagre.JsSort.Sort(order, (a, b) =>
			{
				var difference = wanted[a] - wanted[b];
				return difference != 0 && !double.IsNaN(difference) ? difference : a - b;
			});
			var placed = new double[group.Count];
			var right = double.NegativeInfinity;
			foreach (var i in order)
			{
				var w = Width(group[i].LabelId);
				placed[i] = JsMax(wanted[i], right + nodeGap + (w / 2));
				right = placed[i] + (w / 2);
			}

			var shift = (Sum(wanted) / wanted.Length) - (Sum(placed) / placed.Length);
			for (var i = 0; i < group.Count; i++)
			{
				x[group[i].LabelId] = placed[i] + shift;
				y[group[i].LabelId] = gapCenterY[group[i].Gap];
			}
		}

		foreach (var (labelId, near) in unrankedLabels)
		{
			x[labelId] = x.TryGetValue(near, out var nx) ? nx : 0;
			y[labelId] = y.TryGetValue(near, out var ny) ? ny : 0;
		}

		return (x, y);
	}

	private static double Sum(double[] values)
	{
		var sum = 0.0;
		foreach (var value in values)
		{
			sum += value;
		}

		return sum;
	}

	private static double JsMin(double a, double b) => double.IsNaN(a) || double.IsNaN(b) ? double.NaN : Math.Min(a, b);

	private static double JsMax(double a, double b) => double.IsNaN(a) || double.IsNaN(b) ? double.NaN : Math.Max(a, b);
}
