// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class PeleCompoundLevels {

	static void levelsOf(PeleCompoundState c) {
		PeleCompound g = c.graph;
		int n = g.itemCount;
		Int32List parent = g.parent;
		Int32List childStart = c.arena.ints(n + 1);
		Int32List childCount = c.arena.ints(n);
		Int32List rootItems = c.arena.ints(n);
		int rootCount = 0;
		for (int i = 0; i < n; i++) {
			int p = parent[i];
			if ((((p >= 0) && (p < n)) && (p != i)) && g.isGroup[p]) {
				childStart[p + 1]++;
			} else {
				parent[i] = -1;
				rootItems[rootCount++] = i;
			}
		}
		for (int i = 0; i < n; i++) {
			childStart[i + 1] += childStart[i];
		}
		Int32List children = c.arena.ints(childStart[n]);
		for (int i = 0; i < n; i++) {
			int p = parent[i];
			if (p >= 0) {
				children[childStart[p] + (childCount[p]++)] = i;
			}
		}
		int groups = 0;
		for (int i = 0; i < n; i++) {
			if (g.isGroup[i]) {
				groups++;
			}
		}
		c.order = List<PeleCompoundLevel?>.filled(groups + 1, null);
		c.levelCount = 0;
		PeleCompoundLevels.makeLevel(c, -1, c.rootDirection);
		List<bool> placed = c.arena.bools(n);
		PeleCompoundLevels.descend(c, 0, rootItems, rootCount, children, childStart, childCount, placed);
		for (int i = 0; i < n; i++) {
			if (placed[i]) {
				continue;
			}
			int former = parent[i];
			int at = childStart[former];
			int kept = 0;
			for (int k = 0; k < childCount[former]; k++) {
				if (children[at + k] != i) {
					children[at + (kept++)] = children[at + k];
				}
			}
			childCount[former] = kept;
			parent[i] = -1;
			rootItems[rootCount++] = i;
			placed[i] = true;
			c.depth[i] = 0;
			if (g.isGroup[i]) {
				int from = c.levelCount;
				PeleCompoundLevels.makeLevel(c, i, (g.direction[i] != (-1)) ? g.direction[i] : c.rootDirection);
				PeleCompoundLevels.descend(c, from, rootItems, rootCount, children, childStart, childCount, placed);
			}
		}
		Float64List seqKey = c.arena.doubles(n);
		Int32List spare = c.arena.ints(n);
		for (int q = 0; q < c.levelCount; q++) {
			PeleCompoundLevel? level = c.order[q];
			if (level!.id < 0) {
				level!.items = rootItems;
				level!.itemCount = rootCount;
			} else {
				level!.itemCount = childCount[level!.id];
				level!.items = c.arena.ints(level!.itemCount);
				level!.items.setRange(0, level!.itemCount, children, childStart[level!.id]);
			}
		}
		for (int q = c.levelCount - 1; q > 0; q--) {
			PeleCompoundLevel? level = c.order[q];
			if (level!.itemCount == 0) {
				continue;
			}
			int seq = g.seq[level!.items[0]];
			for (int k = 1; k < level!.itemCount; k++) {
				seq = math.min(seq, g.seq[level!.items[k]]);
			}
			g.seq[level!.id] = seq;
		}
		for (int i = 0; i < n; i++) {
			seqKey[i] = g.seq[i].toDouble();
		}
		for (int q = 0; q < c.levelCount; q++) {
			PeleCompoundLevel? level = c.order[q];
			PeleSort.ints(level!.items, 0, level!.itemCount);
			PeleSort.stableByKey(level!.items, 0, level!.itemCount, seqKey, spare);
		}
	}

	static void budgetPorts(PeleCompoundState c) {
		PeleCompound g = c.graph;
		Int32List depth = c.depth;
		Int32List parent = g.parent;
		int ports = 0;
		for (int e = 0; e < g.edgeCount; e++) {
			int a = g.source[e];
			int b = g.target[e];
			int crossed = 0;
			for (; depth[a] > depth[b]; crossed++) {
				a = parent[a];
			}
			for (; depth[b] > depth[a]; crossed++) {
				b = parent[b];
			}
			for (; (a != b) && (parent[a] != parent[b]); crossed += 2) {
				a = parent[a];
				b = parent[b];
			}
			if (a == b) {
				continue;
			}
			if ((ports + crossed) > 40000) {
				g.source[e] = a;
				g.target[e] = b;
			} else {
				ports += crossed;
			}
		}
		c.budget = ports;
	}

	static void assignEdges(PeleCompoundState c) {
		PeleCompound g = c.graph;
		Int32List depth = c.depth;
		Int32List parent = g.parent;
		int deepest = 0;
		for (int i = 0; i < g.itemCount; i++) {
			deepest = math.max(deepest, depth[i]);
		}
		Int32List aPath = c.arena.ints(deepest + 1);
		Int32List bPath = c.arena.ints(deepest + 1);
		for (int e = 0; e < g.edgeCount; e++) {
			g.route[e]!.clear();
			c.pathStart[2 * e] = c.portCount;
			c.pathStart[(2 * e) + 1] = c.portCount;
			if (g.source[e] == g.target[e]) {
				c.loops[c.loopCount++] = e;
				continue;
			}
			int a = g.source[e];
			int b = g.target[e];
			int aCount = 0;
			int bCount = 0;
			while (depth[a] > depth[b]) {
				aPath[aCount++] = a;
				a = parent[a];
			}
			while (depth[b] > depth[a]) {
				bPath[bCount++] = b;
				b = parent[b];
			}
			if (a == b) {
				if (g.labelWidth[e] > 0.0) {
					c.stray[c.strayCount++] = e;
					continue;
				}
				c.order[c.levelOf[a]]!.addOwn(e);
			} else {
				while (parent[a] != parent[b]) {
					aPath[aCount++] = a;
					bPath[bCount++] = b;
					a = parent[a];
					b = parent[b];
				}
				c.levelAround(a).addEdge(e, a, b);
			}
			for (int k = 0; k < aCount; k++) {
				c.addPort(c.levelIndexAround(aPath[k]), e, aPath[k], true, a, b);
			}
			c.pathStart[(2 * e) + 1] = c.portCount;
			for (int k = 0; k < bCount; k++) {
				c.addPort(c.levelIndexAround(bPath[k]), e, bPath[k], false, a, b);
			}
		}
		c.pathStart[2 * g.edgeCount] = c.portCount;
		for (int q = 0; q < c.levelCount; q++) {
			PeleCompoundLevel? level = c.order[q];
			level!.ports = c.arena.ints(level!.portCount);
			level!.portCount = 0;
		}
		for (int p = 0; p < c.portCount; p++) {
			PeleCompoundLevel? level = c.order[c.portLevel[p]];
			level!.ports[level!.portCount++] = p;
		}
	}

	static void makeLevel(PeleCompoundState c, int id, int direction) {
		PeleCompoundLevel level = PeleCompoundLevel(c.arena);
		level.id = id;
		level.direction = direction;
		if (id >= 0) {
			c.levelOf[id] = c.levelCount;
		}
		c.order[c.levelCount++] = level;
	}

	static void descend(PeleCompoundState c, int from, Int32List rootItems, int rootCount, Int32List children, Int32List childStart, Int32List childCount, List<bool> placed) {
		PeleCompound g = c.graph;
		for (int q = from; q < c.levelCount; q++) {
			PeleCompoundLevel? level = c.order[q];
			Int32List items = (level!.id < 0) ? rootItems : children;
			int start = (level!.id < 0) ? 0 : childStart[level!.id];
			int count = (level!.id < 0) ? rootCount : childCount[level!.id];
			for (int k = 0; k < count; k++) {
				int item = items[start + k];
				placed[item] = true;
				c.depth[item] = (level!.id < 0) ? 0 : (c.depth[level!.id] + 1);
				if (g.isGroup[item]) {
					PeleCompoundLevels.makeLevel(c, item, (g.direction[item] != (-1)) ? g.direction[item] : level!.direction);
				}
			}
		}
	}
}
