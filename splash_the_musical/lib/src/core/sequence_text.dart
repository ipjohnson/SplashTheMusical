// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class SequenceText {

	static int parseMessage(Uint16List text_a, int text_o, int text_n, List<bool?> wrap) {
		int t15101_p = StateLexer.trim(text_a, text_o, text_n);
		Uint16List t15098_a = text_a;
		int t15099_o = t15101_p ~/ 67108864;
		int t15100_n = t15101_p % 67108864;
		text_a = t15098_a;
		text_o = t15099_o;
		text_n = t15100_n;
		int prefix = SequenceText.wrapPrefixLength(text_a, text_o, text_n, wrap);
		Uint16List t15106_a;
		int t15107_o;
		int t15108_n;
		if (prefix == 0) {
			t15106_a = text_a;
			t15107_o = text_o;
			t15108_n = text_n;
		} else {
			int t15105_p = StateLexer.trim(text_a, text_o + prefix, text_n - prefix);
			Uint16List t15102_a = text_a;
			int t15103_o = t15105_p ~/ 67108864;
			int t15104_n = t15105_p % 67108864;
			t15106_a = t15102_a;
			t15107_o = t15103_o;
			t15108_n = t15104_n;
		}
		return t15107_o * 67108864 + t15108_n;
	}

	static int wrapPrefixLength(Uint16List text_a, int text_o, int text_n, List<bool?> wrap) {
		wrap[0] = null;
		int at = CharSpan.startsWithCharSpanChar(text_a, text_o, text_n, 58) ? 1 : 0;
		if (CharSpan.startsWithCharSpanCharSpan(text_a, text_o + at, text_n - at, chars("wrap:"), 0, 5)) {
			wrap[0] = true;
			return at + 5;
		}
		if (CharSpan.startsWithCharSpanCharSpan(text_a, text_o + at, text_n - at, chars("nowrap:"), 0, 7)) {
			wrap[0] = false;
			return at + 7;
		}
		return 0;
	}
}
