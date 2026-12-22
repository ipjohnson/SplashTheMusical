// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SequenceActorData extends SequenceStatement {
	int kind = 0;
	late final String actor;
	late final String text;

	SequenceActorData(int kind, String actor, String text) {
		if (actor == null) {
			throw ArgumentError("ArgumentNullException: actor");
		}
		if ((actor ?? "").isEmpty) {
			throw ArgumentError("ArgumentException: actor");
		}
		if (text == null) {
			throw ArgumentError("ArgumentNullException: text");
		}
		this.kind = kind;
		this.actor = actor;
		this.text = text;
	}
}
