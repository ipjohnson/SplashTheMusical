// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class DreadSides {

	static void run(DreadScratch scratch) {
		int bands = scratch.bandCount;
		if (bands == 0) {
			return;
		}
		int items = scratch.itemCount;
		scratch.itemGap = DreadScratch.ints(scratch.itemGap, items);
		scratch.itemStartGap = DreadScratch.ints(scratch.itemStartGap, items);
		scratch.bandItemStart = DreadScratch.ints(scratch.bandItemStart, bands + 2);
		scratch.bandItems = DreadScratch.ints(scratch.bandItems, items);
		scratch.sidesMoved = DreadScratch.bools(scratch.sidesMoved, bands + 1);
		scratch.itemUnit = DreadScratch.ints(scratch.itemUnit, items);
		scratch.unitItem = DreadScratch.ints(scratch.unitItem, items);
		scratch.itemUnit.fillRange(0, items, -1);
		Int32List start = scratch.bandItemStart;
		start.fillRange(0, bands + 2, 0);
		for (int i = 0; i < items; i++) {
			scratch.check.tick();
			if (!DreadSides.isBorder(scratch, i)) {
				start[scratch.itemBand[i] + 2]++;
			}
		}
		for (int p = 0; p <= bands; p++) {
			start[p + 1] += start[p];
		}
		for (int i = 0; i < items; i++) {
			scratch.check.tick();
			if (!DreadSides.isBorder(scratch, i)) {
				scratch.bandItems[start[scratch.itemBand[i] + 1]++] = i;
			}
		}
		for (int p = bands + 1; p > 0; p--) {
			start[p] = start[p - 1];
		}
		start[0] = 0;
		scratch.sidesWork = 0;
		scratch.itemCut = DreadScratch.ints(scratch.itemCut, items);
		for (int p = 0; p <= bands; p++) {
			DreadSides.startGaps(scratch, p - 1);
		}
		scratch.sidesMoved.fillRange(0, bands + 1, false);
		scratch.sideOrders = 0;
		scratch.sidesCut = false;
		if ((!DreadClauses.solve(scratch)) && (!DreadSides.orders(scratch))) {
			scratch.sidesCut = true;
			for (int p = 0; p <= bands; p++) {
				DreadSides.startGaps(scratch, p - 1);
			}
			bool moved = true;
			for (int pass = 0; (pass < 4) && moved; pass++) {
				moved = false;
				for (int p = 0; p <= bands; p++) {
					moved |= DreadSides.place(scratch, p - 1);
				}
			}
		}
		for (int p = 0; p <= bands; p++) {
			for (int x = start[p]; x < start[p + 1]; x++) {
				int item = scratch.bandItems[x];
				scratch.sidesMoved[p] |= (scratch.groupChildStart[p + 1] > scratch.groupChildStart[p]) && (scratch.itemGap[item] != scratch.itemStartGap[item]);
			}
		}
		for (int r = 0; r < scratch.rankCount; r++) {
			if (scratch.sidesMoved[0]) {
				DreadSides.reorder(scratch, scratch.topList[r]);
			}
			for (int b = 0; b < bands; b++) {
				int list = scratch.innerList[(r * bands) + b];
				if ((list >= 0) && scratch.sidesMoved[b + 1]) {
					DreadSides.reorder(scratch, list);
				}
			}
		}
	}

	static bool orders(DreadScratch scratch) {
		int bands = scratch.bandCount;
		Int32List start = scratch.groupChildStart;
		Int32List children = scratch.groupChildren;
		scratch.groupBase = DreadScratch.ints(scratch.groupBase, bands);
		scratch.groupPerm = DreadScratch.ints(scratch.groupPerm, bands);
		scratch.groupKeyAt = DreadScratch.doubles(scratch.groupKeyAt, bands);
		int orders = 1;
		for (int p = 0; p <= bands; p++) {
			for (int i = 2; (i <= (start[p + 1] - start[p])) && (orders <= 5040); i++) {
				orders *= i;
			}
		}
		if ((orders <= 1) || (orders > 5040)) {
			return false;
		}
		for (int x = 0; x < bands; x++) {
			scratch.groupBase[x] = children[x];
			scratch.groupKeyAt[x] = scratch.bandKey[children[x]];
		}
		for (int p = 0; p <= bands; p++) {
			for (int x = start[p]; x < start[p + 1]; x++) {
				scratch.groupPerm[x] = x - start[p];
			}
		}
		while (DreadSides.nextOrder(scratch)) {
			scratch.sideOrders++;
			DreadSides.arrange(scratch);
			if (DreadClauses.solve(scratch)) {
				for (int p = 0; p <= bands; p++) {
					for (int x = start[p]; x < start[p + 1]; x++) {
						scratch.bandKey[children[x]] = scratch.groupKeyAt[x];
						scratch.sidesMoved[p] |= children[x] != scratch.groupBase[x];
					}
				}
				return true;
			}
			if (scratch.sidesWork > scratch.sideWorkLimit) {
				break;
			}
		}
		for (int p = 0; p <= bands; p++) {
			for (int x = start[p]; x < start[p + 1]; x++) {
				scratch.groupPerm[x] = x - start[p];
			}
		}
		DreadSides.arrange(scratch);
		return false;
	}

	static bool nextOrder(DreadScratch scratch) {
		Int32List start = scratch.groupChildStart;
		for (int p = 0; p <= scratch.bandCount; p++) {
			int count = start[p + 1] - start[p];
			if (count < 2) {
				continue;
			}
			if (DreadGroupOrder.next(scratch.groupPerm, start[p], count)) {
				return true;
			}
			for (int x = start[p]; x < start[p + 1]; x++) {
				scratch.groupPerm[x] = x - start[p];
			}
		}
		return false;
	}

	static void arrange(DreadScratch scratch) {
		Int32List start = scratch.groupChildStart;
		for (int p = 0; p <= scratch.bandCount; p++) {
			for (int x = start[p]; x < start[p + 1]; x++) {
				int band = scratch.groupBase[start[p] + scratch.groupPerm[x]];
				scratch.groupChildren[x] = band;
				scratch.groupPlace[band] = x - start[p];
			}
		}
	}

	static void startGaps(DreadScratch scratch, int parent) {
		int begin = scratch.groupChildStart[parent + 1];
		int count = scratch.groupChildStart[parent + 2] - begin;
		for (int x = scratch.bandItemStart[parent + 1]; x < scratch.bandItemStart[parent + 2]; x++) {
			scratch.check.tick();
			int item = scratch.bandItems[x];
			int gap = 0;
			while ((gap < count) && (scratch.bandKey[scratch.groupChildren[begin + gap]] <= scratch.itemKey[item])) {
				gap++;
			}
			scratch.itemStartGap[item] = gap;
			scratch.itemGap[item] = gap;
		}
	}

	static bool place(DreadScratch scratch, int parent) {
		Int32List childStart = scratch.groupChildStart;
		int begin = childStart[parent + 1];
		int count = childStart[parent + 2] - begin;
		int first = scratch.bandItemStart[parent + 1];
		int end = scratch.bandItemStart[parent + 2];
		if (((count == 0) || (first == end)) || (scratch.sidesWork > scratch.sideWorkLimit)) {
			return false;
		}
		int loose = end - first;
		for (int x = first; x < end; x++) {
			int item = scratch.bandItems[x];
			scratch.itemCut[item] = -1;
			scratch.itemUnit[item] = x - first;
			scratch.unitItem[x - first] = item;
		}
		int degree = 0;
		for (int x = first; x < end; x++) {
			int item = scratch.bandItems[x];
			degree += ((scratch.itemOutStart[item + 1] - scratch.itemOutStart[item]) + scratch.itemInStart[item + 1]) - scratch.itemInStart[item];
		}
		int nodes = loose + 2;
		int arcs = 2 * (loose + degree);
		scratch.flowHead = DreadScratch.ints(scratch.flowHead, nodes);
		scratch.flowVia = DreadScratch.ints(scratch.flowVia, nodes);
		scratch.flowQueue = DreadScratch.ints(scratch.flowQueue, nodes);
		scratch.flowNext = DreadScratch.ints(scratch.flowNext, arcs);
		scratch.flowTo = DreadScratch.ints(scratch.flowTo, arcs);
		scratch.flowCap = DreadScratch.ints(scratch.flowCap, arcs);
		bool finished = true;
		for (int t = 0; (t < count) && finished; t++) {
			finished = DreadSides.cut(scratch, parent, t, first, end);
		}
		bool moved = false;
		for (int x = first; x < end; x++) {
			int item = scratch.bandItems[x];
			scratch.itemUnit[item] = -1;
			int gap = (!finished) ? scratch.itemGap[item] : ((scratch.itemCut[item] < 0) ? count : scratch.itemCut[item]);
			moved |= gap != scratch.itemGap[item];
			scratch.itemGap[item] = gap;
		}
		return moved;
	}

	static bool cut(DreadScratch scratch, int parent, int t, int first, int end) {
		int band = scratch.groupChildren[scratch.groupChildStart[parent + 1] + t];
		int loose = end - first;
		int source = loose;
		int sink = loose + 1;
		scratch.flowSource = source;
		scratch.flowHead.fillRange(0, loose + 2, -1);
		scratch.flowArcs = 0;
		for (int x = first; x < end; x++) {
			scratch.check.tick();
			int item = scratch.bandItems[x];
			int node = x - first;
			if (scratch.itemCut[item] >= 0) {
				DreadSides.arc(scratch, source, node, 536870912, 0);
			} else if (scratch.itemGap[item] <= t) {
				DreadSides.arc(scratch, source, node, 1, 0);
			} else {
				DreadSides.arc(scratch, node, sink, 1, 0);
			}
			for (int o = scratch.itemOutStart[item]; o < scratch.itemOutStart[item + 1]; o++) {
				int s = scratch.itemOut[o];
				DreadSides.ask(scratch, parent, t, band, node, scratch.segmentTo[s], scratch.itemRank[item], scratch.segmentEdge[s]);
			}
			for (int i = scratch.itemInStart[item]; i < scratch.itemInStart[item + 1]; i++) {
				int s = scratch.itemIn[i];
				DreadSides.ask(scratch, parent, t, band, node, scratch.segmentFrom[s], scratch.itemRank[item] - 1, scratch.segmentEdge[s]);
			}
		}
		if (!DreadSides.flow(scratch, source, sink, loose + 2)) {
			return false;
		}
		Int32List queue = scratch.flowQueue;
		Int32List via = scratch.flowVia;
		via.fillRange(0, loose + 2, -2);
		via[source] = -1;
		queue[0] = source;
		int tail = 1;
		for (int head = 0; head < tail; head++) {
			for (int a = scratch.flowHead[queue[head]]; a >= 0; a = scratch.flowNext[a]) {
				scratch.check.tick();
				int to = scratch.flowTo[a];
				if ((scratch.flowCap[a] > 0) && (via[to] == (-2))) {
					via[to] = a;
					queue[tail++] = to;
				}
			}
		}
		for (int x = first; x < end; x++) {
			int item = scratch.bandItems[x];
			if ((via[x - first] != (-2)) && (scratch.itemCut[item] < 0)) {
				scratch.itemCut[item] = t;
			}
		}
		return true;
	}

	static void ask(DreadScratch scratch, int parent, int t, int band, int node, int other, int r, int edge) {
		if ((scratch.bandFirst[band] > r) || (scratch.bandLast[band] <= r)) {
			return;
		}
		int under = DreadSides.under(scratch, scratch.itemBand[other], parent);
		if (under == band) {
			DreadSides.inside(scratch, band, node, other, r, edge);
			return;
		}
		if (!DreadCost.isForeign(scratch, band, edge)) {
			return;
		}
		if (under == (-1)) {
			int at = scratch.itemUnit[other];
			if (at > node) {
				DreadSides.arc(scratch, node, at, 1000, 1000);
			}
			return;
		}
		bool near = (under >= 0) ? (scratch.groupPlace[under] < t) : DreadSides.outsideNear(scratch, other, parent);
		if (near) {
			DreadSides.arc(scratch, scratch.flowSource, node, 1000, 0);
		} else {
			DreadSides.arc(scratch, node, scratch.flowSource + 1, 1000, 0);
		}
	}

	static void inside(DreadScratch scratch, int band, int node, int other, int r, int edge) {
		int near = 0;
		int far = 0;
		int level = scratch.itemBand[other];
		int place = scratch.itemGap[other];
		int child = -1;
		while (true) {
			int begin = scratch.groupChildStart[level + 1];
			int count = scratch.groupChildStart[level + 2] - begin;
			for (int j = 0; j < count; j++) {
				scratch.check.tick();
				int b = scratch.groupChildren[begin + j];
				if ((((b != child) && (scratch.bandFirst[b] <= r)) && (scratch.bandLast[b] > r)) && DreadCost.isForeign(scratch, b, edge)) {
					near += (j < place) ? 1 : 0;
					far += (j < place) ? 0 : 1;
				}
			}
			if (level == band) {
				break;
			}
			child = level;
			place = scratch.groupPlace[level];
			level = scratch.bandParent[level];
		}
		if (near < far) {
			DreadSides.arc(scratch, scratch.flowSource, node, 1000 * (far - near), 0);
		} else if (far < near) {
			DreadSides.arc(scratch, node, scratch.flowSource + 1, 1000 * (near - far), 0);
		}
	}

	static bool outsideNear(DreadScratch scratch, int item, int parent) {
		int child = parent;
		int above = scratch.bandParent[parent];
		while (true) {
			scratch.check.tick();
			int under = DreadSides.under(scratch, scratch.itemBand[item], above);
			if (under == (-1)) {
				return scratch.itemGap[item] <= scratch.groupPlace[child];
			}
			if (under >= 0) {
				return scratch.groupPlace[under] < scratch.groupPlace[child];
			}
			child = above;
			above = scratch.bandParent[above];
		}
	}

	static int under(DreadScratch scratch, int band, int parent) {
		int child = -1;
		for (int b = band; ; b = scratch.bandParent[b]) {
			scratch.check.tick();
			if (b == parent) {
				return child;
			}
			if (b < 0) {
				return -2;
			}
			child = b;
		}
	}

	static void arc(DreadScratch scratch, int from, int to, int capacity, int back) {
		int a = scratch.flowArcs;
		scratch.flowTo[a] = to;
		scratch.flowCap[a] = capacity;
		scratch.flowNext[a] = scratch.flowHead[from];
		scratch.flowHead[from] = a;
		scratch.flowTo[a + 1] = from;
		scratch.flowCap[a + 1] = back;
		scratch.flowNext[a + 1] = scratch.flowHead[to];
		scratch.flowHead[to] = a + 1;
		scratch.flowArcs = a + 2;
	}

	static bool flow(DreadScratch scratch, int source, int sink, int nodes) {
		Int32List queue = scratch.flowQueue;
		Int32List via = scratch.flowVia;
		while (true) {
			via.fillRange(0, nodes, -2);
			via[source] = -1;
			queue[0] = source;
			int tail = 1;
			for (int head = 0; (head < tail) && (via[sink] == (-2)); head++) {
				for (int a = scratch.flowHead[queue[head]]; a >= 0; a = scratch.flowNext[a]) {
					scratch.check.tick();
					scratch.sidesWork++;
					int to = scratch.flowTo[a];
					if ((scratch.flowCap[a] > 0) && (via[to] == (-2))) {
						via[to] = a;
						queue[tail++] = to;
					}
				}
			}
			if (scratch.sidesWork > scratch.sideWorkLimit) {
				return false;
			}
			if (via[sink] == (-2)) {
				return true;
			}
			int least = 2147483647;
			for (int v = sink; v != source; v = scratch.flowTo[via[v] ^ 1]) {
				least = math.min(least, scratch.flowCap[via[v]]);
			}
			for (int v = sink; v != source; v = scratch.flowTo[via[v] ^ 1]) {
				scratch.flowCap[via[v]] -= least;
				scratch.flowCap[via[v] ^ 1] += least;
			}
		}
	}

	static void reorder(DreadScratch scratch, int l) {
		int start = scratch.listStart[l];
		int count = scratch.listStart[l + 1] - start;
		Int32List blocks = scratch.blocks;
		for (int i = 0; i < count; i++) {
			int block = blocks[start + i];
			scratch.sortBlocks[i] = block;
			scratch.sortKeys[i] = (block >= 0) ? ((scratch.itemGap[block].toDouble()) + ((0.4 * (i.toDouble())) / (count.toDouble()))) : ((scratch.groupPlace[(-block) - 1].toDouble()) + 0.5);
		}
		DreadSort.sort(scratch.sortBlocks, scratch.sortKeys, count, false);
		blocks.setRange(start, start + count, scratch.sortBlocks, 0);
	}

	static bool isBorder(DreadScratch scratch, int item) {
		return (scratch.itemKind[item] == 2) || (scratch.itemKind[item] == 3);
	}
}
