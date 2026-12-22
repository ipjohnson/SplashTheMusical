// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class DreadSwapRule {

	static void run(DreadInput input, DreadScratch scratch, DreadOptions options) {
		int n = input.nodeCount;
		int m = input.edgeCount;
		int ranks = scratch.rankCount;
		scratch.headStart = DreadScratch.ints(scratch.headStart, n + 1);
		scratch.headEdges = DreadScratch.ints(scratch.headEdges, m);
		scratch.freshCost = DreadScratch.doubles(scratch.freshCost, ranks);
		scratch.marked = DreadScratch.bools(scratch.marked, ranks + 1);
		scratch.touched = DreadScratch.ints(scratch.touched, ranks);
		scratch.affected = DreadScratch.ints(scratch.affected, ranks + 1);
		scratch.marked.fillRange(0, ranks + 1, false);
		Int32List headStart = scratch.headStart;
		headStart.fillRange(0, n + 1, 0);
		for (int e = 0; e < m; e++) {
			scratch.check.tick();
			if (!scratch.edgeSkipped[e]) {
				headStart[scratch.edgeHead[e] + 1]++;
			}
		}
		for (int v = 0; v < n; v++) {
			headStart[v + 1] += headStart[v];
		}
		for (int e = 0; e < m; e++) {
			scratch.check.tick();
			if (!scratch.edgeSkipped[e]) {
				scratch.headEdges[headStart[scratch.edgeHead[e]]++] = e;
			}
		}
		for (int v = n; v > 0; v--) {
			headStart[v] = headStart[v - 1];
		}
		headStart[0] = 0;
		int checks = options.checks(scratch.itemCount);
		int trades = options.trades(scratch.itemCount);
		int compares = options.compares(scratch.itemCount);
		for (int round = 0; (round < 100) && DreadSwapRule.uncross(scratch, checks, trades, compares, m); round++) {
		}
	}

	static bool uncross(DreadScratch scratch, int checks, int trades, int compares, int m) {
		Int32List tailStart = scratch.tailStart;
		Int32List tailEdges = scratch.tailEdges;
		Int32List headStart = scratch.headStart;
		Int32List headEdges = scratch.headEdges;
		for (int e1 = 0; e1 < m; e1++) {
			if (scratch.edgeSkipped[e1]) {
				continue;
			}
			int a = scratch.edgeTail[e1];
			int b = scratch.edgeHead[e1];
			int i = DreadSwapRule.indexOf(tailEdges, tailStart[a], tailStart[a + 1], e1) + 1;
			int j = DreadSwapRule.indexOf(headEdges, headStart[b], headStart[b + 1], e1) + 1;
			int iEnd = tailStart[a + 1];
			int jEnd = headStart[b + 1];
			while ((i < iEnd) || (j < jEnd)) {
				scratch.check.tick();
				scratch.checked_++;
				if (((scratch.checked_ > checks) || (scratch.trades >= trades)) || (scratch.compared > compares)) {
					return false;
				}
				bool fromSource = (j >= jEnd) || ((i < iEnd) && (tailEdges[i] <= headEdges[j]));
				int e2 = fromSource ? tailEdges[i++] : headEdges[j++];
				if (DreadSwapRule.tryTrade(scratch, e1, e2, fromSource)) {
					return true;
				}
			}
		}
		return false;
	}

	static bool tryTrade(DreadScratch scratch, int e1, int e2, bool fromSource) {
		Int32List place = scratch.itemPlace;
		int length = math.min(scratch.chainStart[e1 + 1] - scratch.chainStart[e1], scratch.chainStart[e2 + 1] - scratch.chainStart[e2]);
		int first = (place[DreadSwapRule.pathItem(scratch, e1, 0, fromSource)] - place[DreadSwapRule.pathItem(scratch, e2, 0, fromSource)]).sign;
		int flip = -1;
		for (int k = 1; (first != 0) && (k < length); k++) {
			int sign = (place[DreadSwapRule.pathItem(scratch, e1, k, fromSource)] - place[DreadSwapRule.pathItem(scratch, e2, k, fromSource)]).sign;
			if (sign == 0) {
				break;
			}
			if (sign != first) {
				flip = k;
				break;
			}
		}
		if (flip < 0) {
			return false;
		}
		int traded = 0;
		bool whole = true;
		for (int k = 0; (k < flip) && whole; k++) {
			int x = DreadSwapRule.pathItem(scratch, e1, k, fromSource);
			int y = DreadSwapRule.pathItem(scratch, e2, k, fromSource);
			whole = ((scratch.itemKind[x] == 1) && (scratch.itemKind[y] == 1)) && DreadSwapRule.trade(scratch, x, y);
			traded += whole ? 1 : 0;
		}
		if (!whole) {
			DreadSwapRule.undo(scratch, e1, e2, fromSource, traded);
			return false;
		}
		scratch.trades++;
		Int32List touched = scratch.touched;
		Int32List affected = scratch.affected;
		List<bool> marked = scratch.marked;
		int affectedCount = 0;
		for (int k = 0; k < traded; k++) {
			int r = scratch.itemRank[DreadSwapRule.pathItem(scratch, e1, k, fromSource)];
			touched[k] = r;
			DreadBlocks.flattenRank(scratch, r);
		}
		for (int t = 0; t < traded; t++) {
			for (int q = touched[t] - 1; q <= touched[t]; q++) {
				if ((q >= 0) && (!marked[q])) {
					marked[q] = true;
					affected[affectedCount++] = q;
				}
			}
		}
		double best = scratch.orderCost;
		double cost = best;
		for (int x = 0; x < affectedCount; x++) {
			int q = affected[x];
			marked[q] = false;
			scratch.freshCost[q] = DreadCost.channel(scratch, q);
			cost += scratch.freshCost[q] - scratch.channelCost[q];
		}
		if (cost < (best - 1E-09)) {
			scratch.orderCost = cost;
			for (int x = 0; x < affectedCount; x++) {
				scratch.channelCost[affected[x]] = scratch.freshCost[affected[x]];
			}
			scratch.swaps++;
			return true;
		}
		DreadSwapRule.undo(scratch, e1, e2, fromSource, traded);
		for (int t = 0; t < traded; t++) {
			DreadBlocks.flattenRank(scratch, touched[t]);
		}
		return false;
	}

	static void undo(DreadScratch scratch, int e1, int e2, bool fromSource, int traded) {
		for (int k = 0; k < traded; k++) {
			DreadSwapRule.trade(scratch, DreadSwapRule.pathItem(scratch, e1, k, fromSource), DreadSwapRule.pathItem(scratch, e2, k, fromSource));
		}
	}

	static int pathItem(DreadScratch scratch, int e, int k, bool fromSource) {
		return fromSource ? scratch.segmentTo[scratch.chain[scratch.chainStart[e] + k]] : scratch.segmentFrom[scratch.chain[(scratch.chainStart[e + 1] - 1) - k]];
	}

	static bool trade(DreadScratch scratch, int x, int y) {
		int list = DreadBlocks.listOf(scratch, x);
		if (list != DreadBlocks.listOf(scratch, y)) {
			return false;
		}
		int start = scratch.listStart[list];
		int end = scratch.listStart[list + 1];
		int i = DreadSwapRule.indexOf(scratch.blocks, start, end, x);
		int j = DreadSwapRule.indexOf(scratch.blocks, start, end, y);
		if ((i < 0) || (j < 0)) {
			return false;
		}
		scratch.blocks[i] = y;
		scratch.blocks[j] = x;
		return true;
	}

	static int indexOf(Int32List array, int start, int end, int value) {
		for (int x = start; x < end; x++) {
			if (array[x] == value) {
				return x;
			}
		}
		return -1;
	}
}
