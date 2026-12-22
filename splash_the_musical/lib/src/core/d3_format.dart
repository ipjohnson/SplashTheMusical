// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class D3Format {
	static const int Minus = 8722;
	static const int Micro = 181;
	static const int InfinitySign = 8734;
	static final List<String?> Prefixes = D3Format.buildPrefixes();
	int _fill = 0;
	int _align = 0;
	int _sign = 0;
	bool _zero = false;
	double _width = 0.0;
	bool _comma = false;
	int _precision = 0;
	bool _trim = false;
	int _type = 0;
	late final String _prefix;
	late final String _suffix;
	bool _maybeSuffix = false;
	int _maxLength = 0;
	double _prefixExponent = double.nan;

	D3Format(D3FormatSpecifier specifier, int maxLength) {
		int fill = specifier.fill;
		int align = specifier.align;
		int sign = specifier.sign;
		int symbol = specifier.symbol;
		bool zero = specifier.zero;
		double width = specifier.width;
		bool comma = specifier.comma;
		double? precision = specifier.precision;
		bool trim = specifier.trim;
		int type = specifier.type;
		if (type == 110) {
			comma = true;
			type = 103;
		} else if (!D3Format.isType(type)) {
			precision = precision ?? 12.0;
			trim = true;
			type = 103;
		}
		if (zero || ((fill == 48) && (align == 61))) {
			zero = true;
			fill = 48;
			align = 61;
		}
		int t16199_p = 0;
		this._prefix = (symbol == 36) ? "\$" : (((symbol == 35) && (((((t16199_p = type) == 98) || (t16199_p == 111)) || (t16199_p == 120)) || (t16199_p == 88))) ? "0${String.fromCharCode(InvariantCase.toLowerInvariantChar(type))}" : "");
		int t16200_p = 0;
		this._suffix = (symbol == 36) ? "" : ((((t16200_p = type) == 37) || (t16200_p == 112)) ? "%" : "");
		int t16201_p;
		this._maybeSuffix = ((((((((t16201_p = type) == 100) || (t16201_p == 101)) || (t16201_p == 102)) || (t16201_p == 103)) || (t16201_p == 112)) || (t16201_p == 114)) || (t16201_p == 115)) || (t16201_p == 37);
		double? t16202_p;
		int t16203_p = 0;
		this._precision = ((t16202_p = precision) == null) ? 6 : ((((((t16203_p = type) == 103) || (t16203_p == 112)) || (t16203_p == 114)) || (t16203_p == 115)) ? (math.max(1.0, math.min(21.0, t16202_p!)).toInt()) : (math.max(0.0, math.min(20.0, t16202_p!)).toInt()));
		int t16204_d = fill;
		int t16205_d = align;
		int t16206_d = sign;
		bool t16207_d = zero;
		double t16208_d = width;
		bool t16209_d = comma;
		bool t16210_d = trim;
		int t16211_d = type;
		int t16212_d = maxLength;
		this._fill = t16204_d;
		this._align = t16205_d;
		this._sign = t16206_d;
		this._zero = t16207_d;
		this._width = t16208_d;
		this._comma = t16209_d;
		this._trim = t16210_d;
		this._type = t16211_d;
		this._maxLength = t16212_d;
	}

	static List<String?> buildPrefixes() {
		return <String?>["y", "z", "a", "f", "p", "n", String.fromCharCode(181), "m", "", "k", "M", "G", "T", "P", "E", "Z", "Y"];
	}

	static D3Format create(String specifier, int maxLength) {
		if (specifier == null) {
			throw ArgumentError("ArgumentNullException: specifier");
		}
		return D3Format(D3FormatSpecifier.parse(specifier) ?? (throw MermaidFormatException("invalid format: ${specifier}")), math.min(maxLength, 2147483647));
	}

	String format(double value) {
		String valuePrefix = this._prefix;
		String valueSuffix = this._suffix;
		String text;
		if (this._type == 99) {
			valueSuffix = "${JsNumber.toString_(value)}${valueSuffix}";
			text = "";
		} else {
			bool negative = (value < 0.0) || ((value == 0.0) && DoubleTests.isNegative(value));
			text = value.isNaN ? "NaN" : this.formatType(value.abs());
			if (this._trim) {
				text = D3Format.trim(text);
			}
			if ((negative && (D3Format.jsToNumber(text) == 0.0)) && (this._sign != 43)) {
				negative = false;
			}
			int t16213_p = 0;
			valuePrefix = "${negative ? ((this._sign == 40) ? "(" : String.fromCharCode(8722)) : ((((t16213_p = this._sign) == 45) || (t16213_p == 40)) ? "" : String.fromCharCode(this._sign))}${valuePrefix}";
			valueSuffix = "${(this._type == 115) ? D3Format.prefixOf(this._prefixExponent) : ""}${valueSuffix}${(negative && (this._sign == 40)) ? ")" : ""}";
			if (this._maybeSuffix) {
				for (int i = 0; i < text.length; i++) {
					if (!CharIsAscii.isAsciiDigit(text.codeUnitAt(i))) {
						valueSuffix = "${(text.codeUnitAt(i) == 46) ? ".${text.substring(i + 1, text.length)}" : text.substring(i, text.length)}${valueSuffix}";
						text = text.substring(0, i);
						break;
					}
				}
			}
		}
		if (this._comma && (!this._zero)) {
			text = D3Format.group(text, double.infinity);
		}
		int length = (valuePrefix.length + text.length) + valueSuffix.length;
		String padding = "";
		if ((length.toDouble()) < this._width) {
			double count = this._width - (length.toDouble());
			if (count > (this._maxLength.toDouble())) {
				throw MermaidResourceLimitException("MaxOutputLength", (count >= (9223372036854775807.toDouble())) ? 9223372036854775807 : (count.toInt()), this._maxLength, 0, 0);
			}
			padding = StringRepeat.repeat(this._fill, count.toInt());
		}
		if (this._comma && this._zero) {
			text = D3Format.group("${padding}${text}", (padding.length > 0) ? (this._width - (valueSuffix.length.toDouble())) : double.infinity);
			padding = "";
		}
		int t16214_s = this._align;
		if (t16214_s == 60) {
			return "${valuePrefix}${text}${valueSuffix}${padding}";
		} else if (t16214_s == 61) {
			return "${valuePrefix}${padding}${text}${valueSuffix}";
		} else if (t16214_s == 94) {
			int half = padding.length >> 1;
			return "${padding.substring(0, half)}${valuePrefix}${text}${valueSuffix}${padding.substring(half, padding.length)}";
		} else {
			return "${padding}${valuePrefix}${text}${valueSuffix}";
		}
	}

	static bool isType(int type) {
		return ((((((((((((type == 37) || (type == 98)) || (type == 99)) || (type == 100)) || (type == 101)) || (type == 102)) || (type == 103)) || (type == 111)) || (type == 112)) || (type == 114)) || (type == 115)) || (type == 88)) || (type == 120);
	}

	static String prefixOf(double exponent) {
		double index = 8.0 + (exponent / 3.0);
		return (((index >= 0.0) && (index < (D3Format.Prefixes.length.toDouble()))) && (index == index.floorToDouble())) ? D3Format.Prefixes[index.toInt()]! : "undefined";
	}

	String formatType(double x) {
		int t16215_s;
		return ((t16215_s = this._type) == 37) ? D3Format.toFixed(x * 100.0, this._precision) : ((t16215_s == 98) ? D3Format.radix(JsMath.round(x), 2) : ((t16215_s == 100) ? D3Format.formatDecimal(x) : ((t16215_s == 101) ? D3Format.toExponential(x, this._precision) : ((t16215_s == 102) ? D3Format.toFixed(x, this._precision) : ((t16215_s == 103) ? D3Format.toPrecision(x, this._precision) : ((t16215_s == 111) ? D3Format.radix(JsMath.round(x), 8) : ((t16215_s == 112) ? D3Format.formatRounded(x * 100.0, this._precision) : ((t16215_s == 114) ? D3Format.formatRounded(x, this._precision) : ((t16215_s == 115) ? this.formatPrefixAuto(x, this._precision) : ((t16215_s == 88) ? InvariantCase.toUpperInvariantString(D3Format.radix(JsMath.round(x), 16)) : D3Format.radix(JsMath.round(x), 16)))))))))));
	}

	static String group(String value, double width) {
		int i = value.length;
		List<String> parts = <String>[];
		double length = 0.0;
		double g = 3.0;
		while ((i > 0) && (g > 0.0)) {
			if (((length + g) + 1.0) > width) {
				g = math.max(1.0, width - length);
			}
			int start = i - (g.toInt());
			parts.add((start < 0) ? value.substring(0, i) : value.substring(start, i));
			i = start;
			length += g + 1.0;
			if (length > width) {
				break;
			}
			g = 3.0;
		}
		listReverse(parts);
		return StringJoin.joinCharIEnumerable(44, parts);
	}

	static String trim(String s) {
		int i0 = -1;
		int i1 = 0;
		for (int i = 1; i < s.length; i++) {
			int c = s.codeUnitAt(i);
			if (c == 46) {
				i0 = i1 = i;
			} else if (c == 48) {
				if (i0 == 0) {
					i0 = i;
				}
				i1 = i;
			} else {
				if ((c < 49) || (c > 57)) {
					break;
				}
				if (i0 > 0) {
					i0 = 0;
				}
			}
		}
		return (i0 > 0) ? "${s.substring(0, i0)}${s.substring(i1 + 1, s.length)}" : s;
	}

	static String formatDecimal(double x) {
		x = JsMath.round(x);
		if (x.abs() < 1E+21) {
			return JsNumber.toString_(x);
		}
		if (x.isInfinite) {
			return String.fromCharCode(8734);
		}
		(String, int) t16216_t = D3Format.shortest(x.abs());
		String? digits = t16216_t.$1;
		int exponent = t16216_t.$2;
		return "${(x < 0.0) ? "-" : ""}${digits!}${StringRepeat.repeat(48, (exponent + 1) - digits!.length)}";
	}

	static (String, int)? decimalParts(double x, int p) {
		if (!x.isFinite) {
			return null;
		}
		if (x == 0.0) {
			return (StringRepeat.repeat(48, math.max(1, p)), 0);
		}
		(String, int) t16217_t = (p > 0) ? D3Format.rounded(x.abs(), p) : D3Format.shortest(x.abs());
		String? digits = t16217_t.$1;
		int exponent = t16217_t.$2;
		return (digits!, exponent);
	}

	static String formatRounded(double x, int p) {
		(String, int)? t16218_p;
		if ((t16218_p = D3Format.decimalParts(x, p)) == null) {
			return JsNumber.toString_(x);
		}
		return (t16218_p!.$2 < 0) ? "0.${StringRepeat.repeat(48, (-t16218_p!.$2) - 1)}${t16218_p!.$1}" : ((t16218_p!.$1.length > (t16218_p!.$2 + 1)) ? "${t16218_p!.$1.substring(0, t16218_p!.$2 + 1)}.${t16218_p!.$1.substring(t16218_p!.$2 + 1, t16218_p!.$1.length)}" : "${t16218_p!.$1}${StringRepeat.repeat(48, (t16218_p!.$2 - t16218_p!.$1.length) + 1)}");
	}

	String formatPrefixAuto(double x, int p) {
		(String, int)? t16219_p;
		if ((t16219_p = D3Format.decimalParts(x, p)) == null) {
			return JsNumber.toString_(x);
		}
		this._prefixExponent = math.max(-8.0, math.min(8.0, ((t16219_p!.$2.toDouble()) / 3.0).floorToDouble())) * 3.0;
		int i = (t16219_p!.$2 - (this._prefixExponent.toInt())) + 1;
		int n = t16219_p!.$1.length;
		return (i == n) ? t16219_p!.$1 : ((i > n) ? "${t16219_p!.$1}${StringRepeat.repeat(48, i - n)}" : ((i > 0) ? "${t16219_p!.$1.substring(0, i)}.${t16219_p!.$1.substring(i, t16219_p!.$1.length)}" : "0.${StringRepeat.repeat(48, -i)}${D3Format.decimalParts(x, math.max(0, (p + i) - 1))!.$1}"));
	}

	static String toFixed(double x, int digits) {
		if (x.isNaN) {
			return "NaN";
		}
		if ((x.abs() >= 1E+21) || x.isInfinite) {
			return JsNumber.toString_(x);
		}
		String sign = (x < 0.0) ? "-" : "";
		(BigInt, BigInt) t16220_t = D3Format.exact(x.abs());
		BigInt numerator = t16220_t.$1;
		BigInt denominator = t16220_t.$2;
		String n = D3Format.roundDivide(numerator * (BigInt.from(10)).pow(digits), denominator).toString();
		if (digits == 0) {
			return "${sign}${n}";
		}
		n = StringPad.padLeftStringIntChar(n, digits + 1, 48);
		return "${sign}${n.substring(0, n.length - digits)}.${n.substring(n.length - digits, n.length)}";
	}

	static String toExponential(double x, int digits) {
		if (!x.isFinite) {
			return JsNumber.toString_(x);
		}
		String sign = (x < 0.0) ? "-" : "";
		(String, int) t16221_t = (x == 0.0) ? (StringRepeat.repeat(48, digits + 1), 0) : D3Format.rounded(x.abs(), digits + 1);
		String? n = t16221_t.$1;
		int e = t16221_t.$2;
		return "${sign}${D3Format.exponential(n!, e)}";
	}

	static String toPrecision(double x, int precision) {
		if (!x.isFinite) {
			return JsNumber.toString_(x);
		}
		String sign = (x < 0.0) ? "-" : "";
		(String, int) t16222_t = (x == 0.0) ? (StringRepeat.repeat(48, precision), 0) : D3Format.rounded(x.abs(), precision);
		String? n = t16222_t.$1;
		int e = t16222_t.$2;
		if ((e < (-6)) || (e >= precision)) {
			return "${sign}${D3Format.exponential(n!, e)}";
		}
		return "${sign}${(e == (precision - 1)) ? n! : ((e >= 0) ? "${n!.substring(0, e + 1)}.${n!.substring(e + 1, n!.length)}" : "0.${StringRepeat.repeat(48, -(e + 1))}${n!}")}";
	}

	static String exponential(String digits, int exponent) {
		return "${digits.substring(0, 1)}${(digits.length > 1) ? ".${digits.substring(1, digits.length)}" : ""}e${(exponent >= 0) ? "+" : "-"}${exponent.abs().toString()}";
	}

	static (String, int) rounded(double x, int count) {
		(BigInt, BigInt) t16223_t = D3Format.exact(x);
		BigInt numerator = t16223_t.$1;
		BigInt denominator = t16223_t.$2;
		int e = JsMath.log10(x).floorToDouble().toInt();
		BigInt low = (BigInt.from(10)).pow(count - 1);
		BigInt high = low * (BigInt.from(10));
		for (int attempt = 0; attempt < 4; attempt++) {
			int shift = (count - 1) - e;
			BigInt n = (shift >= 0) ? D3Format.roundDivide(numerator * (BigInt.from(10)).pow(shift), denominator) : D3Format.roundDivide(numerator, denominator * (BigInt.from(10)).pow(-shift));
			if (n >= high) {
				e++;
			} else if (n < low) {
				e--;
			} else {
				return (n.toString(), e);
			}
		}
		throw StateError("The exponent of ${JsNumber.toString_(x)} did not settle.");
	}

	static (String, int) shortest(double x) {
		String text = DoubleToString.format(x);
		int exponent = 0;
		int e = StringSearch.indexOfAny(text, Uint16List.fromList([69, 101]));
		if (e >= 0) {
			exponent = IntParse.parseCharSpanInt(chars(text), e + 1, text.length - (e + 1), 4);
			text = text.substring(0, e);
		}
		int point = text.indexOf(String.fromCharCode(46));
		String whole = (point < 0) ? text : text.substring(0, point);
		String all = (point < 0) ? text : "${whole}${text.substring(point + 1, text.length)}";
		int lead = 0;
		while ((lead < (all.length - 1)) && (all.codeUnitAt(lead) == 48)) {
			lead++;
		}
		String digits = StringTrim.trimEndStringChar(all.substring(lead, all.length), 48);
		return ((digits.length == 0) ? "0" : digits, ((whole.length - 1) - lead) + exponent);
	}

	static (BigInt, BigInt) exact(double x) {
		int bits = doubleToInt64Bits(x);
		int exponent = ((bits >> 52) & 2047).toSigned(32);
		int fraction = bits & 4503599627370495;
		if (exponent == 0) {
			exponent = 1;
		} else {
			fraction = fraction | 4503599627370496;
		}
		exponent -= 1075;
		return (exponent >= 0) ? (BigInt.from(fraction) << exponent, BigInt.one) : (BigInt.from(fraction), BigInt.one << (-exponent));
	}

	static BigInt roundDivide(BigInt numerator, BigInt denominator) {
		List<BigInt?> remainder = List<BigInt?>.filled(1, null);
		BigInt quotient = BigIntegerDivRem.divRem(numerator, denominator, remainder);
		return ((remainder[0]! * (BigInt.from(2))) >= denominator) ? (quotient + (BigInt.from(1))) : quotient;
	}

	static String radix(double x, int radix) {
		if (!x.isFinite) {
			return JsNumber.toString_(x);
		}
		(BigInt, BigInt) t16225_t = D3Format.exact(x);
		BigInt numerator = t16225_t.$1;
		BigInt denominator = t16225_t.$2;
		BigInt n = numerator ~/ denominator;
		if (n.sign == 0) {
			return "0";
		}
		StringBuffer text = StringBuffer();
		while (!(n.sign == 0)) {
			List<BigInt?> digit = List<BigInt?>.filled(1, null);
			n = BigIntegerDivRem.divRem(n, BigInt.from(radix), digit);
			StringBuilderMembers.insertStringBuilderIntChar(text, 0, "0123456789abcdef".codeUnitAt(digit[0]!.toInt()));
		}
		return text.toString();
	}

	static double jsToNumber(String text) {
		Float64List number = Float64List(1);
		return (doubleTryParse(text, 167, number)) ? number[0] : double.nan;
	}
}
