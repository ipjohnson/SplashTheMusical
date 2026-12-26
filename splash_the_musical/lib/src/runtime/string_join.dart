// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

abstract final class StringJoin {

	static String joinStringStringArray(String? separator, List<String?> value) {
		StringBuffer text = StringBuffer();
		for (int i = 0; i < value.length; i++) {
			if (i > 0) {
				(text..write(separator ?? ""));
			}
			(text..write(value[i] ?? ""));
		}
		return text.toString();
	}

	static String joinCharStringArray(int separator, List<String?> value) {
		StringBuffer text = StringBuffer();
		for (int i = 0; i < value.length; i++) {
			if (i > 0) {
				(text..writeCharCode(separator));
			}
			(text..write(value[i] ?? ""));
		}
		return text.toString();
	}

	static String joinStringIEnumerable(String? separator, List<String?> values) {
		StringBuffer text = StringBuffer();
		bool first = true;
		List<String?> t23123_l = values;
		int t23124_n = t23123_l.length;
		for (int t23125_i = 0; t23125_i < t23124_n; t23125_i++) {
			String? value = t23123_l[t23125_i];
			{
				if (!first) {
					(text..write(separator ?? ""));
				}
				(text..write(value ?? ""));
				first = false;
			}
		}
		return text.toString();
	}

	static String joinCharIEnumerable(int separator, List<String?> values) {
		StringBuffer text = StringBuffer();
		bool first = true;
		List<String?> t23126_l = values;
		int t23127_n = t23126_l.length;
		for (int t23128_i = 0; t23128_i < t23127_n; t23128_i++) {
			String? value = t23126_l[t23128_i];
			{
				if (!first) {
					(text..writeCharCode(separator));
				}
				(text..write(value ?? ""));
				first = false;
			}
		}
		return text.toString();
	}

	static String joinBuilders(int separator, List<StringBuffer?> values) {
		StringBuffer text = StringBuffer();
		bool first = true;
		List<StringBuffer?> t23129_l = values;
		int t23130_n = t23129_l.length;
		for (int t23131_i = 0; t23131_i < t23130_n; t23131_i++) {
			StringBuffer? value = t23129_l[t23131_i];
			{
				if (!first) {
					(text..writeCharCode(separator));
				}
				(text..write(value ?? ""));
				first = false;
			}
		}
		return text.toString();
	}
}
