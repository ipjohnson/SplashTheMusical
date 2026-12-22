// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class CoordinateSystem {

	static void adjust(LayoutGraph g) {
		String rankDir = InvariantCase.toLowerInvariantString(g.label.rankDir);
		if ((rankDir == "lr") || (rankDir == "rl")) {
			CoordinateSystem.swapWidthHeight(g);
		}
	}

	static void undo(LayoutGraph g) {
		String rankDir = InvariantCase.toLowerInvariantString(g.label.rankDir);
		if ((rankDir == "bt") || (rankDir == "rl")) {
			CoordinateSystem.reverseY(g);
		}
		if ((rankDir == "lr") || (rankDir == "rl")) {
			CoordinateSystem.swapXY(g);
			CoordinateSystem.swapWidthHeight(g);
		}
	}

	static void swapWidthHeight(LayoutGraph g) {
		Int32List t287_a = g.nodes();
		int t288_o = 0;
		int t289_n = t287_a.length;
		for (int t290_i = 0; t290_i < t289_n; t290_i++) {
			int v = t287_a[t288_o + t290_i];
			{
				g.check.tick();
				LayoutNode node = g.node(v);
				double t291_d = node.height;
				double t292_d = node.width;
				node.width = t291_d;
				node.height = t292_d;
			}
		}
		Int32List t293_a = g.edges();
		int t294_o = 0;
		int t295_n = t293_a.length;
		for (int t296_i = 0; t296_i < t295_n; t296_i++) {
			int e = t293_a[t294_o + t296_i];
			{
				g.check.tick();
				LayoutEdge edge = g.edge(e);
				double t297_d = edge.height;
				double t298_d = edge.width;
				edge.width = t297_d;
				edge.height = t298_d;
			}
		}
	}

	static void reverseY(LayoutGraph g) {
		Int32List t299_a = g.nodes();
		int t300_o = 0;
		int t301_n = t299_a.length;
		for (int t302_i = 0; t302_i < t301_n; t302_i++) {
			int v = t299_a[t300_o + t302_i];
			{
				g.check.tick();
				LayoutNode node = g.node(v);
				node.y = -node.y;
			}
		}
		Int32List t303_a = g.edges();
		int t304_o = 0;
		int t305_n = t303_a.length;
		for (int t306_i = 0; t306_i < t305_n; t306_i++) {
			int e = t303_a[t304_o + t306_i];
			{
				g.check.tick();
				LayoutEdge edge = g.edge(e);
				List<PathPoint>? points = null;
				if ((points = edge.points) != null) {
					for (int i = 0; i < points!.length; i++) {
						points![i] = PathPoint.ofDoubleDouble(points![i].x, -points![i].y);
					}
				}
				if (edge.hasPosition) {
					edge.y = -edge.y;
				}
			}
		}
	}

	static void swapXY(LayoutGraph g) {
		Int32List t308_a = g.nodes();
		int t309_o = 0;
		int t310_n = t308_a.length;
		for (int t311_i = 0; t311_i < t310_n; t311_i++) {
			int v = t308_a[t309_o + t311_i];
			{
				g.check.tick();
				LayoutNode node = g.node(v);
				double t312_d = node.y;
				double t313_d = node.x;
				node.x = t312_d;
				node.y = t313_d;
			}
		}
		Int32List t314_a = g.edges();
		int t315_o = 0;
		int t316_n = t314_a.length;
		for (int t317_i = 0; t317_i < t316_n; t317_i++) {
			int e = t314_a[t315_o + t317_i];
			{
				g.check.tick();
				LayoutEdge edge = g.edge(e);
				List<PathPoint>? points = null;
				if ((points = edge.points) != null) {
					for (int i = 0; i < points!.length; i++) {
						points![i] = PathPoint.ofDoubleDouble(points![i].y, points![i].x);
					}
				}
				if (edge.hasPosition) {
					double t319_d = edge.y;
					double t320_d = edge.x;
					edge.x = t319_d;
					edge.y = t320_d;
				}
			}
		}
	}
}
