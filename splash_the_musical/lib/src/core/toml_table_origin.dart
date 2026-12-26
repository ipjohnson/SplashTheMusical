// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class TomlTableOrigin {
	static const int Root = 0;
	static const int Implicit = 1;
	static const int Header = 2;
	static const int Dotted = 3;
	static const int Inline = 4;
}
