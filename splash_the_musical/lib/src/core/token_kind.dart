// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class TokenKind {
	static const int End = 0;
	static const int LineBreak = 1;
	static const int Identifier = 2;
	static const int String = 3;
	static const int MarkdownString = 4;
	static const int Comment = 5;
	static const int Operator = 6;
	static const int Punctuation = 7;
	static const int UnterminatedString = 8;
	static const int UnterminatedMarkdownString = 9;
}
