// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class RequirementTokenKind {
	static const int End = 0;
	static const int Error = 1;
	static const int Eof = 2;
	static const int Newline = 3;
	static const int Title = 4;
	static const int AccTitle = 5;
	static const int AccTitleValue = 6;
	static const int AccDescr = 7;
	static const int AccDescrValue = 8;
	static const int AccDescrMultilineValue = 9;
	static const int Direction = 10;
	static const int Rd = 11;
	static const int StructStart = 12;
	static const int StructStop = 13;
	static const int StyleSeparator = 14;
	static const int ColonSep = 15;
	static const int Id = 16;
	static const int Text = 17;
	static const int Risk = 18;
	static const int VerifyMethod = 19;
	static const int RequirementType = 20;
	static const int RiskLevel = 21;
	static const int VerifyType = 22;
	static const int Element = 23;
	static const int Relationship = 24;
	static const int Type = 25;
	static const int DocRef = 26;
	static const int Style = 27;
	static const int ClassDef = 28;
	static const int Class = 29;
	static const int EndArrowL = 30;
	static const int EndArrowR = 31;
	static const int Line = 32;
	static const int QString = 33;
	static const int UnqString = 34;
	static const int Alpha = 35;
	static const int Comma = 36;
	static const int Colon = 37;
	static const int Semicolon = 38;
	static const int Percent = 39;
	static const int Minus = 40;
	static const int Brkt = 41;
}
