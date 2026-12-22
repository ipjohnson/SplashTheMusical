// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class JsCollation {
	static final Int32List AsciiPrimary = JsCollation.buildPrimary();

	static int compare(String? a, String? b) {
		a = a ?? "undefined";
		b = b ?? "undefined";
		int shared = math.min(a!.length, b!.length);
		for (int i = 0; i < shared; i++) {
			int difference = JsCollation.primary(a!.codeUnitAt(i)) - JsCollation.primary(b!.codeUnitAt(i));
			if (difference != 0) {
				return difference.sign;
			}
		}
		if (a!.length != b!.length) {
			return (a!.length < b!.length) ? (-1) : 1;
		}
		for (int i = 0; i < a!.length; i++) {
			int difference = JsCollation.tertiary(a!.codeUnitAt(i)) - JsCollation.tertiary(b!.codeUnitAt(i));
			if (difference != 0) {
				return difference.sign;
			}
		}
		return 0;
	}

	static int primary(int c) {
		return (c < 128) ? JsCollation.AsciiPrimary[c] : (1000 + c);
	}

	static int tertiary(int c) {
		return ((c >= 65) && (c <= 90)) ? 1 : 0;
	}

	static Int32List buildPrimary() {
		Int32List primary = Int32List(128);
		for (int c = 0; c < 128; c++) {
			primary[c] = (c < 32) ? (c - 128) : " _-,;:!?.'\"()[]{}@*/\\&#%`^+<=>|~\$0123456789abcdefghijklmnopqrstuvwxyz".indexOf(String.fromCharCode(InvariantCase.toLowerInvariantChar(c & 0xFFFF)));
		}
		primary[127] = -1;
		return primary;
	}
}
