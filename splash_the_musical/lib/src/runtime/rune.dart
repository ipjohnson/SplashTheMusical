// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'dart:typed_data';

final class Rune {
	int _value = 0;

	Rune.ofInt(int value) {
		if (!Rune.isValid(value)) {
			throw ArgumentError("ArgumentOutOfRangeException: value");
		}
		this._value = value;
	}

	Rune.ofChar(int ch) {
		if (Rune.isSurrogate(ch)) {
			throw ArgumentError("ArgumentOutOfRangeException: ch");
		}
		this._value = ch;
	}

	Rune.ofCharChar(int highSurrogate, int lowSurrogate) {
		if ((highSurrogate < 55296) || (highSurrogate > 56319)) {
			throw ArgumentError("ArgumentOutOfRangeException: highSurrogate");
		}
		if ((lowSurrogate < 56320) || (lowSurrogate > 57343)) {
			throw ArgumentError("ArgumentOutOfRangeException: lowSurrogate");
		}
		this._value = (65536 + ((highSurrogate - 55296) << 10)) + (lowSurrogate - 56320);
	}

	Rune();

	Rune._copy(Rune other) {
		this._value = other._value;
	}

	Rune copy() {
		return Rune._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is Rune && this._value == other._value;
	}

	@override
	int get hashCode => this._value.hashCode;

	static Rune get replacementChar {
		return Rune.ofInt(65533);
	}

	int get value {
		return this._value;
	}

	bool get isAscii {
		return this._value <= 127;
	}

	bool get isBmp {
		return this._value <= 65535;
	}

	int get plane {
		return this._value >> 16;
	}

	int get utf16SequenceLength {
		return (this._value <= 65535) ? 1 : 2;
	}

	int get utf8SequenceLength {
		return (this._value <= 127) ? 1 : ((this._value <= 2047) ? 2 : ((this._value <= 65535) ? 3 : 4));
	}

	static bool isValid(int value) {
		return ((value >= 0) && (value <= 1114111)) && (!((value >= 55296) && (value <= 57343)));
	}

	int compareTo(Rune other) {
		return this._value - other._value;
	}

	int encodeToUtf16(Uint16List destination_a, int destination_o, int destination_n) {
		int length = this.utf16SequenceLength;
		if (destination_n < length) {
			throw ArgumentError("Destination is too short.");
		}
		if (length == 1) {
			destination_a[destination_o] = this._value & 0xFFFF;
			return 1;
		}
		destination_a[destination_o] = (55296 + ((this._value - 65536) >> 10)) & 0xFFFF;
		destination_a[destination_o + 1] = (56320 + ((this._value - 65536) & 1023)) & 0xFFFF;
		return 2;
	}

	int encodeToUtf8(Int32List destination_a, int destination_o, int destination_n) {
		int length = this.utf8SequenceLength;
		if (destination_n < length) {
			throw ArgumentError("Destination is too short.");
		}
		if (length == 1) {
			destination_a[destination_o] = this._value & 0xFF;
		} else if (length == 2) {
			destination_a[destination_o] = (192 | (this._value >> 6)) & 0xFF;
			destination_a[destination_o + 1] = (128 | (this._value & 63)) & 0xFF;
		} else if (length == 3) {
			destination_a[destination_o] = (224 | (this._value >> 12)) & 0xFF;
			destination_a[destination_o + 1] = (128 | ((this._value >> 6) & 63)) & 0xFF;
			destination_a[destination_o + 2] = (128 | (this._value & 63)) & 0xFF;
		} else {
			destination_a[destination_o] = (240 | (this._value >> 18)) & 0xFF;
			destination_a[destination_o + 1] = (128 | ((this._value >> 12) & 63)) & 0xFF;
			destination_a[destination_o + 2] = (128 | ((this._value >> 6) & 63)) & 0xFF;
			destination_a[destination_o + 3] = (128 | (this._value & 63)) & 0xFF;
		}
		return length;
	}

	String toUtf16String() {
		if (this._value <= 65535) {
			return String.fromCharCode(this._value & 0xFFFF);
		}
		int high = (55296 + ((this._value - 65536) >> 10)) & 0xFFFF;
		int low = (56320 + ((this._value - 65536) & 1023)) & 0xFFFF;
		return "${String.fromCharCode(high)}${String.fromCharCode(low)}";
	}

	static bool lessThan(Rune left, Rune right) {
		return left._value < right._value;
	}

	static bool lessThanOrEqual(Rune left, Rune right) {
		return left._value <= right._value;
	}

	static bool greaterThan(Rune left, Rune right) {
		return left._value > right._value;
	}

	static bool greaterThanOrEqual(Rune left, Rune right) {
		return left._value >= right._value;
	}

	static List<Rune?> newArray(int count) {
		List<Rune?> made = List<Rune?>.filled(count, null);
		Rune zero = Rune.ofInt(0);
		for (int i = 0; i < count; i++) {
			made[i] = zero;
		}
		return made;
	}

	static Rune enumeratedAt(String text, int index) {
		int first = text.codeUnitAt(index);
		if (((((first >= 55296) && (first <= 56319)) && ((index + 1) < text.length)) && (text.codeUnitAt(index + 1) >= 56320)) && (text.codeUnitAt(index + 1) <= 57343)) {
			return Rune.ofCharChar(first, text.codeUnitAt(index + 1));
		}
		return Rune.isSurrogate(first) ? Rune.replacementChar : (Rune.ofChar(first));
	}

	static bool isSurrogate(int c) {
		return (c >= 55296) && (c <= 57343);
	}
}
