// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class DreadBands {

	static void run(DreadInput input, DreadScratch scratch) {
		int n = input.nodeCount;
		int groups = input.groupCount;
		scratch.nodeBand = DreadScratch.ints(scratch.nodeBand, n);
		scratch.bandGroup = DreadScratch.ints(scratch.bandGroup, groups);
		scratch.bandParent = DreadScratch.ints(scratch.bandParent, groups);
		scratch.groupBand = DreadScratch.ints(scratch.groupBand, groups);
		scratch.groupChain = DreadScratch.ints(scratch.groupChain, groups);
		Int32List nodeBand = scratch.nodeBand;
		Int32List bandGroup = scratch.bandGroup;
		Int32List groupBand = scratch.groupBand;
		Int32List chain = scratch.groupChain;
		groupBand.fillRange(0, groups, -1);
		int bands = 0;
		for (int v = 0; v < n; v++) {
			scratch.check.tick();
			int depth = 0;
			for (int g = input.nodeGroup[v]; (g >= 0) && (groupBand[g] < 0); g = input.groupParent[g]) {
				scratch.check.tick();
				chain[depth++] = g;
			}
			for (int k = depth - 1; k >= 0; k--) {
				scratch.check.tick();
				int g = chain[k];
				int parent = input.groupParent[g];
				groupBand[g] = bands;
				bandGroup[bands] = g;
				scratch.bandParent[bands] = (parent >= 0) ? groupBand[parent] : (-1);
				bands++;
			}
			nodeBand[v] = (input.nodeGroup[v] >= 0) ? groupBand[input.nodeGroup[v]] : (-1);
		}
		scratch.bandCount = bands;
		DreadBands.emptySizes(input, scratch);
	}

	static int outermost(DreadScratch scratch, int band) {
		while ((band >= 0) && (scratch.bandParent[band] >= 0)) {
			scratch.check.tick();
			band = scratch.bandParent[band];
		}
		return band;
	}

	static void emptySizes(DreadInput input, DreadScratch scratch) {
		int groups = input.groupCount;
		scratch.emptyWidth = DreadScratch.doubles(scratch.emptyWidth, groups);
		scratch.emptyHeight = DreadScratch.doubles(scratch.emptyHeight, groups);
		scratch.emptyRow = DreadScratch.doubles(scratch.emptyRow, groups);
		scratch.emptyTallest = DreadScratch.doubles(scratch.emptyTallest, groups);
		Float64List width = scratch.emptyWidth;
		Float64List height = scratch.emptyHeight;
		Float64List row = scratch.emptyRow;
		Float64List tallest = scratch.emptyTallest;
		row.fillRange(0, groups, -1.0);
		tallest.fillRange(0, groups, 0.0);
		for (int g = groups - 1; g >= 0; g--) {
			scratch.check.tick();
			if (scratch.groupBand[g] >= 0) {
				width[g] = 0.0;
				height[g] = 0.0;
				continue;
			}
			double padding = input.groupPadding[g];
			if (row[g] < 0.0) {
				width[g] = input.groupTitleWidth[g];
				height[g] = input.groupTitleHeight[g];
			} else {
				width[g] = math.max(input.groupTitleWidth[g], row[g] + (2.0 * padding));
				height[g] = (input.groupTitleHeight[g] + tallest[g]) + (2.0 * padding);
			}
			int parent = input.groupParent[g];
			if (parent >= 0) {
				row[parent] = (row[parent] < 0.0) ? width[g] : ((row[parent] + input.nodeGap) + width[g]);
				tallest[parent] = math.max(tallest[parent], height[g]);
			}
		}
	}
}
