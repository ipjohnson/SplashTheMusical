// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class VennTokenKind {
	static const int Error = 0;
	static const int Eof = 1;
	static const int Newline = 2;
	static const int Title = 3;
	static const int Venn = 4;
	static const int Set = 5;
	static const int Union = 6;
	static const int Text = 7;
	static const int IndentText = 8;
	static const int Style = 9;
	static const int BracketLabel = 10;
	static const int Numeric = 11;
	static const int HexColor = 12;
	static const int RgbaColor = 13;
	static const int RgbColor = 14;
	static const int Identifier = 15;
	static const int String = 16;
	static const int Comma = 17;
	static const int Colon = 18;
}
