// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class StateClick extends StateStatement {
	late final StateRef state;
	late final String url;
	String? tooltip = null;

	StateClick(StateRef state, String url) {
		if (state == null) {
			throw ArgumentError("ArgumentNullException: state");
		}
		if (url == null) {
			throw ArgumentError("ArgumentNullException: url");
		}
		this.state = state;
		this.url = url;
	}
}
