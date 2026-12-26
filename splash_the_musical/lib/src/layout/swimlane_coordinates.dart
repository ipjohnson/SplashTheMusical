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
		String t1513_p;
		bool isHorizontal = ((t1513_p = options.direction) == "LR") || (t1513_p == "RL");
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
			List<String> t1514_l = ids;
			int t1515_n = t1514_l.length;
			for (int t1516_i = 0; t1516_i < t1515_n; t1516_i++) {
				String id = t1514_l[t1516_i];
				{
					sum += width(id);
				}
			}
			return sum;
		}
		List<SwimlaneNode> t1517_l = gWithDummies.layout.nodes;
		int t1518_n = t1517_l.length;
		for (int t1519_i = 0; t1519_i < t1518_n; t1519_i++) {
			SwimlaneNode node = t1517_l[t1519_i];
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
			List<String> t1520_l = layer;
			int t1521_n = t1520_l.length;
			for (int t1522_i = 0; t1522_i < t1521_n; t1522_i++) {
				String id = t1520_l[t1522_i];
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
		List<List<String>> t1523_l = layers;
		int t1524_n = t1523_l.length;
		for (int t1525_i = 0; t1525_i < t1524_n; t1525_i++) {
			List<String> layer = t1523_l[t1525_i];
			{
				List<String> t1526_l = layer;
				int t1527_n = t1526_l.length;
				for (int t1528_i = 0; t1528_i < t1527_n; t1528_i++) {
					String id = t1526_l[t1528_i];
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
		List<String> t1530_l = laneOrderGlobal;
		int t1531_n = t1530_l.length;
		for (int t1532_i = 0; t1532_i < t1531_n; t1532_i++) {
			String lane = t1530_l[t1532_i];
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
			List<String> t1533_l = layers[li];
			int t1534_n = t1533_l.length;
			for (int t1535_i = 0; t1535_i < t1534_n; t1535_i++) {
				String id = t1533_l[t1535_i];
				{
					rankOf[id] = li;
				}
			}
		}
		List<SwimlaneCoordinatesRowLabel> rowLabels = <SwimlaneCoordinatesRowLabel>[];
		List<SwimlaneCoordinatesGapLabel> gapLabels = <SwimlaneCoordinatesGapLabel>[];
		List<(String, String)> unrankedLabels = <(String, String)>[];
		List<SwimlaneEdge> t1536_l = gWithDummies.layout.edges;
		int t1537_n = t1536_l.length;
		for (int t1538_i = 0; t1538_i < t1537_n; t1538_i++) {
			SwimlaneEdge edge = t1536_l[t1538_i];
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
		List<List<String>> t1539_l = layers;
		int t1540_n = t1539_l.length;
		for (int t1541_i = 0; t1541_i < t1540_n; t1541_i++) {
			List<String> layer = t1539_l[t1541_i];
			{
				double height = 0.0;
				List<String> t1542_l = layer;
				int t1543_n = t1542_l.length;
				for (int t1544_i = 0; t1544_i < t1543_n; t1544_i++) {
					String v = t1542_l[t1544_i];
					{
						height = math.max(height, heightFn(v));
					}
				}
				layerHeights.add(height);
			}
		}
		List<SwimlaneCoordinatesRowLabel> t1545_l = rowLabels;
		int t1546_n = t1545_l.length;
		for (int t1547_i = 0; t1547_i < t1546_n; t1547_i++) {
			SwimlaneCoordinatesRowLabel label = t1545_l[t1547_i];
			{
				layerHeights[label.rank] = math.max(layerHeights[label.rank], heightFn(label.labelId));
			}
		}
		Float64List extraLayerGaps = Float64List(layers.length);
		if (isHorizontal) {
			for (int i = 0; (i + 1) < layers.length; i++) {
				double thisWidth = 0.0;
				List<String> t1548_l = layers[i];
				int t1549_n = t1548_l.length;
				for (int t1550_i = 0; t1550_i < t1549_n; t1550_i++) {
					String v = t1548_l[t1550_i];
					{
						thisWidth = math.max(thisWidth, width(v));
					}
				}
				double nextWidth = 0.0;
				List<String> t1551_l = layers[i + 1];
				int t1552_n = t1551_l.length;
				for (int t1553_i = 0; t1553_i < t1552_n; t1553_i++) {
					String v = t1551_l[t1553_i];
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
		List<SwimlaneCoordinatesGapLabel> t1554_l = gapLabels;
		int t1555_n = t1554_l.length;
		for (int t1556_i = 0; t1556_i < t1555_n; t1556_i++) {
			SwimlaneCoordinatesGapLabel label = t1554_l[t1556_i];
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
		List<String> t1557_l = lanesUsed;
		int t1558_n = t1557_l.length;
		for (int t1559_i = 0; t1559_i < t1558_n; t1559_i++) {
			String lane = t1557_l[t1559_i];
			{
				laneWidth[lane] = 0.0;
			}
		}
		if (hasNullLane) {
			laneWidth["null"] = 0.0;
		}
		List<List<String>> t1560_l = layers;
		int t1561_n = t1560_l.length;
		for (int t1562_i = 0; t1562_i < t1561_n; t1562_i++) {
			List<String> layer = t1560_l[t1562_i];
			{
				Map<String, List<String>> perLane = <String, List<String>>{};
				List<String> nullIds = <String>[];
				List<String> t1563_l = layer;
				int t1564_n = t1563_l.length;
				for (int t1565_i = 0; t1565_i < t1564_n; t1565_i++) {
					String id = t1563_l[t1565_i];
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
		List<SwimlaneCoordinatesGapLabel> t1568_l = gapLabels;
		int t1569_n = t1568_l.length;
		for (int t1570_i = 0; t1570_i < t1569_n; t1570_i++) {
			SwimlaneCoordinatesGapLabel label = t1568_l[t1570_i];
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
		List<List<SwimlaneCoordinatesGapLabel>> t1571_l = gapLabelGroups;
		int t1572_n = t1571_l.length;
		for (int t1573_i = 0; t1573_i < t1572_n; t1573_i++) {
			List<SwimlaneCoordinatesGapLabel> group = t1571_l[t1573_i];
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
		List<SwimlaneCoordinatesRowLabel> t1575_l = rowLabels;
		int t1576_n = t1575_l.length;
		for (int t1577_i = 0; t1577_i < t1576_n; t1577_i++) {
			SwimlaneCoordinatesRowLabel label = t1575_l[t1577_i];
			{
				String key = rowKey(label.rank, label.lane, label.before);
				rowLabelSpans[key] = ((dictionaryGetValueOrDefault<String, double>(rowLabelSpans, key, 0.0)) + nodeGap) + width(label.labelId);
			}
		}
		List<SwimlaneCoordinatesRowLabel> t1578_l = rowLabels;
		int t1579_n = t1578_l.length;
		for (int t1580_i = 0; t1580_i < t1579_n; t1580_i++) {
			SwimlaneCoordinatesRowLabel label = t1578_l[t1580_i];
			{
				double nodesWidth = 0.0;
				int i = 0;
				List<String> t1581_l = layers[label.rank];
				int t1582_n = t1581_l.length;
				for (int t1583_i = 0; t1583_i < t1582_n; t1583_i++) {
					String id = t1581_l[t1583_i];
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
			List<String?> t1584_l = columns;
			int t1585_n = t1584_l.length;
			for (int t1586_i = 0; t1586_i < t1585_n; t1586_i++) {
				String? lane = t1584_l[t1586_i];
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
		List<SwimlaneCoordinatesRowLabel> t1587_l = rowLabels;
		int t1588_n = t1587_l.length;
		for (int t1589_i = 0; t1589_i < t1588_n; t1589_i++) {
			SwimlaneCoordinatesRowLabel label = t1587_l[t1589_i];
			{
				String key = rowKey(label.rank, label.lane, label.before);
				List<String> inRow = inLaneFn(layers[label.rank], label.lane);
				if (!rowEdge.containsKey(key)) {
					double edge = label.before ? double.infinity : double.negativeInfinity;
					List<String> t1590_l = inRow;
					int t1591_n = t1590_l.length;
					for (int t1592_i = 0; t1592_i < t1591_n; t1592_i++) {
						String id = t1590_l[t1592_i];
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
		List<List<SwimlaneCoordinatesGapLabel>> t1593_l = gapLabelGroups;
		int t1594_n = t1593_l.length;
		for (int t1595_i = 0; t1595_i < t1594_n; t1595_i++) {
			List<SwimlaneCoordinatesGapLabel> group = t1593_l[t1595_i];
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
				List<int> t1596_l = order;
				int t1597_n = t1596_l.length;
				for (int t1598_i = 0; t1598_i < t1597_n; t1598_i++) {
					int i = t1596_l[t1598_i];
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
		List<(String, String)> t1599_l = unrankedLabels;
		int t1600_n = t1599_l.length;
		for (int t1601_i = 0; t1601_i < t1600_n; t1601_i++) {
			(String, String) t1602_e = t1599_l[t1601_i];
			String labelId = t1602_e.$1;
			String near = t1602_e.$2;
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
		Float64List t1603_a = values;
		int t1604_o = 0;
		int t1605_n = values.length;
		for (int t1606_i = 0; t1606_i < t1605_n; t1606_i++) {
			double value = t1603_a[t1604_o + t1606_i];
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
