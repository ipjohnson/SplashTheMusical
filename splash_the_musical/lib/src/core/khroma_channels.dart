// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class KhromaChannels {
	double h = 0.0;
	double s = 0.0;
	double l = 0.0;
	double r = 0.0;
	double g = 0.0;
	double b = 0.0;
	double a = 0.0;

	KhromaChannels.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(double H, double S, double L, double R, double G, double B, double A) {
		this.h = H;
		this.s = S;
		this.l = L;
		this.r = R;
		this.g = G;
		this.b = B;
		this.a = A;
	}

	KhromaChannels();

	KhromaChannels._copy(KhromaChannels other) {
		this.h = other.h;
		this.s = other.s;
		this.l = other.l;
		this.r = other.r;
		this.g = other.g;
		this.b = other.b;
		this.a = other.a;
	}

	KhromaChannels copy() {
		return KhromaChannels._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is KhromaChannels && (this.h == other.h || (this.h.isNaN && other.h.isNaN)) && (this.s == other.s || (this.s.isNaN && other.s.isNaN)) && (this.l == other.l || (this.l.isNaN && other.l.isNaN)) && (this.r == other.r || (this.r.isNaN && other.r.isNaN)) && (this.g == other.g || (this.g.isNaN && other.g.isNaN)) && (this.b == other.b || (this.b.isNaN && other.b.isNaN)) && (this.a == other.a || (this.a.isNaN && other.a.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.h, this.s, this.l, this.r, this.g, this.b, this.a);
}
