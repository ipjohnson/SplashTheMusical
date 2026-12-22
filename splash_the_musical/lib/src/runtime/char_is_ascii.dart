// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

abstract final class CharIsAscii {

	static bool isAscii(int c) {
		return c <= 127;
	}

	static bool isAsciiDigit(int c) {
		return (c >= 48) && (c <= 57);
	}

	static bool isAsciiHexDigit(int c) {
		return (((c >= 48) && (c <= 57)) || ((c >= 97) && (c <= 102))) || ((c >= 65) && (c <= 70));
	}

	static bool isAsciiLetter(int c) {
		return ((c >= 97) && (c <= 122)) || ((c >= 65) && (c <= 90));
	}

	static bool isAsciiLetterLower(int c) {
		return (c >= 97) && (c <= 122);
	}

	static bool isAsciiLetterUpper(int c) {
		return (c >= 65) && (c <= 90);
	}

	static bool isAsciiLetterOrDigit(int c) {
		return CharIsAscii.isAsciiLetter(c) || CharIsAscii.isAsciiDigit(c);
	}
}
