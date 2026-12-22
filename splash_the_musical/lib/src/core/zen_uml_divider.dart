// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ZenUmlDivider extends ZenUmlStatement {
	late final String text;

	ZenUmlDivider(String text) {
		if (text == null) {
			throw ArgumentError("ArgumentNullException: text");
		}
		if ((!text.startsWith("==")) || CharSpan.containsAnyCharSpanCharChar(chars(text), 0, text.length, 13, 10)) {
			throw ArgumentError("ArgumentException: A divider is one line that starts with ==.");
		}
		this.text = text;
	}
}
