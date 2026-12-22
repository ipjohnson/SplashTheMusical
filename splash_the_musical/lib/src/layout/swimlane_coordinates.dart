// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class SwimlaneCoordinates {
	static const double EdgeLabelClearance = 16.0;

	static String key(String? lane) {
		return lane ?? "null";
	}

	static String columnKey(String? lane) {
		return (lane == null) ? "\u0000" : "s${lane!}";
	}

	static (Map<String, double>, Map<String, double>) assign(List<List<String>> layers, PhaseGraph gWithDummies, SwimlaneOptions options, List<String>? preferredLaneOrder) {
		String rowKey(int rank, String? lane, bool before) => "${rank}:${SwimlaneCoordinates.key(lane)}:${before ? "before" : "after"}";
		double get(Map<String, double> values, String id) {
			Float64List value = Float64List(1);
			return (dictionaryTryGetValue<String, double>(values, id, value, 0.0)) ? value[0] : double.nan;
		}
		double layerGap = options.layerGap;
		double nodeGap = options.nodeGap;
		double laneGap = nodeGap * 2.0;
		String t1512_p;
		bool isHorizontal = ((t1512_p = options.direction) == "LR") || (t1512_p == "RL");
		Map<String, double> x = <String, double>{};
		Map<String, double> y = <String, double>{};
		Map<String, SwimlaneNode> labelById = <String, SwimlaneNode>{};
		SwimlaneNode? getNode(String id) => (labelById[id]) ?? (gWithDummies.nodeById[id]);
		double width(String id) {
			SwimlaneNode? node = getNode(id);
			return ((node == null) ? null : node!.width) ?? 0.0;
		}
		double heightFn(String id) {
			SwimlaneNode? node = getNode(id);
			return ((node == null) ? null : node!.height) ?? 0.0;
		}
		double sumWidths(List<String> ids) {
			double sum = 0.0;
			List<String> t1513_l = ids;
			int t1514_n = t1513_l.length;
			for (int t1515_i = 0; t1515_i < t1514_n; t1515_i++) {
				String id = t1513_l[t1515_i];
				{
					sum += width(id);
				}
			}
			return sum;
		}
		List<SwimlaneNode> t1516_l = gWithDummies.layout.nodes;
		int t1517_n = t1516_l.length;
		for (int t1518_i = 0; t1518_i < t1517_n; t1518_i++) {
			SwimlaneNode node = t1516_l[t1518_i];
			{
				if (node.isEdgeLabel) {
					labelById[node.id] = node;
				}
			}
		}
		String? Function(String) topLaneOfNode = SwimlaneLanes.resolver(gWithDummies);
		Map<String, String?> labelLane = <String, String?>{};
		String? topLaneOf(String id) {
			List<String?> lane = List<String?>.filled(1, null);
			return (dictionaryTryGetValue<String, String?>(labelLane, id, lane, null)) ? lane[0] : topLaneOfNode(id);
		}
		List<String> inLaneFn(List<String> layer, String? lane) {
			List<String> ids = <String>[];
			List<String> t1519_l = layer;
			int t1520_n = t1519_l.length;
			for (int t1521_i = 0; t1521_i < t1520_n; t1521_i++) {
				String id = t1519_l[t1521_i];
				{
					if (topLaneOf(id) == lane) {
						ids.add(id);
					}
				}
			}
			return ids;
		}
		List<String> laneOrderGlobal = SwimlaneLanes.order(gWithDummies, preferredLaneOrder);
		Set<String> lanesUsedSet = <String>{};
		bool hasNullLane = false;
		List<List<String>> t1522_l = layers;
		int t1523_n = t1522_l.length;
		for (int t1524_i = 0; t1524_i < t1523_n; t1524_i++) {
			List<String> layer = t1522_l[t1524_i];
			{
				List<String> t1525_l = layer;
				int t1526_n = t1525_l.length;
				for (int t1527_i = 0; t1527_i < t1526_n; t1527_i++) {
					String id = t1525_l[t1527_i];
					{
						String? lane = null;
						if ((lane = topLaneOfNode(id)) != null) {
							lanesUsedSet.add(lane!);
						} else {
							hasNullLane = true;
						}
					}
				}
			}
		}
		List<String> lanesUsed = <String>[];
		List<String> t1529_l = laneOrderGlobal;
		int t1530_n = t1529_l.length;
		for (int t1531_i = 0; t1531_i < t1530_n; t1531_i++) {
			String lane = t1529_l[t1531_i];
			{
				if (lanesUsedSet.contains(lane)) {
					lanesUsed.add(lane);
				}
			}
		}
		List<String?> columns = <String?>[];
		if (hasNullLane) {
			columns.add(null);
		}
		listAddRange(columns, lanesUsed);
		Map<String, int> rankOf = <String, int>{};
		for (int li = 0; li < layers.length; li++) {
			List<String> t1532_l = layers[li];
			int t1533_n = t1532_l.length;
			for (int t1534_i = 0; t1534_i < t1533_n; t1534_i++) {
				String id = t1532_l[t1534_i];
				{
					rankOf[id] = li;
				}
			}
		}
		List<SwimlaneCoordinatesRowLabel> rowLabels = <SwimlaneCoordinatesRowLabel>[];
		List<SwimlaneCoordinatesGapLabel> gapLabels = <SwimlaneCoordinatesGapLabel>[];
		List<(String, String)> unrankedLabels = <(String, String)>[];
		List<SwimlaneEdge> t1535_l = gWithDummies.layout.edges;
		int t1536_n = t1535_l.length;
		for (int t1537_i = 0; t1537_i < t1536_n; t1537_i++) {
			SwimlaneEdge edge = t1535_l[t1537_i];
			{
				String? labelId = edge.labelNodeId;
				if (((((labelId ?? "").isEmpty) || (!labelById.containsKey(labelId!))) || (edge.start == null)) || (edge.end == null)) {
					continue;
				}
				Int32List rs = Int32List(1);
				bool hasStart = dictionaryTryGetValue<String, int>(rankOf, edge.start!, rs, 0);
				Int32List rt = Int32List(1);
				bool hasEnd = dictionaryTryGetValue<String, int>(rankOf, edge.end!, rt, 0);
				if ((!hasStart) || (!hasEnd)) {
					unrankedLabels.add((labelId!, hasStart ? edge.start! : edge.end!));
					continue;
				}
				labelLane[labelId!] = topLaneOfNode(edge.end!);
				if (rs[0] == rt[0]) {
					int column(String id) => columns.indexOf(topLaneOfNode(id));
					rowLabels.add(SwimlaneCoordinatesRowLabel(labelId!, rt[0], topLaneOfNode(edge.end!), (edge.start! != edge.end!) && (column(edge.start!) < column(edge.end!))));
					continue;
				}
				int lo = math.min(rs[0], rt[0]);
				int hi = math.max(rs[0], rt[0]);
				gapLabels.add(SwimlaneCoordinatesGapLabel(labelId!, edge.start!, edge.end!, lo + (((((hi - lo) - 1).toDouble()) / 2.0).floorToDouble().toInt()), topLaneOfNode(edge.start!) != topLaneOfNode(edge.end!)));
			}
		}
		List<double> layerHeights = <double>[];
		List<List<String>> t1538_l = layers;
		int t1539_n = t1538_l.length;
		for (int t1540_i = 0; t1540_i < t1539_n; t1540_i++) {
			List<String> layer = t1538_l[t1540_i];
			{
				double height = 0.0;
				List<String> t1541_l = layer;
				int t1542_n = t1541_l.length;
				for (int t1543_i = 0; t1543_i < t1542_n; t1543_i++) {
					String v = t1541_l[t1543_i];
					{
						height = math.max(height, heightFn(v));
					}
				}
				layerHeights.add(height);
			}
		}
		List<SwimlaneCoordinatesRowLabel> t1544_l = rowLabels;
		int t1545_n = t1544_l.length;
		for (int t1546_i = 0; t1546_i < t1545_n; t1546_i++) {
			SwimlaneCoordinatesRowLabel label = t1544_l[t1546_i];
			{
				layerHeights[label.rank] = math.max(layerHeights[label.rank], heightFn(label.labelId));
			}
		}
		Float64List extraLayerGaps = Float64List(layers.length);
		if (isHorizontal) {
			for (int i = 0; (i + 1) < layers.length; i++) {
				double thisWidth = 0.0;
				List<String> t1547_l = layers[i];
				int t1548_n = t1547_l.length;
				for (int t1549_i = 0; t1549_i < t1548_n; t1549_i++) {
					String v = t1547_l[t1549_i];
					{
						thisWidth = math.max(thisWidth, width(v));
					}
				}
				double nextWidth = 0.0;
				List<String> t1550_l = layers[i + 1];
				int t1551_n = t1550_l.length;
				for (int t1552_i = 0; t1552_i < t1551_n; t1552_i++) {
					String v = t1550_l[t1552_i];
					{
						nextWidth = math.max(nextWidth, width(v));
					}
				}
				double normalSpacing = (layerHeights[i] / 2.0) + (layerHeights[i + 1] / 2.0);
				double requiredSpacing = (thisWidth + nextWidth) / 2.0;
				extraLayerGaps[i] = math.max(0.0, (requiredSpacing - normalSpacing) - layerGap);
			}
		}
		double flowStretch = isHorizontal ? SwimlaneDirections.flowAxisStretch(gWithDummies.layout.nodes) : 1.0;
		Float64List labelGapNeed = Float64List(layers.length);
		List<SwimlaneCoordinatesGapLabel> t1553_l = gapLabels;
		int t1554_n = t1553_l.length;
		for (int t1555_i = 0; t1555_i < t1554_n; t1555_i++) {
			SwimlaneCoordinatesGapLabel label = t1553_l[t1555_i];
			{
				double extent = isHorizontal ? width(label.labelId) : heightFn(label.labelId);
				double need = (extent + 32.0) / flowStretch;
				labelGapNeed[label.gap] = math.max(labelGapNeed[label.gap], need);
			}
		}
		for (int gap = 0; gap < labelGapNeed.length; gap++) {
			extraLayerGaps[gap] += labelGapNeed[gap];
		}
		Map<String, double> laneWidth = <String, double>{};
		List<String> t1556_l = lanesUsed;
		int t1557_n = t1556_l.length;
		for (int t1558_i = 0; t1558_i < t1557_n; t1558_i++) {
			String lane = t1556_l[t1558_i];
			{
				laneWidth[lane] = 0.0;
			}
		}
		if (hasNullLane) {
			laneWidth["null"] = 0.0;
		}
		List<List<String>> t1559_l = layers;
		int t1560_n = t1559_l.length;
		for (int t1561_i = 0; t1561_i < t1560_n; t1561_i++) {
			List<String> layer = t1559_l[t1561_i];
			{
				Map<String, List<String>> perLane = <String, List<String>>{};
				List<String> nullIds = <String>[];
				List<String> t1562_l = layer;
				int t1563_n = t1562_l.length;
				for (int t1564_i = 0; t1564_i < t1563_n; t1564_i++) {
					String id = t1562_l[t1564_i];
					{
						String? lane = null;
						if ((lane = topLaneOf(id)) != null) {
							List<List<String>?> ids = List<List<String>?>.filled(1, null);
							if (!(dictionaryTryGetValue<String, List<String>>(perLane, lane!, ids, null))) {
								ids[0] = <String>[];
								perLane[lane!] = ids[0]!;
							}
							ids[0]!.add(id);
						} else {
							nullIds.add(id);
						}
					}
				}
				for (final MapEntry(key: lane, value: ids) in perLane.entries) {
					{
						double total = sumWidths(ids) + (nodeGap * (math.max(0, ids.length - 1).toDouble()));
						laneWidth[lane] = math.max(dictionaryGetValueOrDefault<String, double>(laneWidth, lane, 0.0), total);
					}
				}
				if (hasNullLane && (nullIds.length > 0)) {
					double total = sumWidths(nullIds) + (nodeGap * (math.max(0, nullIds.length - 1).toDouble()));
					laneWidth["null"] = math.max(dictionaryGetValueOrDefault<String, double>(laneWidth, "null", 0.0), total);
				}
			}
		}
		List<List<SwimlaneCoordinatesGapLabel>> gapLabelGroups = <List<SwimlaneCoordinatesGapLabel>>[];
		Map<String, List<SwimlaneCoordinatesGapLabel>> gapLabelGroupByKey = <String, List<SwimlaneCoordinatesGapLabel>>{};
		List<SwimlaneCoordinatesGapLabel> t1567_l = gapLabels;
		int t1568_n = t1567_l.length;
		for (int t1569_i = 0; t1569_i < t1568_n; t1569_i++) {
			SwimlaneCoordinatesGapLabel label = t1567_l[t1569_i];
			{
				String key = "${label.gap}:${SwimlaneCoordinates.key(topLaneOf(label.labelId))}";
				List<List<SwimlaneCoordinatesGapLabel>?> group = List<List<SwimlaneCoordinatesGapLabel>?>.filled(1, null);
				if (!(dictionaryTryGetValue<String, List<SwimlaneCoordinatesGapLabel>>(gapLabelGroupByKey, key, group, null))) {
					group[0] = <SwimlaneCoordinatesGapLabel>[];
					gapLabelGroupByKey[key] = group[0]!;
					gapLabelGroups.add(group[0]!);
				}
				group[0]!.add(label);
			}
		}
		List<List<SwimlaneCoordinatesGapLabel>> t1570_l = gapLabelGroups;
		int t1571_n = t1570_l.length;
		for (int t1572_i = 0; t1572_i < t1571_n; t1572_i++) {
			List<SwimlaneCoordinatesGapLabel> group = t1570_l[t1572_i];
			{
				String? lane = null;
				if ((lane = topLaneOf(group[0].labelId)) != null) {
					double span = 0.0;
					for (int i = 0; i < group.length; i++) {
						span += width(group[i].labelId) + ((i > 0) ? nodeGap : 0.0);
					}
					laneWidth[lane!] = math.max(dictionaryGetValueOrDefault<String, double>(laneWidth, lane!, 0.0), span);
				}
			}
		}
		Map<String, double> rowLabelSpans = <String, double>{};
		List<SwimlaneCoordinatesRowLabel> t1574_l = rowLabels;
		int t1575_n = t1574_l.length;
		for (int t1576_i = 0; t1576_i < t1575_n; t1576_i++) {
			SwimlaneCoordinatesRowLabel label = t1574_l[t1576_i];
			{
				String key = rowKey(label.rank, label.lane, label.before);
				rowLabelSpans[key] = ((dictionaryGetValueOrDefault<String, double>(rowLabelSpans, key, 0.0)) + nodeGap) + width(label.labelId);
			}
		}
		List<SwimlaneCoordinatesRowLabel> t1577_l = rowLabels;
		int t1578_n = t1577_l.length;
		for (int t1579_i = 0; t1579_i < t1578_n; t1579_i++) {
			SwimlaneCoordinatesRowLabel label = t1577_l[t1579_i];
			{
				double nodesWidth = 0.0;
				int i = 0;
				List<String> t1580_l = layers[label.rank];
				int t1581_n = t1580_l.length;
				for (int t1582_i = 0; t1582_i < t1581_n; t1582_i++) {
					String id = t1580_l[t1582_i];
					{
						if (topLaneOf(id) != label.lane) {
							continue;
						}
						nodesWidth += width(id) + ((i > 0) ? nodeGap : 0.0);
						i++;
					}
				}
				double side = math.max(dictionaryGetValueOrDefault<String, double>(rowLabelSpans, rowKey(label.rank, label.lane, true), 0.0), dictionaryGetValueOrDefault<String, double>(rowLabelSpans, rowKey(label.rank, label.lane, false), 0.0));
				String key = SwimlaneCoordinates.key(label.lane);
				laneWidth[key] = math.max(dictionaryGetValueOrDefault<String, double>(laneWidth, key, 0.0), nodesWidth + (2.0 * side));
			}
		}
		Map<String, double> centerX = <String, double>{};
		{
			Float64List widths = Float64List(columns.length);
			double widthSum = 0.0;
			for (int i = 0; i < columns.length; i++) {
				widths[i] = dictionaryGetValueOrDefault<String, double>(laneWidth, SwimlaneCoordinates.key(columns[i]), 0.0);
				widthSum += widths[i];
			}
			double totalWidth = widthSum + (laneGap * (math.max(0, columns.length - 1).toDouble()));
			double cursor = (-totalWidth) / 2.0;
			for (int i = 0; i < columns.length; i++) {
				centerX[SwimlaneCoordinates.columnKey(columns[i])] = cursor + (widths[i] / 2.0);
				cursor += widths[i];
				if (i < (columns.length - 1)) {
					cursor += laneGap;
				}
			}
		}
		Float64List gapCenterY = Float64List(layers.length);
		double yOffset = 0.0;
		for (int li = 0; li < layers.length; li++) {
			double layerHeight = layerHeights[li];
			List<String?> t1583_l = columns;
			int t1584_n = t1583_l.length;
			for (int t1585_i = 0; t1585_i < t1584_n; t1585_i++) {
				String? lane = t1583_l[t1585_i];
				{
					List<String> inLane = inLaneFn(layers[li], lane);
					if (inLane.length == 0) {
						continue;
					}
					double cx = dictionaryGet<String, double>(centerX, SwimlaneCoordinates.columnKey(lane));
					if (inLane.length == 1) {
						x[inLane[0]] = cx;
						y[inLane[0]] = yOffset + (layerHeight / 2.0);
						continue;
					}
					Float64List widths = Float64List(inLane.length);
					double widthSum = 0.0;
					for (int i = 0; i < inLane.length; i++) {
						widths[i] = width(inLane[i]);
						widthSum += widths[i];
					}
					double total = widthSum + (nodeGap * ((inLane.length - 1).toDouble()));
					double start = cx - (total / 2.0);
					for (int i = 0; i < inLane.length; i++) {
						x[inLane[i]] = start + (widths[i] / 2.0);
						y[inLane[i]] = yOffset + (layerHeight / 2.0);
						start += widths[i] + nodeGap;
					}
				}
			}
			double gapSize = layerGap + extraLayerGaps[li];
			gapCenterY[li] = (yOffset + layerHeight) + (gapSize / 2.0);
			yOffset += layerHeight + gapSize;
		}
		Map<String, double> rowEdge = <String, double>{};
		List<SwimlaneCoordinatesRowLabel> t1586_l = rowLabels;
		int t1587_n = t1586_l.length;
		for (int t1588_i = 0; t1588_i < t1587_n; t1588_i++) {
			SwimlaneCoordinatesRowLabel label = t1586_l[t1588_i];
			{
				String key = rowKey(label.rank, label.lane, label.before);
				List<String> inRow = inLaneFn(layers[label.rank], label.lane);
				if (!rowEdge.containsKey(key)) {
					double edge = label.before ? double.infinity : double.negativeInfinity;
					List<String> t1589_l = inRow;
					int t1590_n = t1589_l.length;
					for (int t1591_i = 0; t1591_i < t1590_n; t1591_i++) {
						String id = t1589_l[t1591_i];
						{
							edge = label.before ? SwimlaneCoordinates.jsMin(edge, get(x, id) - (width(id) / 2.0)) : SwimlaneCoordinates.jsMax(edge, get(x, id) + (width(id) / 2.0));
						}
					}
					rowEdge[key] = edge;
				}
				double w = width(label.labelId);
				int sign = label.before ? (-1) : 1;
				double at = (dictionaryGet<String, double>(rowEdge, key)) + ((sign.toDouble()) * (nodeGap + (w / 2.0)));
				x[label.labelId] = at;
				if (inRow.length > 0) {
					y[label.labelId] = get(y, inRow[0]);
				}
				rowEdge[key] = at + ((sign.toDouble()) * (w / 2.0));
			}
		}
		List<List<SwimlaneCoordinatesGapLabel>> t1592_l = gapLabelGroups;
		int t1593_n = t1592_l.length;
		for (int t1594_i = 0; t1594_i < t1593_n; t1594_i++) {
			List<SwimlaneCoordinatesGapLabel> group = t1592_l[t1594_i];
			{
				Float64List wanted = Float64List(group.length);
				List<int> order = <int>[];
				for (int i = 0; i < group.length; i++) {
					SwimlaneCoordinatesGapLabel l = group[i];
					Float64List s = Float64List(1);
					Float64List e = Float64List(1);
					wanted[i] = l.crossesLanes ? get(x, l.end) : ((((dictionaryTryGetValue<String, double>(x, l.start, s, 0.0)) ? s[0] : 0.0) + ((dictionaryTryGetValue<String, double>(x, l.end, e, 0.0)) ? e[0] : 0.0)) / 2.0);
					order.add(i);
				}
				JsSort.sort<int>(order, (int a, int b) {
					double difference = wanted[a] - wanted[b];
					return ((difference != 0.0) && (!difference.isNaN)) ? difference : ((a - b).toDouble());
				});
				Float64List placed = Float64List(group.length);
				double right = double.negativeInfinity;
				List<int> t1595_l = order;
				int t1596_n = t1595_l.length;
				for (int t1597_i = 0; t1597_i < t1596_n; t1597_i++) {
					int i = t1595_l[t1597_i];
					{
						double w = width(group[i].labelId);
						placed[i] = SwimlaneCoordinates.jsMax(wanted[i], (right + nodeGap) + (w / 2.0));
						right = placed[i] + (w / 2.0);
					}
				}
				double shift = (SwimlaneCoordinates.sum(wanted) / (wanted.length.toDouble())) - (SwimlaneCoordinates.sum(placed) / (placed.length.toDouble()));
				for (int i = 0; i < group.length; i++) {
					x[group[i].labelId] = placed[i] + shift;
					y[group[i].labelId] = gapCenterY[group[i].gap];
				}
			}
		}
		List<(String, String)> t1598_l = unrankedLabels;
		int t1599_n = t1598_l.length;
		for (int t1600_i = 0; t1600_i < t1599_n; t1600_i++) {
			(String, String) t1601_e = t1598_l[t1600_i];
			String labelId = t1601_e.$1;
			String near = t1601_e.$2;
			{
				Float64List nx = Float64List(1);
				x[labelId!] = (dictionaryTryGetValue<String, double>(x, near!, nx, 0.0)) ? nx[0] : 0.0;
				Float64List ny = Float64List(1);
				y[labelId!] = (dictionaryTryGetValue<String, double>(y, near!, ny, 0.0)) ? ny[0] : 0.0;
			}
		}
		return (x, y);
	}

	static double sum(Float64List values) {
		double sum = 0.0;
		Float64List t1602_a = values;
		int t1603_o = 0;
		int t1604_n = values.length;
		for (int t1605_i = 0; t1605_i < t1604_n; t1605_i++) {
			double value = t1602_a[t1603_o + t1605_i];
			{
				sum += value;
			}
		}
		return sum;
	}

	static double jsMin(double a, double b) {
		return (a.isNaN || b.isNaN) ? double.nan : math.min(a, b);
	}

	static double jsMax(double a, double b) {
		return (a.isNaN || b.isNaN) ? double.nan : math.max(a, b);
	}
}
