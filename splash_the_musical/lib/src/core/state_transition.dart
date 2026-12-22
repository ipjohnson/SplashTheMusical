// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class StateTransition extends StateStatement {
	late final StateRef from;
	late final StateRef to;
	String? label = null;

	StateTransition(StateRef from, StateRef to) {
		if (from == null) {
			throw ArgumentError("ArgumentNullException: from");
		}
		if (to == null) {
			throw ArgumentError("ArgumentNullException: to");
		}
		this.from = from;
		this.to = to;
	}
}
