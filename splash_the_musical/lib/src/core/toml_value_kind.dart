// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class TomlValueKind {
	static const int String = 0;
	static const int Integer = 1;
	static const int Float = 2;
	static const int Boolean = 3;
	static const int OffsetDateTime = 4;
	static const int LocalDateTime = 5;
	static const int LocalDate = 6;
	static const int LocalTime = 7;
	static const int Array = 8;
	static const int Table = 9;
}
