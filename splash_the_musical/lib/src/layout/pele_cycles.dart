// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class PeleCycles {

	static void run(PeleLevel level, PeleScratch scratch) {
		int n = level.nodeCount;
		int m = level.edgeCount;
		Int32List kind = level.nodeKind;
		Int32List tail = level.edgeTail;
		Int32List head = level.edgeHead;
		List<bool> turned = level.edgeTurned;
		scratch.start = PeleScratch.ints(scratch.start, n + 1);
		scratch.fed = PeleScratch.bytes(scratch.fed, n);
		Int32List start = scratch.start;
		Int32List fed = scratch.fed;
		start.fillRange(0, n + 1, 0);
		fed.fillRange(0, n, 0);
		for (int i = 0; i < m; i++) {
			turned[i] = (kind[head[i]] == 3) || (kind[tail[i]] == 4);
			if (!turned[i]) {
				start[tail[i] + 1]++;
				fed[head[i]] = 1;
			}
		}
		for (int i = 0; i < n; i++) {
			start[i + 1] += start[i];
		}
		scratch.out_ = PeleScratch.ints(scratch.out_, start[n]);
		scratch.fill = PeleScratch.ints(scratch.fill, n);
		scratch.cursor = PeleScratch.ints(scratch.cursor, n);
		scratch.state = PeleScratch.bytes(scratch.state, n);
		scratch.stack_ = PeleScratch.ints(scratch.stack_, n);
		Int32List edges = scratch.out_;
		Int32List fill = scratch.fill;
		Int32List cursor = scratch.cursor;
		Int32List state = scratch.state;
		Int32List stack_ = scratch.stack_;
		fill.setRange(0, n, start, 0);
		cursor.setRange(0, n, start, 0);
		state.fillRange(0, n, 0);
		for (int i = 0; i < m; i++) {
			if (!turned[i]) {
				edges[fill[tail[i]]++] = i;
			}
		}
		for (int k = 0; k < (m + n); k++) {
			int root = (k < m) ? tail[k] : (k - m);
			if ((state[root] != 0) || ((k < m) && (fed[root] == 1))) {
				continue;
			}
			int top = 0;
			stack_[top++] = root;
			state[root] = 1;
			while (top > 0) {
				int v = stack_[top - 1];
				if (cursor[v] < start[v + 1]) {
					int e = edges[cursor[v]++];
					int w = head[e];
					if (state[w] == 1) {
						turned[e] = true;
					} else if (state[w] == 0) {
						state[w] = 1;
						stack_[top++] = w;
					}
				} else {
					state[v] = 2;
					top--;
				}
			}
		}
	}
}
