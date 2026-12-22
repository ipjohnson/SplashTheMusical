// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class DreadSweeps {

	static double run(DreadScratch scratch, double best) {
		int total = scratch.listStart[scratch.listCount];
		scratch.keptBlocks = DreadScratch.ints(scratch.keptBlocks, total);
		scratch.keptBlocks.setRange(0, total, scratch.blocks, 0);
		for (int sweep = 0; sweep < 12; sweep++) {
			DreadSweeps.sweep(scratch, (sweep.remainder(2)) == 0);
			scratch.sweeps++;
			double cost = DreadCost.full(scratch);
			if (cost < (best - 1E-09)) {
				best = cost;
				scratch.keptBlocks.setRange(0, total, scratch.blocks, 0);
			}
		}
		scratch.blocks.setRange(0, total, scratch.keptBlocks, 0);
		return DreadCost.full(scratch);
	}

	static void sweep(DreadScratch scratch, bool down) {
		int ranks = scratch.rankCount;
		Int32List blocks = scratch.blocks;
		Int32List sortBlocks = scratch.sortBlocks;
		Float64List sortKeys = scratch.sortKeys;
		for (int step = 1; step < ranks; step++) {
			int r = down ? step : ((ranks - 1) - step);
			for (int l = 0; l < scratch.listCount; l++) {
				scratch.check.tick();
				int start = scratch.listStart[l];
				int count = scratch.listStart[l + 1] - start;
				if ((scratch.listRank[l] != r) || (count < 2)) {
					continue;
				}
				for (int i = 0; i < count; i++) {
					sortBlocks[i] = blocks[start + i];
					sortKeys[i] = DreadSweeps.middle(scratch, blocks[start + i], r, down, i, count) + ((i.toDouble()) * 1E-07);
				}
				DreadSort.sort(sortBlocks, sortKeys, count, false);
				blocks.setRange(start, start + count, sortBlocks, 0);
			}
			DreadBlocks.flattenRank(scratch, r);
		}
	}

	static double middle(DreadScratch scratch, int block, int r, bool fromPrevious, int index, int count) {
		Int32List upper = scratch.upper;
		int items = DreadBlocks.itemsOf(scratch, block, r, upper);
		Int32List place = scratch.itemPlace;
		double sum = 0.0;
		int seen = 0;
		for (int x = 0; x < items; x++) {
			int it = upper[x];
			if (fromPrevious) {
				for (int n = scratch.itemInStart[it]; n < scratch.itemInStart[it + 1]; n++) {
					sum += place[scratch.segmentFrom[scratch.itemIn[n]]].toDouble();
					seen++;
				}
			} else {
				for (int o = scratch.itemOutStart[it]; o < scratch.itemOutStart[it + 1]; o++) {
					sum += place[scratch.segmentTo[scratch.itemOut[o]]].toDouble();
					seen++;
				}
			}
		}
		int neighbour = fromPrevious ? (r - 1) : (r + 1);
		int other = scratch.rankStart[neighbour + 1] - scratch.rankStart[neighbour];
		return (seen > 0) ? (sum / (seen.toDouble())) : ((count > 1) ? (((index.toDouble()) / ((count - 1).toDouble())) * (math.max(other - 1, 0).toDouble())) : 0.0);
	}
}
