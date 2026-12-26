// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class PeleCompoundPlace {

	static void place(PeleCompoundState c) {
		PeleCompoundPlace.rankParents(c);
		for (int q = c.levelCount - 1; q >= 0; q--) {
			PeleCompoundLevel? level = c.order[q];
			PeleCompoundPlace.fitLevel(c, level!, q);
			PeleCompoundPlace.placeInBox(c, level!);
			if (level!.id >= 0) {
				c.graph.width[level!.id] = level!.boxWidth;
				c.graph.height[level!.id] = level!.boxHeight;
			} else {
				c.graph.totalWidth = level!.boxWidth;
				c.graph.totalHeight = level!.boxHeight;
			}
		}
		PeleCompoundPlace.offsetLevels(c);
		for (int q = 0; q < c.levelCount; q++) {
			PeleCompoundLevel? level = c.order[q];
			for (int i = 0; i < level!.edgeCount; i++) {
				PeleCompoundPlace.routeInPlane(c, level!, q, level!.edges[i], i);
			}
			for (int i = 0; i < level!.ownCount; i++) {
				PeleCompoundPlace.routeInPlane(c, level!, q, level!.own[i], -1);
			}
		}
	}

	static bool hintPorts(PeleCompoundState c) {
		bool again = false;
		for (int q = 0; q < c.levelCount; q++) {
			if ((c.order[q]!.id >= 0) && PeleCompoundPlace.hintLevel(c, c.order[q]!)) {
				again = true;
			}
		}
		return again;
	}

	static void rankParents(PeleCompoundState c) {
		PeleCompound g = c.graph;
		for (int q = 0; q < c.levelCount; q++) {
			PeleCompoundLevel? level = c.order[q];
			for (int i = 0; i < level!.portCount; i++) {
				int port = level!.ports[i];
				int inner = c.portInner[port];
				if (g.isGroup[inner] && c.endpointBelow(inner, c.portEdge[port], c.portOut[port])) {
					c.portSide[c.portOf(c.levelOf[inner], c.portEdge[port], c.portOut[port])] = c.portSide[port];
				}
			}
			if (level!.edgeCount == 0) {
				continue;
			}
			bool needed = false;
			for (int i = 0; i < level!.edgeCount; i++) {
				int e = level!.edges[i];
				int a = level!.edgeFrom[i];
				int b = level!.edgeTo[i];
				if ((g.isGroup[a] && (g.source[e] != a)) || (g.isGroup[b] && (g.target[e] != b))) {
					needed = true;
				}
			}
			if (!needed) {
				continue;
			}
			PeleLevel layer = PeleCompoundLayer.buildLayer(c, level!, q, false);
			PeleCycles.run(layer, c.scratch);
			int start = PeleDirection.startSide(level!.direction);
			int end = PeleDirection.opposite(start);
			for (int i = 0; i < level!.edgeCount; i++) {
				int e = level!.edges[i];
				int a = level!.edgeFrom[i];
				int b = level!.edgeTo[i];
				bool aAbove = !layer.edgeTurned[i];
				if (g.isGroup[a] && (g.source[e] != a)) {
					c.portSide[c.portOf(c.levelOf[a], e, true)] = aAbove ? end : start;
				}
				if (g.isGroup[b] && (g.target[e] != b)) {
					c.portSide[c.portOf(c.levelOf[b], e, false)] = aAbove ? start : end;
				}
			}
		}
	}

	static void fitLevel(PeleCompoundState c, PeleCompoundLevel level, int levelIndex) {
		PeleCompound g = c.graph;
		int group = level.id;
		bool vertical = PeleDirection.vertical(level.direction);
		PeleLevel layer = PeleCompoundLayer.buildLayer(c, level, levelIndex, true);
		if (c.levels) {
			PeleCompoundLayer.keyByLevel(c, level, layer);
			PeleOptions kept = c.options.copy();
			kept.keepOrder = true;
			PeleLayout.run(layer, kept, c.scratch);
		} else {
			PeleLayout.run(layer, c.options, c.scratch);
		}
		level.layer = layer;
		level.vertical = vertical;
		level.flip = (level.direction == 1) || (level.direction == 3);
		level.layerHeight = layer.height;
		level.contentWidth = vertical ? layer.width : layer.height;
		level.contentHeight = vertical ? layer.height : layer.width;
		level.padTop = (group >= 0) ? g.padTop[group] : 0.0;
		level.boxWidth = math.max(level.contentWidth + (2.0 * ((group >= 0) ? g.padX[group] : 0.0)), (group >= 0) ? g.minWidth[group] : 0.0);
		level.boxHeight = 0.0;
		level.offX = 0.0;
		level.offY = 0.0;
		bool below = false;
		for (int i = 0; i < level.portCount; i++) {
			if (c.portBelow[level.ports[i]]) {
				below = true;
			}
		}
		double bandHeight = PeleCompoundOwn.band(c, level) + (below ? c.options.portSep : 0.0);
		level.boxHeight = ((level.contentHeight + level.padTop) + bandHeight) + ((group >= 0) ? g.padBottom[group] : 0.0);
		level.offX = (level.boxWidth - level.contentWidth) / 2.0;
		level.offY = level.padTop + bandHeight;
	}

	static void placeInBox(PeleCompoundState c, PeleCompoundLevel level) {
		PeleCompound g = c.graph;
		PeleLevel layer = level.layer!;
		for (int i = 0; i < level.itemCount; i++) {
			int item = level.items[i];
			g.x[item] = level.boxX(layer.nodeX[i], layer.nodeY[i]);
			g.y[item] = level.boxY(layer.nodeX[i], layer.nodeY[i]);
		}
		for (int i = 0; i < level.edgeCount; i++) {
			int e = level.edges[i];
			if (g.labelWidth[e] > 0.0) {
				g.labelX[e] = level.boxX(layer.edgeLabelX[i], layer.edgeLabelY[i]);
				g.labelY[e] = level.boxY(layer.edgeLabelX[i], layer.edgeLabelY[i]);
			}
		}
		int k = level.edgeCount;
		for (int i = 0; i < level.portCount; i++) {
			if (level.dummies[i] >= 0) {
				PeleCompoundPlace.dummyPortRoute(c, level, level.ports[i], k++);
			} else {
				PeleCompoundPlace.straightPortRoute(c, level, level.ports[i]);
			}
		}
	}

	static void dummyPortRoute(PeleCompoundState c, PeleCompoundLevel level, int port, int layerEdge) {
		PeleLevel layer = level.layer!;
		PeleRoute? route = c.portRoute[port];
		int axis = level.vertical ? 0 : 1;
		route!.clear();
		for (int i = layer.edgePointStart[layerEdge]; i < layer.edgePointStart[layerEdge + 1]; i += 2) {
			route!.push(level.boxX(layer.points[i], layer.points[i + 1]), level.boxY(layer.points[i], layer.points[i + 1]), axis.toDouble());
		}
		int at = c.portOut[port] ? (route!.count - 3) : 0;
		double bx = route!.values[at];
		double by = route!.values[at + 1];
		int side = c.portSide[port];
		if (side == 0) {
			bool blocked = (c.portBelow[port] && (level.id >= 0)) && PeleCompoundOwn.underTopTitle(c.graph, level.id, level.boxWidth, bx - (level.boxWidth / 2.0), c.metrics.endLabelAcross);
			by = blocked ? level.padTop : 0.0;
		} else if (side == 2) {
			by = level.boxHeight;
		} else if (side == 3) {
			bx = 0.0;
		} else {
			bx = level.boxWidth;
		}
		if (c.portOut[port]) {
			route!.push(bx, by, axis.toDouble());
		} else {
			route!.unshift(bx, by, axis.toDouble());
		}
		c.portX[port] = bx;
		c.portY[port] = by;
	}

	static void straightPortRoute(PeleCompoundState c, PeleCompoundLevel level, int port) {
		PeleCompound g = c.graph;
		int item = c.portInner[port];
		int side = c.portSide[port];
		double ix;
		double iy;
		if (g.isGroup[item] && c.endpointBelow(item, c.portEdge[port], c.portOut[port])) {
			int inner = c.portOf(c.levelOf[item], c.portEdge[port], c.portOut[port]);
			ix = g.x[item] + (c.portX[inner] - (g.width[item] / 2.0));
			iy = g.y[item] + (c.portY[inner] - (g.height[item] / 2.0));
		} else if (side == 0) {
			ix = g.x[item];
			iy = g.y[item] - (g.height[item] / 2.0);
		} else if (side == 2) {
			ix = g.x[item];
			iy = g.y[item] + (g.height[item] / 2.0);
		} else if (side == 3) {
			ix = g.x[item] - (g.width[item] / 2.0);
			iy = g.y[item];
		} else {
			ix = g.x[item] + (g.width[item] / 2.0);
			iy = g.y[item];
		}
		double bx = (side == 3) ? 0.0 : ((side == 1) ? level.boxWidth : ix);
		double by = (side == 0) ? 0.0 : ((side == 2) ? level.boxHeight : iy);
		int axis = ((side == 0) || (side == 2)) ? 0 : 1;
		c.portX[port] = bx;
		c.portY[port] = by;
		PeleRoute? route = c.portRoute[port];
		route!.clear();
		if (c.portOut[port]) {
			route!.push(ix, iy, axis.toDouble());
			route!.push(bx, by, axis.toDouble());
		} else {
			route!.push(bx, by, axis.toDouble());
			route!.push(ix, iy, axis.toDouble());
		}
	}

	static void offsetLevels(PeleCompoundState c) {
		PeleCompound g = c.graph;
		for (int q = 0; q < c.levelCount; q++) {
			PeleCompoundLevel? level = c.order[q];
			for (int i = 0; i < level!.itemCount; i++) {
				int item = level!.items[i];
				g.x[item] += level!.x;
				g.y[item] += level!.y;
				if (g.isGroup[item]) {
					PeleCompoundLevel? child = c.order[c.levelOf[item]];
					child!.x = g.x[item] - (g.width[item] / 2.0);
					child!.y = g.y[item] - (g.height[item] / 2.0);
				}
			}
		}
	}

	static void routeInPlane(PeleCompoundState c, PeleCompoundLevel level, int levelIndex, int e, int layerEdge) {
		PeleCompound g = c.graph;
		PeleRoute? route = g.route[e];
		route!.clear();
		for (int at = g.source[e]; (at != level.id) && (g.parent[at] != level.id); at = g.parent[at]) {
			int above = c.levelIndexAround(at);
			route!.appendRoute(c.portRoute[c.portOf(above, e, true)]!, c.order[above]!.x, c.order[above]!.y);
		}
		if (layerEdge >= 0) {
			PeleLevel layer = level.layer!;
			int axis = level.vertical ? 0 : 1;
			for (int i = layer.edgePointStart[layerEdge]; i < layer.edgePointStart[layerEdge + 1]; i += 2) {
				double lx = layer.points[i];
				double ly = layer.points[i + 1];
				route!.append(level.boxX(lx, ly) + level.x, level.boxY(lx, ly) + level.y, axis.toDouble());
			}
		} else {
			route!.appendRoute(c.portRoute[c.portOf(levelIndex, e, g.source[e] != level.id)]!, level.x, level.y);
		}
		int depth = 0;
		for (int at = g.target[e]; (at != level.id) && (g.parent[at] != level.id); at = g.parent[at]) {
			depth++;
		}
		for (int k = depth; k > 0; k--) {
			int at = g.target[e];
			for (int s = 1; s < k; s++) {
				at = g.parent[at];
			}
			int above = c.levelIndexAround(at);
			route!.appendRoute(c.portRoute[c.portOf(above, e, false)]!, c.order[above]!.x, c.order[above]!.y);
		}
		if (g.labelWidth[e] > 0.0) {
			g.labelX[e] += level.x;
			g.labelY[e] += level.y;
		}
	}

	static double hintOf(PeleCompoundState c, PeleCompoundLevel level, int port) {
		PeleCompound g = c.graph;
		bool vertical = PeleDirection.vertical(level.direction);
		PeleRoute? route = g.route[c.portEdge[port]];
		Float64List r = route!.values;
		double bx = level.x + c.portX[port];
		double by = level.y + c.portY[port];
		int at = -1;
		for (int k = 0; (k < route!.count) && ((at < 0) || c.portOut[port]); k += 3) {
			if (((r[k] - bx).abs() < 0.01) && ((r[k + 1] - by).abs() < 0.01)) {
				at = k;
			}
		}
		if (at < 0) {
			return double.nan;
		}
		int a = vertical ? 0 : 1;
		int step = c.portOut[port] ? 3 : (-3);
		int next = at + step;
		while (((next >= 0) && (next < route!.count)) && ((r[next + a] - r[at + a]).abs() < 0.5)) {
			next += step;
		}
		if ((next < 0) || (next >= route!.count)) {
			return double.nan;
		}
		return r[next + a] - (vertical ? (g.x[level.id] - (g.width[level.id] / 2.0)) : (g.y[level.id] - (g.height[level.id] / 2.0)));
	}

	static bool hintLevel(PeleCompoundState c, PeleCompoundLevel level) {
		bool vertical = PeleDirection.vertical(level.direction);
		int end = PeleDirection.opposite(PeleDirection.startSide(level.direction));
		int seen = 0;
		Float64List at = c.arena.doubles(level.portCount);
		Float64List hints = c.arena.doubles(level.portCount);
		Int32List order = c.arena.ints(level.portCount);
		for (int i = 0; i < level.portCount; i++) {
			int port = level.ports[i];
			if (c.portSide[port] != end) {
				continue;
			}
			double hint = PeleCompoundPlace.hintOf(c, level, port);
			if (hint.isNaN) {
				continue;
			}
			c.portHint[port] = hint;
			at[seen] = vertical ? c.portX[port] : c.portY[port];
			hints[seen] = hint;
			order[seen] = seen;
			seen++;
		}
		PeleSort.stableByKey(order, 0, seen, at, c.arena.ints(seen));
		for (int i = 1; i < seen; i++) {
			if (hints[order[i - 1]] > hints[order[i]]) {
				return true;
			}
		}
		return false;
	}
}
