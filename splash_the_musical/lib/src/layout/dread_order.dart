// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class DreadOrder {

	static void held(DreadInput input, DreadScratch scratch) {
		DreadHolds? holds = scratch.holds;
		if (((holds == null) || (holds!.nodePlace == null)) || (holds!.placeWeight <= 0.0)) {
			scratch.heldWeight = 0.0;
			return;
		}
		scratch.heldWeight = holds!.placeWeight;
		scratch.itemHeld = DreadScratch.doubles(scratch.itemHeld, scratch.itemCount);
		scratch.itemHeld.fillRange(0, scratch.itemCount, double.nan);
		for (int v = 0; v < input.nodeCount; v++) {
			scratch.check.tick();
			scratch.itemHeld[scratch.nodeItem[v]] = holds!.nodePlace![v];
		}
	}

	static void run(DreadInput input, DreadScratch scratch, DreadOptions options) {
		options.validate();
		scratch.sideWorkLimit = options.sideWorkLimit;
		DreadOrder.held(input, scratch);
		DreadBlocks.run(scratch);
		scratch.steps = 0;
		scratch.trades = 0;
		scratch.compared = 0;
		scratch.checked_ = 0;
		scratch.swaps = 0;
		scratch.sweeps = 0;
		double best = DreadCost.full(scratch);
		int ranks = scratch.rankCount;
		scratch.rankMiddle = DreadScratch.doubles(scratch.rankMiddle, ranks);
		int longest = 0;
		for (int r = 0; r < ranks; r++) {
			int width = scratch.rankStart[r + 1] - scratch.rankStart[r];
			scratch.rankMiddle[r] = ((width - 1).toDouble()) / 2.0;
			longest = math.max(longest, width);
		}
		scratch.placeCost = DreadScratch.doubles(scratch.placeCost, longest + 1);
		scratch.upper = DreadScratch.ints(scratch.upper, longest);
		scratch.lower = DreadScratch.ints(scratch.lower, longest);
		int stepLimit = options.steps(scratch.itemCount);
		if (scratch.itemCount > options.crowdedItems) {
			if ((options.crowdedStepLimit != (-1)) && (options.crowdedStepLimit < stepLimit)) {
				stepLimit = options.crowdedStepLimit;
			}
			best = DreadSweeps.run(scratch, best);
		}
		best = DreadOrder.search(scratch, best, stepLimit, options.reach);
		DreadCost.full(scratch);
		scratch.orderCost = best;
		if (options.swapRule) {
			DreadSwapRule.run(input, scratch, options);
		}
	}

	static double search(DreadScratch scratch, double best, int stepLimit, int reach) {
		Int32List blocks = scratch.blocks;
		Float64List costs = scratch.placeCost;
		for (int round = 0; round < 40; round++) {
			bool improved = false;
			for (int l = 0; l < scratch.listCount; l++) {
				int r = scratch.listRank[l];
				int start = scratch.listStart[l];
				int n1 = scratch.listStart[l + 1] - start;
				for (int i = 0; (i < n1) && (scratch.steps < stepLimit); i++) {
					scratch.check.tick();
					int block = blocks[start + i];
					double running = best;
					int low = math.max(0, i - reach);
					int high = math.min(n1 - 1, i + math.min(reach, n1));
					for (int k = i; k > low; k--) {
						running += DreadOrder.swapStep(scratch, r, start, k - 1);
						costs[k - 1] = running;
					}
					DreadBlocks.move(blocks, start, low, i);
					DreadBlocks.flattenRank(scratch, r);
					running = best;
					for (int k = i; k < high; k++) {
						running += DreadOrder.swapStep(scratch, r, start, k);
						costs[k + 1] = running;
					}
					DreadBlocks.move(blocks, start, high, i);
					int bestAt = i;
					for (int j = low; j <= high; j++) {
						if ((j != i) && (costs[j] < (best - 1E-09))) {
							best = costs[j];
							bestAt = j;
						}
					}
					if (bestAt != i) {
						DreadBlocks.move(blocks, start, i, bestAt);
						improved = true;
					}
					DreadBlocks.flattenRank(scratch, r);
				}
			}
			if ((!improved) || (scratch.steps >= stepLimit)) {
				break;
			}
		}
		return best;
	}

	static double swapStep(DreadScratch scratch, int r, int start, int k) {
		scratch.steps++;
		scratch.check.tick();
		Int32List blocks = scratch.blocks;
		Int32List place = scratch.itemPlace;
		Int32List segmentFrom = scratch.segmentFrom;
		Int32List segmentTo = scratch.segmentTo;
		Int32List outStart = scratch.itemOutStart;
		Int32List inStart = scratch.itemInStart;
		Int32List upper = scratch.upper;
		Int32List lower = scratch.lower;
		int uppers = DreadBlocks.itemsOf(scratch, blocks[start + k], r, upper);
		int lowers = DreadBlocks.itemsOf(scratch, blocks[(start + k) + 1], r, lower);
		double delta = 0.0;
		for (int x = 0; x < uppers; x++) {
			int a = upper[x];
			for (int y = 0; y < lowers; y++) {
				int b = lower[y];
				for (int sa = outStart[a]; sa < outStart[a + 1]; sa++) {
					int ta = place[segmentTo[scratch.itemOut[sa]]];
					for (int sb = outStart[b]; sb < outStart[b + 1]; sb++) {
						int tb = place[segmentTo[scratch.itemOut[sb]]];
						delta += ((ta < tb) ? 1 : ((ta > tb) ? (-1) : 0)).toDouble();
					}
				}
				for (int sa = inStart[a]; sa < inStart[a + 1]; sa++) {
					int fa = place[segmentFrom[scratch.itemIn[sa]]];
					for (int sb = inStart[b]; sb < inStart[b + 1]; sb++) {
						int fb = place[segmentFrom[scratch.itemIn[sb]]];
						delta += ((fa < fb) ? 1 : ((fa > fb) ? (-1) : 0)).toDouble();
					}
				}
			}
		}
		bool bands = ((scratch.bandCount > 1) && (blocks[start + k] < 0)) && (blocks[(start + k) + 1] < 0);
		if (scratch.clearFrames && ((blocks[start + k] < 0) || (blocks[(start + k) + 1] < 0))) {
			delta += DreadCost.foreignSwap(scratch, upper, uppers, lower, lowers, r);
		}
		delta -= (DreadCost.closeness(scratch, upper, uppers, r) + DreadCost.closeness(scratch, lower, lowers, r)) + (bands ? DreadCost.bands(scratch) : 0.0);
		for (int x = 0; x < uppers; x++) {
			place[upper[x]] += lowers;
		}
		for (int y = 0; y < lowers; y++) {
			place[lower[y]] -= uppers;
		}
		int swapped = blocks[start + k];
		blocks[start + k] = blocks[(start + k) + 1];
		blocks[(start + k) + 1] = swapped;
		delta += (DreadCost.closeness(scratch, upper, uppers, r) + DreadCost.closeness(scratch, lower, lowers, r)) + (bands ? DreadCost.bands(scratch) : 0.0);
		return delta;
	}
}
