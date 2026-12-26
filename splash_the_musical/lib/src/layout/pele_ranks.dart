// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class PeleRanks {

	static int step(PeleLevel level, PeleScratch scratch) {
		int n = level.nodeCount;
		int m = level.edgeCount;
		for (int i = 0; i < m; i++) {
			if (level.edgeLabelWidth[i] > 0.0) {
				return 2;
			}
		}
		scratch.start = PeleScratch.ints(scratch.start, n + 1);
		scratch.fill = PeleScratch.ints(scratch.fill, n);
		scratch.out_ = PeleScratch.ints(scratch.out_, m);
		scratch.stamp = PeleScratch.ints(scratch.stamp, n);
		Int32List start = scratch.start;
		Int32List fill = scratch.fill;
		Int32List others = scratch.out_;
		Int32List stamp = scratch.stamp;
		start.fillRange(0, n + 1, 0);
		stamp.fillRange(0, n, 0);
		for (int i = 0; i < m; i++) {
			start[math.min(level.edgeTail[i], level.edgeHead[i]) + 1]++;
		}
		for (int i = 0; i < n; i++) {
			start[i + 1] += start[i];
		}
		fill.setRange(0, n, start, 0);
		for (int i = 0; i < m; i++) {
			others[fill[math.min(level.edgeTail[i], level.edgeHead[i])]++] = math.max(level.edgeTail[i], level.edgeHead[i]);
		}
		for (int a = 0; a < n; a++) {
			for (int k = start[a]; k < start[a + 1]; k++) {
				if (stamp[others[k]] == (a + 1)) {
					return 2;
				}
				stamp[others[k]] = a + 1;
			}
		}
		return 1;
	}

	static void run(PeleLevel level, PeleScratch scratch, int step) {
		int n = level.nodeCount;
		int m = level.edgeCount;
		Int32List kind = level.nodeKind;
		scratch.from = PeleScratch.ints(scratch.from, m);
		scratch.to = PeleScratch.ints(scratch.to, m);
		scratch.length = PeleScratch.ints(scratch.length, m);
		scratch.outStart = PeleScratch.ints(scratch.outStart, n + 1);
		scratch.inStart = PeleScratch.ints(scratch.inStart, n + 1);
		scratch.outEdges = PeleScratch.ints(scratch.outEdges, m);
		scratch.inEdges = PeleScratch.ints(scratch.inEdges, m);
		scratch.fill = PeleScratch.ints(scratch.fill, n);
		scratch.cursor = PeleScratch.ints(scratch.cursor, n);
		scratch.rank = PeleScratch.ints(scratch.rank, n);
		scratch.inDegree = PeleScratch.ints(scratch.inDegree, n);
		scratch.topo = PeleScratch.ints(scratch.topo, n);
		Int32List from = scratch.from;
		Int32List to = scratch.to;
		Int32List len = scratch.length;
		Int32List outStart = scratch.outStart;
		Int32List inStart = scratch.inStart;
		Int32List outE = scratch.outEdges;
		Int32List inE = scratch.inEdges;
		Int32List r = scratch.rank;
		Int32List indeg = scratch.inDegree;
		Int32List topo = scratch.topo;
		outStart.fillRange(0, n + 1, 0);
		inStart.fillRange(0, n + 1, 0);
		for (int i = 0; i < m; i++) {
			int a = level.edgeTurned[i] ? level.edgeHead[i] : level.edgeTail[i];
			int b = level.edgeTurned[i] ? level.edgeTail[i] : level.edgeHead[i];
			from[i] = a;
			to[i] = b;
			len[i] = (math.max(1.0, level.edgeMinLen[i]) * (step.toDouble())).toInt();
			outStart[a + 1]++;
			inStart[b + 1]++;
		}
		for (int i = 0; i < n; i++) {
			outStart[i + 1] += outStart[i];
			inStart[i + 1] += inStart[i];
		}
		Int32List outFill = scratch.fill;
		Int32List inFill = scratch.cursor;
		outFill.setRange(0, n, outStart, 0);
		inFill.setRange(0, n, inStart, 0);
		for (int i = 0; i < m; i++) {
			outE[outFill[from[i]]++] = i;
			inE[inFill[to[i]]++] = i;
		}
		for (int i = 0; i < n; i++) {
			r[i] = (kind[i] == 3) ? (-step) : 0;
			indeg[i] = inStart[i + 1] - inStart[i];
		}
		int count = 0;
		for (int i = 0; i < n; i++) {
			if (indeg[i] == 0) {
				topo[count++] = i;
			}
		}
		for (int q = 0; q < count; q++) {
			int v = topo[q];
			for (int k = outStart[v]; k < outStart[v + 1]; k++) {
				int ei = outE[k];
				int w = to[ei];
				if ((r[v] + len[ei]) > r[w]) {
					r[w] = r[v] + len[ei];
				}
				if ((--indeg[w]) == 0) {
					topo[count++] = w;
				}
			}
		}
		for (int pass = 0; pass < 8; pass++) {
			bool changed = false;
			for (int q = count - 1; q >= 0; q--) {
				int v = topo[q];
				int ins = inStart[v + 1] - inStart[v];
				int outs = outStart[v + 1] - outStart[v];
				if (ins == outs) {
					continue;
				}
				int next;
				if (outs > ins) {
					next = 2147483647;
					for (int k = outStart[v]; k < outStart[v + 1]; k++) {
						int ei = outE[k];
						next = math.min(next, r[to[ei]] - len[ei]);
					}
				} else {
					next = -2147483648;
					for (int k = inStart[v]; k < inStart[v + 1]; k++) {
						int ei = inE[k];
						next = math.max(next, r[from[ei]] + len[ei]);
					}
				}
				if (next != r[v]) {
					r[v] = next;
					changed = true;
				}
			}
			if (!changed) {
				break;
			}
		}
		bool any = false;
		int min = 0;
		int max = 0;
		bool startPorts = false;
		for (int i = 0; i < n; i++) {
			if (kind[i] == 3) {
				startPorts = true;
			}
			if ((kind[i] == 3) || (kind[i] == 4)) {
				continue;
			}
			if ((!any) || (r[i] < min)) {
				min = r[i];
			}
			if ((!any) || (r[i] > max)) {
				max = r[i];
			}
			any = true;
		}
		for (int i = 0; i < n; i++) {
			if (kind[i] == 3) {
				r[i] = min - step;
			} else if (kind[i] == 4) {
				r[i] = max + step;
			}
		}
		if (startPorts) {
			min -= step;
		}
		for (int i = 0; i < n; i++) {
			level.nodeRank[i] = r[i] - min;
		}
	}
}
