// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'dart:typed_data';

import 'string_compare_ordinal.dart';

abstract final class ArrayBinarySearch {

	static int binarySearchIntArrayInt(Int32List array, int value) {
		return ArrayBinarySearch.binarySearchIntArrayIntIntInt(array, 0, array.length, value);
	}

	static int binarySearchIntArrayIntIntInt(Int32List array, int index, int length, int value) {
		ArrayBinarySearch.checkRange(array.length, index, length);
		int low = index;
		int high = (index + length) - 1;
		while (low <= high) {
			int middle = low + ((high - low) >> 1);
			int element = array[middle];
			if (element == value) {
				return middle;
			}
			if (element < value) {
				low = middle + 1;
			} else {
				high = middle - 1;
			}
		}
		return ~low;
	}

	static int binarySearchUIntUIntArrayUInt(Uint32List array, int value) {
		return ArrayBinarySearch.binarySearchUIntUIntArrayIntIntUInt(array, 0, array.length, value);
	}

	static int binarySearchUIntUIntArrayIntIntUInt(Uint32List array, int index, int length, int value) {
		ArrayBinarySearch.checkRange(array.length, index, length);
		int low = index;
		int high = (index + length) - 1;
		while (low <= high) {
			int middle = low + ((high - low) >> 1);
			int element = array[middle];
			if (element == value) {
				return middle;
			}
			if (element < value) {
				low = middle + 1;
			} else {
				high = middle - 1;
			}
		}
		return ~low;
	}

	static int binarySearchCharArrayChar(Uint16List array, int value) {
		return ArrayBinarySearch.binarySearchCharArrayIntIntChar(array, 0, array.length, value);
	}

	static int binarySearchCharArrayIntIntChar(Uint16List array, int index, int length, int value) {
		ArrayBinarySearch.checkRange(array.length, index, length);
		int low = index;
		int high = (index + length) - 1;
		while (low <= high) {
			int middle = low + ((high - low) >> 1);
			int element = array[middle];
			if (element == value) {
				return middle;
			}
			if (element < value) {
				low = middle + 1;
			} else {
				high = middle - 1;
			}
		}
		return ~low;
	}

	static int searchSpanIntSpanInt(Int32List span_a, int span_o, int span_n, int value) {
		int low = 0;
		int high = span_n - 1;
		while (low <= high) {
			int middle = low + ((high - low) >> 1);
			int element = span_a[span_o + middle];
			if (element == value) {
				return middle;
			}
			if (element < value) {
				low = middle + 1;
			} else {
				high = middle - 1;
			}
		}
		return ~low;
	}

	static int searchSpanCharSpanChar(Uint16List span_a, int span_o, int span_n, int value) {
		int low = 0;
		int high = span_n - 1;
		while (low <= high) {
			int middle = low + ((high - low) >> 1);
			int element = span_a[span_o + middle];
			if (element == value) {
				return middle;
			}
			if (element < value) {
				low = middle + 1;
			} else {
				high = middle - 1;
			}
		}
		return ~low;
	}

	static int binarySearchStringArrayString(List<String?> array, String? value) {
		return ArrayBinarySearch.binarySearchStringArrayIntIntString(array, 0, array.length, value);
	}

	static int binarySearchStringArrayIntIntString(List<String?> array, int index, int length, String? value) {
		ArrayBinarySearch.checkRange(array.length, index, length);
		int low = index;
		int high = (index + length) - 1;
		while (low <= high) {
			int middle = low + ((high - low) >> 1);
			int order = StringCompareOrdinal.compareOrdinalStringString(array[middle], value);
			if (order == 0) {
				return middle;
			}
			if (order < 0) {
				low = middle + 1;
			} else {
				high = middle - 1;
			}
		}
		return ~low;
	}

	static void checkRange(int count, int index, int length) {
		if (index < 0) {
			throw ArgumentError("ArgumentOutOfRangeException: index");
		}
		if (length < 0) {
			throw ArgumentError("ArgumentOutOfRangeException: length");
		}
		if ((count - index) < length) {
			throw ArgumentError("The index and the length give no range of the array.");
		}
	}
}
