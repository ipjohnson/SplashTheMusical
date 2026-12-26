// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class PeleCompoundOwn {

	static void setUp(PeleCompoundState c) {
		PeleCompound g = c.graph;
		int count = c.strayCount;
		c.ownEdge = c.arena.ints(count);
		c.ownGroup = c.arena.ints(count);
		c.ownMember = c.arena.ints(count);
		c.ownFromGroup = c.arena.bools(count);
		c.ownOffset = c.arena.doubles(count);
		c.ownCount = count;
		for (int k = 0; k < count; k++) {
			int e = c.stray[k];
			bool fromGroup = c.depth[g.source[e]] < c.depth[g.target[e]];
			c.ownEdge[k] = e;
			c.ownGroup[k] = fromGroup ? g.source[e] : g.target[e];
			c.ownMember[k] = fromGroup ? g.target[e] : g.source[e];
			c.ownFromGroup[k] = fromGroup;
		}
		for (int k = 0; k < count; k++) {
			int lines = 0;
			int nth = 0;
			for (int o = 0; o < count; o++) {
				if (c.ownMember[o] == c.ownMember[k]) {
					if (o < k) {
						nth++;
					}
					lines++;
				}
			}
			c.ownOffset[k] = ((nth.toDouble()) - (((lines - 1).toDouble()) / 2.0)) * c.metrics.portPitch;
		}
		c.ownGapX = math.max(c.metrics.endLabelAcross, c.metrics.portPitch / 2.0);
		c.ownGapY = c.metrics.loopGap;
	}

	static double band(PeleCompoundState c, PeleCompoundLevel level) {
		PeleCompound g = c.graph;
		int group = level.id;
		if (group < 0) {
			return 0.0;
		}
		double height = 0.0;
		double widest = 0.0;
		int labelled = 0;
		double rightmost = double.negativeInfinity;
		PeleLevel layer = level.layer!;
		for (int k = 0; k < c.ownCount; k++) {
			if (c.ownGroup[k] != group) {
				continue;
			}
			int e = c.ownEdge[k];
			if (g.labelWidth[e] > 0.0) {
				labelled++;
				height += g.labelHeight[e] + c.ownGapY;
				widest = math.max(widest, g.labelWidth[e]);
			}
			int m = c.ownMember[k];
			int d = m;
			double x = 0.0;
			while (g.parent[d] != group) {
				x += g.x[d] - ((d == m) ? 0.0 : (g.width[d] / 2.0));
				d = g.parent[d];
			}
			double dx = PeleCompoundOwn.layerX(level, layer, level.indexOf(d));
			double mid = (d == m) ? dx : ((dx - (g.width[d] / 2.0)) + x);
			rightmost = math.max(rightmost, mid + c.ownOffset[k]);
		}
		if (labelled == 0) {
			return 0.0;
		}
		Float64List crossing = c.arena.doubles(level.portCount);
		int crossings = 0;
		for (int i = 0; i < level.portCount; i++) {
			int port = level.ports[i];
			if (c.portSide[port] != 0) {
				continue;
			}
			if (level.dummies[i] >= 0) {
				crossing[crossings++] = PeleCompoundOwn.layerX(level, layer, level.dummies[i]);
				continue;
			}
			int inner = c.portInner[port];
			double at = PeleCompoundOwn.layerX(level, layer, level.indexOf(inner));
			if (g.isGroup[inner] && c.endpointBelow(inner, c.portEdge[port], c.portOut[port])) {
				at += c.portX[c.portOf(c.levelOf[inner], c.portEdge[port], c.portOut[port])] - (g.width[inner] / 2.0);
			}
			crossing[crossings++] = at;
		}
		double right = PeleCompoundOwn.clearOf(rightmost + c.ownGapX, widest, crossing, crossings, c.ownGapX) + widest;
		level.boxWidth = math.max(level.boxWidth, (2.0 * (right + g.padX[group])) - level.contentWidth);
		return math.max(0.0, (g.padTop[group] + height) - level.padTop);
	}

	static bool underTopTitle(PeleCompound g, int group, double width, double offset, double clearance) {
		double title = math.max(0.0, g.minWidth[group] - (2.0 * g.padX[group])) / 2.0;
		double mid = (g.titleSide[group].toDouble()) * (((width / 2.0) - g.padX[group]) - title);
		return ((!g.titleLow[group]) && (title > 0.0)) && ((offset - mid).abs() < (title + clearance));
	}

	static void placeEdges(PeleCompoundState c) {
		PeleCompound g = c.graph;
		double pitch = c.metrics.portPitch;
		Float64List taken = c.arena.doubles(g.edgeCount);
		for (int k = 0; k < c.ownCount; k++) {
			int e = c.ownEdge[k];
			int group = c.ownGroup[k];
			int m = c.ownMember[k];
			double top = g.y[m] - (g.height[m] / 2.0);
			int count = 0;
			for (int o = 0; o < g.edgeCount; o++) {
				if ((o == e) || ((g.source[o] != m) && (g.target[o] != m))) {
					continue;
				}
				PeleRoute? route = g.route[o];
				int at = (g.target[o] == m) ? (route!.count - 3) : 0;
				if (((at >= 0) && ((at + 1) < route!.count)) && ((route!.values[at + 1] - top).abs() < 1E-06)) {
					taken[count++] = route!.values[at];
				}
			}
			double want = g.x[m] + c.ownOffset[k];
			double x = want;
			for (int turn = 0; turn < 2; turn++) {
				double step = (turn == 0) ? pitch : (-pitch);
				double tried = want;
				while (PeleCompoundOwn.near(taken, count, tried, pitch)) {
					tried += step;
				}
				if ((2.0 * (tried - g.x[m]).abs()) <= (g.width[m] - pitch)) {
					x = tried;
					break;
				}
			}
			double frame = g.y[group] - (g.height[group] / 2.0);
			if (PeleCompoundOwn.underTopTitle(g, group, g.width[group], x - g.x[group], c.metrics.endLabelAcross)) {
				frame += g.padTop[group];
			}
			PeleRoute? own = g.route[e];
			own!.clear();
			if (c.ownFromGroup[k]) {
				own!.push(x, frame, 0.0);
				own!.push(x, top, 0.0);
			} else {
				own!.push(x, top, 0.0);
				own!.push(x, frame, 0.0);
			}
		}
	}

	static void placeLabels(PeleCompoundState c) {
		PeleCompound g = c.graph;
		List<bool> done = c.arena.bools(c.ownCount);
		Float64List crossing = c.arena.doubles(0);
		for (int first = 0; first < c.ownCount; first++) {
			if (done[first]) {
				continue;
			}
			int group = c.ownGroup[first];
			double rightmost = double.negativeInfinity;
			for (int k = first; k < c.ownCount; k++) {
				if (c.ownGroup[k] == group) {
					rightmost = math.max(rightmost, g.route[c.ownEdge[k]]!.values[0]);
				}
			}
			double y = (g.y[group] - (g.height[group] / 2.0)) + g.padTop[group];
			for (int k = first; k < c.ownCount; k++) {
				if (c.ownGroup[k] != group) {
					continue;
				}
				done[k] = true;
				int e = c.ownEdge[k];
				if (g.labelWidth[e] <= 0.0) {
					continue;
				}
				int count = 0;
				for (int pass = 0; pass < 2; pass++) {
					count = 0;
					for (int o = 0; o < g.edgeCount; o++) {
						Float64List r = g.route[o]!.values;
						for (int at = 3; at < g.route[o]!.count; at += 3) {
							if ((r[at] - r[at - 3]).abs() > 1E-06) {
								continue;
							}
							double lo = math.min(r[at + 1], r[at - 2]);
							double hi = math.max(r[at + 1], r[at - 2]);
							if ((lo < ((y + g.labelHeight[e]) - 1E-06)) && (hi > (y + 1E-06))) {
								if (pass == 1) {
									crossing[count] = r[at];
								}
								count++;
							}
						}
					}
					if ((pass == 0) && (crossing.length < count)) {
						crossing = c.arena.doubles(count);
					}
				}
				g.labelX[e] = PeleCompoundOwn.clearOf(rightmost + c.ownGapX, g.labelWidth[e], crossing, count, c.ownGapX) + (g.labelWidth[e] / 2.0);
				g.labelY[e] = y + (g.labelHeight[e] / 2.0);
				y += g.labelHeight[e] + c.ownGapY;
			}
		}
	}

	static double clearOf(double start, double w, Float64List xs, int count, double gap) {
		PeleSort.doubles(xs, 0, count);
		double at = start;
		for (int i = 0; i < count; i++) {
			if ((xs[i] > (at - gap)) && (xs[i] < ((at + w) + gap))) {
				at = xs[i] + gap;
			}
		}
		return at;
	}

	static bool near(Float64List taken, int count, double x, double pitch) {
		for (int i = 0; i < count; i++) {
			if ((taken[i] - x).abs() < (pitch - 1E-06)) {
				return true;
			}
		}
		return false;
	}

	static double layerX(PeleCompoundLevel level, PeleLevel layer, int item) {
		return level.vertical ? layer.nodeX[item] : level.across(layer.nodeY[item]);
	}
}
