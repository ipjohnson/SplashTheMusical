// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class DreadRanks {

	static void run(DreadInput input, DreadScratch scratch) {
		int n = input.nodeCount;
		int m = input.edgeCount;
		int bands = scratch.bandCount;
		scratch.nodeRank = DreadScratch.ints(scratch.nodeRank, n);
		scratch.tailStart = DreadScratch.ints(scratch.tailStart, n + 1);
		scratch.tailEdges = DreadScratch.ints(scratch.tailEdges, m);
		scratch.inDegree = DreadScratch.ints(scratch.inDegree, n);
		scratch.waiting = DreadScratch.ints(scratch.waiting, n);
		scratch.queue = DreadScratch.ints(scratch.queue, n);
		scratch.bandSinkRank = DreadScratch.ints(scratch.bandSinkRank, bands);
		scratch.bandFirst = DreadScratch.ints(scratch.bandFirst, bands);
		scratch.bandLast = DreadScratch.ints(scratch.bandLast, bands);
		scratch.bandKey = DreadScratch.doubles(scratch.bandKey, bands);
		Int32List? pins = (scratch.holds == null) ? null : scratch.holds!.nodePin;
		Int32List rank = scratch.nodeRank;
		Int32List tailStart = scratch.tailStart;
		Int32List tailEdges = scratch.tailEdges;
		Int32List head = scratch.edgeHead;
		Int32List indeg = scratch.inDegree;
		Int32List waiting = scratch.waiting;
		Int32List cls = scratch.nodeClass;
		Int32List classNext = scratch.classNext;
		rank.fillRange(0, n, 0);
		indeg.fillRange(0, n, 0);
		tailStart.fillRange(0, n + 1, 0);
		for (int e = 0; e < m; e++) {
			scratch.check.tick();
			if (!scratch.edgeSkipped[e]) {
				tailStart[scratch.edgeTail[e] + 1]++;
				indeg[cls[head[e]]]++;
			}
		}
		for (int v = 0; v < n; v++) {
			scratch.check.tick();
			tailStart[v + 1] += tailStart[v];
		}
		waiting.setRange(0, n, tailStart, 0);
		for (int e = 0; e < m; e++) {
			scratch.check.tick();
			if (!scratch.edgeSkipped[e]) {
				tailEdges[waiting[scratch.edgeTail[e]]++] = e;
			}
		}
		waiting.setRange(0, n, indeg, 0);
		Int32List queue = scratch.queue;
		int queued = 0;
		for (int i = 0; i < n; i++) {
			int v = scratch.nodeOrder[i];
			if ((cls[v] == v) && (waiting[v] == 0)) {
				queue[queued++] = v;
			}
		}
		for (int taken = 0; taken < queued; taken++) {
			int c = queue[taken];
			for (int u = c; u >= 0; u = classNext[u]) {
				scratch.check.tick();
				for (int t = tailStart[u]; t < tailStart[u + 1]; t++) {
					int e = tailEdges[t];
					int w = cls[head[e]];
					rank[w] = math.max(rank[w], DreadRanks.step(rank[c], DreadRanks.length(input, e)));
					if ((--waiting[w]) == 0) {
						queue[queued++] = w;
					}
				}
			}
		}
		DreadRanks.spread(scratch, n);
		for (int v = 0; v < n; v++) {
			scratch.check.tick();
			if (((cls[v] != v) || (indeg[v] != 0)) || ((pins != null) && (pins![v] == 1))) {
				continue;
			}
			int nearest = 2147483647;
			for (int u = v; u >= 0; u = classNext[u]) {
				for (int t = tailStart[u]; t < tailStart[u + 1]; t++) {
					int e = tailEdges[t];
					nearest = math.min(nearest, rank[head[e]] - DreadRanks.length(input, e));
				}
			}
			if (nearest != 2147483647) {
				rank[v] = nearest;
			}
		}
		DreadRanks.spread(scratch, n);
		Int32List sinkRank = scratch.bandSinkRank;
		sinkRank.fillRange(0, bands, -2147483648);
		for (int v = 0; v < n; v++) {
			scratch.check.tick();
			int b = DreadBands.outermost(scratch, scratch.nodeBand[v]);
			if (((b >= 0) && (tailStart[v + 1] == tailStart[v])) && DreadRanks.alone(scratch, v)) {
				sinkRank[b] = math.max(sinkRank[b], rank[v]);
			}
		}
		for (int v = 0; v < n; v++) {
			scratch.check.tick();
			int b = DreadBands.outermost(scratch, scratch.nodeBand[v]);
			if (((b >= 0) && (tailStart[v + 1] == tailStart[v])) && DreadRanks.alone(scratch, v)) {
				rank[v] = sinkRank[b];
			}
		}
		if (pins != null) {
			DreadRanks.pin(pins!, rank, n);
		}
		int lowest = 2147483647;
		int highest = -2147483648;
		for (int v = 0; v < n; v++) {
			scratch.check.tick();
			lowest = math.min(lowest, rank[v]);
		}
		for (int v = 0; v < n; v++) {
			scratch.check.tick();
			rank[v] -= lowest;
			highest = math.max(highest, rank[v]);
		}
		scratch.rankCount = (n == 0) ? 0 : (highest + 1);
		Int32List first = scratch.bandFirst;
		Int32List last = scratch.bandLast;
		Float64List key = scratch.bandKey;
		first.fillRange(0, bands, 2147483647);
		last.fillRange(0, bands, -2147483648);
		key.fillRange(0, bands, 1.7976931348623157E+308);
		for (int v = 0; v < n; v++) {
			scratch.check.tick();
			for (int b = scratch.nodeBand[v]; b >= 0; b = scratch.bandParent[b]) {
				scratch.check.tick();
				first[b] = math.min(first[b], rank[v]);
				last[b] = math.max(last[b], rank[v]);
				key[b] = math.min(key[b], scratch.nodeKey[v]);
			}
		}
	}

	static void pin(Int32List pins, Int32List rank, int n) {
		int least = 2147483647;
		for (int v = 0; v < n; v++) {
			least = math.min(least, rank[v]);
		}
		bool first = false;
		bool shared = false;
		for (int v = 0; v < n; v++) {
			if (pins[v] == 1) {
				first = true;
				rank[v] = least;
			} else if ((pins[v] != 2) && (rank[v] == least)) {
				shared = true;
			}
		}
		int after = least;
		for (int v = 0; v < n; v++) {
			if (pins[v] == 2) {
				continue;
			}
			if ((first && shared) && (pins[v] != 1)) {
				rank[v]++;
			}
			after = math.max(after, rank[v] + 1);
		}
		for (int v = 0; v < n; v++) {
			if (pins[v] == 2) {
				rank[v] = after;
			}
		}
	}

	static int length(DreadInput input, int e) {
		return math.min(math.max(1, input.edgeMinLength[e]), 536870912);
	}

	static int step(int rank, int length) {
		return (rank > (536870912 - length)) ? 536870912 : (rank + length);
	}

	static void spread(DreadScratch scratch, int n) {
		Int32List rank = scratch.nodeRank;
		Int32List cls = scratch.nodeClass;
		for (int v = 0; v < n; v++) {
			scratch.check.tick();
			rank[v] = rank[cls[v]];
		}
	}

	static bool alone(DreadScratch scratch, int v) {
		return (scratch.nodeClass[v] == v) && (scratch.classNext[v] < 0);
	}
}
