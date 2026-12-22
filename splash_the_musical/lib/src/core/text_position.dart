// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class TextPosition {

	static (int, int) of(Uint16List source_a, int source_o, int source_n, int offset) {
		int line = 1;
		int lineStart = 0;
		for (int i = 0; (i < offset) && (i < source_n); i++) {
			if ((source_a[source_o + i] == 10) || ((source_a[source_o + i] == 13) && (((i + 1) >= source_n) || (source_a[source_o + (i + 1)] != 10)))) {
				line++;
				lineStart = i + 1;
			}
		}
		return (line, (offset - lineStart) + 1);
	}
}
