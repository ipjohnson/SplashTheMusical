// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class LookChecks {

	static String color(String? value, String parameter) {
		if (value == null) {
			throw ArgumentError("ArgumentNullException");
		}
		SchemeColor.parse(value!, parameter);
		if (!SvgValues.isAllowedPaint(chars(value!), 0, value!.length)) {
			throw ArgumentError("ArgumentException");
		}
		return value!;
	}

	static double opacity(double value, String parameter) {
		return ((value >= 0.0) && (value <= 1.0)) ? value : (throw ArgumentError("ArgumentOutOfRangeException"));
	}

	static double length(double value, String parameter) {
		return (value.isFinite && (value >= 0.0)) ? value : (throw ArgumentError("ArgumentOutOfRangeException"));
	}

	static double offset(double value, String parameter) {
		return value.isFinite ? value : (throw ArgumentError("ArgumentOutOfRangeException"));
	}
}
