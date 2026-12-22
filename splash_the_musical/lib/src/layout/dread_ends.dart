// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class DreadEnds {

	static DreadInput work(DreadInput input, DreadScratch scratch) {
		int n = input.nodeCount;
		int m = input.edgeCount;
		int groups = input.groupCount;
		bool any = false;
		for (int e = 0; e < m; e++) {
			scratch.check.tick();
			any = (any || (input.edgeSource[e] < 0)) || (input.edgeTarget[e] < 0);
		}
		if (!any) {
			DreadEnds.plain(input, scratch);
			return input;
		}
		scratch.groupHolds = DreadScratch.bools(scratch.groupHolds, groups);
		scratch.groupEnd = DreadScratch.bools(scratch.groupEnd, groups);
		scratch.groupFrameNode = DreadScratch.bools(scratch.groupFrameNode, groups);
		scratch.groupDropped = DreadScratch.bools(scratch.groupDropped, groups);
		scratch.groupWork = DreadScratch.ints(scratch.groupWork, groups);
		scratch.groupNode = DreadScratch.ints(scratch.groupNode, groups);
		List<bool> holds = scratch.groupHolds;
		List<bool> isEnd = scratch.groupEnd;
		List<bool> frameNode = scratch.groupFrameNode;
		List<bool> dropped = scratch.groupDropped;
		holds.fillRange(0, groups, false);
		isEnd.fillRange(0, groups, false);
		for (int v = 0; v < n; v++) {
			for (int g = input.nodeGroup[v]; (g >= 0) && (!holds[g]); g = input.groupParent[g]) {
				scratch.check.tick();
				holds[g] = true;
			}
		}
		for (int e = 0; e < m; e++) {
			scratch.check.tick();
			if (input.edgeSource[e] < 0) {
				isEnd[input.edgeSourceGroup[e]] = true;
			}
			if (input.edgeTarget[e] < 0) {
				isEnd[input.edgeTargetGroup[e]] = true;
			}
		}
		for (int g = groups - 1; g >= 0; g--) {
			frameNode[g] = isEnd[g] && (!holds[g]);
			if (frameNode[g]) {
				for (int p = input.groupParent[g]; (p >= 0) && (!holds[p]); p = input.groupParent[p]) {
					scratch.check.tick();
					holds[p] = true;
				}
			}
		}
		int workGroups = 0;
		int frames = 0;
		for (int g = 0; g < groups; g++) {
			scratch.check.tick();
			int parent = input.groupParent[g];
			dropped[g] = frameNode[g] || ((parent >= 0) && dropped[parent]);
			scratch.groupWork[g] = dropped[g] ? (-1) : (workGroups++);
			scratch.groupNode[g] = frameNode[g] ? (n + (frames++)) : (-1);
		}
		DreadEnds.sizes(input, scratch);
		int outside = 0;
		for (int e = 0; e < m; e++) {
			scratch.check.tick();
			outside += DreadEnds.isOutside(input, scratch, e, true) ? 1 : 0;
			outside += DreadEnds.isOutside(input, scratch, e, false) ? 1 : 0;
		}
		DreadInput work = DreadInput((n + frames) + outside, m, workGroups, input.sameRankCount, input.outlinePointCount);
		work.direction = input.direction;
		work.nodeGap = input.nodeGap;
		work.rankGap = input.rankGap;
		work.pitch = input.pitch;
		work.compaction = input.compaction;
		DreadEnds.nodes(input, scratch, work);
		DreadEnds.groups(input, scratch, work);
		DreadEnds.edges(input, scratch, work, n + frames);
		return work;
	}

	static void plain(DreadInput input, DreadScratch scratch) {
		int n = input.nodeCount;
		int m = input.edgeCount;
		scratch.nodeFixed = DreadScratch.bools(scratch.nodeFixed, n);
		scratch.edgeFrameLoop = DreadScratch.ints(scratch.edgeFrameLoop, m);
		scratch.edgeCutSource = DreadScratch.ints(scratch.edgeCutSource, m);
		scratch.edgeCutTarget = DreadScratch.ints(scratch.edgeCutTarget, m);
		scratch.nodeFixed.fillRange(0, n, false);
		scratch.edgeFrameLoop.fillRange(0, m, -1);
		scratch.edgeCutSource.fillRange(0, m, -1);
		scratch.edgeCutTarget.fillRange(0, m, -1);
	}

	static DreadResult finish(DreadInput input, DreadInput work, DreadScratch scratch, DreadResult drawn) {
		int n = input.nodeCount;
		DreadResult result = scratch.drawing(input);
		result.width = drawn.width;
		result.height = drawn.height;
		for (int v = 0; v < n; v++) {
			result.nodeX[v] = drawn.nodeX[v];
			result.nodeY[v] = drawn.nodeY[v];
			result.nodeWidth[v] = drawn.nodeWidth[v];
			result.nodeHeight[v] = drawn.nodeHeight[v];
		}
		DreadEnds.frames(input, scratch, drawn, result);
		int longest = 0;
		for (int e = 0; e < input.edgeCount; e++) {
			longest = math.max(longest, drawn.routeLength[e]);
		}
		scratch.routePoints = DreadScratch.doubles(scratch.routePoints, 2 * longest);
		for (int e = 0; e < input.edgeCount; e++) {
			scratch.check.tick();
			DreadEnds.route(input, work, scratch, drawn, result, e);
		}
		return result;
	}

	static void nodes(DreadInput input, DreadScratch scratch, DreadInput work) {
		int n = input.nodeCount;
		scratch.nodeFixed = DreadScratch.bools(scratch.nodeFixed, work.nodeCount);
		scratch.nodeFixed.fillRange(0, work.nodeCount, false);
		for (int v = 0; v < n; v++) {
			scratch.check.tick();
			work.nodeWidth[v] = input.nodeWidth[v];
			work.nodeHeight[v] = input.nodeHeight[v];
			work.nodeGroup[v] = (input.nodeGroup[v] >= 0) ? scratch.groupWork[input.nodeGroup[v]] : (-1);
			work.nodeDeclared[v] = input.nodeDeclared[v];
			work.nodeOutline[v] = input.nodeOutline[v];
		}
		for (int v = n; v <= work.nodeCount; v++) {
			work.nodeOutline[v] = input.outlinePointCount;
		}
		work.outline.setRange(0, 2 * input.outlinePointCount, input.outline, 0);
		for (int v = n; v < work.nodeCount; v++) {
			work.nodeDeclared[v] = -1;
		}
		for (int g = 0; g < input.groupCount; g++) {
			scratch.check.tick();
			int v = scratch.groupNode[g];
			if (v >= 0) {
				int parent = input.groupParent[g];
				work.nodeWidth[v] = scratch.endWidth[g];
				work.nodeHeight[v] = scratch.endHeight[g];
				work.nodeGroup[v] = (parent >= 0) ? scratch.groupWork[parent] : (-1);
				scratch.nodeFixed[v] = true;
			}
		}
	}

	static void groups(DreadInput input, DreadScratch scratch, DreadInput work) {
		for (int g = 0; g < input.groupCount; g++) {
			scratch.check.tick();
			int w = scratch.groupWork[g];
			if (w < 0) {
				continue;
			}
			int parent = input.groupParent[g];
			work.groupParent[w] = (parent >= 0) ? scratch.groupWork[parent] : (-1);
			work.groupPadding[w] = input.groupPadding[g];
			work.groupTitleWidth[w] = input.groupTitleWidth[g];
			work.groupTitleHeight[w] = input.groupTitleHeight[g];
			work.groupDirection[w] = input.groupDirection[g];
		}
		for (int p = 0; p < input.sameRankCount; p++) {
			work.sameRankFirst[p] = input.sameRankFirst[p];
			work.sameRankSecond[p] = input.sameRankSecond[p];
		}
	}

	static void edges(DreadInput input, DreadScratch scratch, DreadInput work, int firstOutside) {
		int m = input.edgeCount;
		scratch.edgeFrameLoop = DreadScratch.ints(scratch.edgeFrameLoop, m);
		scratch.edgeCutSource = DreadScratch.ints(scratch.edgeCutSource, m);
		scratch.edgeCutTarget = DreadScratch.ints(scratch.edgeCutTarget, m);
		int next = firstOutside;
		for (int e = 0; e < m; e++) {
			scratch.check.tick();
			work.edgeDeclared[e] = input.edgeDeclared[e];
			work.edgeLine[e] = input.edgeLine[e];
			work.edgeMinLength[e] = input.edgeMinLength[e];
			work.edgeInvisible[e] = input.edgeInvisible[e];
			work.edgeSourceMarker[e] = input.edgeSourceMarker[e];
			work.edgeTargetMarker[e] = input.edgeTargetMarker[e];
			for (int slot = 0; slot < 3; slot++) {
				int label = (e * 3) + slot;
				work.labelShown[label] = input.labelShown[label];
				work.labelWidth[label] = input.labelWidth[label];
				work.labelHeight[label] = input.labelHeight[label];
			}
			scratch.edgeFrameLoop[e] = -1;
			scratch.edgeCutSource[e] = -1;
			scratch.edgeCutTarget[e] = -1;
			int sourceGroup = (input.edgeSource[e] < 0) ? input.edgeSourceGroup[e] : (-1);
			int targetGroup = (input.edgeTarget[e] < 0) ? input.edgeTargetGroup[e] : (-1);
			if (((sourceGroup >= 0) && (sourceGroup == targetGroup)) && (!scratch.groupFrameNode[sourceGroup])) {
				scratch.edgeFrameLoop[e] = scratch.groupWork[sourceGroup];
				continue;
			}
			for (int end = 0; end < 2; end++) {
				bool source = end == 0;
				int v = DreadEnds.end(input, scratch, e, source);
				if (v == (-2)) {
					int group = source ? input.edgeSourceGroup[e] : input.edgeTargetGroup[e];
					int parent = input.groupParent[group];
					v = next++;
					work.nodeGroup[v] = (parent >= 0) ? scratch.groupWork[parent] : (-1);
				}
				if (source) {
					work.edgeSource[e] = v;
				} else {
					work.edgeTarget[e] = v;
				}
			}
		}
		DreadEnds.reps(scratch, work);
		for (int e = 0; e < m; e++) {
			scratch.check.tick();
			if (scratch.edgeFrameLoop[e] >= 0) {
				work.edgeSource[e] = scratch.workRep[scratch.edgeFrameLoop[e]];
				work.edgeTarget[e] = work.edgeSource[e];
				continue;
			}
			if (work.edgeSource[e] < 0) {
				work.edgeSource[e] = scratch.workRep[scratch.edgeCutSource[e]];
			}
			if (work.edgeTarget[e] < 0) {
				work.edgeTarget[e] = scratch.workRep[scratch.edgeCutTarget[e]];
			}
		}
	}

	static int end(DreadInput input, DreadScratch scratch, int e, bool source) {
		int node = source ? input.edgeSource[e] : input.edgeTarget[e];
		int group = source ? input.edgeSourceGroup[e] : input.edgeTargetGroup[e];
		if (node >= 0) {
			return node;
		}
		if (scratch.groupFrameNode[group]) {
			return scratch.groupNode[group];
		}
		if (source) {
			scratch.edgeCutSource[e] = scratch.groupWork[group];
		} else {
			scratch.edgeCutTarget[e] = scratch.groupWork[group];
		}
		return DreadEnds.isOutside(input, scratch, e, source) ? (-2) : (-1);
	}

	static bool isOutside(DreadInput input, DreadScratch scratch, int e, bool source) {
		int group = source ? ((input.edgeSource[e] < 0) ? input.edgeSourceGroup[e] : (-1)) : ((input.edgeTarget[e] < 0) ? input.edgeTargetGroup[e] : (-1));
		if ((group < 0) || scratch.groupFrameNode[group]) {
			return false;
		}
		int otherNode = source ? input.edgeTarget[e] : input.edgeSource[e];
		int otherGroup = source ? input.edgeTargetGroup[e] : input.edgeSourceGroup[e];
		if ((otherNode < 0) && (otherGroup == group)) {
			return false;
		}
		int from = (otherNode >= 0) ? input.nodeGroup[otherNode] : otherGroup;
		for (int g = from; g >= 0; g = input.groupParent[g]) {
			scratch.check.tick();
			if (g == group) {
				return true;
			}
		}
		return false;
	}

	static void reps(DreadScratch scratch, DreadInput work) {
		int groups = work.groupCount;
		scratch.workRep = DreadScratch.ints(scratch.workRep, groups);
		Int32List rep = scratch.workRep;
		rep.fillRange(0, groups, -1);
		for (int v = 0; v < work.nodeCount; v++) {
			for (int g = work.nodeGroup[v]; g >= 0; g = work.groupParent[g]) {
				scratch.check.tick();
				if ((rep[g] < 0) || (DreadEnds.key(work, v) < DreadEnds.key(work, rep[g]))) {
					rep[g] = v;
				}
			}
		}
	}

	static double key(DreadInput input, int v) {
		return (input.nodeDeclared[v] < 0) ? (1000000000.0 + (v.toDouble())) : (input.nodeDeclared[v].toDouble());
	}

	static void sizes(DreadInput input, DreadScratch scratch) {
		int groups = input.groupCount;
		scratch.endWidth = DreadScratch.doubles(scratch.endWidth, groups);
		scratch.endHeight = DreadScratch.doubles(scratch.endHeight, groups);
		scratch.endRow = DreadScratch.doubles(scratch.endRow, groups);
		scratch.endTallest = DreadScratch.doubles(scratch.endTallest, groups);
		Float64List width = scratch.endWidth;
		Float64List height = scratch.endHeight;
		Float64List row = scratch.endRow;
		Float64List tallest = scratch.endTallest;
		row.fillRange(0, groups, -1.0);
		tallest.fillRange(0, groups, 0.0);
		for (int g = groups - 1; g >= 0; g--) {
			scratch.check.tick();
			width[g] = 0.0;
			height[g] = 0.0;
			if (!scratch.groupDropped[g]) {
				continue;
			}
			double padding = input.groupPadding[g];
			if (row[g] < 0.0) {
				width[g] = input.groupTitleWidth[g];
				height[g] = input.groupTitleHeight[g];
			} else {
				width[g] = math.max(input.groupTitleWidth[g], row[g] + (2.0 * padding));
				height[g] = (input.groupTitleHeight[g] + tallest[g]) + (2.0 * padding);
			}
			int parent = input.groupParent[g];
			if ((parent >= 0) && scratch.groupDropped[parent]) {
				row[parent] = (row[parent] < 0.0) ? width[g] : ((row[parent] + input.nodeGap) + width[g]);
				tallest[parent] = math.max(tallest[parent], height[g]);
			}
		}
	}

	static void frames(DreadInput input, DreadScratch scratch, DreadResult drawn, DreadResult result) {
		int groups = input.groupCount;
		scratch.endNextX = DreadScratch.doubles(scratch.endNextX, groups);
		scratch.endNextY = DreadScratch.doubles(scratch.endNextY, groups);
		for (int g = 0; g < groups; g++) {
			scratch.check.tick();
			int w = scratch.groupWork[g];
			if (w >= 0) {
				result.groupFramed[g] = drawn.groupFramed[w];
				result.groupLeft[g] = drawn.groupLeft[w];
				result.groupTop[g] = drawn.groupTop[w];
				result.groupWidth[g] = drawn.groupWidth[w];
				result.groupHeight[g] = drawn.groupHeight[w];
				continue;
			}
			int v = scratch.groupNode[g];
			if (v >= 0) {
				result.groupLeft[g] = drawn.nodeX[v] - (drawn.nodeWidth[v] / 2.0);
				result.groupTop[g] = drawn.nodeY[v] - (drawn.nodeHeight[v] / 2.0);
			} else {
				int parent = input.groupParent[g];
				result.groupLeft[g] = scratch.endNextX[parent];
				result.groupTop[g] = scratch.endNextY[parent];
				scratch.endNextX[parent] += scratch.endWidth[g] + input.nodeGap;
			}
			result.groupFramed[g] = true;
			result.groupWidth[g] = scratch.endWidth[g];
			result.groupHeight[g] = scratch.endHeight[g];
			scratch.endNextX[g] = result.groupLeft[g] + input.groupPadding[g];
			scratch.endNextY[g] = (result.groupTop[g] + input.groupTitleHeight[g]) + input.groupPadding[g];
		}
	}

	static void route(DreadInput input, DreadInput work, DreadScratch scratch, DreadResult drawn, DreadResult result, int e) {
		Float64List points = scratch.routePoints;
		int count = drawn.routeLength[e];
		for (int i = 0; i < count; i++) {
			points[2 * i] = drawn.pointX(e, i);
			points[(2 * i) + 1] = drawn.pointY(e, i);
		}
		int cutTarget = scratch.edgeCutTarget[e];
		int cutSource = scratch.edgeCutSource[e];
		if (cutTarget >= 0) {
			count = DreadEnds.cutEnd(points, count, drawn, cutTarget);
		}
		if (cutSource >= 0) {
			count = DreadEnds.cutStart(points, count, drawn, cutSource);
		}
		for (int i = 0; i < count; i++) {
			result.addPoint(e, points[2 * i], points[(2 * i) + 1]);
		}
		int owner = drawn.routeOwner[e];
		result.routeOwner[e] = (owner < input.nodeCount) ? owner : (-1);
		for (int slot = 0; slot < 3; slot++) {
			int label = (e * 3) + slot;
			result.labelPlaced[label] = drawn.labelPlaced[label];
			result.labelX[label] = drawn.labelX[label];
			result.labelY[label] = drawn.labelY[label];
		}
		if (((cutTarget < 0) && (cutSource < 0)) || (count == 0)) {
			return;
		}
		int centre = (e * 3) + 0;
		if (work.labelShown[centre]) {
			int longest = 0;
			double length = -1.0;
			for (int i = 0; (i + 1) < count; i++) {
				double span = (points[(2 * i) + 2] - points[2 * i]).abs() + (points[(2 * i) + 3] - points[(2 * i) + 1]).abs();
				if (span > length) {
					length = span;
					longest = i;
				}
			}
			int next = math.min(longest + 1, count - 1);
			double ax = points[2 * longest];
			double ay = points[(2 * longest) + 1];
			double bx = points[2 * next];
			double by = points[(2 * next) + 1];
			double half = (((by - ay).abs() <= (bx - ax).abs()) ? work.labelWidth[centre] : work.labelHeight[centre]) / 2.0;
			double low = half + ((longest == 0) ? (10.0 + work.edgeSourceMarker[e]) : 0.0);
			double high = (length - half) - ((next == (count - 1)) ? (10.0 + work.edgeTargetMarker[e]) : 0.0);
			if ((low <= high) && (((length / 2.0) < low) || ((length / 2.0) > high))) {
				double along = MathClamp.clampDoubleDoubleDouble(length / 2.0, low, high) / length;
				DreadEnds.put(result, centre, ax + ((bx - ax) * along), ay + ((by - ay) * along));
			} else {
				DreadEnds.put(result, centre, (ax + bx) / 2.0, (ay + by) / 2.0);
			}
		}
		int head = (e * 3) + 1;
		if ((cutTarget >= 0) && work.labelShown[head]) {
			DreadEnds.beside(work, result, head, points, count - 1, math.max(count - 2, 0), 10.0 + work.edgeTargetMarker[e]);
		}
		int tail = (e * 3) + 2;
		if ((cutSource >= 0) && work.labelShown[tail]) {
			DreadEnds.beside(work, result, tail, points, 0, math.min(1, count - 1), 10.0 + work.edgeSourceMarker[e]);
		}
	}

	static void beside(DreadInput work, DreadResult result, int label, Float64List points, int end, int toward, double lift) {
		double ex = points[2 * end];
		double ey = points[(2 * end) + 1];
		double dx = points[2 * toward] - ex;
		double dy = points[(2 * toward) + 1] - ey;
		double width = work.labelWidth[label];
		double height = work.labelHeight[label];
		if (dx.abs() >= dy.abs()) {
			double step = (dx < 0.0) ? (-1.0) : 1.0;
			DreadEnds.put(result, label, ex + (step * (lift + (width / 2.0))), (ey + 6.0) + (height / 2.0));
		} else {
			double step = (dy < 0.0) ? (-1.0) : 1.0;
			DreadEnds.put(result, label, (ex + 6.0) + (width / 2.0), ey + (step * (lift + (height / 2.0))));
		}
	}

	static void put(DreadResult result, int label, double x, double y) {
		result.labelPlaced[label] = true;
		result.labelX[label] = x;
		result.labelY[label] = y;
	}

	static int cutEnd(Float64List points, int count, DreadResult drawn, int group) {
		for (int i = 0; (i + 1) < count; i++) {
			double at = DreadEnds.touch(points, i, i + 1, drawn, group);
			if (at >= 0.0) {
				DreadEnds.along(points, i, i + 1, at, i + 1);
				return i + 2;
			}
		}
		return count;
	}

	static int cutStart(Float64List points, int count, DreadResult drawn, int group) {
		for (int i = count - 1; i > 0; i--) {
			double at = DreadEnds.touch(points, i, i - 1, drawn, group);
			if (at >= 0.0) {
				DreadEnds.along(points, i, i - 1, at, i - 1);
				points.setRange(0, 2 * ((count - i) + 1), points, 2 * (i - 1));
				return (count - i) + 1;
			}
		}
		return count;
	}

	static void along(Float64List points, int from, int to, double at, int into) {
		double px = points[2 * from];
		double py = points[(2 * from) + 1];
		double qx = points[2 * to];
		double qy = points[(2 * to) + 1];
		bool horizontal = (py - qy).abs() <= (px - qx).abs();
		double step = horizontal ? ((qx < px) ? (-1.0) : 1.0) : ((qy < py) ? (-1.0) : 1.0);
		points[2 * into] = horizontal ? (px + (step * at)) : px;
		points[(2 * into) + 1] = horizontal ? py : (py + (step * at));
	}

	static double touch(Float64List points, int from, int to, DreadResult drawn, int group) {
		double px = points[2 * from];
		double py = points[(2 * from) + 1];
		double qx = points[2 * to];
		double qy = points[(2 * to) + 1];
		double left = drawn.groupLeft[group];
		double top = drawn.groupTop[group];
		double right = left + drawn.groupWidth[group];
		double bottom = top + drawn.groupHeight[group];
		return ((py - qy).abs() <= (px - qx).abs()) ? DreadEnds.meet(px, qx, py, left, right, top, bottom) : DreadEnds.meet(py, qy, px, top, bottom, left, right);
	}

	static double meet(double p, double q, double line, double low, double high, double sideLow, double sideHigh) {
		if ((line < (sideLow - 1E-09)) || (line > (sideHigh + 1E-09))) {
			return -1.0;
		}
		double least = math.min(p, q);
		double most = math.max(p, q);
		double best = -1.0;
		if ((low >= (least - 1E-09)) && (low <= (most + 1E-09))) {
			best = (low - p).abs();
		}
		if (((high >= (least - 1E-09)) && (high <= (most + 1E-09))) && ((best < 0.0) || ((high - p).abs() < best))) {
			best = (high - p).abs();
		}
		if (((line - sideLow).abs() <= 1E-09) || ((line - sideHigh).abs() <= 1E-09)) {
			double x = MathClamp.clampDoubleDoubleDouble(p, low, high);
			if (((x >= (least - 1E-09)) && (x <= (most + 1E-09))) && ((best < 0.0) || ((x - p).abs() < best))) {
				best = (x - p).abs();
			}
		}
		return best;
	}
}
