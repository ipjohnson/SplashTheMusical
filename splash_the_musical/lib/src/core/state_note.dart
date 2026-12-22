// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class StateNote extends StateStatement {
	int position = 0;
	late final String id;
	late final String text;

	StateNote(int position, String id, String text) {
		if (id == null) {
			throw ArgumentError("ArgumentNullException: id");
		}
		if (text == null) {
			throw ArgumentError("ArgumentNullException: text");
		}
		this.position = position;
		this.id = id;
		this.text = text;
	}
}
