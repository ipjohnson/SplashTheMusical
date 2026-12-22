// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class BoardCard {
	double x = 0.0;
	double y = 0.0;
	double height = 0.0;

	BoardCard(double X, double Y, double Height) {
		this.x = X;
		this.y = Y;
		this.height = Height;
	}

	BoardCard._copy(BoardCard other) {
		this.x = other.x;
		this.y = other.y;
		this.height = other.height;
	}

	BoardCard copy() {
		return BoardCard._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is BoardCard && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.height == other.height || (this.height.isNaN && other.height.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.x, this.y, this.height);
}
