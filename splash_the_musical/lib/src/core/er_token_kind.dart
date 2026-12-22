// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class ErTokenKind {
	static const int End = 0;
	static const int Error = 1;
	static const int Eof = 2;
	static const int Newline = 3;
	static const int EntityName = 4;
	static const int Word = 5;
	static const int ErDiagram = 6;
	static const int BlockStart = 7;
	static const int BlockStop = 8;
	static const int Brkt = 9;
	static const int Comma = 10;
	static const int StyleSeparator = 11;
	static const int Colon = 12;
	static const int Sqs = 13;
	static const int Sqe = 14;
	static const int Style = 15;
	static const int ClassDef = 16;
	static const int Class = 17;
	static const int Subgraph = 18;
	static const int EndKeyword = 19;
	static const int Cardinality = 20;
	static const int Identification = 21;
	static const int DecimalNum = 22;
	static const int EntityOne = 23;
	static const int Num = 24;
	static const int UnicodeText = 25;
	static const int AttributeKey = 26;
	static const int AttributeWord = 27;
	static const int Comment = 28;
	static const int StyleText = 29;
	static const int Semi = 30;
	static const int Char = 31;
	static const int AccTitle = 32;
	static const int AccTitleValue = 33;
	static const int AccDescr = 34;
	static const int AccDescrValue = 35;
	static const int AccDescrMultilineValue = 36;
	static const int Direction = 37;
}
