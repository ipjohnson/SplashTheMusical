// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class DreadItems {

	static void run(DreadInput input, DreadScratch scratch, DreadOptions options) {
		int n = input.nodeCount;
		int m = input.edgeCount;
		int bands = scratch.bandCount;
		int ranks = scratch.rankCount;
		Int32List rank = scratch.nodeRank;
		Int32List tail = scratch.edgeTail;
		Int32List head = scratch.edgeHead;
		List<bool> skipped = scratch.edgeSkipped;
		bool horizontal = (input.direction == 2) || (input.direction == 3);
		int counted = n;
		for (int e = 0; e < m; e++) {
			scratch.check.tick();
			if (!skipped[e]) {
				counted += (rank[head[e]] - rank[tail[e]]) - 1;
			}
		}
		for (int b = 0; b < bands; b++) {
			counted += 2 * ((scratch.bandLast[b] - scratch.bandFirst[b]) + 1);
		}
		int empties = 0;
		for (int g = 0; g < input.groupCount; g++) {
			scratch.check.tick();
			empties += DreadItems.isEmptyInBand(input, scratch, g) ? 1 : 0;
		}
		counted += empties;
		if (counted > (options.mostItems)) {
			throw DreadTooLargeException("items", counted, options.mostItems);
		}
		int slots = (ranks) * (bands);
		if (slots > (options.mostItems)) {
			throw DreadTooLargeException("slots of the groups' borders", slots, options.mostItems);
		}
		scratch.chainStart = DreadScratch.ints(scratch.chainStart, m + 1);
		Int32List chainStart = scratch.chainStart;
		int segments = 0;
		int dummies = 0;
		for (int e = 0; e < m; e++) {
			scratch.check.tick();
			chainStart[e] = segments;
			if (!skipped[e]) {
				segments += rank[head[e]] - rank[tail[e]];
				dummies += (rank[head[e]] - rank[tail[e]]) - 1;
			}
		}
		chainStart[m] = segments;
		int borders = 0;
		for (int b = 0; b < bands; b++) {
			borders += 2 * ((scratch.bandLast[b] - scratch.bandFirst[b]) + 1);
		}
		int most = ((n + dummies) + borders) + empties;
		scratch.nodeItem = DreadScratch.ints(scratch.nodeItem, n);
		scratch.itemKind = DreadScratch.ints(scratch.itemKind, most);
		scratch.itemNode = DreadScratch.ints(scratch.itemNode, most);
		scratch.itemBand = DreadScratch.ints(scratch.itemBand, most);
		scratch.itemRank = DreadScratch.ints(scratch.itemRank, most);
		scratch.itemKey = DreadScratch.doubles(scratch.itemKey, most);
		scratch.itemBreadth = DreadScratch.doubles(scratch.itemBreadth, most);
		scratch.segmentFrom = DreadScratch.ints(scratch.segmentFrom, segments);
		scratch.segmentTo = DreadScratch.ints(scratch.segmentTo, segments);
		scratch.segmentEdge = DreadScratch.ints(scratch.segmentEdge, segments);
		scratch.segmentLabelBreadth = DreadScratch.doubles(scratch.segmentLabelBreadth, segments);
		scratch.segmentLabelDepth = DreadScratch.doubles(scratch.segmentLabelDepth, segments);
		scratch.segmentNearFromBreadth = DreadScratch.doubles(scratch.segmentNearFromBreadth, segments);
		scratch.segmentNearFromDepth = DreadScratch.doubles(scratch.segmentNearFromDepth, segments);
		scratch.segmentNearToBreadth = DreadScratch.doubles(scratch.segmentNearToBreadth, segments);
		scratch.segmentNearToDepth = DreadScratch.doubles(scratch.segmentNearToDepth, segments);
		scratch.segmentFromMarker = DreadScratch.doubles(scratch.segmentFromMarker, segments);
		scratch.segmentToMarker = DreadScratch.doubles(scratch.segmentToMarker, segments);
		scratch.chain = DreadScratch.ints(scratch.chain, segments);
		scratch.edgeJoined = DreadScratch.bools(scratch.edgeJoined, m);
		scratch.borderTop = DreadScratch.ints(scratch.borderTop, ranks * bands);
		scratch.borderBottom = DreadScratch.ints(scratch.borderBottom, ranks * bands);
		scratch.itemCount = 0;
		scratch.segmentCount = 0;
		scratch.unfit = 0;
		for (int v = 0; v < n; v++) {
			scratch.nodeItem[v] = DreadItems.addItem(scratch, 0, v, scratch.nodeBand[v], rank[v], scratch.nodeKey[v], horizontal ? input.nodeHeight[v] : input.nodeWidth[v]);
		}
		int leastRun = DreadItems.compaction(input, scratch);
		Int32List share = scratch.edgeShare;
		Int32List trunk = scratch.trunkSegment;
		Int32List band = scratch.nodeBand;
		for (int e = 0; e < m; e++) {
			scratch.check.tick();
			scratch.edgeJoined[e] = false;
			if (skipped[e]) {
				continue;
			}
			int a = tail[e];
			int b = head[e];
			int common = DreadItems.common(scratch, band[a], band[b]);
			int at = chainStart[e];
			int run = scratch.shareStart[share[e]];
			int previous = scratch.nodeItem[a];
			bool joined = scratch.edgeSharedRun[e] >= leastRun;
			bool parted = false;
			scratch.edgeJoined[e] = joined;
			for (int r = rank[a] + 1; r < rank[b]; r++) {
				int inside = DreadItems.deepest(scratch, band[b], common, r);
				inside = (inside >= 0) ? inside : DreadItems.deepest(scratch, band[a], common, r);
				inside = (inside >= 0) ? inside : common;
				int k = ((run + r) - rank[a]) - 1;
				if (((joined && (!parted)) && (trunk[k] >= 0)) && (!DreadItems.fits(scratch, scratch.itemBand[scratch.segmentTo[trunk[k]]], band[a], band[b]))) {
					scratch.unfit++;
					parted = scratch.clearFrames;
				}
				if ((joined && (!parted)) && (trunk[k] >= 0)) {
					scratch.chain[at++] = trunk[k];
					previous = scratch.segmentTo[trunk[k]];
					continue;
				}
				int dummy = DreadItems.addItem(scratch, 1, -1, inside, r, scratch.nodeKey[a] + (0.001 * ((1 + e).toDouble())), input.pitch);
				int link = DreadItems.addSegment(scratch, previous, dummy, e, 0.0, 0.0);
				scratch.chain[at++] = link;
				if (joined && (!parted)) {
					trunk[k] = link;
				}
				previous = dummy;
			}
			int label = (e * 3) + 0;
			bool shown = input.labelShown[label];
			double width = shown ? input.labelWidth[label] : 0.0;
			double height = shown ? input.labelHeight[label] : 0.0;
			scratch.chain[at] = DreadItems.addSegment(scratch, previous, scratch.nodeItem[b], e, horizontal ? height : width, horizontal ? width : height);
			DreadItems.near(input, scratch, e, horizontal);
		}
		for (int r = 0; r < ranks; r++) {
			for (int b = 0; b < bands; b++) {
				int slot = (r * bands) + b;
				if (DreadItems.spans(scratch, b, r)) {
					int g = scratch.bandGroup[b];
					double padding = input.groupPadding[g];
					double title = horizontal ? input.groupTitleHeight[g] : 0.0;
					double top = math.max(34.0, (padding + title) - 4.0);
					double bottom = math.max(12.0, padding - 4.0);
					scratch.borderTop[slot] = DreadItems.addItem(scratch, 2, -1, b, r, 0.0, top);
					scratch.borderBottom[slot] = DreadItems.addItem(scratch, 3, -1, b, r, 0.0, bottom);
				} else {
					scratch.borderTop[slot] = -1;
					scratch.borderBottom[slot] = -1;
				}
			}
		}
		for (int g = 0; g < input.groupCount; g++) {
			scratch.check.tick();
			if (DreadItems.isEmptyInBand(input, scratch, g)) {
				int b = scratch.groupBand[input.groupParent[g]];
				DreadItems.addItem(scratch, 4, g, b, scratch.bandFirst[b], 4000000000.0 + (g.toDouble()), horizontal ? scratch.emptyHeight[g] : scratch.emptyWidth[g]);
			}
		}
		DreadItems.linkItems(scratch);
	}

	static void near(DreadInput input, DreadScratch scratch, int e, bool horizontal) {
		bool turned = scratch.edgeTurned[e];
		int first = scratch.chain[scratch.chainStart[e]];
		int last = scratch.chain[scratch.chainStart[e + 1] - 1];
		int from = (e * 3) + (turned ? 1 : 2);
		int to = (e * 3) + (turned ? 2 : 1);
		double fromMarker = turned ? input.edgeTargetMarker[e] : input.edgeSourceMarker[e];
		double toMarker = turned ? input.edgeSourceMarker[e] : input.edgeTargetMarker[e];
		scratch.segmentFromMarker[first] = math.max(scratch.segmentFromMarker[first], fromMarker);
		scratch.segmentToMarker[last] = math.max(scratch.segmentToMarker[last], toMarker);
		if (input.labelShown[from]) {
			scratch.segmentNearFromBreadth[first] = math.max(scratch.segmentNearFromBreadth[first], horizontal ? input.labelHeight[from] : input.labelWidth[from]);
			scratch.segmentNearFromDepth[first] = math.max(scratch.segmentNearFromDepth[first], horizontal ? input.labelWidth[from] : input.labelHeight[from]);
		}
		if (input.labelShown[to]) {
			scratch.segmentNearToBreadth[last] = math.max(scratch.segmentNearToBreadth[last], horizontal ? input.labelHeight[to] : input.labelWidth[to]);
			scratch.segmentNearToDepth[last] = math.max(scratch.segmentNearToDepth[last], horizontal ? input.labelWidth[to] : input.labelHeight[to]);
		}
	}

	static bool isEmptyInBand(DreadInput input, DreadScratch scratch, int g) {
		int parent = input.groupParent[g];
		return ((scratch.groupBand[g] < 0) && (parent >= 0)) && (scratch.groupBand[parent] >= 0);
	}

	static int common(DreadScratch scratch, int x, int y) {
		for (int p = x; p >= 0; p = scratch.bandParent[p]) {
			for (int q = y; q >= 0; q = scratch.bandParent[q]) {
				scratch.check.tick();
				if (p == q) {
					return p;
				}
			}
		}
		return -1;
	}

	static bool fits(DreadScratch scratch, int dummy, int tail, int head) {
		return ((dummy < 0) || DreadCost.holds(scratch, dummy, tail)) || DreadCost.holds(scratch, dummy, head);
	}

	static int deepest(DreadScratch scratch, int band, int stop, int r) {
		for (int b = band; (b >= 0) && (b != stop); b = scratch.bandParent[b]) {
			scratch.check.tick();
			if (DreadItems.spans(scratch, b, r)) {
				return b;
			}
		}
		return -1;
	}

	static int compaction(DreadInput input, DreadScratch scratch) {
		int n = input.nodeCount;
		int m = input.edgeCount;
		Int32List rank = scratch.nodeRank;
		Int32List tail = scratch.edgeTail;
		Int32List head = scratch.edgeHead;
		Int32List line = input.edgeLine;
		Int32List tailStart = scratch.tailStart;
		Int32List tailEdges = scratch.tailEdges;
		scratch.edgeShare = DreadScratch.ints(scratch.edgeShare, m);
		scratch.edgeSharedRun = DreadScratch.ints(scratch.edgeSharedRun, m);
		scratch.shareStart = DreadScratch.ints(scratch.shareStart, m);
		Int32List share = scratch.edgeShare;
		Int32List sharedRun = scratch.edgeSharedRun;
		Int32List shareStart = scratch.shareStart;
		for (int v = 0; v < n; v++) {
			for (int t = tailStart[v]; t < tailStart[v + 1]; t++) {
				scratch.check.tick();
				int e = tailEdges[t];
				share[e] = e;
				sharedRun[e] = 0;
				for (int f = tailStart[v]; f < t; f++) {
					if (line[tailEdges[f]] == line[e]) {
						share[e] = tailEdges[f];
						break;
					}
				}
			}
		}
		for (int e = 0; e < m; e++) {
			scratch.check.tick();
			if (!scratch.edgeSkipped[e]) {
				sharedRun[share[e]] = math.max(sharedRun[share[e]], (rank[head[e]] - rank[tail[e]]) - 1);
			}
		}
		int total = 0;
		for (int e = 0; e < m; e++) {
			scratch.check.tick();
			if ((!scratch.edgeSkipped[e]) && (share[e] == e)) {
				shareStart[e] = total;
				total += sharedRun[e];
			}
		}
		scratch.passing = DreadScratch.ints(scratch.passing, total);
		scratch.trunkSegment = DreadScratch.ints(scratch.trunkSegment, total);
		Int32List passing = scratch.passing;
		passing.fillRange(0, total, 0);
		scratch.trunkSegment.fillRange(0, total, -1);
		for (int e = 0; e < m; e++) {
			scratch.check.tick();
			if (!scratch.edgeSkipped[e]) {
				int run = shareStart[share[e]];
				for (int r = rank[tail[e]] + 1; r < rank[head[e]]; r++) {
					passing[((run + r) - rank[tail[e]]) - 1]++;
				}
			}
		}
		int longestRun = 0;
		for (int e = 0; e < m; e++) {
			scratch.check.tick();
			if (scratch.edgeSkipped[e]) {
				continue;
			}
			int run = shareStart[share[e]];
			int shared = 0;
			for (int r = rank[tail[e]] + 1; r < rank[head[e]]; r++) {
				shared += (passing[((run + r) - rank[tail[e]]) - 1] > 1) ? 1 : 0;
			}
			sharedRun[e] = shared;
			longestRun = math.max(longestRun, shared);
		}
		double compaction = input.compaction;
		return (compaction <= 0.0) ? 2147483647 : (1 + (((1.0 - math.min(compaction, 1.0)) * (math.max(longestRun - 1, 0).toDouble())).ceilToDouble().toInt()));
	}

	static void linkItems(DreadScratch scratch) {
		int items = scratch.itemCount;
		int segments = scratch.segmentCount;
		scratch.itemInStart = DreadScratch.ints(scratch.itemInStart, items + 1);
		scratch.itemOutStart = DreadScratch.ints(scratch.itemOutStart, items + 1);
		scratch.itemIn = DreadScratch.ints(scratch.itemIn, segments);
		scratch.itemOut = DreadScratch.ints(scratch.itemOut, segments);
		Int32List inStart = scratch.itemInStart;
		Int32List outStart = scratch.itemOutStart;
		inStart.fillRange(0, items + 1, 0);
		outStart.fillRange(0, items + 1, 0);
		for (int s = 0; s < segments; s++) {
			scratch.check.tick();
			outStart[scratch.segmentFrom[s] + 1]++;
			inStart[scratch.segmentTo[s] + 1]++;
		}
		for (int i = 0; i < items; i++) {
			outStart[i + 1] += outStart[i];
			inStart[i + 1] += inStart[i];
		}
		for (int s = 0; s < segments; s++) {
			scratch.check.tick();
			scratch.itemOut[outStart[scratch.segmentFrom[s]]++] = s;
			scratch.itemIn[inStart[scratch.segmentTo[s]]++] = s;
		}
		for (int i = items; i > 0; i--) {
			outStart[i] = outStart[i - 1];
			inStart[i] = inStart[i - 1];
		}
		outStart[0] = 0;
		inStart[0] = 0;
	}

	static bool spans(DreadScratch scratch, int band, int r) {
		return ((band >= 0) && (r >= scratch.bandFirst[band])) && (r <= scratch.bandLast[band]);
	}

	static int addItem(DreadScratch scratch, int kind, int node, int band, int r, double key, double breadth) {
		int i = scratch.itemCount;
		scratch.itemKind[i] = kind;
		scratch.itemNode[i] = node;
		scratch.itemBand[i] = band;
		scratch.itemRank[i] = r;
		scratch.itemKey[i] = key;
		scratch.itemBreadth[i] = breadth;
		scratch.itemCount = i + 1;
		return i;
	}

	static int addSegment(DreadScratch scratch, int from, int to, int edge, double labelBreadth, double labelDepth) {
		int s = scratch.segmentCount;
		scratch.segmentFrom[s] = from;
		scratch.segmentTo[s] = to;
		scratch.segmentEdge[s] = edge;
		scratch.segmentLabelBreadth[s] = labelBreadth;
		scratch.segmentLabelDepth[s] = labelDepth;
		scratch.segmentNearFromBreadth[s] = 0.0;
		scratch.segmentNearFromDepth[s] = 0.0;
		scratch.segmentNearToBreadth[s] = 0.0;
		scratch.segmentNearToDepth[s] = 0.0;
		scratch.segmentFromMarker[s] = 0.0;
		scratch.segmentToMarker[s] = 0.0;
		scratch.segmentCount = s + 1;
		return s;
	}
}
