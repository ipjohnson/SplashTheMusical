// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class VennDebugCircle {
	double x = 0.0;
	double y = 0.0;
	double radius = 0.0;
	double scale = 0.0;

	VennDebugCircle(double X, double Y, double Radius, double Scale) {
		this.x = X;
		this.y = Y;
		this.radius = Radius;
		this.scale = Scale;
	}

	VennDebugCircle._copy(VennDebugCircle other) {
		this.x = other.x;
		this.y = other.y;
		this.radius = other.radius;
		this.scale = other.scale;
	}

	VennDebugCircle copy() {
		return VennDebugCircle._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is VennDebugCircle && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.radius == other.radius || (this.radius.isNaN && other.radius.isNaN)) && (this.scale == other.scale || (this.scale.isNaN && other.scale.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.x, this.y, this.radius, this.scale);
}
