// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class DreadLayered {

	static DreadResult run(DreadInput input, DreadScratch scratch, DreadOptions options, DreadCheck? check) {
		input.validate();
		options.validate();
		scratch.begin(check);
		DreadCheck now = scratch.check;
		now.now();
		DreadResult result = scratch.start(input);
		if (input.groupCount > options.mostItems) {
			throw DreadTooLargeException("groups", input.groupCount, options.mostItems);
		}
		DreadInput work = DreadEnds.work(input, scratch);
		if (work != input) {
			result = scratch.start(work);
		}
		DreadBands.run(work, scratch);
		now.now();
		if (work.nodeCount == 0) {
			DreadRoutes.empties(work, scratch, result);
			return result;
		}
		DreadCycles.run(work, scratch);
		now.now();
		DreadRanks.run(work, scratch);
		now.now();
		DreadItems.run(work, scratch, options);
		now.now();
		DreadOrder.run(work, scratch, options);
		if ((options.clearFrames && (scratch.bandCount > 0)) && (DreadCost.passes(scratch) > 0)) {
			now.now();
			scratch.clearFrames = true;
			DreadItems.run(work, scratch, options);
			now.now();
			DreadOrder.run(work, scratch, options);
		}
		if (work.sameRankCount > 0) {
			now.now();
			DreadSameRank.run(work, scratch);
		}
		now.now();
		DreadPorts.run(work, scratch);
		now.now();
		DreadCross.run(work, scratch);
		now.now();
		DreadTracks.run(work, scratch, options);
		now.now();
		DreadRoutes.run(work, scratch, result);
		if (options.slides) {
			now.now();
			DreadSlides.run(work, scratch, result, options);
		}
		if (work == input) {
			return result;
		}
		now.now();
		return DreadEnds.finish(input, work, scratch, result);
	}
}
