// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class JsNumber {
	static const int MaxLength = 32;
	static const int MaxFixedLength = 123;
	static const int MaxFixedDigits = 100;
	static final Float64List Scales = Float64List.fromList([1.0, 10.0, 100.0, 1000.0, 10000.0, 100000.0, 1000000.0, 10000000.0, 100000000.0]);
	static final Float64List Powers2 = Float64List.fromList([1.0, 2.0, 4.0, 8.0, 16.0, 32.0, 64.0, 128.0, 256.0, 512.0, 1024.0, 2048.0, 4096.0, 8192.0, 16384.0, 32768.0, 65536.0]);
	static final Int32List IntPowers = Int32List.fromList([1, 10, 100, 1000, 10000, 100000, 1000000, 10000000, 100000000, 1000000000]);
	static final Float64List Powers = Float64List.fromList([1.0, 10.0, 100.0, 1000.0, 10000.0, 100000.0, 1000000.0, 10000000.0, 100000000.0, 1000000000.0, 10000000000.0, 100000000000.0, 1000000000000.0, 10000000000000.0, 100000000000000.0, 1000000000000000.0, 10000000000000000.0, 1E+17, 1E+18, 1E+19, 1E+20, 1E+21, 1E+22]);

	static String toString_(double value) {
		int text_n = 32;
		int text_o = stack.allocU16(text_n);
		Uint16List text_a = stack.u16;
		final text_ma = text_a;
		final text_mo = text_o;
		try {
			int length = JsNumber.format(value, text_a, text_o, text_n);
			return String.fromCharCodes(text_a, text_o, text_o + length);
		} finally {
			stack.freeU16(text_ma, text_mo);
		}
	}

	static int format(double value, Uint16List destination_a, int destination_o, int destination_n) {
		String? word = value.isNaN ? "NaN" : ((value == double.infinity) ? "Infinity" : ((value == double.negativeInfinity) ? "-Infinity" : ((value == 0.0) ? "0" : null)));
		if (word != null) {
			Uint16List text_a = chars(word!);
			int text_o = 0;
			int text_n = text_a.length;
			return JsNumber.copy(text_a, text_o, text_n, destination_a, destination_o, destination_n);
		}
		int t1215_p;
		if ((t1215_p = JsNumber.tryFormatDecimal(value, destination_a, destination_o, destination_n)) > 0) {
			return t1215_p;
		}
		int t1216_p;
		return ((t1216_p = JsNumber.tryFormatShortest(value, destination_a, destination_o, destination_n)) > 0) ? t1216_p : JsNumber.formatDigits(value, destination_a, destination_o, destination_n);
	}

	static String toFixed(double value, int digits) {
		int text_n = 123;
		int text_o = stack.allocU16(text_n);
		Uint16List text_a = stack.u16;
		final text_ma = text_a;
		final text_mo = text_o;
		try {
			int length = JsNumber.formatFixed(value, digits, text_a, text_o, text_n);
			return String.fromCharCodes(text_a, text_o, text_o + length);
		} finally {
			stack.freeU16(text_ma, text_mo);
		}
	}

	static int formatFixed(double value, int digits, Uint16List destination_a, int destination_o, int destination_n) {
		if ((digits < 0) || (digits > 100)) {
			throw ArgumentError("ArgumentOutOfRangeException: digits");
		}
		double magnitude = value.abs();
		if (value.isNaN || (!(magnitude < 1E+21))) {
			return JsNumber.format(value, destination_a, destination_o, destination_n);
		}
		int at = 0;
		if (value < 0.0) {
			destination_a[destination_o + (at++)] = 45;
		}
		int whole_n = 123;
		int whole_o = stack.allocU16(whole_n);
		Uint16List whole_a = stack.u16;
		final whole_ma = whole_a;
		final whole_mo = whole_o;
		try {
			if (digits < JsNumber.Powers.length) {
				double product = magnitude * JsNumber.Powers[digits];
				if (product < 9007199254740992.0) {
					double error = JsNumber.productError(magnitude, JsNumber.Powers[digits], product);
					double floor = product.floorToDouble();
					double rounded = (((product - floor) - 0.5) >= (-error)) ? (floor + 1.0) : floor;
					int wholeLength = JsNumber.formatWhole(rounded, whole_a, whole_o, whole_n);
					return at + JsNumber.fixedLayout(whole_a, whole_o, wholeLength, digits, destination_a, destination_o + at, destination_n - at);
				}
			}
			Int32List exponent = Int32List(1);
			exponent[0] = 0;
			double significand = (magnitude == 0.0) ? 0.0 : JsNumber.decompose(magnitude, exponent);
			int size = ((75 + (4 * digits)) ~/ 27) + 2;
			int n_n = size;
			int n_o = stack.allocI32(n_n);
			Int32List n_a = stack.i32;
			final n_ma = n_a;
			final n_mo = n_o;
			try {
				int length = JsNumber.set(n_a, n_o, n_n, significand);
				length = JsNumber.multiplyByPowerOf10(n_a, n_o, n_n, length, digits);
				if (exponent[0] >= 0) {
					length = JsNumber.shiftLeft(n_a, n_o, n_n, length, exponent[0]);
				} else {
					length = JsNumber.shiftRight(n_a, n_o, n_n, length, (-exponent[0]) - 1);
					length = JsNumber.addOne(n_a, n_o, n_n, length);
					length = JsNumber.shiftRight(n_a, n_o, n_n, length, 1);
				}
				int count = 0;
				while (length > 0) {
					int remainder = 0;
					for (int i = length - 1; i >= 0; i--) {
						int current = (remainder * 134217728) + n_a[n_o + i];
						n_a[n_o + i] = current ~/ 10;
						remainder = current.remainder(10);
					}
					whole_a[whole_o + (count++)] = (48 + remainder) & 0xFFFF;
					length = JsNumber.trim(n_a, n_o, n_n, length);
				}
				for (int i = 0; i < (count ~/ 2); i++) {
					int swap = whole_a[whole_o + i];
					whole_a[whole_o + i] = whole_a[whole_o + ((count - 1) - i)];
					whole_a[whole_o + ((count - 1) - i)] = swap;
				}
				return at + JsNumber.fixedLayout(whole_a, whole_o, count, digits, destination_a, destination_o + at, destination_n - at);
			} finally {
				stack.freeI32(n_ma, n_mo);
			}
		} finally {
			stack.freeU16(whole_ma, whole_mo);
		}
	}

	static int fixedLayout(Uint16List integer_a, int integer_o, int integer_n, int digits, Uint16List destination_a, int destination_o, int destination_n) {
		int count = integer_n;
		int total = math.max(count, digits + 1);
		int at = 0;
		for (int i = 0; i < total; i++) {
			if ((digits > 0) && (i == (total - digits))) {
				destination_a[destination_o + (at++)] = 46;
			}
			destination_a[destination_o + (at++)] = (i < (total - count)) ? 48 : integer_a[integer_o + (i - (total - count))];
		}
		return at;
	}

	static int formatWhole(double whole, Uint16List destination_a, int destination_o, int destination_n) {
		if (whole < 2147483648.0) {
			int small = whole.toInt();
			int digits = 1;
			for (int rest = small; rest >= 10; rest = rest ~/ 10) {
				digits++;
			}
			JsNumber.writeDigits(small, destination_a, destination_o, digits);
			return digits;
		}
		int count = 1;
		for (double power = 10.0; power <= whole; power *= 10.0) {
			count++;
		}
		for (int i = count - 1; i >= 0; i--) {
			double quotient = (whole / 10.0).floorToDouble();
			destination_a[destination_o + i] = (48 + ((whole - (quotient * 10.0)).toInt())) & 0xFFFF;
			whole = quotient;
		}
		return count;
	}

	static void writeDigits(int value, Uint16List destination_a, int destination_o, int destination_n) {
		for (int i = destination_n - 1; i >= 0; i--) {
			int quotient = value ~/ 10;
			destination_a[destination_o + i] = (48 + (value - (quotient * 10))) & 0xFFFF;
			value = quotient;
		}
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
			double m = scaled;
			int decimals = k;
			while ((decimals > 0) && (((m / 10.0).floorToDouble() * 10.0) == m)) {
				m /= 10.0;
				decimals--;
			}
			int at = 0;
			if (value < 0.0) {
				destination_a[destination_o + (at++)] = 45;
			}
			double scale = JsNumber.Scales[decimals];
			double whole = (m / scale).floorToDouble();
			at += JsNumber.formatWhole(whole, destination_a, destination_o + at, destination_n - at);
			if (decimals == 0) {
				return at;
			}
			destination_a[destination_o + (at++)] = 46;
			JsNumber.writeDigits((m - (whole * scale)).toInt(), destination_a, destination_o + at, decimals);
			return at + decimals;
		}
		return 0;
	}

	static int tryFormatShortest(double value, Uint16List destination_a, int destination_o, int destination_n) {
		double magnitude = value.abs();
		if (!((magnitude >= 1E-06) && (magnitude < 1E+17))) {
			return 0;
		}
		Int32List e = Int32List(1);
		double f = JsNumber.decompose(magnitude, e);
		int q = 16 - ((((e[0] + 52).toDouble()) * 0.3010299956639812).floorToDouble().toInt());
		double product = 0.0;
		for (int attempt = 0; attempt < 4; attempt++) {
			if ((q < 0) || (q >= JsNumber.Powers.length)) {
				return 0;
			}
			product = magnitude * JsNumber.Powers[q];
			if (product < 10000000000000000.0) {
				q++;
			} else if (product >= 1E+17) {
				q--;
			} else {
				break;
			}
		}
		if (!((product >= 10000000000000000.0) && (product < 1E+17))) {
			return 0;
		}
		double error = JsNumber.productError(magnitude, JsNumber.Powers[q], product);
		double upper = ((magnitude / f) * 0.5) * JsNumber.Powers[q];
		double lower = (f == 4503599627370496.0) ? (upper * 0.5) : upper;
		bool even = (f.remainder(2.0)) == 0.0;
		double highSum = error + upper;
		double highError = JsNumber.sumError(error, upper, highSum);
		double lowSum = error - lower;
		double lowError = JsNumber.sumError(error, -lower, lowSum);
		double high = (product / 100000000.0).floorToDouble();
		double low = product - (high * 100000000.0);
		if (low < 0.0) {
			high--;
			low += 100000000.0;
		} else if (low >= 100000000.0) {
			high++;
			low -= 100000000.0;
		}
		int highDigits = high.toInt();
		int lowDigits = low.toInt();
		int level = -1;
		double below = 0.0;
		double above = 0.0;
		bool belowWithin = false;
		bool aboveWithin = false;
		for (int j = 0; j < 18; j++) {
			double down;
			double up;
			if (j == 0) {
				down = error.floorToDouble();
				up = down + 1.0;
			} else {
				if (j <= 8) {
					int rest = lowDigits.remainder(JsNumber.IntPowers[j]);
					down = (-rest).toDouble();
					up = JsNumber.Powers[j] - (rest.toDouble());
				} else {
					int rest = highDigits.remainder(JsNumber.IntPowers[j - 8]);
					if (rest == 0) {
						down = -low;
						up = JsNumber.Powers[j] - low;
					} else if (rest == (JsNumber.IntPowers[j - 8] - 1)) {
						up = 100000000.0 - low;
						down = up - JsNumber.Powers[j];
					} else {
						break;
					}
				}
				if (error < down) {
					up = down;
					down -= JsNumber.Powers[j];
				} else if (error >= up) {
					down = up;
					up += JsNumber.Powers[j];
				}
			}
			bool downWithin = JsNumber.within(down, lowSum, lowError, highSum, highError, even);
			bool upWithin = JsNumber.within(up, lowSum, lowError, highSum, highError, even);
			if ((!downWithin) && (!upWithin)) {
				break;
			}
			level = j;
			below = down;
			above = up;
			belowWithin = downWithin;
			aboveWithin = upWithin;
		}
		if (level < 0) {
			return 0;
		}
		bool tie = false;
		double offset = belowWithin ? below : above;
		if (belowWithin && aboveWithin) {
			double twice = 2.0 * error;
			double sum = below + above;
			offset = (twice < sum) ? below : above;
			tie = twice == sum;
		}
		int digits_n = 32;
		int digits_o = stack.allocU16(digits_n);
		Uint16List digits_a = stack.u16;
		final digits_ma = digits_a;
		final digits_mo = digits_o;
		try {
			int count = JsNumber.digits(high, low, offset, digits_a, digits_o, digits_n);
			if (tie && (((digits_a[digits_o + ((count - 1) - level)] - 48).remainder(2)) == 1)) {
				count = JsNumber.digits(high, low, below, digits_a, digits_o, digits_n);
			}
			int n = count - q;
			while (digits_a[digits_o + (count - 1)] == 48) {
				count--;
			}
			return JsNumber.layout(value < 0.0, digits_a, digits_o, count, n, destination_a, destination_o, destination_n);
		} finally {
			stack.freeU16(digits_ma, digits_mo);
		}
	}

	static int digits(double high, double low, double offset, Uint16List destination_a, int destination_o, int destination_n) {
		low += offset;
		if (low < 0.0) {
			high--;
			low += 100000000.0;
		} else if (low >= 100000000.0) {
			high++;
			low -= 100000000.0;
		}
		int count = JsNumber.formatWhole(high, destination_a, destination_o, destination_n);
		JsNumber.writeDigits(low.toInt(), destination_a, destination_o + count, 8);
		return count + 8;
	}

	static bool within(double t, double lowSum, double lowError, double highSum, double highError, bool even) {
		int aboveLow = JsNumber.compareToSum(t, lowSum, lowError);
		int belowHigh = JsNumber.compareToSum(t, highSum, highError);
		return even ? ((aboveLow >= 0) && (belowHigh <= 0)) : ((aboveLow > 0) && (belowHigh < 0));
	}

	static int compareToSum(double t, double sum, double error) {
		if (t != sum) {
			return (t < sum) ? (-1) : 1;
		}
		return (error > 0.0) ? (-1) : ((error < 0.0) ? 1 : 0);
	}

	static double sumError(double a, double b, double sum) {
		double bPart = sum - a;
		return (a - (sum - bPart)) + (b - bPart);
	}

	static double productError(double a, double b, double product) {
		double aSplit = 134217729.0 * a;
		double aHigh = aSplit - (aSplit - a);
		double aLow = a - aHigh;
		double bSplit = 134217729.0 * b;
		double bHigh = bSplit - (bSplit - b);
		double bLow = b - bHigh;
		return ((((aHigh * bHigh) - product) + (aHigh * bLow)) + (aLow * bHigh)) + (aLow * bLow);
	}

	static int formatDigits(double value, Uint16List destination_a, int destination_o, int destination_n) {
		Int32List e = Int32List(1);
		double f = JsNumber.decompose(value.abs(), e);
		bool even = (f.remainder(2.0)) == 0.0;
		bool closer = (f == 4503599627370496.0) && (e[0] > (-1074));
		int bits = 53;
		if (f < 4503599627370496.0) {
			bits = 0;
			for (double power = 1.0; power <= f; power *= 2.0) {
				bits++;
			}
		}
		int k = (((((e[0] + bits) - 1).toDouble()) * 0.3010299956639812) - 1E-10).ceilToDouble().toInt();
		int size = (((64 + e[0].abs()) + (4 * k.abs())) ~/ 27) + 2;
		int work_n = 5 * size;
		int work_o = stack.allocI32(work_n);
		Int32List work_a = stack.i32;
		final work_ma = work_a;
		final work_mo = work_o;
		try {
			Int32List r_a = work_a;
			int r_o = work_o;
			int r_n = size;
			Int32List s_a = work_a;
			int s_o = work_o + size;
			int s_n = size;
			Int32List high_a = work_a;
			int high_o = work_o + (2 * size);
			int high_n = size;
			Int32List low_a = work_a;
			int low_o = work_o + (3 * size);
			int low_n = size;
			Int32List sum_a = work_a;
			int sum_o = work_o + (4 * size);
			int sum_n = size;
			int rLength = JsNumber.set(r_a, r_o, r_n, f);
			int sLength;
			int highLength;
			int lowLength = JsNumber.set(low_a, low_o, low_n, 1.0);
			if (e[0] >= 0) {
				rLength = JsNumber.shiftLeft(r_a, r_o, r_n, rLength, e[0] + (closer ? 2 : 1));
				sLength = JsNumber.set(s_a, s_o, s_n, (closer ? 4 : 2).toDouble());
				highLength = JsNumber.shiftLeft(high_a, high_o, high_n, JsNumber.set(high_a, high_o, high_n, 1.0), closer ? (e[0] + 1) : e[0]);
				lowLength = JsNumber.shiftLeft(low_a, low_o, low_n, lowLength, e[0]);
			} else {
				rLength = JsNumber.shiftLeft(r_a, r_o, r_n, rLength, closer ? 2 : 1);
				sLength = JsNumber.shiftLeft(s_a, s_o, s_n, JsNumber.set(s_a, s_o, s_n, 1.0), closer ? (2 - e[0]) : (1 - e[0]));
				highLength = JsNumber.set(high_a, high_o, high_n, (closer ? 2 : 1).toDouble());
			}
			if (k >= 0) {
				sLength = JsNumber.multiplyByPowerOf10(s_a, s_o, s_n, sLength, k);
			} else {
				rLength = JsNumber.multiplyByPowerOf10(r_a, r_o, r_n, rLength, -k);
				highLength = JsNumber.multiplyByPowerOf10(high_a, high_o, high_n, highLength, -k);
				lowLength = JsNumber.multiplyByPowerOf10(low_a, low_o, low_n, lowLength, -k);
			}
			if (JsNumber.reachesScale(r_a, r_o, r_n, rLength, high_a, high_o, high_n, highLength, s_a, s_o, s_n, sLength, sum_a, sum_o, sum_n, even)) {
				sLength = JsNumber.multiplyBySmall(s_a, s_o, s_n, sLength, 10);
				k++;
			}
			int digits_n = 32;
			int digits_o = stack.allocU16(digits_n);
			Uint16List digits_a = stack.u16;
			final digits_ma = digits_a;
			final digits_mo = digits_o;
			try {
				int count = 0;
				while (true) {
					rLength = JsNumber.multiplyBySmall(r_a, r_o, r_n, rLength, 10);
					highLength = JsNumber.multiplyBySmall(high_a, high_o, high_n, highLength, 10);
					lowLength = JsNumber.multiplyBySmall(low_a, low_o, low_n, lowLength, 10);
					int digit = 0;
					while (JsNumber.compare(r_a, r_o, r_n, rLength, s_a, s_o, s_n, sLength) >= 0) {
						rLength = JsNumber.subtract(r_a, r_o, r_n, rLength, s_a, s_o, s_n, sLength);
						digit++;
					}
					int belowLow = JsNumber.compare(r_a, r_o, r_n, rLength, low_a, low_o, low_n, lowLength);
					bool lowEnds = even ? (belowLow <= 0) : (belowLow < 0);
					bool highEnds = JsNumber.reachesScale(r_a, r_o, r_n, rLength, high_a, high_o, high_n, highLength, s_a, s_o, s_n, sLength, sum_a, sum_o, sum_n, even);
					if ((!lowEnds) && (!highEnds)) {
						digits_a[digits_o + (count++)] = (48 + digit) & 0xFFFF;
						continue;
					}
					if (lowEnds && highEnds) {
						sum_a.setRange(sum_o, sum_o + rLength, r_a, r_o);
						int twice = JsNumber.compare(sum_a, sum_o, sum_n, JsNumber.multiplyBySmall(sum_a, sum_o, sum_n, rLength, 2), s_a, s_o, s_n, sLength);
						if ((twice > 0) || ((twice == 0) && ((digit.remainder(2)) == 1))) {
							digit++;
						}
					} else if (highEnds) {
						digit++;
					}
					digits_a[digits_o + (count++)] = (48 + digit) & 0xFFFF;
					break;
				}
				return JsNumber.layout(value < 0.0, digits_a, digits_o, count, k, destination_a, destination_o, destination_n);
			} finally {
				stack.freeU16(digits_ma, digits_mo);
			}
		} finally {
			stack.freeI32(work_ma, work_mo);
		}
	}

	static int layout(bool negative, Uint16List digits_a, int digits_o, int digits_n, int n, Uint16List destination_a, int destination_o, int destination_n) {
		int at = 0;
		if (negative) {
			destination_a[destination_o + (at++)] = 45;
		}
		int k = digits_n;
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
		return at + JsNumber.formatWhole(power.abs().toDouble(), destination_a, destination_o + at, destination_n - at);
	}

	static double decompose(double magnitude, Int32List exponent) {
		double f = magnitude;
		int e = 0;
		while (f >= 9007199254740992.0) {
			if (f >= 3.8685626227668134E+25) {
				f /= 4294967296.0;
				e += 32;
			} else if (f >= 2.305843009213694E+18) {
				f /= 256.0;
				e += 8;
			} else {
				f /= 2.0;
				e++;
			}
		}
		while (((f * 4294967296.0) < 9007199254740992.0) && ((e - 32) >= (-1074))) {
			f *= 4294967296.0;
			e -= 32;
		}
		for (int step = 16; step >= 1; step = step ~/ 2) {
			double scale = JsNumber.Powers2[step];
			if (((f * scale) < 9007199254740992.0) && ((e - step) >= (-1074))) {
				f *= scale;
				e -= step;
			}
		}
		exponent[0] = e;
		return f;
	}

	static bool reachesScale(Int32List r_a, int r_o, int r_n, int rLength, Int32List high_a, int high_o, int high_n, int highLength, Int32List s_a, int s_o, int s_n, int sLength, Int32List sum_a, int sum_o, int sum_n, bool even) {
		sum_a.setRange(sum_o, sum_o + rLength, r_a, r_o);
		int compared = JsNumber.compare(sum_a, sum_o, sum_n, JsNumber.add(sum_a, sum_o, sum_n, rLength, high_a, high_o, high_n, highLength), s_a, s_o, s_n, sLength);
		return even ? (compared >= 0) : (compared > 0);
	}

	static int set(Int32List x_a, int x_o, int x_n, double value) {
		int length = 0;
		while (value > 0.0) {
			double quotient = (value / 134217728.0).floorToDouble();
			x_a[x_o + (length++)] = (value - (quotient * 134217728.0)).toInt();
			value = quotient;
		}
		return length;
	}

	static int multiplyBySmall(Int32List x_a, int x_o, int x_n, int length, int factor) {
		int carry = 0;
		for (int i = 0; i < length; i++) {
			int product = (x_a[x_o + i] * factor) + carry;
			x_a[x_o + i] = product.remainder(134217728);
			carry = product ~/ 134217728;
		}
		if (carry > 0) {
			x_a[x_o + (length++)] = carry;
		}
		return length;
	}

	static int multiplyByPowerOf10(Int32List x_a, int x_o, int x_n, int length, int power) {
		for (int i = 0; i < power; i++) {
			length = JsNumber.multiplyBySmall(x_a, x_o, x_n, length, 10);
		}
		return length;
	}

	static int shiftLeft(Int32List x_a, int x_o, int x_n, int length, int bits) {
		if (length == 0) {
			return 0;
		}
		int part_ = bits.remainder(27);
		for (; part_ >= 4; part_ -= 4) {
			length = JsNumber.multiplyBySmall(x_a, x_o, x_n, length, 16);
		}
		length = JsNumber.multiplyBySmall(x_a, x_o, x_n, length, (part_ == 3) ? 8 : ((part_ == 2) ? 4 : ((part_ == 1) ? 2 : 1)));
		int whole = bits ~/ 27;
		if (whole == 0) {
			return length;
		}
		for (int i = length - 1; i >= 0; i--) {
			x_a[x_o + (i + whole)] = x_a[x_o + i];
		}
		x_a.fillRange(x_o, x_o + whole, 0);
		return length + whole;
	}

	static int shiftRight(Int32List x_a, int x_o, int x_n, int length, int bits) {
		int whole = bits ~/ 27;
		if (whole >= length) {
			return 0;
		}
		length -= whole;
		for (int i = 0; i < length; i++) {
			x_a[x_o + i] = x_a[x_o + (i + whole)];
		}
		int divisor = 1;
		for (int i = bits.remainder(27); i > 0; i--) {
			divisor *= 2;
		}
		int carried = 134217728 ~/ divisor;
		for (int i = 0; i < length; i++) {
			x_a[x_o + i] = (x_a[x_o + i] ~/ divisor) + (((i + 1) < length) ? ((x_a[x_o + (i + 1)].remainder(divisor)) * carried) : 0);
		}
		return JsNumber.trim(x_a, x_o, x_n, length);
	}

	static int addOne(Int32List x_a, int x_o, int x_n, int length) {
		for (int i = 0; i < length; i++) {
			if (x_a[x_o + i] < 134217727) {
				x_a[x_o + i]++;
				return length;
			}
			x_a[x_o + i] = 0;
		}
		x_a[x_o + length] = 1;
		return length + 1;
	}

	static int add(Int32List x_a, int x_o, int x_n, int xLength, Int32List y_a, int y_o, int y_n, int yLength) {
		int length = math.max(xLength, yLength);
		int carry = 0;
		for (int i = 0; i < length; i++) {
			int total = (((i < xLength) ? x_a[x_o + i] : 0) + ((i < yLength) ? y_a[y_o + i] : 0)) + carry;
			carry = (total >= 134217728) ? 1 : 0;
			x_a[x_o + i] = total - (carry * 134217728);
		}
		if (carry > 0) {
			x_a[x_o + (length++)] = carry;
		}
		return length;
	}

	static int subtract(Int32List x_a, int x_o, int x_n, int xLength, Int32List y_a, int y_o, int y_n, int yLength) {
		int borrow = 0;
		for (int i = 0; (i < xLength) && ((i < yLength) || (borrow > 0)); i++) {
			int difference = (x_a[x_o + i] - ((i < yLength) ? y_a[y_o + i] : 0)) - borrow;
			borrow = (difference < 0) ? 1 : 0;
			x_a[x_o + i] = difference + (borrow * 134217728);
		}
		return JsNumber.trim(x_a, x_o, x_n, xLength);
	}

	static int compare(Int32List x_a, int x_o, int x_n, int xLength, Int32List y_a, int y_o, int y_n, int yLength) {
		if (xLength != yLength) {
			return (xLength < yLength) ? (-1) : 1;
		}
		for (int i = xLength - 1; i >= 0; i--) {
			if (x_a[x_o + i] != y_a[y_o + i]) {
				return (x_a[x_o + i] < y_a[y_o + i]) ? (-1) : 1;
			}
		}
		return 0;
	}

	static int trim(Int32List x_a, int x_o, int x_n, int length) {
		while ((length > 0) && (x_a[x_o + (length - 1)] == 0)) {
			length--;
		}
		return length;
	}

	static int copy(Uint16List text_a, int text_o, int text_n, Uint16List destination_a, int destination_o, int destination_n) {
		destination_a.setRange(destination_o, destination_o + text_n, text_a, text_o);
		return text_n;
	}
}
