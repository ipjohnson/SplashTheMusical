// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class OpenApiDetector {

	static bool isSpec(Uint16List text_a, int text_o, int text_n, bool allowMarker) {
		int at = OpenApiDetector.skipYamlSpace(text_a, text_o, text_n, 0);
		if ((at < text_n) && (text_a[text_o + at] == 123)) {
			return OpenApiDetector.hasJsonKey(text_a, text_o, text_n, at);
		}
		if (OpenApiDetector.isMarker(text_a, text_o, text_n, at)) {
			if (!allowMarker) {
				return false;
			}
			at = OpenApiDetector.skipYamlSpace(text_a, text_o, text_n, at + 3);
		}
		return OpenApiDetector.isYamlKey(text_a, text_o, text_n, at);
	}

	static bool startsWithMarker(Uint16List text_a, int text_o, int text_n) {
		int at = OpenApiDetector.skipYamlSpace(text_a, text_o, text_n, 0);
		return OpenApiDetector.isMarker(text_a, text_o, text_n, at) && OpenApiDetector.isYamlKey(text_a, text_o, text_n, OpenApiDetector.skipYamlSpace(text_a, text_o, text_n, at + 3));
	}

	static bool hasFrontMatter(Uint16List before_a, int before_o, int before_n) {
		int t13120_p = CharSpan.trimStartCharSpan(before_a, before_o, before_n);
		int t13121_o = t13120_p ~/ 67108864;
		int t13122_n = t13120_p % 67108864;
		return CharSpan.startsWithCharSpanCharSpan(before_a, t13121_o, t13122_n, chars("---"), 0, 3);
	}

	static int skipYamlSpace(Uint16List text_a, int text_o, int text_n, int at) {
		while (at < text_n) {
			int c = text_a[text_o + at];
			if (((((c == 32) || (c == 9)) || (c == 13)) || (c == 10)) || (c == 65279)) {
				at++;
			} else if (c == 35) {
				int t13123_p;
				while ((at < text_n) && ((!((t13123_p = text_a[text_o + at]) == 13)) && (!(t13123_p == 10)))) {
					at++;
				}
			} else {
				break;
			}
		}
		return at;
	}

	static bool isMarker(Uint16List text_a, int text_o, int text_n, int at) {
		int t13124_p = 0;
		return CharSpan.startsWithCharSpanCharSpan(text_a, text_o + at, text_n - at, chars("---"), 0, 3) && (((at + 3) == text_n) || (((((t13124_p = text_a[text_o + (at + 3)]) == 32) || (t13124_p == 9)) || (t13124_p == 13)) || (t13124_p == 10)));
	}

	static bool isYamlKey(Uint16List text_a, int text_o, int text_n, int at) {
		Uint16List rest_a = text_a;
		int rest_o = text_o + at;
		int rest_n = text_n - at;
		int length;
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("openapi"), 0, 7)) {
			length = "openapi".length;
		} else {
			int t13125_p = 0;
			if ((((rest_n > ("openapi".length + 1)) && (((t13125_p = rest_a[rest_o]) == 34) || (t13125_p == 39))) && CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o + 1, rest_n - 1, chars("openapi"), 0, 7)) && (rest_a[rest_o + ("openapi".length + 1)] == rest_a[rest_o])) {
				length = "openapi".length + 2;
			} else {
				return false;
			}
		}
		int t13126_p;
		while ((length < rest_n) && (((t13126_p = rest_a[rest_o + length]) == 32) || (t13126_p == 9))) {
			length++;
		}
		int t13127_p = 0;
		return ((length < rest_n) && (rest_a[rest_o + length] == 58)) && (((length + 1) == rest_n) || (((((t13127_p = rest_a[rest_o + (length + 1)]) == 32) || (t13127_p == 9)) || (t13127_p == 13)) || (t13127_p == 10)));
	}

	static bool hasJsonKey(Uint16List text_a, int text_o, int text_n, int at) {
		at++;
		while (true) {
			at = OpenApiDetector.skipJsonSpace(text_a, text_o, text_n, at);
			if ((at >= text_n) || (text_a[text_o + at] != 34)) {
				return false;
			}
			int keyStart = at + 1;
			at = OpenApiDetector.skipString(text_a, text_o, text_n, at);
			if (at < 0) {
				return false;
			}
			if (CharSpan.sequenceEqual(text_a, text_o + keyStart, (at - 1) - keyStart, chars("openapi"), 0, 7)) {
				return true;
			}
			at = OpenApiDetector.skipJsonSpace(text_a, text_o, text_n, at);
			if ((at >= text_n) || (text_a[text_o + at] != 58)) {
				return false;
			}
			at = OpenApiDetector.skipValue(text_a, text_o, text_n, OpenApiDetector.skipJsonSpace(text_a, text_o, text_n, at + 1));
			if (at < 0) {
				return false;
			}
			at = OpenApiDetector.skipJsonSpace(text_a, text_o, text_n, at);
			if ((at >= text_n) || (text_a[text_o + at] != 44)) {
				return false;
			}
			at++;
		}
	}

	static int skipJsonSpace(Uint16List text_a, int text_o, int text_n, int at) {
		int t13128_p;
		while ((at < text_n) && (((((t13128_p = text_a[text_o + at]) == 32) || (t13128_p == 9)) || (t13128_p == 13)) || (t13128_p == 10))) {
			at++;
		}
		return at;
	}

	static int skipString(Uint16List text_a, int text_o, int text_n, int at) {
		at++;
		while (at < text_n) {
			int c = text_a[text_o + at];
			if (c == 92) {
				at += 2;
			} else if (c == 34) {
				return at + 1;
			} else {
				at++;
			}
		}
		return -1;
	}

	static int skipValue(Uint16List text_a, int text_o, int text_n, int at) {
		if (at >= text_n) {
			return -1;
		}
		if (text_a[text_o + at] == 34) {
			return OpenApiDetector.skipString(text_a, text_o, text_n, at);
		}
		int t13129_p;
		if (((t13129_p = text_a[text_o + at]) == 123) || (t13129_p == 91)) {
			int depth = 0;
			while (at < text_n) {
				int c = text_a[text_o + at];
				if (c == 34) {
					at = OpenApiDetector.skipString(text_a, text_o, text_n, at);
					if (at < 0) {
						return -1;
					}
					continue;
				}
				if ((c == 123) || (c == 91)) {
					depth++;
				} else if (((c == 125) || (c == 93)) && ((--depth) == 0)) {
					return at + 1;
				}
				at++;
			}
			return -1;
		}
		int start = at;
		int t13130_p;
		while ((at < text_n) && (!((((((((t13130_p = text_a[text_o + at]) == 44) || (t13130_p == 125)) || (t13130_p == 93)) || (t13130_p == 32)) || (t13130_p == 9)) || (t13130_p == 13)) || (t13130_p == 10)))) {
			at++;
		}
		return (at > start) ? at : (-1);
	}
}
