// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class RailroadTokenKind {
	static const int Header = 0;
	static const int Equals = 1;
	static const int DefinedAs = 2;
	static const int Semicolon = 3;
	static const int Comma = 4;
	static const int OpenParen = 5;
	static const int CloseParen = 6;
	static const int OpenBracket = 7;
	static const int CloseBracket = 8;
	static const int OpenBrace = 9;
	static const int CloseBrace = 10;
	static const int Bar = 11;
	static const int Question = 12;
	static const int Star = 13;
	static const int Plus = 14;
	static const int Minus = 15;
	static const int Slash = 16;
	static const int Arrow = 17;
	static const int Ampersand = 18;
	static const int Bang = 19;
	static const int Dot = 20;
	static const int Sequence = 21;
	static const int Choice = 22;
	static const int Optional = 23;
	static const int OneOrMore = 24;
	static const int ZeroOrMore = 25;
	static const int Terminal = 26;
	static const int Nonterminal = 27;
	static const int Special = 28;
	static const int Title = 29;
	static const int AccTitle = 30;
	static const int AccDescr = 31;
	static const int Id = 32;
	static const int String = 33;
	static const int SpecialSequence = 34;
	static const int NumVal = 35;
	static const int Repeat = 36;
	static const int ExactRepeat = 37;
	static const int End = 38;
}
