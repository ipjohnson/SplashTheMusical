// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class OpenTypeKerningGlyphPairs extends OpenTypeKerningPairAdjustment {
	late Uint32List keys;
	late Int32List values;

	OpenTypeKerningGlyphPairs(Uint32List keys, Int32List values) {
		this.keys = keys;
		this.values = values;
	}

	@override
	bool tryAdjust(int left, int right, Int32List value) {
		int index = ArrayBinarySearch.binarySearchUIntUIntArrayUInt(this.keys, (((left.toUnsigned(32)) << 16).toUnsigned(32)) | (right.toUnsigned(32)));
		value[0] = (index >= 0) ? this.values[index] : 0;
		return index >= 0;
	}
}
