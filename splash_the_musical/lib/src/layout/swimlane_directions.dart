// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class SwimlaneDirections {
	static const double LaneTitleBand = 36.0;

	static double flowAxisStretch(List<SwimlaneNode> nodes) {
		int count = 0;
		double totalWidth = 0.0;
		double totalHeight = 0.0;
		List<SwimlaneNode> t1641_l = nodes;
		int t1642_n = t1641_l.length;
		for (int t1643_i = 0; t1643_i < t1642_n; t1643_i++) {
			SwimlaneNode n = t1641_l[t1643_i];
			{
				if ((!n.isGroup) && (!n.isEdgeLabel)) {
					count++;
					totalWidth += n.width ?? 0.0;
					totalHeight += n.height ?? 0.0;
				}
			}
		}
		if (count == 0) {
			return 1.0;
		}
		double averageWidth = totalWidth / (count.toDouble());
		double averageHeight = totalHeight / (count.toDouble());
		return (averageHeight > 0.0) ? math.max(1.0, averageWidth / averageHeight) : 1.0;
	}

	static bool applyBottomToTop(SwimlaneGraph layout) {
		return (!SwimlaneDirections.hasContent(layout.nodes)) || SwimlaneDirections.mirrorAxis(layout, false);
	}

	static bool hasContent(List<SwimlaneNode> nodes) {
		List<SwimlaneNode> t1644_l = nodes;
		int t1645_n = t1644_l.length;
		for (int t1646_i = 0; t1646_i < t1645_n; t1646_i++) {
			SwimlaneNode n = t1644_l[t1646_i];
			{
				if (!n.isGroup) {
					return true;
				}
			}
		}
		return false;
	}

	static bool mirrorAxis(SwimlaneGraph layout, bool horizontal) {
		double min = double.infinity;
		double max = double.negativeInfinity;
		double mirror(double value) => (min + max) - value;
		List<SwimlaneNode> t1647_l = layout.nodes;
		int t1648_n = t1647_l.length;
		for (int t1649_i = 0; t1649_i < t1648_n; t1649_i++) {
			SwimlaneNode node = t1647_l[t1649_i];
			{
				if (node.isGroup) {
					continue;
				}
				double? t1650_p;
				if ((t1650_p = horizontal ? node.x : node.y) != null) {
					min = SwimlaneDirections.jsMin(min, t1650_p!);
					max = SwimlaneDirections.jsMax(max, t1650_p!);
				}
			}
		}
		if ((!min.isFinite) || (!max.isFinite)) {
			return false;
		}
		List<SwimlaneNode> t1651_l = layout.nodes;
		int t1652_n = t1651_l.length;
		for (int t1653_i = 0; t1653_i < t1652_n; t1653_i++) {
			SwimlaneNode node = t1651_l[t1653_i];
			{
				if (horizontal) {
					double? t1654_p;
					if ((t1654_p = node.x) != null) {
						node.x = mirror(t1654_p!);
					}
				} else {
					double? t1655_p;
					if ((t1655_p = node.y) != null) {
						node.y = mirror(t1655_p!);
					}
				}
				SwimlaneRect? t1656_p;
				if ((t1656_p = node.titleRect) != null) {
					if (horizontal) {
						SwimlaneRect mirrored = t1656_p!.copy();
						mirrored.left = mirror(t1656_p!.right);
						mirrored.right = mirror(t1656_p!.left);
						node.titleRect = mirrored;
					} else {
						SwimlaneRect mirrored = t1656_p!.copy();
						mirrored.top = mirror(t1656_p!.bottom);
						mirrored.bottom = mirror(t1656_p!.top);
						node.titleRect = mirrored;
					}
				}
			}
		}
		List<SwimlaneEdge> t1657_l = layout.edges;
		int t1658_n = t1657_l.length;
		for (int t1659_i = 0; t1659_i < t1658_n; t1659_i++) {
			SwimlaneEdge edge = t1657_l[t1659_i];
			{
				List<SwimlanePoint>? points = null;
				if ((points = edge.points) != null) {
					List<SwimlanePoint> t1661_l = points!;
					int t1662_n = t1661_l.length;
					for (int t1663_i = 0; t1663_i < t1662_n; t1663_i++) {
						SwimlanePoint point = t1661_l[t1663_i];
						{
							if (horizontal) {
								point.x = mirror(point.x);
							} else {
								point.y = mirror(point.y);
							}
						}
					}
				}
			}
		}
		return true;
	}

	static SwimlaneDirectionsBounds? boundsOf(List<SwimlaneNode> children) {
		double minX = double.infinity;
		double maxX = double.negativeInfinity;
		double minY = double.infinity;
		double maxY = double.negativeInfinity;
		List<SwimlaneNode> t1664_l = children;
		int t1665_n = t1664_l.length;
		for (int t1666_i = 0; t1666_i < t1665_n; t1666_i++) {
			SwimlaneNode child = t1664_l[t1666_i];
			{
				double? t1667_p;
				double? t1668_p = null;
				if (((t1667_p = child.x) == null) || ((t1668_p = child.y) == null)) {
					continue;
				}
				double w = child.width ?? 0.0;
				double h = child.height ?? 0.0;
				minX = SwimlaneDirections.jsMin(minX, t1667_p! - (w / 2.0));
				maxX = SwimlaneDirections.jsMax(maxX, t1667_p! + (w / 2.0));
				minY = SwimlaneDirections.jsMin(minY, t1668_p! - (h / 2.0));
				maxY = SwimlaneDirections.jsMax(maxY, t1668_p! + (h / 2.0));
			}
		}
		return ((minX == double.infinity) || (minY == double.infinity)) ? null : (SwimlaneDirectionsBounds.ofDoubleDoubleDoubleDouble(minX, maxX, minY, maxY));
	}

	static int groupDepth(SwimlaneNode group, Map<String, SwimlaneNode> byId) {
		Set<String> seen = <String>{group.id};
		int depth = 0;
		String? parentId = group.parentId;
		while ((!((parentId ?? "").isEmpty)) && (!seen.contains(parentId!))) {
			SwimlaneNode? parent = null;
			if (!(((parent = byId[parentId!]) != null) && (parent!.isGroup == true))) {
				break;
			}
			seen.add(parentId!);
			depth++;
			parentId = parent!.parentId;
		}
		return depth;
	}

	static bool applyLeftToRight(SwimlaneGraph layout, String direction) {
		List<SwimlaneNode> nodes = layout.nodes;
		List<SwimlaneNode> contentNodes = <SwimlaneNode>[];
		List<SwimlaneNode> t1671_l = nodes;
		int t1672_n = t1671_l.length;
		for (int t1673_i = 0; t1673_i < t1672_n; t1673_i++) {
			SwimlaneNode n = t1671_l[t1673_i];
			{
				if (!n.isGroup) {
					contentNodes.add(n);
				}
			}
		}
		double minX = double.infinity;
		double minY = double.infinity;
		List<SwimlaneNode> t1674_l = contentNodes;
		int t1675_n = t1674_l.length;
		for (int t1676_i = 0; t1676_i < t1675_n; t1676_i++) {
			SwimlaneNode n = t1674_l[t1676_i];
			{
				double x0 = n.x ?? 0.0;
				double y0 = n.y ?? 0.0;
				if (x0 < minX) {
					minX = x0;
				}
				if (y0 < minY) {
					minY = y0;
				}
			}
		}
		if ((!minX.isFinite) || (!minY.isFinite)) {
			return false;
		}
		double stretch = SwimlaneDirections.flowAxisStretch(contentNodes);
		List<SwimlaneNode> t1677_l = contentNodes;
		int t1678_n = t1677_l.length;
		for (int t1679_i = 0; t1679_i < t1678_n; t1679_i++) {
			SwimlaneNode n = t1677_l[t1679_i];
			{
				double x0 = n.x ?? 0.0;
				double y0 = n.y ?? 0.0;
				n.x = ((y0 - minY) * stretch) + 36.0;
				n.y = x0 - minX;
			}
		}
		List<SwimlaneEdge> t1680_l = layout.edges;
		int t1681_n = t1680_l.length;
		for (int t1682_i = 0; t1682_i < t1681_n; t1682_i++) {
			SwimlaneEdge edge = t1680_l[t1682_i];
			{
				List<SwimlanePoint>? points = null;
				if ((points = edge.points) != null) {
					List<SwimlanePoint> t1684_l = points!;
					int t1685_n = t1684_l.length;
					for (int t1686_i = 0; t1686_i < t1685_n; t1686_i++) {
						SwimlanePoint point = t1684_l[t1686_i];
						{
							double x0 = point.x;
							double y0 = point.y;
							point.x = ((y0 - minY) * stretch) + 36.0;
							point.y = x0 - minX;
						}
					}
				}
			}
		}
		Map<String, SwimlaneNode> byId = <String, SwimlaneNode>{};
		List<SwimlaneNode> t1687_l = nodes;
		int t1688_n = t1687_l.length;
		for (int t1689_i = 0; t1689_i < t1688_n; t1689_i++) {
			SwimlaneNode node = t1687_l[t1689_i];
			{
				byId[node.id] = node;
			}
		}
		List<SwimlaneNode> nested = <SwimlaneNode>[];
		Map<SwimlaneNode, int> depths = <SwimlaneNode, int>{};
		List<SwimlaneNode> t1690_l = nodes;
		int t1691_n = t1690_l.length;
		for (int t1692_i = 0; t1692_i < t1691_n; t1692_i++) {
			SwimlaneNode n = t1690_l[t1692_i];
			{
				if (n.isGroup && (!((n.parentId ?? "").isEmpty))) {
					nested.add(n);
					dictionaryAdd(depths, n, SwimlaneDirections.groupDepth(n, byId));
				}
			}
		}
		JsSort.sort<SwimlaneNode>(nested, (SwimlaneNode a, SwimlaneNode b) => ((dictionaryGet<SwimlaneNode, int>(depths, b)) - (dictionaryGet<SwimlaneNode, int>(depths, a))).toDouble());
		List<SwimlaneNode> t1693_l = nested;
		int t1694_n = t1693_l.length;
		for (int t1695_i = 0; t1695_i < t1694_n; t1695_i++) {
			SwimlaneNode group = t1693_l[t1695_i];
			{
				List<SwimlaneNode> children = <SwimlaneNode>[];
				List<SwimlaneNode> t1696_l = nodes;
				int t1697_n = t1696_l.length;
				for (int t1698_i = 0; t1698_i < t1697_n; t1698_i++) {
					SwimlaneNode n = t1696_l[t1698_i];
					{
						if (n.parentId == group.id) {
							children.add(n);
						}
					}
				}
				SwimlaneDirectionsBounds? t1699_p;
				if ((t1699_p = SwimlaneDirections.boundsOf(children)) != null) {
					double pad = group.padding ?? 20.0;
					group.x = (t1699_p!.minX + t1699_p!.maxX) / 2.0;
					group.y = (t1699_p!.minY + t1699_p!.maxY) / 2.0;
					group.width = math.max(0.0, t1699_p!.maxX - t1699_p!.minX) + pad;
					group.height = math.max(0.0, t1699_p!.maxY - t1699_p!.minY) + pad;
				}
			}
		}
		SwimlaneLanes lanes = SwimlaneLanes(nodes);
		List<SwimlaneNode> laneNodes = <SwimlaneNode>[];
		List<SwimlaneNode> t1700_l = nodes;
		int t1701_n = t1700_l.length;
		for (int t1702_i = 0; t1702_i < t1701_n; t1702_i++) {
			SwimlaneNode n = t1700_l[t1702_i];
			{
				if (lanes.isLane(n.id)) {
					laneNodes.add(n);
				}
			}
		}
		if (laneNodes.length == 0) {
			if (direction == "RL") {
				SwimlaneDirections.mirrorAxis(layout, true);
			}
			return true;
		}
		Map<String, List<SwimlaneNode>> childrenByLane = <String, List<SwimlaneNode>>{};
		List<SwimlaneNode> t1703_l = nodes;
		int t1704_n = t1703_l.length;
		for (int t1705_i = 0; t1705_i < t1704_n; t1705_i++) {
			SwimlaneNode n = t1703_l[t1705_i];
			{
				String? laneId = null;
				if (lanes.isLane(n.id) || ((laneId = lanes.laneIdOf(n.id)) == null)) {
					continue;
				}
				List<List<SwimlaneNode>?> bucket = List<List<SwimlaneNode>?>.filled(1, null);
				if (!(dictionaryTryGetValue<String, List<SwimlaneNode>>(childrenByLane, laneId!, bucket, null))) {
					bucket[0] = <SwimlaneNode>[];
					childrenByLane[laneId!] = bucket[0]!;
				}
				bucket[0]!.add(n);
			}
		}
		double maxPad = 0.0;
		List<SwimlaneNode> t1707_l = laneNodes;
		int t1708_n = t1707_l.length;
		for (int t1709_i = 0; t1709_i < t1708_n; t1709_i++) {
			SwimlaneNode lane = t1707_l[t1709_i];
			{
				if ((lane.padding ?? 0.0) > maxPad) {
					maxPad = lane.padding ?? 0.0;
				}
			}
		}
		List<(SwimlaneNode, double, double, double)> laneBounds = <(SwimlaneNode, double, double, double)>[];
		double globalMinX = double.infinity;
		double globalMaxX = double.negativeInfinity;
		List<SwimlaneNode> t1710_l = laneNodes;
		int t1711_n = t1710_l.length;
		for (int t1712_i = 0; t1712_i < t1711_n; t1712_i++) {
			SwimlaneNode lane = t1710_l[t1712_i];
			{
				SwimlaneDirectionsBounds? t1713_p;
				if ((t1713_p = SwimlaneDirections.boundsOf((childrenByLane[lane.id]) ?? (<SwimlaneNode>[]))) == null) {
					continue;
				}
				globalMinX = SwimlaneDirections.jsMin(globalMinX, t1713_p!.minX);
				globalMaxX = SwimlaneDirections.jsMax(globalMaxX, t1713_p!.maxX);
				laneBounds.add((lane, t1713_p!.minY, t1713_p!.maxY, (t1713_p!.minY + t1713_p!.maxY) / 2.0));
			}
		}
		if ((globalMinX == double.infinity) || (globalMaxX == double.negativeInfinity)) {
			return true;
		}
		double horizontalMargin = math.max(maxPad, 10.0);
		double bodyWidth = math.max(0.0, globalMaxX - globalMinX) + (2.0 * horizontalMargin);
		double laneWidth = 36.0 + bodyWidth;
		double bodyLeft = ((globalMinX + globalMaxX) / 2.0) - (bodyWidth / 2.0);
		double laneLeft = bodyLeft - 36.0;
		double centerX = laneLeft + (laneWidth / 2.0);
		double verticalMargin = math.max(maxPad, 36.0);
		JsSort.sort<(SwimlaneNode, double, double, double)>(laneBounds, ((SwimlaneNode, double, double, double) a, (SwimlaneNode, double, double, double) b) => a.$4 - b.$4);
		for (int i = 0; i < laneBounds.length; i++) {
			(SwimlaneNode, double, double, double) t1714_t = laneBounds[i];
			SwimlaneNode current_1 = t1714_t.$1;
			double current_2 = t1714_t.$2;
			double current_3 = t1714_t.$3;
			double current_4 = t1714_t.$4;
			double laneTop = (i == 0) ? (current_2 - verticalMargin) : ((laneBounds[i - 1].$3 + current_2) / 2.0);
			double laneBottom = (i == (laneBounds.length - 1)) ? (current_3 + verticalMargin) : ((current_3 + laneBounds[i + 1].$2) / 2.0);
			current_1.x = centerX;
			current_1.y = (laneTop + laneBottom) / 2.0;
			current_1.width = laneWidth;
			current_1.height = math.max(0.0, laneBottom - laneTop);
			current_1.contentTop = current_2;
			current_1.titleRect = SwimlaneRect.ofDoubleDoubleDoubleDouble(laneLeft, laneLeft + 36.0, laneTop, laneBottom);
		}
		if (direction == "RL") {
			SwimlaneDirections.mirrorAxis(layout, true);
		}
		return true;
	}

	static double jsMin(double a, double b) {
		return (a.isNaN || b.isNaN) ? double.nan : math.min(a, b);
	}

	static double jsMax(double a, double b) {
		return (a.isNaN || b.isNaN) ? double.nan : math.max(a, b);
	}
}
