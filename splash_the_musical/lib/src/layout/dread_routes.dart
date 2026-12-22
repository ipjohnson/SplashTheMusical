// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class DreadRoutes {
	static const double FrameRoom = 16.0;
	static const double LabelLift = 10.0;

	static void run(DreadInput input, DreadScratch scratch, DreadResult result) {
		int n = input.nodeCount;
		int ranks = scratch.rankCount;
		bool horizontal = (input.direction == 2) || (input.direction == 3);
		bool reversed = (input.direction == 1) || (input.direction == 3);
		Float64List levelStart = scratch.levelStart;
		Float64List levelDepth = scratch.levelDepth;
		Int32List rank = scratch.nodeRank;
		double total = (levelStart[ranks - 1] + levelDepth[ranks - 1]) + scratch.endRoom;
		double minCross = double.infinity;
		double maxCross = double.negativeInfinity;
		for (int i = 0; i < scratch.itemCount; i++) {
			scratch.check.tick();
			minCross = math.min(minCross, scratch.itemStart[i]);
			maxCross = math.max(maxCross, DreadCross.end(scratch, i));
		}
		result.width = horizontal ? total : (maxCross - minCross);
		result.height = horizontal ? (maxCross - minCross) : total;
		for (int v = 0; v < n; v++) {
			int item = scratch.nodeItem[v];
			double breadth = scratch.itemBreadth[item] - scratch.nodeLoopRoom[v];
			result.nodeWidth[v] = horizontal ? input.nodeWidth[v] : breadth;
			result.nodeHeight[v] = horizontal ? breadth : input.nodeHeight[v];
			double c = DreadRoutes.nodeCentre(scratch, v);
			double t = levelStart[rank[v]] + (levelDepth[rank[v]] / 2.0);
			result.nodeX[v] = DreadRoutes.pageX(c, t, total, minCross, horizontal, reversed);
			result.nodeY[v] = DreadRoutes.pageY(c, t, total, minCross, horizontal, reversed);
		}
		for (int e = 0; e < input.edgeCount; e++) {
			scratch.check.tick();
			if (scratch.chainStart[e + 1] > scratch.chainStart[e]) {
				DreadRoutes.route(input, scratch, result, e, total, minCross);
			}
		}
		DreadLoops.run(input, scratch, result, total, minCross);
		DreadRoutes.frames(input, scratch, result, total, minCross);
		DreadLoops.frames(input, scratch, result, total, minCross);
		DreadRoutes.empties(input, scratch, result);
	}

	static double nodeCentre(DreadScratch scratch, int v) {
		int item = scratch.nodeItem[v];
		return scratch.itemStart[item] + ((scratch.itemBreadth[item] - scratch.nodeLoopRoom[v]) / 2.0);
	}

	static void empties(DreadInput input, DreadScratch scratch, DreadResult result) {
		int groups = input.groupCount;
		scratch.emptyNextX = DreadScratch.doubles(scratch.emptyNextX, groups);
		scratch.emptyNextY = DreadScratch.doubles(scratch.emptyNextY, groups);
		double x = (input.nodeCount > 0) ? (result.width + input.nodeGap) : 0.0;
		double right = result.width;
		double bottom = result.height;
		for (int g = 0; g < groups; g++) {
			scratch.check.tick();
			if (scratch.groupBand[g] >= 0) {
				continue;
			}
			int parent = input.groupParent[g];
			if (parent < 0) {
				result.groupLeft[g] = x;
				result.groupTop[g] = 0.0;
				x += scratch.emptyWidth[g] + input.nodeGap;
			} else if (scratch.groupBand[parent] < 0) {
				result.groupLeft[g] = scratch.emptyNextX[parent];
				result.groupTop[g] = scratch.emptyNextY[parent];
				scratch.emptyNextX[parent] += scratch.emptyWidth[g] + input.nodeGap;
			}
			result.groupFramed[g] = true;
			result.groupWidth[g] = scratch.emptyWidth[g];
			result.groupHeight[g] = scratch.emptyHeight[g];
			scratch.emptyNextX[g] = result.groupLeft[g] + input.groupPadding[g];
			scratch.emptyNextY[g] = (result.groupTop[g] + input.groupTitleHeight[g]) + input.groupPadding[g];
			right = math.max(right, result.groupLeft[g] + result.groupWidth[g]);
			bottom = math.max(bottom, result.groupTop[g] + result.groupHeight[g]);
		}
		result.width = right;
		result.height = bottom;
	}

	static void route(DreadInput input, DreadScratch scratch, DreadResult result, int e, double total, double minCross) {
		bool horizontal = (input.direction == 2) || (input.direction == 3);
		bool reversed = (input.direction == 1) || (input.direction == 3);
		Float64List levelStart = scratch.levelStart;
		Float64List levelDepth = scratch.levelDepth;
		int first = scratch.chainStart[e];
		int last = scratch.chainStart[e + 1];
		scratch.routePoints = DreadScratch.doubles(scratch.routePoints, 8 * (last - first));
		int count = 0;
		for (int k = first; k < last; k++) {
			int s = scratch.chain[k];
			int from = scratch.segmentFrom[s];
			int to = scratch.segmentTo[s];
			int r = scratch.itemRank[from];
			double startT = (scratch.itemKind[from] == 0) ? ((levelStart[r] + (levelDepth[r] / 2.0)) + (DreadTracks.depth(input, scratch.itemNode[from]) / 2.0)) : levelStart[r];
			double endT = (scratch.itemKind[to] == 0) ? ((levelStart[r + 1] + (levelDepth[r + 1] / 2.0)) - (DreadTracks.depth(input, scratch.itemNode[to]) / 2.0)) : (levelStart[r + 1] + levelDepth[r + 1]);
			double fromY = DreadTracks.fromY(scratch, s);
			double toY = DreadTracks.toY(scratch, s);
			count = DreadRoutes.add(scratch.routePoints, count, fromY, startT, total, minCross, horizontal, reversed);
			if (scratch.segmentTrack[s] >= 0) {
				double at = scratch.trackBase[r] + ((scratch.segmentTrack[s].toDouble()) * input.pitch);
				count = DreadRoutes.add(scratch.routePoints, count, fromY, at, total, minCross, horizontal, reversed);
				count = DreadRoutes.add(scratch.routePoints, count, toY, at, total, minCross, horizontal, reversed);
			}
			count = DreadRoutes.add(scratch.routePoints, count, toY, endT, total, minCross, horizontal, reversed);
			double labelDepth = scratch.segmentLabelDepth[s];
			if (labelDepth > 0.0) {
				int label = (e * 3) + 0;
				double t = ((levelStart[r + 1] - 10.0) - scratch.segmentToMarker[s]) - (labelDepth / 2.0);
				result.labelPlaced[label] = true;
				result.labelX[label] = DreadRoutes.pageX(toY, t, total, minCross, horizontal, reversed);
				result.labelY[label] = DreadRoutes.pageY(toY, t, total, minCross, horizontal, reversed);
			}
			bool backward = scratch.edgeTurned[e];
			if (k == first) {
				int label = (e * 3) + (backward ? 1 : 2);
				if (input.labelShown[label]) {
					double across = horizontal ? input.labelHeight[label] : input.labelWidth[label];
					double along = horizontal ? input.labelWidth[label] : input.labelHeight[label];
					double c = (fromY + 6.0) + (across / 2.0);
					double t = (((levelStart[r] + levelDepth[r]) + 10.0) + scratch.segmentFromMarker[s]) + (along / 2.0);
					DreadRoutes.place(result, label, c, t, total, minCross, horizontal, reversed);
				}
			}
			if (k == (last - 1)) {
				int label = (e * 3) + (backward ? 2 : 1);
				if (input.labelShown[label]) {
					double across = horizontal ? input.labelHeight[label] : input.labelWidth[label];
					double along = horizontal ? input.labelWidth[label] : input.labelHeight[label];
					double c = ((toY + (scratch.segmentLabelBreadth[s] / 2.0)) + 6.0) + (across / 2.0);
					double t = ((levelStart[r + 1] - 10.0) - scratch.segmentToMarker[s]) - (along / 2.0);
					DreadRoutes.place(result, label, c, t, total, minCross, horizontal, reversed);
				}
			}
		}
		Float64List points = scratch.routePoints;
		bool turned = scratch.edgeTurned[e];
		for (int p = 0; p < count; p++) {
			int at = turned ? ((count - 1) - p) : p;
			result.addPoint(e, points[2 * at], points[(2 * at) + 1]);
		}
		result.routeOwner[e] = input.edgeSource[e];
	}

	static void place(DreadResult result, int label, double c, double t, double total, double minCross, bool horizontal, bool reversed) {
		result.labelPlaced[label] = true;
		result.labelX[label] = DreadRoutes.pageX(c, t, total, minCross, horizontal, reversed);
		result.labelY[label] = DreadRoutes.pageY(c, t, total, minCross, horizontal, reversed);
	}

	static int add(Float64List points, int count, double c, double t, double total, double minCross, bool horizontal, bool reversed) {
		double x = DreadRoutes.pageX(c, t, total, minCross, horizontal, reversed);
		double y = DreadRoutes.pageY(c, t, total, minCross, horizontal, reversed);
		if (((count > 0) && ((points[(2 * count) - 2] - x).abs() < 1E-06)) && ((points[(2 * count) - 1] - y).abs() < 1E-06)) {
			return count;
		}
		if (count > 1) {
			double ax = points[(2 * count) - 4];
			double ay = points[(2 * count) - 3];
			double bx = points[(2 * count) - 2];
			double by = points[(2 * count) - 1];
			if ((((ax - bx).abs() < 1E-06) && ((bx - x).abs() < 1E-06)) || (((ay - by).abs() < 1E-06) && ((by - y).abs() < 1E-06))) {
				points[(2 * count) - 2] = x;
				points[(2 * count) - 1] = y;
				return count;
			}
		}
		points[2 * count] = x;
		points[(2 * count) + 1] = y;
		return count + 1;
	}

	static void frames(DreadInput input, DreadScratch scratch, DreadResult result, double total, double minCross) {
		bool horizontal = (input.direction == 2) || (input.direction == 3);
		bool reversed = (input.direction == 1) || (input.direction == 3);
		Float64List levelStart = scratch.levelStart;
		Float64List levelDepth = scratch.levelDepth;
		int bands = scratch.bandCount;
		scratch.frameFirst = DreadScratch.doubles(scratch.frameFirst, bands);
		scratch.frameLast = DreadScratch.doubles(scratch.frameLast, bands);
		Float64List first = scratch.frameFirst;
		Float64List last = scratch.frameLast;
		first.fillRange(0, bands, double.infinity);
		last.fillRange(0, bands, double.negativeInfinity);
		for (int v = 0; v < input.nodeCount; v++) {
			scratch.check.tick();
			int b = scratch.nodeBand[v];
			if (b >= 0) {
				int r = scratch.nodeRank[v];
				double centre = levelStart[r] + (levelDepth[r] / 2.0);
				double depth = DreadTracks.depth(input, v);
				first[b] = math.min(first[b], (centre - (depth / 2.0)) - math.max(16.0, DreadTracks.titleBefore(input, scratch, b)));
				last[b] = math.max(last[b], (centre + (depth / 2.0)) + math.max(16.0, DreadTracks.titleAfter(input, scratch, b)));
			}
		}
		for (int i = 0; i < scratch.itemCount; i++) {
			scratch.check.tick();
			if (scratch.itemKind[i] != 4) {
				continue;
			}
			int b = scratch.itemBand[i];
			int g = scratch.itemNode[i];
			int r = scratch.itemRank[i];
			double centre = levelStart[r] + (levelDepth[r] / 2.0);
			double depth = DreadTracks.groupDepth(input, scratch, g);
			first[b] = math.min(first[b], (centre - (depth / 2.0)) - math.max(16.0, DreadTracks.titleBefore(input, scratch, b)));
			last[b] = math.max(last[b], (centre + (depth / 2.0)) + math.max(16.0, DreadTracks.titleAfter(input, scratch, b)));
			DreadRoutes.write(result, g, scratch.itemStart[i], centre - (depth / 2.0), DreadCross.end(scratch, i), centre + (depth / 2.0), total, minCross, horizontal, reversed);
		}
		for (int b = bands - 1; b >= 0; b--) {
			scratch.check.tick();
			int slot = (scratch.bandFirst[b] * bands) + b;
			double topC = scratch.itemStart[scratch.borderTop[slot]];
			double bottomC = DreadCross.end(scratch, scratch.borderBottom[slot]);
			int group = scratch.bandGroup[b];
			DreadRoutes.write(result, group, topC, first[b], bottomC, last[b], total, minCross, horizontal, reversed);
			double title = input.groupTitleWidth[group] + 24.0;
			if ((((title > result.groupWidth[group]) && (scratch.bandLast[b] == (scratch.rankCount - 1))) && horizontal) && (!reversed)) {
				result.groupWidth[group] = title;
				last[b] = math.max(last[b], first[b] + title);
				result.width = math.max(result.width, result.groupLeft[group] + title);
			}
			int parent = scratch.bandParent[b];
			if (parent >= 0) {
				first[parent] = math.min(first[parent], first[b] - DreadTracks.titleBefore(input, scratch, parent));
				last[parent] = math.max(last[parent], last[b] + DreadTracks.titleAfter(input, scratch, parent));
			}
		}
	}

	static void write(DreadResult result, int g, double lowC, double firstT, double highC, double lastT, double total, double minCross, bool horizontal, bool reversed) {
		double ax = DreadRoutes.pageX(lowC, firstT, total, minCross, horizontal, reversed);
		double ay = DreadRoutes.pageY(lowC, firstT, total, minCross, horizontal, reversed);
		double bx = DreadRoutes.pageX(highC, lastT, total, minCross, horizontal, reversed);
		double by = DreadRoutes.pageY(highC, lastT, total, minCross, horizontal, reversed);
		double left = math.min(ax, bx);
		double top = math.min(ay, by);
		double width = (ax - bx).abs();
		double height = (ay - by).abs();
		result.groupFramed[g] = true;
		result.groupLeft[g] = left;
		result.groupTop[g] = top;
		result.groupWidth[g] = width;
		result.groupHeight[g] = height;
		result.width = math.max(result.width, left + width);
		result.height = math.max(result.height, top + height);
	}

	static double pageX(double c, double t, double total, double minCross, bool horizontal, bool reversed) {
		return horizontal ? (reversed ? (total - t) : t) : (c - minCross);
	}

	static double pageY(double c, double t, double total, double minCross, bool horizontal, bool reversed) {
		return horizontal ? (c - minCross) : (reversed ? (total - t) : t);
	}
}
