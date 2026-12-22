// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class SankeyTokenKind {
	static const int End = 0;
	static const int Error = 1;
	static const int Sankey = 2;
	static const int Eof = 3;
	static const int Newline = 4;
	static const int Comma = 5;
	static const int DQuote = 6;
	static const int EscapedText = 7;
	static const int NonEscapedText = 8;
}
