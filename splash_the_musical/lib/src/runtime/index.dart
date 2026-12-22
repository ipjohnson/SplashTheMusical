// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

final class Index {
	int _value = 0;

	Index.ofIntBool(int value, bool fromEnd) {
		if (value < 0) {
			throw ArgumentError("ArgumentOutOfRangeException: value");
		}
		this._value = fromEnd ? (~value) : value;
	}

	Index();

	Index._copy(Index other) {
		this._value = other._value;
	}

	Index copy() {
		return Index._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is Index && this._value == other._value;
	}

	@override
	int get hashCode => this._value.hashCode;

	static Index get start {
		return Index.ofIntBool(0, false);
	}

	static Index get end {
		return Index.ofIntBool(0, true);
	}

	int get value {
		return (this._value < 0) ? (~this._value) : this._value;
	}

	bool get isFromEnd {
		return this._value < 0;
	}

	static Index fromStart(int value) {
		return Index.ofIntBool(value, false);
	}

	static Index fromEnd(int value) {
		return Index.ofIntBool(value, true);
	}

	int getOffset(int length) {
		return (this._value < 0) ? ((length + this._value) + 1) : this._value;
	}

	String toUtf16String() {
		return (this._value < 0) ? "^${this.value}" : "${this._value}";
	}

	static List<Index?> newArray(int count) {
		List<Index?> made = List<Index?>.filled(count, null);
		Index zero = Index.ofIntBool(0, false);
		for (int i = 0; i < count; i++) {
			made[i] = zero;
		}
		return made;
	}
}
