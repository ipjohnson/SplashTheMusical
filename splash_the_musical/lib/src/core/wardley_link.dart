// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class WardleyLink {
	late String from;
	late String to;
	int? fromPort = null;
	int? arrow = null;
	String? arrowLabel = null;
	int? arrowFlow = null;
	int? toPort = null;
	String? label = null;

	WardleyLink(String from, String to) {
		this.from = from;
		this.to = to;
	}
}
