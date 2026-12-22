// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'dart:typed_data';

import 'string_chars.dart';

final class SearchValues {
	final List<bool> _ascii = List<bool>.filled(128, false);
	late final Uint16List _others;

	SearchValues(Uint16List values_a, int values_o, int values_n) {
		int count = 0;
		for (int i = 0; i < values_n; i++) {
			if (values_a[values_o + i] < 128) {
				this._ascii[values_a[values_o + i]] = true;
			} else {
				count++;
			}
		}
		this._others = Uint16List(count);
		int at = 0;
		for (int i = 0; i < values_n; i++) {
			if (values_a[values_o + i] >= 128) {
				this._others[at] = values_a[values_o + i];
				at++;
			}
		}
	}

	static SearchValues ofText(String values) {
		return SearchValues(chars(values), 0, values.length);
	}

	bool contains(int value) {
		if (value < 128) {
			return this._ascii[value];
		}
		for (int i = 0; i < this._others.length; i++) {
			if (this._others[i] == value) {
				return true;
			}
		}
		return false;
	}

	static int indexOfAny(Uint16List span_a, int span_o, int span_n, SearchValues values) {
		for (int i = 0; i < span_n; i++) {
			if (values.contains(span_a[span_o + i])) {
				return i;
			}
		}
		return -1;
	}

	static int indexOfAnyExcept(Uint16List span_a, int span_o, int span_n, SearchValues values) {
		for (int i = 0; i < span_n; i++) {
			if (!values.contains(span_a[span_o + i])) {
				return i;
			}
		}
		return -1;
	}

	static int lastIndexOfAny(Uint16List span_a, int span_o, int span_n, SearchValues values) {
		for (int i = span_n - 1; i >= 0; i--) {
			if (values.contains(span_a[span_o + i])) {
				return i;
			}
		}
		return -1;
	}

	static int lastIndexOfAnyExcept(Uint16List span_a, int span_o, int span_n, SearchValues values) {
		for (int i = span_n - 1; i >= 0; i--) {
			if (!values.contains(span_a[span_o + i])) {
				return i;
			}
		}
		return -1;
	}

	static bool containsAny(Uint16List span_a, int span_o, int span_n, SearchValues values) {
		return SearchValues.indexOfAny(span_a, span_o, span_n, values) >= 0;
	}

	static bool containsAnyExcept(Uint16List span_a, int span_o, int span_n, SearchValues values) {
		return SearchValues.indexOfAnyExcept(span_a, span_o, span_n, values) >= 0;
	}
}
