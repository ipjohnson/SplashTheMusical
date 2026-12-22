// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

abstract final class HashCodeCombine {

	static int combineInt(int value1) {
		return HashCodeCombine.finish(HashCodeCombine.add(374761393, value1), 1);
	}

	static int combineIntInt(int value1, int value2) {
		return HashCodeCombine.finish(HashCodeCombine.add(HashCodeCombine.add(374761393, value1), value2), 2);
	}

	static int combineIntIntInt(int value1, int value2, int value3) {
		return HashCodeCombine.finish(HashCodeCombine.add(HashCodeCombine.add(HashCodeCombine.add(374761393, value1), value2), value3), 3);
	}

	static int combineIntIntIntInt(int value1, int value2, int value3, int value4) {
		return HashCodeCombine.finish(HashCodeCombine.add(HashCodeCombine.add(HashCodeCombine.add(HashCodeCombine.add(374761393, value1), value2), value3), value4), 4);
	}

	static int combineIntIntIntIntInt(int value1, int value2, int value3, int value4, int value5) {
		return HashCodeCombine.finish(HashCodeCombine.add(HashCodeCombine.add(HashCodeCombine.add(HashCodeCombine.add(HashCodeCombine.add(374761393, value1), value2), value3), value4), value5), 5);
	}

	static int combineIntIntIntIntIntInt(int value1, int value2, int value3, int value4, int value5, int value6) {
		return HashCodeCombine.finish(HashCodeCombine.add(HashCodeCombine.add(HashCodeCombine.add(HashCodeCombine.add(HashCodeCombine.add(HashCodeCombine.add(374761393, value1), value2), value3), value4), value5), value6), 6);
	}

	static int combineIntIntIntIntIntIntInt(int value1, int value2, int value3, int value4, int value5, int value6, int value7) {
		return HashCodeCombine.finish(HashCodeCombine.add(HashCodeCombine.add(HashCodeCombine.add(HashCodeCombine.add(HashCodeCombine.add(HashCodeCombine.add(HashCodeCombine.add(374761393, value1), value2), value3), value4), value5), value6), value7), 7);
	}

	static int combineIntIntIntIntIntIntIntInt(int value1, int value2, int value3, int value4, int value5, int value6, int value7, int value8) {
		return HashCodeCombine.finish(HashCodeCombine.add(HashCodeCombine.add(HashCodeCombine.add(HashCodeCombine.add(HashCodeCombine.add(HashCodeCombine.add(HashCodeCombine.add(HashCodeCombine.add(374761393, value1), value2), value3), value4), value5), value6), value7), value8), 8);
	}

	static int hashString(String? text) {
		if (text == null) {
			return 0;
		}
		int hash = 374761393;
		for (int i = 0; i < text!.length; i++) {
			hash = HashCodeCombine.add(hash, text!.codeUnitAt(i));
		}
		return HashCodeCombine.finish(hash, text!.length);
	}

	static int hashDouble(double value) {
		if (value.isNaN) {
			return -1640531535;
		}
		if (value == 0.0) {
			return 0;
		}
		if (value.isInfinite) {
			return (value > 0.0) ? (-2048144777) : (-1028477379);
		}
		int exponent = 0;
		while (value != value.floorToDouble()) {
			value *= 4294967296.0;
			exponent -= 32;
		}
		while ((value.remainder(4294967296.0)) == 0.0) {
			value /= 4294967296.0;
			exponent += 32;
		}
		while ((value.remainder(2.0)) == 0.0) {
			value /= 2.0;
			exponent++;
		}
		return HashCodeCombine.finish(HashCodeCombine.add(HashCodeCombine.add(374761393, HashCodeCombine.hashLong(value.toInt())), exponent), 2);
	}

	static int hashLong(int value) {
		return (value.toSigned(32)) ^ ((value >> 32).toSigned(32));
	}

	static int add(int hash, int value) {
		return (HashCodeCombine.rotate((hash + ((value * (-1028477379)).toSigned(32))).toSigned(32), 17) * 668265263).toSigned(32);
	}

	static int finish(int hash, int count) {
		hash = (hash + ((count * 4).toSigned(32))).toSigned(32);
		hash ^= HashCodeCombine.shift(hash, 15);
		hash = (hash * (-2048144777)).toSigned(32);
		hash ^= HashCodeCombine.shift(hash, 13);
		hash = (hash * (-1028477379)).toSigned(32);
		hash ^= HashCodeCombine.shift(hash, 16);
		return hash;
	}

	static int rotate(int value, int count) {
		return (value << count) | HashCodeCombine.shift(value, 32 - count);
	}

	static int shift(int value, int count) {
		return ((value.toUnsigned(32)) >> (count & 31)).toSigned(32);
	}
}
