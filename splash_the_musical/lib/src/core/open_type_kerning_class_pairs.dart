// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class OpenTypeKerningClassPairs extends OpenTypeKerningPairAdjustment {
	late OpenTypeKerningGlyphRanges coverage;
	late OpenTypeKerningGlyphRanges class1;
	late OpenTypeKerningGlyphRanges class2;
	int class1Count = 0;
	int class2Count = 0;
	late Int32List values;

	OpenTypeKerningClassPairs(OpenTypeKerningGlyphRanges coverage, OpenTypeKerningGlyphRanges class1, OpenTypeKerningGlyphRanges class2, int class1Count, int class2Count, Int32List values) {
		this.coverage = coverage;
		this.class1 = class1;
		this.class2 = class2;
		this.class1Count = class1Count;
		this.class2Count = class2Count;
		this.values = values;
	}

	@override
	bool tryAdjust(int left, int right, Int32List value) {
		value[0] = 0;
		if (this.coverage.find(left) < 0) {
			return false;
		}
		int first = math.max(this.class1.find(left), 0);
		int second = math.max(this.class2.find(right), 0);
		if ((first >= this.class1Count) || (second >= this.class2Count)) {
			return false;
		}
		if (this.values.length > 0) {
			value[0] = this.values[(first * this.class2Count) + second];
		}
		return true;
	}
}
