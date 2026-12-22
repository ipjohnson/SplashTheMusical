// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class GanttTokenKind {
	static const int End = 0;
	static const int Eof = 1;
	static const int Skip = 2;
	static const int OpenDirective = 3;
	static const int Newline = 4;
	static const int Gantt = 5;
	static const int DateFormat = 6;
	static const int InclusiveEndDates = 7;
	static const int TopAxis = 8;
	static const int AxisFormat = 9;
	static const int TickInterval = 10;
	static const int Includes = 11;
	static const int Excludes = 12;
	static const int TodayMarker = 13;
	static const int Weekday = 14;
	static const int Weekend = 15;
	static const int Date = 16;
	static const int Title = 17;
	static const int AccDescription = 18;
	static const int Section = 19;
	static const int TaskText = 20;
	static const int TaskData = 21;
	static const int Colon = 22;
	static const int Invalid = 23;
	static const int AccTitle = 24;
	static const int AccTitleValue = 25;
	static const int AccDescr = 26;
	static const int AccDescrValue = 27;
	static const int AccDescrMultilineValue = 28;
	static const int Click = 29;
	static const int CallbackName = 30;
	static const int CallbackArgs = 31;
	static const int Href = 32;
}
