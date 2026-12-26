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
		List<SankeyNode> t1419_l = graph.nodes;
		int t1420_n = t1419_l.length;
		for (int t1421_i = 0; t1421_i < t1420_n; t1421_i++) {
			SankeyNode node = t1419_l[t1421_i];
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
			List<SankeyNode> t1422_l = current;
			int t1423_n = t1422_l.length;
			for (int t1424_i = 0; t1424_i < t1423_n; t1424_i++) {
				SankeyNode node = t1422_l[t1424_i];
				{
					check.tick();
					node.depth = x;
					List<SankeyLink> t1425_l = node.sourceLinks;
					int t1426_n = t1425_l.length;
					for (int t1427_i = 0; t1427_i < t1426_n; t1427_i++) {
						SankeyLink link = t1425_l[t1427_i];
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
			List<SankeyNode> t1428_d = next;
			List<SankeyNode> t1429_d = current;
			current = t1428_d;
			next = t1429_d;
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
			List<SankeyNode> t1430_l = current;
			int t1431_n = t1430_l.length;
			for (int t1432_i = 0; t1432_i < t1431_n; t1432_i++) {
				SankeyNode node = t1430_l[t1432_i];
				{
					check.tick();
					node.height = x;
					List<SankeyLink> t1433_l = node.targetLinks;
					int t1434_n = t1433_l.length;
					for (int t1435_i = 0; t1435_i < t1434_n; t1435_i++) {
						SankeyLink link = t1433_l[t1435_i];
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
			List<SankeyNode> t1436_d = next;
			List<SankeyNode> t1437_d = current;
			current = t1436_d;
			next = t1437_d;
			next.clear();
		}
	}

	static List<List<SankeyNode>> computeNodeLayers(SankeyGraph graph, SankeyOptions options) {
		List<SankeyNode> nodes = graph.nodes;
		if (nodes.length == 0) {
			throw SankeyException("Invalid array length");
		}
		int x = 0;
		List<SankeyNode> t1438_l = nodes;
		int t1439_n = t1438_l.length;
		for (int t1440_i = 0; t1440_i < t1439_n; t1440_i++) {
			SankeyNode node = t1438_l[t1440_i];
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
		List<SankeyNode> t1441_l = nodes;
		int t1442_n = t1441_l.length;
		for (int t1443_i = 0; t1443_i < t1442_n; t1443_i++) {
			SankeyNode node = t1441_l[t1443_i];
			{
				int i = math.max(0, math.min(x - 1, SankeyLayout.align(options.align, node, x)));
				node.layer = i;
				node.x0 = options.x0 + ((i.toDouble()) * kx);
				node.x1 = node.x0 + options.nodeWidth;
				columns[i].add(node);
			}
		}
		List<List<SankeyNode>> t1444_l = columns;
		int t1445_n = t1444_l.length;
		for (int t1446_i = 0; t1446_i < t1445_n; t1446_i++) {
			List<SankeyNode> column = t1444_l[t1446_i];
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
		List<SankeyLink> t1447_l = node.sourceLinks;
		int t1448_n = t1447_l.length;
		for (int t1449_i = 0; t1449_i < t1448_n; t1449_i++) {
			SankeyLink link = t1447_l[t1449_i];
			{
				min = math.min(min, link.target.depth);
			}
		}
		return min;
	}

	static void computeNodeBreadths(SankeyGraph graph, SankeyOptions options, LayoutCheck check) {
		List<List<SankeyNode>> columns = SankeyLayout.computeNodeLayers(graph, options);
		int longest = 0;
		List<List<SankeyNode>> t1450_l = columns;
		int t1451_n = t1450_l.length;
		for (int t1452_i = 0; t1452_i < t1451_n; t1452_i++) {
			List<SankeyNode> column = t1450_l[t1452_i];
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
		List<List<SankeyNode>> t1453_l = columns;
		int t1454_n = t1453_l.length;
		for (int t1455_i = 0; t1455_i < t1454_n; t1455_i++) {
			List<SankeyNode> column = t1453_l[t1455_i];
			{
				double k = ((options.y1 - options.y0) - (((column.length - 1).toDouble()) * py)) / SankeyLayout.sumNodeValues(column);
				if ((!k.isNaN) && (ky.isNaN || (ky > k))) {
					ky = k;
				}
			}
		}
		List<List<SankeyNode>> t1456_l = columns;
		int t1457_n = t1456_l.length;
		for (int t1458_i = 0; t1458_i < t1457_n; t1458_i++) {
			List<SankeyNode> nodes = t1456_l[t1458_i];
			{
				double y = options.y0;
				List<SankeyNode> t1459_l = nodes;
				int t1460_n = t1459_l.length;
				for (int t1461_i = 0; t1461_i < t1460_n; t1461_i++) {
					SankeyNode node = t1459_l[t1461_i];
					{
						check.tick();
						node.y0 = y;
						node.y1 = y + (node.value * ky);
						y = node.y1 + py;
						List<SankeyLink> t1462_l = node.sourceLinks;
						int t1463_n = t1462_l.length;
						for (int t1464_i = 0; t1464_i < t1463_n; t1464_i++) {
							SankeyLink link = t1462_l[t1464_i];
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
			List<SankeyNode> t1465_l = column;
			int t1466_n = t1465_l.length;
			for (int t1467_i = 0; t1467_i < t1466_n; t1467_i++) {
				SankeyNode target = t1465_l[t1467_i];
				{
					double y = 0.0;
					double w = 0.0;
					List<SankeyLink> t1468_l = target.targetLinks;
					int t1469_n = t1468_l.length;
					for (int t1470_i = 0; t1470_i < t1469_n; t1470_i++) {
						SankeyLink link = t1468_l[t1470_i];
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
			List<SankeyNode> t1471_l = column;
			int t1472_n = t1471_l.length;
			for (int t1473_i = 0; t1473_i < t1472_n; t1473_i++) {
				SankeyNode source = t1471_l[t1473_i];
				{
					double y = 0.0;
					double w = 0.0;
					List<SankeyLink> t1474_l = source.sourceLinks;
					int t1475_n = t1474_l.length;
					for (int t1476_i = 0; t1476_i < t1475_n; t1476_i++) {
						SankeyLink link = t1474_l[t1476_i];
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
		List<SankeyLink> t1477_l = node.targetLinks;
		int t1478_n = t1477_l.length;
		for (int t1479_i = 0; t1479_i < t1478_n; t1479_i++) {
			SankeyLink link = t1477_l[t1479_i];
			{
				check.tick();
				JsSort.sort<SankeyLink>(link.source.sourceLinks, SankeyLayout.ascendingTargetBreadth);
			}
		}
		List<SankeyLink> t1480_l = node.sourceLinks;
		int t1481_n = t1480_l.length;
		for (int t1482_i = 0; t1482_i < t1481_n; t1482_i++) {
			SankeyLink link = t1480_l[t1482_i];
			{
				check.tick();
				JsSort.sort<SankeyLink>(link.target.targetLinks, SankeyLayout.ascendingSourceBreadth);
			}
		}
	}

	static void reorderLinks(List<SankeyNode> nodes, LayoutCheck check) {
		List<SankeyNode> t1483_l = nodes;
		int t1484_n = t1483_l.length;
		for (int t1485_i = 0; t1485_i < t1484_n; t1485_i++) {
			SankeyNode node = t1483_l[t1485_i];
			{
				check.tick();
				JsSort.sort<SankeyLink>(node.sourceLinks, SankeyLayout.ascendingTargetBreadth);
				JsSort.sort<SankeyLink>(node.targetLinks, SankeyLayout.ascendingSourceBreadth);
			}
		}
	}

	static double targetTop(SankeyNode source, SankeyNode target, double py) {
		double y = source.y0 - ((((source.sourceLinks.length - 1).toDouble()) * py) / 2.0);
		List<SankeyLink> t1486_l = source.sourceLinks;
		int t1487_n = t1486_l.length;
		for (int t1488_i = 0; t1488_i < t1487_n; t1488_i++) {
			SankeyLink link = t1486_l[t1488_i];
			{
				if (link.target == target) {
					break;
				}
				y += link.width + py;
			}
		}
		List<SankeyLink> t1489_l = target.targetLinks;
		int t1490_n = t1489_l.length;
		for (int t1491_i = 0; t1491_i < t1490_n; t1491_i++) {
			SankeyLink link = t1489_l[t1491_i];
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
		List<SankeyLink> t1492_l = target.targetLinks;
		int t1493_n = t1492_l.length;
		for (int t1494_i = 0; t1494_i < t1493_n; t1494_i++) {
			SankeyLink link = t1492_l[t1494_i];
			{
				if (link.source == source) {
					break;
				}
				y += link.width + py;
			}
		}
		List<SankeyLink> t1495_l = source.sourceLinks;
		int t1496_n = t1495_l.length;
		for (int t1497_i = 0; t1497_i < t1496_n; t1497_i++) {
			SankeyLink link = t1495_l[t1497_i];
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
		List<SankeyNode> t1498_l = graph.nodes;
		int t1499_n = t1498_l.length;
		for (int t1500_i = 0; t1500_i < t1499_n; t1500_i++) {
			SankeyNode node = t1498_l[t1500_i];
			{
				double y0 = node.y0;
				double y1 = y0;
				List<SankeyLink> t1501_l = node.sourceLinks;
				int t1502_n = t1501_l.length;
				for (int t1503_i = 0; t1503_i < t1502_n; t1503_i++) {
					SankeyLink link = t1501_l[t1503_i];
					{
						check.tick();
						link.y0 = y0 + (link.width / 2.0);
						y0 += link.width;
					}
				}
				List<SankeyLink> t1504_l = node.targetLinks;
				int t1505_n = t1504_l.length;
				for (int t1506_i = 0; t1506_i < t1505_n; t1506_i++) {
					SankeyLink link = t1504_l[t1506_i];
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
		List<SankeyLink> t1507_l = links;
		int t1508_n = t1507_l.length;
		for (int t1509_i = 0; t1509_i < t1508_n; t1509_i++) {
			SankeyLink link = t1507_l[t1509_i];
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
		List<SankeyNode> t1510_l = nodes;
		int t1511_n = t1510_l.length;
		for (int t1512_i = 0; t1512_i < t1511_n; t1512_i++) {
			SankeyNode node = t1510_l[t1512_i];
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
