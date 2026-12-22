// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ZenUmlReturnMessage extends ZenUmlStatement {
	late final String from;
	String? fromEmoji = null;
	String? to = null;
	String? toEmoji = null;
	String? content = null;

	ZenUmlReturnMessage(String from) {
		if (from == null) {
			throw ArgumentError("ArgumentNullException: from");
		}
		if ((from ?? "").isEmpty) {
			throw ArgumentError("ArgumentException: from");
		}
		this.from = from;
	}
}
