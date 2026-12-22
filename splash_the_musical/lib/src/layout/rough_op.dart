// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class RoughOp {
	int kind = 0;
	double x1 = 0.0;
	double y1 = 0.0;
	double x2 = 0.0;
	double y2 = 0.0;
	double x = 0.0;
	double y = 0.0;

	RoughOp.ofRoughOpKindDoubleDoubleDoubleDoubleDoubleDouble(int Kind, double X1, double Y1, double X2, double Y2, double X, double Y) {
		this.kind = Kind;
		this.x1 = X1;
		this.y1 = Y1;
		this.x2 = X2;
		this.y2 = Y2;
		this.x = X;
		this.y = Y;
	}

	RoughOp();

	RoughOp._copy(RoughOp other) {
		this.kind = other.kind;
		this.x1 = other.x1;
		this.y1 = other.y1;
		this.x2 = other.x2;
		this.y2 = other.y2;
		this.x = other.x;
		this.y = other.y;
	}

	RoughOp copy() {
		return RoughOp._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is RoughOp && this.kind == other.kind && (this.x1 == other.x1 || (this.x1.isNaN && other.x1.isNaN)) && (this.y1 == other.y1 || (this.y1.isNaN && other.y1.isNaN)) && (this.x2 == other.x2 || (this.x2.isNaN && other.x2.isNaN)) && (this.y2 == other.y2 || (this.y2.isNaN && other.y2.isNaN)) && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.kind, this.x1, this.y1, this.x2, this.y2, this.x, this.y);

	static RoughOp move(double x, double y) {
		return RoughOp.ofRoughOpKindDoubleDoubleDoubleDoubleDoubleDouble(0, 0.0, 0.0, 0.0, 0.0, x, y);
	}

	static RoughOp lineTo(double x, double y) {
		return RoughOp.ofRoughOpKindDoubleDoubleDoubleDoubleDoubleDouble(2, 0.0, 0.0, 0.0, 0.0, x, y);
	}

	static RoughOp bCurveTo(double x1, double y1, double x2, double y2, double x, double y) {
		return RoughOp.ofRoughOpKindDoubleDoubleDoubleDoubleDoubleDouble(1, x1, y1, x2, y2, x, y);
	}

	int get count {
		return (this.kind == 1) ? 6 : 2;
	}

	double getItem(int index) {
		return (this.kind == 1) ? ((index == 0) ? this.x1 : ((index == 1) ? this.y1 : ((index == 2) ? this.x2 : ((index == 3) ? this.y2 : ((index == 4) ? this.x : ((index == 5) ? this.y : (throw ArgumentError("ArgumentOutOfRangeException: index")))))))) : ((index == 0) ? this.x : ((index == 1) ? this.y : (throw ArgumentError("ArgumentOutOfRangeException: index"))));
	}
}
