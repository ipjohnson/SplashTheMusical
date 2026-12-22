// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class DreadLayout {

	static DreadResult runDreadInputDreadScratchDreadOptionsDreadCheck(DreadInput input, DreadScratch scratch, DreadOptions options, DreadCheck? check) {
		return DreadLayout.runDreadInputDreadScratchDreadOptionsDreadCheckDreadHolds(input, scratch, options, check, null);
	}

	static DreadResult runDreadInputDreadScratchDreadOptionsDreadCheckDreadHolds(DreadInput input, DreadScratch scratch, DreadOptions options, DreadCheck? check, DreadHolds? holds) {
		input.validate();
		options.validate();
		if (holds != null) {
			holds!.validate(input);
		}
		scratch.begin(check);
		scratch.holds = holds;
		scratch.check.now();
		if ((holds == null) && (scratch.forest.classify(input) == 0)) {
			scratch.check.now();
			DreadResult result = scratch.start(input);
			scratch.tree.layout(input, scratch.forest, result, scratch.check);
			return result;
		}
		return DreadLayered.run(input, scratch, options, check);
	}
}
