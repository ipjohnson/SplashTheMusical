// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupColor {
	double r = 0.0;
	double g = 0.0;
	double b = 0.0;
	double a = 0.0;
	bool current = false;
	static final MockupColor transparent = MockupColor.ofDoubleDoubleDoubleDoubleBool(0.0, 0.0, 0.0, 0.0, false);
	static final MockupColor currentColor = MockupColor.ofDoubleDoubleDoubleDoubleBool(0.0, 0.0, 0.0, 1.0, true);

	MockupColor.ofDoubleDoubleDoubleDoubleBool(double R, double G, double B, double A, bool Current) {
		this.r = R;
		this.g = G;
		this.b = B;
		this.a = A;
		this.current = Current;
	}

	MockupColor();

	MockupColor._copy(MockupColor other) {
		this.r = other.r;
		this.g = other.g;
		this.b = other.b;
		this.a = other.a;
		this.current = other.current;
	}

	MockupColor copy() {
		return MockupColor._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is MockupColor && (this.r == other.r || (this.r.isNaN && other.r.isNaN)) && (this.g == other.g || (this.g.isNaN && other.g.isNaN)) && (this.b == other.b || (this.b.isNaN && other.b.isNaN)) && (this.a == other.a || (this.a.isNaN && other.a.isNaN)) && this.current == other.current;
	}

	@override
	int get hashCode => Object.hash(this.r, this.g, this.b, this.a, this.current);
}
