// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class OpenTypeKerningPairSets extends OpenTypeKerningPairAdjustment {
	late OpenTypeKerningGlyphRanges coverage;
	late Int32List starts;
	late Int32List counts;
	late Int32List seconds;
	late Int32List values;

	OpenTypeKerningPairSets(OpenTypeKerningGlyphRanges coverage, Int32List starts, Int32List counts, Int32List seconds, Int32List values) {
		this.coverage = coverage;
		this.starts = starts;
		this.counts = counts;
		this.seconds = seconds;
		this.values = values;
	}

	@override
	bool tryAdjust(int left, int right, Int32List value) {
		value[0] = 0;
		int index = this.coverage.find(left);
		if ((index < 0) || (index >= this.starts.length)) {
			return false;
		}
		int found = ArrayBinarySearch.binarySearchIntArrayIntIntInt(this.seconds, this.starts[index], this.counts[index], right & 0xFFFF);
		if ((found < 0) || (right > 65535)) {
			return false;
		}
		value[0] = this.values[found];
		return true;
	}
}
