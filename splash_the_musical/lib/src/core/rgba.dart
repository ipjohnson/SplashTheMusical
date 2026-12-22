// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class Rgba {
	double r = 0.0;
	double g = 0.0;
	double b = 0.0;
	double a = 0.0;
	static final Rgba black = Rgba.ofDoubleDoubleDoubleDouble(0.0, 0.0, 0.0, 1.0);

	Rgba.ofDoubleDoubleDoubleDouble(double R, double G, double B, double A) {
		this.r = R;
		this.g = G;
		this.b = B;
		this.a = A;
	}

	Rgba();

	Rgba._copy(Rgba other) {
		this.r = other.r;
		this.g = other.g;
		this.b = other.b;
		this.a = other.a;
	}

	Rgba copy() {
		return Rgba._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is Rgba && (this.r == other.r || (this.r.isNaN && other.r.isNaN)) && (this.g == other.g || (this.g.isNaN && other.g.isNaN)) && (this.b == other.b || (this.b.isNaN && other.b.isNaN)) && (this.a == other.a || (this.a.isNaN && other.a.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.r, this.g, this.b, this.a);

	static bool tryParse(String text, List<Rgba?> color) {
		Float64List r = Float64List(1);
		Float64List g = Float64List(1);
		Float64List b = Float64List(1);
		Float64List a = Float64List(1);
		bool ok = Khroma.tryRgba(StringTrim.trimString(text), r, g, b, a);
		color[0] = Rgba.ofDoubleDoubleDoubleDouble(r[0], g[0], b[0], a[0]);
		return ok;
	}

	String hex() {
		return "#${NumberFormat.toHex(Rgba.channel(this.r), 2, false)}${NumberFormat.toHex(Rgba.channel(this.g), 2, false)}${NumberFormat.toHex(Rgba.channel(this.b), 2, false)}";
	}

	static int channel(double value) {
		return MathClamp.clampDoubleDoubleDouble(MathRound.roundIn(value, 0, 1), 0.0, 255.0).toInt();
	}
}
