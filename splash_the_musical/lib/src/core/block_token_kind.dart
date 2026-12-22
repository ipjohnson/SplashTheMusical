// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class BlockTokenKind {
	static const int End = 0;
	static const int Error = 1;
	static const int Unread = 2;
	static const int Eof = 3;
	static const int BlockDiagramKey = 4;
	static const int IdBlock = 5;
	static const int Columns = 6;
	static const int ColumnsAuto = 7;
	static const int SpaceBlock = 8;
	static const int EndKeyword = 9;
	static const int NodeId = 10;
	static const int NodeDstart = 11;
	static const int NodeDend = 12;
	static const int BlockArrowStart = 13;
	static const int BlockArrowEnd = 14;
	static const int Dir = 15;
	static const int Str = 16;
	static const int Link = 17;
	static const int StartLink = 18;
	static const int LinkLabel = 19;
	static const int Size = 20;
	static const int ClassDef = 21;
	static const int ClassDefId = 22;
	static const int ClassDefStyleOpts = 23;
	static const int Class = 24;
	static const int ClassEntityIds = 25;
	static const int StyleClass = 26;
	static const int Style = 27;
	static const int StyleEntityIds = 28;
	static const int StyleDefinitionData = 29;
}
