// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class LevelRowFlags {
	static const int None = 0;
	static const int Required = 1;
	static const int ReadOnly = 2;
	static const int WriteOnly = 4;
	static const int Nullable = 8;
	static const int Deprecated = 16;
}
