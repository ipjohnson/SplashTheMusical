// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class StateFloatingNote extends StateStatement {
	late final String text;
	late final String id;

	StateFloatingNote(String text, String id) {
		if (text == null) {
			throw ArgumentError("ArgumentNullException: text");
		}
		if (id == null) {
			throw ArgumentError("ArgumentNullException: id");
		}
		this.text = text;
		this.id = id;
	}
}
