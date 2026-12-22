// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class XyChartEntities {

	static String encode(String text) {
		int hash = text.indexOf(String.fromCharCode(35));
		if (hash < 0) {
			return text;
		}
		int t17847_b = text.length + 8;
		StringBuffer output = StringBuffer();
		StringBuilderMembers.append(output, text, 0, hash);
		int i = hash;
		while (i < text.length) {
			int end = i + 1;
			while (((text.codeUnitAt(i) == 35) && (end < text.length)) && (CharIsAscii.isAsciiLetterOrDigit(text.codeUnitAt(end)) || (text.codeUnitAt(end) == 95))) {
				end++;
			}
			if ((((text.codeUnitAt(i) == 35) && (end > (i + 1))) && (end < text.length)) && (text.codeUnitAt(end) == 59)) {
				Uint16List inner_a = chars(text);
				int inner_o = i + 1;
				int inner_n = (end - i) - 1;
				(((((output..write((CharSpan.containsAnyExceptInRange(inner_a, inner_o, inner_n, 48, 57) ? "\ufb02\u00b0" : "\ufb02\u00b0\u00b0") ?? "")))..write((String.fromCharCodes(inner_a, inner_o, inner_o + inner_n)) ?? "")))..write("\u00b6\u00df" ?? ""));
				i = end + 1;
			} else {
				(output..writeCharCode(text.codeUnitAt(i)));
				i++;
			}
		}
		return output.toString();
	}
}
