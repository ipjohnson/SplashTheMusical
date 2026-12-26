// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class StyleTextCheck {
	static final SearchValues Percentage = SearchValues(chars("0123456789."), 0, 11);

	static bool isAllowed(Uint16List css_v_a, int css_v_o, int css_v_n, String svgId) {
		List<Uint16List?> css_a = List<Uint16List?>.filled(1, null);
		Int32List css_o = Int32List(1);
		Int32List css_n = Int32List(1);
		css_a[0] = css_v_a;
		css_o[0] = css_v_o;
		css_n[0] = css_v_n;
		if (!CssText.isIdentifier(chars(svgId), 0, svgId.length)) {
			return false;
		}
		while (!(css_n[0] == 0)) {
			int open = SpanIndexOf.indexOfCharSpanChar(css_a[0]!, css_o[0], css_n[0], 123);
			if (open < 0) {
				return false;
			}
			Uint16List prelude_a = css_a[0]!;
			int prelude_o = css_o[0];
			int prelude_n = open;
			int t22216_o = css_o[0] + (open + 1);
			int t22217_n = css_n[0] - (open + 1);
			css_a[0] = css_a[0]!;
			css_o[0] = t22216_o;
			css_n[0] = t22217_n;
			if (CharSpan.startsWithCharSpanCharSpan(prelude_a, prelude_o, prelude_n, chars("@keyframes "), 0, 11)) {
				if ((!CssText.isIdentifier(prelude_a, prelude_o + "@keyframes ".length, prelude_n - "@keyframes ".length)) || (!StyleTextCheck.keyframes(css_a, css_o, css_n, svgId))) {
					return false;
				}
			} else if (CharSpan.sequenceEqual(prelude_a, prelude_o, prelude_n, chars("@media (prefers-reduced-motion: reduce)"), 0, 39) || CharSpan.sequenceEqual(prelude_a, prelude_o, prelude_n, chars("@media print"), 0, 12)) {
				if (!StyleTextCheck.styleRules(css_a, css_o, css_n, svgId)) {
					return false;
				}
			} else if ((!StyleTextCheck.selectors(prelude_a, prelude_o, prelude_n, svgId)) || (!StyleTextCheck.block(css_a, css_o, css_n, svgId))) {
				return false;
			}
		}
		return true;
	}

	static bool keyframes(List<Uint16List?> css_a, Int32List css_o, Int32List css_n, String svgId) {
		while (!(css_n[0] == 0)) {
			if (css_a[0]![css_o[0]] == 125) {
				int t22218_o = css_o[0] + 1;
				int t22219_n = css_n[0] - 1;
				css_a[0] = css_a[0]!;
				css_o[0] = t22218_o;
				css_n[0] = t22219_n;
				return true;
			}
			int open = SpanIndexOf.indexOfCharSpanChar(css_a[0]!, css_o[0], css_n[0], 123);
			if ((open < 0) || (!StyleTextCheck.isFrame(css_a[0]!, css_o[0], open))) {
				return false;
			}
			int t22220_o = css_o[0] + (open + 1);
			int t22221_n = css_n[0] - (open + 1);
			css_a[0] = css_a[0]!;
			css_o[0] = t22220_o;
			css_n[0] = t22221_n;
			if (!StyleTextCheck.block(css_a, css_o, css_n, svgId)) {
				return false;
			}
		}
		return false;
	}

	static bool styleRules(List<Uint16List?> css_a, Int32List css_o, Int32List css_n, String svgId) {
		while (!(css_n[0] == 0)) {
			if (css_a[0]![css_o[0]] == 125) {
				int t22222_o = css_o[0] + 1;
				int t22223_n = css_n[0] - 1;
				css_a[0] = css_a[0]!;
				css_o[0] = t22222_o;
				css_n[0] = t22223_n;
				return true;
			}
			int open = SpanIndexOf.indexOfCharSpanChar(css_a[0]!, css_o[0], css_n[0], 123);
			if ((open < 0) || (!StyleTextCheck.selectors(css_a[0]!, css_o[0], open, svgId))) {
				return false;
			}
			int t22224_o = css_o[0] + (open + 1);
			int t22225_n = css_n[0] - (open + 1);
			css_a[0] = css_a[0]!;
			css_o[0] = t22224_o;
			css_n[0] = t22225_n;
			if (!StyleTextCheck.block(css_a, css_o, css_n, svgId)) {
				return false;
			}
		}
		return false;
	}

	static bool isFrame(Uint16List frame_a, int frame_o, int frame_n) {
		return (CharSpan.isText(frame_a, frame_o, frame_n, "from") || CharSpan.isText(frame_a, frame_o, frame_n, "to")) || (((((frame_n > 1) && (frame_a[frame_o + (frame_n - 1)] == 37)) && (!SearchValues.containsAnyExcept(frame_a, frame_o, frame_n - 1, StyleTextCheck.Percentage))) && (CharSpan.countCharSpanChar(frame_a, frame_o, frame_n, 46) <= 1)) && (frame_a[frame_o] != 46));
	}

	static bool selectors(Uint16List prelude_a, int prelude_o, int prelude_n, String svgId) {
		Uint16List t22226_a = prelude_a;
		int t22227_o = prelude_o;
		int t22228_n = prelude_n;
		int t22229_c = 44;
		int t22230_s = 0;
		int t22231_e = CharSpan.splitEnd(t22226_a, t22227_o, t22228_n, t22230_s, t22229_c);
		for (; t22230_s <= t22228_n; t22230_s = t22231_e + 1, t22231_e = CharSpan.splitEnd(t22226_a, t22227_o, t22228_n, t22230_s, t22229_c)) {
			{
				Uint16List selector_a = prelude_a;
				int selector_o = prelude_o + t22230_s;
				int selector_n = t22231_e - t22230_s;
				if (((selector_n < (svgId.length + 1)) || (selector_a[selector_o] != 35)) || (!CharSpan.startsWithCharSpanCharSpan(selector_a, selector_o + 1, selector_n - 1, chars(svgId), 0, svgId.length))) {
					return false;
				}
				Uint16List rest_a = selector_a;
				int rest_o = selector_o + (svgId.length + 1);
				int rest_n = selector_n - (svgId.length + 1);
				if ((!(rest_n == 0)) && ((rest_a[rest_o] != 32) || (!CssSelector.isAllowed(rest_a, rest_o + 1, rest_n - 1)))) {
					return false;
				}
			}
		}
		return true;
	}

	static bool block(List<Uint16List?> css_a, Int32List css_o, Int32List css_n, String svgId) {
		int close = SpanIndexOf.indexOfCharSpanChar(css_a[0]!, css_o[0], css_n[0], 125);
		if (close < 0) {
			return false;
		}
		Uint16List body_a = css_a[0]!;
		int body_o = css_o[0];
		int body_n = close;
		int t22232_o = css_o[0] + (close + 1);
		int t22233_n = css_n[0] - (close + 1);
		css_a[0] = css_a[0]!;
		css_o[0] = t22232_o;
		css_n[0] = t22233_n;
		while (!(body_n == 0)) {
			int end = SpanIndexOf.indexOfCharSpanChar(body_a, body_o, body_n, 59);
			if ((end < 0) || (!CssDeclaration.isAllowedText(body_a, body_o, end, svgId))) {
				return false;
			}
			int t22234_o = body_o + (end + 1);
			int t22235_n = body_n - (end + 1);
			body_a = body_a;
			body_o = t22234_o;
			body_n = t22235_n;
		}
		return true;
	}
}
