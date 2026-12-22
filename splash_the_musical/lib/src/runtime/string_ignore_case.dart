// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'invariant_case.dart';

abstract final class StringIgnoreCase {

	static bool equalsIgnoreCase(String? a, String? b) {
		if ((a == null) || (b == null)) {
			return (a == null) && (b == null);
		}
		return (a!.length == b!.length) && StringIgnoreCase.same(a!, 0, b!);
	}

	static bool startsWithIgnoreCase(String text, String value) {
		return (value.length <= text.length) && StringIgnoreCase.same(text, 0, value);
	}

	static bool endsWithIgnoreCase(String text, String value) {
		return (value.length <= text.length) && StringIgnoreCase.same(text, text.length - value.length, value);
	}

	static int indexOfIgnoreCaseStringString(String text, String value) {
		return StringIgnoreCase.indexOfIgnoreCaseStringStringInt(text, value, 0);
	}

	static int indexOfIgnoreCaseStringStringInt(String text, String value, int startIndex) {
		for (int i = startIndex; (i + value.length) <= text.length; i++) {
			if (StringIgnoreCase.same(text, i, value)) {
				return i;
			}
		}
		return -1;
	}

	static bool containsIgnoreCase(String text, String value) {
		return StringIgnoreCase.indexOfIgnoreCaseStringStringInt(text, value, 0) >= 0;
	}

	static bool same(String text, int at, String value) {
		for (int i = 0; i < value.length; i++) {
			int x = text.codeUnitAt(at + i);
			int y = value.codeUnitAt(i);
			if ((((i + 1) < value.length) && StringIgnoreCase.isPair(x, text.codeUnitAt((at + i) + 1))) && StringIgnoreCase.isPair(y, value.codeUnitAt(i + 1))) {
				int t22117_b = at + i;
				if (InvariantCase.toUpperInvariantString(text.substring(t22117_b, t22117_b + 2)) != InvariantCase.toUpperInvariantString(value.substring(i, i + 2))) {
					return false;
				}
				i++;
			} else if ((x != y) && (StringIgnoreCase.fold(x) != StringIgnoreCase.fold(y))) {
				return false;
			}
		}
		return true;
	}

	static bool isPair(int high, int low) {
		return (((high >= 55296) && (high <= 56319)) && (low >= 56320)) && (low <= 57343);
	}

	static int fold(int c) {
		return (c == 383) ? c : InvariantCase.toUpperInvariantChar(c);
	}
}
