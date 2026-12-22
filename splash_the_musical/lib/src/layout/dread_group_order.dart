// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class DreadGroupOrder {

	static void run(DreadScratch scratch) {
		int bands = scratch.bandCount;
		if (bands == 0) {
			return;
		}
		scratch.groupChildStart = DreadScratch.ints(scratch.groupChildStart, bands + 2);
		scratch.groupChildren = DreadScratch.ints(scratch.groupChildren, bands);
		scratch.groupKeys = DreadScratch.doubles(scratch.groupKeys, bands);
		scratch.groupTrial = DreadScratch.ints(scratch.groupTrial, bands);
		scratch.groupBest = DreadScratch.ints(scratch.groupBest, bands);
		scratch.groupIndex = DreadScratch.ints(scratch.groupIndex, bands);
		scratch.groupPlace = DreadScratch.ints(scratch.groupPlace, bands);
		scratch.groupPrefix = DreadScratch.ints(scratch.groupPrefix, bands + 1);
		Int32List start = scratch.groupChildStart;
		Int32List children = scratch.groupChildren;
		start.fillRange(0, bands + 2, 0);
		for (int b = 0; b < bands; b++) {
			start[scratch.bandParent[b] + 2]++;
		}
		for (int p = 0; p <= bands; p++) {
			start[p + 1] += start[p];
		}
		for (int b = 0; b < bands; b++) {
			children[start[scratch.bandParent[b] + 1]++] = b;
		}
		for (int p = bands + 1; p > 0; p--) {
			start[p] = start[p - 1];
		}
		start[0] = 0;
		int longest = 0;
		for (int p = 0; p <= bands; p++) {
			longest = math.max(longest, start[p + 1] - start[p]);
			DreadGroupOrder.byKey(scratch, start[p], start[p + 1] - start[p]);
		}
		if (longest < 2) {
			return;
		}
		int segments = scratch.segmentCount;
		int width = math.min(longest, 64);
		scratch.demandU = DreadScratch.ints(scratch.demandU, segments);
		scratch.demandW = DreadScratch.ints(scratch.demandW, segments);
		scratch.demandUnit = DreadScratch.ints(scratch.demandUnit, segments);
		scratch.demandMask = DreadScratch.bools(scratch.demandMask, segments * width);
		scratch.itemUnit = DreadScratch.ints(scratch.itemUnit, scratch.itemCount);
		scratch.unitItem = DreadScratch.ints(scratch.unitItem, scratch.itemCount);
		scratch.itemUnit.fillRange(0, scratch.itemCount, -1);
		for (int p = 0; p <= bands; p++) {
			int count = start[p + 1] - start[p];
			if ((count >= 2) && (count <= 64)) {
				DreadGroupOrder.order(scratch, p - 1, start[p], count);
			}
		}
	}

	static void byKey(DreadScratch scratch, int begin, int count) {
		Int32List children = scratch.groupChildren;
		Float64List keys = scratch.groupKeys;
		Int32List trial = scratch.groupTrial;
		for (int i = 0; i < count; i++) {
			trial[i] = children[begin + i];
			keys[i] = scratch.bandKey[children[begin + i]];
		}
		DreadSort.sort(trial, keys, count, true);
		for (int i = 0; i < count; i++) {
			children[begin + i] = trial[i];
			scratch.groupPlace[trial[i]] = i;
		}
	}

	static void order(DreadScratch scratch, int parent, int begin, int count) {
		Int32List children = scratch.groupChildren;
		Int32List trial = scratch.groupTrial;
		DreadGroupOrder.byKey(scratch, begin, count);
		Float64List keys = scratch.groupKeys;
		int demands = DreadGroupOrder.demands(scratch, parent, begin, count);
		if (demands == 0) {
			return;
		}
		for (int i = 0; i < count; i++) {
			trial[i] = i;
		}
		double identity = DreadGroupOrder.score(scratch, demands, count);
		if (identity < 1000000000.0) {
			return;
		}
		Int32List best = scratch.groupBest;
		best.setRange(0, count, trial, 0);
		double bestScore = identity;
		int perOrder = ((demands) * 2) * (count + 1);
		int orders = 1;
		for (int i = 2; (i <= count) && ((orders * perOrder) <= 4000000); i++) {
			orders *= i;
		}
		if ((count <= 7) && ((orders * perOrder) <= 4000000)) {
			while (DreadGroupOrder.next(trial, 0, count)) {
				double score = DreadGroupOrder.score(scratch, demands, count);
				if (score < bestScore) {
					bestScore = score;
					best.setRange(0, count, trial, 0);
				}
			}
		} else {
			bestScore = DreadGroupOrder.moves(scratch, demands, count, perOrder, bestScore);
		}
		if ((bestScore / 1000000000.0).floorToDouble() >= (identity / 1000000000.0).floorToDouble()) {
			return;
		}
		for (int i = 0; i < count; i++) {
			scratch.bandKey[children[begin + best[i]]] = keys[i];
			trial[i] = children[begin + best[i]];
		}
		for (int i = 0; i < count; i++) {
			children[begin + i] = trial[i];
			scratch.groupPlace[trial[i]] = i;
		}
	}

	static double moves(DreadScratch scratch, int demands, int count, int perOrder, double bestScore) {
		Int32List trial = scratch.groupTrial;
		Int32List best = scratch.groupBest;
		int work = 0;
		bool moved = true;
		while (moved && ((work + perOrder) <= 4000000)) {
			moved = false;
			for (int i = 0; (i < count) && ((work + perOrder) <= 4000000); i++) {
				for (int j = 0; (j < count) && ((work + perOrder) <= 4000000); j++) {
					if (j == i) {
						continue;
					}
					trial.setRange(0, count, best, 0);
					DreadBlocks.move(trial, 0, i, j);
					work += perOrder;
					double score = DreadGroupOrder.score(scratch, demands, count);
					if (score < bestScore) {
						bestScore = score;
						best.setRange(0, count, trial, 0);
						moved = true;
					}
				}
			}
		}
		return bestScore;
	}

	static int demands(DreadScratch scratch, int parent, int begin, int count) {
		int demands = 0;
		scratch.unitCount = 0;
		List<bool> mask = scratch.demandMask;
		Int32List children = scratch.groupChildren;
		for (int s = 0; s < scratch.segmentCount; s++) {
			scratch.check.tick();
			int a = scratch.segmentFrom[s];
			int c = scratch.segmentTo[s];
			int ua = DreadGroupOrder.under(scratch, scratch.itemBand[a], parent);
			int uc = DreadGroupOrder.under(scratch, scratch.itemBand[c], parent);
			int u = -1;
			int w = -1;
			int unit = -1;
			if ((ua >= 0) && (uc >= 0)) {
				if (ua == uc) {
					continue;
				}
				u = ua;
				w = uc;
			} else if ((ua >= 0) && (uc == (-2))) {
				u = ua;
			} else if ((uc >= 0) && (ua == (-2))) {
				u = uc;
			} else if ((ua == (-1)) && (uc != (-1))) {
				u = uc;
				unit = DreadGroupOrder.unit(scratch, a);
			} else if ((uc == (-1)) && (ua != (-1))) {
				u = ua;
				unit = DreadGroupOrder.unit(scratch, c);
			} else {
				continue;
			}
			int r = scratch.itemRank[a];
			int e = scratch.segmentEdge[s];
			bool any = false;
			for (int j = 0; j < count; j++) {
				int b = children[begin + j];
				bool counts = ((scratch.bandFirst[b] <= r) && (scratch.bandLast[b] > r)) && DreadCost.isForeign(scratch, b, e);
				mask[(demands * count) + j] = counts;
				any |= counts;
			}
			if (!any) {
				continue;
			}
			scratch.demandU[demands] = (u >= 0) ? scratch.groupPlace[u] : (-1);
			scratch.demandW[demands] = (w >= 0) ? scratch.groupPlace[w] : (-1);
			scratch.demandUnit[demands] = unit;
			demands++;
		}
		for (int k = 0; k < scratch.unitCount; k++) {
			scratch.itemUnit[scratch.unitItem[k]] = -1;
		}
		return demands;
	}

	static int unit(DreadScratch scratch, int item) {
		if (scratch.itemUnit[item] < 0) {
			scratch.itemUnit[item] = scratch.unitCount;
			scratch.unitItem[scratch.unitCount] = item;
			scratch.unitCount++;
		}
		return scratch.itemUnit[item];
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

	static double score(DreadScratch scratch, int demands, int count) {
		Int32List trial = scratch.groupTrial;
		Int32List place = scratch.groupIndex;
		Int32List prefix = scratch.groupPrefix;
		List<bool> mask = scratch.demandMask;
		int units = scratch.unitCount;
		int gaps = count + 1;
		scratch.unitGap = DreadScratch.ints(scratch.unitGap, units * gaps);
		Int32List unitGap = scratch.unitGap;
		unitGap.fillRange(0, units * gaps, 0);
		for (int i = 0; i < count; i++) {
			place[trial[i]] = i;
		}
		int passes = 0;
		int distance = 0;
		for (int d = 0; d < demands; d++) {
			scratch.check.tick();
			prefix[0] = 0;
			for (int i = 0; i < count; i++) {
				prefix[i + 1] = prefix[i] + (mask[(d * count) + trial[i]] ? 1 : 0);
			}
			int u = scratch.demandU[d];
			int w = scratch.demandW[d];
			int unit = scratch.demandUnit[d];
			if ((unit < 0) && (w >= 0)) {
				int low = math.min(place[u], place[w]);
				int high = math.max(place[u], place[w]);
				passes += prefix[high] - prefix[low + 1];
				distance += high - low;
			} else if (unit < 0) {
				passes += math.min(prefix[place[u]], prefix[count] - prefix[place[u] + 1]);
			} else {
				int row = unit * gaps;
				for (int g = 0; g < gaps; g++) {
					unitGap[row + g] += (u < 0) ? math.min(prefix[g], prefix[count] - prefix[g]) : ((g <= place[u]) ? (prefix[place[u]] - prefix[g]) : (prefix[g] - prefix[place[u] + 1]));
				}
			}
		}
		for (int k = 0; k < units; k++) {
			scratch.check.tick();
			int least = 2147483647;
			for (int g = 0; g < gaps; g++) {
				least = math.min(least, unitGap[(k * gaps) + g]);
			}
			passes += least;
		}
		return ((passes.toDouble()) * 1000000000.0) + (distance.toDouble());
	}

	static bool next(Int32List order, int begin, int count) {
		int i = (begin + count) - 2;
		while ((i >= begin) && (order[i] >= order[i + 1])) {
			i--;
		}
		if (i < begin) {
			return false;
		}
		int j = (begin + count) - 1;
		while (order[j] <= order[i]) {
			j--;
		}
		DreadGroupOrder.swap(order, i, j);
		int x = i + 1;
		int y = (begin + count) - 1;
		while (x < y) {
			DreadGroupOrder.swap(order, x, y);
			x++;
			y--;
		}
		return true;
	}

	static void swap(Int32List order, int i, int j) {
		int kept = order[i];
		order[i] = order[j];
		order[j] = kept;
	}
}
