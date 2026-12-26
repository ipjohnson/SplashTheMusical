// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class PeleDiagramLayout {

	static void run(PeleDiagram d, PeleScratch scratch) {
		PeleMetrics m = d.metrics;
		int nodeCount = d.nodeCount;
		int items = nodeCount + d.groupCount;
		if (!d.pooled) {
			scratch.arena.reset();
		}
		PeleCompound c = PeleCompound(items, d.edgeCount, scratch.arena);
		for (int i = 0; i < nodeCount; i++) {
			c.width[i] = d.nodeWidth[i];
			c.height[i] = d.nodeHeight[i];
			c.seq[i] = i;
			c.parent[i] = ((d.nodeParent[i] >= 0) && (d.nodeParent[i] < d.groupCount)) ? (nodeCount + d.nodeParent[i]) : (-1);
		}
		Float64List bands = scratch.arena.doubles(d.groupCount);
		for (int j = 0; j < d.groupCount; j++) {
			int at = nodeCount + j;
			c.isGroup[at] = true;
			c.direction[at] = d.groupDirection[j];
			c.padX[at] = math.max(d.groupPadLeft[j], d.groupPadRight[j]);
			c.titleLow[at] = d.groupTitleLow[j];
			c.titleSide[at] = d.groupTitleSide[j];
			c.padTop[at] = d.groupPadTop[j] + (d.groupTitleLow[j] ? 0.0 : d.groupTitleHeight[j]);
			c.padBottom[at] = d.groupPadBottom[j] + (d.groupTitleLow[j] ? d.groupTitleHeight[j] : 0.0);
			bands[j] = d.groupTitleLow[j] ? d.groupPadBottom[j] : d.groupPadTop[j];
			c.minWidth[at] = d.groupTitleWidth[j] + (2.0 * c.padX[at]);
			c.seq[at] = at;
			c.span[at] = double.infinity;
			c.loopWidth[at] = 2.0 * d.groupMargin;
			c.loopHeight[at] = 2.0 * d.groupMargin;
			c.parent[at] = ((d.groupParent[j] >= 0) && (d.groupParent[j] < d.groupCount)) ? (nodeCount + d.groupParent[j]) : (-1);
		}
		for (int e = 0; e < d.edgeCount; e++) {
			c.source[e] = d.edgeSource[e];
			c.target[e] = d.edgeTarget[e];
		}
		PeleCompoundLayout.inheritCrossedDirections(c, scratch.arena);
		for (int i = 0; i < nodeCount; i++) {
			bool sideways = PeleDiagramLayout.sideways(c, i, d.direction);
			double span = sideways ? d.nodeSpanSideways[i] : d.nodeSpan[i];
			c.span[i] = span.isNaN ? math.max(0.0, (sideways ? d.nodeHeight[i] : d.nodeWidth[i]) - (2.0 * m.corner)) : span;
		}
		Int32List loopSide = scratch.arena.ints(items);
		Int32List loopCount = scratch.arena.ints(items);
		for (int e = 0; e < d.edgeCount; e++) {
			int src = d.edgeSource[e];
			if (src == d.edgeTarget[e]) {
				loopCount[src]++;
				bool below = PeleDiagramLayout.sideways(c, src, d.direction);
				bool round = src >= nodeCount;
				bool far = (loopCount[src] & 1) == 0;
				double label = below ? d.edgeLabelHeight[e] : d.edgeLabelWidth[e];
				double room = m.loop + ((label > 0.0) ? (label + m.loopGap) : 0.0);
				double shift = (far ? (-room) : room) / 2.0;
				if (below && round) {
					c.loopHeight[src] += 2.0 * room;
				} else if (round) {
					c.loopWidth[src] += 2.0 * room;
				} else if (below) {
					c.height[src] += room;
					c.biasY[src] += shift;
				} else {
					c.width[src] += room;
					c.biasX[src] += shift;
				}
				loopSide[src] = below ? 2 : 1;
			}
			double gap = ((d.edgeLabelWidth[e] > 0.0) || (d.edgeLabelHeight[e] > 0.0)) ? m.endLabelAlong : 0.0;
			c.minLen[e] = math.max(1.0, (d.edgeMinLen[e] + 0.5).floorToDouble()).toInt();
			c.labelWidth[e] = d.edgeLabelWidth[e];
			c.labelHeight[e] = d.edgeLabelHeight[e];
			c.heads[e] = d.edgeHeads[e];
			c.sourceShared[e] = (d.edgeSourceShared[e] && (src != d.edgeTarget[e])) && (src < nodeCount);
			c.targetShared[e] = (d.edgeTargetShared[e] && (src != d.edgeTarget[e])) && (d.edgeTarget[e] < nodeCount);
			if ((d.edgeStartLabelWidth[e] > 0.0) || (d.edgeStartLabelHeight[e] > 0.0)) {
				double along = (m.endLabelAlong + d.edgeStartMarker[e]) + gap;
				c.startRoomAcross[e] = d.edgeStartLabelWidth[e] + along;
				c.startRoomDown[e] = d.edgeStartLabelHeight[e] + along;
			}
			if ((d.edgeEndLabelWidth[e] > 0.0) || (d.edgeEndLabelHeight[e] > 0.0)) {
				double along = (m.endLabelAlong + math.max(d.edgeEndMarker[e], d.headRoom)) + gap;
				c.endRoomAcross[e] = d.edgeEndLabelWidth[e] + along;
				c.endRoomDown[e] = d.edgeEndLabelHeight[e] + along;
			}
		}
		PeleOptions options = PeleOptions();
		options.nodeSep = d.nodeSpacing;
		options.edgeSep = d.edgeSpacing;
		options.rankSep = d.rankSpacing;
		options.tracks = d.routing == 1;
		options.straight = d.routing == 2;
		options.headRoom = d.headRoom;
		options.centre = d.centre;
		options.endsInLine = d.endsInLine;
		options.narrow = d.narrow;
		options.pack = d.pack;
		options.choosePull = d.choosePull;
		options.metrics = m;
		PeleCompoundLayout.run(c, d.direction, options, scratch, d.levels);
		double pad = d.padding;
		for (int i = 0; i < nodeCount; i++) {
			d.nodeX[i] = c.x[i] + pad;
			d.nodeY[i] = c.y[i] + pad;
		}
		for (int j = 0; j < d.groupCount; j++) {
			int at = nodeCount + j;
			double x = c.x[at] + pad;
			double y = c.y[at] + pad;
			d.groupX[j] = x;
			d.groupY[j] = y;
			d.groupWidth[j] = c.width[at];
			d.groupHeight[j] = c.height[at];
			d.groupTitleX[j] = x + ((c.titleSide[at].toDouble()) * (((c.width[at] / 2.0) - c.padX[at]) - (d.groupTitleWidth[j] / 2.0)));
			d.groupTitleY[j] = y + (((c.titleLow[at] ? 1 : (-1)).toDouble()) * (((c.height[at] / 2.0) - (bands[j] / 2.0)) - (d.groupTitleHeight[j] / 2.0)));
		}
		Int32List loopSeen = scratch.arena.ints(items);
		Float64List loopUsed = scratch.arena.doubles(2 * items);
		for (int e = 0; e < d.edgeCount; e++) {
			int src = d.edgeSource[e];
			int dst = d.edgeTarget[e];
			PeleRoute? route = d.edgeRoute[e];
			route!.clear();
			if (src == dst) {
				PeleDiagramLayout.selfLoop(d, e, src, loopSide[src] == 2, loopSeen[src]++, loopUsed);
				continue;
			}
			PeleRoute? from = c.route[e];
			for (int p = 0; (p + 2) < from!.count; p += 3) {
				route!.push(from!.values[p] + pad, from!.values[p + 1] + pad, ((from!.values[p + 2] == 1.0) ? 1 : 0).toDouble());
			}
			if (d.square && (d.routing == 1)) {
				PeleDiagramLayout.square(route!);
			}
			d.edgeSourceSide[e] = PeleDiagramLayout.sideOf(d, src, route!, 0, PeleDirection.opposite(PeleDirection.startSide(d.direction)));
			d.edgeTargetSide[e] = PeleDiagramLayout.sideOf(d, dst, route!, route!.count - 3, PeleDirection.startSide(d.direction));
			if ((c.labelWidth[e] > 0.0) || (c.labelHeight[e] > 0.0)) {
				d.edgeLabelX[e] = c.labelX[e] + pad;
				d.edgeLabelY[e] = c.labelY[e] + pad;
			}
		}
		d.width = c.totalWidth + (2.0 * pad);
		d.height = c.totalHeight + (2.0 * pad);
		PeleDiagramLayout.clearTitles(d, scratch.arena);
		PeleDiagramLayout.endLabels(d, scratch.arena);
	}

	static double boxX(PeleDiagram d, int item) {
		return (item < d.nodeCount) ? d.nodeX[item] : d.groupX[item - d.nodeCount];
	}

	static double boxY(PeleDiagram d, int item) {
		return (item < d.nodeCount) ? d.nodeY[item] : d.groupY[item - d.nodeCount];
	}

	static double boxWidth(PeleDiagram d, int item) {
		return (item < d.nodeCount) ? d.nodeWidth[item] : d.groupWidth[item - d.nodeCount];
	}

	static double boxHeight(PeleDiagram d, int item) {
		return (item < d.nodeCount) ? d.nodeHeight[item] : d.groupHeight[item - d.nodeCount];
	}

	static bool sideways(PeleCompound c, int item, int rootDirection) {
		int direction = -1;
		int steps = 0;
		for (int p = c.parent[item]; ((p >= 0) && (direction == (-1))) && (steps < c.itemCount); p = c.parent[p]) {
			direction = c.direction[p];
			steps++;
		}
		return !PeleDirection.vertical((direction == (-1)) ? rootDirection : direction);
	}

	static void square(PeleRoute route) {
		Float64List r = route.values;
		for (int k = 3; k < route.count; k += 3) {
			double dx = r[k] - r[k - 3];
			double dy = r[k + 1] - r[k - 2];
			if ((dx.abs() <= 0.01) || (dy.abs() <= 0.01)) {
				continue;
			}
			int at = (dy.abs() < dx.abs()) ? 1 : 0;
			double off = (at == 1) ? dy : dx;
			if (off.abs() >= 1.0) {
				continue;
			}
			double level = r[k + at];
			for (int j = k; (j < route.count) && ((r[j + at] - level).abs() <= 0.01); j += 3) {
				r[j + at] -= off;
			}
		}
	}

	static int sideOf(PeleDiagram d, int item, PeleRoute route, int at, int fallback) {
		if ((at < 0) || (at >= route.count)) {
			return fallback;
		}
		double dx = route.values[at] - PeleDiagramLayout.boxX(d, item);
		double dy = route.values[at + 1] - PeleDiagramLayout.boxY(d, item);
		double w = PeleDiagramLayout.boxWidth(d, item);
		double h = PeleDiagramLayout.boxHeight(d, item);
		double rx = (w > 0.0) ? (dx.abs() / (w / 2.0)) : dx.abs();
		double ry = (h > 0.0) ? (dy.abs() / (h / 2.0)) : dy.abs();
		if ((rx < 1E-06) && (ry < 1E-06)) {
			return fallback;
		}
		if (ry >= rx) {
			return (dy < 0.0) ? 0 : 2;
		}
		return (dx < 0.0) ? 3 : 1;
	}

	static void selfLoop(PeleDiagram d, int e, int item, bool below, int nth, Float64List used) {
		PeleMetrics m = d.metrics;
		int i = nth & 1;
		int s = 1 - (2 * i);
		double off = used[(2 * item) + i];
		bool labelled = (d.edgeLabelWidth[e] > 0.0) || (d.edgeLabelHeight[e] > 0.0);
		double size = below ? d.edgeLabelHeight[e] : d.edgeLabelWidth[e];
		used[(2 * item) + i] = (off + m.loop) + ((labelled && (size != 0.0)) ? (size + m.loopGap) : 0.0);
		double f = 0.5 - (0.25 / (((nth >> 1) + 1).toDouble()));
		double bx = PeleDiagramLayout.boxX(d, item);
		double by = PeleDiagramLayout.boxY(d, item);
		double bw = PeleDiagramLayout.boxWidth(d, item);
		double bh = PeleDiagramLayout.boxHeight(d, item);
		PeleRoute? route = d.edgeRoute[e];
		if (below) {
			double y = by + (((s.toDouble()) * bh) / 2.0);
			double reach = y + ((s.toDouble()) * (off + m.loop));
			double x0 = bx - (bw * f);
			double x1 = bx + (bw * f);
			route!.push(x0, y, 0.0);
			route!.push(x0, reach, 0.0);
			route!.push(x1, reach, 1.0);
			route!.push(x1, y, 0.0);
			if (labelled) {
				d.edgeLabelX[e] = bx;
				d.edgeLabelY[e] = (reach + ((s.toDouble()) * m.loopGap)) + (((s.toDouble()) * d.edgeLabelHeight[e]) / 2.0);
			}
			d.edgeSourceSide[e] = (s > 0) ? 2 : 0;
			d.edgeTargetSide[e] = d.edgeSourceSide[e];
			return;
		}
		double x = bx + (((s.toDouble()) * bw) / 2.0);
		double far = x + ((s.toDouble()) * (off + m.loop));
		double y0 = by - (bh * f);
		double y1 = by + (bh * f);
		route!.push(x, y0, 1.0);
		route!.push(far, y0, 1.0);
		route!.push(far, y1, 0.0);
		route!.push(x, y1, 1.0);
		if (labelled) {
			d.edgeLabelX[e] = (far + ((s.toDouble()) * m.loopGap)) + (((s.toDouble()) * d.edgeLabelWidth[e]) / 2.0);
			d.edgeLabelY[e] = by;
		}
		d.edgeSourceSide[e] = (s > 0) ? 1 : 3;
		d.edgeTargetSide[e] = d.edgeSourceSide[e];
	}

	static void clearTitles(PeleDiagram d, PeleArena arena) {
		double gap = d.metrics.endLabelAcross;
		int segments = 0;
		for (int e = 0; e < d.edgeCount; e++) {
			segments += math.max(0, (d.edgeRoute[e]!.count ~/ 3) - 1);
		}
		Float64List lo = arena.doubles(segments);
		Float64List hi = arena.doubles(segments);
		Int32List order = arena.ints(segments);
		Int32List spare = arena.ints(segments);
		for (int j = 0; j < d.groupCount; j++) {
			double width = d.groupTitleWidth[j];
			double height = d.groupTitleHeight[j];
			if ((width <= 1.0) || (height <= 1.0)) {
				continue;
			}
			double x = d.groupTitleX[j];
			double y = d.groupTitleY[j];
			double half = width / 2.0;
			double reach = gap + half;
			int taken = 0;
			for (int e = 0; e < d.edgeCount; e++) {
				Float64List r = d.edgeRoute[e]!.values;
				for (int p = 3; p < d.edgeRoute[e]!.count; p += 3) {
					double top = math.min(r[p - 2], r[p + 1]);
					double bottom = math.max(r[p - 2], r[p + 1]);
					if ((top < ((y + (height / 2.0)) - 0.5)) && (bottom > ((y - (height / 2.0)) + 0.5))) {
						lo[taken] = math.min(r[p - 3], r[p]) - reach;
						hi[taken] = math.max(r[p - 3], r[p]) + reach;
						taken++;
					}
				}
			}
			if (!PeleDiagramLayout.hit(lo, hi, taken, x, gap + 0.5)) {
				continue;
			}
			double room = ((d.groupWidth[j] / 2.0) - math.max(d.groupPadLeft[j], d.groupPadRight[j])) - half;
			if (room < 0.0) {
				continue;
			}
			bool found = false;
			double best = 0.0;
			for (int k = 0; k < (2 * taken); k++) {
				double at = ((k & 1) == 0) ? lo[k >> 1] : hi[k >> 1];
				if (((at - d.groupX[j]).abs() > room) || PeleDiagramLayout.hit(lo, hi, taken, at, 0.0)) {
					continue;
				}
				double nearer = (at - x).abs() - (best - x).abs();
				if (((!found) || (nearer < 0.0)) || ((nearer == 0.0) && (at < best))) {
					found = true;
					best = at;
				}
			}
			d.groupTitleX[j] = found ? best : PeleDiagramLayout.bestClearance(lo, hi, taken, order, spare, gap, d.groupX[j] - room, d.groupX[j] + room, x);
		}
	}

	static void endLabels(PeleDiagram d, PeleArena arena) {
		int wanted = 0;
		for (int e = 0; e < d.edgeCount; e++) {
			wanted += (PeleDiagramLayout.hasStartLabel(d, e) ? 1 : 0) + (PeleDiagramLayout.hasEndLabel(d, e) ? 1 : 0);
		}
		if (wanted == 0) {
			return;
		}
		PeleMetrics m = d.metrics;
		PeleRects walls = PeleRects(d.nodeCount + d.groupCount, arena);
		for (int i = 0; i < d.nodeCount; i++) {
			walls.addCentred(d.nodeX[i], d.nodeY[i], d.nodeWidth[i], d.nodeHeight[i]);
		}
		for (int j = 0; j < d.groupCount; j++) {
			if ((d.groupTitleWidth[j] > 0.0) || (d.groupTitleHeight[j] > 0.0)) {
				walls.addCentred(d.groupTitleX[j], d.groupTitleY[j], d.groupTitleWidth[j], d.groupTitleHeight[j]);
			}
		}
		PeleRects taken = PeleRects((3 * d.edgeCount) + wanted, arena);
		bool straight = d.routing == 2;
		for (int e = 0; e < d.edgeCount; e++) {
			PeleRoute? route = d.edgeRoute[e];
			if ((d.edgeLabelWidth[e] > 0.0) || (d.edgeLabelHeight[e] > 0.0)) {
				taken.addCentred(d.edgeLabelX[e], d.edgeLabelY[e], d.edgeLabelWidth[e], d.edgeLabelHeight[e]);
			}
			if (route!.count < 6) {
				continue;
			}
			if ((d.edgeStartMarker[e] > 0.0) || (d.edgeStartMarkerWidth[e] > 0.0)) {
				PeleDiagramLayout.addMarker(taken, route!, false, d.edgeSourceSide[e], d.edgeStartMarker[e], d.edgeStartMarkerWidth[e], straight);
			}
			if ((d.edgeEndMarker[e] > 0.0) || (d.edgeEndMarkerWidth[e] > 0.0)) {
				PeleDiagramLayout.addMarker(taken, route!, true, d.edgeTargetSide[e], d.edgeEndMarker[e], d.edgeEndMarkerWidth[e], straight);
			}
		}
		for (int e = 0; e < d.edgeCount; e++) {
			PeleRoute? route = d.edgeRoute[e];
			if (route!.count == 0) {
				continue;
			}
			if (PeleDiagramLayout.hasStartLabel(d, e)) {
				double along = m.endLabelAlong + d.edgeStartMarker[e];
				PeleDiagramLayout.endLabelAt(d, e, false, d.edgeSourceSide[e], d.edgeStartLabelWidth[e], d.edgeStartLabelHeight[e], along, walls, taken);
				taken.addCentred(d.edgeStartLabelX[e], d.edgeStartLabelY[e], d.edgeStartLabelWidth[e], d.edgeStartLabelHeight[e]);
			}
			if (PeleDiagramLayout.hasEndLabel(d, e)) {
				double along = m.endLabelAlong + math.max(d.edgeEndMarker[e], d.headRoom);
				PeleDiagramLayout.endLabelAt(d, e, true, d.edgeTargetSide[e], d.edgeEndLabelWidth[e], d.edgeEndLabelHeight[e], along, walls, taken);
				taken.addCentred(d.edgeEndLabelX[e], d.edgeEndLabelY[e], d.edgeEndLabelWidth[e], d.edgeEndLabelHeight[e]);
			}
		}
	}

	static bool hasStartLabel(PeleDiagram d, int e) {
		return (d.edgeStartLabelWidth[e] > 0.0) || (d.edgeStartLabelHeight[e] > 0.0);
	}

	static bool hasEndLabel(PeleDiagram d, int e) {
		return (d.edgeEndLabelWidth[e] > 0.0) || (d.edgeEndLabelHeight[e] > 0.0);
	}

	static void addMarker(PeleRects taken, PeleRoute route, bool atEnd, int side, double length, double width, bool straight) {
		Float64List r = route.values;
		int a = atEnd ? (route.count - 3) : 0;
		int b = atEnd ? (route.count - 6) : 3;
		double ax = r[a];
		double ay = r[a + 1];
		double legX = r[b] - ax;
		double legY = r[b + 1] - ay;
		double leg = JsMath.hypot(legX, legY);
		bool along = straight && (leg > 0.0);
		double dx = along ? (legX / leg) : (((side == 3) ? (-1) : ((side == 1) ? 1 : 0)).toDouble());
		double dy = along ? (legY / leg) : (((side == 0) ? (-1) : ((side == 2) ? 1 : 0)).toDouble());
		double h = width / 2.0;
		double x0 = ax - (dy * h);
		double x1 = ax + (dy * h);
		double x2 = (ax + (dx * length)) - (dy * h);
		double x3 = (ax + (dx * length)) + (dy * h);
		double y0 = ay + (dx * h);
		double y1 = ay - (dx * h);
		double y2 = (ay + (dy * length)) + (dx * h);
		double y3 = (ay + (dy * length)) - (dx * h);
		taken.add(math.min(math.min(x0, x1), math.min(x2, x3)), math.min(math.min(y0, y1), math.min(y2, y3)), math.max(math.max(x0, x1), math.max(x2, x3)), math.max(math.max(y0, y1), math.max(y2, y3)));
	}

	static void endLabelAt(PeleDiagram d, int e, bool atEnd, int side, double width, double height, double along, PeleRects walls, PeleRects taken) {
		PeleRoute? route = d.edgeRoute[e];
		Float64List r = route!.values;
		int first = atEnd ? (route!.count - 3) : 0;
		int step = atEnd ? (-3) : 3;
		double px = r[first];
		double py = r[first + 1];
		bool horizontal = (side == 3) || (side == 1);
		int sign = ((side == 0) || (side == 3)) ? (-1) : 1;
		int lean = 0;
		for (int k = first; (k >= 0) && (k < route!.count); k += step) {
			double off = horizontal ? (r[k + 1] - py) : (r[k] - px);
			if (off.abs() > 1E-06) {
				lean = (off > 0.0) ? 1 : (-1);
				break;
			}
		}
		double deep = horizontal ? width : height;
		double wide = horizontal ? height : width;
		double across = d.metrics.endLabelAcross + (wide / 2.0);
		int near = (lean > 0) ? (-1) : 1;
		double a = PeleDiagramLayout.pushFor(px, py, horizontal, sign, near, along, deep, across, width, height, walls, taken);
		double b = PeleDiagramLayout.pushFor(px, py, horizontal, sign, -near, along, deep, across, width, height, walls, taken);
		int away = near;
		double push = 0.0;
		if ((!a.isNaN) && (b.isNaN || (a <= b))) {
			push = a;
		} else if (!b.isNaN) {
			away = -near;
			push = b;
		}
		double reach = (horizontal ? px : py) + ((sign.toDouble()) * ((along + push) + (deep / 2.0)));
		double beside = (horizontal ? py : px) + ((away.toDouble()) * across);
		double x = horizontal ? reach : beside;
		double y = horizontal ? beside : reach;
		if (atEnd) {
			d.edgeEndLabelX[e] = x;
			d.edgeEndLabelY[e] = y;
		} else {
			d.edgeStartLabelX[e] = x;
			d.edgeStartLabelY[e] = y;
		}
	}

	static double pushFor(double px, double py, bool horizontal, int sign, int away, double along, double deep, double across, double width, double height, PeleRects walls, PeleRects taken) {
		double push = 0.0;
		for (int tries = 0; tries <= taken.count; tries++) {
			double reach = (horizontal ? px : py) + ((sign.toDouble()) * ((along + push) + (deep / 2.0)));
			double beside = (horizontal ? py : px) + ((away.toDouble()) * across);
			double x = horizontal ? reach : beside;
			double y = horizontal ? beside : reach;
			double x0 = x - (width / 2.0);
			double y0 = y - (height / 2.0);
			double x1 = x + (width / 2.0);
			double y1 = y + (height / 2.0);
			if (walls.firstHit(x0, y0, x1, y1) >= 0) {
				return double.nan;
			}
			int hit = taken.firstHit(x0, y0, x1, y1);
			if (hit < 0) {
				return push;
			}
			double lo = horizontal ? x0 : y0;
			double hi = horizontal ? x1 : y1;
			double hitLo = horizontal ? taken.x0[hit] : taken.y0[hit];
			double hitHi = horizontal ? taken.x1[hit] : taken.y1[hit];
			push += (sign > 0) ? (hitHi - lo) : (hi - hitLo);
		}
		return double.nan;
	}

	static bool hit(Float64List lo, Float64List hi, int count, double at, double inside) {
		for (int k = 0; k < count; k++) {
			if ((at > (lo[k] + inside)) && (at < (hi[k] - inside))) {
				return true;
			}
		}
		return false;
	}

	static double bestClearance(Float64List lo, Float64List hi, int count, Int32List order, Int32List spare, double gap, double from, double to, double x) {
		for (int k = 0; k < count; k++) {
			order[k] = k;
		}
		PeleSort.stableByKey(order, 0, count, lo, spare);
		double bestX = x;
		double bestClear = double.negativeInfinity;
		for (int turn = 0; turn < 2; turn++) {
			double at = (turn == 0) ? from : to;
			double clear = double.infinity;
			for (int k = 0; k < count; k++) {
				clear = math.min(clear, math.max((lo[k] + gap) - at, (at - hi[k]) + gap));
			}
			if (PeleDiagramLayout.better(clear, at, bestClear, bestX, x)) {
				bestClear = clear;
				bestX = at;
			}
		}
		double reach = hi[order[0]] - gap;
		for (int k = 1; k < count; k++) {
			double start = lo[order[k]] + gap;
			double mid = (reach + start) / 2.0;
			if (((mid > from) && (mid < to)) && PeleDiagramLayout.better((start - reach) / 2.0, mid, bestClear, bestX, x)) {
				bestClear = (start - reach) / 2.0;
				bestX = mid;
			}
			reach = math.max(reach, hi[order[k]] - gap);
		}
		return bestX;
	}

	static bool better(double clear, double at, double bestClear, double bestX, double x) {
		if (!(clear >= (-0.5))) {
			return false;
		}
		double by = bestClear - clear;
		if ((by == 0.0) || by.isNaN) {
			by = (at - x).abs() - (bestX - x).abs();
		}
		if ((by == 0.0) || by.isNaN) {
			by = at - bestX;
		}
		return by < 0.0;
	}
}
