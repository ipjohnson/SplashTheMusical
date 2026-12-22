// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class StateTokenKind {
	static const int End = 0;
	static const int Error = 1;
	static const int MultiWordState = 2;
	static const int Nl = 3;
	static const int Sd = 4;
	static const int Click = 5;
	static const int Href = 6;
	static const int String = 7;
	static const int Default = 8;
	static const int Direction = 9;
	static const int Scale = 10;
	static const int Width = 11;
	static const int AccTitle = 12;
	static const int AccTitleValue = 13;
	static const int AccDescr = 14;
	static const int AccDescrValue = 15;
	static const int AccDescrMultilineValue = 16;
	static const int ClassDef = 17;
	static const int DefaultClassDefId = 18;
	static const int ClassDefId = 19;
	static const int ClassDefStyleOpts = 20;
	static const int Class = 21;
	static const int ClassEntityIds = 22;
	static const int StyleClass = 23;
	static const int Style = 24;
	static const int StyleIds = 25;
	static const int StyleDefStyleOpts = 26;
	static const int Fork = 27;
	static const int Join = 28;
	static const int Choice = 29;
	static const int StateDescr = 30;
	static const int As = 31;
	static const int Id = 32;
	static const int CompositState = 33;
	static const int StructStart = 34;
	static const int StructStop = 35;
	static const int Note = 36;
	static const int LeftOf = 37;
	static const int RightOf = 38;
	static const int NoteText = 39;
	static const int HideEmpty = 40;
	static const int EdgeState = 41;
	static const int Descr = 42;
	static const int Arrow = 43;
	static const int Concurrent = 44;
	static const int StyleSeparator = 45;
	static const int Invalid = 46;
}
