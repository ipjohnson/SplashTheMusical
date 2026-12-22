// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class DagreLayout {

	static LayoutGraph buildLayoutGraph(DagreInput input, UniqueIds? ids, LayoutCheck? check, DagreScratch? scratch) {
		LayoutGraph g = DagreLayout.startLayoutGraph(input.options, ids, check, scratch);
		List<DagreNodeInput> t321_l = input.nodes;
		int t322_n = t321_l.length;
		for (int t323_i = 0; t323_i < t322_n; t323_i++) {
			DagreNodeInput node = t321_l[t323_i];
			{
				g.check.tick();
				DagreLayout.addNode(g, node.id, node.parent, node.width, node.height);
			}
		}
		List<DagreEdgeInput> t324_l = input.edges;
		int t325_n = t324_l.length;
		for (int t326_i = 0; t326_i < t325_n; t326_i++) {
			DagreEdgeInput edge = t324_l[t326_i];
			{
				g.check.tick();
				DagreLayout.addEdge(g, g.ensureNode(edge.v), g.ensureNode(edge.w), edge.name, edge.minLen, edge.weight, edge.width, edge.height, edge.labelOffset, edge.labelPos);
			}
		}
		return g;
	}

	static LayoutGraph startLayoutGraph(DagreOptions options, UniqueIds? ids, LayoutCheck? check, DagreScratch? scratch) {
		GraphLabel label = GraphLabel();
		label.rankDir = options.rankDir ?? "tb";
		label.nodeSep = options.nodeSep ?? 50.0;
		label.edgeSep = options.edgeSep ?? 20.0;
		label.rankSep = options.rankSep ?? 50.0;
		label.marginX = options.marginX;
		label.marginY = options.marginY;
		label.align = options.align;
		label.acyclicer = options.acyclicer;
		label.ranker = options.ranker;
		scratch = scratch ?? DagreScratch.unpooled();
		scratch!.start();
		LayoutGraph g = scratch!.layoutGraph(label, ids ?? scratch!.ids(), true, true, check ?? LayoutCheck.none);
		g.check.now();
		return g;
	}

	static int addNode(LayoutGraph g, String id, String? parent, double width, double height) {
		LayoutNode t327_new = LayoutNode();
		t327_new.width = width;
		t327_new.height = height;
		int v = g.setNode(id, t327_new);
		g.setParent(v, (parent == null) ? (-1) : g.ensureNode(parent!));
		return v;
	}

	static void addEdge(LayoutGraph g, int v, int w, String? name, double minLen, double weight, double width, double height, double labelOffset, String labelPos) {
		LayoutEdge t328_new = LayoutEdge();
		t328_new.minLen = minLen;
		t328_new.weight = weight;
		t328_new.width = width;
		t328_new.height = height;
		t328_new.labelOffset = labelOffset;
		t328_new.labelPos = labelPos;
		g.setEdgeIntIntTEdgeString(v, w, t328_new, name);
	}

	static LayoutGraph runDagreInputLayoutCheckDagreScratch(DagreInput input, LayoutCheck? check, DagreScratch? scratch) {
		return DagreLayout.runLayoutGraph(DagreLayout.buildLayoutGraph(input, null, check, scratch));
	}

	static LayoutGraph runLayoutGraph(LayoutGraph g) {
		DagreLayout.runRankPhases(g);
		DagreLayout.runOrderPhases(g);
		DagreLayout.runPositionPhases(g);
		return g;
	}

	static void runRankPhases(LayoutGraph g) {
		LayoutCheck check = g.check;
		DagreLayout.makeSpaceForEdgeLabels(g);
		DagreLayout.removeSelfEdges(g);
		Acyclic.run(g);
		check.now();
		NestingGraph.run(g);
		check.now();
		Rank.run(Util.asNonCompoundGraph(g));
		check.now();
		DagreLayout.injectEdgeLabelProxies(g);
		Util.removeEmptyRanks(g);
		NestingGraph.cleanup(g);
		Util.normalizeRanks(g);
		DagreLayout.assignRankMinMax(g);
		DagreLayout.removeEdgeLabelProxies(g);
		check.now();
	}

	static void runOrderPhases(LayoutGraph g) {
		LayoutCheck check = g.check;
		Normalize.run(g);
		ParentDummyChains.run(g);
		BorderSegments.add(g);
		check.nodesAfterNormalize(g.nodeCount);
		check.now();
		Order.run(g);
		check.now();
	}

	static void runPositionPhases(LayoutGraph g) {
		LayoutCheck check = g.check;
		DagreLayout.insertSelfEdges(g);
		CoordinateSystem.adjust(g);
		check.now();
		Position.run(g);
		check.now();
		DagreLayout.positionSelfEdges(g);
		DagreLayout.removeBorderNodes(g);
		Normalize.undo(g);
		DagreLayout.fixupEdgeLabelCoords(g);
		CoordinateSystem.undo(g);
		DagreLayout.translateGraph(g);
		DagreLayout.assignNodeIntersects(g);
		DagreLayout.reversePointsForReversedEdges(g);
		Acyclic.undo(g);
		check.now();
	}

	static void makeSpaceForEdgeLabels(LayoutGraph g) {
		GraphLabel graph = g.label;
		graph.rankSep /= 2.0;
		Int32List t329_a = g.edges();
		int t330_o = 0;
		int t331_n = t329_a.length;
		for (int t332_i = 0; t332_i < t331_n; t332_i++) {
			int e = t329_a[t330_o + t332_i];
			{
				g.check.tick();
				LayoutEdge edge = g.edge(e);
				edge.minLen *= 2.0;
				String t333_p;
				if (!(((t333_p = edge.labelPos) == "c") || (t333_p == "C"))) {
					String t334_p;
					if (((t334_p = graph.rankDir) == "TB") || (t334_p == "BT")) {
						edge.width += edge.labelOffset;
					} else {
						edge.height += edge.labelOffset;
					}
				}
			}
		}
	}

	static void removeSelfEdges(LayoutGraph g) {
		Int32List t335_a = g.edges();
		int t336_o = 0;
		int t337_n = t335_a.length;
		for (int t338_i = 0; t338_i < t337_n; t338_i++) {
			int e = t335_a[t336_o + t338_i];
			{
				g.check.tick();
				int v = g.edgeV(e);
				if (v == g.edgeW(e)) {
					LayoutNode node = g.node(v);
					(node.selfEdges = node.selfEdges ?? (<SelfEdge>[])).add(SelfEdge(v, v, g.edgeName(e), g.edge(e)));
					g.removeEdge(e);
				}
			}
		}
	}

	static void injectEdgeLabelProxies(LayoutGraph g) {
		Int32List t339_a = g.edges();
		int t340_o = 0;
		int t341_n = t339_a.length;
		for (int t342_i = 0; t342_i < t341_n; t342_i++) {
			int e = t339_a[t340_o + t342_i];
			{
				g.check.tick();
				LayoutEdge edge = g.edge(e);
				if (DagreLayout.isTruthy(edge.width) && DagreLayout.isTruthy(edge.height)) {
					LayoutNode v = g.node(g.edgeV(e));
					LayoutNode w = g.node(g.edgeW(e));
					LayoutNode label = LayoutNode();
					label.rank = ((w.rank - v.rank) / 2.0) + v.rank;
					label.proxyEdge = e;
					Util.addDummyNode(g, "edge-proxy", label, "_ep");
				}
			}
		}
	}

	static void assignRankMinMax(LayoutGraph g) {
		double maxRank = 0.0;
		Int32List t343_a = g.nodes();
		int t344_o = 0;
		int t345_n = t343_a.length;
		for (int t346_i = 0; t346_i < t345_n; t346_i++) {
			int v = t343_a[t344_o + t346_i];
			{
				g.check.tick();
				LayoutNode node = g.node(v);
				if (node.borderTop >= 0) {
					node.minRank = g.node(node.borderTop).rank;
					node.maxRank = g.node(node.borderBottom).rank;
					maxRank = double.nan;
				}
			}
		}
		g.label.maxRank = maxRank;
	}

	static void removeEdgeLabelProxies(LayoutGraph g) {
		Int32List t347_a = g.nodes();
		int t348_o = 0;
		int t349_n = t347_a.length;
		for (int t350_i = 0; t350_i < t349_n; t350_i++) {
			int v = t347_a[t348_o + t350_i];
			{
				g.check.tick();
				LayoutNode node = g.node(v);
				if (node.dummy == "edge-proxy") {
					g.edge(node.proxyEdge).labelRank = node.rank;
					g.removeNode(v);
				}
			}
		}
	}

	static void insertSelfEdges(LayoutGraph g) {
		List<Int32List?> layering = Util.buildLayerMatrix(g, g.scratch.takeMatrix());
		List<Int32List?> t351_a = layering;
		int t352_o = 0;
		int t353_n = layering.length;
		for (int t354_i = 0; t354_i < t353_n; t354_i++) {
			Int32List layer = t351_a[t352_o + t354_i]!;
			{
				int orderShift = 0;
				for (int i = 0; i < layer.length; i++) {
					g.check.tick();
					if (layer[i] < 0) {
						continue;
					}
					LayoutNode node = g.node(layer[i]);
					node.order = i + orderShift;
					List<SelfEdge>? selfEdges = null;
					if ((selfEdges = node.selfEdges) != null) {
						List<SelfEdge> t356_l = selfEdges!;
						int t357_n = t356_l.length;
						for (int t358_i = 0; t358_i < t357_n; t358_i++) {
							SelfEdge selfEdge = t356_l[t358_i];
							{
								LayoutNode attrs = LayoutNode();
								attrs.width = selfEdge.label.width;
								attrs.height = selfEdge.label.height;
								attrs.rank = node.rank;
								attrs.order = i + (++orderShift);
								attrs.selfEdge = selfEdge;
								Util.addDummyNode(g, "selfedge", attrs, "_se");
							}
						}
						node.selfEdges = null;
					}
				}
			}
		}
		g.scratch.giveMatrix(layering);
	}

	static void positionSelfEdges(LayoutGraph g) {
		Int32List t359_a = g.nodes();
		int t360_o = 0;
		int t361_n = t359_a.length;
		for (int t362_i = 0; t362_i < t361_n; t362_i++) {
			int v = t359_a[t360_o + t362_i];
			{
				g.check.tick();
				LayoutNode node = g.node(v);
				if (node.dummy != "selfedge") {
					continue;
				}
				SelfEdge selfEdge = node.selfEdge!;
				LayoutNode selfNode = g.node(selfEdge.v);
				double x = selfNode.x + (selfNode.width / 2.0);
				double y = selfNode.y;
				double dx = node.x - x;
				double dy = selfNode.height / 2.0;
				g.setEdgeIntIntTEdgeString(selfEdge.v, selfEdge.w, selfEdge.label, selfEdge.name);
				g.removeNode(v);
				selfEdge.label.points = <PathPoint>[PathPoint.ofDoubleDouble(x + ((2.0 * dx) / 3.0), y - dy), PathPoint.ofDoubleDouble(x + ((5.0 * dx) / 6.0), y - dy), PathPoint.ofDoubleDouble(x + dx, y), PathPoint.ofDoubleDouble(x + ((5.0 * dx) / 6.0), y + dy), PathPoint.ofDoubleDouble(x + ((2.0 * dx) / 3.0), y + dy)];
				selfEdge.label.hasPosition = true;
				selfEdge.label.x = node.x;
				selfEdge.label.y = node.y;
			}
		}
	}

	static void removeBorderNodes(LayoutGraph g) {
		Int32List t363_a = g.nodes();
		int t364_o = 0;
		int t365_n = t363_a.length;
		for (int t366_i = 0; t366_i < t365_n; t366_i++) {
			int v = t363_a[t364_o + t366_i];
			{
				g.check.tick();
				if (!g.hasChildren(v)) {
					continue;
				}
				LayoutNode node = g.node(v);
				LayoutNode t = g.node(node.borderTop);
				LayoutNode b = g.node(node.borderBottom);
				LayoutNode l = g.node(node.borderLeft![node.borderLeft!.length - 1]);
				LayoutNode r = g.node(node.borderRight![node.borderRight!.length - 1]);
				node.width = (r.x - l.x).abs();
				node.height = (b.y - t.y).abs();
				node.x = l.x + (node.width / 2.0);
				node.y = t.y + (node.height / 2.0);
			}
		}
		Int32List t367_a = g.nodes();
		int t368_o = 0;
		int t369_n = t367_a.length;
		for (int t370_i = 0; t370_i < t369_n; t370_i++) {
			int v = t367_a[t368_o + t370_i];
			{
				g.check.tick();
				if (g.node(v).dummy == "border") {
					g.removeNode(v);
				}
			}
		}
	}

	static void fixupEdgeLabelCoords(LayoutGraph g) {
		Int32List t371_a = g.edges();
		int t372_o = 0;
		int t373_n = t371_a.length;
		for (int t374_i = 0; t374_i < t373_n; t374_i++) {
			int e = t371_a[t372_o + t374_i];
			{
				g.check.tick();
				LayoutEdge edge = g.edge(e);
				if (!edge.hasPosition) {
					continue;
				}
				String t375_p;
				if (((t375_p = edge.labelPos) == "l") || (t375_p == "r")) {
					edge.width -= edge.labelOffset;
				}
				String t376_s = edge.labelPos;
				if (t376_s == "l") {
					edge.x -= (edge.width / 2.0) + edge.labelOffset;
				} else if (t376_s == "r") {
					edge.x += (edge.width / 2.0) + edge.labelOffset;
				}
			}
		}
	}

	static void translateGraph(LayoutGraph g) {
		double minX = double.infinity;
		double maxX = 0.0;
		double minY = double.infinity;
		double maxY = 0.0;
		void getExtremes(double x, double y, double w, double h) {
			minX = math.min(minX, x - (w / 2.0));
			maxX = math.max(maxX, x + (w / 2.0));
			minY = math.min(minY, y - (h / 2.0));
			maxY = math.max(maxY, y + (h / 2.0));
		}
		GraphLabel graphLabel = g.label;
		double marginX = DagreLayout.orZero(graphLabel.marginX);
		double marginY = DagreLayout.orZero(graphLabel.marginY);
		Int32List t377_a = g.nodes();
		int t378_o = 0;
		int t379_n = t377_a.length;
		for (int t380_i = 0; t380_i < t379_n; t380_i++) {
			int v = t377_a[t378_o + t380_i];
			{
				g.check.tick();
				LayoutNode node = g.node(v);
				getExtremes(node.x, node.y, node.width, node.height);
			}
		}
		Int32List t381_a = g.edges();
		int t382_o = 0;
		int t383_n = t381_a.length;
		for (int t384_i = 0; t384_i < t383_n; t384_i++) {
			int e = t381_a[t382_o + t384_i];
			{
				g.check.tick();
				LayoutEdge edge = g.edge(e);
				if (edge.hasPosition) {
					getExtremes(edge.x, edge.y, edge.width, edge.height);
				}
			}
		}
		minX -= marginX;
		minY -= marginY;
		Int32List t385_a = g.nodes();
		int t386_o = 0;
		int t387_n = t385_a.length;
		for (int t388_i = 0; t388_i < t387_n; t388_i++) {
			int v = t385_a[t386_o + t388_i];
			{
				g.check.tick();
				LayoutNode node = g.node(v);
				node.x -= minX;
				node.y -= minY;
			}
		}
		Int32List t389_a = g.edges();
		int t390_o = 0;
		int t391_n = t389_a.length;
		for (int t392_i = 0; t392_i < t391_n; t392_i++) {
			int e = t389_a[t390_o + t392_i];
			{
				g.check.tick();
				LayoutEdge edge = g.edge(e);
				List<PathPoint>? points = null;
				if ((points = edge.points) != null) {
					for (int i = 0; i < points!.length; i++) {
						points![i] = PathPoint.ofDoubleDouble(points![i].x - minX, points![i].y - minY);
					}
				}
				if (edge.hasPosition) {
					edge.x -= minX;
					edge.y -= minY;
				}
			}
		}
		graphLabel.width = (maxX - minX) + marginX;
		graphLabel.height = (maxY - minY) + marginY;
	}

	static void assignNodeIntersects(LayoutGraph g) {
		Int32List t394_a = g.edges();
		int t395_o = 0;
		int t396_n = t394_a.length;
		for (int t397_i = 0; t397_i < t396_n; t397_i++) {
			int e = t394_a[t395_o + t397_i];
			{
				g.check.tick();
				LayoutEdge edge = g.edge(e);
				LayoutNode nodeV = g.node(g.edgeV(e));
				LayoutNode nodeW = g.node(g.edgeW(e));
				PathPoint p1 = PathPoint.ofDoubleDouble(nodeW.x, nodeW.y);
				PathPoint p2 = PathPoint.ofDoubleDouble(nodeV.x, nodeV.y);
				List<PathPoint>? points = null;
				if ((points = edge.points) == null) {
					points = <PathPoint>[];
					edge.points = points!;
				} else {
					p1 = points![0];
					p2 = points![points!.length - 1];
				}
				points!.insert(0, Util.intersectRect(nodeV, p1));
				points!.add(Util.intersectRect(nodeW, p2));
			}
		}
	}

	static void reversePointsForReversedEdges(LayoutGraph g) {
		Int32List t399_a = g.edges();
		int t400_o = 0;
		int t401_n = t399_a.length;
		for (int t402_i = 0; t402_i < t401_n; t402_i++) {
			int e = t399_a[t400_o + t402_i];
			{
				g.check.tick();
				LayoutEdge edge = g.edge(e);
				if (edge.reversed) {
					listReverse(edge.points!);
				}
			}
		}
	}

	static double orZero(double? value) {
		return ((value != null) && (!value!.isNaN)) ? value! : 0.0;
	}

	static bool isTruthy(double value) {
		return (value != 0.0) && (!value.isNaN);
	}
}
