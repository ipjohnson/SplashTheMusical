// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class SequenceText {

	static int parseMessage(Uint16List text_a, int text_o, int text_n, List<bool?> wrap) {
		int t15270_p = StateLexer.trim(text_a, text_o, text_n);
		Uint16List t15267_a = text_a;
		int t15268_o = t15270_p ~/ 67108864;
		int t15269_n = t15270_p % 67108864;
		text_a = t15267_a;
		text_o = t15268_o;
		text_n = t15269_n;
		int prefix = SequenceText.wrapPrefixLength(text_a, text_o, text_n, wrap);
		Uint16List t15275_a;
		int t15276_o;
		int t15277_n;
		if (prefix == 0) {
			t15275_a = text_a;
			t15276_o = text_o;
			t15277_n = text_n;
		} else {
			int t15274_p = StateLexer.trim(text_a, text_o + prefix, text_n - prefix);
			Uint16List t15271_a = text_a;
			int t15272_o = t15274_p ~/ 67108864;
			int t15273_n = t15274_p % 67108864;
			t15275_a = t15271_a;
			t15276_o = t15272_o;
			t15277_n = t15273_n;
		}
		return t15276_o * 67108864 + t15277_n;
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
