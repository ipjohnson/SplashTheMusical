// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'string_info.dart';

final class TextElementEnumerator {
	late final String _str;
	int _offset = 0;
	int _length = 0;

	TextElementEnumerator(String str) {
		this._str = str;
		this._offset = str.length;
		this._length = -str.length;
	}

	int get elementIndex {
		if (this._offset >= this._str.length) {
			throw StateError("Enumeration has either not started or has already finished.");
		}
		return this._offset;
	}

	bool moveNext() {
		this._offset += this._length;
		this._length = 0;
		if (this._offset >= this._str.length) {
			return false;
		}
		this._length = StringInfo.lengthAt(this._str, this._offset);
		return true;
	}

	String getTextElement() {
		if (this._offset >= this._str.length) {
			throw StateError("Enumeration has either not started or has already finished.");
		}
		return this._str.substring(this._offset, this._offset + this._length);
	}
}
