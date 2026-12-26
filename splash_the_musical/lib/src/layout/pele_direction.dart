// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class PeleDirection {
	static const int None = -1;
	static const int Down = 0;
	static const int Up = 1;
	static const int Right = 2;
	static const int Left = 3;
	static const int SideTop = 0;
	static const int SideRight = 1;
	static const int SideBottom = 2;
	static const int SideLeft = 3;

	static bool vertical(int direction) {
		return (direction == 0) || (direction == 1);
	}

	static int startSide(int direction) {
		return (direction == 0) ? 0 : ((direction == 1) ? 2 : ((direction == 2) ? 3 : 1));
	}

	static int opposite(int side) {
		return (side + 2) & 3;
	}
}
