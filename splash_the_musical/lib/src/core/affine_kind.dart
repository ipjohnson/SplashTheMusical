// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class AffineKind {
	static const int None = 0;
	static const int Matrix = 1;
	static const int Translate = 2;
	static const int Scale = 3;
	static const int Rotate = 4;
	static const int SkewX = 5;
	static const int SkewY = 6;
}
