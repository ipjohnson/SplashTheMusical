// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class DreadJoins {

	static int apply(LayoutGraph graph, DreadCheck? check) {
		if (graph == null) {
			throw ArgumentError("ArgumentNullException: graph");
		}
		int t8549_p;
		bool horizontal = ((t8549_p = graph.direction) == 2) || (t8549_p == 3);
		Map<String, List<int>> bundles = <String, List<int>>{};
		List<String> order = <String>[];
		for (int e = 0; e < graph.edges.length; e++) {
			LayoutEdge edge = graph.edges[e];
			int n = edge.points.length;
			if (((((edge.target < 0) || (edge.source == edge.target)) || edge.invisible) || (n < 2)) || DreadJoins.labelled(edge)) {
				continue;
			}
			LayoutPoint port = edge.points[n - 1];
			LayoutPoint before = edge.points[n - 2];
			if (((DreadJoins.across(before, horizontal) - DreadJoins.across(port, horizontal)).abs() > 0.01) || ((DreadJoins.along(before, horizontal) - DreadJoins.along(port, horizontal)).abs() < 0.01)) {
				continue;
			}
			int forward = (DreadJoins.along(port, horizontal) > DreadJoins.along(before, horizontal)) ? 1 : (-1);
			int side = (forward) * (MathRound.roundDouble(DreadJoins.along(port, horizontal) * 10.0).toInt());
			String key = "${edge.target}|${edge.line}|${side}";
			List<List<int>?> list = List<List<int>?>.filled(1, null);
			if (!(dictionaryTryGetValue<String, List<int>>(bundles, key, list, null))) {
				list[0] = <int>[];
				bundles[key] = list[0]!;
				order.add(key);
			}
			list[0]!.add(e);
		}
		int joined = 0;
		List<String> t8550_l = order;
		int t8551_n = t8550_l.length;
		for (int t8552_i = 0; t8552_i < t8551_n; t8552_i++) {
			String key = t8550_l[t8552_i];
			{
				if (check != null) {
					check!.tick();
				}
				List<int> bundle = dictionaryGet<String, List<int>>(bundles, key);
				if ((bundle.length >= 2) && DreadJoins.join(graph, bundle, horizontal)) {
					joined += bundle.length;
				}
			}
		}
		return joined;
	}

	static bool labelled(LayoutEdge edge) {
		List<LayoutLabel> t8553_l = edge.labels;
		int t8554_n = t8553_l.length;
		for (int t8555_i = 0; t8555_i < t8554_n; t8555_i++) {
			LayoutLabel label = t8553_l[t8555_i];
			{
				if (label.width > 0.0) {
					return true;
				}
			}
		}
		return false;
	}

	static double along(LayoutPoint p, bool horizontal) {
		return horizontal ? p.x : p.y;
	}

	static double across(LayoutPoint p, bool horizontal) {
		return horizontal ? p.y : p.x;
	}

	static LayoutPoint point(double along, double across, bool horizontal) {
		return horizontal ? (LayoutPoint.ofDoubleDouble(along, across)) : (LayoutPoint.ofDoubleDouble(across, along));
	}

	static bool join(LayoutGraph graph, List<int> bundle, bool horizontal) {
		int count = bundle.length;
		Int32List keep = Int32List(count);
		Float64List turn = Float64List(count);
		Float64List level = Float64List(count);
		Float64List ports = Float64List(count);
		List<LayoutPoint> first = graph.edges[bundle[0]].points;
		double target = DreadJoins.along(first[first.length - 1], horizontal);
		int forward = (target > DreadJoins.along(first[first.length - 2], horizontal)) ? 1 : (-1);
		for (int i = 0; i < count; i++) {
			List<LayoutPoint> points = graph.edges[bundle[i]].points;
			int n = points.length;
			ports[i] = DreadJoins.across(points[n - 1], horizontal);
			if ((n >= 3) && ((DreadJoins.along(points[n - 3], horizontal) - DreadJoins.along(points[n - 2], horizontal)).abs() < 0.01)) {
				keep[i] = n - 2;
				turn[i] = DreadJoins.along(points[n - 2], horizontal);
				level[i] = DreadJoins.across(points[n - 3], horizontal);
			} else {
				keep[i] = n - 1;
				turn[i] = DreadJoins.along(points[n - 2], horizontal);
				level[i] = DreadJoins.across(points[n - 1], horizontal);
			}
		}
		for (int i = 1; i < count; i++) {
			double at = ports[i];
			int k = i - 1;
			while ((k >= 0) && (ports[k] > at)) {
				ports[k + 1] = ports[k];
				k--;
			}
			ports[k + 1] = at;
		}
		double port = ports[count ~/ 2];
		double innermost = turn[0];
		for (int i = 1; i < count; i++) {
			innermost = (forward > 0) ? math.max(innermost, turn[i]) : math.min(innermost, turn[i]);
		}
		double marker = 0.0;
		List<int> t8556_l = bundle;
		int t8557_n = t8556_l.length;
		for (int t8558_i = 0; t8558_i < t8557_n; t8558_i++) {
			int e = t8556_l[t8558_i];
			{
				marker = math.max(marker, graph.edges[e].targetMarker);
			}
		}
		double least = math.max(10.0, marker + 2.0);
		double room = (target - innermost).abs();
		Float64List candidates = Float64List(3);
		candidates[0] = innermost;
		candidates[1] = target - ((forward.toDouble()) * math.max(least, room / 2.0));
		candidates[2] = target - ((forward.toDouble()) * math.max(least, room * 0.75));
		Float64List t8559_a = candidates;
		int t8560_o = 0;
		int t8561_n = candidates.length;
		for (int t8562_i = 0; t8562_i < t8561_n; t8562_i++) {
			double line = t8559_a[t8560_o + t8562_i];
			{
				if (((forward.toDouble()) * (target - line)) < (least - 0.01)) {
					continue;
				}
				List<List<LayoutPoint>> routes = <List<LayoutPoint>>[];
				bool clear = true;
				for (int i = 0; (i < count) && clear; i++) {
					List<LayoutPoint> points = graph.edges[bundle[i]].points;
					if (((forward.toDouble()) * (line - turn[i])) < (-0.01)) {
						clear = false;
						break;
					}
					List<LayoutPoint> route = <LayoutPoint>[];
					for (int k = 0; k < keep[i]; k++) {
						DreadJoins.add(route, points[k]);
					}
					int from = route.length;
					DreadJoins.add(route, DreadJoins.point(line, level[i], horizontal));
					DreadJoins.add(route, DreadJoins.point(line, port, horizontal));
					DreadJoins.add(route, DreadJoins.point(target, port, horizontal));
					for (int k = math.max(from - 1, 0); ((k + 1) < route.length) && clear; k++) {
						clear = DreadJoins.clear(graph, bundle, route[k], route[k + 1]);
					}
					routes.add(route);
				}
				if (!clear) {
					continue;
				}
				for (int i = 0; i < count; i++) {
					List<LayoutPoint> points = graph.edges[bundle[i]].points;
					points.clear();
					listAddRange(points, routes[i]);
				}
				return true;
			}
		}
		return false;
	}

	static void add(List<LayoutPoint> route, LayoutPoint p) {
		if (((route.length > 0) && ((route[route.length - 1].x - p.x).abs() < 0.01)) && ((route[route.length - 1].y - p.y).abs() < 0.01)) {
			return;
		}
		route.add(p);
	}

	static bool clear(LayoutGraph graph, List<int> bundle, LayoutPoint a, LayoutPoint b) {
		bool upright = (a.x - b.x).abs() < 0.01;
		for (int e = 0; e < graph.edges.length; e++) {
			if (bundle.contains(e)) {
				continue;
			}
			List<LayoutPoint> points = graph.edges[e].points;
			for (int k = 0; (k + 1) < points.length; k++) {
				LayoutPoint c = points[k];
				LayoutPoint d = points[k + 1];
				if (((upright && ((c.x - d.x).abs() < 0.01)) && ((c.x - a.x).abs() < 4.0)) && ((math.min(math.max(a.y, b.y), math.max(c.y, d.y)) - math.max(math.min(a.y, b.y), math.min(c.y, d.y))) > 0.01)) {
					return false;
				}
				if ((((!upright) && ((c.y - d.y).abs() < 0.01)) && ((c.y - a.y).abs() < 4.0)) && ((math.min(math.max(a.x, b.x), math.max(c.x, d.x)) - math.max(math.min(a.x, b.x), math.min(c.x, d.x))) > 0.01)) {
					return false;
				}
			}
		}
		return true;
	}
}
