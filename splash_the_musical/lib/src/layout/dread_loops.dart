// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class DreadLoops {

	static void run(DreadInput input, DreadScratch scratch, DreadResult result, double total, double minCross) {
		int n = input.nodeCount;
		int m = input.edgeCount;
		bool horizontal = (input.direction == 2) || (input.direction == 3);
		bool reversed = (input.direction == 1) || (input.direction == 3);
		int ranks = scratch.rankCount;
		scratch.nodeLoops = DreadScratch.ints(scratch.nodeLoops, n);
		scratch.nodeLoopSeen = DreadScratch.ints(scratch.nodeLoopSeen, n);
		scratch.nodeLoopAt = DreadScratch.doubles(scratch.nodeLoopAt, n);
		scratch.rankFlatSeen = DreadScratch.ints(scratch.rankFlatSeen, ranks);
		Int32List loops = scratch.nodeLoops;
		Int32List seen = scratch.nodeLoopSeen;
		loops.fillRange(0, n, 0);
		seen.fillRange(0, n, 0);
		scratch.rankFlatSeen.fillRange(0, ranks, 0);
		for (int e = 0; e < m; e++) {
			scratch.check.tick();
			if (DreadLoops.isLoop(input, scratch, e)) {
				loops[input.edgeSource[e]]++;
			}
		}
		for (int v = 0; v < n; v++) {
			scratch.nodeLoopAt[v] = (DreadLoops.breadth(input, scratch, v) / 2.0) + ((loops[v].toDouble()) * input.pitch);
		}
		scratch.routePoints = DreadScratch.doubles(scratch.routePoints, 8);
		for (int e = 0; e < m; e++) {
			scratch.check.tick();
			if (DreadLoops.isLoop(input, scratch, e)) {
				DreadLoops.loop(input, scratch, result, e, total, minCross, horizontal, reversed);
			} else if (DreadTracks.isFlat(input, scratch, e)) {
				DreadLoops.flat(input, scratch, result, e, total, minCross, horizontal, reversed);
			}
		}
	}

	static void frames(DreadInput input, DreadScratch scratch, DreadResult result, double total, double minCross) {
		int n = input.nodeCount;
		int m = input.edgeCount;
		bool horizontal = (input.direction == 2) || (input.direction == 3);
		bool reversed = (input.direction == 1) || (input.direction == 3);
		Int32List loops = scratch.nodeLoops;
		Int32List seen = scratch.nodeLoopSeen;
		loops.fillRange(0, n, 0);
		seen.fillRange(0, n, 0);
		for (int e = 0; e < m; e++) {
			scratch.check.tick();
			if (scratch.edgeFrameLoop[e] >= 0) {
				loops[input.edgeSource[e]]++;
			}
		}
		int bands = scratch.bandCount;
		Float64List points = scratch.routePoints;
		for (int e = 0; e < m; e++) {
			scratch.check.tick();
			int g = scratch.edgeFrameLoop[e];
			int b = (g >= 0) ? scratch.groupBand[g] : (-1);
			if (b < 0) {
				continue;
			}
			int v = input.edgeSource[e];
			int count = loops[v];
			int k = seen[v]++;
			int slot = (scratch.bandFirst[b] * bands) + b;
			double side = DreadCross.end(scratch, scratch.borderBottom[slot]);
			double first = scratch.frameFirst[b];
			double last = scratch.frameLast[b];
			double unit = math.min(input.pitch, 28.0 / ((count + 1).toDouble()));
			double reach = side + (((k + 1).toDouble()) * unit);
			double middle = (first + last) / 2.0;
			double q = (((last - first) / 2.0) * ((k + 1).toDouble())) / ((count + 1).toDouble());
			int at = 0;
			at = DreadRoutes.add(points, at, side, middle - q, total, minCross, horizontal, reversed);
			at = DreadRoutes.add(points, at, reach, middle - q, total, minCross, horizontal, reversed);
			at = DreadRoutes.add(points, at, reach, middle + q, total, minCross, horizontal, reversed);
			at = DreadRoutes.add(points, at, side, middle + q, total, minCross, horizontal, reversed);
			DreadLoops.write(result, e, v, points, at);
			double labelAt = side + ((count.toDouble()) * unit);
			for (int s = 0; s < 3; s++) {
				int label = (e * 3) + s;
				if (input.labelShown[label]) {
					double across = horizontal ? input.labelHeight[label] : input.labelWidth[label];
					labelAt += 6.0;
					DreadRoutes.place(result, label, labelAt + (across / 2.0), middle, total, minCross, horizontal, reversed);
					labelAt += across;
				}
			}
		}
	}

	static bool isLoop(DreadInput input, DreadScratch scratch, int e) {
		int v = input.edgeSource[e];
		return ((v >= 0) && (v == input.edgeTarget[e])) && (scratch.edgeFrameLoop[e] < 0);
	}

	static void loop(DreadInput input, DreadScratch scratch, DreadResult result, int e, double total, double minCross, bool horizontal, bool reversed) {
		int v = input.edgeSource[e];
		int r = scratch.nodeRank[v];
		int k = scratch.nodeLoopSeen[v]++;
		int count = scratch.nodeLoops[v];
		double centre = DreadRoutes.nodeCentre(scratch, v);
		double side = centre + (DreadLoops.breadth(input, scratch, v) / 2.0);
		double reach = side + (((k + 1).toDouble()) * input.pitch);
		double middle = scratch.levelStart[r] + (scratch.levelDepth[r] / 2.0);
		double q = ((DreadTracks.depth(input, v) / 2.0) * ((k + 1).toDouble())) / ((count + 1).toDouble());
		Float64List points = scratch.routePoints;
		int at = 0;
		at = DreadRoutes.add(points, at, side, middle - q, total, minCross, horizontal, reversed);
		at = DreadRoutes.add(points, at, reach, middle - q, total, minCross, horizontal, reversed);
		at = DreadRoutes.add(points, at, reach, middle + q, total, minCross, horizontal, reversed);
		at = DreadRoutes.add(points, at, side, middle + q, total, minCross, horizontal, reversed);
		DreadLoops.write(result, e, v, points, at);
		for (int s = 0; s < 3; s++) {
			int label = (e * 3) + s;
			if (input.labelShown[label]) {
				double across = horizontal ? input.labelHeight[label] : input.labelWidth[label];
				double labelAt = scratch.nodeLoopAt[v] + 6.0;
				DreadRoutes.place(result, label, (centre + labelAt) + (across / 2.0), middle, total, minCross, horizontal, reversed);
				scratch.nodeLoopAt[v] = labelAt + across;
			}
		}
	}

	static void flat(DreadInput input, DreadScratch scratch, DreadResult result, int e, double total, double minCross, bool horizontal, bool reversed) {
		int a = input.edgeSource[e];
		int b = input.edgeTarget[e];
		int r = scratch.nodeRank[a];
		int k = scratch.rankFlatSeen[r]++;
		double unit = math.min(input.pitch, (input.rankGap / 2.0) / ((scratch.rankFlats[r] + 1).toDouble()));
		double toward = (scratch.itemPlace[scratch.nodeItem[a]] < scratch.itemPlace[scratch.nodeItem[b]]) ? 1.0 : (-1.0);
		double halfA = DreadLoops.breadth(input, scratch, a) / 2.0;
		double halfB = DreadLoops.breadth(input, scratch, b) / 2.0;
		double cA = DreadRoutes.nodeCentre(scratch, a) + (toward * (halfA - math.min(4.0, halfA)));
		double cB = DreadRoutes.nodeCentre(scratch, b) - (toward * (halfB - math.min(4.0, halfB)));
		double middle = scratch.levelStart[r] + (scratch.levelDepth[r] / 2.0);
		double tA = middle + (DreadTracks.depth(input, a) / 2.0);
		double tB = middle + (DreadTracks.depth(input, b) / 2.0);
		double level = (scratch.levelStart[r] + scratch.levelDepth[r]) + (((k + 1).toDouble()) * unit);
		Float64List points = scratch.routePoints;
		int at = 0;
		at = DreadRoutes.add(points, at, cA, tA, total, minCross, horizontal, reversed);
		at = DreadRoutes.add(points, at, cA, level, total, minCross, horizontal, reversed);
		at = DreadRoutes.add(points, at, cB, level, total, minCross, horizontal, reversed);
		at = DreadRoutes.add(points, at, cB, tB, total, minCross, horizontal, reversed);
		DreadLoops.write(result, e, a, points, at);
		for (int s = 0; s < 3; s++) {
			int label = (e * 3) + s;
			if (!input.labelShown[label]) {
				continue;
			}
			double across = horizontal ? input.labelHeight[label] : input.labelWidth[label];
			double c = (s == 0) ? ((cA + cB) / 2.0) : ((s == 2) ? (cA - (toward * (6.0 + (across / 2.0)))) : (cB + (toward * (6.0 + (across / 2.0)))));
			double t = (s == 0) ? level : ((s == 2) ? ((tA + level) / 2.0) : ((tB + level) / 2.0));
			DreadRoutes.place(result, label, c, t, total, minCross, horizontal, reversed);
		}
	}

	static double breadth(DreadInput input, DreadScratch scratch, int v) {
		return scratch.itemBreadth[scratch.nodeItem[v]] - scratch.nodeLoopRoom[v];
	}

	static void write(DreadResult result, int e, int owner, Float64List points, int count) {
		for (int p = 0; p < count; p++) {
			result.addPoint(e, points[2 * p], points[(2 * p) + 1]);
		}
		result.routeOwner[e] = owner;
	}
}
