// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class DreadClauses {

	static bool solve(DreadScratch scratch) {
		int items = scratch.itemCount;
		scratch.itemVar = DreadScratch.ints(scratch.itemVar, items);
		int vars = 0;
		for (int i = 0; i < items; i++) {
			scratch.check.tick();
			scratch.itemVar[i] = -1;
			if ((scratch.itemKind[i] == 2) || (scratch.itemKind[i] == 3)) {
				continue;
			}
			int count = DreadClauses.children(scratch, scratch.itemBand[i]);
			if (count > 0) {
				scratch.itemVar[i] = vars;
				vars += count;
			}
		}
		int literals = 2 * vars;
		scratch.implyStart = DreadScratch.ints(scratch.implyStart, literals + 1);
		scratch.implyStart.fillRange(0, literals + 1, 0);
		int implications = DreadClauses.clauses(scratch, false);
		if (implications < 0) {
			return false;
		}
		for (int l = 0; l < literals; l++) {
			scratch.implyStart[l + 1] += scratch.implyStart[l];
		}
		scratch.implyTo = DreadScratch.ints(scratch.implyTo, implications);
		DreadClauses.clauses(scratch, true);
		for (int l = literals; l > 0; l--) {
			scratch.implyStart[l] = scratch.implyStart[l - 1];
		}
		scratch.implyStart[0] = 0;
		scratch.literalValue = DreadScratch.ints(scratch.literalValue, literals);
		scratch.trail = DreadScratch.ints(scratch.trail, literals);
		scratch.literalValue.fillRange(0, literals, 0);
		scratch.trailLength = 0;
		for (int i = 0; i < items; i++) {
			int first = scratch.itemVar[i];
			if (first < 0) {
				continue;
			}
			int count = DreadClauses.children(scratch, scratch.itemBand[i]);
			for (int t = 0; t < count; t++) {
				int before = 2 * (first + t);
				if (scratch.literalValue[before] != 0) {
					continue;
				}
				int wanted = (scratch.itemStartGap[i] <= t) ? before : (before + 1);
				int mark = scratch.trailLength;
				if (!DreadClauses.set(scratch, wanted)) {
					DreadClauses.undo(scratch, mark);
					if (!DreadClauses.set(scratch, wanted ^ 1)) {
						return false;
					}
				}
				if (scratch.sidesWork > scratch.sideWorkLimit) {
					return false;
				}
			}
		}
		for (int i = 0; i < items; i++) {
			int first = scratch.itemVar[i];
			if (first < 0) {
				continue;
			}
			int count = DreadClauses.children(scratch, scratch.itemBand[i]);
			int gap = 0;
			while ((gap < count) && (scratch.literalValue[2 * (first + gap)] != 1)) {
				gap++;
			}
			scratch.itemGap[i] = gap;
		}
		return true;
	}

	static int clauses(DreadScratch scratch, bool write) {
		int count = 0;
		for (int i = 0; i < scratch.itemCount; i++) {
			int first = scratch.itemVar[i];
			if (first < 0) {
				continue;
			}
			int bands = DreadClauses.children(scratch, scratch.itemBand[i]);
			for (int t = 0; (t + 1) < bands; t++) {
				count += DreadClauses.imply(scratch, write, 2 * (first + t), 2 * ((first + t) + 1));
			}
		}
		for (int s = 0; s < scratch.segmentCount; s++) {
			int a = scratch.segmentFrom[s];
			int c = scratch.segmentTo[s];
			int r = scratch.itemRank[a];
			int e = scratch.segmentEdge[s];
			for (int b = 0; b < scratch.bandCount; b++) {
				scratch.check.tick();
				scratch.sidesWork++;
				if (((scratch.bandFirst[b] > r) || (scratch.bandLast[b] <= r)) || (!DreadCost.isForeign(scratch, b, e))) {
					continue;
				}
				int sideA = DreadClauses.side(scratch, a, b);
				int sideC = DreadClauses.side(scratch, c, b);
				if ((sideA < 0) && (sideC < 0)) {
					if (sideA != sideC) {
						return -1;
					}
				} else if ((sideA >= 0) && (sideC >= 0)) {
					count += DreadClauses.imply(scratch, write, sideA, sideC);
					count += DreadClauses.imply(scratch, write, sideC, sideA);
				} else {
					int literal = (sideA >= 0) ? sideA : sideC;
					int fixedSide = (sideA >= 0) ? sideC : sideA;
					literal = (fixedSide == (-1)) ? literal : (literal ^ 1);
					count += DreadClauses.once(scratch, write, literal ^ 1, literal);
				}
			}
			if (scratch.sidesWork > scratch.sideWorkLimit) {
				return -1;
			}
		}
		return count;
	}

	static int imply(DreadScratch scratch, bool write, int from, int to) {
		DreadClauses.once(scratch, write, from, to);
		DreadClauses.once(scratch, write, to ^ 1, from ^ 1);
		return 2;
	}

	static int once(DreadScratch scratch, bool write, int from, int to) {
		if (write) {
			scratch.implyTo[scratch.implyStart[from]++] = to;
		} else {
			scratch.implyStart[from + 1]++;
		}
		return 1;
	}

	static int side(DreadScratch scratch, int item, int band) {
		int child = band;
		int parent = scratch.bandParent[band];
		while (true) {
			int under = DreadSides.under(scratch, scratch.itemBand[item], parent);
			if (under == (-1)) {
				return 2 * (scratch.itemVar[item] + scratch.groupPlace[child]);
			}
			if (under >= 0) {
				return (scratch.groupPlace[under] < scratch.groupPlace[child]) ? (-1) : (-2);
			}
			child = parent;
			parent = scratch.bandParent[parent];
		}
	}

	static bool set(DreadScratch scratch, int literal) {
		Int32List value = scratch.literalValue;
		if (value[literal] != 0) {
			return value[literal] == 1;
		}
		Int32List trail = scratch.trail;
		int at = scratch.trailLength;
		DreadClauses.assign(scratch, literal);
		while (at < scratch.trailLength) {
			int from = trail[at++];
			for (int x = scratch.implyStart[from]; x < scratch.implyStart[from + 1]; x++) {
				scratch.check.tick();
				scratch.sidesWork++;
				int to = scratch.implyTo[x];
				if (value[to] == (-1)) {
					return false;
				}
				if (value[to] == 0) {
					DreadClauses.assign(scratch, to);
				}
			}
		}
		return true;
	}

	static void assign(DreadScratch scratch, int literal) {
		scratch.literalValue[literal] = 1;
		scratch.literalValue[literal ^ 1] = -1;
		scratch.trail[scratch.trailLength++] = literal;
	}

	static void undo(DreadScratch scratch, int mark) {
		for (int x = mark; x < scratch.trailLength; x++) {
			scratch.literalValue[scratch.trail[x]] = 0;
			scratch.literalValue[scratch.trail[x] ^ 1] = 0;
		}
		scratch.trailLength = mark;
	}

	static int children(DreadScratch scratch, int parent) {
		return scratch.groupChildStart[parent + 2] - scratch.groupChildStart[parent + 1];
	}
}
