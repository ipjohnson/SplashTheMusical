// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class RailroadItemKind {
	static const int Terminal = 0;
	static const int Nonterminal = 1;
	static const int Special = 2;
	static const int Sequence = 3;
	static const int Choice = 4;
	static const int Optional = 5;
	static const int Repetition = 6;
}
