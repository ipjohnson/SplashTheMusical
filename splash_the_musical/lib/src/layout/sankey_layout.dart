// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class SankeyLayout {

	static void run(SankeyGraph graph, SankeyOptions options, LayoutCheck? check) {
		check = check ?? LayoutCheck.none;
		SankeyLayout.computeNodeLinks(graph, check!);
		SankeyLayout.computeNodeValues(graph, check!);
		SankeyLayout.computeNodeDepths(graph, check!);
		SankeyLayout.computeNodeHeights(graph, check!);
		check!.now();
		SankeyLayout.computeNodeBreadths(graph, options, check!);
		SankeyLayout.computeLinkBreadths(graph, check!);
	}

	static void computeNodeLinks(SankeyGraph graph, LayoutCheck check) {
		List<SankeyNode> nodes = graph.nodes;
		for (int i = 0; i < nodes.length; i++) {
			SankeyNode node = nodes[i];
			node.index = i;
			node.sourceLinks.clear();
			node.targetLinks.clear();
			node.x0 = node.x1 = node.y0 = node.y1 = double.nan;
		}
		List<SankeyLink> links = graph.links;
		for (int i = 0; i < links.length; i++) {
			check.tick();
			SankeyLink link = links[i];
			link.index = i;
			link.width = link.y0 = link.y1 = double.nan;
			link.source.sourceLinks.add(link);
			link.target.targetLinks.add(link);
		}
	}

	static void computeNodeValues(SankeyGraph graph, LayoutCheck check) {
		List<SankeyNode> t1418_l = graph.nodes;
		int t1419_n = t1418_l.length;
		for (int t1420_i = 0; t1420_i < t1419_n; t1420_i++) {
			SankeyNode node = t1418_l[t1420_i];
			{
				check.tick();
				node.value = math.max(SankeyLayout.sumLinkValues(node.sourceLinks), SankeyLayout.sumLinkValues(node.targetLinks));
			}
		}
	}

	static void computeNodeDepths(SankeyGraph graph, LayoutCheck check) {
		int n = graph.nodes.length;
		Int32List marks = Int32List(n);
		List<SankeyNode> current = List.of(graph.nodes);
		List<SankeyNode> next = <SankeyNode>[];
		int x = 0;
		while (current.length > 0) {
			List<SankeyNode> t1421_l = current;
			int t1422_n = t1421_l.length;
			for (int t1423_i = 0; t1423_i < t1422_n; t1423_i++) {
				SankeyNode node = t1421_l[t1423_i];
				{
					check.tick();
					node.depth = x;
					List<SankeyLink> t1424_l = node.sourceLinks;
					int t1425_n = t1424_l.length;
					for (int t1426_i = 0; t1426_i < t1425_n; t1426_i++) {
						SankeyLink link = t1424_l[t1426_i];
						{
							SankeyNode target = link.target;
							if (marks[target.index] != (x + 1)) {
								marks[target.index] = x + 1;
								next.add(target);
							}
						}
					}
				}
			}
			if ((++x) > n) {
				throw SankeyException("circular link");
			}
			List<SankeyNode> t1427_d = next;
			List<SankeyNode> t1428_d = current;
			current = t1427_d;
			next = t1428_d;
			next.clear();
		}
	}

	static void computeNodeHeights(SankeyGraph graph, LayoutCheck check) {
		int n = graph.nodes.length;
		Int32List marks = Int32List(n);
		List<SankeyNode> current = List.of(graph.nodes);
		List<SankeyNode> next = <SankeyNode>[];
		int x = 0;
		while (current.length > 0) {
			List<SankeyNode> t1429_l = current;
			int t1430_n = t1429_l.length;
			for (int t1431_i = 0; t1431_i < t1430_n; t1431_i++) {
				SankeyNode node = t1429_l[t1431_i];
				{
					check.tick();
					node.height = x;
					List<SankeyLink> t1432_l = node.targetLinks;
					int t1433_n = t1432_l.length;
					for (int t1434_i = 0; t1434_i < t1433_n; t1434_i++) {
						SankeyLink link = t1432_l[t1434_i];
						{
							SankeyNode source = link.source;
							if (marks[source.index] != (x + 1)) {
								marks[source.index] = x + 1;
								next.add(source);
							}
						}
					}
				}
			}
			if ((++x) > n) {
				throw SankeyException("circular link");
			}
			List<SankeyNode> t1435_d = next;
			List<SankeyNode> t1436_d = current;
			current = t1435_d;
			next = t1436_d;
			next.clear();
		}
	}

	static List<List<SankeyNode>> computeNodeLayers(SankeyGraph graph, SankeyOptions options) {
		List<SankeyNode> nodes = graph.nodes;
		if (nodes.length == 0) {
			throw SankeyException("Invalid array length");
		}
		int x = 0;
		List<SankeyNode> t1437_l = nodes;
		int t1438_n = t1437_l.length;
		for (int t1439_i = 0; t1439_i < t1438_n; t1439_i++) {
			SankeyNode node = t1437_l[t1439_i];
			{
				x = math.max(x, node.depth);
			}
		}
		x++;
		double kx = ((options.x1 - options.x0) - options.nodeWidth) / ((x - 1).toDouble());
		List<List<SankeyNode>> columns = <List<SankeyNode>>[];
		for (int i = 0; i < x; i++) {
			columns.add(<SankeyNode>[]);
		}
		List<SankeyNode> t1440_l = nodes;
		int t1441_n = t1440_l.length;
		for (int t1442_i = 0; t1442_i < t1441_n; t1442_i++) {
			SankeyNode node = t1440_l[t1442_i];
			{
				int i = math.max(0, math.min(x - 1, SankeyLayout.align(options.align, node, x)));
				node.layer = i;
				node.x0 = options.x0 + ((i.toDouble()) * kx);
				node.x1 = node.x0 + options.nodeWidth;
				columns[i].add(node);
			}
		}
		List<List<SankeyNode>> t1443_l = columns;
		int t1444_n = t1443_l.length;
		for (int t1445_i = 0; t1445_i < t1444_n; t1445_i++) {
			List<SankeyNode> column = t1443_l[t1445_i];
			{
				if (column.length == 0) {
					throw SankeyException("Cannot read properties of undefined (reading 'length')");
				}
			}
		}
		return columns;
	}

	static int align(int align, SankeyNode node, int n) {
		return (align == 1) ? node.depth : ((align == 2) ? ((n - 1) - node.height) : ((align == 3) ? ((node.targetLinks.length > 0) ? node.depth : ((node.sourceLinks.length > 0) ? (SankeyLayout.minTargetDepth(node) - 1) : 0)) : ((node.sourceLinks.length > 0) ? node.depth : (n - 1))));
	}

	static int minTargetDepth(SankeyNode node) {
		int min = 2147483647;
		List<SankeyLink> t1446_l = node.sourceLinks;
		int t1447_n = t1446_l.length;
		for (int t1448_i = 0; t1448_i < t1447_n; t1448_i++) {
			SankeyLink link = t1446_l[t1448_i];
			{
				min = math.min(min, link.target.depth);
			}
		}
		return min;
	}

	static void computeNodeBreadths(SankeyGraph graph, SankeyOptions options, LayoutCheck check) {
		List<List<SankeyNode>> columns = SankeyLayout.computeNodeLayers(graph, options);
		int longest = 0;
		List<List<SankeyNode>> t1449_l = columns;
		int t1450_n = t1449_l.length;
		for (int t1451_i = 0; t1451_i < t1450_n; t1451_i++) {
			List<SankeyNode> column = t1449_l[t1451_i];
			{
				longest = math.max(longest, column.length);
			}
		}
		double py = math.min(options.nodePadding, (options.y1 - options.y0) / ((longest - 1).toDouble()));
		SankeyLayout.initializeNodeBreadths(columns, options, py, check);
		for (int i = 0; i < options.iterations; ++i) {
			check.now();
			double alpha = JsMath.chromiumPow(0.99, i.toDouble());
			double beta = math.max(1.0 - alpha, ((i + 1).toDouble()) / (options.iterations.toDouble()));
			SankeyLayout.relaxRightToLeft(columns, options, py, alpha, beta, check);
			SankeyLayout.relaxLeftToRight(columns, options, py, alpha, beta, check);
		}
	}

	static void initializeNodeBreadths(List<List<SankeyNode>> columns, SankeyOptions options, double py, LayoutCheck check) {
		double ky = double.nan;
		List<List<SankeyNode>> t1452_l = columns;
		int t1453_n = t1452_l.length;
		for (int t1454_i = 0; t1454_i < t1453_n; t1454_i++) {
			List<SankeyNode> column = t1452_l[t1454_i];
			{
				double k = ((options.y1 - options.y0) - (((column.length - 1).toDouble()) * py)) / SankeyLayout.sumNodeValues(column);
				if ((!k.isNaN) && (ky.isNaN || (ky > k))) {
					ky = k;
				}
			}
		}
		List<List<SankeyNode>> t1455_l = columns;
		int t1456_n = t1455_l.length;
		for (int t1457_i = 0; t1457_i < t1456_n; t1457_i++) {
			List<SankeyNode> nodes = t1455_l[t1457_i];
			{
				double y = options.y0;
				List<SankeyNode> t1458_l = nodes;
				int t1459_n = t1458_l.length;
				for (int t1460_i = 0; t1460_i < t1459_n; t1460_i++) {
					SankeyNode node = t1458_l[t1460_i];
					{
						check.tick();
						node.y0 = y;
						node.y1 = y + (node.value * ky);
						y = node.y1 + py;
						List<SankeyLink> t1461_l = node.sourceLinks;
						int t1462_n = t1461_l.length;
						for (int t1463_i = 0; t1463_i < t1462_n; t1463_i++) {
							SankeyLink link = t1461_l[t1463_i];
							{
								link.width = link.value * ky;
							}
						}
					}
				}
				y = ((options.y1 - y) + py) / ((nodes.length + 1).toDouble());
				for (int i = 0; i < nodes.length; ++i) {
					SankeyNode node = nodes[i];
					node.y0 += y * ((i + 1).toDouble());
					node.y1 += y * ((i + 1).toDouble());
				}
				SankeyLayout.reorderLinks(nodes, check);
			}
		}
	}

	static void relaxLeftToRight(List<List<SankeyNode>> columns, SankeyOptions options, double py, double alpha, double beta, LayoutCheck check) {
		for (int i = 1; i < columns.length; ++i) {
			List<SankeyNode> column = columns[i];
			List<SankeyNode> t1464_l = column;
			int t1465_n = t1464_l.length;
			for (int t1466_i = 0; t1466_i < t1465_n; t1466_i++) {
				SankeyNode target = t1464_l[t1466_i];
				{
					double y = 0.0;
					double w = 0.0;
					List<SankeyLink> t1467_l = target.targetLinks;
					int t1468_n = t1467_l.length;
					for (int t1469_i = 0; t1469_i < t1468_n; t1469_i++) {
						SankeyLink link = t1467_l[t1469_i];
						{
							check.tick();
							SankeyNode source = link.source;
							double v = link.value * ((target.layer - source.layer).toDouble());
							y += SankeyLayout.targetTop(source, target, py) * v;
							w += v;
						}
					}
					if (!(w > 0.0)) {
						continue;
					}
					double dy = ((y / w) - target.y0) * alpha;
					target.y0 += dy;
					target.y1 += dy;
					SankeyLayout.reorderNodeLinks(target, check);
				}
			}
			JsSort.sort<SankeyNode>(column, SankeyLayout.ascendingBreadth);
			SankeyLayout.resolveCollisions(column, options, py, beta, check);
		}
	}

	static void relaxRightToLeft(List<List<SankeyNode>> columns, SankeyOptions options, double py, double alpha, double beta, LayoutCheck check) {
		for (int i = columns.length - 2; i >= 0; --i) {
			List<SankeyNode> column = columns[i];
			List<SankeyNode> t1470_l = column;
			int t1471_n = t1470_l.length;
			for (int t1472_i = 0; t1472_i < t1471_n; t1472_i++) {
				SankeyNode source = t1470_l[t1472_i];
				{
					double y = 0.0;
					double w = 0.0;
					List<SankeyLink> t1473_l = source.sourceLinks;
					int t1474_n = t1473_l.length;
					for (int t1475_i = 0; t1475_i < t1474_n; t1475_i++) {
						SankeyLink link = t1473_l[t1475_i];
						{
							check.tick();
							SankeyNode target = link.target;
							double v = link.value * ((target.layer - source.layer).toDouble());
							y += SankeyLayout.sourceTop(source, target, py) * v;
							w += v;
						}
					}
					if (!(w > 0.0)) {
						continue;
					}
					double dy = ((y / w) - source.y0) * alpha;
					source.y0 += dy;
					source.y1 += dy;
					SankeyLayout.reorderNodeLinks(source, check);
				}
			}
			JsSort.sort<SankeyNode>(column, SankeyLayout.ascendingBreadth);
			SankeyLayout.resolveCollisions(column, options, py, beta, check);
		}
	}

	static void resolveCollisions(List<SankeyNode> nodes, SankeyOptions options, double py, double alpha, LayoutCheck check) {
		int i = nodes.length >> 1;
		SankeyNode subject = nodes[i];
		SankeyLayout.resolveCollisionsBottomToTop(nodes, subject.y0 - py, i - 1, py, alpha, check);
		SankeyLayout.resolveCollisionsTopToBottom(nodes, subject.y1 + py, i + 1, py, alpha, check);
		SankeyLayout.resolveCollisionsBottomToTop(nodes, options.y1, nodes.length - 1, py, alpha, check);
		SankeyLayout.resolveCollisionsTopToBottom(nodes, options.y0, 0, py, alpha, check);
	}

	static void resolveCollisionsTopToBottom(List<SankeyNode> nodes, double y, int i, double py, double alpha, LayoutCheck check) {
		for (; i < nodes.length; ++i) {
			check.tick();
			SankeyNode node = nodes[i];
			double dy = (y - node.y0) * alpha;
			if (dy > 1E-06) {
				node.y0 += dy;
				node.y1 += dy;
			}
			y = node.y1 + py;
		}
	}

	static void resolveCollisionsBottomToTop(List<SankeyNode> nodes, double y, int i, double py, double alpha, LayoutCheck check) {
		for (; i >= 0; --i) {
			check.tick();
			SankeyNode node = nodes[i];
			double dy = (node.y1 - y) * alpha;
			if (dy > 1E-06) {
				node.y0 -= dy;
				node.y1 -= dy;
			}
			y = node.y0 - py;
		}
	}

	static void reorderNodeLinks(SankeyNode node, LayoutCheck check) {
		List<SankeyLink> t1476_l = node.targetLinks;
		int t1477_n = t1476_l.length;
		for (int t1478_i = 0; t1478_i < t1477_n; t1478_i++) {
			SankeyLink link = t1476_l[t1478_i];
			{
				check.tick();
				JsSort.sort<SankeyLink>(link.source.sourceLinks, SankeyLayout.ascendingTargetBreadth);
			}
		}
		List<SankeyLink> t1479_l = node.sourceLinks;
		int t1480_n = t1479_l.length;
		for (int t1481_i = 0; t1481_i < t1480_n; t1481_i++) {
			SankeyLink link = t1479_l[t1481_i];
			{
				check.tick();
				JsSort.sort<SankeyLink>(link.target.targetLinks, SankeyLayout.ascendingSourceBreadth);
			}
		}
	}

	static void reorderLinks(List<SankeyNode> nodes, LayoutCheck check) {
		List<SankeyNode> t1482_l = nodes;
		int t1483_n = t1482_l.length;
		for (int t1484_i = 0; t1484_i < t1483_n; t1484_i++) {
			SankeyNode node = t1482_l[t1484_i];
			{
				check.tick();
				JsSort.sort<SankeyLink>(node.sourceLinks, SankeyLayout.ascendingTargetBreadth);
				JsSort.sort<SankeyLink>(node.targetLinks, SankeyLayout.ascendingSourceBreadth);
			}
		}
	}

	static double targetTop(SankeyNode source, SankeyNode target, double py) {
		double y = source.y0 - ((((source.sourceLinks.length - 1).toDouble()) * py) / 2.0);
		List<SankeyLink> t1485_l = source.sourceLinks;
		int t1486_n = t1485_l.length;
		for (int t1487_i = 0; t1487_i < t1486_n; t1487_i++) {
			SankeyLink link = t1485_l[t1487_i];
			{
				if (link.target == target) {
					break;
				}
				y += link.width + py;
			}
		}
		List<SankeyLink> t1488_l = target.targetLinks;
		int t1489_n = t1488_l.length;
		for (int t1490_i = 0; t1490_i < t1489_n; t1490_i++) {
			SankeyLink link = t1488_l[t1490_i];
			{
				if (link.source == source) {
					break;
				}
				y -= link.width;
			}
		}
		return y;
	}

	static double sourceTop(SankeyNode source, SankeyNode target, double py) {
		double y = target.y0 - ((((target.targetLinks.length - 1).toDouble()) * py) / 2.0);
		List<SankeyLink> t1491_l = target.targetLinks;
		int t1492_n = t1491_l.length;
		for (int t1493_i = 0; t1493_i < t1492_n; t1493_i++) {
			SankeyLink link = t1491_l[t1493_i];
			{
				if (link.source == source) {
					break;
				}
				y += link.width + py;
			}
		}
		List<SankeyLink> t1494_l = source.sourceLinks;
		int t1495_n = t1494_l.length;
		for (int t1496_i = 0; t1496_i < t1495_n; t1496_i++) {
			SankeyLink link = t1494_l[t1496_i];
			{
				if (link.target == target) {
					break;
				}
				y -= link.width;
			}
		}
		return y;
	}

	static void computeLinkBreadths(SankeyGraph graph, LayoutCheck check) {
		List<SankeyNode> t1497_l = graph.nodes;
		int t1498_n = t1497_l.length;
		for (int t1499_i = 0; t1499_i < t1498_n; t1499_i++) {
			SankeyNode node = t1497_l[t1499_i];
			{
				double y0 = node.y0;
				double y1 = y0;
				List<SankeyLink> t1500_l = node.sourceLinks;
				int t1501_n = t1500_l.length;
				for (int t1502_i = 0; t1502_i < t1501_n; t1502_i++) {
					SankeyLink link = t1500_l[t1502_i];
					{
						check.tick();
						link.y0 = y0 + (link.width / 2.0);
						y0 += link.width;
					}
				}
				List<SankeyLink> t1503_l = node.targetLinks;
				int t1504_n = t1503_l.length;
				for (int t1505_i = 0; t1505_i < t1504_n; t1505_i++) {
					SankeyLink link = t1503_l[t1505_i];
					{
						check.tick();
						link.y1 = y1 + (link.width / 2.0);
						y1 += link.width;
					}
				}
			}
		}
	}

	static double ascendingBreadth(SankeyNode a, SankeyNode b) {
		return a.y0 - b.y0;
	}

	static double ascendingSourceBreadth(SankeyLink a, SankeyLink b) {
		return SankeyLayout.or(a.source.y0 - b.source.y0, (a.index - b.index).toDouble());
	}

	static double ascendingTargetBreadth(SankeyLink a, SankeyLink b) {
		return SankeyLayout.or(a.target.y0 - b.target.y0, (a.index - b.index).toDouble());
	}

	static double or(double a, double b) {
		return ((a != 0.0) && (!a.isNaN)) ? a : b;
	}

	static double sumLinkValues(List<SankeyLink> links) {
		double sum = 0.0;
		List<SankeyLink> t1506_l = links;
		int t1507_n = t1506_l.length;
		for (int t1508_i = 0; t1508_i < t1507_n; t1508_i++) {
			SankeyLink link = t1506_l[t1508_i];
			{
				double value = link.value;
				if ((value != 0.0) && (!value.isNaN)) {
					sum += value;
				}
			}
		}
		return sum;
	}

	static double sumNodeValues(List<SankeyNode> nodes) {
		double sum = 0.0;
		List<SankeyNode> t1509_l = nodes;
		int t1510_n = t1509_l.length;
		for (int t1511_i = 0; t1511_i < t1510_n; t1511_i++) {
			SankeyNode node = t1509_l[t1511_i];
			{
				double value = node.value;
				if ((value != 0.0) && (!value.isNaN)) {
					sum += value;
				}
			}
		}
		return sum;
	}
}
