// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class SequenceBlockKind {
	static const int Loop = 0;
	static const int Rect = 1;
	static const int Opt = 2;
	static const int Alt = 3;
	static const int Par = 4;
	static const int ParOver = 5;
	static const int Critical = 6;
	static const int Break = 7;
}
