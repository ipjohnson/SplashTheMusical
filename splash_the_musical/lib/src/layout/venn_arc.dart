// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class VennArc {
	late VennCircleState circle;
	double width = 0.0;
	double p1X = 0.0;
	double p1Y = 0.0;
	double p2X = 0.0;
	double p2Y = 0.0;
	bool large = false;
	bool sweep = false;

	VennArc.ofVennCircleStateDoubleDoubleDoubleDoubleDoubleBoolBool(VennCircleState Circle, double Width, double P1X, double P1Y, double P2X, double P2Y, bool Large, bool Sweep) {
		this.circle = Circle;
		this.width = Width;
		this.p1X = P1X;
		this.p1Y = P1Y;
		this.p2X = P2X;
		this.p2Y = P2Y;
		this.large = Large;
		this.sweep = Sweep;
	}

	VennArc();

	VennArc._copy(VennArc other) {
		this.circle = other.circle;
		this.width = other.width;
		this.p1X = other.p1X;
		this.p1Y = other.p1Y;
		this.p2X = other.p2X;
		this.p2Y = other.p2Y;
		this.large = other.large;
		this.sweep = other.sweep;
	}

	VennArc copy() {
		return VennArc._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is VennArc && this.circle == other.circle && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.p1X == other.p1X || (this.p1X.isNaN && other.p1X.isNaN)) && (this.p1Y == other.p1Y || (this.p1Y.isNaN && other.p1Y.isNaN)) && (this.p2X == other.p2X || (this.p2X.isNaN && other.p2X.isNaN)) && (this.p2Y == other.p2Y || (this.p2Y.isNaN && other.p2Y.isNaN)) && this.large == other.large && this.sweep == other.sweep;
	}

	@override
	int get hashCode => Object.hash(this.circle, this.width, this.p1X, this.p1Y, this.p2X, this.p2Y, this.large, this.sweep);
}
