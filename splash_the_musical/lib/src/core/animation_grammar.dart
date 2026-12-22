// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class AnimationGrammar {

	static bool tryDuration(Uint16List text_a, int text_o, int text_n, List<TimeSpan?> duration) {
		duration[0] = TimeSpan();
		Decimal perUnit = Decimal();
		if (CharSpan.endsWithCharSpanCharSpan(text_a, text_o, text_n, chars("ms"), 0, 2)) {
			perUnit = Decimal.ofIntIntIntIntIntBool(10000, 0, 0, 0, 0, false);
			int t3143_o = text_o;
			int t3144_n = text_n - 2;
			text_a = text_a;
			text_o = t3143_o;
			text_n = t3144_n;
		} else if (CharSpan.endsWithCharSpanChar(text_a, text_o, text_n, 115)) {
			perUnit = Decimal.ofIntIntIntIntIntBool(10000000, 0, 0, 0, 0, false);
			int t3145_o = text_o;
			int t3146_n = text_n - 1;
			text_a = text_a;
			text_o = t3145_o;
			text_n = t3146_n;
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
		Uint16List t3147_a = chars(text);
		int t3148_p = CharSpan.trimCharSpan(t3147_a, 0, text.length);
		int t3149_o = t3148_p ~/ 67108864;
		int t3150_n = t3148_p % 67108864;
		Uint16List span_a = t3147_a;
		int span_o = t3149_o;
		int span_n = t3150_n;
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
				int t3151_o = rest_o + "begin".length;
				int t3152_n = rest_n - "begin".length;
				rest_a = rest_a;
				rest_o = t3151_o;
				rest_n = t3152_n;
			} else if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("end"), 0, 3)) {
				end = true;
				int t3153_o = rest_o + "end".length;
				int t3154_n = rest_n - "end".length;
				rest_a = rest_a;
				rest_o = t3153_o;
				rest_n = t3154_n;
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
		int t3155_p = CharSpan.trimCharSpanCharSpan(text_a, text_o, text_n, chars(" \t"), 0, 2);
		int t3156_o = t3155_p ~/ 67108864;
		int t3157_n = t3155_p % 67108864;
		int t3158_o = t3156_o;
		int t3159_n = t3157_n;
		text_a = text_a;
		text_o = t3158_o;
		text_n = t3159_n;
		if (text_n == 0) {
			return true;
		}
		bool negative = text_a[text_o] == 45;
		if ((!negative) && (text_a[text_o] != 43)) {
			return false;
		}
		List<TimeSpan?> duration = List<TimeSpan?>.filled(1, null);
		int t3160_p = CharSpan.trimStartCharSpanCharSpan(text_a, text_o + 1, text_n - 1, chars(" \t"), 0, 2);
		int t3161_o = t3160_p ~/ 67108864;
		int t3162_n = t3160_p % 67108864;
		if (!AnimationGrammar.tryDuration(text_a, t3161_o, t3162_n, duration)) {
			return false;
		}
		offset[0] = negative ? TimeSpan.unaryNegation(duration[0]!) : duration[0]!;
		return true;
	}

	static bool tryEase(String text, List<AnimationEase?> ease) {
		ease[0] = AnimationEase.linear;
		String t3163_s = StringTrim.trimString(text);
		if (t3163_s == "linear") {
			return true;
		} else if (t3163_s == "ease") {
			ease[0] = AnimationEase.ease;
			return true;
		} else if (t3163_s == "ease-in") {
			ease[0] = AnimationEase.easeIn;
			return true;
		} else if (t3163_s == "ease-out") {
			ease[0] = AnimationEase.easeOut;
			return true;
		} else if (t3163_s == "ease-in-out") {
			ease[0] = AnimationEase.easeInOut;
			return true;
		}
		Uint16List t3164_a = chars(text);
		int t3165_p = CharSpan.trimCharSpan(t3164_a, 0, text.length);
		int t3166_o = t3165_p ~/ 67108864;
		int t3167_n = t3165_p % 67108864;
		Uint16List span_a = t3164_a;
		int span_o = t3166_o;
		int span_n = t3167_n;
		if ((!CharSpan.startsWithCharSpanCharSpan(span_a, span_o, span_n, chars("cubic-bezier("), 0, 13)) || (!CharSpan.endsWithCharSpanChar(span_a, span_o, span_n, 41))) {
			return false;
		}
		int t3168_o = span_o + "cubic-bezier(".length;
		int t3169_n = (span_n - 1) - "cubic-bezier(".length;
		span_a = span_a;
		span_o = t3168_o;
		span_n = t3169_n;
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
				int t3170_p = CharSpan.trimCharSpanCharSpan(span_a, span_o, (comma < 0) ? span_n : comma, chars(" \t"), 0, 2);
				int t3171_o = t3170_p ~/ 67108864;
				int t3172_n = t3170_p % 67108864;
				Uint16List part__a = span_a;
				int part__o = t3171_o;
				int part__n = t3172_n;
				int t3173_b = values_o + i;
				Float64List t3174_r = Float64List(1);
				t3174_r[0] = values_a[t3173_b];
				bool t3175_v;
				try {
					t3175_v = AnimationGrammar.tryNumber(part__a, part__o, part__n, t3174_r);
				} finally {
					values_a[t3173_b] = t3174_r[0];
				}
				if (!t3175_v) {
					return false;
				}
				int t3177_o = (comma < 0) ? 0 : (span_o + (comma + 1));
				int t3178_n = (comma < 0) ? 0 : (span_n - (comma + 1));
				span_a = (comma < 0) ? emptyU16 : span_a;
				span_o = t3177_o;
				span_n = t3178_n;
			}
			double t3179_p;
			double t3180_p = 0.0;
			if ((((t3179_p = values_a[values_o]) < 0.0) || (t3179_p > 1.0)) || (((t3180_p = values_a[values_o + 2]) < 0.0) || (t3180_p > 1.0))) {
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
			int t3181_p;
			if (((t3181_p = digits_n) == 0) || (t3181_p > 6)) {
				return false;
			}
			Uint16List t3182_a = digits_a;
			int t3183_o = digits_o;
			int t3184_n = digits_n;
			for (int t3185_i = 0; t3185_i < t3184_n; t3185_i++) {
				int c = t3182_a[t3183_o + t3185_i];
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
		Uint16List t3186_a = chars(text);
		int t3187_p = CharSpan.trimCharSpan(t3186_a, 0, text.length);
		int t3188_o = t3187_p ~/ 67108864;
		int t3189_n = t3187_p % 67108864;
		Uint16List span_a = t3186_a;
		int span_o = t3188_o;
		int span_n = t3189_n;
		int slash = SpanIndexOf.indexOfCharSpanChar(span_a, span_o, span_n, 47);
		bool t3193_b = slash > 0;
		if (t3193_b) {
			int t3190_p = CharSpan.trimEndCharSpan(span_a, span_o, slash);
			int t3191_o = t3190_p ~/ 67108864;
			int t3192_n = t3190_p % 67108864;
			t3193_b = whole(span_a, t3191_o, t3192_n, filled);
		}
		bool t3197_b = t3193_b;
		if (t3197_b) {
			int t3194_p = CharSpan.trimStartCharSpan(span_a, span_o + (slash + 1), span_n - (slash + 1));
			int t3195_o = t3194_p ~/ 67108864;
			int t3196_n = t3194_p % 67108864;
			t3197_b = whole(span_a, t3195_o, t3196_n, slots);
		}
		return t3197_b;
	}

	static String seconds(TimeSpan time) {
		return "${DoubleFormat.places(time.totalSeconds, 3)}s";
	}

	static String exactSeconds(TimeSpan time) {
		return "${Decimal.division(Decimal.ofLong(time.ticks), Decimal.ofIntIntIntIntIntBool(10000000, 0, 0, 0, 0, false)).toStringPlaces(0, 7)}s";
	}
}
