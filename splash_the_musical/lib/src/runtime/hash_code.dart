// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

final class HashCode {
	int _hash = 0;
	int _count = 0;

	HashCode();

	HashCode._copy(HashCode other) {
		this._hash = other._hash;
		this._count = other._count;
	}

	HashCode copy() {
		return HashCode._copy(this);
	}

	void add(int value) {
		int hash = (this._count == 0) ? 374761393 : this._hash;
		this._hash = (HashCode.rotate((hash + ((value * (-1028477379)).toSigned(32))).toSigned(32), 17) * 668265263).toSigned(32);
		this._count++;
	}

	int toHashCode() {
		int hash = (((this._count == 0) ? 374761393 : this._hash) + ((this._count * 4).toSigned(32))).toSigned(32);
		hash ^= HashCode.shift(hash, 15);
		hash = (hash * (-2048144777)).toSigned(32);
		hash ^= HashCode.shift(hash, 13);
		hash = (hash * (-1028477379)).toSigned(32);
		hash ^= HashCode.shift(hash, 16);
		return hash;
	}

	static int rotate(int value, int count) {
		return (value << count) | HashCode.shift(value, 32 - count);
	}

	static int shift(int value, int count) {
		return ((value.toUnsigned(32)) >> (count & 31)).toSigned(32);
	}
}
