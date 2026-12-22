// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class DreadCost {
	static const double ForeignCharge = 1000000.0;

	static double full(DreadScratch scratch) {
		DreadBlocks.flatten(scratch);
		int ranks = scratch.rankCount;
		scratch.channelCost = DreadScratch.doubles(scratch.channelCost, ranks);
		double cost = DreadCost.bands(scratch) + DreadCost.allHeld(scratch);
		for (int r = 0; r < ranks; r++) {
			scratch.check.tick();
			scratch.channelCost[r] = DreadCost.channel(scratch, r);
			cost += scratch.channelCost[r];
		}
		return cost;
	}

	static double channel(DreadScratch scratch, int r) {
		if ((r < 0) || ((r + 1) >= scratch.rankCount)) {
			return 0.0;
		}
		Int32List place = scratch.itemPlace;
		Int32List segmentFrom = scratch.segmentFrom;
		Int32List segmentTo = scratch.segmentTo;
		Int32List segments = scratch.rankSegments;
		int start = scratch.rankSegmentStart[r];
		int count = scratch.rankSegmentStart[r + 1] - start;
		int here = scratch.rankStart[r + 1] - scratch.rankStart[r];
		int width = scratch.rankStart[r + 2] - scratch.rankStart[r + 1];
		double middle = ((here - 1).toDouble()) / 2.0;
		double middleNext = ((width - 1).toDouble()) / 2.0;
		double cost = 0.0;
		if (count <= 48) {
			scratch.compared += ((count) * (count)) ~/ 2;
			for (int i = 0; i < count; i++) {
				scratch.check.tick();
				int from = place[segmentFrom[segments[start + i]]];
				int to = place[segmentTo[segments[start + i]]];
				cost += 0.02 * (((from.toDouble()) - middle) - ((to.toDouble()) - middleNext)).abs();
				for (int j = i + 1; j < count; j++) {
					int nearer = place[segmentFrom[segments[start + j]]];
					int farther = place[segmentTo[segments[start + j]]];
					if (((from < nearer) && (to > farther)) || ((from > nearer) && (to < farther))) {
						cost += 1.0;
					}
				}
			}
			return cost + DreadCost.foreign(scratch, r);
		}
		scratch.compared += (count) * 12;
		scratch.fenwick = DreadScratch.ints(scratch.fenwick, width + 1);
		scratch.bucketEnd = DreadScratch.ints(scratch.bucketEnd, here);
		scratch.bucketPlaces = DreadScratch.ints(scratch.bucketPlaces, count);
		Int32List tree = scratch.fenwick;
		Int32List bucketEnd = scratch.bucketEnd;
		Int32List bucketPlaces = scratch.bucketPlaces;
		tree.fillRange(0, width + 1, 0);
		bucketEnd.fillRange(0, here, 0);
		double closeness = 0.0;
		for (int i = 0; i < count; i++) {
			scratch.check.tick();
			int from = place[segmentFrom[segments[start + i]]];
			int to = place[segmentTo[segments[start + i]]];
			closeness += (((from.toDouble()) - middle) - ((to.toDouble()) - middleNext)).abs();
			bucketEnd[from]++;
		}
		int sum = 0;
		for (int p = 0; p < here; p++) {
			scratch.check.tick();
			int size = bucketEnd[p];
			bucketEnd[p] = sum;
			sum += size;
		}
		for (int i = 0; i < count; i++) {
			scratch.check.tick();
			int from = place[segmentFrom[segments[start + i]]];
			bucketPlaces[bucketEnd[from]++] = place[segmentTo[segments[start + i]]];
		}
		double crossings = 0.0;
		int entered = 0;
		int begin = 0;
		for (int p = 0; p < here; p++) {
			scratch.check.tick();
			int end = bucketEnd[p];
			for (int k = begin; k < end; k++) {
				int atOrBefore = 0;
				for (int x = bucketPlaces[k] + 1; x > 0; x -= x & (-x)) {
					atOrBefore += tree[x];
				}
				crossings += (entered - atOrBefore).toDouble();
			}
			for (int k = begin; k < end; k++) {
				for (int x = bucketPlaces[k] + 1; x <= width; x += x & (-x)) {
					tree[x]++;
				}
			}
			entered += end - begin;
			begin = end;
		}
		return ((0.02 * closeness) + crossings) + DreadCost.foreign(scratch, r);
	}

	static double foreign(DreadScratch scratch, int r) {
		return scratch.clearFrames ? ((DreadCost.channelPasses(scratch, r).toDouble()) * 1000000.0) : 0.0;
	}

	static int passes(DreadScratch scratch) {
		int passes = scratch.unfit;
		for (int r = 0; (r + 1) < scratch.rankCount; r++) {
			passes += DreadCost.channelPasses(scratch, r);
		}
		return passes;
	}

	static int channelPasses(DreadScratch scratch, int r) {
		int bands = scratch.bandCount;
		Int32List segments = scratch.rankSegments;
		int passes = 0;
		for (int x = scratch.rankSegmentStart[r]; x < scratch.rankSegmentStart[r + 1]; x++) {
			int s = segments[x];
			int e = scratch.segmentEdge[s];
			for (int b = 0; b < bands; b++) {
				scratch.check.tick();
				if ((((scratch.bandFirst[b] <= r) && (scratch.bandLast[b] > r)) && (DreadCost.side(scratch, scratch.segmentFrom[s], r, b) != DreadCost.side(scratch, scratch.segmentTo[s], r + 1, b))) && DreadCost.isForeign(scratch, b, e)) {
					passes++;
				}
			}
		}
		return passes;
	}

	static double foreignSwap(DreadScratch scratch, Int32List upper, int uppers, Int32List lower, int lowers, int r) {
		return DreadCost.crossed(scratch, upper, uppers, lower, lowers, r, -1) + DreadCost.crossed(scratch, lower, lowers, upper, uppers, r, 1);
	}

	static bool isForeign(DreadScratch scratch, int b, int e) {
		return (!DreadCost.holds(scratch, b, scratch.nodeBand[scratch.edgeTail[e]])) && (!DreadCost.holds(scratch, b, scratch.nodeBand[scratch.edgeHead[e]]));
	}

	static bool holds(DreadScratch scratch, int b, int inner) {
		for (int x = inner; x >= 0; x = scratch.bandParent[x]) {
			scratch.check.tick();
			if (x == b) {
				return true;
			}
		}
		return false;
	}

	static int side(DreadScratch scratch, int item, int r, int b) {
		int slot = (r * scratch.bandCount) + b;
		int place = scratch.itemPlace[item];
		return (place < scratch.itemPlace[scratch.borderTop[slot]]) ? (-1) : ((place > scratch.itemPlace[scratch.borderBottom[slot]]) ? 1 : 0);
	}

	static double crossed(DreadScratch scratch, Int32List movers, int moverCount, Int32List passed, int passedCount, int r, int from) {
		double delta = 0.0;
		for (int p = 0; p < passedCount; p++) {
			int top = passed[p];
			if (scratch.itemKind[top] != 2) {
				continue;
			}
			int b = scratch.itemBand[top];
			for (int x = 0; x < moverCount; x++) {
				int a = movers[x];
				for (int o = scratch.itemOutStart[a]; o < scratch.itemOutStart[a + 1]; o++) {
					int s = scratch.itemOut[o];
					if ((scratch.bandLast[b] > r) && DreadCost.isForeign(scratch, b, scratch.segmentEdge[s])) {
						delta += DreadCost.change(DreadCost.side(scratch, scratch.segmentTo[s], r + 1, b), from);
					}
				}
				for (int i = scratch.itemInStart[a]; i < scratch.itemInStart[a + 1]; i++) {
					int s = scratch.itemIn[i];
					if ((scratch.bandFirst[b] < r) && DreadCost.isForeign(scratch, b, scratch.segmentEdge[s])) {
						delta += DreadCost.change(DreadCost.side(scratch, scratch.segmentFrom[s], r - 1, b), from);
					}
				}
			}
		}
		return delta;
	}

	static double change(int far, int from) {
		return (far == from) ? 1000000.0 : ((far == (-from)) ? (-1000000.0) : 0.0);
	}

	static double bands(DreadScratch scratch) {
		int bands = scratch.bandCount;
		Int32List place = scratch.itemPlace;
		Int32List borderTop = scratch.borderTop;
		double cost = 0.0;
		for (int g = 0; g < bands; g++) {
			scratch.check.tick();
			for (int h = g + 1; h < bands; h++) {
				int seen = 0;
				int last = math.min(scratch.bandLast[g], scratch.bandLast[h]);
				for (int r = math.max(scratch.bandFirst[g], scratch.bandFirst[h]); r <= last; r++) {
					int side = (place[borderTop[(r * bands) + g]] < place[borderTop[(r * bands) + h]]) ? 1 : (-1);
					if ((seen != 0) && (side != seen)) {
						cost += 1000000000.0;
					}
					seen = side;
				}
			}
		}
		return cost;
	}

	static double closeness(DreadScratch scratch, Int32List of, int count, int r) {
		Int32List place = scratch.itemPlace;
		Float64List middle = scratch.rankMiddle;
		double sum = 0.0;
		for (int i = 0; i < count; i++) {
			scratch.check.tick();
			int it = of[i];
			for (int o = scratch.itemOutStart[it]; o < scratch.itemOutStart[it + 1]; o++) {
				sum += (((place[it].toDouble()) - middle[r]) - ((place[scratch.segmentTo[scratch.itemOut[o]]].toDouble()) - middle[r + 1])).abs();
			}
			for (int n = scratch.itemInStart[it]; n < scratch.itemInStart[it + 1]; n++) {
				sum += (((place[scratch.segmentFrom[scratch.itemIn[n]]].toDouble()) - middle[r - 1]) - ((place[it].toDouble()) - middle[r])).abs();
			}
		}
		return (0.02 * sum) + DreadCost.held(scratch, of, count, r);
	}

	static double held(DreadScratch scratch, Int32List of, int count, int r) {
		if (scratch.heldWeight <= 0.0) {
			return 0.0;
		}
		int span = (scratch.rankStart[r + 1] - scratch.rankStart[r]) - 1;
		double sum = 0.0;
		for (int i = 0; i < count; i++) {
			double held = scratch.itemHeld[of[i]];
			if (!held.isNaN) {
				sum += ((scratch.itemPlace[of[i]].toDouble()) - (held * (span.toDouble()))).abs();
			}
		}
		return scratch.heldWeight * sum;
	}

	static double allHeld(DreadScratch scratch) {
		if (scratch.heldWeight <= 0.0) {
			return 0.0;
		}
		double sum = 0.0;
		for (int r = 0; r < scratch.rankCount; r++) {
			scratch.check.tick();
			int span = (scratch.rankStart[r + 1] - scratch.rankStart[r]) - 1;
			for (int x = scratch.rankStart[r]; x < scratch.rankStart[r + 1]; x++) {
				int item = scratch.rankItems[x];
				double held = scratch.itemHeld[item];
				if (!held.isNaN) {
					sum += ((scratch.itemPlace[item].toDouble()) - (held * (span.toDouble()))).abs();
				}
			}
		}
		return scratch.heldWeight * sum;
	}
}
