// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class InfoLayout extends DiagramLayout {
	late final String text;

	InfoLayout(String text) : super(400.0, null) {
		this.text = text;
	}

	double get x {
		return 100.0;
	}

	double get y {
		return 40.0;
	}

	double get fontSize {
		return 32.0;
	}
}
