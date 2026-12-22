// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationMatrix {
	double a = 0.0;
	double b = 0.0;
	double c = 0.0;
	double d = 0.0;
	double e = 0.0;
	double f = 0.0;

	AnimationMatrix(double A, double B, double C, double D, double E, double F) {
		this.a = A;
		this.b = B;
		this.c = C;
		this.d = D;
		this.e = E;
		this.f = F;
	}

	AnimationMatrix._copy(AnimationMatrix other) {
		this.a = other.a;
		this.b = other.b;
		this.c = other.c;
		this.d = other.d;
		this.e = other.e;
		this.f = other.f;
	}

	AnimationMatrix copy() {
		return AnimationMatrix._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AnimationMatrix && (this.a == other.a || (this.a.isNaN && other.a.isNaN)) && (this.b == other.b || (this.b.isNaN && other.b.isNaN)) && (this.c == other.c || (this.c.isNaN && other.c.isNaN)) && (this.d == other.d || (this.d.isNaN && other.d.isNaN)) && (this.e == other.e || (this.e.isNaN && other.e.isNaN)) && (this.f == other.f || (this.f.isNaN && other.f.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.a, this.b, this.c, this.d, this.e, this.f);
}
