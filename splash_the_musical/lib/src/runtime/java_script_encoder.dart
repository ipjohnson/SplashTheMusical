// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'char_category.dart';

final class JavaScriptEncoder {
	bool Relaxed = false;

	JavaScriptEncoder(bool relaxed) {
		this.Relaxed = relaxed;
	}

	static JavaScriptEncoder get default_ {
		return JavaScriptEncoder(false);
	}

	static JavaScriptEncoder get unsafeRelaxedJsonEscaping {
		return JavaScriptEncoder(true);
	}

	bool escapes(int c) {
		if ((c == 34) || (c == 92)) {
			return true;
		}
		if (!this.Relaxed) {
			return (((((((c < 32) || (c > 126)) || (c == 38)) || (c == 39)) || (c == 43)) || (c == 60)) || (c == 62)) || (c == 96);
		}
		if (c == 32) {
			return false;
		}
		if (c == 65279) {
			return true;
		}
		int category = CharCategory.getUnicodeCategoryChar(c);
		return (((((category == 14) || (category == 29)) || (category == 17)) || (category == 12)) || (category == 13)) || (category == 11);
	}
}
