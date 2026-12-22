// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class DreadSlides {

	static void run(DreadInput input, DreadScratch scratch, DreadResult result, DreadOptions options) {
		scratch.slideTries = 0;
		scratch.slideWork = 0;
		scratch.slideMoves = 0;
		int limit = options.work(scratch.itemCount);
		int tries = options.tries(scratch.itemCount);
		int routes = 0;
		int longest = 0;
		for (int e = 0; e < input.edgeCount; e++) {
			scratch.check.tick();
			if (result.routeLength[e] > 0) {
				routes++;
				longest = math.max(longest, result.routeLength[e]);
			}
		}
		scratch.slideRoute = DreadScratch.ints(scratch.slideRoute, routes);
		scratch.slideBox = DreadScratch.doubles(scratch.slideBox, 4 * routes);
		scratch.slideStale = DreadScratch.bools(scratch.slideStale, routes);
		scratch.slideTargets = DreadScratch.doubles(scratch.slideTargets, 4096);
		scratch.slideMoved = DreadScratch.doubles(scratch.slideMoved, 2 * longest);
		scratch.slideSimple = DreadScratch.doubles(scratch.slideSimple, 2 * longest);
		scratch.slideRouteCount = routes;
		int r0 = 0;
		for (int e = 0; e < input.edgeCount; e++) {
			scratch.check.tick();
			if (result.routeLength[e] > 0) {
				scratch.slideRoute[r0++] = e;
			}
		}
		for (int r = 0; r < routes; r++) {
			scratch.check.tick();
			DreadSlides.box(scratch, result, r);
			scratch.slideStale[r] = true;
		}
		DreadSlides.forget(scratch);
		for (int round = 0; round < 200; round++) {
			bool changed = false;
			for (int r = 0; r < routes; r++) {
				scratch.check.tick();
				if (!scratch.slideStale[r]) {
					continue;
				}
				while (((scratch.slideTries < tries) && (scratch.slideWork < limit)) && DreadSlides.tryRoute(input, scratch, result, r)) {
					changed = true;
					scratch.slideMoves++;
				}
				scratch.slideStale[r] = false;
			}
			if (!changed) {
				break;
			}
		}
	}

	static bool tryRoute(DreadInput input, DreadScratch scratch, DreadResult result, int r) {
		scratch.slideTries++;
		int edge = scratch.slideRoute[r];
		if ((input.edgeSource[edge] == input.edgeTarget[edge]) || scratch.edgeJoined[edge]) {
			return false;
		}
		double pitch = input.pitch;
		Float64List points = result.points;
		int start = 2 * result.routeStart[edge];
		int count = result.routeLength[edge];
		int before = -1;
		double length = DreadSlides.length(points, start, count);
		int label = (edge * 3) + 0;
		int head = (edge * 3) + 1;
		int tail = (edge * 3) + 2;
		Float64List targets = scratch.slideTargets;
		Float64List moved = scratch.slideMoved;
		Float64List simple = scratch.slideSimple;
		DreadSlides.forget(scratch);
		for (int i = 1; (i + 2) < count; i++) {
			double px = points[start + (2 * i)];
			double py = points[(start + (2 * i)) + 1];
			bool horizontal = (py - points[(start + (2 * i)) + 3]).abs() < 0.01;
			double at = horizontal ? py : px;
			double previous = horizontal ? points[(start + (2 * i)) - 1] : points[(start + (2 * i)) - 2];
			double next = horizontal ? points[(start + (2 * i)) + 5] : points[(start + (2 * i)) + 4];
			int targetCount = 0;
			if (((previous - at) * (next - at)) > 0.0) {
				double nearer = ((previous - at).abs() <= (next - at).abs()) ? previous : next;
				for (double t = nearer; ((t - at).abs() > (pitch / 2.0)) && (targetCount < 4096); t += ((at - nearer).sign.toInt().toDouble()) * pitch) {
					targets[targetCount++] = t;
				}
			} else {
				targets[targetCount++] = previous;
				targets[targetCount++] = next;
			}
			for (int k = 0; k < targetCount; k++) {
				double target = targets[k];
				double room = 14.0;
				if (((i + 2) == (count - 1)) && result.labelPlaced[label]) {
					bool lastHorizontal = (points[(start + (2 * count)) - 3] - points[(start + (2 * count)) - 1]).abs() < 0.01;
					room = math.max(14.0, ((lastHorizontal ? input.labelWidth[label] : input.labelHeight[label]) + 16.0) + input.edgeTargetMarker[edge]);
				}
				if (((i + 2) == (count - 1)) && result.labelPlaced[head]) {
					bool lastHorizontal = (points[(start + (2 * count)) - 3] - points[(start + (2 * count)) - 1]).abs() < 0.01;
					room = math.max(room, ((lastHorizontal ? input.labelWidth[head] : input.labelHeight[head]) + 16.0) + input.edgeTargetMarker[edge]);
				}
				double firstRoom = 14.0;
				if ((i == 1) && result.labelPlaced[tail]) {
					bool firstHorizontal = (points[start + 1] - points[start + 3]).abs() < 0.01;
					firstRoom = math.max(14.0, (((firstHorizontal ? input.labelWidth[tail] : input.labelHeight[tail]) + 16.0) + 10.0) + input.edgeSourceMarker[edge]);
				}
				if (((i == 1) && ((target - previous).abs() < firstRoom)) || (((i + 2) == (count - 1)) && ((target - next).abs() < room))) {
					continue;
				}
				moved.setRange(0, 2 * count, points, start);
				if (horizontal) {
					moved[(2 * i) + 1] = target;
					moved[(2 * i) + 3] = target;
				} else {
					moved[2 * i] = target;
					moved[(2 * i) + 2] = target;
				}
				int kept = DreadSlides.simplify(moved, count, simple);
				if ((kept < 2) || ((kept >= count) && (DreadSlides.length(simple, 0, kept) > (length - 0.5)))) {
					continue;
				}
				bool clear = true;
				for (int s = 0; clear && ((s + 1) < kept); s++) {
					double ax = simple[2 * s];
					double ay = simple[(2 * s) + 1];
					double bx = simple[(2 * s) + 2];
					double by = simple[(2 * s) + 3];
					bool end = (s == 0) || ((s + 2) == kept);
					int found = DreadSlides.recall(scratch, ax, ay, bx, by, end);
					if (found >= 0) {
						clear = found == 1;
					} else {
						clear = DreadSlides.clear(input, scratch, result, r, ax, ay, bx, by, end);
						DreadSlides.remember(scratch, ax, ay, bx, by, end, clear);
					}
				}
				if (!clear) {
					continue;
				}
				if (before < 0) {
					before = DreadSlides.crossings(scratch, result, r, points, start, count);
				}
				if (DreadSlides.crossings(scratch, result, r, simple, 0, kept) > before) {
					continue;
				}
				Float64List box = scratch.slideBox;
				double wasMinX = box[4 * r];
				double wasMinY = box[(4 * r) + 1];
				double wasMaxX = box[(4 * r) + 2];
				double wasMaxY = box[(4 * r) + 3];
				result.replaceRoute(edge, simple, kept);
				DreadSlides.box(scratch, result, r);
				double nowMinX = box[4 * r];
				double nowMinY = box[(4 * r) + 1];
				double nowMaxX = box[(4 * r) + 2];
				double nowMaxY = box[(4 * r) + 3];
				for (int o = 0; o < scratch.slideRouteCount; o++) {
					scratch.check.tick();
					double minX = box[4 * o];
					double minY = box[(4 * o) + 1];
					double maxX = box[(4 * o) + 2];
					double maxY = box[(4 * o) + 3];
					bool nearWas = ((((maxX + pitch) >= wasMinX) && ((minX - pitch) <= wasMaxX)) && ((maxY + pitch) >= wasMinY)) && ((minY - pitch) <= wasMaxY);
					bool nearNow = ((((maxX + pitch) >= nowMinX) && ((minX - pitch) <= nowMaxX)) && ((maxY + pitch) >= nowMinY)) && ((minY - pitch) <= nowMaxY);
					scratch.slideStale[o] = (scratch.slideStale[o] || nearWas) || nearNow;
				}
				return true;
			}
		}
		return false;
	}

	static bool clear(DreadInput input, DreadScratch scratch, DreadResult result, int r, double ax, double ay, double bx, double by, bool end) {
		int edge = scratch.slideRoute[r];
		int from = input.edgeSource[edge];
		int to = input.edgeTarget[edge];
		for (int v = 0; v < input.nodeCount; v++) {
			scratch.check.tick();
			if (end && ((v == from) || (v == to))) {
				continue;
			}
			if (DreadSlides.hitsBox(ax, ay, bx, by, result.nodeX[v], result.nodeY[v], result.nodeWidth[v], result.nodeHeight[v], 8.0)) {
				return false;
			}
		}
		for (int o = 0; o < scratch.slideRouteCount; o++) {
			scratch.check.tick();
			int other = scratch.slideRoute[o];
			if (other == edge) {
				continue;
			}
			for (int slot = 0; slot < 3; slot++) {
				int label = (other * 3) + slot;
				if (result.labelPlaced[label] && DreadSlides.hitsBox(ax, ay, bx, by, result.labelX[label], result.labelY[label], input.labelWidth[label], input.labelHeight[label], 3.0)) {
					return false;
				}
			}
		}
		for (int g = 0; g < input.groupCount; g++) {
			scratch.check.tick();
			if (((result.groupFramed[g] && (!DreadSlides.inFrame(result, from, g))) && (!DreadSlides.inFrame(result, to, g))) && DreadSlides.hitsBox(ax, ay, bx, by, result.groupLeft[g] + (result.groupWidth[g] / 2.0), result.groupTop[g] + (result.groupHeight[g] / 2.0), result.groupWidth[g], result.groupHeight[g], 0.0)) {
				return false;
			}
		}
		double pitch = input.pitch;
		bool horizontal = (ay - by).abs() < 0.01;
		Float64List points = result.points;
		for (int o = 0; o < scratch.slideRouteCount; o++) {
			scratch.check.tick();
			if ((o == r) || (!DreadSlides.near(scratch, o, ax, ay, bx, by, pitch))) {
				continue;
			}
			int otherEdge = scratch.slideRoute[o];
			int start = 2 * result.routeStart[otherEdge];
			int count = result.routeLength[otherEdge];
			scratch.slideWork += count;
			for (int i = 0; (i + 1) < count; i++) {
				double cx = points[start + (2 * i)];
				double cy = points[(start + (2 * i)) + 1];
				double dx = points[(start + (2 * i)) + 2];
				double dy = points[(start + (2 * i)) + 3];
				if (((cy - dy).abs() < 0.01) != horizontal) {
					continue;
				}
				double apart = horizontal ? (cy - ay).abs() : (cx - ax).abs();
				double overlap = horizontal ? (math.min(math.max(ax, bx), math.max(cx, dx)) - math.max(math.min(ax, bx), math.min(cx, dx))) : (math.min(math.max(ay, by), math.max(cy, dy)) - math.max(math.min(ay, by), math.min(cy, dy)));
				if ((apart < (pitch - 0.01)) && (overlap > ((-pitch) / 2.0))) {
					return false;
				}
			}
		}
		return true;
	}

	static int crossings(DreadScratch scratch, DreadResult result, int r, Float64List of, int start, int count) {
		int crossings = 0;
		Float64List points = result.points;
		for (int i = 0; (i + 1) < count; i++) {
			double ax = of[start + (2 * i)];
			double ay = of[(start + (2 * i)) + 1];
			double bx = of[(start + (2 * i)) + 2];
			double by = of[(start + (2 * i)) + 3];
			bool horizontal = (ay - by).abs() < 0.01;
			for (int o = 0; o < scratch.slideRouteCount; o++) {
				scratch.check.tick();
				if ((o == r) || (!DreadSlides.near(scratch, o, ax, ay, bx, by, 0.0))) {
					continue;
				}
				int otherEdge = scratch.slideRoute[o];
				int otherStart = 2 * result.routeStart[otherEdge];
				int otherCount = result.routeLength[otherEdge];
				scratch.slideWork += otherCount;
				for (int j = 0; (j + 1) < otherCount; j++) {
					double cx = points[otherStart + (2 * j)];
					double cy = points[(otherStart + (2 * j)) + 1];
					double ex = points[(otherStart + (2 * j)) + 2];
					double ey = points[(otherStart + (2 * j)) + 3];
					if (((cy - ey).abs() < 0.01) == horizontal) {
						continue;
					}
					double h1x = horizontal ? ax : cx;
					double h1y = horizontal ? ay : cy;
					double h2x = horizontal ? bx : ex;
					double v1x = horizontal ? cx : ax;
					double v1y = horizontal ? cy : ay;
					double v2y = horizontal ? ey : by;
					if ((((v1x > (math.min(h1x, h2x) + 0.01)) && (v1x < (math.max(h1x, h2x) - 0.01))) && (h1y > (math.min(v1y, v2y) + 0.01))) && (h1y < (math.max(v1y, v2y) - 0.01))) {
						crossings++;
					}
				}
			}
		}
		return crossings;
	}

	static double length(Float64List points, int start, int count) {
		double sum = 0.0;
		for (int i = 0; (i + 1) < count; i++) {
			sum += (points[start + (2 * i)] - points[(start + (2 * i)) + 2]).abs() + (points[(start + (2 * i)) + 1] - points[(start + (2 * i)) + 3]).abs();
		}
		return sum;
	}

	static bool inFrame(DreadResult result, int v, int g) {
		double x = result.nodeX[v];
		double y = result.nodeY[v];
		return (((x > result.groupLeft[g]) && (x < (result.groupLeft[g] + result.groupWidth[g]))) && (y > result.groupTop[g])) && (y < (result.groupTop[g] + result.groupHeight[g]));
	}

	static int simplify(Float64List points, int count, Float64List into) {
		int kept = 0;
		for (int i = 0; i < count; i++) {
			double x = points[2 * i];
			double y = points[(2 * i) + 1];
			bool same = false;
			while (kept > 0) {
				if (((into[(2 * kept) - 2] - x).abs() < 0.01) && ((into[(2 * kept) - 1] - y).abs() < 0.01)) {
					same = true;
					break;
				}
				if (kept < 2) {
					break;
				}
				double ax = into[(2 * kept) - 4];
				double ay = into[(2 * kept) - 3];
				double bx = into[(2 * kept) - 2];
				double by = into[(2 * kept) - 1];
				if ((!(((ax - bx).abs() < 0.01) && ((bx - x).abs() < 0.01))) && (!(((ay - by).abs() < 0.01) && ((by - y).abs() < 0.01)))) {
					break;
				}
				kept--;
			}
			if (same) {
				continue;
			}
			into[2 * kept] = x;
			into[(2 * kept) + 1] = y;
			kept++;
		}
		return kept;
	}

	static void box(DreadScratch scratch, DreadResult result, int r) {
		int edge = scratch.slideRoute[r];
		int start = 2 * result.routeStart[edge];
		int count = result.routeLength[edge];
		double minX = double.infinity;
		double minY = double.infinity;
		double maxX = double.negativeInfinity;
		double maxY = double.negativeInfinity;
		for (int i = 0; i < count; i++) {
			double x = result.points[start + (2 * i)];
			double y = result.points[(start + (2 * i)) + 1];
			minX = math.min(minX, x);
			minY = math.min(minY, y);
			maxX = math.max(maxX, x);
			maxY = math.max(maxY, y);
		}
		scratch.slideBox[4 * r] = minX;
		scratch.slideBox[(4 * r) + 1] = minY;
		scratch.slideBox[(4 * r) + 2] = maxX;
		scratch.slideBox[(4 * r) + 3] = maxY;
	}

	static bool near(DreadScratch scratch, int r, double ax, double ay, double bx, double by, double grow) {
		Float64List box = scratch.slideBox;
		return ((((math.max(ax, bx) + grow) >= box[4 * r]) && ((math.min(ax, bx) - grow) <= box[(4 * r) + 2])) && ((math.max(ay, by) + grow) >= box[(4 * r) + 1])) && ((math.min(ay, by) - grow) <= box[(4 * r) + 3]);
	}

	static bool hitsBox(double ax, double ay, double bx, double by, double x, double y, double width, double height, double grow) {
		return (((math.max(ax, bx) > (((x - (width / 2.0)) - grow) + 0.01)) && (math.min(ax, bx) < (((x + (width / 2.0)) + grow) - 0.01))) && (math.max(ay, by) > (((y - (height / 2.0)) - grow) + 0.01))) && (math.min(ay, by) < (((y + (height / 2.0)) + grow) - 0.01));
	}

	static void forget(DreadScratch scratch) {
		scratch.knownCount = 0;
		if ((scratch.knownSlot.length == 0) || (scratch.knownStamp == 2147483647)) {
			int size = math.max(64, scratch.knownSlot.length);
			scratch.knownSlot = Int32List(size);
			scratch.knownKey = Float64List(4 * size);
			scratch.knownEnd = List<bool>.filled(size, false);
			scratch.knownClear = List<bool>.filled(size, false);
			scratch.knownStamp = 1;
			return;
		}
		scratch.knownStamp++;
	}

	static int recall(DreadScratch scratch, double ax, double ay, double bx, double by, bool end) {
		int mask = scratch.knownSlot.length - 1;
		int slot = DreadSlides.hash(ax, ay, bx, by, end) & mask;
		while (scratch.knownSlot[slot] == scratch.knownStamp) {
			Float64List key = scratch.knownKey;
			if (((((key[4 * slot] == ax) && (key[(4 * slot) + 1] == ay)) && (key[(4 * slot) + 2] == bx)) && (key[(4 * slot) + 3] == by)) && (scratch.knownEnd[slot] == end)) {
				return scratch.knownClear[slot] ? 1 : 0;
			}
			slot = (slot + 1) & mask;
		}
		return -1;
	}

	static void remember(DreadScratch scratch, double ax, double ay, double bx, double by, bool end, bool clear) {
		if ((2 * (scratch.knownCount + 1)) > scratch.knownSlot.length) {
			DreadSlides.grow(scratch, 2 * scratch.knownSlot.length);
		}
		DreadSlides.put(scratch, ax, ay, bx, by, end, clear);
		scratch.knownCount++;
	}

	static void put(DreadScratch scratch, double ax, double ay, double bx, double by, bool end, bool clear) {
		int mask = scratch.knownSlot.length - 1;
		int slot = DreadSlides.hash(ax, ay, bx, by, end) & mask;
		while (scratch.knownSlot[slot] == scratch.knownStamp) {
			slot = (slot + 1) & mask;
		}
		scratch.knownSlot[slot] = scratch.knownStamp;
		scratch.knownKey[4 * slot] = ax;
		scratch.knownKey[(4 * slot) + 1] = ay;
		scratch.knownKey[(4 * slot) + 2] = bx;
		scratch.knownKey[(4 * slot) + 3] = by;
		scratch.knownEnd[slot] = end;
		scratch.knownClear[slot] = clear;
	}

	static void grow(DreadScratch scratch, int size) {
		Int32List oldSlot = scratch.knownSlot;
		Float64List oldKey = scratch.knownKey;
		List<bool> oldEnd = scratch.knownEnd;
		List<bool> oldClear = scratch.knownClear;
		int oldStamp = scratch.knownStamp;
		scratch.knownSlot = Int32List(size);
		scratch.knownKey = Float64List(4 * size);
		scratch.knownEnd = List<bool>.filled(size, false);
		scratch.knownClear = List<bool>.filled(size, false);
		scratch.knownStamp = 1;
		for (int i = 0; i < oldSlot.length; i++) {
			if (oldSlot[i] == oldStamp) {
				DreadSlides.put(scratch, oldKey[4 * i], oldKey[(4 * i) + 1], oldKey[(4 * i) + 2], oldKey[(4 * i) + 3], oldEnd[i], oldClear[i]);
			}
		}
	}

	static int hash(double ax, double ay, double bx, double by, bool end) {
		int h = end ? 1 : 0;
		h = DreadSlides.mix(h, ax);
		h = DreadSlides.mix(h, ay);
		h = DreadSlides.mix(h, bx);
		return DreadSlides.mix(h, by);
	}

	static int mix(int h, double value) {
		double scaled = value * 16.0;
		int part_ = (scaled.isFinite && (scaled.abs() < 1000000000.0)) ? ((scaled.floorToDouble().toInt()).remainder(1048573)) : 0;
		return ((((h * 31) + part_).remainder(1048573)) + 1048573).remainder(1048573);
	}
}
