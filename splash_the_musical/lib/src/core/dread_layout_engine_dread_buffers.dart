// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class DreadLayoutEngineDreadBuffers implements IEngineScratch {
	final DreadScratch scratch = DreadScratch();
	final DreadOptions options = DreadOptions();

	int get size {
		return this.scratch.size;
	}

	bool get holdsNoGraph {
		return this.scratch.holdsNoGraph;
	}

	void release() {
		this.scratch.release();
	}
}
