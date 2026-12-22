// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../viewer.dart';

abstract final class SourceKind {
	static const int FrontMatterKey = 0;
	static const int FrontMatterValue = 1;
	static const int Directive = 2;
	static const int Comment = 3;
	static const int DiagramType = 4;
	static const int Keyword = 5;
	static const int Id = 6;
	static const int ClassName = 7;
	static const int Property = 8;
	static const int Text = 9;
	static const int String = 10;
	static const int Number = 11;
	static const int Operator = 12;
	static const int Punctuation = 13;
}
