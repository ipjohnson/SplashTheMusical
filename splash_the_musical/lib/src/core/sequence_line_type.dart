// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class SequenceLineType {
	static const int Note = 2;
	static const int LoopStart = 10;
	static const int LoopEnd = 11;
	static const int AltStart = 12;
	static const int AltElse = 13;
	static const int AltEnd = 14;
	static const int OptStart = 15;
	static const int OptEnd = 16;
	static const int ActiveStart = 17;
	static const int ActiveEnd = 18;
	static const int ParStart = 19;
	static const int ParAnd = 20;
	static const int ParEnd = 21;
	static const int RectStart = 22;
	static const int RectEnd = 23;
	static const int Autonumber = 26;
	static const int CriticalStart = 27;
	static const int CriticalOption = 28;
	static const int CriticalEnd = 29;
	static const int BreakStart = 30;
	static const int BreakEnd = 31;
	static const int ParOverStart = 32;
	static const int CentralConnection = 59;
	static const int CentralConnectionReverse = 60;
	static const int CentralConnectionDual = 61;
}
