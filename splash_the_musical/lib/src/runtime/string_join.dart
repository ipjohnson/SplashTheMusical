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
		List<String?> t22118_l = values;
		int t22119_n = t22118_l.length;
		for (int t22120_i = 0; t22120_i < t22119_n; t22120_i++) {
			String? value = t22118_l[t22120_i];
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
		List<String?> t22121_l = values;
		int t22122_n = t22121_l.length;
		for (int t22123_i = 0; t22123_i < t22122_n; t22123_i++) {
			String? value = t22121_l[t22123_i];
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
		List<StringBuffer?> t22124_l = values;
		int t22125_n = t22124_l.length;
		for (int t22126_i = 0; t22126_i < t22125_n; t22126_i++) {
			StringBuffer? value = t22124_l[t22126_i];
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
