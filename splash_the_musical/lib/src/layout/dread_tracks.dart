// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class DreadTracks {
	static const double LabelLift = 10.0;
	static const double PairHalfBreadth = 14.0;
	static const double PairMinSpare = 32.0;
	static const double PairTurn = 22.0;
	static const double PairLabelGap = 14.0;
	static const double PairMarkerGap = 4.0;

	static void run(DreadInput input, DreadScratch scratch, DreadOptions options) {
		int n = input.nodeCount;
		int ranks = scratch.rankCount;
		int segments = scratch.segmentCount;
		int items = scratch.itemCount;
		double pitch = input.pitch;
		double rankGap = input.rankGap;
		Int32List rank = scratch.nodeRank;
		int netLimit = options.netChecks(items);
		scratch.netChecks = 0;
		scratch.levelDepth = DreadScratch.doubles(scratch.levelDepth, ranks);
		scratch.levelStart = DreadScratch.doubles(scratch.levelStart, ranks);
		scratch.trackBase = DreadScratch.doubles(scratch.trackBase, ranks);
		scratch.segmentTrack = DreadScratch.ints(scratch.segmentTrack, segments);
		scratch.jogs = DreadScratch.ints(scratch.jogs, segments);
		scratch.netLow = DreadScratch.doubles(scratch.netLow, segments);
		scratch.netHigh = DreadScratch.doubles(scratch.netHigh, segments);
		scratch.netFirst = DreadScratch.ints(scratch.netFirst, segments);
		scratch.netLast = DreadScratch.ints(scratch.netLast, segments);
		scratch.nextJog = DreadScratch.ints(scratch.nextJog, segments);
		scratch.netOrder = DreadScratch.ints(scratch.netOrder, segments);
		scratch.netTrack = DreadScratch.ints(scratch.netTrack, segments);
		scratch.itemNet = DreadScratch.ints(scratch.itemNet, items);
		scratch.sortBlocks = DreadScratch.ints(scratch.sortBlocks, segments);
		scratch.sortKeys = DreadScratch.doubles(scratch.sortKeys, segments);
		Float64List levelDepth = scratch.levelDepth;
		Float64List levelStart = scratch.levelStart;
		Int32List track = scratch.segmentTrack;
		levelDepth.fillRange(0, ranks, 0.0);
		levelStart.fillRange(0, ranks, 0.0);
		scratch.trackBase.fillRange(0, ranks, 0.0);
		track.fillRange(0, segments, -1);
		scratch.itemNet.fillRange(0, items, -1);
		for (int v = 0; v < n; v++) {
			levelDepth[rank[v]] = math.max(levelDepth[rank[v]], DreadTracks.depth(input, v));
		}
		for (int i = 0; i < items; i++) {
			scratch.check.tick();
			if (scratch.itemKind[i] == 4) {
				int r = scratch.itemRank[i];
				levelDepth[r] = math.max(levelDepth[r], DreadTracks.groupDepth(input, scratch, scratch.itemNode[i]));
			}
		}
		DreadTracks.loopDepths(input, scratch);
		DreadTracks.rooms(input, scratch);
		for (int r = 0; (r + 1) < ranks; r++) {
			scratch.check.tick();
			double labelZone = 0.0;
			double tailZone = 0.0;
			double reach = 0.0;
			for (int x = scratch.rankSegmentStart[r]; x < scratch.rankSegmentStart[r + 1]; x++) {
				scratch.check.tick();
				int s = scratch.rankSegments[x];
				double depth = math.max(scratch.segmentLabelDepth[s], scratch.segmentNearToDepth[s]);
				labelZone = math.max(labelZone, (depth > 0.0) ? ((depth + scratch.segmentToMarker[s]) + 8.0) : 0.0);
				reach = math.max(reach, (depth > 0.0) ? (((depth + scratch.segmentToMarker[s]) + 20.0) + scratch.segmentFromMarker[s]) : 0.0);
				if ((options.reservePairSpace && (scratch.segmentLabelDepth[s] > 0.0)) && scratch.edgeTurned[scratch.segmentEdge[s]]) {
					reach = math.max(reach, DreadTracks.pairReach(input, scratch, s));
				}
				double tail = scratch.segmentNearFromDepth[s];
				tailZone = math.max(tailZone, (tail > 0.0) ? (((tail + scratch.segmentFromMarker[s]) + 10.0) + 8.0) : 0.0);
			}
			int jogs = DreadTracks.sortJogs(scratch, r, true, 0);
			jogs = DreadTracks.sortJogs(scratch, r, false, jogs);
			DreadTracks.makeNets(scratch, jogs);
			DreadTracks.orderNets(scratch, pitch, netLimit);
			int tracks = DreadTracks.assignTracks(scratch, pitch);
			double after = math.max(0.0, (scratch.rankRoomAfter[r] + 4.0) - (rankGap / 2.0));
			double before = math.max(0.0, (scratch.rankRoomBefore[r + 1] + 4.0) - (rankGap / 2.0));
			labelZone = math.max(labelZone, ((((reach - rankGap) - ((math.max(tracks - 1, 0).toDouble()) * pitch)) - after) - before) - tailZone);
			scratch.trackBase[r] = (((levelStart[r] + levelDepth[r]) + (rankGap / 2.0)) + after) + tailZone;
			levelStart[r + 1] = ((((((levelStart[r] + levelDepth[r]) + rankGap) + ((math.max(tracks - 1, 0).toDouble()) * pitch)) + labelZone) + after) + before) + tailZone;
		}
		DreadTracks.endRoom(input, scratch);
	}

	static double pairReach(DreadInput input, DreadScratch scratch, int reply) {
		int from = scratch.segmentFrom[reply];
		int to = scratch.segmentTo[reply];
		int first = scratch.itemOutStart[from];
		if (((((scratch.itemKind[from] != 0) || (scratch.itemKind[to] != 0)) || ((scratch.itemOutStart[from + 1] - first) != 2)) || ((scratch.itemInStart[to + 1] - scratch.itemInStart[to]) != 2)) || ((DreadCross.centre(scratch, from) - DreadCross.centre(scratch, to)).abs() >= 0.01)) {
			return 0.0;
		}
		int request = (scratch.itemOut[first] == reply) ? scratch.itemOut[first + 1] : scratch.itemOut[first];
		if (((scratch.segmentTo[request] != to) || scratch.edgeTurned[scratch.segmentEdge[request]]) || (scratch.segmentLabelDepth[request] <= 0.0)) {
			return 0.0;
		}
		bool horizontal = (input.direction == 2) || (input.direction == 3);
		Float64List breadth = horizontal ? input.nodeHeight : input.nodeWidth;
		if (math.min(breadth[scratch.itemNode[from]], breadth[scratch.itemNode[to]]) < 28.0) {
			return 0.0;
		}
		double marker = math.max(math.max(scratch.segmentFromMarker[request], scratch.segmentToMarker[request]), math.max(scratch.segmentFromMarker[reply], scratch.segmentToMarker[reply]));
		double run = marker + 4.0;
		if (run > 22.0) {
			return 0.0;
		}
		double inset = (((scratch.levelDepth[scratch.itemRank[from]] - DreadTracks.depth(input, scratch.itemNode[from])) + scratch.levelDepth[scratch.itemRank[to]]) - DreadTracks.depth(input, scratch.itemNode[to])) / 2.0;
		double label = math.max(scratch.segmentLabelDepth[request], scratch.segmentLabelDepth[reply]);
		return (label + (2.0 * math.max(32.0, run + 14.0))) - inset;
	}

	static void loopDepths(DreadInput input, DreadScratch scratch) {
		bool horizontal = (input.direction == 2) || (input.direction == 3);
		for (int e = 0; e < input.edgeCount; e++) {
			scratch.check.tick();
			int v = input.edgeSource[e];
			if (((v < 0) || (v != input.edgeTarget[e])) || (scratch.edgeFrameLoop[e] >= 0)) {
				continue;
			}
			int r = scratch.nodeRank[v];
			for (int slot = 0; slot < 3; slot++) {
				int label = (e * 3) + slot;
				if (input.labelShown[label]) {
					scratch.levelDepth[r] = math.max(scratch.levelDepth[r], horizontal ? input.labelWidth[label] : input.labelHeight[label]);
				}
			}
		}
	}

	static void endRoom(DreadInput input, DreadScratch scratch) {
		int ranks = scratch.rankCount;
		scratch.rankFlats = DreadScratch.ints(scratch.rankFlats, ranks);
		scratch.rankFlats.fillRange(0, ranks, 0);
		scratch.endRoom = 0.0;
		for (int e = 0; e < input.edgeCount; e++) {
			scratch.check.tick();
			if (DreadTracks.isFlat(input, scratch, e)) {
				int r = scratch.nodeRank[input.edgeSource[e]];
				scratch.rankFlats[r]++;
				if (r == (ranks - 1)) {
					scratch.endRoom = input.rankGap / 2.0;
				}
			}
		}
	}

	static bool isFlat(DreadInput input, DreadScratch scratch, int e) {
		int from = input.edgeSource[e];
		int to = input.edgeTarget[e];
		return (((from >= 0) && (to >= 0)) && (from != to)) && (scratch.nodeClass[from] == scratch.nodeClass[to]);
	}

	static void rooms(DreadInput input, DreadScratch scratch) {
		int bands = scratch.bandCount;
		int ranks = scratch.rankCount;
		scratch.bandRoomBefore = DreadScratch.doubles(scratch.bandRoomBefore, bands);
		scratch.bandRoomAfter = DreadScratch.doubles(scratch.bandRoomAfter, bands);
		scratch.rankRoomBefore = DreadScratch.doubles(scratch.rankRoomBefore, ranks);
		scratch.rankRoomAfter = DreadScratch.doubles(scratch.rankRoomAfter, ranks);
		Float64List before = scratch.bandRoomBefore;
		Float64List after = scratch.bandRoomAfter;
		for (int b = 0; b < bands; b++) {
			scratch.check.tick();
			before[b] = math.max(16.0, DreadTracks.titleBefore(input, scratch, b));
			after[b] = math.max(16.0, DreadTracks.titleAfter(input, scratch, b));
		}
		for (int b = bands - 1; b >= 0; b--) {
			scratch.check.tick();
			int parent = scratch.bandParent[b];
			if (parent >= 0) {
				before[parent] = math.max(before[parent], before[b] + DreadTracks.titleBefore(input, scratch, parent));
				after[parent] = math.max(after[parent], after[b] + DreadTracks.titleAfter(input, scratch, parent));
			}
		}
		scratch.rankRoomBefore.fillRange(0, ranks, 0.0);
		scratch.rankRoomAfter.fillRange(0, ranks, 0.0);
		for (int b = 0; b < bands; b++) {
			scratch.check.tick();
			int first = scratch.bandFirst[b];
			int last = scratch.bandLast[b];
			scratch.rankRoomBefore[first] = math.max(scratch.rankRoomBefore[first], before[b]);
			scratch.rankRoomAfter[last] = math.max(scratch.rankRoomAfter[last], after[b]);
		}
	}

	static double titleBefore(DreadInput input, DreadScratch scratch, int b) {
		int g = scratch.bandGroup[b];
		return input.groupPadding[g] + ((input.direction == 0) ? input.groupTitleHeight[g] : 0.0);
	}

	static double titleAfter(DreadInput input, DreadScratch scratch, int b) {
		int g = scratch.bandGroup[b];
		return input.groupPadding[g] + ((input.direction == 1) ? input.groupTitleHeight[g] : 0.0);
	}

	static double groupDepth(DreadInput input, DreadScratch scratch, int g) {
		bool horizontal = (input.direction == 2) || (input.direction == 3);
		return horizontal ? scratch.emptyWidth[g] : scratch.emptyHeight[g];
	}

	static double depth(DreadInput input, int v) {
		bool horizontal = (input.direction == 2) || (input.direction == 3);
		return horizontal ? input.nodeWidth[v] : input.nodeHeight[v];
	}

	static double fromY(DreadScratch scratch, int s) {
		return DreadCross.centre(scratch, scratch.segmentFrom[s]) + scratch.segmentFromPort[s];
	}

	static double toY(DreadScratch scratch, int s) {
		return DreadCross.centre(scratch, scratch.segmentTo[s]) + scratch.segmentToPort[s];
	}

	static int sortJogs(DreadScratch scratch, int r, bool up, int at) {
		Int32List sortBlocks = scratch.sortBlocks;
		Float64List sortKeys = scratch.sortKeys;
		int count = 0;
		for (int x = scratch.rankSegmentStart[r]; x < scratch.rankSegmentStart[r + 1]; x++) {
			scratch.check.tick();
			int s = scratch.rankSegments[x];
			double from = DreadTracks.fromY(scratch, s);
			double to = DreadTracks.toY(scratch, s);
			if (up ? (to < (from - 1E-06)) : (to > (from + 1E-06))) {
				sortBlocks[count] = s;
				sortKeys[count] = up ? from : (-from);
				count++;
			}
		}
		DreadSort.sort(sortBlocks, sortKeys, count, false);
		scratch.jogs.setRange(at, at + count, sortBlocks, 0);
		return at + count;
	}

	static void makeNets(DreadScratch scratch, int count) {
		int nets = 0;
		Int32List itemNet = scratch.itemNet;
		for (int x = 0; x < count; x++) {
			scratch.check.tick();
			int s = scratch.jogs[x];
			int from = scratch.segmentFrom[s];
			bool shared = (scratch.itemKind[from] == 1) && ((scratch.itemOutStart[from + 1] - scratch.itemOutStart[from]) > 1);
			double a = DreadTracks.fromY(scratch, s);
			double b = DreadTracks.toY(scratch, s);
			double low = math.min(a, b);
			double high = math.max(a, b);
			scratch.nextJog[s] = -1;
			int net = shared ? itemNet[from] : (-1);
			if (net < 0) {
				net = nets++;
				scratch.netLow[net] = low;
				scratch.netHigh[net] = high;
				scratch.netFirst[net] = s;
				scratch.netLast[net] = s;
				scratch.netOrder[net] = net;
				if (shared) {
					itemNet[from] = net;
				}
				continue;
			}
			scratch.nextJog[scratch.netLast[net]] = s;
			scratch.netLast[net] = s;
			scratch.netLow[net] = math.min(scratch.netLow[net], low);
			scratch.netHigh[net] = math.max(scratch.netHigh[net], high);
		}
		for (int x = 0; x < count; x++) {
			scratch.check.tick();
			itemNet[scratch.segmentFrom[scratch.jogs[x]]] = -1;
		}
		scratch.netCount = nets;
	}

	static void orderNets(DreadScratch scratch, double pitch, int limit) {
		int nets = scratch.netCount;
		Int32List order = scratch.netOrder;
		int movesLeft = nets;
		for (int i = 0; ((i < nets) && (movesLeft > 0)) && (scratch.netChecks < limit); i++) {
			for (int j = i + 1; ((j < nets) && (movesLeft > 0)) && (scratch.netChecks < limit); j++) {
				scratch.check.tick();
				bool leavesFirst = false;
				for (int x = scratch.netFirst[order[j]]; x >= 0; x = scratch.nextJog[x]) {
					for (int y = scratch.netFirst[order[i]]; y >= 0; y = scratch.nextJog[y]) {
						scratch.netChecks++;
						leavesFirst |= ((DreadTracks.fromY(scratch, x) - DreadTracks.toY(scratch, y)).abs() < (pitch / 2.0)) && ((DreadTracks.fromY(scratch, y) - DreadTracks.toY(scratch, x)).abs() >= (pitch / 2.0));
					}
				}
				if (leavesFirst) {
					DreadBlocks.move(order, 0, j, i);
					movesLeft--;
					j = i;
				}
			}
		}
	}

	static int assignTracks(DreadScratch scratch, double pitch) {
		int nets = scratch.netCount;
		Int32List order = scratch.netOrder;
		Int32List netTrack = scratch.netTrack;
		int tracks = 0;
		for (int i = 0; i < nets; i++) {
			int net = order[i];
			int track = 0;
			for (int j = 0; j < i; j++) {
				scratch.check.tick();
				int other = order[j];
				if ((math.min(scratch.netHigh[net], scratch.netHigh[other]) - math.max(scratch.netLow[net], scratch.netLow[other])) > ((-pitch) / 2.0)) {
					track = math.max(track, netTrack[j] + 1);
				}
			}
			netTrack[i] = track;
			for (int x = scratch.netFirst[net]; x >= 0; x = scratch.nextJog[x]) {
				scratch.segmentTrack[x] = track;
			}
			tracks = math.max(tracks, track + 1);
		}
		return tracks;
	}
}
