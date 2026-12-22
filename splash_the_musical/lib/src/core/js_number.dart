// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class JsNumber {
	static const int MaxLength = 32;
	static final Float64List Scales = Float64List.fromList([1.0, 10.0, 100.0, 1000.0, 10000.0, 100000.0, 1000000.0, 10000000.0, 100000000.0]);
	static final List<int> LongScales = List<int>.of([1, 10, 100, 1000, 10000, 100000, 1000000, 10000000, 100000000], growable: false);

	static String toString_(double value) {
		int text_n = 32;
		int text_o = stack.allocU16(text_n);
		Uint16List text_a = stack.u16;
		final text_ma = text_a;
		final text_mo = text_o;
		try {
			int t18903_s = JsNumber.format(value, text_a, text_o, text_n);
			return String.fromCharCodes(text_a, text_o, text_o + t18903_s);
		} finally {
			stack.freeU16(text_ma, text_mo);
		}
	}

	static int format(double value, Uint16List destination_a, int destination_o, int destination_n) {
		if (value.isNaN) {
			return JsNumber.copy(chars("NaN"), 0, 3, destination_a, destination_o, destination_n);
		}
		if (value.isInfinite) {
			Uint16List t18904_a = chars((value > 0.0) ? "Infinity" : "-Infinity");
			return JsNumber.copy(t18904_a, 0, t18904_a.length, destination_a, destination_o, destination_n);
		}
		if (value == 0.0) {
			return JsNumber.copy(chars("0"), 0, 1, destination_a, destination_o, destination_n);
		}
		int t18905_p;
		return ((t18905_p = JsNumber.tryFormatDecimal(value, destination_a, destination_o, destination_n)) > 0) ? t18905_p : JsNumber.formatShortest(value, destination_a, destination_o, destination_n);
	}

	static int tryFormatDecimal(double value, Uint16List destination_a, int destination_o, int destination_n) {
		double magnitude = value.abs();
		if (!((magnitude >= 1E-06) && (magnitude < 1000000000000000.0))) {
			return 0;
		}
		for (int k = 0; k < JsNumber.Scales.length; k++) {
			double scaled = magnitude * JsNumber.Scales[k];
			if (scaled >= 1000000000000000.0) {
				return 0;
			}
			if ((scaled != scaled.floorToDouble()) || ((scaled / JsNumber.Scales[k]) != magnitude)) {
				continue;
			}
			int m = scaled.toInt();
			int decimals = k;
			while ((decimals > 0) && ((m.remainder(10)) == 0)) {
				m = m ~/ 10;
				decimals--;
			}
			int at = 0;
			if (value < 0.0) {
				destination_a[destination_o + (at++)] = 45;
			}
			int scale = JsNumber.LongScales[decimals];
			int whole = m ~/ scale;
			Int32List written = Int32List(1);
			NumberFormat.tryFormatLongCharSpanOutInt(whole, destination_a, destination_o + at, destination_n - at, written);
			at += written[0];
			if (decimals == 0) {
				return at;
			}
			destination_a[destination_o + (at++)] = 46;
			int fraction = m - (whole * scale);
			for (int i = decimals - 1; i >= 0; i--) {
				destination_a[destination_o + (at + i)] = ((48 + (fraction.remainder(10))).toSigned(32)) & 0xFFFF;
				fraction = fraction ~/ 10;
			}
			return at + decimals;
		}
		return 0;
	}

	static int formatShortest(double value, Uint16List destination_a, int destination_o, int destination_n) {
		int buffer_n = 32;
		int buffer_o = stack.allocU16(buffer_n);
		Uint16List buffer_a = stack.u16;
		final buffer_ma = buffer_a;
		final buffer_mo = buffer_o;
		try {
			Int32List length = Int32List(1);
			DoubleToString.tryFormat(value.abs(), buffer_a, buffer_o, buffer_n, length);
			Uint16List text_a = buffer_a;
			int text_o = buffer_o;
			int text_n = length[0];
			int exponentAt = SpanIndexOf.indexOfCharSpanChar(text_a, text_o, text_n, 69);
			if (exponentAt < 0) {
				int sign = 0;
				if (value < 0.0) {
					destination_a[destination_o + (sign++)] = 45;
				}
				return sign + JsNumber.copy(text_a, text_o, text_n, destination_a, destination_o + sign, destination_n - sign);
			}
			int exponent = IntParse.parseCharSpanInt(text_a, text_o + (exponentAt + 1), text_n - (exponentAt + 1), 4);
			Uint16List mantissa_a = text_a;
			int mantissa_o = text_o;
			int mantissa_n = exponentAt;
			int dot = SpanIndexOf.indexOfCharSpanChar(mantissa_a, mantissa_o, mantissa_n, 46);
			int digitBuffer_n = 32;
			int digitBuffer_o = stack.allocU16(digitBuffer_n);
			Uint16List digitBuffer_a = stack.u16;
			final digitBuffer_ma = digitBuffer_a;
			final digitBuffer_mo = digitBuffer_o;
			try {
				int count = 0;
				Uint16List t18906_a = mantissa_a;
				int t18907_o = mantissa_o;
				int t18908_n = mantissa_n;
				for (int t18909_i = 0; t18909_i < t18908_n; t18909_i++) {
					int c = t18906_a[t18907_o + t18909_i];
					{
						if (c != 46) {
							digitBuffer_a[digitBuffer_o + (count++)] = c;
						}
					}
				}
				Uint16List digits_a = digitBuffer_a;
				int digits_o = digitBuffer_o;
				int digits_n = count;
				int integerLength = (dot < 0) ? mantissa_n : dot;
				int leading = 0;
				while ((leading < (digits_n - 1)) && (digits_a[digits_o + leading] == 48)) {
					leading++;
				}
				int t18910_p = CharSpan.trimEndCharSpanChar(digits_a, digits_o + leading, digits_n - leading, 48);
				int t18911_o = t18910_p ~/ 67108864;
				int t18912_n = t18910_p % 67108864;
				int t18913_o = t18911_o;
				int t18914_n = t18912_n;
				digits_a = digits_a;
				digits_o = t18913_o;
				digits_n = t18914_n;
				int n = (integerLength - leading) + exponent;
				int k = digits_n;
				int at = 0;
				if (value < 0.0) {
					destination_a[destination_o + (at++)] = 45;
				}
				if ((k <= n) && (n <= 21)) {
					at += JsNumber.copy(digits_a, digits_o, digits_n, destination_a, destination_o + at, destination_n - at);
					destination_a.fillRange(destination_o + at, (destination_o + at) + (n - k), 48);
					return (at + n) - k;
				}
				if ((0 < n) && (n <= 21)) {
					at += JsNumber.copy(digits_a, digits_o, n, destination_a, destination_o + at, destination_n - at);
					destination_a[destination_o + (at++)] = 46;
					return at + JsNumber.copy(digits_a, digits_o + n, digits_n - n, destination_a, destination_o + at, destination_n - at);
				}
				if (((-6) < n) && (n <= 0)) {
					destination_a[destination_o + (at++)] = 48;
					destination_a[destination_o + (at++)] = 46;
					destination_a.fillRange(destination_o + at, (destination_o + at) + (-n), 48);
					at += -n;
					return at + JsNumber.copy(digits_a, digits_o, digits_n, destination_a, destination_o + at, destination_n - at);
				}
				destination_a[destination_o + (at++)] = digits_a[digits_o];
				if (k > 1) {
					destination_a[destination_o + (at++)] = 46;
					at += JsNumber.copy(digits_a, digits_o + 1, digits_n - 1, destination_a, destination_o + at, destination_n - at);
				}
				int power = n - 1;
				destination_a[destination_o + (at++)] = 101;
				destination_a[destination_o + (at++)] = (power < 0) ? 45 : 43;
				Int32List written = Int32List(1);
				NumberFormat.tryFormatIntCharSpanOutInt(power.abs(), destination_a, destination_o + at, destination_n - at, written);
				return at + written[0];
			} finally {
				stack.freeU16(digitBuffer_ma, digitBuffer_mo);
			}
		} finally {
			stack.freeU16(buffer_ma, buffer_mo);
		}
	}

	static int copy(Uint16List text_a, int text_o, int text_n, Uint16List destination_a, int destination_o, int destination_n) {
		destination_a.setRange(destination_o, destination_o + text_n, text_a, text_o);
		return text_n;
	}
}
