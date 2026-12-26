// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class PeleItems {
	static const int Held = 0;
	static const int Leaves = 1;
	static const int Arrives = 2;
	static const int MostBends = 20000;

	static void build(PeleLevel level, PeleOptions options, PeleScratch scratch, int step) {
		PeleGraph g = scratch.graph;
		int real = level.nodeCount;
		int m = level.edgeCount;
		g.real = real;
		g.step = step;
		g.span = PeleScratch.ints(g.span, m);
		g.direct = PeleScratch.bytes(g.direct, m);
		Int32List span = g.span;
		Int32List direct = g.direct;
		direct.fillRange(0, m, 0);
		int bends = 0;
		for (int ei = 0; ei < m; ei++) {
			span[ei] = (level.nodeRank[level.edgeHead[ei]] - level.nodeRank[level.edgeTail[ei]]).abs();
			if (span[ei] > 1) {
				bends += span[ei] - 1;
			}
		}
		if (bends > 20000) {
			bends = PeleItems.drawLongestDirect(scratch, span, direct, m, bends);
		}
		int n = real + bends;
		g.n = n;
		g.w = PeleScratch.doubles(g.w, n);
		g.h = PeleScratch.doubles(g.h, n);
		g.kind = PeleScratch.ints(g.kind, n);
		g.rank = PeleScratch.ints(g.rank, n);
		g.key = PeleScratch.doubles(g.key, n);
		Float64List w = g.w;
		Float64List h = g.h;
		Int32List kind = g.kind;
		Int32List rank = g.rank;
		Float64List key = g.key;
		w.fillRange(0, n, 0.0);
		h.fillRange(0, n, 0.0);
		int maxRank = 0;
		for (int i = 0; i < n; i++) {
			key[i] = double.nan;
		}
		bool spans = false;
		for (int i = 0; i < real; i++) {
			w[i] = level.nodeWidth[i];
			h[i] = level.nodeHeight[i];
			kind[i] = level.nodeKind[i];
			rank[i] = level.nodeRank[i];
			key[i] = level.nodeKey[i];
			if (rank[i] > maxRank) {
				maxRank = rank[i];
			}
			if ((level.nodeSpan[i] > 0.0) && (kind[i] == 0)) {
				spans = true;
			}
		}
		g.maxRank = maxRank;
		int segments = 0;
		for (int ei = 0; ei < m; ei++) {
			if (direct[ei] == 0) {
				segments += span[ei];
			}
		}
		g.segments = segments;
		g.hasEnds = spans;
		g.from = PeleScratch.ints(g.from, segments);
		g.to = PeleScratch.ints(g.to, segments);
		g.fromOffset = PeleScratch.doubles(g.fromOffset, segments);
		g.toOffset = PeleScratch.doubles(g.toOffset, segments);
		g.fromHeld = PeleScratch.bytes(g.fromHeld, segments);
		g.toHeld = PeleScratch.bytes(g.toHeld, segments);
		g.fromEnd = PeleScratch.bytes(g.fromEnd, segments);
		g.toEnd = PeleScratch.bytes(g.toEnd, segments);
		g.fromShared = PeleScratch.bytes(g.fromShared, segments);
		g.toShared = PeleScratch.bytes(g.toShared, segments);
		g.firstBend = PeleScratch.ints(g.firstBend, m);
		g.labelItem = PeleScratch.ints(g.labelItem, m);
		g.firstSegment = PeleScratch.ints(g.firstSegment, m);
		g.lastSegment = PeleScratch.ints(g.lastSegment, m);
		g.heads = PeleScratch.bytes(g.heads, maxRank + 1);
		Int32List ef = g.from;
		Int32List et = g.to;
		Float64List efd = g.fromOffset;
		Float64List etd = g.toOffset;
		efd.fillRange(0, segments, 0.0);
		etd.fillRange(0, segments, 0.0);
		g.fromHeld.fillRange(0, segments, 0);
		g.toHeld.fillRange(0, segments, 0);
		g.fromEnd.fillRange(0, segments, 0);
		g.toEnd.fillRange(0, segments, 0);
		g.fromShared.fillRange(0, segments, 0);
		g.toShared.fillRange(0, segments, 0);
		g.heads.fillRange(0, maxRank + 1, 0);
		bool offsets = false;
		int next = real;
		int ce = 0;
		for (int ei = 0; ei < m; ei++) {
			g.firstBend[ei] = -1;
			g.labelItem[ei] = -1;
			g.firstSegment[ei] = -1;
			g.lastSegment[ei] = -1;
			if (direct[ei] == 1) {
				continue;
			}
			bool turned = level.edgeTurned[ei];
			int a = turned ? level.edgeHead[ei] : level.edgeTail[ei];
			int b = turned ? level.edgeTail[ei] : level.edgeHead[ei];
			double aDx = turned ? level.edgeHeadOffset[ei] : level.edgeTailOffset[ei];
			double bDx = turned ? level.edgeTailOffset[ei] : level.edgeHeadOffset[ei];
			bool aHeld = turned ? level.edgeHeadHeld[ei] : level.edgeTailHeld[ei];
			bool bHeld = turned ? level.edgeTailHeld[ei] : level.edgeHeadHeld[ei];
			if ((aDx != 0.0) || (bDx != 0.0)) {
				offsets = true;
			}
			int ra = rank[a];
			int rb = rank[b];
			int labelRank = -1;
			if (level.edgeLabelWidth[ei] > 0.0) {
				labelRank = ra + ((rb - ra) >> 1);
				if ((step == 2) && ((rb - ra) >= 4)) {
					if ((labelRank & 1) == 1) {
						labelRank += turned ? 1 : (-1);
					}
				} else if ((step == 2) && ((labelRank & 1) == 0)) {
					labelRank += turned ? 1 : (-1);
				}
			}
			int prev = a;
			if ((rb - ra) > 1) {
				g.firstBend[ei] = next;
			}
			g.firstSegment[ei] = ce;
			g.fromHeld[ce] = aHeld ? 1 : 0;
			g.fromShared[ce] = (turned ? level.edgeHeadShared[ei] : level.edgeTailShared[ei]) ? 1 : 0;
			if (spans && (!aHeld)) {
				g.fromEnd[ce] = turned ? 2 : 1;
			}
			for (int r = ra + 1; r < rb; r++) {
				int d = next++;
				rank[d] = r;
				key[d] = key[a] + (((key[b] - key[a]) * ((r - ra).toDouble())) / ((rb - ra).toDouble()));
				if (r == labelRank) {
					w[d] = level.edgeLabelWidth[ei];
					h[d] = level.edgeLabelHeight[ei];
					kind[d] = 2;
					g.labelItem[ei] = d;
					int heads = level.edgeHeads[ei];
					if ((heads == 1) || (heads == 2)) {
						g.heads[r] = (g.heads[r] | (((heads == 2) != turned) ? 2 : 1)) & 0xFF;
					} else {
						g.heads[r] = (g.heads[r] | 3) & 0xFF;
					}
				} else {
					kind[d] = 1;
				}
				ef[ce] = prev;
				et[ce] = d;
				efd[ce] = (prev == a) ? aDx : 0.0;
				ce++;
				prev = d;
			}
			ef[ce] = prev;
			et[ce] = b;
			efd[ce] = (prev == a) ? aDx : 0.0;
			etd[ce] = bDx;
			g.toHeld[ce] = bHeld ? 1 : 0;
			g.toShared[ce] = (turned ? level.edgeTailShared[ei] : level.edgeHeadShared[ei]) ? 1 : 0;
			if (spans && (!bHeld)) {
				g.toEnd[ce] = turned ? 1 : 2;
			}
			g.lastSegment[ei] = ce;
			ce++;
		}
		g.offsets = offsets;
		PeleItems.groups(level, options, g, m);
		PeleItems.neighbours(scratch, g);
		PeleItems.firstOrder(level, scratch, g);
		PeleItems.reach(level, g);
	}

	static void setPositions(PeleGraph g) {
		for (int r = 0; r <= g.maxRank; r++) {
			int s = g.layerStart[r];
			for (int i = s; i < g.layerStart[r + 1]; i++) {
				g.pos[g.order[i]] = i - s;
			}
		}
	}

	static void sortNeighbours(PeleScratch scratch, PeleGraph g) {
		scratch.fill = PeleScratch.ints(scratch.fill, g.segments);
		Int32List key = scratch.fill;
		for (int e = 0; e < g.segments; e++) {
			key[e] = g.pos[g.to[e]];
		}
		for (int v = 0; v < g.n; v++) {
			if ((g.succStart[v + 1] - g.succStart[v]) > 1) {
				PeleItems.sortRange(g.succEdges, g.succStart[v], g.succStart[v + 1], key);
			}
		}
		for (int e = 0; e < g.segments; e++) {
			key[e] = g.pos[g.from[e]];
		}
		for (int v = 0; v < g.n; v++) {
			if ((g.predStart[v + 1] - g.predStart[v]) > 1) {
				PeleItems.sortRange(g.predEdges, g.predStart[v], g.predStart[v + 1], key);
			}
		}
	}

	static bool sortLayer(PeleScratch scratch, PeleGraph g, int rank, Float64List key) {
		int s = g.layerStart[rank];
		int e = g.layerStart[rank + 1];
		if ((e - s) < 2) {
			return false;
		}
		for (int i = s; i < e; i++) {
			if (key[g.order[i]].isNaN) {
				return false;
			}
		}
		scratch.spare = PeleScratch.ints(scratch.spare, e - s);
		PeleSort.stableByKey(g.order, s, e, key, scratch.spare);
		return true;
	}

	static void sortRange(Int32List list, int from, int to, Int32List key) {
		for (int i = from + 1; i < to; i++) {
			int item = list[i];
			int k = key[item];
			int j = i - 1;
			while ((j >= from) && ((key[list[j]] > k) || ((key[list[j]] == k) && (list[j] > item)))) {
				list[j + 1] = list[j];
				j--;
			}
			list[j + 1] = item;
		}
	}

	static int drawLongestDirect(PeleScratch scratch, Int32List span, Int32List direct, int m, int bends) {
		scratch.fill = PeleScratch.ints(scratch.fill, m);
		scratch.spare = PeleScratch.ints(scratch.spare, m);
		scratch.keys = PeleScratch.doubles(scratch.keys, m);
		Int32List longest = scratch.fill;
		int count = 0;
		for (int ei = 0; ei < m; ei++) {
			scratch.keys[ei] = (-span[ei]).toDouble();
			if (span[ei] > 1) {
				longest[count++] = ei;
			}
		}
		PeleSort.stableByKey(longest, 0, count, scratch.keys, scratch.spare);
		for (int k = 0; (k < count) && (bends > 20000); k++) {
			direct[longest[k]] = 1;
			bends -= span[longest[k]] - 1;
		}
		return bends;
	}

	static void groups(PeleLevel level, PeleOptions options, PeleGraph g, int m) {
		Int32List? of = options.groupOf;
		Int32List? parent = options.groupParent;
		g.hasGroups = (of != null) && (parent != null);
		if ((of == null) || (parent == null)) {
			g.groupCount = 0;
			return;
		}
		g.groupCount = parent!.length;
		g.groupParent = parent!;
		g.group = PeleScratch.ints(g.group, g.n);
		for (int i = 0; i < g.real; i++) {
			g.group[i] = of![i];
		}
		for (int ei = 0; ei < m; ei++) {
			if (g.firstBend[ei] < 0) {
				continue;
			}
			int group = PeleItems.shared(parent!, of![level.edgeTail[ei]], of![level.edgeHead[ei]]);
			int end = (g.firstBend[ei] + g.span[ei]) - 1;
			for (int d = g.firstBend[ei]; d < end; d++) {
				g.group[d] = group;
			}
		}
	}

	static int depth(Int32List parent, int group) {
		int d = 0;
		for (; group >= 0; group = parent[group]) {
			d++;
		}
		return d;
	}

	static int shared(Int32List parent, int x, int y) {
		int dx = PeleItems.depth(parent, x);
		int dy = PeleItems.depth(parent, y);
		for (; dx > dy; dx--) {
			x = parent[x];
		}
		for (; dy > dx; dy--) {
			y = parent[y];
		}
		while (x != y) {
			x = parent[x];
			y = parent[y];
		}
		return x;
	}

	static void neighbours(PeleScratch scratch, PeleGraph g) {
		int n = g.n;
		int segments = g.segments;
		g.succStart = PeleScratch.ints(g.succStart, n + 1);
		g.predStart = PeleScratch.ints(g.predStart, n + 1);
		g.succEdges = PeleScratch.ints(g.succEdges, segments);
		g.predEdges = PeleScratch.ints(g.predEdges, segments);
		scratch.fill = PeleScratch.ints(scratch.fill, n);
		scratch.cursor = PeleScratch.ints(scratch.cursor, n);
		Int32List succStart = g.succStart;
		Int32List predStart = g.predStart;
		succStart.fillRange(0, n + 1, 0);
		predStart.fillRange(0, n + 1, 0);
		for (int e = 0; e < segments; e++) {
			succStart[g.from[e] + 1]++;
			predStart[g.to[e] + 1]++;
		}
		for (int i = 0; i < n; i++) {
			succStart[i + 1] += succStart[i];
			predStart[i + 1] += predStart[i];
		}
		Int32List sf = scratch.fill;
		Int32List pf = scratch.cursor;
		sf.setRange(0, n, succStart, 0);
		pf.setRange(0, n, predStart, 0);
		for (int e = 0; e < segments; e++) {
			g.succEdges[sf[g.from[e]]++] = e;
			g.predEdges[pf[g.to[e]]++] = e;
		}
	}

	static void firstOrder(PeleLevel level, PeleScratch scratch, PeleGraph g) {
		int n = g.n;
		int real = g.real;
		int maxRank = g.maxRank;
		g.layerStart = PeleScratch.ints(g.layerStart, maxRank + 2);
		g.order = PeleScratch.ints(g.order, n);
		g.pos = PeleScratch.ints(g.pos, n);
		g.fixed_ = PeleScratch.bytes(g.fixed_, maxRank + 1);
		scratch.fill = PeleScratch.ints(scratch.fill, maxRank + 1);
		scratch.cursor = PeleScratch.ints(scratch.cursor, n);
		scratch.state = PeleScratch.bytes(scratch.state, n);
		scratch.stack_ = PeleScratch.ints(scratch.stack_, (n + g.segments) + 1);
		scratch.keys = PeleScratch.doubles(scratch.keys, n);
		Int32List layerStart = g.layerStart;
		Int32List order = g.order;
		Int32List fill = scratch.fill;
		Int32List byRank = scratch.cursor;
		Int32List visited = scratch.state;
		Int32List stack_ = scratch.stack_;
		layerStart.fillRange(0, maxRank + 2, 0);
		visited.fillRange(0, n, 0);
		g.fixed_.fillRange(0, maxRank + 1, 0);
		for (int i = 0; i < n; i++) {
			layerStart[g.rank[i] + 1]++;
		}
		for (int r = 0; r <= maxRank; r++) {
			layerStart[r + 1] += layerStart[r];
		}
		fill.setRange(0, maxRank + 1, layerStart, 0);
		for (int i = 0; i < n; i++) {
			byRank[fill[g.rank[i]]++] = i;
		}
		fill.setRange(0, maxRank + 1, layerStart, 0);
		for (int k = 0; k < n; k++) {
			if (visited[byRank[k]] == 1) {
				continue;
			}
			int top = 0;
			stack_[top++] = byRank[k];
			while (top > 0) {
				int v = stack_[--top];
				if (visited[v] == 1) {
					continue;
				}
				visited[v] = 1;
				order[fill[g.rank[v]]++] = v;
				for (int j = g.succStart[v + 1] - 1; j >= g.succStart[v]; j--) {
					int next = g.to[g.succEdges[j]];
					if (visited[next] == 0) {
						stack_[top++] = next;
					}
				}
			}
		}
		for (int r = 0; r <= maxRank; r++) {
			PeleItems.sortLayer(scratch, g, r, g.key);
		}
		Float64List keys = scratch.keys;
		bool pinned = false;
		for (int i = 0; i < n; i++) {
			keys[i] = ((i < real) ? level.nodePin[i] : 0).toDouble();
			if (keys[i] != 0.0) {
				pinned = true;
			}
		}
		if (pinned) {
			for (int r = 0; r <= maxRank; r++) {
				scratch.spare = PeleScratch.ints(scratch.spare, layerStart[r + 1] - layerStart[r]);
				PeleSort.stableByKey(order, layerStart[r], layerStart[r + 1], keys, scratch.spare);
			}
		}
		for (int i = 0; i < n; i++) {
			keys[i] = ((i < real) && ((g.kind[i] == 3) || (g.kind[i] == 4))) ? level.nodeHint[i] : double.nan;
		}
		if (PeleItems.sortLayer(scratch, g, 0, keys)) {
			g.fixed_[0] = 1;
		}
		if (PeleItems.sortLayer(scratch, g, maxRank, keys)) {
			g.fixed_[maxRank] = 1;
		}
		PeleItems.setPositions(g);
	}

	static void keepKeyOrder(PeleLevel level, PeleScratch scratch, PeleGraph g) {
		Int32List order = g.order;
		Int32List layerStart = g.layerStart;
		scratch.spare = PeleScratch.ints(scratch.spare, g.n);
		scratch.stack_ = PeleScratch.ints(scratch.stack_, g.n);
		Int32List nodes = scratch.stack_;
		for (int r = 0; r <= g.maxRank; r++) {
			int count = 0;
			bool keyed = true;
			for (int i = layerStart[r]; i < layerStart[r + 1]; i++) {
				int v = order[i];
				if ((v < g.real) && (g.kind[v] == 0)) {
					keyed &= !level.nodeKey[v].isNaN;
					nodes[count++] = v;
				}
			}
			if ((!keyed) || (count < 2)) {
				continue;
			}
			PeleSort.stableByKey(nodes, 0, count, level.nodeKey, scratch.spare);
			int next = 0;
			for (int i = layerStart[r]; i < layerStart[r + 1]; i++) {
				int v = order[i];
				if ((v < g.real) && (g.kind[v] == 0)) {
					order[i] = nodes[next++];
				}
			}
		}
		PeleItems.setPositions(g);
	}

	static void reach(PeleLevel level, PeleGraph g) {
		g.left = PeleScratch.doubles(g.left, g.n);
		g.right = PeleScratch.doubles(g.right, g.n);
		for (int i = 0; i < g.n; i++) {
			double half = g.w[i] / 2.0;
			double bias = (i < g.real) ? level.nodeBias[i] : 0.0;
			g.left[i] = half - bias;
			g.right[i] = half + bias;
		}
	}
}
