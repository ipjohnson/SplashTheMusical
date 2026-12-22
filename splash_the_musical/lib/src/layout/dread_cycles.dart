// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class DreadCycles {

	static void run(DreadInput input, DreadScratch scratch) {
		int n = input.nodeCount;
		int m = input.edgeCount;
		scratch.nodeKey = DreadScratch.doubles(scratch.nodeKey, n);
		scratch.nodeOrder = DreadScratch.ints(scratch.nodeOrder, n);
		scratch.sortSpare = DreadScratch.ints(scratch.sortSpare, math.max(n, m));
		scratch.edgeKey = DreadScratch.doubles(scratch.edgeKey, m);
		scratch.edgeOrder = DreadScratch.ints(scratch.edgeOrder, m);
		scratch.edgeSkipped = DreadScratch.bools(scratch.edgeSkipped, m);
		scratch.edgeTurned = DreadScratch.bools(scratch.edgeTurned, m);
		scratch.edgeTail = DreadScratch.ints(scratch.edgeTail, m);
		scratch.edgeHead = DreadScratch.ints(scratch.edgeHead, m);
		scratch.outStart = DreadScratch.ints(scratch.outStart, n + 1);
		scratch.outEdges = DreadScratch.ints(scratch.outEdges, m);
		scratch.visitState = DreadScratch.ints(scratch.visitState, n);
		scratch.visitNext = DreadScratch.ints(scratch.visitNext, n);
		scratch.visitStack = DreadScratch.ints(scratch.visitStack, n);
		scratch.nodeLow = DreadScratch.ints(scratch.nodeLow, n);
		scratch.nodeComponent = DreadScratch.ints(scratch.nodeComponent, n);
		scratch.componentStack = DreadScratch.ints(scratch.componentStack, n);
		scratch.reachHead = DreadScratch.ints(scratch.reachHead, n);
		scratch.reachNext = DreadScratch.ints(scratch.reachNext, m);
		scratch.reachSeen = DreadScratch.ints(scratch.reachSeen, n);
		scratch.nodeClass = DreadScratch.ints(scratch.nodeClass, n);
		scratch.classNext = DreadScratch.ints(scratch.classNext, n);
		Float64List key = scratch.nodeKey;
		Int32List order = scratch.nodeOrder;
		for (int v = 0; v < n; v++) {
			key[v] = (input.nodeDeclared[v] < 0) ? (1000000000.0 + (v.toDouble())) : (input.nodeDeclared[v].toDouble());
			order[v] = v;
		}
		DreadCycles.sortByKey(order, scratch.sortSpare, key, n);
		DreadCycles.classes(input, scratch);
		Int32List cls = scratch.nodeClass;
		List<bool> skipped = scratch.edgeSkipped;
		List<bool> turned = scratch.edgeTurned;
		Int32List outStart = scratch.outStart;
		Int32List outEdges = scratch.outEdges;
		outStart.fillRange(0, n + 1, 0);
		for (int e = 0; e < m; e++) {
			scratch.check.tick();
			int from = input.edgeSource[e];
			int to = input.edgeTarget[e];
			turned[e] = false;
			skipped[e] = ((from < 0) || (to < 0)) || (cls[from] == cls[to]);
			if (!skipped[e]) {
				outStart[cls[from] + 1]++;
			}
		}
		for (int v = 0; v < n; v++) {
			outStart[v + 1] += outStart[v];
		}
		Int32List next = scratch.visitNext;
		next.setRange(0, n, outStart, 0);
		for (int e = 0; e < m; e++) {
			scratch.check.tick();
			if (!skipped[e]) {
				outEdges[next[cls[input.edgeSource[e]]]++] = e;
			}
		}
		DreadCycles.components(input, scratch);
		DreadCycles.turnLatest(input, scratch);
		for (int e = 0; e < m; e++) {
			scratch.check.tick();
			if (skipped[e]) {
				scratch.edgeTail[e] = -1;
				scratch.edgeHead[e] = -1;
			} else {
				scratch.edgeTail[e] = turned[e] ? input.edgeTarget[e] : input.edgeSource[e];
				scratch.edgeHead[e] = turned[e] ? input.edgeSource[e] : input.edgeTarget[e];
			}
		}
	}

	static void components(DreadInput input, DreadScratch scratch) {
		int n = input.nodeCount;
		Int32List cls = scratch.nodeClass;
		Int32List outStart = scratch.outStart;
		Int32List outEdges = scratch.outEdges;
		Int32List reached = scratch.visitState;
		Int32List next = scratch.visitNext;
		Int32List path = scratch.visitStack;
		Int32List low = scratch.nodeLow;
		Int32List component = scratch.nodeComponent;
		Int32List open = scratch.componentStack;
		reached.fillRange(0, n, -1);
		component.fillRange(0, n, -1);
		next.setRange(0, n, outStart, 0);
		int count = 0;
		int opened = 0;
		for (int i = 0; i < n; i++) {
			int root = cls[scratch.nodeOrder[i]];
			if (reached[root] >= 0) {
				continue;
			}
			int depth = 0;
			reached[root] = count;
			low[root] = count++;
			open[opened++] = root;
			path[depth++] = root;
			while (depth > 0) {
				scratch.check.tick();
				int v = path[depth - 1];
				if (next[v] < outStart[v + 1]) {
					int w = cls[input.edgeTarget[outEdges[next[v]++]]];
					if (reached[w] < 0) {
						reached[w] = count;
						low[w] = count++;
						open[opened++] = w;
						path[depth++] = w;
					} else if (component[w] < 0) {
						low[v] = math.min(low[v], reached[w]);
					}
					continue;
				}
				depth--;
				if (low[v] == reached[v]) {
					while (true) {
						scratch.check.tick();
						int u = open[--opened];
						component[u] = v;
						if (u == v) {
							break;
						}
					}
				}
				if (depth > 0) {
					int parent = path[depth - 1];
					low[parent] = math.min(low[parent], low[v]);
				}
			}
		}
	}

	static void turnLatest(DreadInput input, DreadScratch scratch) {
		int n = input.nodeCount;
		int m = input.edgeCount;
		Int32List cls = scratch.nodeClass;
		Int32List component = scratch.nodeComponent;
		List<bool> turned = scratch.edgeTurned;
		Int32List head = scratch.reachHead;
		Int32List after = scratch.reachNext;
		Int32List seen = scratch.reachSeen;
		Int32List queue = scratch.visitStack;
		Float64List edgeKey = scratch.edgeKey;
		Int32List edges = scratch.edgeOrder;
		for (int e = 0; e < m; e++) {
			edgeKey[e] = (input.edgeDeclared[e] < 0) ? (1000000000.0 + (e.toDouble())) : (input.edgeDeclared[e].toDouble());
			edges[e] = e;
		}
		DreadCycles.sortByKey(edges, scratch.sortSpare, edgeKey, m);
		head.fillRange(0, n, -1);
		seen.fillRange(0, n, 0);
		int search = 0;
		for (int i = 0; i < m; i++) {
			scratch.check.tick();
			int e = edges[i];
			if (scratch.edgeSkipped[e]) {
				continue;
			}
			int from = cls[input.edgeSource[e]];
			int to = cls[input.edgeTarget[e]];
			int inside = component[from];
			if (component[to] != inside) {
				continue;
			}
			search++;
			int count = 0;
			queue[count++] = to;
			seen[to] = search;
			bool reaches = false;
			for (int at = 0; (at < count) && (!reaches); at++) {
				for (int x = head[queue[at]]; x >= 0; x = after[x]) {
					scratch.check.tick();
					int w = turned[x] ? cls[input.edgeSource[x]] : cls[input.edgeTarget[x]];
					if (w == from) {
						reaches = true;
						break;
					}
					if ((seen[w] != search) && (component[w] == inside)) {
						seen[w] = search;
						queue[count++] = w;
					}
				}
			}
			turned[e] = reaches;
			int tail = reaches ? to : from;
			after[e] = head[tail];
			head[tail] = e;
		}
	}

	static void classes(DreadInput input, DreadScratch scratch) {
		int n = input.nodeCount;
		Int32List cls = scratch.nodeClass;
		Int32List classNext = scratch.classNext;
		for (int v = 0; v < n; v++) {
			cls[v] = v;
			classNext[v] = -1;
		}
		if (input.sameRankCount == 0) {
			return;
		}
		for (int p = 0; p < input.sameRankCount; p++) {
			scratch.check.tick();
			int a = DreadCycles.find(scratch, input.sameRankFirst[p]);
			int b = DreadCycles.find(scratch, input.sameRankSecond[p]);
			if (a != b) {
				cls[b] = a;
			}
		}
		Int32List first = scratch.visitState;
		Int32List last = scratch.visitStack;
		first.fillRange(0, n, -1);
		for (int i = 0; i < n; i++) {
			scratch.check.tick();
			int v = scratch.nodeOrder[i];
			int root = DreadCycles.find(scratch, v);
			if (first[root] < 0) {
				first[root] = v;
			} else {
				classNext[last[root]] = v;
			}
			last[root] = v;
		}
		for (int v = 0; v < n; v++) {
			scratch.check.tick();
			last[v] = DreadCycles.find(scratch, v);
		}
		for (int v = 0; v < n; v++) {
			cls[v] = first[last[v]];
		}
	}

	static int find(DreadScratch scratch, int v) {
		Int32List parent = scratch.nodeClass;
		while (parent[v] != v) {
			scratch.check.tick();
			parent[v] = parent[parent[v]];
			v = parent[v];
		}
		return v;
	}

	static void sortByKey(Int32List order, Int32List spare, Float64List key, int count) {
		Int32List from = order;
		Int32List to = spare;
		bool inSpare = false;
		for (int width = 1; width < count; width *= 2) {
			for (int low = 0; low < count; low += 2 * width) {
				int middle = math.min(low + width, count);
				int high = math.min(low + (2 * width), count);
				int a = low;
				int b = middle;
				int at = low;
				while ((a < middle) && (b < high)) {
					to[at++] = DreadCycles.before(from[b], from[a], key) ? from[b++] : from[a++];
				}
				while (a < middle) {
					to[at++] = from[a++];
				}
				while (b < high) {
					to[at++] = from[b++];
				}
			}
			Int32List swap = from;
			from = to;
			to = swap;
			inSpare = !inSpare;
		}
		if (inSpare) {
			order.setRange(0, count, from, 0);
		}
	}

	static bool before(int a, int b, Float64List key) {
		return (key[a] < key[b]) || ((key[a] == key[b]) && (a < b));
	}
}
