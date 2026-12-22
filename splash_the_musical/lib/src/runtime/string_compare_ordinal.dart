// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'dart:math' as math;

abstract final class StringCompareOrdinal {

	static int compareOrdinalStringString(String? strA, String? strB) {
		if (strA == null) {
			return (strB == null) ? 0 : (-1);
		}
		if (strB == null) {
			return 1;
		}
		int first = StringCompareOrdinal.at(strA!, 0) - StringCompareOrdinal.at(strB!, 0);
		if (first != 0) {
			return first;
		}
		int second = StringCompareOrdinal.at(strA!, 1) - StringCompareOrdinal.at(strB!, 1);
		if (second != 0) {
			return second;
		}
		int length = math.min(strA!.length, strB!.length);
		for (int i = 2; i < length; i += 2) {
			int a = StringCompareOrdinal.at(strA!, i) - StringCompareOrdinal.at(strB!, i);
			if (a != 0) {
				return a;
			}
			int b = StringCompareOrdinal.at(strA!, i + 1) - StringCompareOrdinal.at(strB!, i + 1);
			if (b != 0) {
				return b;
			}
		}
		return strA!.length - strB!.length;
	}

	static int compareOrdinalStringIntStringIntInt(String? strA, int indexA, String? strB, int indexB, int length) {
		if ((strA == null) || (strB == null)) {
			return (strA == null) ? ((strB == null) ? 0 : (-1)) : 1;
		}
		if (length < 0) {
			throw ArgumentError("ArgumentOutOfRangeException: length");
		}
		if ((indexA < 0) || (indexB < 0)) {
			throw ArgumentError("ArgumentOutOfRangeException");
		}
		int lengthA = math.min(length, strA!.length - indexA);
		int lengthB = math.min(length, strB!.length - indexB);
		if ((lengthA < 0) || (lengthB < 0)) {
			throw ArgumentError("ArgumentOutOfRangeException");
		}
		int shorter = math.min(lengthA, lengthB);
		for (int i = 0; i < shorter; i++) {
			int difference = strA!.codeUnitAt(indexA + i) - strB!.codeUnitAt(indexB + i);
			if (difference != 0) {
				return difference;
			}
		}
		return lengthA - lengthB;
	}

	static int at(String text, int index) {
		return (index < text.length) ? text.codeUnitAt(index) : 0;
	}
}
