// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class TimelineTokenKind {
	static const int End = 0;
	static const int Eof = 1;
	static const int Skip = 2;
	static const int Newline = 3;
	static const int Timeline = 4;
	static const int TimelineLr = 5;
	static const int TimelineTd = 6;
	static const int Title = 7;
	static const int AccTitle = 8;
	static const int AccTitleValue = 9;
	static const int AccDescr = 10;
	static const int AccDescrValue = 11;
	static const int AccDescrMultilineValue = 12;
	static const int Section = 13;
	static const int Event = 14;
	static const int Period = 15;
	static const int Invalid = 16;
}
