// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class DreadCross {
	static const double BandGap = 30.0;
	static const double BorderGap = 4.0;

	static void run(DreadInput input, DreadScratch scratch) {
		int items = scratch.itemCount;
		int ranks = scratch.rankCount;
		scratch.itemStart = DreadScratch.doubles(scratch.itemStart, items);
		Float64List start = scratch.itemStart;
		Int32List rankItems = scratch.rankItems;
		Int32List rankStart = scratch.rankStart;
		for (int r = 0; r < ranks; r++) {
			for (int x = rankStart[r]; x < rankStart[r + 1]; x++) {
				scratch.check.tick();
				int item = rankItems[x];
				start[item] = (x == rankStart[r]) ? 0.0 : (DreadCross.end(scratch, rankItems[x - 1]) + DreadCross.gap(input, scratch, rankItems[x - 1], item));
			}
		}
		int rounds = math.max(50, (2 * scratch.bandCount) + 2);
		for (int round = 0; round < rounds; round++) {
			bool moved = DreadCross.align(input, scratch, scratch.borderTop);
			moved = DreadCross.align(input, scratch, scratch.borderBottom) || moved;
			if (!moved) {
				break;
			}
		}
		int most = 0;
		for (int i = 0; i < items; i++) {
			scratch.check.tick();
			most = math.max(most, scratch.itemInStart[i + 1] - scratch.itemInStart[i]);
			most = math.max(most, scratch.itemOutStart[i + 1] - scratch.itemOutStart[i]);
		}
		scratch.wanted = DreadScratch.doubles(scratch.wanted, most);
		for (int round = 0; round < 12; round++) {
			DreadCross.straighten(input, scratch);
			for (int r = 1; r < ranks; r++) {
				DreadCross.slide(input, scratch, r, true, (round.remainder(2)) == 0);
				DreadCross.slide(input, scratch, r, true, (round.remainder(2)) != 0);
			}
			for (int r = ranks - 2; r >= 0; r--) {
				DreadCross.slide(input, scratch, r, false, (round.remainder(2)) == 0);
				DreadCross.slide(input, scratch, r, false, (round.remainder(2)) != 0);
			}
		}
		DreadCross.straighten(input, scratch);
	}

	static double centre(DreadScratch scratch, int item) {
		return scratch.itemStart[item] + (scratch.itemBreadth[item] / 2.0);
	}

	static double end(DreadScratch scratch, int item) {
		return scratch.itemStart[item] + scratch.itemBreadth[item];
	}

	static bool pinned(DreadScratch scratch, int item) {
		return (((scratch.holds != null) && (scratch.holds!.nodePin != null)) && (scratch.itemKind[item] == 0)) && (scratch.holds!.nodePin![scratch.itemNode[item]] != 0);
	}

	static double gap(DreadInput input, DreadScratch scratch, int a, int b) {
		int kindA = scratch.itemKind[a];
		int kindB = scratch.itemKind[b];
		return (kindB == 2) ? 30.0 : ((kindA == 2) ? 4.0 : ((kindB == 3) ? 4.0 : ((kindA == 3) ? 30.0 : (((kindA == 1) && (kindB == 1)) ? input.pitch : (((kindA == 1) || (kindB == 1)) ? 22.0 : ((DreadCross.pinned(scratch, a) && DreadCross.pinned(scratch, b)) ? input.pitch : input.nodeGap))))));
	}

	static bool align(DreadInput input, DreadScratch scratch, Int32List border) {
		bool moved = false;
		int bands = scratch.bandCount;
		Float64List start = scratch.itemStart;
		for (int b = 0; b < bands; b++) {
			double line = double.negativeInfinity;
			for (int r = scratch.bandFirst[b]; r <= scratch.bandLast[b]; r++) {
				scratch.check.tick();
				line = math.max(line, start[border[(r * bands) + b]]);
			}
			for (int r = scratch.bandFirst[b]; r <= scratch.bandLast[b]; r++) {
				scratch.check.tick();
				int item = border[(r * bands) + b];
				double delta = line - start[item];
				if (delta > 1E-09) {
					moved = true;
					start[item] = line;
					for (int x = (scratch.rankStart[r] + scratch.itemPlace[item]) + 1; x < scratch.rankStart[r + 1]; x++) {
						scratch.check.tick();
						int before = scratch.rankItems[x - 1];
						int at = scratch.rankItems[x];
						double least = DreadCross.end(scratch, before) + DreadCross.gap(input, scratch, before, at);
						if (start[at] >= least) {
							break;
						}
						start[at] = least;
					}
				}
			}
		}
		return moved;
	}

	static void slide(DreadInput input, DreadScratch scratch, int r, bool fromPrevious, bool downward) {
		int first = scratch.rankStart[r];
		int count = scratch.rankStart[r + 1] - first;
		Int32List rankItems = scratch.rankItems;
		Float64List start = scratch.itemStart;
		Float64List wanted = scratch.wanted;
		Int32List segmentStart = fromPrevious ? scratch.itemInStart : scratch.itemOutStart;
		Int32List segmentsOf = fromPrevious ? scratch.portIn : scratch.portOut;
		for (int step = 0; step < count; step++) {
			scratch.check.tick();
			int i = downward ? step : ((count - 1) - step);
			int item = rankItems[first + i];
			if ((scratch.itemKind[item] == 2) || (scratch.itemKind[item] == 3)) {
				continue;
			}
			int asked = 0;
			for (int x = segmentStart[item]; x < segmentStart[item + 1]; x++) {
				int s = segmentsOf[x];
				wanted[asked++] = fromPrevious ? ((DreadCross.centre(scratch, scratch.segmentFrom[s]) + scratch.segmentFromPort[s]) - scratch.segmentToPort[s]) : ((DreadCross.centre(scratch, scratch.segmentTo[s]) + scratch.segmentToPort[s]) - scratch.segmentFromPort[s]);
			}
			if (asked == 0) {
				continue;
			}
			ArraySort.sortDoubleSpan(wanted, 0, asked);
			double centre = ((asked.remainder(2)) == 1) ? wanted[asked ~/ 2] : ((wanted[(asked ~/ 2) - 1] + wanted[asked ~/ 2]) / 2.0);
			double breadth = scratch.itemBreadth[item];
			double low = (i == 0) ? double.negativeInfinity : (DreadCross.end(scratch, rankItems[(first + i) - 1]) + DreadCross.gap(input, scratch, rankItems[(first + i) - 1], item));
			double high = (i == (count - 1)) ? double.infinity : ((start[rankItems[(first + i) + 1]] - DreadCross.gap(input, scratch, item, rankItems[(first + i) + 1])) - breadth);
			if (low <= high) {
				start[item] = MathClamp.clampDoubleDoubleDouble(centre - (breadth / 2.0), low, high);
			}
		}
	}

	static void straighten(DreadInput input, DreadScratch scratch) {
		double pitch = input.pitch;
		Float64List start = scratch.itemStart;
		Int32List rankItems = scratch.rankItems;
		Int32List chain = scratch.chain;
		for (int e = 0; e < input.edgeCount; e++) {
			scratch.check.tick();
			int from = scratch.chainStart[e];
			int count = scratch.chainStart[e + 1] - from;
			if (count <= 1) {
				continue;
			}
			double low = double.negativeInfinity;
			double high = double.infinity;
			for (int k = 0; (k + 1) < count; k++) {
				int item = scratch.segmentTo[chain[from + k]];
				int r = scratch.itemRank[item];
				int first = scratch.rankStart[r];
				int i = scratch.itemPlace[item];
				int last = (scratch.rankStart[r + 1] - first) - 1;
				low = math.max(low, (i == 0) ? double.negativeInfinity : (DreadCross.end(scratch, rankItems[(first + i) - 1]) + DreadCross.gap(input, scratch, rankItems[(first + i) - 1], item)));
				high = math.min(high, (i == last) ? double.infinity : ((start[rankItems[(first + i) + 1]] - DreadCross.gap(input, scratch, item, rankItems[(first + i) + 1])) - scratch.itemBreadth[item]));
			}
			if (low > high) {
				continue;
			}
			int firstSegment = chain[from];
			int lastSegment = chain[(from + count) - 1];
			double fromSource = (DreadCross.centre(scratch, scratch.segmentFrom[firstSegment]) + scratch.segmentFromPort[firstSegment]) - (pitch / 2.0);
			double fromTarget = (DreadCross.centre(scratch, scratch.segmentTo[lastSegment]) + scratch.segmentToPort[lastSegment]) - (pitch / 2.0);
			double line = ((fromSource >= low) && (fromSource <= high)) ? fromSource : (((fromTarget >= low) && (fromTarget <= high)) ? fromTarget : MathClamp.clampDoubleDoubleDouble(fromSource, low, high));
			for (int k = 0; (k + 1) < count; k++) {
				start[scratch.segmentTo[chain[from + k]]] = line;
			}
		}
	}
}
