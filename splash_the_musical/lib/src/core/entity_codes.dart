// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class EntityCodes {
	static final SearchValues WordChars = SearchValues(chars("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789_"), 0, 63);

	static String decodeCharSpan(Uint16List text_a, int text_o, int text_n) {
		return EntityCodes.decodeCharSpanChar(text_a, text_o, text_n, 35);
	}

	static int decodeCharSpanCharSpan(Uint16List text_a, int text_o, int text_n, Uint16List destination_a, int destination_o, int destination_n) {
		return EntityCodes.decodeCharSpanCharSpanChar(text_a, text_o, text_n, destination_a, destination_o, destination_n, 35);
	}

	static String decodeHtmlCharSpan(Uint16List text_a, int text_o, int text_n) {
		return EntityCodes.decodeCharSpanChar(text_a, text_o, text_n, 38);
	}

	static int decodeHtmlCharSpanCharSpan(Uint16List text_a, int text_o, int text_n, Uint16List destination_a, int destination_o, int destination_n) {
		return EntityCodes.decodeCharSpanCharSpanChar(text_a, text_o, text_n, destination_a, destination_o, destination_n, 38);
	}

	static String decodeCharSpanChar(Uint16List text_a, int text_o, int text_n, int marker) {
		if (!CharSpan.containsCharSpanChar(text_a, text_o, text_n, marker)) {
			return String.fromCharCodes(text_a, text_o, text_o + text_n);
		}
		int buffer_n = 256;
		int buffer_o = stack.allocU16(buffer_n);
		Uint16List buffer_a = stack.u16;
		final buffer_ma = buffer_a;
		final buffer_mo = buffer_o;
		try {
			if (text_n > 256) {
				Uint16List t20993_a = Uint16List(text_n);
				int t20994_o = 0;
				int t20995_n = t20993_a.length;
				buffer_a = t20993_a;
				buffer_o = t20994_o;
				buffer_n = t20995_n;
			}
			int t20996_s = EntityCodes.decodeCharSpanCharSpanChar(text_a, text_o, text_n, buffer_a, buffer_o, buffer_n, marker);
			return String.fromCharCodes(buffer_a, buffer_o, buffer_o + t20996_s);
		} finally {
			stack.freeU16(buffer_ma, buffer_mo);
		}
	}

	static int decodeCharSpanCharSpanChar(Uint16List text_a, int text_o, int text_n, Uint16List destination_a, int destination_o, int destination_n, int marker) {
		int written = 0;
		int at;
		while ((at = SpanIndexOf.indexOfCharSpanChar(text_a, text_o, text_n, marker)) >= 0) {
			destination_a.setRange(destination_o + written, (destination_o + written) + at, text_a, text_o);
			written += at;
			Uint16List rest_a = text_a;
			int rest_o = text_o + (at + 1);
			int rest_n = text_n - (at + 1);
			int skip = (((marker == 38) && (rest_n > 0)) && (rest_a[rest_o] == 35)) ? 1 : 0;
			int nameLength = SearchValues.indexOfAnyExcept(rest_a, rest_o + skip, rest_n - skip, EntityCodes.WordChars);
			Int32List decoded = Int32List(1);
			if (((nameLength > 0) && (rest_a[rest_o + (skip + nameLength)] == 59)) && EntityCodes.tryDecode(rest_a, rest_o + skip, nameLength, (marker == 35) || (skip == 1), marker == 38, destination_a, destination_o + written, destination_n - written, decoded)) {
				written += decoded[0];
				int t20997_o = rest_o + ((skip + nameLength) + 1);
				int t20998_n = rest_n - ((skip + nameLength) + 1);
				text_a = rest_a;
				text_o = t20997_o;
				text_n = t20998_n;
			} else {
				destination_a[destination_o + (written++)] = marker;
				int t20999_o = rest_o;
				int t21000_n = rest_n;
				text_a = rest_a;
				text_o = t20999_o;
				text_n = t21000_n;
			}
		}
		destination_a.setRange(destination_o + written, (destination_o + written) + text_n, text_a, text_o);
		return written + text_n;
	}

	static bool tryDecode(Uint16List name_a, int name_o, int name_n, bool numeric, bool html, Uint16List destination_a, int destination_o, int destination_n, Int32List written) {
		written[0] = 0;
		if (numeric && html) {
			int t21001_p;
			return (((t21001_p = name_a[name_o]) == 120) || (t21001_p == 88)) ? EntityCodes.tryCodePoint(name_a, name_o + 1, name_n - 1, 16, destination_a, destination_o, destination_n, written) : EntityCodes.tryCodePoint(name_a, name_o, name_n, 10, destination_a, destination_o, destination_n, written);
		}
		if (numeric && CharIsAscii.isAsciiDigit(name_a[name_o])) {
			return EntityCodes.tryCodePoint(name_a, name_o, name_n, 10, destination_a, destination_o, destination_n, written);
		}
		int c = EntityCodes.named(name_a, name_o, name_n);
		if (c == 0) {
			return false;
		}
		destination_a[destination_o] = c;
		written[0] = 1;
		return true;
	}

	static bool tryCodePoint(Uint16List digits_a, int digits_o, int digits_n, int radix, Uint16List destination_a, int destination_o, int destination_n, Int32List written) {
		written[0] = 0;
		if (digits_n == 0) {
			return false;
		}
		int value = 0;
		Uint16List t21002_a = digits_a;
		int t21003_o = digits_o;
		int t21004_n = digits_n;
		for (int t21005_i = 0; t21005_i < t21004_n; t21005_i++) {
			int c = t21002_a[t21003_o + t21005_i];
			{
				int digit = ((c >= 48) && (c <= 57)) ? (c - 48) : (((radix == 16) && ((c >= 97) && (c <= 102))) ? ((c - 97) + 10) : (((radix == 16) && ((c >= 65) && (c <= 70))) ? ((c - 65) + 10) : (-1)));
				if (digit < 0) {
					return false;
				}
				value = (value > 1114111) ? value : ((value * radix) + digit);
			}
		}
		Rune rune = ((value != 0) && Rune.isValid(value)) ? (Rune.ofInt(value)) : Rune.replacementChar;
		written[0] = rune.encodeToUtf16(destination_a, destination_o, destination_n);
		return true;
	}

	static int named(Uint16List name_a, int name_o, int name_n) {
		return CharSpan.isText(name_a, name_o, name_n, "quot") ? 34 : (CharSpan.isText(name_a, name_o, name_n, "amp") ? 38 : (CharSpan.isText(name_a, name_o, name_n, "apos") ? 39 : (CharSpan.isText(name_a, name_o, name_n, "lt") ? 60 : (CharSpan.isText(name_a, name_o, name_n, "gt") ? 62 : (CharSpan.isText(name_a, name_o, name_n, "nbsp") ? 160 : (CharSpan.isText(name_a, name_o, name_n, "num") ? 35 : (CharSpan.isText(name_a, name_o, name_n, "semi") ? 59 : (CharSpan.isText(name_a, name_o, name_n, "colon") ? 58 : (CharSpan.isText(name_a, name_o, name_n, "comma") ? 44 : (CharSpan.isText(name_a, name_o, name_n, "period") ? 46 : (CharSpan.isText(name_a, name_o, name_n, "excl") ? 33 : (CharSpan.isText(name_a, name_o, name_n, "quest") ? 63 : (CharSpan.isText(name_a, name_o, name_n, "lpar") ? 40 : (CharSpan.isText(name_a, name_o, name_n, "rpar") ? 41 : ((CharSpan.isText(name_a, name_o, name_n, "lsqb") || CharSpan.isText(name_a, name_o, name_n, "lbrack")) ? 91 : ((CharSpan.isText(name_a, name_o, name_n, "rsqb") || CharSpan.isText(name_a, name_o, name_n, "rbrack")) ? 93 : ((CharSpan.isText(name_a, name_o, name_n, "lcub") || CharSpan.isText(name_a, name_o, name_n, "lbrace")) ? 123 : ((CharSpan.isText(name_a, name_o, name_n, "rcub") || CharSpan.isText(name_a, name_o, name_n, "rbrace")) ? 125 : ((CharSpan.isText(name_a, name_o, name_n, "vert") || CharSpan.isText(name_a, name_o, name_n, "verbar")) ? 124 : (CharSpan.isText(name_a, name_o, name_n, "bsol") ? 92 : (CharSpan.isText(name_a, name_o, name_n, "sol") ? 47 : (CharSpan.isText(name_a, name_o, name_n, "equals") ? 61 : (CharSpan.isText(name_a, name_o, name_n, "plus") ? 43 : (CharSpan.isText(name_a, name_o, name_n, "ast") ? 42 : (CharSpan.isText(name_a, name_o, name_n, "percnt") ? 37 : (CharSpan.isText(name_a, name_o, name_n, "dollar") ? 36 : (CharSpan.isText(name_a, name_o, name_n, "commat") ? 64 : (CharSpan.isText(name_a, name_o, name_n, "grave") ? 96 : (CharSpan.isText(name_a, name_o, name_n, "Hat") ? 94 : (CharSpan.isText(name_a, name_o, name_n, "lowbar") ? 95 : (CharSpan.isText(name_a, name_o, name_n, "copy") ? 169 : (CharSpan.isText(name_a, name_o, name_n, "reg") ? 174 : (CharSpan.isText(name_a, name_o, name_n, "trade") ? 8482 : (CharSpan.isText(name_a, name_o, name_n, "deg") ? 176 : (CharSpan.isText(name_a, name_o, name_n, "times") ? 215 : (CharSpan.isText(name_a, name_o, name_n, "divide") ? 247 : (CharSpan.isText(name_a, name_o, name_n, "middot") ? 183 : (CharSpan.isText(name_a, name_o, name_n, "bull") ? 8226 : (CharSpan.isText(name_a, name_o, name_n, "hellip") ? 8230 : (CharSpan.isText(name_a, name_o, name_n, "ndash") ? 8211 : (CharSpan.isText(name_a, name_o, name_n, "mdash") ? 8212 : (CharSpan.isText(name_a, name_o, name_n, "minus") ? 8722 : (CharSpan.isText(name_a, name_o, name_n, "larr") ? 8592 : (CharSpan.isText(name_a, name_o, name_n, "uarr") ? 8593 : (CharSpan.isText(name_a, name_o, name_n, "rarr") ? 8594 : (CharSpan.isText(name_a, name_o, name_n, "darr") ? 8595 : (CharSpan.isText(name_a, name_o, name_n, "harr") ? 8596 : (CharSpan.isText(name_a, name_o, name_n, "infin") ? 8734 : (CharSpan.isText(name_a, name_o, name_n, "hearts") ? 9829 : (CharSpan.isText(name_a, name_o, name_n, "spades") ? 9824 : (CharSpan.isText(name_a, name_o, name_n, "clubs") ? 9827 : (CharSpan.isText(name_a, name_o, name_n, "diams") ? 9830 : (CharSpan.isText(name_a, name_o, name_n, "lsquo") ? 8216 : (CharSpan.isText(name_a, name_o, name_n, "rsquo") ? 8217 : (CharSpan.isText(name_a, name_o, name_n, "sbquo") ? 8218 : (CharSpan.isText(name_a, name_o, name_n, "ldquo") ? 8220 : (CharSpan.isText(name_a, name_o, name_n, "rdquo") ? 8221 : (CharSpan.isText(name_a, name_o, name_n, "bdquo") ? 8222 : (CharSpan.isText(name_a, name_o, name_n, "laquo") ? 171 : (CharSpan.isText(name_a, name_o, name_n, "raquo") ? 187 : (CharSpan.isText(name_a, name_o, name_n, "lsaquo") ? 8249 : (CharSpan.isText(name_a, name_o, name_n, "rsaquo") ? 8250 : (CharSpan.isText(name_a, name_o, name_n, "prime") ? 8242 : (CharSpan.isText(name_a, name_o, name_n, "Prime") ? 8243 : (CharSpan.isText(name_a, name_o, name_n, "ensp") ? 8194 : (CharSpan.isText(name_a, name_o, name_n, "emsp") ? 8195 : (CharSpan.isText(name_a, name_o, name_n, "thinsp") ? 8201 : (CharSpan.isText(name_a, name_o, name_n, "zwnj") ? 8204 : (CharSpan.isText(name_a, name_o, name_n, "zwj") ? 8205 : (CharSpan.isText(name_a, name_o, name_n, "shy") ? 173 : (CharSpan.isText(name_a, name_o, name_n, "iexcl") ? 161 : (CharSpan.isText(name_a, name_o, name_n, "iquest") ? 191 : (CharSpan.isText(name_a, name_o, name_n, "sect") ? 167 : (CharSpan.isText(name_a, name_o, name_n, "para") ? 182 : (CharSpan.isText(name_a, name_o, name_n, "dagger") ? 8224 : (CharSpan.isText(name_a, name_o, name_n, "Dagger") ? 8225 : (CharSpan.isText(name_a, name_o, name_n, "bullet") ? 8226 : (CharSpan.isText(name_a, name_o, name_n, "cent") ? 162 : (CharSpan.isText(name_a, name_o, name_n, "pound") ? 163 : (CharSpan.isText(name_a, name_o, name_n, "yen") ? 165 : (CharSpan.isText(name_a, name_o, name_n, "euro") ? 8364 : (CharSpan.isText(name_a, name_o, name_n, "curren") ? 164 : (CharSpan.isText(name_a, name_o, name_n, "micro") ? 181 : (CharSpan.isText(name_a, name_o, name_n, "plusmn") ? 177 : (CharSpan.isText(name_a, name_o, name_n, "le") ? 8804 : (CharSpan.isText(name_a, name_o, name_n, "ge") ? 8805 : (CharSpan.isText(name_a, name_o, name_n, "ne") ? 8800 : (CharSpan.isText(name_a, name_o, name_n, "asymp") ? 8776 : (CharSpan.isText(name_a, name_o, name_n, "frac12") ? 189 : (CharSpan.isText(name_a, name_o, name_n, "frac14") ? 188 : (CharSpan.isText(name_a, name_o, name_n, "frac34") ? 190 : (CharSpan.isText(name_a, name_o, name_n, "sup1") ? 185 : (CharSpan.isText(name_a, name_o, name_n, "sup2") ? 178 : (CharSpan.isText(name_a, name_o, name_n, "sup3") ? 179 : (CharSpan.isText(name_a, name_o, name_n, "lArr") ? 8656 : (CharSpan.isText(name_a, name_o, name_n, "uArr") ? 8657 : (CharSpan.isText(name_a, name_o, name_n, "rArr") ? 8658 : (CharSpan.isText(name_a, name_o, name_n, "dArr") ? 8659 : (CharSpan.isText(name_a, name_o, name_n, "hArr") ? 8660 : (CharSpan.isText(name_a, name_o, name_n, "crarr") ? 8629 : (CharSpan.isText(name_a, name_o, name_n, "check") ? 10003 : (CharSpan.isText(name_a, name_o, name_n, "cross") ? 10007 : (CharSpan.isText(name_a, name_o, name_n, "star") ? 9734 : (CharSpan.isText(name_a, name_o, name_n, "starf") ? 9733 : (CharSpan.isText(name_a, name_o, name_n, "loz") ? 9674 : 0)))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))));
	}
}
