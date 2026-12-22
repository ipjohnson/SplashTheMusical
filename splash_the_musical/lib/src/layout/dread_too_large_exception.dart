// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class DreadTooLargeException implements Exception {
	final String message;
	late final String what;
	int count = 0;
	int bound = 0;

	DreadTooLargeException(String what, int count, int bound) : message = "The layout would make ${DreadTooLargeException.digits(count)} ${what}, over the bound of ${DreadTooLargeException.digits(bound)}." {
		this.what = what;
		this.count = count;
		this.bound = bound;
	}

	static String digits(int value) {
		String text = "";
		int rest = value;
		do {
			text = "${String.fromCharCode((48 + ((rest.remainder(10)).toSigned(32))) & 0xFFFF)}${text}";
			rest = rest ~/ 10;
		} while (rest > 0);
		return text;
	}
}
