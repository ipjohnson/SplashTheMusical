// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

abstract final class CharIsWhiteSpace {

	static bool isWhiteSpace(int c) {
		return ((((((((((c == 32) || ((c >= 9) && (c <= 13))) || (c == 133)) || (c == 160)) || (c == 5760)) || ((c >= 8192) && (c <= 8202))) || (c == 8232)) || (c == 8233)) || (c == 8239)) || (c == 8287)) || (c == 12288);
	}

	static bool isNullOrWhiteSpace(String? value) {
		if (value == null) {
			return true;
		}
		for (int i = 0; i < value!.length; i++) {
			if (!CharIsWhiteSpace.isWhiteSpace(value!.codeUnitAt(i))) {
				return false;
			}
		}
		return true;
	}
}
