// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class DreadPorts {
	static const double LabelGap = 6.0;

	static void run(DreadInput input, DreadScratch scratch) {
		int n = input.nodeCount;
		int items = scratch.itemCount;
		int segments = scratch.segmentCount;
		bool horizontal = (input.direction == 2) || (input.direction == 3);
		double pitch = input.pitch;
		scratch.segmentFromPort = DreadScratch.doubles(scratch.segmentFromPort, segments);
		scratch.segmentToPort = DreadScratch.doubles(scratch.segmentToPort, segments);
		scratch.portOut = DreadScratch.ints(scratch.portOut, segments);
		scratch.portIn = DreadScratch.ints(scratch.portIn, segments);
		DreadHolds? holds = scratch.holds;
		Float64List fromPort = scratch.segmentFromPort;
		Float64List toPort = scratch.segmentToPort;
		Int32List portOut = scratch.portOut;
		Int32List portIn = scratch.portIn;
		fromPort.fillRange(0, segments, 0.0);
		toPort.fillRange(0, segments, 0.0);
		portOut.setRange(0, segments, scratch.itemOut, 0);
		portIn.setRange(0, segments, scratch.itemIn, 0);
		for (int v = 0; v < n; v++) {
			scratch.itemBreadth[scratch.nodeItem[v]] = horizontal ? input.nodeHeight[v] : input.nodeWidth[v];
		}
		DreadPorts.loopRooms(input, scratch, horizontal);
		DreadBlocks.flatten(scratch);
		Int32List outStart = scratch.itemOutStart;
		Int32List inStart = scratch.itemInStart;
		int most = 0;
		for (int i = 0; i < items; i++) {
			scratch.check.tick();
			most = math.max(most, math.max(outStart[i + 1] - outStart[i], inStart[i + 1] - inStart[i]));
		}
		scratch.sortBlocks = DreadScratch.ints(scratch.sortBlocks, most);
		scratch.sortKeys = DreadScratch.doubles(scratch.sortKeys, most);
		scratch.portOffset = DreadScratch.doubles(scratch.portOffset, most);
		Int32List sortBlocks = scratch.sortBlocks;
		Float64List sortKeys = scratch.sortKeys;
		Float64List offsets = scratch.portOffset;
		Int32List place = scratch.itemPlace;
		for (int i = 0; i < items; i++) {
			scratch.check.tick();
			if (scratch.itemKind[i] != 0) {
				continue;
			}
			int k = outStart[i + 1] - outStart[i];
			for (int x = 0; x < k; x++) {
				sortBlocks[x] = portOut[outStart[i] + x];
				sortKeys[x] = place[scratch.segmentTo[sortBlocks[x]]].toDouble();
			}
			DreadSort.sort(sortBlocks, sortKeys, k, false);
			portOut.setRange(outStart[i], outStart[i] + k, sortBlocks, 0);
			int entering = inStart[i + 1] - inStart[i];
			for (int x = 0; x < entering; x++) {
				sortBlocks[x] = portIn[inStart[i] + x];
				sortKeys[x] = place[scratch.segmentFrom[sortBlocks[x]]].toDouble();
			}
			DreadSort.sort(sortBlocks, sortKeys, entering, false);
			portIn.setRange(inStart[i], inStart[i] + entering, sortBlocks, 0);
			double breadth = scratch.itemBreadth[i];
			bool given = ((holds != null) && (holds!.nodePortsGiven != null)) && holds!.nodePortsGiven![scratch.itemNode[i]];
			bool fixedSize = scratch.nodeFixed[scratch.itemNode[i]] || given;
			bool tight = ((holds != null) && (holds!.nodePin != null)) && (holds!.nodePin![scratch.itemNode[i]] != 0);
			double step = tight ? pitch : (fixedSize ? (breadth / (math.max(k, 1).toDouble())) : ((k > 1) ? math.max(pitch, math.min((breadth - 16.0) / ((k - 1).toDouble()), 20.0)) : 0.0));
			bool tails = false;
			for (int x = 0; x < k; x++) {
				fromPort[portOut[outStart[i] + x]] = ((x.toDouble()) - (((k - 1).toDouble()) / 2.0)) * step;
				tails = tails || (scratch.segmentNearFromBreadth[portOut[outStart[i] + x]] > 0.0);
			}
			double spread = ((k - 1).toDouble()) * step;
			if (tails && (!fixedSize)) {
				double across = 0.0;
				offsets[0] = 0.0;
				for (int x = 1; x < k; x++) {
					double a = DreadPorts.tailRoom(scratch, portOut[(outStart[i] + x) - 1]);
					double b = DreadPorts.tailRoom(scratch, portOut[outStart[i] + x]);
					across += math.max(step, ((a + b) > 0.0) ? (((a + b) / 2.0) + 6.0) : 0.0);
					offsets[x] = across;
				}
				for (int x = 0; x < k; x++) {
					fromPort[portOut[outStart[i] + x]] = offsets[x] - (across / 2.0);
				}
				spread = across;
			}
			double at = 0.0;
			if (entering > 0) {
				offsets[0] = 0.0;
			}
			for (int x = 1; x < entering; x++) {
				double a = DreadPorts.room(scratch, portIn[(inStart[i] + x) - 1]);
				double b = DreadPorts.room(scratch, portIn[inStart[i] + x]);
				at += fixedSize ? (breadth / (entering.toDouble())) : math.max(pitch, ((a + b) > 0.0) ? (((a + b) / 2.0) + 6.0) : 0.0);
				offsets[x] = at;
			}
			double room = scratch.nodeLoopRoom[scratch.itemNode[i]];
			for (int x = 0; x < entering; x++) {
				toPort[portIn[inStart[i] + x]] = (offsets[x] - (at / 2.0)) - (room / 2.0);
			}
			if (room > 0.0) {
				for (int x = 0; x < k; x++) {
					fromPort[portOut[outStart[i] + x]] -= room / 2.0;
				}
			}
			if (given) {
				DreadPorts.given(holds!, scratch, outStart[i], k, portOut, fromPort, true);
				DreadPorts.given(holds!, scratch, inStart[i], entering, portIn, toPort, false);
			}
			double held = tight ? math.max(breadth, math.max(spread, at)) : (fixedSize ? breadth : math.max(breadth, math.max(spread, at) + 16.0));
			scratch.itemBreadth[i] = held + room;
		}
	}

	static void given(DreadHolds holds, DreadScratch scratch, int start, int count, Int32List ports, Float64List place, bool leaving) {
		for (int x = 0; x < count; x++) {
			scratch.check.tick();
			int s = ports[start + x];
			int e = scratch.segmentEdge[s];
			Float64List? given = (leaving != scratch.edgeTurned[e]) ? holds.edgeSourcePort : holds.edgeTargetPort;
			if ((given != null) && (!given![e].isNaN)) {
				place[s] = given![e];
			}
		}
		for (int x = 1; x < count; x++) {
			int s = ports[start + x];
			int y = x - 1;
			while ((y >= 0) && (place[ports[start + y]] > place[s])) {
				scratch.check.tick();
				ports[(start + y) + 1] = ports[start + y];
				y--;
			}
			ports[(start + y) + 1] = s;
		}
	}

	static double room(DreadScratch scratch, int s) {
		double head = scratch.segmentNearToBreadth[s];
		return scratch.segmentLabelBreadth[s] + ((head > 0.0) ? (2.0 * (6.0 + head)) : 0.0);
	}

	static double tailRoom(DreadScratch scratch, int s) {
		double tail = scratch.segmentNearFromBreadth[s];
		return (tail > 0.0) ? (2.0 * (6.0 + tail)) : 0.0;
	}

	static void loopRooms(DreadInput input, DreadScratch scratch, bool horizontal) {
		int n = input.nodeCount;
		scratch.nodeLoopRoom = DreadScratch.doubles(scratch.nodeLoopRoom, n);
		Float64List room = scratch.nodeLoopRoom;
		room.fillRange(0, n, 0.0);
		for (int e = 0; e < input.edgeCount; e++) {
			scratch.check.tick();
			int v = input.edgeSource[e];
			if (((v < 0) || (v != input.edgeTarget[e])) || (scratch.edgeFrameLoop[e] >= 0)) {
				continue;
			}
			room[v] += input.pitch;
			for (int slot = 0; slot < 3; slot++) {
				int label = (e * 3) + slot;
				if (input.labelShown[label]) {
					room[v] += 6.0 + (horizontal ? input.labelHeight[label] : input.labelWidth[label]);
				}
			}
		}
	}
}
