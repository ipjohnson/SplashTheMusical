// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class AnimationGrammar {

	static bool tryDuration(Uint16List text_a, int text_o, int text_n, List<TimeSpan?> duration) {
		duration[0] = TimeSpan();
		Decimal perUnit = Decimal();
		if (CharSpan.endsWithCharSpanCharSpan(text_a, text_o, text_n, chars("ms"), 0, 2)) {
			perUnit = Decimal.ofIntIntIntIntIntBool(10000, 0, 0, 0, 0, false);
			int t3144_o = text_o;
			int t3145_n = text_n - 2;
			text_a = text_a;
			text_o = t3144_o;
			text_n = t3145_n;
		} else if (CharSpan.endsWithCharSpanChar(text_a, text_o, text_n, 115)) {
			perUnit = Decimal.ofIntIntIntIntIntBool(10000000, 0, 0, 0, 0, false);
			int t3146_o = text_o;
			int t3147_n = text_n - 1;
			text_a = text_a;
			text_o = t3146_o;
			text_n = t3147_n;
		} else {
			return false;
		}
		int digits = 0;
		while ((digits < text_n) && CharIsAscii.isAsciiDigit(text_a[text_o + digits])) {
			digits++;
		}
		if ((digits == 0) || (digits > 15)) {
			return false;
		}
		if (digits < text_n) {
			if ((text_a[text_o + digits] != 46) || ((digits + 1) == text_n)) {
				return false;
			}
			for (int i = digits + 1; i < text_n; i++) {
				if (!CharIsAscii.isAsciiDigit(text_a[text_o + i])) {
					return false;
				}
			}
		}
		List<Decimal?> value = List<Decimal?>.filled(1, null);
		if (!Decimal.tryParseCharSpanIntOutDecimal(text_a, text_o, text_n, 32, value)) {
			return false;
		}
		Decimal ticks = Decimal.roundIn(Decimal.multiply(value[0]!, perUnit), 0, 1);
		if (Decimal.greaterThan(ticks, Decimal.ofLong(TimeSpan.maxValue.ticks))) {
			return false;
		}
		duration[0] = TimeSpan.fromTicks(Decimal.toInt64(ticks));
		return true;
	}

	static bool tryTime(String text, List<AnimationTime?> time) {
		time[0] = AnimationTime();
		Uint16List t3148_a = chars(text);
		int t3149_p = CharSpan.trimCharSpan(t3148_a, 0, text.length);
		int t3150_o = t3149_p ~/ 67108864;
		int t3151_n = t3149_p % 67108864;
		Uint16List span_a = t3148_a;
		int span_o = t3150_o;
		int span_n = t3151_n;
		List<TimeSpan?> absolute = List<TimeSpan?>.filled(1, null);
		if (AnimationGrammar.tryDuration(span_a, span_o, span_n, absolute)) {
			time[0] = AnimationTime.ofStringBoolTimeSpan(null, false, absolute[0]!);
			return true;
		}
		for (int dot = CharSpan.lastIndexOfCharSpanChar(span_a, span_o, span_n, 46); dot > 0; dot = CharSpan.lastIndexOfCharSpanChar(span_a, span_o, dot, 46)) {
			Uint16List rest_a = span_a;
			int rest_o = span_o + (dot + 1);
			int rest_n = span_n - (dot + 1);
			bool end;
			if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("begin"), 0, 5)) {
				end = false;
				int t3152_o = rest_o + "begin".length;
				int t3153_n = rest_n - "begin".length;
				rest_a = rest_a;
				rest_o = t3152_o;
				rest_n = t3153_n;
			} else if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("end"), 0, 3)) {
				end = true;
				int t3154_o = rest_o + "end".length;
				int t3155_n = rest_n - "end".length;
				rest_a = rest_a;
				rest_o = t3154_o;
				rest_n = t3155_n;
			} else {
				continue;
			}
			Uint16List name_a = span_a;
			int name_o = span_o;
			int name_n = dot;
			List<TimeSpan?> offset = List<TimeSpan?>.filled(1, null);
			if (CharSpan.containsAnyCharSpanCharChar(name_a, name_o, name_n, 32, 9) || (!AnimationGrammar.tryOffset(rest_a, rest_o, rest_n, offset))) {
				continue;
			}
			time[0] = AnimationTime.ofStringBoolTimeSpan(String.fromCharCodes(name_a, name_o, name_o + name_n), end, offset[0]!);
			return true;
		}
		return false;
	}

	static bool tryOffset(Uint16List text_a, int text_o, int text_n, List<TimeSpan?> offset) {
		offset[0] = TimeSpan.zero;
		int t3156_p = CharSpan.trimCharSpanCharSpan(text_a, text_o, text_n, chars(" \t"), 0, 2);
		int t3157_o = t3156_p ~/ 67108864;
		int t3158_n = t3156_p % 67108864;
		int t3159_o = t3157_o;
		int t3160_n = t3158_n;
		text_a = text_a;
		text_o = t3159_o;
		text_n = t3160_n;
		if (text_n == 0) {
			return true;
		}
		bool negative = text_a[text_o] == 45;
		if ((!negative) && (text_a[text_o] != 43)) {
			return false;
		}
		List<TimeSpan?> duration = List<TimeSpan?>.filled(1, null);
		int t3161_p = CharSpan.trimStartCharSpanCharSpan(text_a, text_o + 1, text_n - 1, chars(" \t"), 0, 2);
		int t3162_o = t3161_p ~/ 67108864;
		int t3163_n = t3161_p % 67108864;
		if (!AnimationGrammar.tryDuration(text_a, t3162_o, t3163_n, duration)) {
			return false;
		}
		offset[0] = negative ? TimeSpan.unaryNegation(duration[0]!) : duration[0]!;
		return true;
	}

	static bool tryEase(String text, List<AnimationEase?> ease) {
		ease[0] = AnimationEase.linear;
		String t3164_s = StringTrim.trimString(text);
		if (t3164_s == "linear") {
			return true;
		} else if (t3164_s == "ease") {
			ease[0] = AnimationEase.ease;
			return true;
		} else if (t3164_s == "ease-in") {
			ease[0] = AnimationEase.easeIn;
			return true;
		} else if (t3164_s == "ease-out") {
			ease[0] = AnimationEase.easeOut;
			return true;
		} else if (t3164_s == "ease-in-out") {
			ease[0] = AnimationEase.easeInOut;
			return true;
		}
		Uint16List t3165_a = chars(text);
		int t3166_p = CharSpan.trimCharSpan(t3165_a, 0, text.length);
		int t3167_o = t3166_p ~/ 67108864;
		int t3168_n = t3166_p % 67108864;
		Uint16List span_a = t3165_a;
		int span_o = t3167_o;
		int span_n = t3168_n;
		if ((!CharSpan.startsWithCharSpanCharSpan(span_a, span_o, span_n, chars("cubic-bezier("), 0, 13)) || (!CharSpan.endsWithCharSpanChar(span_a, span_o, span_n, 41))) {
			return false;
		}
		int t3169_o = span_o + "cubic-bezier(".length;
		int t3170_n = (span_n - 1) - "cubic-bezier(".length;
		span_a = span_a;
		span_o = t3169_o;
		span_n = t3170_n;
		int values_n = 4;
		int values_o = stack.allocF64(values_n);
		Float64List values_a = stack.f64;
		final values_ma = values_a;
		final values_mo = values_o;
		try {
			for (int i = 0; i < 4; i++) {
				int comma = SpanIndexOf.indexOfCharSpanChar(span_a, span_o, span_n, 44);
				if ((comma < 0) != (i == 3)) {
					return false;
				}
				int t3171_p = CharSpan.trimCharSpanCharSpan(span_a, span_o, (comma < 0) ? span_n : comma, chars(" \t"), 0, 2);
				int t3172_o = t3171_p ~/ 67108864;
				int t3173_n = t3171_p % 67108864;
				Uint16List part__a = span_a;
				int part__o = t3172_o;
				int part__n = t3173_n;
				int t3174_b = values_o + i;
				Float64List t3175_r = Float64List(1);
				t3175_r[0] = values_a[t3174_b];
				bool t3176_v;
				try {
					t3176_v = AnimationGrammar.tryNumber(part__a, part__o, part__n, t3175_r);
				} finally {
					values_a[t3174_b] = t3175_r[0];
				}
				if (!t3176_v) {
					return false;
				}
				int t3178_o = (comma < 0) ? 0 : (span_o + (comma + 1));
				int t3179_n = (comma < 0) ? 0 : (span_n - (comma + 1));
				span_a = (comma < 0) ? emptyU16 : span_a;
				span_o = t3178_o;
				span_n = t3179_n;
			}
			double t3180_p;
			double t3181_p = 0.0;
			if ((((t3180_p = values_a[values_o]) < 0.0) || (t3180_p > 1.0)) || (((t3181_p = values_a[values_o + 2]) < 0.0) || (t3181_p > 1.0))) {
				return false;
			}
			ease[0] = AnimationEase.ofDoubleDoubleDoubleDouble(values_a[values_o], values_a[values_o + 1], values_a[values_o + 2], values_a[values_o + 3]);
			return true;
		} finally {
			stack.freeF64(values_ma, values_mo);
		}
	}

	static bool tryNumber(Uint16List text_a, int text_o, int text_n, Float64List value) {
		value[0] = 0.0;
		int start = CharSpan.startsWithCharSpanChar(text_a, text_o, text_n, 45) ? 1 : 0;
		int digits = start;
		while ((digits < text_n) && CharIsAscii.isAsciiDigit(text_a[text_o + digits])) {
			digits++;
		}
		if (digits == start) {
			return false;
		}
		if (digits < text_n) {
			if ((text_a[text_o + digits] != 46) || ((digits + 1) == text_n)) {
				return false;
			}
			for (int i = digits + 1; i < text_n; i++) {
				if (!CharIsAscii.isAsciiDigit(text_a[text_o + i])) {
					return false;
				}
			}
		}
		return (doubleTryParseSpan(text_a, text_o, text_n, 36, value)) && value[0].isFinite;
	}

	static bool tryColor(String text, List<String?> color) {
		String channel(double value) => NumberFormat.toHex(MathRound.roundIn(MathClamp.clampDoubleDoubleDouble(value, 0.0, 255.0), 0, 1).toInt(), 2, false);
		color[0] = "";
		String trimmed = StringTrim.trimString(text);
		if (trimmed == "inherit") {
			color[0] = "inherit";
			return true;
		}
		Float64List r = Float64List(1);
		Float64List g = Float64List(1);
		Float64List b = Float64List(1);
		Float64List a = Float64List(1);
		if (((trimmed.length == 0) || (CssDeclaration.fromThemeStringStringBool("fill", trimmed, false) == null)) || (!Khroma.tryRgba(trimmed, r, g, b, a))) {
			return false;
		}
		color[0] = (a[0] >= 1.0) ? "#${channel(r[0])}${channel(g[0])}${channel(b[0])}" : "#${channel(r[0])}${channel(g[0])}${channel(b[0])}${channel(a[0] * 255.0)}";
		return true;
	}

	static bool tryMeter(String text, Int32List filled, Int32List slots) {
		bool whole(Uint16List digits_a, int digits_o, int digits_n, Int32List value) {
			value[0] = 0;
			int t3182_p;
			if (((t3182_p = digits_n) == 0) || (t3182_p > 6)) {
				return false;
			}
			Uint16List t3183_a = digits_a;
			int t3184_o = digits_o;
			int t3185_n = digits_n;
			for (int t3186_i = 0; t3186_i < t3185_n; t3186_i++) {
				int c = t3183_a[t3184_o + t3186_i];
				{
					if (!CharIsAscii.isAsciiDigit(c)) {
						return false;
					}
					value[0] = (value[0] * 10) + (c - 48);
				}
			}
			return true;
		}
		filled[0] = 0;
		slots[0] = 0;
		Uint16List t3187_a = chars(text);
		int t3188_p = CharSpan.trimCharSpan(t3187_a, 0, text.length);
		int t3189_o = t3188_p ~/ 67108864;
		int t3190_n = t3188_p % 67108864;
		Uint16List span_a = t3187_a;
		int span_o = t3189_o;
		int span_n = t3190_n;
		int slash = SpanIndexOf.indexOfCharSpanChar(span_a, span_o, span_n, 47);
		bool t3194_b = slash > 0;
		if (t3194_b) {
			int t3191_p = CharSpan.trimEndCharSpan(span_a, span_o, slash);
			int t3192_o = t3191_p ~/ 67108864;
			int t3193_n = t3191_p % 67108864;
			t3194_b = whole(span_a, t3192_o, t3193_n, filled);
		}
		bool t3198_b = t3194_b;
		if (t3198_b) {
			int t3195_p = CharSpan.trimStartCharSpan(span_a, span_o + (slash + 1), span_n - (slash + 1));
			int t3196_o = t3195_p ~/ 67108864;
			int t3197_n = t3195_p % 67108864;
			t3198_b = whole(span_a, t3196_o, t3197_n, slots);
		}
		return t3198_b;
	}

	static String seconds(TimeSpan time) {
		return "${DoubleFormat.places(time.totalSeconds, 3)}s";
	}

	static String exactSeconds(TimeSpan time) {
		return "${Decimal.division(Decimal.ofLong(time.ticks), Decimal.ofIntIntIntIntIntBool(10000000, 0, 0, 0, 0, false)).toStringPlaces(0, 7)}s";
	}
}
