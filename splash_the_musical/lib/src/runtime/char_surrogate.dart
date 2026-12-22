// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'dart:typed_data';

abstract final class CharSurrogate {

	static bool isSurrogate(int c) {
		return (c >= 55296) && (c <= 57343);
	}

	static bool isHighSurrogate(int c) {
		return (c >= 55296) && (c <= 56319);
	}

	static bool isLowSurrogate(int c) {
		return (c >= 56320) && (c <= 57343);
	}

	static int convertToUtf32(int highSurrogate, int lowSurrogate) {
		if (!CharSurrogate.isHighSurrogate(highSurrogate)) {
			throw ArgumentError("ArgumentOutOfRangeException: highSurrogate");
		}
		if (!CharSurrogate.isLowSurrogate(lowSurrogate)) {
			throw ArgumentError("ArgumentOutOfRangeException: lowSurrogate");
		}
		return (65536 + ((highSurrogate - 55296) << 10)) + (lowSurrogate - 56320);
	}

	static String convertFromUtf32(int utf32) {
		if (((utf32 < 0) || (utf32 > 1114111)) || ((utf32 >= 55296) && (utf32 <= 57343))) {
			throw ArgumentError("ArgumentOutOfRangeException: utf32");
		}
		if (utf32 <= 65535) {
			return String.fromCharCode(utf32 & 0xFFFF);
		}
		Uint16List chars_ = Uint16List(2);
		chars_[0] = (55296 + ((utf32 - 65536) >> 10)) & 0xFFFF;
		chars_[1] = (56320 + ((utf32 - 65536) & 1023)) & 0xFFFF;
		return String.fromCharCodes(chars_, 0, chars_.length);
	}
}
