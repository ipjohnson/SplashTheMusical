// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class JsKeys {

	static int arrayIndex(String key) {
		if (((key.length == 0) || (key.length > 10)) || ((key.codeUnitAt(0) == 48) && (key.length > 1))) {
			return -1;
		}
		int value = 0;
		String t521_l = key;
		int t522_n = t521_l.length;
		for (int t523_i = 0; t523_i < t522_n; t523_i++) {
			int c = t521_l.codeUnitAt(t523_i);
			{
				if ((c < 48) || (c > 57)) {
					return -1;
				}
				value = (value * 10) + (c - 48);
			}
		}
		return (value <= 4294967294) ? value : (-1);
	}

	static bool isInherited(String key) {
		return (((((((((((key == "constructor") || (key == "hasOwnProperty")) || (key == "isPrototypeOf")) || (key == "propertyIsEnumerable")) || (key == "toLocaleString")) || (key == "toString")) || (key == "valueOf")) || (key == "__defineGetter__")) || (key == "__defineSetter__")) || (key == "__lookupGetter__")) || (key == "__lookupSetter__")) || (key == "__proto__");
	}
}
