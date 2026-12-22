// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class C4TokenKind {
	static const int End = 0;
	static const int Error = 1;
	static const int Eof = 2;
	static const int EofInStruct = 3;
	static const int Newline = 4;
	static const int Direction = 5;
	static const int Title = 6;
	static const int AccDescription = 7;
	static const int AccTitle = 8;
	static const int AccTitleValue = 9;
	static const int AccDescr = 10;
	static const int AccDescrValue = 11;
	static const int AccDescrMultilineValue = 12;
	static const int Header = 13;
	static const int Element = 14;
	static const int Boundary = 15;
	static const int Relation = 16;
	static const int Update = 17;
	static const int AttributeEmpty = 18;
	static const int Str = 19;
	static const int StrKey = 20;
	static const int StrValue = 21;
	static const int LBrace = 22;
	static const int RBrace = 23;
}
