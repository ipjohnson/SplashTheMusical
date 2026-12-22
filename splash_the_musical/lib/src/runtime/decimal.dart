// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'dart:typed_data';

import 'string_chars.dart';

final class Decimal {
	int _part0 = 0;
	int _part1 = 0;
	int _part2 = 0;
	int _part3 = 0;
	int _scale = 0;
	bool _negative = false;

	Decimal.ofIntIntIntIntIntBool(int part0, int part1, int part2, int part3, int scale, bool negative) {
		this._part0 = part0;
		this._part1 = part1;
		this._part2 = part2;
		this._part3 = part3;
		this._scale = scale;
		this._negative = negative;
	}

	Decimal.ofInt(int value) {
		int magnitude = (value < 0) ? (-(value)) : (value);
		this._part0 = (magnitude.remainder(1000000000)).toSigned(32);
		this._part1 = (magnitude ~/ 1000000000).toSigned(32);
		this._part2 = 0;
		this._part3 = 0;
		this._scale = 0;
		this._negative = value < 0;
	}

	Decimal.ofLong(int value) {
		int rest = (value < 0) ? value : (-value);
		this._part0 = (-(rest.remainder(1000000000))).toSigned(32);
		rest = rest ~/ 1000000000;
		this._part1 = (-(rest.remainder(1000000000))).toSigned(32);
		rest = rest ~/ 1000000000;
		this._part2 = (-rest).toSigned(32);
		this._part3 = 0;
		this._scale = 0;
		this._negative = value < 0;
	}

	Decimal.ofIntIntIntBoolByte(int lo, int mid, int hi, bool isNegative, int scale) {
		if (scale > 28) {
			throw ArgumentError("ArgumentOutOfRangeException: scale");
		}
		int high = (hi) & 4294967295;
		int middle = (mid) & 4294967295;
		int low = (lo) & 4294967295;
		Int32List parts = Int32List(4);
		for (int i = 0; i < 4; i++) {
			int rest = high.remainder(1000000000);
			high = high ~/ 1000000000;
			int next = (rest << 32) + middle;
			middle = next ~/ 1000000000;
			rest = next.remainder(1000000000);
			next = (rest << 32) + low;
			low = next ~/ 1000000000;
			parts[i] = (next.remainder(1000000000)).toSigned(32);
		}
		this._part0 = parts[0];
		this._part1 = parts[1];
		this._part2 = parts[2];
		this._part3 = parts[3];
		this._scale = scale;
		this._negative = isNegative;
	}

	Decimal();

	Decimal._copy(Decimal other) {
		this._part0 = other._part0;
		this._part1 = other._part1;
		this._part2 = other._part2;
		this._part3 = other._part3;
		this._scale = other._scale;
		this._negative = other._negative;
	}

	Decimal copy() {
		return Decimal._copy(this);
	}

	static Decimal get zero {
		return Decimal.ofIntIntIntIntIntBool(0, 0, 0, 0, 0, false);
	}

	static Decimal get one {
		return Decimal.ofIntIntIntIntIntBool(1, 0, 0, 0, 0, false);
	}

	static Decimal get minusOne {
		return Decimal.ofIntIntIntIntIntBool(1, 0, 0, 0, 0, true);
	}

	static Decimal get maxValue {
		return Decimal.ofIntIntIntIntIntBool(543950335, 264337593, 228162514, 79, 0, false);
	}

	static Decimal get minValue {
		return Decimal.ofIntIntIntIntIntBool(543950335, 264337593, 228162514, 79, 0, true);
	}

	int get scale {
		return this._scale & 0xFF;
	}

	static Int32List getBits(Decimal d) {
		List<int> words = List<int>.filled(3, 0);
		Int32List parts = Int32List.fromList([d._part3, d._part2, d._part1, d._part0]);
		Int32List t22091_a = parts;
		int t22092_o = 0;
		int t22093_n = parts.length;
		for (int t22094_i = 0; t22094_i < t22093_n; t22094_i++) {
			int part_ = t22091_a[t22092_o + t22094_i];
			{
				int carry = part_;
				for (int i = 0; i < 3; i++) {
					int next = (words[i] * 1000000000) + carry;
					words[i] = next & 4294967295;
					carry = next >> 32;
				}
			}
		}
		return Int32List.fromList([words[0].toSigned(32), words[1].toSigned(32), words[2].toSigned(32), (d._scale << 16) | (d._negative ? (-2147483648) : 0)]);
	}

	static bool isNegative(Decimal d) {
		return d._negative;
	}

	bool equals(Decimal other) {
		return Decimal.compare(this, other) == 0;
	}

	@override
	bool operator ==(Object other) => other is Decimal && equals(other);

	int getHashCode() {
		Int32List digits = Decimal.digits(this, 0);
		if (Decimal.length(digits) == 0) {
			return 0;
		}
		int scale = this._scale;
		int from = 0;
		while ((from < scale) && (digits[from] == 0)) {
			from++;
		}
		int hash = this._negative ? 7 : 3;
		for (int i = Decimal.length(digits) - 1; i >= from; i--) {
			hash = ((hash * 31) + (digits[i])).remainder(1000000007);
		}
		return ((((hash * 31) + (scale)) - (from)).remainder(1000000007)).toSigned(32);
	}

	@override
	int get hashCode => getHashCode();

	int compareTo(Decimal value) {
		return Decimal.compare(this, value);
	}

	static int compare(Decimal d1, Decimal d2) {
		bool zero1 = Decimal.isZero(d1);
		bool zero2 = Decimal.isZero(d2);
		if (zero2) {
			return zero1 ? 0 : (d1._negative ? (-1) : 1);
		}
		if (zero1) {
			return d2._negative ? 1 : (-1);
		}
		if (d1._negative != d2._negative) {
			return d1._negative ? (-1) : 1;
		}
		int scale = (d1._scale > d2._scale) ? d1._scale : d2._scale;
		int order = Decimal.compareDigits(Decimal.digits(d1, scale - d1._scale), Decimal.digits(d2, scale - d2._scale));
		return d1._negative ? (-order) : order;
	}

	static Decimal addition(Decimal d1, Decimal d2) {
		return Decimal.sum(d1, d2, false);
	}

	static Decimal subtraction(Decimal d1, Decimal d2) {
		return Decimal.sum(d1, d2, true);
	}

	static Decimal add(Decimal d1, Decimal d2) {
		return Decimal.sum(d1, d2, false);
	}

	static Decimal subtract(Decimal d1, Decimal d2) {
		return Decimal.sum(d1, d2, true);
	}

	static Decimal multiply(Decimal d1, Decimal d2) {
		int scale = d1._scale + d2._scale;
		Int32List first = Decimal.digits(d1, 0);
		Int32List second = Decimal.digits(d2, 0);
		bool small = Decimal.fitsIn(first, 0, "4294967295") && Decimal.fitsIn(second, 0, "4294967295");
		if (((scale > 47) && small) || ((!small) && ((Decimal.length(first) == 0) || (Decimal.length(second) == 0)))) {
			return Decimal.zero;
		}
		Int32List product = Int32List(first.length + second.length);
		for (int i = 0; i < first.length; i++) {
			if (first[i] == 0) {
				continue;
			}
			int carry = 0;
			for (int j = 0; j < second.length; j++) {
				int next = (product[i + j] + (first[i] * second[j])) + carry;
				product[i + j] = next.remainder(10);
				carry = next ~/ 10;
			}
			for (int k = i + second.length; carry != 0; k++) {
				int next = product[k] + carry;
				product[k] = next.remainder(10);
				carry = next ~/ 10;
			}
		}
		return Decimal.rounded(product, scale, d1._negative != d2._negative);
	}

	static Decimal division(Decimal d1, Decimal d2) {
		return Decimal.divide(d1, d2);
	}

	static Decimal divide(Decimal d1, Decimal d2) {
		Int32List divisor = Decimal.digits(d2, 0);
		if (Decimal.length(divisor) == 0) {
			throw Exception("DivideByZeroException: Attempted to divide by zero.");
		}
		int scale = d1._scale - d2._scale;
		bool negative = d1._negative != d2._negative;
		List<Int32List?> remainder = List<Int32List?>.filled(1, null);
		Int32List quotient = Decimal.divideDigits(Decimal.digits(d1, 0), divisor, remainder);
		bool unscale = false;
		while (true) {
			int power;
			if (Decimal.length(remainder[0]!) == 0) {
				if (scale >= 0) {
					break;
				}
				power = ((-scale) < 9) ? (-scale) : 9;
			} else {
				unscale = true;
				power = (scale == 28) ? 0 : Decimal.searchScale(quotient, scale);
				if (power == 0) {
					Int32List twice = Decimal.sumDigits(remainder[0]!, remainder[0]!);
					int order = Decimal.compareDigits(twice, divisor);
					if ((order > 0) || ((order == 0) && ((quotient[0].remainder(2)) == 1))) {
						quotient = Decimal.incremented(quotient, 0);
						if (!Decimal.fitsIn(quotient, 0, "79228162514264337593543950335")) {
							quotient = Decimal.overflowUnscale(quotient, scale, true);
							scale--;
						}
					}
					break;
				}
				if (power < 0) {
					throw Exception("OverflowException: Value was either too large or too small for a Decimal.");
				}
			}
			scale += power;
			quotient = Decimal.scaled(quotient, power);
			if (!Decimal.fitsIn(quotient, 0, "79228162514264337593543950335")) {
				throw Exception("OverflowException: Value was either too large or too small for a Decimal.");
			}
			List<Int32List?> rest = List<Int32List?>.filled(1, null);
			Int32List more = Decimal.divideDigits(Decimal.scaled(remainder[0]!, power), divisor, rest);
			remainder[0] = rest[0]!;
			quotient = Decimal.sumDigits(quotient, more);
			if (!Decimal.fitsIn(quotient, 0, "79228162514264337593543950335")) {
				quotient = Decimal.overflowUnscale(quotient, scale, Decimal.length(remainder[0]!) != 0);
				scale--;
				break;
			}
		}
		int from = 0;
		if (unscale) {
			while ((scale > 0) && (Decimal.digitAt(quotient, from) == 0)) {
				from++;
				scale--;
			}
		}
		return Decimal.make(quotient, from, scale, negative);
	}

	static Decimal unaryNegation(Decimal d) {
		return Decimal.ofIntIntIntIntIntBool(d._part0, d._part1, d._part2, d._part3, d._scale, !d._negative);
	}

	static Decimal unaryPlus(Decimal d) {
		return d;
	}

	static Decimal negate(Decimal d) {
		return Decimal.unaryNegation(d);
	}

	static bool equality(Decimal d1, Decimal d2) {
		return Decimal.compare(d1, d2) == 0;
	}

	static bool inequality(Decimal d1, Decimal d2) {
		return Decimal.compare(d1, d2) != 0;
	}

	static bool lessThan(Decimal d1, Decimal d2) {
		return Decimal.compare(d1, d2) < 0;
	}

	static bool lessThanOrEqual(Decimal d1, Decimal d2) {
		return Decimal.compare(d1, d2) <= 0;
	}

	static bool greaterThan(Decimal d1, Decimal d2) {
		return Decimal.compare(d1, d2) > 0;
	}

	static bool greaterThanOrEqual(Decimal d1, Decimal d2) {
		return Decimal.compare(d1, d2) >= 0;
	}

	static Decimal roundDecimal(Decimal d) {
		return Decimal.roundIn(d, 0, 0);
	}

	static Decimal roundDecimalInt(Decimal d, int decimals) {
		return Decimal.roundIn(d, decimals, 0);
	}

	static Decimal roundIn(Decimal d, int decimals, int mode) {
		if ((decimals < 0) || (decimals > 28)) {
			throw ArgumentError("ArgumentOutOfRangeException: decimals");
		}
		if ((mode < 0) || (mode > 4)) {
			throw ArgumentError("The value '${mode}' is not valid for this usage of the type MidpointRounding.");
		}
		int drop = d._scale - decimals;
		if (drop <= 0) {
			return d;
		}
		Int32List digits = Decimal.digits(d, 0);
		if (Decimal.roundsUp(digits, drop, mode, d._negative)) {
			digits = Decimal.incremented(digits, drop);
		}
		return Decimal.make(digits, drop, decimals, d._negative);
	}

	static Decimal truncate(Decimal d) {
		return Decimal.roundIn(d, 0, 2);
	}

	static Decimal floor(Decimal d) {
		return Decimal.roundIn(d, 0, 3);
	}

	static Decimal ceiling(Decimal d) {
		return Decimal.roundIn(d, 0, 4);
	}

	static int toInt64(Decimal d) {
		Int32List digits = Decimal.digits(d, 0);
		if (!Decimal.fitsIn(digits, d._scale, d._negative ? "9223372036854775808" : "9223372036854775807")) {
			throw Exception("OverflowException: Value was either too large or too small for an Int64.");
		}
		int value = 0;
		for (int i = digits.length - 1; i >= d._scale; i--) {
			value = (value * 10) - (digits[i]);
		}
		return d._negative ? value : (-value);
	}

	static int toInt32(Decimal d) {
		Int32List digits = Decimal.digits(d, 0);
		if (!Decimal.fitsIn(digits, d._scale, d._negative ? "2147483648" : "2147483647")) {
			throw Exception("OverflowException: Value was either too large or too small for an Int32.");
		}
		int value = 0;
		for (int i = digits.length - 1; i >= d._scale; i--) {
			value = (value * 10) - digits[i];
		}
		return d._negative ? value : (-value);
	}

	String toUtf16String() {
		Int32List digits = Decimal.digits(this, 0);
		int length = Decimal.length(digits);
		int count = (length > this._scale) ? length : (this._scale + 1);
		StringBuffer text = StringBuffer();
		if (this._negative && (length > 0)) {
			(text..writeCharCode(45));
		}
		for (int i = count - 1; i >= 0; i--) {
			(text..writeCharCode((48 + Decimal.digitAt(digits, i)) & 0xFFFF));
			if ((i == this._scale) && (i > 0)) {
				(text..writeCharCode(46));
			}
		}
		return text.toString();
	}

	String toStringPlaces(int least, int most) {
		Int32List digits = Decimal.digits(this, 0);
		int scale = this._scale;
		int from = 0;
		if (scale > most) {
			from = scale - most;
			if (digits[from - 1] >= 5) {
				digits = Decimal.incremented(digits, from);
			}
			scale = most;
		}
		int places = (scale > least) ? scale : least;
		while ((places > least) && (Decimal.place(digits, from, scale, places) == 0)) {
			places--;
		}
		int length = Decimal.length(digits);
		StringBuffer text = StringBuffer();
		if (this._negative && (length > from)) {
			(text..writeCharCode(45));
		}
		int units = from + scale;
		for (int i = ((length - 1) > units) ? (length - 1) : units; i >= units; i--) {
			(text..writeCharCode((48 + Decimal.digitAt(digits, i)) & 0xFFFF));
		}
		if (places > 0) {
			(text..writeCharCode(46));
		}
		for (int place = 1; place <= places; place++) {
			(text..writeCharCode((48 + Decimal.place(digits, from, scale, place)) & 0xFFFF));
		}
		return text.toString();
	}

	static Decimal parseStringInt(String s, int styles) {
		if (s == null) {
			throw ArgumentError("ArgumentNullException: s");
		}
		return Decimal.parseCharSpanInt(chars(s), 0, s.length, styles);
	}

	static Decimal parseCharSpanInt(Uint16List s_a, int s_o, int s_n, int styles) {
		List<Decimal?> parsed = List<Decimal?>.filled(1, null);
		int outcome = Decimal.scan(s_a, s_o, s_n, styles, parsed);
		if (outcome == 1) {
			throw FormatException("The input string '${String.fromCharCodes(s_a, s_o, s_o + s_n)}' was not in a correct format.");
		}
		if (outcome == 2) {
			throw Exception("OverflowException: Value was either too large or too small for a Decimal.");
		}
		return parsed[0]!;
	}

	static bool tryParseStringIntOutDecimal(String? s, int styles, List<Decimal?> result) {
		if (s == null) {
			result[0] = Decimal.zero;
			return false;
		}
		return Decimal.tryParseCharSpanIntOutDecimal(chars(s!), 0, s!.length, styles, result);
	}

	static bool tryParseCharSpanIntOutDecimal(Uint16List s_a, int s_o, int s_n, int styles, List<Decimal?> result) {
		List<Decimal?> parsed = List<Decimal?>.filled(1, null);
		if (Decimal.scan(s_a, s_o, s_n, styles, parsed) != 0) {
			result[0] = Decimal.zero;
			return false;
		}
		result[0] = parsed[0]!;
		return true;
	}

	static List<Decimal?> newArray(int count) {
		List<Decimal?> made = List<Decimal?>.filled(count, null);
		for (int i = 0; i < count; i++) {
			made[i] = Decimal.zero;
		}
		return made;
	}

	static bool isZero(Decimal d) {
		return (((d._part0 | d._part1) | d._part2) | d._part3) == 0;
	}

	static Int32List digits(Decimal d, int shift) {
		Int32List digits = Int32List(shift + 36);
		Int32List parts = Int32List.fromList([d._part0, d._part1, d._part2, d._part3]);
		for (int p = 0; p < 4; p++) {
			int part_ = parts[p];
			for (int i = 0; i < 9; i++) {
				digits[(shift + (p * 9)) + i] = part_.remainder(10);
				part_ = part_ ~/ 10;
			}
		}
		return digits;
	}

	static Decimal make(Int32List digits, int from, int scale, bool negative) {
		Int32List parts = Int32List(4);
		for (int p = 0; p < 4; p++) {
			int part_ = 0;
			for (int i = 8; i >= 0; i--) {
				part_ = (part_ * 10) + Decimal.digitAt(digits, (from + (p * 9)) + i);
			}
			parts[p] = part_;
		}
		return Decimal.ofIntIntIntIntIntBool(parts[0], parts[1], parts[2], parts[3], scale, negative);
	}

	static int place(Int32List digits, int from, int scale, int place) {
		return (place <= scale) ? Decimal.digitAt(digits, (from + scale) - place) : 0;
	}

	static int digitAt(Int32List digits, int at) {
		return ((at >= 0) && (at < digits.length)) ? digits[at] : 0;
	}

	static int length(Int32List digits) {
		int length = digits.length;
		while ((length > 0) && (digits[length - 1] == 0)) {
			length--;
		}
		return length;
	}

	static bool fitsIn(Int32List digits, int from, String bound) {
		int count = Decimal.length(digits) - from;
		if (count != bound.length) {
			return count < bound.length;
		}
		for (int i = 0; i < count; i++) {
			int digit = digits[((from + count) - 1) - i];
			int limit = bound.codeUnitAt(i) - 48;
			if (digit != limit) {
				return digit < limit;
			}
		}
		return true;
	}

	static int compareDigits(Int32List a, Int32List b) {
		int length = (a.length > b.length) ? a.length : b.length;
		for (int i = length - 1; i >= 0; i--) {
			int x = Decimal.digitAt(a, i);
			int y = Decimal.digitAt(b, i);
			if (x != y) {
				return (x < y) ? (-1) : 1;
			}
		}
		return 0;
	}

	static Int32List scaled(Int32List digits, int count) {
		Int32List scaled = Int32List(digits.length + count);
		for (int i = 0; i < digits.length; i++) {
			scaled[i + count] = digits[i];
		}
		return scaled;
	}

	static Int32List sumDigits(Int32List a, Int32List b) {
		int length = (a.length > b.length) ? a.length : b.length;
		Int32List sum = Int32List(length + 1);
		int carry = 0;
		for (int i = 0; i < length; i++) {
			int next = (Decimal.digitAt(a, i) + Decimal.digitAt(b, i)) + carry;
			sum[i] = next.remainder(10);
			carry = next ~/ 10;
		}
		sum[length] = carry;
		return sum;
	}

	static Int32List differenceDigits(Int32List a, Int32List b) {
		Int32List difference = Int32List(a.length);
		int borrow = 0;
		for (int i = 0; i < a.length; i++) {
			int next = (a[i] - Decimal.digitAt(b, i)) - borrow;
			borrow = (next < 0) ? 1 : 0;
			difference[i] = next + (borrow * 10);
		}
		return difference;
	}

	static Int32List incremented(Int32List digits, int at) {
		Int32List made = Int32List(((digits.length > at) ? digits.length : at) + 1);
		for (int i = 0; i < digits.length; i++) {
			made[i] = digits[i];
		}
		int place = at;
		while (made[place] == 9) {
			made[place] = 0;
			place++;
		}
		made[place]++;
		return made;
	}

	static Int32List divideDigits(Int32List dividend, Int32List divisor, List<Int32List?> remainder) {
		Int32List quotient = Int32List(dividend.length);
		Int32List rest = Int32List(Decimal.length(divisor) + 1);
		for (int i = Decimal.length(dividend) - 1; i >= 0; i--) {
			for (int j = rest.length - 1; j > 0; j--) {
				rest[j] = rest[j - 1];
			}
			rest[0] = dividend[i];
			int digit = 0;
			while (Decimal.compareDigits(rest, divisor) >= 0) {
				rest = Decimal.differenceDigits(rest, divisor);
				digit++;
			}
			quotient[i] = digit;
		}
		remainder[0] = rest;
		return quotient;
	}

	static bool roundsUp(Int32List digits, int drop, int mode, bool negative) {
		int first = Decimal.digitAt(digits, drop - 1);
		bool sticky = false;
		for (int i = 0; i < (drop - 1); i++) {
			if (Decimal.digitAt(digits, i) != 0) {
				sticky = true;
			}
		}
		bool inexact = (first != 0) || sticky;
		return (mode == 0) ? ((first > 5) || ((first == 5) && (sticky || ((Decimal.digitAt(digits, drop).remainder(2)) == 1)))) : ((mode == 1) ? (first >= 5) : ((mode == 3) ? (negative && inexact) : ((mode == 4) ? ((!negative) && inexact) : false)));
	}

	static Decimal rounded(Int32List digits, int scale, bool negative) {
		int drop = (scale > 28) ? (scale - 28) : 0;
		while (!Decimal.fitsIn(digits, drop, "79228162514264337593543950335")) {
			drop++;
		}
		if (drop > scale) {
			throw Exception("OverflowException: Value was either too large or too small for a Decimal.");
		}
		if (drop == 0) {
			return Decimal.make(digits, 0, scale, negative);
		}
		if (Decimal.roundsUp(digits, drop, 0, negative)) {
			digits = Decimal.incremented(digits, drop);
			if (!Decimal.fitsIn(digits, drop, "79228162514264337593543950335")) {
				if (drop == scale) {
					throw Exception("OverflowException: Value was either too large or too small for a Decimal.");
				}
				int first = digits[drop];
				drop++;
				if ((first > 5) || ((first == 5) && ((Decimal.digitAt(digits, drop).remainder(2)) == 1))) {
					digits = Decimal.incremented(digits, drop);
				}
			}
		}
		return Decimal.make(digits, drop, scale - drop, negative);
	}

	static Decimal sum(Decimal d1, Decimal d2, bool subtract) {
		bool negative2 = d2._negative != subtract;
		if (d1._scale != d2._scale) {
			bool firstSmaller = d1._scale < d2._scale;
			if (Decimal.isZero(firstSmaller ? d1 : d2)) {
				return firstSmaller ? (Decimal.ofIntIntIntIntIntBool(d2._part0, d2._part1, d2._part2, d2._part3, d2._scale, negative2)) : d1;
			}
		}
		int scale = (d1._scale > d2._scale) ? d1._scale : d2._scale;
		Int32List first = Decimal.digits(d1, scale - d1._scale);
		Int32List second = Decimal.digits(d2, scale - d2._scale);
		if (d1._negative == negative2) {
			return Decimal.rounded(Decimal.sumDigits(first, second), scale, d1._negative);
		}
		int order = Decimal.compareDigits(first, second);
		if ((order > 0) || ((order == 0) && (d1._scale <= d2._scale))) {
			return Decimal.rounded(Decimal.differenceDigits(first, second), scale, d1._negative);
		}
		return Decimal.rounded(Decimal.differenceDigits(second, first), scale, negative2);
	}

	static int searchScale(Int32List quotient, int scale) {
		if ((scale <= 19) && Decimal.fitsIn(Decimal.scaled(quotient, 9), 0, "79228162514264337593543950335")) {
			return 9;
		}
		int power = ((28 - scale) < 9) ? (28 - scale) : 8;
		while ((power > 0) && (!Decimal.fitsIn(Decimal.scaled(quotient, power), 0, "79228162514264337593543950335"))) {
			power--;
		}
		return ((power + scale) < 0) ? (-1) : power;
	}

	static Int32List overflowUnscale(Int32List quotient, int scale, bool sticky) {
		if (scale == 0) {
			throw Exception("OverflowException: Value was either too large or too small for a Decimal.");
		}
		int first = quotient[0];
		Int32List rest = Int32List(quotient.length - 1);
		for (int i = 0; i < rest.length; i++) {
			rest[i] = quotient[i + 1];
		}
		if ((first > 5) || ((first == 5) && (sticky || ((rest[0].remainder(2)) == 1)))) {
			rest = Decimal.incremented(rest, 0);
		}
		return rest;
	}

	static bool isWhite(int c) {
		return (c == 32) || ((c >= 9) && (c <= 13));
	}

	static int scan(Uint16List s_a, int s_o, int s_n, int styles, List<Decimal?> parsed) {
		int at = 0;
		int end = s_n;
		bool signed = false;
		bool negative = false;
		while (at < end) {
			int c = s_a[s_o + at];
			if ((Decimal.isWhite(c) && ((styles & 1) != 0)) && (!signed)) {
				at++;
			} else if ((((styles & 4) != 0) && (!signed)) && ((c == 43) || (c == 45))) {
				signed = true;
				negative = c == 45;
				at++;
			} else {
				break;
			}
		}
		StringBuffer digits = StringBuffer();
		int count = 0;
		int exponent = 0;
		bool anyDigit = false;
		bool point = false;
		while (at < end) {
			int c = s_a[s_o + at];
			if ((c >= 48) && (c <= 57)) {
				anyDigit = true;
				if ((c != 48) || (count > 0)) {
					(digits..writeCharCode(c));
					count++;
					if (!point) {
						exponent++;
					}
				} else if (point) {
					exponent--;
				}
			} else if ((((styles & 32) != 0) && (!point)) && (c == 46)) {
				point = true;
			} else {
				break;
			}
			at++;
		}
		if (!anyDigit) {
			return 1;
		}
		if ((styles & 2) != 0) {
			while ((at < end) && Decimal.isWhite(s_a[s_o + at])) {
				at++;
			}
		}
		while ((at < end) && (s_a[s_o + at] == 0)) {
			at++;
		}
		if (at < end) {
			return 1;
		}
		return Decimal.toDecimal(digits.toString(), exponent, negative, parsed);
	}

	static int toDecimal(String digits, int exponent, bool negative, List<Decimal?> parsed) {
		if (digits.length == 0) {
			int places = ((-exponent) < 0) ? 0 : (((-exponent) > 28) ? 28 : (-exponent));
			parsed[0] = Decimal.ofIntIntIntIntIntBool(0, 0, 0, 0, places, negative);
			return 0;
		}
		int e = exponent;
		Int32List value = Int32List("79228162514264337593543950335".length + 1);
		int at = 0;
		while ((e > 0) || ((at < digits.length) && (e > (-28)))) {
			int next = (at < digits.length) ? (digits.codeUnitAt(at) - 48) : 0;
			Int32List appended = Decimal.scaled(value, 1);
			appended[0] = next;
			if (!Decimal.fitsIn(appended, 0, "79228162514264337593543950335")) {
				break;
			}
			value = appended;
			if (at < digits.length) {
				at++;
			}
			e--;
		}
		int c = (at < digits.length) ? (digits.codeUnitAt(at) - 48) : 0;
		if (c >= 5) {
			bool tie = (c == 5) && ((value[0].remainder(2)) == 0);
			for (int i = at + 1; tie && (i < digits.length); i++) {
				if (digits.codeUnitAt(i) != 48) {
					tie = false;
				}
			}
			if (!tie) {
				value = Decimal.incremented(value, 0);
				if (!Decimal.fitsIn(value, 0, "79228162514264337593543950335")) {
					value = Int32List.fromList([4, 3, 0, 5, 9, 3, 4, 5, 3, 9, 5, 7, 3, 3, 4, 6, 2, 4, 1, 5, 2, 6, 1, 8, 2, 2, 9, 7]);
					e++;
				}
			}
		}
		if (e > 0) {
			return 2;
		}
		parsed[0] = (e <= (-29)) ? (Decimal.ofIntIntIntIntIntBool(0, 0, 0, 0, 28, negative)) : Decimal.make(value, 0, -e, negative);
		return 0;
	}
}
