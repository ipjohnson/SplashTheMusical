// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'dart:typed_data';

abstract final class StringBuilderMembers {

	static StringBuffer append(StringBuffer builder, String? value, int startIndex, int count) {
		if ((startIndex < 0) || (count < 0)) {
			throw ArgumentError("Index was out of range.");
		}
		if (value == null) {
			if ((startIndex == 0) && (count == 0)) {
				return builder;
			}
			throw ArgumentError("Value cannot be null.");
		}
		if (count == 0) {
			return builder;
		}
		if (startIndex > (value!.length - count)) {
			throw ArgumentError("Index and count must refer to a location within the string.");
		}
		return (builder..write(value!.substring(startIndex, startIndex + count) ?? ""));
	}

	static StringBuffer appendJoinStringBuilderCharIEnumerable(StringBuffer builder, int separator, List<String?> values) {
		bool first = true;
		List<String?> t22109_l = values;
		int t22110_n = t22109_l.length;
		for (int t22111_i = 0; t22111_i < t22110_n; t22111_i++) {
			String? value = t22109_l[t22111_i];
			{
				if (!first) {
					(builder..writeCharCode(separator));
				}
				(builder..write(value ?? ""));
				first = false;
			}
		}
		return builder;
	}

	static StringBuffer appendJoinStringBuilderStringIEnumerable(StringBuffer builder, String? separator, List<String?> values) {
		bool first = true;
		List<String?> t22112_l = values;
		int t22113_n = t22112_l.length;
		for (int t22114_i = 0; t22114_i < t22113_n; t22114_i++) {
			String? value = t22112_l[t22114_i];
			{
				if (!first) {
					(builder..write(separator ?? ""));
				}
				(builder..write(value ?? ""));
				first = false;
			}
		}
		return builder;
	}

	static String substring(StringBuffer builder, int startIndex, int length) {
		if (((startIndex < 0) || (length < 0)) || (startIndex > (builder.length - length))) {
			throw ArgumentError("Index and length must refer to a location within the string.");
		}
		String t22115_b = builder.toString();
		return t22115_b.substring(startIndex, startIndex + length);
	}

	static StringBuffer insertStringBuilderIntChar(StringBuffer builder, int index, int value) {
		return StringBuilderMembers.insertStringBuilderIntString(builder, index, String.fromCharCode(value));
	}

	static StringBuffer insertStringBuilderIntString(StringBuffer builder, int index, String? value) {
		if ((index < 0) || (index > builder.length)) {
			throw ArgumentError("Index was out of range. Must be non-negative and less than or equal to the size of the collection.");
		}
		if ((value == null) || (value!.length == 0)) {
			return builder;
		}
		String text = builder.toString();
		(builder..clear());
		return (((((builder..write(text.substring(0, 0 + index) ?? "")))..write(value! ?? "")))..write(text.substring(index) ?? ""));
	}

	static StringBuffer remove(StringBuffer builder, int startIndex, int length) {
		if (((startIndex < 0) || (length < 0)) || (length > (builder.length - startIndex))) {
			throw ArgumentError("Index and length must refer to a location within the string.");
		}
		if (length == 0) {
			return builder;
		}
		String text = builder.toString();
		(builder..clear());
		return (((builder..write(text.substring(0, 0 + startIndex) ?? "")))..write(text.substring(startIndex + length) ?? ""));
	}

	static int setLength(StringBuffer builder, int value) {
		if (value < 0) {
			throw ArgumentError("Length cannot be less than zero.");
		}
		int length = builder.length;
		if (value < length) {
			StringBuilderMembers.remove(builder, value, length - value);
		}
		for (int i = length; i < value; i++) {
			(builder..writeCharCode(0));
		}
		return value;
	}

	static StringBuffer replaceStringBuilderStringString(StringBuffer builder, String oldValue, String? newValue) {
		if (oldValue.length == 0) {
			throw ArgumentError("The value cannot be an empty string.");
		}
		String text = builder.toString();
		int at = text.indexOf(oldValue);
		if (at < 0) {
			return builder;
		}
		(builder..clear());
		int start = 0;
		while (at >= 0) {
			int t22116_b = at - start;
			(builder..write(text.substring(start, start + t22116_b) ?? ""));
			(builder..write(newValue ?? ""));
			start = at + oldValue.length;
			at = text.indexOf(oldValue, start);
		}
		return (builder..write(text.substring(start) ?? ""));
	}

	static StringBuffer replaceStringBuilderCharChar(StringBuffer builder, int oldChar, int newChar) {
		String text = builder.toString();
		if (text.indexOf(String.fromCharCode(oldChar)) < 0) {
			return builder;
		}
		Uint16List chars_ = Uint16List(text.length);
		for (int i = 0; i < text.length; i++) {
			int c = text.codeUnitAt(i);
			chars_[i] = (c == oldChar) ? newChar : c;
		}
		(builder..clear());
		return (builder..write((String.fromCharCodes(chars_, 0, chars_.length)) ?? ""));
	}
}
