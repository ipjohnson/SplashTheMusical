// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class MindmapTokenKind {
	static const int End = 0;
	static const int Error = 1;
	static const int Eof = 2;
	static const int Mindmap = 3;
	static const int SpaceLine = 4;
	static const int Newline = 5;
	static const int SpaceList = 6;
	static const int Icon = 7;
	static const int Class = 8;
	static const int NodeStart = 9;
	static const int NodeDescription = 10;
	static const int NodeEnd = 11;
	static const int NodeId = 12;
}
