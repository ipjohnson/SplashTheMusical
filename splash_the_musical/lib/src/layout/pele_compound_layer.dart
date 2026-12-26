// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class PeleCompoundLayer {

	static PeleLevel buildLayer(PeleCompoundState c, PeleCompoundLevel level, int levelIndex, bool sized) {
		PeleCompound g = c.graph;
		bool vertical = PeleDirection.vertical(level.direction);
		int start = PeleDirection.startSide(level.direction);
		int end = PeleDirection.opposite(start);
		int dummies = 0;
		for (int i = 0; i < level.portCount; i++) {
			int side = c.portSide[level.ports[i]];
			if ((side == start) || (side == end)) {
				dummies++;
			}
		}
		PeleLevel layer = c.arena.level(level.itemCount + dummies, level.edgeCount + dummies);
		for (int i = 0; i < level.itemCount; i++) {
			int item = level.items[i];
			c.local[item] = i;
			if (sized) {
				double sw = g.width[item] + g.loopWidth[item];
				double sh = g.height[item] + g.loopHeight[item];
				layer.nodeWidth[i] = vertical ? sw : sh;
				layer.nodeHeight[i] = vertical ? sh : sw;
				layer.nodeBias[i] = vertical ? g.biasX[item] : g.biasY[item];
			}
			layer.nodeSpan[i] = g.isGroup[item] ? math.min(g.span[item], (vertical ? g.width[item] : g.height[item]) - (2.0 * g.padX[item])) : g.span[item];
			layer.nodeKey[i] = c.keyed ? c.key[item] : double.nan;
		}
		for (int i = 0; i < level.edgeCount; i++) {
			int e = level.edges[i];
			int a = level.edgeFrom[i];
			int b = level.edgeTo[i];
			layer.edgeTail[i] = c.local[a];
			layer.edgeHead[i] = c.local[b];
			layer.edgeMinLen[i] = g.minLen[e].toDouble();
			if (!sized) {
				continue;
			}
			layer.edgeLabelWidth[i] = vertical ? g.labelWidth[e] : g.labelHeight[e];
			layer.edgeLabelHeight[i] = vertical ? g.labelHeight[e] : g.labelWidth[e];
			layer.edgeHeads[i] = g.heads[e];
			bool tailGiven = (a == g.source[e]) && (!g.sourceOffset[e].isNaN);
			bool headGiven = (b == g.target[e]) && (!g.targetOffset[e].isNaN);
			layer.edgeTailOffset[i] = tailGiven ? g.sourceOffset[e] : PeleCompoundLayer.endOffset(c, level, true, a, e, true);
			layer.edgeHeadOffset[i] = headGiven ? g.targetOffset[e] : PeleCompoundLayer.endOffset(c, level, true, b, e, false);
			layer.edgeTailHeld[i] = tailGiven || PeleCompoundLayer.heldEnd(c, a, e, true);
			layer.edgePort[i] = tailGiven || headGiven;
			layer.edgeHeadHeld[i] = headGiven || PeleCompoundLayer.heldEnd(c, b, e, false);
			layer.edgeTailShared[i] = (a == g.source[e]) && g.sourceShared[e];
			layer.edgeHeadShared[i] = (b == g.target[e]) && g.targetShared[e];
			if (a == g.source[e]) {
				layer.edgeTailEnd[i] = vertical ? g.startRoomDown[e] : g.startRoomAcross[e];
			}
			if (b == g.target[e]) {
				layer.edgeHeadEnd[i] = vertical ? g.endRoomDown[e] : g.endRoomAcross[e];
			}
		}
		if (level.dummies.length < level.portCount) {
			level.dummies = c.arena.ints(level.portCount);
		}
		int d = level.itemCount;
		int k = level.edgeCount;
		for (int i = 0; i < level.portCount; i++) {
			int port = level.ports[i];
			int side = c.portSide[port];
			int inner = c.portInner[port];
			int e = c.portEdge[port];
			bool leaves = c.portOut[port];
			if ((side != start) && (side != end)) {
				level.dummies[i] = -1;
				layer.nodePin[c.local[inner]] = ((side == 0) || (side == 3)) ? (-1) : 1;
				continue;
			}
			level.dummies[i] = d;
			layer.nodeKind[d] = (side == start) ? 3 : 4;
			layer.nodeKey[d] = c.keyed ? c.key[leaves ? g.target[e] : g.source[e]] : double.nan;
			layer.nodeHint[d] = ((c.portHint[port].isNaN && c.keyed) && (c.flatLayer != null)) ? PeleCompoundLayer.farHint(c, level, port) : c.portHint[port];
			int item = leaves ? g.source[e] : g.target[e];
			double given = leaves ? g.sourceOffset[e] : g.targetOffset[e];
			bool held = (sized && (inner == item)) && (!given.isNaN);
			if (leaves) {
				layer.edgeTail[k] = c.local[inner];
				layer.edgeHead[k] = d;
				layer.edgeTailOffset[k] = held ? given : PeleCompoundLayer.endOffset(c, level, sized, inner, e, true);
				layer.edgeTailHeld[k] = held || PeleCompoundLayer.heldEnd(c, inner, e, true);
				layer.edgeTailShared[k] = (sized && (inner == g.source[e])) && g.sourceShared[e];
				if (sized && (inner == g.source[e])) {
					layer.edgeTailEnd[k] = vertical ? g.startRoomDown[e] : g.startRoomAcross[e];
				}
			} else {
				layer.edgeTail[k] = d;
				layer.edgeHead[k] = c.local[inner];
				layer.edgeHeadOffset[k] = held ? given : PeleCompoundLayer.endOffset(c, level, sized, inner, e, false);
				layer.edgeHeadHeld[k] = held || PeleCompoundLayer.heldEnd(c, inner, e, false);
				layer.edgeHeadShared[k] = (sized && (inner == g.target[e])) && g.targetShared[e];
				if (sized && (inner == g.target[e])) {
					layer.edgeHeadEnd[k] = vertical ? g.endRoomDown[e] : g.endRoomAcross[e];
				}
			}
			d++;
			k++;
		}
		return layer;
	}

	static void flatLayout(PeleCompoundState c) {
		PeleCompound g = c.graph;
		int n = g.itemCount;
		bool vertical = PeleDirection.vertical(c.rootDirection);
		Int32List leaf = c.arena.ints(n);
		Int32List group = c.arena.ints(n);
		int leaves = 0;
		int groups = 0;
		for (int i = 0; i < n; i++) {
			leaf[i] = -1;
			group[i] = -1;
			if (g.isGroup[i]) {
				group[i] = groups++;
			} else {
				leaf[i] = leaves++;
			}
		}
		Int32List edgeOf = c.arena.ints(g.edgeCount);
		int edges = 0;
		for (int e = 0; e < g.edgeCount; e++) {
			edgeOf[e] = -1;
			if (((g.source[e] != g.target[e]) && (leaf[g.source[e]] >= 0)) && (leaf[g.target[e]] >= 0)) {
				edgeOf[e] = edges++;
			}
		}
		PeleLevel flat = c.arena.level(leaves, edges);
		Int32List of = c.arena.ints(leaves);
		Int32List parent = c.arena.ints(groups);
		for (int i = 0; i < n; i++) {
			int p = g.parent[i];
			if (g.isGroup[i]) {
				parent[group[i]] = (p >= 0) ? group[p] : (-1);
				continue;
			}
			int at = leaf[i];
			flat.nodeWidth[at] = vertical ? g.width[i] : g.height[i];
			flat.nodeHeight[at] = vertical ? g.height[i] : g.width[i];
			flat.nodeBias[at] = vertical ? g.biasX[i] : g.biasY[i];
			of[at] = (p >= 0) ? group[p] : (-1);
		}
		for (int e = 0; e < g.edgeCount; e++) {
			int at = edgeOf[e];
			if (at < 0) {
				continue;
			}
			flat.edgeTail[at] = leaf[g.source[e]];
			flat.edgeHead[at] = leaf[g.target[e]];
			flat.edgeMinLen[at] = g.minLen[e].toDouble();
			flat.edgeLabelWidth[at] = vertical ? g.labelWidth[e] : g.labelHeight[e];
			flat.edgeLabelHeight[at] = vertical ? g.labelHeight[e] : g.labelWidth[e];
		}
		PeleOptions options = c.options.copy();
		options.groupOf = of;
		options.groupParent = parent;
		options.orderOnly = true;
		PeleLayout.run(flat, options, c.scratch);
		c.flatCrossings = math.min(c.scratch.graph.crossings, c.scratch.graph.declared);
		Float64List sum = c.arena.doubles(n);
		Int32List count = c.arena.ints(n);
		Int32List last = c.arena.ints(n);
		for (int i = 0; i < n; i++) {
			last[i] = -1;
		}
		for (int i = 0; i < n; i++) {
			if (leaf[i] < 0) {
				continue;
			}
			c.key[i] = flat.nodeX[leaf[i]];
			for (int p = g.parent[i]; p >= 0; p = g.parent[p]) {
				sum[p] += c.key[i];
				count[p]++;
				last[p] = math.max(last[p], flat.nodeRank[leaf[i]]);
			}
		}
		for (int i = 0; i < n; i++) {
			if (count[i] > 0) {
				c.key[i] = sum[i] / (count[i].toDouble());
			}
		}
		c.flatLayer = flat;
		c.flatEdgeOf = edgeOf;
		c.flatLast = last;
	}

	static void keyByLevel(PeleCompoundState c, PeleCompoundLevel level, PeleLevel layer) {
		PeleCompound g = c.graph;
		int n = level.itemCount;
		List<bool> joined = c.arena.bools(level.edgeCount);
		int lines = 0;
		for (int i = 0; i < level.edgeCount; i++) {
			int a = c.local[level.edgeFrom[i]];
			int b = c.local[level.edgeTo[i]];
			bool first = true;
			for (int k = 0; (k < i) && first; k++) {
				int ka = c.local[level.edgeFrom[k]];
				int kb = c.local[level.edgeTo[k]];
				first = !(((ka == a) && (kb == b)) || ((ka == b) && (kb == a)));
			}
			joined[i] = first && (a != b);
			lines += joined[i] ? 1 : 0;
		}
		PeleLevel plain = c.arena.level(n, lines);
		int at = 0;
		for (int i = 0; i < level.edgeCount; i++) {
			if (!joined[i]) {
				continue;
			}
			plain.edgeTail[at] = c.local[level.edgeFrom[i]];
			plain.edgeHead[at] = c.local[level.edgeTo[i]];
			int least = g.minLen[level.edges[i]];
			for (int k = i + 1; k < level.edgeCount; k++) {
				int ka = c.local[level.edgeFrom[k]];
				int kb = c.local[level.edgeTo[k]];
				if (((ka == plain.edgeTail[at]) && (kb == plain.edgeHead[at])) || ((ka == plain.edgeHead[at]) && (kb == plain.edgeTail[at]))) {
					least = math.max(least, g.minLen[level.edges[k]]);
				}
			}
			plain.edgeMinLen[at] = least.toDouble();
			at++;
		}
		PeleOptions options = c.options.copy();
		options.orderOnly = true;
		options.groupOf = null;
		options.groupParent = null;
		PeleLayout.run(plain, options, c.scratch);
		for (int i = 0; i < n; i++) {
			layer.nodeKey[i] = plain.nodeX[i];
		}
	}

	static double endOffset(PeleCompoundState c, PeleCompoundLevel level, bool sized, int item, int edge, bool leaves) {
		PeleCompound g = c.graph;
		if (((!sized) || (!g.isGroup[item])) || (!c.endpointBelow(item, edge, leaves))) {
			return 0.0;
		}
		int port = c.portOf(c.levelOf[item], edge, leaves);
		return PeleDirection.vertical(level.direction) ? (c.portX[port] - (g.width[item] / 2.0)) : (c.portY[port] - (g.height[item] / 2.0));
	}

	static bool heldEnd(PeleCompoundState c, int item, int edge, bool leaves) {
		return c.graph.isGroup[item] && c.endpointBelow(item, edge, leaves);
	}

	static double farHint(PeleCompoundState c, PeleCompoundLevel level, int port) {
		PeleLevel flat = c.flatLayer!;
		int e = c.portEdge[port];
		int le = c.flatEdgeOf[e];
		if ((((le < 0) || (level.id < 0)) || (!c.portOut[port])) || (c.portSide[port] != PeleDirection.opposite(PeleDirection.startSide(level.direction)))) {
			return double.nan;
		}
		Float64List points = flat.points;
		double inside = c.key[c.graph.source[e]];
		double outside = 0.0;
		int last = c.flatLast[level.id];
		for (int k = flat.edgePointStart[le]; k < flat.edgePointStart[le + 1]; k += 2) {
			if (points[k] == (last.toDouble())) {
				inside = points[k + 1];
			}
			if (points[k] == ((last + 1).toDouble())) {
				outside = points[k + 1];
			}
		}
		return inside + (outside * 1E-06);
	}
}
