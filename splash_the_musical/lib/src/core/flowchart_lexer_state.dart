// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class FlowchartLexerState {
	static const int Initial = 0;
	static const int String = 1;
	static const int MdString = 2;
	static const int AccTitle = 3;
	static const int AccDescr = 4;
	static const int AccDescrMultiline = 5;
	static const int Dir = 6;
	static const int Text = 7;
	static const int EllipseText = 8;
	static const int TrapText = 9;
	static const int EdgeText = 10;
	static const int ThickEdgeText = 11;
	static const int DottedEdgeText = 12;
	static const int Click = 13;
	static const int CallbackName = 14;
	static const int CallbackArgs = 15;
	static const int ShapeData = 16;
	static const int ShapeDataString = 17;
}
