// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class DreadBlocks {

	static void run(DreadScratch scratch) {
		if (scratch.clearFrames) {
			DreadGroupOrder.run(scratch);
		}
		int ranks = scratch.rankCount;
		int bands = scratch.bandCount;
		int items = scratch.itemCount;
		scratch.topList = DreadScratch.ints(scratch.topList, ranks);
		scratch.innerList = DreadScratch.ints(scratch.innerList, ranks * bands);
		int lists = 0;
		for (int r = 0; r < ranks; r++) {
			lists++;
			for (int b = 0; b < bands; b++) {
				lists += DreadBlocks.spans(scratch, b, r) ? 1 : 0;
			}
		}
		scratch.listStart = DreadScratch.ints(scratch.listStart, lists + 1);
		scratch.listRank = DreadScratch.ints(scratch.listRank, lists);
		scratch.listCount = lists;
		Int32List listStart = scratch.listStart;
		int l = 0;
		for (int r = 0; r < ranks; r++) {
			scratch.topList[r] = l;
			scratch.listRank[l++] = r;
			for (int b = 0; b < bands; b++) {
				if (DreadBlocks.spans(scratch, b, r)) {
					scratch.innerList[(r * bands) + b] = l;
					scratch.listRank[l++] = r;
				} else {
					scratch.innerList[(r * bands) + b] = -1;
				}
			}
		}
		listStart.fillRange(0, lists + 1, 0);
		for (int r = 0; r < ranks; r++) {
			for (int b = 0; b < bands; b++) {
				if (DreadBlocks.spans(scratch, b, r)) {
					listStart[DreadBlocks.parentList(scratch, b, r) + 1]++;
				}
			}
		}
		for (int i = 0; i < items; i++) {
			scratch.check.tick();
			if (!DreadBlocks.isBorder(scratch, i)) {
				listStart[DreadBlocks.listOf(scratch, i) + 1]++;
			}
		}
		int longestList = 0;
		for (int k = 0; k < lists; k++) {
			scratch.check.tick();
			longestList = math.max(longestList, listStart[k + 1]);
			listStart[k + 1] += listStart[k];
		}
		scratch.blocks = DreadScratch.ints(scratch.blocks, listStart[lists]);
		Int32List blocks = scratch.blocks;
		for (int r = 0; r < ranks; r++) {
			for (int b = 0; b < bands; b++) {
				if (DreadBlocks.spans(scratch, b, r)) {
					blocks[listStart[DreadBlocks.parentList(scratch, b, r)]++] = -(b + 1);
				}
			}
		}
		for (int i = 0; i < items; i++) {
			scratch.check.tick();
			if (!DreadBlocks.isBorder(scratch, i)) {
				blocks[listStart[DreadBlocks.listOf(scratch, i)]++] = i;
			}
		}
		for (int k = lists; k > 0; k--) {
			listStart[k] = listStart[k - 1];
		}
		listStart[0] = 0;
		scratch.sortBlocks = DreadScratch.ints(scratch.sortBlocks, longestList);
		scratch.sortKeys = DreadScratch.doubles(scratch.sortKeys, longestList);
		for (int k = 0; k < lists; k++) {
			scratch.check.tick();
			int start = listStart[k];
			int count = listStart[k + 1] - start;
			for (int i = 0; i < count; i++) {
				int block = blocks[start + i];
				scratch.sortBlocks[i] = block;
				scratch.sortKeys[i] = (block >= 0) ? scratch.itemKey[block] : scratch.bandKey[(-block) - 1];
			}
			DreadSort.sort(scratch.sortBlocks, scratch.sortKeys, count, true);
			blocks.setRange(start, start + count, scratch.sortBlocks, 0);
		}
		if (scratch.clearFrames) {
			DreadSides.run(scratch);
		}
		scratch.flattenList = DreadScratch.ints(scratch.flattenList, bands + 1);
		scratch.flattenAt = DreadScratch.ints(scratch.flattenAt, bands + 1);
		scratch.flattenSlot = DreadScratch.ints(scratch.flattenSlot, bands + 1);
		DreadBlocks.segmentsOfRanks(scratch);
		scratch.rankStart = DreadScratch.ints(scratch.rankStart, ranks + 1);
		scratch.rankItems = DreadScratch.ints(scratch.rankItems, items);
		scratch.itemPlace = DreadScratch.ints(scratch.itemPlace, items);
		Int32List rankStart = scratch.rankStart;
		rankStart.fillRange(0, ranks + 1, 0);
		for (int i = 0; i < items; i++) {
			scratch.check.tick();
			rankStart[scratch.itemRank[i] + 1]++;
		}
		for (int r = 0; r < ranks; r++) {
			rankStart[r + 1] += rankStart[r];
		}
		DreadBlocks.flatten(scratch);
	}

	static void flattenRank(DreadScratch scratch, int r) {
		Int32List rankItems = scratch.rankItems;
		int first = scratch.rankStart[r];
		int at = DreadBlocks.lay(scratch, scratch.topList[r], -1, r, rankItems, first);
		for (int i = first; i < at; i++) {
			scratch.itemPlace[rankItems[i]] = i - first;
		}
	}

	static void flatten(DreadScratch scratch) {
		for (int r = 0; r < scratch.rankCount; r++) {
			DreadBlocks.flattenRank(scratch, r);
		}
	}

	static int itemsOf(DreadScratch scratch, int block, int r, Int32List into) {
		if (block >= 0) {
			into[0] = block;
			return 1;
		}
		int slot = ((r * scratch.bandCount) - block) - 1;
		return DreadBlocks.lay(scratch, scratch.innerList[slot], slot, r, into, 0);
	}

	static int listOf(DreadScratch scratch, int item) {
		int band = scratch.itemBand[item];
		int r = scratch.itemRank[item];
		return (band >= 0) ? scratch.innerList[(r * scratch.bandCount) + band] : scratch.topList[r];
	}

	static void move(Int32List blocks, int start, int from, int to) {
		int block = blocks[start + from];
		if (from < to) {
			for (int x = start + from; x < (start + to); x++) {
				blocks[x] = blocks[x + 1];
			}
		} else {
			for (int x = start + from; x > (start + to); x--) {
				blocks[x] = blocks[x - 1];
			}
		}
		blocks[start + to] = block;
	}

	static void segmentsOfRanks(DreadScratch scratch) {
		int ranks = scratch.rankCount;
		int segments = scratch.segmentCount;
		scratch.rankSegmentStart = DreadScratch.ints(scratch.rankSegmentStart, ranks + 1);
		scratch.rankSegments = DreadScratch.ints(scratch.rankSegments, segments);
		Int32List start = scratch.rankSegmentStart;
		start.fillRange(0, ranks + 1, 0);
		for (int s = 0; s < segments; s++) {
			start[scratch.itemRank[scratch.segmentFrom[s]] + 1]++;
		}
		for (int r = 0; r < ranks; r++) {
			start[r + 1] += start[r];
		}
		for (int s = 0; s < segments; s++) {
			scratch.rankSegments[start[scratch.itemRank[scratch.segmentFrom[s]]]++] = s;
		}
		for (int r = ranks; r > 0; r--) {
			start[r] = start[r - 1];
		}
		start[0] = 0;
	}

	static int lay(DreadScratch scratch, int list, int slot, int r, Int32List into, int at) {
		Int32List blocks = scratch.blocks;
		Int32List listStart = scratch.listStart;
		Int32List lists = scratch.flattenList;
		Int32List places = scratch.flattenAt;
		Int32List slots = scratch.flattenSlot;
		int bands = scratch.bandCount;
		if (slot >= 0) {
			into[at++] = scratch.borderTop[slot];
		}
		int depth = 0;
		lists[0] = list;
		places[0] = listStart[list];
		slots[0] = slot;
		while (depth >= 0) {
			int x = places[depth];
			if (x == listStart[lists[depth] + 1]) {
				if (slots[depth] >= 0) {
					into[at++] = scratch.borderBottom[slots[depth]];
				}
				depth--;
				continue;
			}
			places[depth] = x + 1;
			int block = blocks[x];
			if (block >= 0) {
				into[at++] = block;
				continue;
			}
			int inner = ((r * bands) - block) - 1;
			into[at++] = scratch.borderTop[inner];
			depth++;
			lists[depth] = scratch.innerList[inner];
			places[depth] = listStart[lists[depth]];
			slots[depth] = inner;
		}
		return at;
	}

	static int parentList(DreadScratch scratch, int b, int r) {
		int parent = scratch.bandParent[b];
		return (parent >= 0) ? scratch.innerList[(r * scratch.bandCount) + parent] : scratch.topList[r];
	}

	static bool isBorder(DreadScratch scratch, int item) {
		return (scratch.itemKind[item] == 2) || (scratch.itemKind[item] == 3);
	}

	static bool spans(DreadScratch scratch, int band, int r) {
		return (r >= scratch.bandFirst[band]) && (r <= scratch.bandLast[band]);
	}
}
