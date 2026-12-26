// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class SwimlaneDirections {
	static const double LaneTitleBand = 36.0;

	static double flowAxisStretch(List<SwimlaneNode> nodes) {
		int count = 0;
		double totalWidth = 0.0;
		double totalHeight = 0.0;
		List<SwimlaneNode> t1642_l = nodes;
		int t1643_n = t1642_l.length;
		for (int t1644_i = 0; t1644_i < t1643_n; t1644_i++) {
			SwimlaneNode n = t1642_l[t1644_i];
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
		List<SwimlaneNode> t1645_l = nodes;
		int t1646_n = t1645_l.length;
		for (int t1647_i = 0; t1647_i < t1646_n; t1647_i++) {
			SwimlaneNode n = t1645_l[t1647_i];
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
		List<SwimlaneNode> t1648_l = layout.nodes;
		int t1649_n = t1648_l.length;
		for (int t1650_i = 0; t1650_i < t1649_n; t1650_i++) {
			SwimlaneNode node = t1648_l[t1650_i];
			{
				if (node.isGroup) {
					continue;
				}
				double? t1651_p;
				if ((t1651_p = horizontal ? node.x : node.y) != null) {
					min = SwimlaneDirections.jsMin(min, t1651_p!);
					max = SwimlaneDirections.jsMax(max, t1651_p!);
				}
			}
		}
		if ((!min.isFinite) || (!max.isFinite)) {
			return false;
		}
		List<SwimlaneNode> t1652_l = layout.nodes;
		int t1653_n = t1652_l.length;
		for (int t1654_i = 0; t1654_i < t1653_n; t1654_i++) {
			SwimlaneNode node = t1652_l[t1654_i];
			{
				if (horizontal) {
					double? t1655_p;
					if ((t1655_p = node.x) != null) {
						node.x = mirror(t1655_p!);
					}
				} else {
					double? t1656_p;
					if ((t1656_p = node.y) != null) {
						node.y = mirror(t1656_p!);
					}
				}
				SwimlaneRect? t1657_p;
				if ((t1657_p = node.titleRect) != null) {
					if (horizontal) {
						SwimlaneRect mirrored = t1657_p!.copy();
						mirrored.left = mirror(t1657_p!.right);
						mirrored.right = mirror(t1657_p!.left);
						node.titleRect = mirrored;
					} else {
						SwimlaneRect mirrored = t1657_p!.copy();
						mirrored.top = mirror(t1657_p!.bottom);
						mirrored.bottom = mirror(t1657_p!.top);
						node.titleRect = mirrored;
					}
				}
			}
		}
		List<SwimlaneEdge> t1658_l = layout.edges;
		int t1659_n = t1658_l.length;
		for (int t1660_i = 0; t1660_i < t1659_n; t1660_i++) {
			SwimlaneEdge edge = t1658_l[t1660_i];
			{
				List<SwimlanePoint>? points = null;
				if ((points = edge.points) != null) {
					List<SwimlanePoint> t1662_l = points!;
					int t1663_n = t1662_l.length;
					for (int t1664_i = 0; t1664_i < t1663_n; t1664_i++) {
						SwimlanePoint point = t1662_l[t1664_i];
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
		List<SwimlaneNode> t1665_l = children;
		int t1666_n = t1665_l.length;
		for (int t1667_i = 0; t1667_i < t1666_n; t1667_i++) {
			SwimlaneNode child = t1665_l[t1667_i];
			{
				double? t1668_p;
				double? t1669_p = null;
				if (((t1668_p = child.x) == null) || ((t1669_p = child.y) == null)) {
					continue;
				}
				double w = child.width ?? 0.0;
				double h = child.height ?? 0.0;
				minX = SwimlaneDirections.jsMin(minX, t1668_p! - (w / 2.0));
				maxX = SwimlaneDirections.jsMax(maxX, t1668_p! + (w / 2.0));
				minY = SwimlaneDirections.jsMin(minY, t1669_p! - (h / 2.0));
				maxY = SwimlaneDirections.jsMax(maxY, t1669_p! + (h / 2.0));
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
		List<SwimlaneNode> t1672_l = nodes;
		int t1673_n = t1672_l.length;
		for (int t1674_i = 0; t1674_i < t1673_n; t1674_i++) {
			SwimlaneNode n = t1672_l[t1674_i];
			{
				if (!n.isGroup) {
					contentNodes.add(n);
				}
			}
		}
		double minX = double.infinity;
		double minY = double.infinity;
		List<SwimlaneNode> t1675_l = contentNodes;
		int t1676_n = t1675_l.length;
		for (int t1677_i = 0; t1677_i < t1676_n; t1677_i++) {
			SwimlaneNode n = t1675_l[t1677_i];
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
		List<SwimlaneNode> t1678_l = contentNodes;
		int t1679_n = t1678_l.length;
		for (int t1680_i = 0; t1680_i < t1679_n; t1680_i++) {
			SwimlaneNode n = t1678_l[t1680_i];
			{
				double x0 = n.x ?? 0.0;
				double y0 = n.y ?? 0.0;
				n.x = ((y0 - minY) * stretch) + 36.0;
				n.y = x0 - minX;
			}
		}
		List<SwimlaneEdge> t1681_l = layout.edges;
		int t1682_n = t1681_l.length;
		for (int t1683_i = 0; t1683_i < t1682_n; t1683_i++) {
			SwimlaneEdge edge = t1681_l[t1683_i];
			{
				List<SwimlanePoint>? points = null;
				if ((points = edge.points) != null) {
					List<SwimlanePoint> t1685_l = points!;
					int t1686_n = t1685_l.length;
					for (int t1687_i = 0; t1687_i < t1686_n; t1687_i++) {
						SwimlanePoint point = t1685_l[t1687_i];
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
		List<SwimlaneNode> t1688_l = nodes;
		int t1689_n = t1688_l.length;
		for (int t1690_i = 0; t1690_i < t1689_n; t1690_i++) {
			SwimlaneNode node = t1688_l[t1690_i];
			{
				byId[node.id] = node;
			}
		}
		List<SwimlaneNode> nested = <SwimlaneNode>[];
		Map<SwimlaneNode, int> depths = <SwimlaneNode, int>{};
		List<SwimlaneNode> t1691_l = nodes;
		int t1692_n = t1691_l.length;
		for (int t1693_i = 0; t1693_i < t1692_n; t1693_i++) {
			SwimlaneNode n = t1691_l[t1693_i];
			{
				if (n.isGroup && (!((n.parentId ?? "").isEmpty))) {
					nested.add(n);
					dictionaryAdd(depths, n, SwimlaneDirections.groupDepth(n, byId));
				}
			}
		}
		JsSort.sort<SwimlaneNode>(nested, (SwimlaneNode a, SwimlaneNode b) => ((dictionaryGet<SwimlaneNode, int>(depths, b)) - (dictionaryGet<SwimlaneNode, int>(depths, a))).toDouble());
		List<SwimlaneNode> t1694_l = nested;
		int t1695_n = t1694_l.length;
		for (int t1696_i = 0; t1696_i < t1695_n; t1696_i++) {
			SwimlaneNode group = t1694_l[t1696_i];
			{
				List<SwimlaneNode> children = <SwimlaneNode>[];
				List<SwimlaneNode> t1697_l = nodes;
				int t1698_n = t1697_l.length;
				for (int t1699_i = 0; t1699_i < t1698_n; t1699_i++) {
					SwimlaneNode n = t1697_l[t1699_i];
					{
						if (n.parentId == group.id) {
							children.add(n);
						}
					}
				}
				SwimlaneDirectionsBounds? t1700_p;
				if ((t1700_p = SwimlaneDirections.boundsOf(children)) != null) {
					double pad = group.padding ?? 20.0;
					group.x = (t1700_p!.minX + t1700_p!.maxX) / 2.0;
					group.y = (t1700_p!.minY + t1700_p!.maxY) / 2.0;
					group.width = math.max(0.0, t1700_p!.maxX - t1700_p!.minX) + pad;
					group.height = math.max(0.0, t1700_p!.maxY - t1700_p!.minY) + pad;
				}
			}
		}
		SwimlaneLanes lanes = SwimlaneLanes(nodes);
		List<SwimlaneNode> laneNodes = <SwimlaneNode>[];
		List<SwimlaneNode> t1701_l = nodes;
		int t1702_n = t1701_l.length;
		for (int t1703_i = 0; t1703_i < t1702_n; t1703_i++) {
			SwimlaneNode n = t1701_l[t1703_i];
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
		List<SwimlaneNode> t1704_l = nodes;
		int t1705_n = t1704_l.length;
		for (int t1706_i = 0; t1706_i < t1705_n; t1706_i++) {
			SwimlaneNode n = t1704_l[t1706_i];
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
		List<SwimlaneNode> t1708_l = laneNodes;
		int t1709_n = t1708_l.length;
		for (int t1710_i = 0; t1710_i < t1709_n; t1710_i++) {
			SwimlaneNode lane = t1708_l[t1710_i];
			{
				if ((lane.padding ?? 0.0) > maxPad) {
					maxPad = lane.padding ?? 0.0;
				}
			}
		}
		List<(SwimlaneNode, double, double, double)> laneBounds = <(SwimlaneNode, double, double, double)>[];
		double globalMinX = double.infinity;
		double globalMaxX = double.negativeInfinity;
		List<SwimlaneNode> t1711_l = laneNodes;
		int t1712_n = t1711_l.length;
		for (int t1713_i = 0; t1713_i < t1712_n; t1713_i++) {
			SwimlaneNode lane = t1711_l[t1713_i];
			{
				SwimlaneDirectionsBounds? t1714_p;
				if ((t1714_p = SwimlaneDirections.boundsOf((childrenByLane[lane.id]) ?? (<SwimlaneNode>[]))) == null) {
					continue;
				}
				globalMinX = SwimlaneDirections.jsMin(globalMinX, t1714_p!.minX);
				globalMaxX = SwimlaneDirections.jsMax(globalMaxX, t1714_p!.maxX);
				laneBounds.add((lane, t1714_p!.minY, t1714_p!.maxY, (t1714_p!.minY + t1714_p!.maxY) / 2.0));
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
			(SwimlaneNode, double, double, double) t1715_t = laneBounds[i];
			SwimlaneNode current_1 = t1715_t.$1;
			double current_2 = t1715_t.$2;
			double current_3 = t1715_t.$3;
			double current_4 = t1715_t.$4;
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
