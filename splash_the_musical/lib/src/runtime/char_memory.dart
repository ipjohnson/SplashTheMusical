// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'dart:typed_data';

import 'string_chars.dart';

final class CharMemory {
	late final Uint16List Chars;
	int _length = 0;

	CharMemory.of() {
		this.Chars = Uint16List.fromList([]);
		this._length = 0;
	}

	CharMemory.ofString(String? text) {
		this.Chars = chars(text ?? "").sublist(0, (text ?? "").length);
		this._length = this.Chars.length;
	}

	CharMemory.ofStringInt(String? text, int start) {
		this.Chars = chars(text ?? "").sublist(start, (text ?? "").length);
		this._length = this.Chars.length;
	}

	CharMemory.ofStringIntInt(String? text, int start, int length) {
		this.Chars = chars(text ?? "").sublist(start, start + length);
		this._length = length;
	}

	CharMemory._copy(CharMemory other) {
		this.Chars = other.Chars;
		this._length = other._length;
	}

	CharMemory copy() {
		return CharMemory._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is CharMemory && this.Chars == other.Chars && this._length == other._length;
	}

	@override
	int get hashCode => Object.hash(this.Chars, this._length);

	static CharMemory get empty {
		return CharMemory.ofString("");
	}

	int get length {
		return this._length;
	}

	bool get isEmpty {
		return this._length == 0;
	}

	int get span {
		return 0 * 67108864 + this._length;
	}

	String toUtf16String() {
		return (this._length == 0) ? "" : (String.fromCharCodes(this.Chars, 0, this._length));
	}

	static List<CharMemory?> newArray(int count) {
		List<CharMemory?> made = List<CharMemory?>.filled(count, null);
		CharMemory zero = CharMemory.ofString("");
		for (int i = 0; i < count; i++) {
			made[i] = zero;
		}
		return made;
	}
}
