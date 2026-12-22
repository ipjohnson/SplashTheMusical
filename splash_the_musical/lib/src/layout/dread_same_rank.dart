// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class DreadSameRank {

	static void run(DreadInput input, DreadScratch scratch) {
		int pairs = input.sameRankCount;
		for (int round = 0; round <= pairs; round++) {
			bool moved = false;
			for (int p = 0; p < pairs; p++) {
				scratch.check.tick();
				moved = DreadSameRank.hold(scratch, scratch.nodeItem[input.sameRankFirst[p]], scratch.nodeItem[input.sameRankSecond[p]]) || moved;
			}
			if (!moved) {
				return;
			}
		}
	}

	static bool hold(DreadScratch scratch, int a, int b) {
		int r = scratch.itemRank[a];
		if (((a == b) || (r != scratch.itemRank[b])) || (scratch.itemPlace[a] < scratch.itemPlace[b])) {
			return false;
		}
		int common = DreadSameRank.common(scratch, scratch.itemBand[a], scratch.itemBand[b]);
		int blockA = DreadSameRank.blockIn(scratch, a, common);
		int blockB = DreadSameRank.blockIn(scratch, b, common);
		if (blockA == blockB) {
			return false;
		}
		if (blockA >= 0) {
			return DreadSameRank.move(scratch, r, common, blockA, blockB, true);
		}
		return (blockB >= 0) && DreadSameRank.move(scratch, r, common, blockB, blockA, false);
	}

	static bool move(DreadScratch scratch, int r, int common, int moving, int other, bool before) {
		int list = (common >= 0) ? scratch.innerList[(r * scratch.bandCount) + common] : scratch.topList[r];
		int start = scratch.listStart[list];
		int count = scratch.listStart[list + 1] - start;
		int at = -1;
		int to = -1;
		for (int x = 0; x < count; x++) {
			scratch.check.tick();
			int block = scratch.blocks[start + x];
			at = (block == moving) ? x : at;
			to = (block == other) ? x : to;
		}
		if (((at < 0) || (to < 0)) || (before ? (at < to) : (at > to))) {
			return false;
		}
		DreadBlocks.move(scratch.blocks, start, at, to);
		DreadBlocks.flattenRank(scratch, r);
		return true;
	}

	static int blockIn(DreadScratch scratch, int item, int common) {
		int band = scratch.itemBand[item];
		if (band == common) {
			return item;
		}
		while (scratch.bandParent[band] != common) {
			scratch.check.tick();
			band = scratch.bandParent[band];
		}
		return -(band + 1);
	}

	static int common(DreadScratch scratch, int x, int y) {
		for (int p = x; p >= 0; p = scratch.bandParent[p]) {
			for (int q = y; q >= 0; q = scratch.bandParent[q]) {
				scratch.check.tick();
				if (p == q) {
					return p;
				}
			}
		}
		return -1;
	}
}
