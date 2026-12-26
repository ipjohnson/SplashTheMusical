// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class PeleLayout {

	static void run(PeleLevel level, PeleOptions options, PeleScratch scratch) {
		bool centre = options.centre && (!options.orderOnly);
		bool inLine = options.endsInLine && (!options.orderOnly);
		bool narrow = options.narrow && (!options.orderOnly);
		bool choosePull = options.choosePull && (!options.orderOnly);
		bool choice = ((centre || inLine) || narrow) || choosePull;
		if (!PeleLayout.order(level, options, scratch, choice)) {
			return;
		}
		if (options.orderOnly) {
			PeleLayout.orderOnly(level, options, scratch, scratch.graph);
			return;
		}
		if (!choice) {
			PeleLayout.place(level, options, scratch, false, false, 0, true, false);
			return;
		}
		int m = level.edgeCount;
		Float64List tailOffset = scratch.arena.doubles(m);
		Float64List headOffset = scratch.arena.doubles(m);
		tailOffset.setRange(0, m, level.edgeTailOffset, 0);
		headOffset.setRange(0, m, level.edgeHeadOffset, 0);
		PeleLevelResult? best = PeleLayout.choose(level, options, scratch, tailOffset, headOffset, true);
		if (choosePull && scratch.lines.pulls) {
			best = best ?? (PeleLevelResult(level, scratch.arena));
			level.edgeTailOffset.setRange(0, m, tailOffset, 0);
			level.edgeHeadOffset.setRange(0, m, headOffset, 0);
			PeleLevelResult plain = PeleLayout.choose(level, options, scratch, tailOffset, headOffset, false) ?? (PeleLevelResult(level, scratch.arena));
			if ((plain.straight > best!.straight) || ((plain.straight == best!.straight) && (plain.area < best!.area))) {
				best = plain;
			}
		}
		if (best != null) {
			best!.restore(level);
		}
	}

	static PeleLevelResult? choose(PeleLevel level, PeleOptions options, PeleScratch scratch, Float64List tailOffset, Float64List headOffset, bool pull) {
		bool centre = options.centre;
		bool inLine = options.endsInLine;
		int m = level.edgeCount;
		bool centred = PeleLayout.place(level, options, scratch, centre, inLine, 0, pull, true);
		bool settled = inLine && scratch.ends.inLineMoved;
		int sides = 0;
		for (int side = 1; options.narrow && (side <= 4); side++) {
			if (scratch.places.oneSidedWidth(side) <= (0.8 * scratch.places.balancedWidth)) {
				sides |= 1 << side;
			}
		}
		if (((!centred) && (!settled)) && (sides == 0)) {
			return null;
		}
		PeleLevelResult best = PeleLevelResult(level, scratch.arena);
		if (settled) {
			level.edgeTailOffset.setRange(0, m, tailOffset, 0);
			level.edgeHeadOffset.setRange(0, m, headOffset, 0);
			centred |= PeleLayout.place(level, options, scratch, centre, false, 0, pull, true);
			best = PeleLayout.better(level, best, scratch.arena);
		}
		if (centred) {
			level.edgeTailOffset.setRange(0, m, tailOffset, 0);
			level.edgeHeadOffset.setRange(0, m, headOffset, 0);
			PeleLayout.place(level, options, scratch, false, inLine, 0, pull, true);
			best = PeleLayout.better(level, best, scratch.arena);
			if (inLine && scratch.ends.inLineMoved) {
				level.edgeTailOffset.setRange(0, m, tailOffset, 0);
				level.edgeHeadOffset.setRange(0, m, headOffset, 0);
				PeleLayout.place(level, options, scratch, false, false, 0, pull, true);
				best = PeleLayout.better(level, best, scratch.arena);
			}
		}
		double room = best.area;
		int straight = best.straight;
		for (int side = 1; side <= 4; side++) {
			if ((sides & (1 << side)) == 0) {
				continue;
			}
			level.edgeTailOffset.setRange(0, m, tailOffset, 0);
			level.edgeHeadOffset.setRange(0, m, headOffset, 0);
			PeleLayout.place(level, options, scratch, false, inLine, side, pull, true);
			if ((PeleLayout.straight(level) >= straight) && ((level.width * level.height) <= (0.8 * room))) {
				best = PeleLayout.better(level, best, scratch.arena);
			}
		}
		return best;
	}

	static int straight(PeleLevel level) {
		int count = 0;
		for (int e = 0; e < level.edgeCount; e++) {
			int from = level.edgePointStart[e];
			int to = level.edgePointStart[e + 1];
			bool straight = to > from;
			for (int k = from + 2; (k < to) && straight; k += 2) {
				straight = (level.points[k] - level.points[from]).abs() < 0.5;
			}
			count += straight ? 1 : 0;
		}
		return count;
	}

	static PeleLevelResult better(PeleLevel level, PeleLevelResult best, PeleArena arena) {
		int straight = PeleLayout.straight(level);
		return ((straight > best.straight) || ((straight == best.straight) && ((level.width * level.height) < best.area))) ? (PeleLevelResult(level, arena)) : best;
	}

	static bool order(PeleLevel level, PeleOptions options, PeleScratch scratch, bool keep) {
		int real = level.nodeCount;
		int m = level.edgeCount;
		level.width = 0.0;
		level.height = 0.0;
		scratch.graph.crossings = 0;
		scratch.graph.declared = 0;
		scratch.order.check = scratch.check;
		if (scratch.check != null) {
			scratch.check!.now();
		}
		level.edgePointStart.fillRange(0, m + 1, 0);
		if (real == 0) {
			return false;
		}
		if (((real == 1) && (m == 0)) && (level.nodeKind[0] == 0)) {
			level.nodeRank[0] = 0;
			level.nodeX[0] = (level.nodeWidth[0] / 2.0) - level.nodeBias[0];
			level.nodeY[0] = level.nodeHeight[0] / 2.0;
			level.width = level.nodeWidth[0];
			level.height = level.nodeHeight[0];
			return false;
		}
		int step = (m > 0) ? PeleRanks.step(level, scratch) : 1;
		PeleCycles.run(level, scratch);
		PeleRanks.run(level, scratch, step);
		PeleItems.build(level, options, scratch, step);
		PeleGraph g = scratch.graph;
		g.edgeCount = m;
		if ((g.segments > 0) && (g.maxRank > 0)) {
			scratch.order.keys = options.keepOrder ? level.nodeKey : null;
			scratch.order.run(level, g);
			PeleItems.setPositions(g);
		}
		if (options.keepOrder) {
			PeleItems.keepKeyOrder(level, scratch, g);
		}
		if (scratch.check != null) {
			scratch.check!.now();
		}
		PeleItems.sortNeighbours(scratch, g);
		if (keep) {
			scratch.keptOrder = PeleScratch.ints(scratch.keptOrder, g.n);
			scratch.keptFromOffset = PeleScratch.doubles(scratch.keptFromOffset, g.segments);
			scratch.keptToOffset = PeleScratch.doubles(scratch.keptToOffset, g.segments);
			scratch.keptOrder.setRange(0, g.n, g.order, 0);
			scratch.keptFromOffset.setRange(0, g.segments, g.fromOffset, 0);
			scratch.keptToOffset.setRange(0, g.segments, g.toOffset, 0);
		}
		return true;
	}

	static bool place(PeleLevel level, PeleOptions options, PeleScratch scratch, bool centre, bool inLine, int oneSided, bool pull, bool kept) {
		PeleGraph g = scratch.graph;
		level.width = 0.0;
		level.height = 0.0;
		scratch.ends.inLineMoved = false;
		scratch.places.oneSided = oneSided;
		level.edgePointStart.fillRange(0, level.edgeCount + 1, 0);
		if (kept) {
			g.order.setRange(0, g.n, scratch.keptOrder, 0);
			g.fromOffset.setRange(0, g.segments, scratch.keptFromOffset, 0);
			g.toOffset.setRange(0, g.segments, scratch.keptToOffset, 0);
			PeleItems.setPositions(g);
		}
		if (g.hasEnds) {
			scratch.ends.spread(level, g, options.metrics);
		}
		Float64List xs = scratch.places.run(g, options);
		bool moved = centre && scratch.places.centre(g, xs);
		if (moved) {
			scratch.places.repack(g, xs);
		}
		if (pull) {
			scratch.lines.pullToHeld(g, options, xs);
		}
		scratch.lines.emptyRanks(g);
		if (g.hasEnds) {
			scratch.ends.countFree(g);
			scratch.lines.alignLabels(level, g, scratch.ends, options, xs);
			scratch.ends.inLineFirst = inLine;
			scratch.ends.settle(level, g, scratch.lines, options.metrics, xs);
			scratch.lines.snap(g, options, xs);
			PeleEnds.writeBack(level, g);
		}
		scratch.lines.alignPorts(g, xs);
		if (scratch.check != null) {
			scratch.check!.now();
		}
		scratch.routes.run(level, options, scratch, xs);
		return moved;
	}

	static void orderOnly(PeleLevel level, PeleOptions options, PeleScratch scratch, PeleGraph g) {
		Float64List at = scratch.places.run(g, options);
		for (int i = 0; i < g.real; i++) {
			level.nodeX[i] = at[i];
		}
		int count = 0;
		for (int ei = 0; ei < level.edgeCount; ei++) {
			count += 2 * (2 + (((g.direct[ei] == 0) && (g.firstBend[ei] >= 0)) ? (g.span[ei] - 1) : 0));
		}
		if (level.points.length < count) {
			level.points = Float64List(count);
		}
		Float64List points = level.points;
		int next = 0;
		for (int ei = 0; ei < level.edgeCount; ei++) {
			level.edgePointStart[ei] = next;
			int a = level.edgeTurned[ei] ? level.edgeHead[ei] : level.edgeTail[ei];
			int b = level.edgeTurned[ei] ? level.edgeTail[ei] : level.edgeHead[ei];
			points[next++] = g.rank[a].toDouble();
			points[next++] = at[a];
			if ((g.direct[ei] == 0) && (g.firstBend[ei] >= 0)) {
				for (int d = g.firstBend[ei]; d < ((g.firstBend[ei] + g.span[ei]) - 1); d++) {
					points[next++] = g.rank[d].toDouble();
					points[next++] = at[d];
				}
			}
			points[next++] = g.rank[b].toDouble();
			points[next++] = at[b];
		}
		level.edgePointStart[level.edgeCount] = next;
	}
}
