// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'dart:typed_data';

abstract final class ArrayIndexOf {

	static int indexOfIntArrayInt(Int32List array, int value) {
		return ArrayIndexOf.indexOfIntArrayIntIntInt(array, value, 0, array.length);
	}

	static int indexOfIntArrayIntInt(Int32List array, int value, int startIndex) {
		if ((startIndex < 0) || (startIndex > array.length)) {
			throw ArgumentError("ArgumentOutOfRangeException: startIndex");
		}
		return ArrayIndexOf.indexOfIntArrayIntIntInt(array, value, startIndex, array.length - startIndex);
	}

	static int indexOfIntArrayIntIntInt(Int32List array, int value, int startIndex, int count) {
		if ((startIndex < 0) || (startIndex > array.length)) {
			throw ArgumentError("ArgumentOutOfRangeException: startIndex");
		}
		if ((count < 0) || (count > (array.length - startIndex))) {
			throw ArgumentError("ArgumentOutOfRangeException: count");
		}
		for (int i = startIndex; i < (startIndex + count); i++) {
			int a = array[i];
			if (a == value) {
				return i;
			}
		}
		return -1;
	}

	static int indexOfDoubleArrayDouble(Float64List array, double value) {
		return ArrayIndexOf.indexOfDoubleArrayDoubleIntInt(array, value, 0, array.length);
	}

	static int indexOfDoubleArrayDoubleInt(Float64List array, double value, int startIndex) {
		if ((startIndex < 0) || (startIndex > array.length)) {
			throw ArgumentError("ArgumentOutOfRangeException: startIndex");
		}
		return ArrayIndexOf.indexOfDoubleArrayDoubleIntInt(array, value, startIndex, array.length - startIndex);
	}

	static int indexOfDoubleArrayDoubleIntInt(Float64List array, double value, int startIndex, int count) {
		if ((startIndex < 0) || (startIndex > array.length)) {
			throw ArgumentError("ArgumentOutOfRangeException: startIndex");
		}
		if ((count < 0) || (count > (array.length - startIndex))) {
			throw ArgumentError("ArgumentOutOfRangeException: count");
		}
		for (int i = startIndex; i < (startIndex + count); i++) {
			double a = array[i];
			if ((a == value) || (a.isNaN && value.isNaN)) {
				return i;
			}
		}
		return -1;
	}

	static int indexOfCharArrayChar(Uint16List array, int value) {
		return ArrayIndexOf.indexOfCharArrayCharIntInt(array, value, 0, array.length);
	}

	static int indexOfCharArrayCharInt(Uint16List array, int value, int startIndex) {
		if ((startIndex < 0) || (startIndex > array.length)) {
			throw ArgumentError("ArgumentOutOfRangeException: startIndex");
		}
		return ArrayIndexOf.indexOfCharArrayCharIntInt(array, value, startIndex, array.length - startIndex);
	}

	static int indexOfCharArrayCharIntInt(Uint16List array, int value, int startIndex, int count) {
		if ((startIndex < 0) || (startIndex > array.length)) {
			throw ArgumentError("ArgumentOutOfRangeException: startIndex");
		}
		if ((count < 0) || (count > (array.length - startIndex))) {
			throw ArgumentError("ArgumentOutOfRangeException: count");
		}
		for (int i = startIndex; i < (startIndex + count); i++) {
			int a = array[i];
			if (a == value) {
				return i;
			}
		}
		return -1;
	}

	static int indexOfStringArrayString(List<String?> array, String? value) {
		return ArrayIndexOf.indexOfStringArrayStringIntInt(array, value, 0, array.length);
	}

	static int indexOfStringArrayStringInt(List<String?> array, String? value, int startIndex) {
		if ((startIndex < 0) || (startIndex > array.length)) {
			throw ArgumentError("ArgumentOutOfRangeException: startIndex");
		}
		return ArrayIndexOf.indexOfStringArrayStringIntInt(array, value, startIndex, array.length - startIndex);
	}

	static int indexOfStringArrayStringIntInt(List<String?> array, String? value, int startIndex, int count) {
		if ((startIndex < 0) || (startIndex > array.length)) {
			throw ArgumentError("ArgumentOutOfRangeException: startIndex");
		}
		if ((count < 0) || (count > (array.length - startIndex))) {
			throw ArgumentError("ArgumentOutOfRangeException: count");
		}
		for (int i = startIndex; i < (startIndex + count); i++) {
			String? a = array[i];
			if (a == value) {
				return i;
			}
		}
		return -1;
	}

	static int findIndexTArrayPredicate<T>(List<T?> array, bool Function(T?) match) {
		return ArrayIndexOf.findIndexTArrayIntIntPredicate<T>(array, 0, array.length, match);
	}

	static int findIndexTArrayIntPredicate<T>(List<T?> array, int startIndex, bool Function(T?) match) {
		if ((startIndex < 0) || (startIndex > array.length)) {
			throw ArgumentError("ArgumentOutOfRangeException: startIndex");
		}
		return ArrayIndexOf.findIndexTArrayIntIntPredicate<T>(array, startIndex, array.length - startIndex, match);
	}

	static int findIndexTArrayIntIntPredicate<T>(List<T?> array, int startIndex, int count, bool Function(T?) match) {
		if ((startIndex < 0) || (startIndex > array.length)) {
			throw ArgumentError("ArgumentOutOfRangeException: startIndex");
		}
		if ((count < 0) || (count > (array.length - startIndex))) {
			throw ArgumentError("ArgumentOutOfRangeException: count");
		}
		for (int i = startIndex; i < (startIndex + count); i++) {
			if (match(array[i])) {
				return i;
			}
		}
		return -1;
	}

	static int indexOfBoolArrayBool(List<bool> array, bool value) {
		return ArrayIndexOf.indexOfBoolArrayBoolIntInt(array, value, 0, array.length);
	}

	static int indexOfBoolArrayBoolInt(List<bool> array, bool value, int startIndex) {
		if ((startIndex < 0) || (startIndex > array.length)) {
			throw ArgumentError("ArgumentOutOfRangeException: startIndex");
		}
		return ArrayIndexOf.indexOfBoolArrayBoolIntInt(array, value, startIndex, array.length - startIndex);
	}

	static int indexOfBoolArrayBoolIntInt(List<bool> array, bool value, int startIndex, int count) {
		if ((startIndex < 0) || (startIndex > array.length)) {
			throw ArgumentError("ArgumentOutOfRangeException: startIndex");
		}
		if ((count < 0) || (count > (array.length - startIndex))) {
			throw ArgumentError("ArgumentOutOfRangeException: count");
		}
		for (int i = startIndex; i < (startIndex + count); i++) {
			bool a = array[i];
			if (a == value) {
				return i;
			}
		}
		return -1;
	}

	static int lastIndexOfIntArrayInt(Int32List array, int value) {
		return ArrayIndexOf.lastIndexOfIntArrayIntIntInt(array, value, array.length - 1, array.length);
	}

	static int lastIndexOfIntArrayIntInt(Int32List array, int value, int startIndex) {
		return ArrayIndexOf.lastIndexOfIntArrayIntIntInt(array, value, startIndex, (array.length == 0) ? 0 : (startIndex + 1));
	}

	static int lastIndexOfIntArrayIntIntInt(Int32List array, int value, int startIndex, int count) {
		if (!ArrayIndexOf.checkLast(array.length, startIndex, count)) {
			return -1;
		}
		for (int i = startIndex; i > (startIndex - count); i--) {
			int a = array[i];
			if (a == value) {
				return i;
			}
		}
		return -1;
	}

	static int lastIndexOfDoubleArrayDouble(Float64List array, double value) {
		return ArrayIndexOf.lastIndexOfDoubleArrayDoubleIntInt(array, value, array.length - 1, array.length);
	}

	static int lastIndexOfDoubleArrayDoubleInt(Float64List array, double value, int startIndex) {
		return ArrayIndexOf.lastIndexOfDoubleArrayDoubleIntInt(array, value, startIndex, (array.length == 0) ? 0 : (startIndex + 1));
	}

	static int lastIndexOfDoubleArrayDoubleIntInt(Float64List array, double value, int startIndex, int count) {
		if (!ArrayIndexOf.checkLast(array.length, startIndex, count)) {
			return -1;
		}
		for (int i = startIndex; i > (startIndex - count); i--) {
			double a = array[i];
			if ((a == value) || (a.isNaN && value.isNaN)) {
				return i;
			}
		}
		return -1;
	}

	static int lastIndexOfCharArrayChar(Uint16List array, int value) {
		return ArrayIndexOf.lastIndexOfCharArrayCharIntInt(array, value, array.length - 1, array.length);
	}

	static int lastIndexOfCharArrayCharInt(Uint16List array, int value, int startIndex) {
		return ArrayIndexOf.lastIndexOfCharArrayCharIntInt(array, value, startIndex, (array.length == 0) ? 0 : (startIndex + 1));
	}

	static int lastIndexOfCharArrayCharIntInt(Uint16List array, int value, int startIndex, int count) {
		if (!ArrayIndexOf.checkLast(array.length, startIndex, count)) {
			return -1;
		}
		for (int i = startIndex; i > (startIndex - count); i--) {
			int a = array[i];
			if (a == value) {
				return i;
			}
		}
		return -1;
	}

	static int lastIndexOfStringArrayString(List<String?> array, String? value) {
		return ArrayIndexOf.lastIndexOfStringArrayStringIntInt(array, value, array.length - 1, array.length);
	}

	static int lastIndexOfStringArrayStringInt(List<String?> array, String? value, int startIndex) {
		return ArrayIndexOf.lastIndexOfStringArrayStringIntInt(array, value, startIndex, (array.length == 0) ? 0 : (startIndex + 1));
	}

	static int lastIndexOfStringArrayStringIntInt(List<String?> array, String? value, int startIndex, int count) {
		if (!ArrayIndexOf.checkLast(array.length, startIndex, count)) {
			return -1;
		}
		for (int i = startIndex; i > (startIndex - count); i--) {
			String? a = array[i];
			if (a == value) {
				return i;
			}
		}
		return -1;
	}

	static int lastIndexOfBoolArrayBool(List<bool> array, bool value) {
		return ArrayIndexOf.lastIndexOfBoolArrayBoolIntInt(array, value, array.length - 1, array.length);
	}

	static int lastIndexOfBoolArrayBoolInt(List<bool> array, bool value, int startIndex) {
		return ArrayIndexOf.lastIndexOfBoolArrayBoolIntInt(array, value, startIndex, (array.length == 0) ? 0 : (startIndex + 1));
	}

	static int lastIndexOfBoolArrayBoolIntInt(List<bool> array, bool value, int startIndex, int count) {
		if (!ArrayIndexOf.checkLast(array.length, startIndex, count)) {
			return -1;
		}
		for (int i = startIndex; i > (startIndex - count); i--) {
			bool a = array[i];
			if (a == value) {
				return i;
			}
		}
		return -1;
	}

	static bool checkLast(int length, int startIndex, int count) {
		if (length == 0) {
			if ((startIndex != (-1)) && (startIndex != 0)) {
				throw ArgumentError("ArgumentOutOfRangeException: startIndex");
			}
			if (count != 0) {
				throw ArgumentError("ArgumentOutOfRangeException: count");
			}
			return false;
		}
		if ((startIndex < 0) || (startIndex >= length)) {
			throw ArgumentError("ArgumentOutOfRangeException: startIndex");
		}
		if ((count < 0) || (((startIndex - count) + 1) < 0)) {
			throw ArgumentError("ArgumentOutOfRangeException: count");
		}
		return true;
	}
}
