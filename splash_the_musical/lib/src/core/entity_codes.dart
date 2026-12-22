// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class EntityCodes {
	static final SearchValues WordChars = SearchValues(chars("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789_"), 0, 63);

	static String decodeCharSpan(Uint16List text_a, int text_o, int text_n) {
		if (!CharSpan.containsCharSpanChar(text_a, text_o, text_n, 35)) {
			return String.fromCharCodes(text_a, text_o, text_o + text_n);
		}
		int buffer_n = 256;
		int buffer_o = stack.allocU16(buffer_n);
		Uint16List buffer_a = stack.u16;
		final buffer_ma = buffer_a;
		final buffer_mo = buffer_o;
		try {
			if (text_n > 256) {
				Uint16List t20241_a = Uint16List(text_n);
				int t20242_o = 0;
				int t20243_n = t20241_a.length;
				buffer_a = t20241_a;
				buffer_o = t20242_o;
				buffer_n = t20243_n;
			}
			int t20244_s = EntityCodes.decodeCharSpanCharSpan(text_a, text_o, text_n, buffer_a, buffer_o, buffer_n);
			return String.fromCharCodes(buffer_a, buffer_o, buffer_o + t20244_s);
		} finally {
			stack.freeU16(buffer_ma, buffer_mo);
		}
	}

	static int decodeCharSpanCharSpan(Uint16List text_a, int text_o, int text_n, Uint16List destination_a, int destination_o, int destination_n) {
		int written = 0;
		int hash;
		while ((hash = SpanIndexOf.indexOfCharSpanChar(text_a, text_o, text_n, 35)) >= 0) {
			destination_a.setRange(destination_o + written, (destination_o + written) + hash, text_a, text_o);
			written += hash;
			Uint16List rest_a = text_a;
			int rest_o = text_o + (hash + 1);
			int rest_n = text_n - (hash + 1);
			int nameLength = SearchValues.indexOfAnyExcept(rest_a, rest_o, rest_n, EntityCodes.WordChars);
			Int32List decoded = Int32List(1);
			if (((nameLength > 0) && (rest_a[rest_o + nameLength] == 59)) && EntityCodes.tryDecode(rest_a, rest_o, nameLength, destination_a, destination_o + written, destination_n - written, decoded)) {
				written += decoded[0];
				int t20245_o = rest_o + (nameLength + 1);
				int t20246_n = rest_n - (nameLength + 1);
				text_a = rest_a;
				text_o = t20245_o;
				text_n = t20246_n;
			} else {
				destination_a[destination_o + (written++)] = 35;
				int t20247_o = rest_o;
				int t20248_n = rest_n;
				text_a = rest_a;
				text_o = t20247_o;
				text_n = t20248_n;
			}
		}
		destination_a.setRange(destination_o + written, (destination_o + written) + text_n, text_a, text_o);
		return written + text_n;
	}

	static bool tryDecode(Uint16List name_a, int name_o, int name_n, Uint16List destination_a, int destination_o, int destination_n, Int32List written) {
		if (CharIsAscii.isAsciiDigit(name_a[name_o])) {
			if (!CharSpan.containsAnyExceptInRange(name_a, name_o, name_n, 48, 57)) {
				Int32List value = Int32List(1);
				Rune rune = ((IntParse.tryParseCharSpanIntOutInt(name_a, name_o, name_n, 0, value) && (value[0] != 0)) && Rune.isValid(value[0])) ? (Rune.ofInt(value[0])) : Rune.replacementChar;
				written[0] = rune.encodeToUtf16(destination_a, destination_o, destination_n);
				return true;
			}
			written[0] = 0;
			return false;
		}
		int c = EntityCodes.named(name_a, name_o, name_n);
		if (c == 0) {
			written[0] = 0;
			return false;
		}
		destination_a[destination_o] = c;
		written[0] = 1;
		return true;
	}

	static int named(Uint16List name_a, int name_o, int name_n) {
		return CharSpan.isText(name_a, name_o, name_n, "quot") ? 34 : (CharSpan.isText(name_a, name_o, name_n, "amp") ? 38 : (CharSpan.isText(name_a, name_o, name_n, "apos") ? 39 : (CharSpan.isText(name_a, name_o, name_n, "lt") ? 60 : (CharSpan.isText(name_a, name_o, name_n, "gt") ? 62 : (CharSpan.isText(name_a, name_o, name_n, "nbsp") ? 160 : (CharSpan.isText(name_a, name_o, name_n, "num") ? 35 : (CharSpan.isText(name_a, name_o, name_n, "semi") ? 59 : (CharSpan.isText(name_a, name_o, name_n, "colon") ? 58 : (CharSpan.isText(name_a, name_o, name_n, "comma") ? 44 : (CharSpan.isText(name_a, name_o, name_n, "period") ? 46 : (CharSpan.isText(name_a, name_o, name_n, "excl") ? 33 : (CharSpan.isText(name_a, name_o, name_n, "quest") ? 63 : (CharSpan.isText(name_a, name_o, name_n, "lpar") ? 40 : (CharSpan.isText(name_a, name_o, name_n, "rpar") ? 41 : ((CharSpan.isText(name_a, name_o, name_n, "lsqb") || CharSpan.isText(name_a, name_o, name_n, "lbrack")) ? 91 : ((CharSpan.isText(name_a, name_o, name_n, "rsqb") || CharSpan.isText(name_a, name_o, name_n, "rbrack")) ? 93 : ((CharSpan.isText(name_a, name_o, name_n, "lcub") || CharSpan.isText(name_a, name_o, name_n, "lbrace")) ? 123 : ((CharSpan.isText(name_a, name_o, name_n, "rcub") || CharSpan.isText(name_a, name_o, name_n, "rbrace")) ? 125 : ((CharSpan.isText(name_a, name_o, name_n, "vert") || CharSpan.isText(name_a, name_o, name_n, "verbar")) ? 124 : (CharSpan.isText(name_a, name_o, name_n, "bsol") ? 92 : (CharSpan.isText(name_a, name_o, name_n, "sol") ? 47 : (CharSpan.isText(name_a, name_o, name_n, "equals") ? 61 : (CharSpan.isText(name_a, name_o, name_n, "plus") ? 43 : (CharSpan.isText(name_a, name_o, name_n, "ast") ? 42 : (CharSpan.isText(name_a, name_o, name_n, "percnt") ? 37 : (CharSpan.isText(name_a, name_o, name_n, "dollar") ? 36 : (CharSpan.isText(name_a, name_o, name_n, "commat") ? 64 : (CharSpan.isText(name_a, name_o, name_n, "grave") ? 96 : (CharSpan.isText(name_a, name_o, name_n, "Hat") ? 94 : (CharSpan.isText(name_a, name_o, name_n, "lowbar") ? 95 : (CharSpan.isText(name_a, name_o, name_n, "copy") ? 169 : (CharSpan.isText(name_a, name_o, name_n, "reg") ? 174 : (CharSpan.isText(name_a, name_o, name_n, "trade") ? 8482 : (CharSpan.isText(name_a, name_o, name_n, "deg") ? 176 : (CharSpan.isText(name_a, name_o, name_n, "times") ? 215 : (CharSpan.isText(name_a, name_o, name_n, "divide") ? 247 : (CharSpan.isText(name_a, name_o, name_n, "middot") ? 183 : (CharSpan.isText(name_a, name_o, name_n, "bull") ? 8226 : (CharSpan.isText(name_a, name_o, name_n, "hellip") ? 8230 : (CharSpan.isText(name_a, name_o, name_n, "ndash") ? 8211 : (CharSpan.isText(name_a, name_o, name_n, "mdash") ? 8212 : (CharSpan.isText(name_a, name_o, name_n, "minus") ? 8722 : (CharSpan.isText(name_a, name_o, name_n, "larr") ? 8592 : (CharSpan.isText(name_a, name_o, name_n, "uarr") ? 8593 : (CharSpan.isText(name_a, name_o, name_n, "rarr") ? 8594 : (CharSpan.isText(name_a, name_o, name_n, "darr") ? 8595 : (CharSpan.isText(name_a, name_o, name_n, "harr") ? 8596 : (CharSpan.isText(name_a, name_o, name_n, "infin") ? 8734 : (CharSpan.isText(name_a, name_o, name_n, "hearts") ? 9829 : 0)))))))))))))))))))))))))))))))))))))))))))))))));
	}
}
