// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class Affine {
	double a = 0.0;
	double b = 0.0;
	double c = 0.0;
	double d = 0.0;
	double e = 0.0;
	double f = 0.0;
	static final Affine identity = Affine.ofDoubleDoubleDoubleDoubleDoubleDouble(1.0, 0.0, 0.0, 1.0, 0.0, 0.0);

	Affine.ofDoubleDoubleDoubleDoubleDoubleDouble(double A, double B, double C, double D, double E, double F) {
		this.a = A;
		this.b = B;
		this.c = C;
		this.d = D;
		this.e = E;
		this.f = F;
	}

	Affine();

	Affine._copy(Affine other) {
		this.a = other.a;
		this.b = other.b;
		this.c = other.c;
		this.d = other.d;
		this.e = other.e;
		this.f = other.f;
	}

	Affine copy() {
		return Affine._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is Affine && (this.a == other.a || (this.a.isNaN && other.a.isNaN)) && (this.b == other.b || (this.b.isNaN && other.b.isNaN)) && (this.c == other.c || (this.c.isNaN && other.c.isNaN)) && (this.d == other.d || (this.d.isNaN && other.d.isNaN)) && (this.e == other.e || (this.e.isNaN && other.e.isNaN)) && (this.f == other.f || (this.f.isNaN && other.f.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.a, this.b, this.c, this.d, this.e, this.f);

	bool get isIdentity {
		return this == Affine.identity;
	}

	bool get isSimilarity {
		return ((this.a - this.d).abs() < 1E-09) && ((this.b + this.c).abs() < 1E-09);
	}

	double get determinant {
		return (this.a * this.d) - (this.b * this.c);
	}

	static Affine translate(double x, double y) {
		return Affine.ofDoubleDoubleDoubleDoubleDoubleDouble(1.0, 0.0, 0.0, 1.0, x, y);
	}

	static Affine scale(double x, double y) {
		return Affine.ofDoubleDoubleDoubleDoubleDoubleDouble(x, 0.0, 0.0, y, 0.0, 0.0);
	}

	Affine then(Affine first) {
		return Affine.ofDoubleDoubleDoubleDoubleDoubleDouble((this.a * first.a) + (this.c * first.b), (this.b * first.a) + (this.d * first.b), (this.a * first.c) + (this.c * first.d), (this.b * first.c) + (this.d * first.d), ((this.a * first.e) + (this.c * first.f)) + this.e, ((this.b * first.e) + (this.d * first.f)) + this.f);
	}

	(double, double) apply(double x, double y) {
		return (((this.a * x) + (this.c * y)) + this.e, ((this.b * x) + (this.d * y)) + this.f);
	}

	Affine invert() {
		double det = this.determinant;
		if ((det == 0.0) || (!det.isFinite)) {
			return Affine.identity;
		}
		return Affine.ofDoubleDoubleDoubleDoubleDoubleDouble(this.d / det, (-this.b) / det, (-this.c) / det, this.a / det, ((this.c * this.f) - (this.d * this.e)) / det, ((this.b * this.e) - (this.a * this.f)) / det);
	}

	static Affine? parse(Uint16List text_a, int text_o, int text_n) {
		Affine result = Affine.identity;
		int numbers_n = 6;
		int numbers_o = stack.allocF64(numbers_n);
		Float64List numbers_a = stack.f64;
		final numbers_ma = numbers_a;
		final numbers_mo = numbers_o;
		try {
			int at = 0;
			while (true) {
				at = Affine.skipSeparators(text_a, text_o, text_n, at);
				if (at >= text_n) {
					return result;
				}
				int nameStart = at;
				while ((at < text_n) && CharIsAscii.isAsciiLetter(text_a[text_o + at])) {
					at++;
				}
				Uint16List name_a = text_a;
				int name_o = text_o + nameStart;
				int name_n = at - nameStart;
				while ((at < text_n) && CharIsWhiteSpace.isWhiteSpace(text_a[text_o + at])) {
					at++;
				}
				if (((name_n == 0) || (at >= text_n)) || (text_a[text_o + at] != 40)) {
					return null;
				}
				int close = SpanIndexOf.indexOfCharSpanChar(text_a, text_o + at, text_n - at, 41);
				if (close < 0) {
					return null;
				}
				Uint16List arguments__a = text_a;
				int arguments__o = text_o + (at + 1);
				int arguments__n = (at + close) - (at + 1);
				at += close + 1;
				int count = 0;
				Int32List position = Int32List(1);
				position[0] = 0;
				while (true) {
					position[0] = Affine.skipSeparators(arguments__a, arguments__o, arguments__n, position[0]);
					if (position[0] >= arguments__n) {
						break;
					}
					bool t3094_b = count == numbers_n;
					if (!t3094_b) {
						int t3090_b = numbers_o + count;
						Float64List t3091_r = Float64List(1);
						t3091_r[0] = numbers_a[t3090_b];
						bool t3092_v;
						try {
							t3092_v = Affine.tryNumber(arguments__a, arguments__o, arguments__n, position, t3091_r);
						} finally {
							numbers_a[t3090_b] = t3091_r[0];
						}
						t3094_b = !t3092_v;
					}
					if (t3094_b) {
						return null;
					}
					count++;
				}
				int kind = CharSpan.isText(name_a, name_o, name_n, "matrix") ? 1 : (CharSpan.isText(name_a, name_o, name_n, "translate") ? 2 : (CharSpan.isText(name_a, name_o, name_n, "scale") ? 3 : (CharSpan.isText(name_a, name_o, name_n, "rotate") ? 4 : (CharSpan.isText(name_a, name_o, name_n, "skewX") ? 5 : (CharSpan.isText(name_a, name_o, name_n, "skewY") ? 6 : 0)))));
				Affine? next = ((kind == 1) && (count == 6)) ? (Affine.ofDoubleDoubleDoubleDoubleDoubleDouble(numbers_a[numbers_o], numbers_a[numbers_o + 1], numbers_a[numbers_o + 2], numbers_a[numbers_o + 3], numbers_a[numbers_o + 4], numbers_a[numbers_o + 5])) : (((kind == 2) && (count == 1)) ? Affine.translate(numbers_a[numbers_o], 0.0) : (((kind == 2) && (count == 2)) ? Affine.translate(numbers_a[numbers_o], numbers_a[numbers_o + 1]) : (((kind == 3) && (count == 1)) ? Affine.scale(numbers_a[numbers_o], numbers_a[numbers_o]) : (((kind == 3) && (count == 2)) ? Affine.scale(numbers_a[numbers_o], numbers_a[numbers_o + 1]) : (((kind == 4) && (count == 1)) ? Affine.rotation(numbers_a[numbers_o]) : (((kind == 4) && (count == 3)) ? Affine.translate(numbers_a[numbers_o + 1], numbers_a[numbers_o + 2]).then(Affine.rotation(numbers_a[numbers_o])).then(Affine.translate(-numbers_a[numbers_o + 1], -numbers_a[numbers_o + 2])) : (((kind == 5) && (count == 1)) ? (Affine.ofDoubleDoubleDoubleDoubleDoubleDouble(1.0, 0.0, JsMath.tan((numbers_a[numbers_o] * 3.141592653589793) / 180.0), 1.0, 0.0, 0.0)) : (((kind == 6) && (count == 1)) ? (Affine.ofDoubleDoubleDoubleDoubleDoubleDouble(1.0, JsMath.tan((numbers_a[numbers_o] * 3.141592653589793) / 180.0), 0.0, 1.0, 0.0, 0.0)) : null))))))));
				if (next == null) {
					return null;
				}
				result = result.then(next!);
			}
		} finally {
			stack.freeF64(numbers_ma, numbers_mo);
		}
	}

	static Affine rotation(double degrees) {
		double radians = (degrees * 3.141592653589793) / 180.0;
		double sin = JsMath.sin(radians);
		double cos = JsMath.cos(radians);
		return Affine.ofDoubleDoubleDoubleDoubleDoubleDouble(cos, sin, -sin, cos, 0.0, 0.0);
	}

	static int skipSeparators(Uint16List text_a, int text_o, int text_n, int at) {
		while ((at < text_n) && (CharIsWhiteSpace.isWhiteSpace(text_a[text_o + at]) || (text_a[text_o + at] == 44))) {
			at++;
		}
		return at;
	}

	static bool tryNumber(Uint16List text_a, int text_o, int text_n, Int32List at, Float64List value) {
		int start = at[0];
		int t3095_p = 0;
		if ((at[0] < text_n) && (((t3095_p = text_a[text_o + at[0]]) == 43) || (t3095_p == 45))) {
			at[0]++;
		}
		bool digits = false;
		while ((at[0] < text_n) && CharIsAscii.isAsciiDigit(text_a[text_o + at[0]])) {
			at[0]++;
			digits = true;
		}
		if ((at[0] < text_n) && (text_a[text_o + at[0]] == 46)) {
			at[0]++;
			while ((at[0] < text_n) && CharIsAscii.isAsciiDigit(text_a[text_o + at[0]])) {
				at[0]++;
				digits = true;
			}
		}
		int t3096_p = 0;
		if ((digits && (at[0] < text_n)) && (((t3096_p = text_a[text_o + at[0]]) == 101) || (t3096_p == 69))) {
			int exponent = at[0] + 1;
			int t3097_p = 0;
			if ((exponent < text_n) && (((t3097_p = text_a[text_o + exponent]) == 43) || (t3097_p == 45))) {
				exponent++;
			}
			if ((exponent < text_n) && CharIsAscii.isAsciiDigit(text_a[text_o + exponent])) {
				at[0] = exponent;
				while ((at[0] < text_n) && CharIsAscii.isAsciiDigit(text_a[text_o + at[0]])) {
					at[0]++;
				}
			}
		}
		value[0] = 0.0;
		return (digits && (doubleTryParseSpan(text_a, text_o + start, at[0] - start, 167, value))) && value[0].isFinite;
	}
}
