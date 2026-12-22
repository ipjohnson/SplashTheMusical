// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ClassMemberText {
	bool isMethod = false;
	String visibility = "";
	String id = "";
	String parameters = "";
	String returnType = "";
	String classifier = "";
	String text = "";

	ClassMemberText(bool isMethod) {
		this.isMethod = isMethod;
	}

	static bool isUnreadableMethod(String member) {
		String text = ClassMemberText.trim(member);
		bool isAnnotation = text.startsWith("<<") && text.endsWith(">>");
		return ((!isAnnotation) && (text.indexOf(String.fromCharCode(41)) > 0)) && (ClassMemberText.method(FlowchartLabels.sanitizedString(text)) == null);
	}

	static ClassMemberText? method(String input) {
		int close = input.lastIndexOf(String.fromCharCode(41));
		int open = (close < 0) ? (-1) : input.lastIndexOf(String.fromCharCode(40), close);
		if (open < 1) {
			return null;
		}
		ClassMemberText member = ClassMemberText(true);
		int nameStart = 0;
		int t8040_p = 0;
		if ((open >= 2) && (((((t8040_p = input.codeUnitAt(0)) == 35) || (t8040_p == 43)) || (t8040_p == 126)) || (t8040_p == 45))) {
			member.visibility = input.substring(0, 1);
			nameStart = 1;
		}
		member.id = input.substring(nameStart, open);
		member.parameters = ClassMemberText.trim(input.substring(open + 1, close));
		String rest = input.substring(close + 1, input.length);
		String classifier = "";
		int t8041_p = 0;
		if ((rest.length > 0) && (ClassLexer.isSpace(rest.codeUnitAt(0)) || (((t8041_p = rest.codeUnitAt(0)) == 36) || (t8041_p == 42)))) {
			classifier = ClassMemberText.trim(rest.substring(0, 1));
			rest = rest.substring(1, rest.length);
		}
		member.returnType = ClassMemberText.trim(rest);
		int t8042_p = 0;
		if (((classifier.length == 0) && (member.returnType.length > 0)) && (((t8042_p = member.returnType.codeUnitAt(member.returnType.length - 1)) == 36) || (t8042_p == 42))) {
			classifier = member.returnType.substring(member.returnType.length - 1, member.returnType.length);
			member.returnType = member.returnType.substring(0, member.returnType.length - 1);
		}
		member.classifier = classifier;
		member.finish();
		return member;
	}

	static ClassMemberText attribute(String input) {
		ClassMemberText member = ClassMemberText(false);
		int t8043_p = 0;
		if ((input.length > 0) && (((((t8043_p = input.codeUnitAt(0)) == 35) || (t8043_p == 43)) || (t8043_p == 126)) || (t8043_p == 45))) {
			member.visibility = input.substring(0, 1);
		}
		int t8044_p = 0;
		if ((input.length > 0) && (((t8044_p = input.codeUnitAt(input.length - 1)) == 36) || (t8044_p == 42))) {
			member.classifier = input.substring(input.length - 1, input.length);
		}
		int start = member.visibility.length;
		int end = input.length - member.classifier.length;
		member.id = (end > start) ? input.substring(start, end) : "";
		member.finish();
		return member;
	}

	void finish() {
		this.id = this.id.startsWith(String.fromCharCode(32)) ? " ${ClassMemberText.trim(this.id)}" : ClassMemberText.trim(this.id);
		StringBuffer text = StringBuffer();
		if (this.visibility.length > 0) {
			((text..writeCharCode(92))..write(this.visibility ?? ""));
		}
		(text..write(ClassMemberText.genericTypes(this.id) ?? ""));
		if (this.isMethod) {
			((((text..writeCharCode(40))..write(ClassMemberText.genericTypes(this.parameters) ?? "")))..writeCharCode(41));
			if (this.returnType.length > 0) {
				(((text..write(" : " ?? "")))..write(ClassMemberText.genericTypes(this.returnType) ?? ""));
			}
		}
		String combined = StringBuilderMembers.replaceStringBuilderStringString(StringBuilderMembers.replaceStringBuilderStringString(text, "<", "&lt;"), ">", "&gt;").toString();
		if (combined.startsWith("\\&lt;")) {
			combined = "~${combined.substring(5)}";
		}
		this.text = combined;
	}

	static String genericTypes(String input) {
		int count(String text) => CharSpan.countCharSpanChar(chars(text), 0, text.length, 126);
		if (!input.contains(String.fromCharCode(126))) {
			return input;
		}
		List<String> sets = <String>[];
		int start = 0;
		for (int i = 0; i < input.length; i++) {
			if (input.codeUnitAt(i) == 44) {
				sets.add(input.substring(start, i));
				sets.add(",");
				start = i + 1;
			}
		}
		sets.add(input.substring(start, input.length));
		List<String> output = <String>[];
		for (int i = 0; i < sets.length; i++) {
			String set = sets[i];
			if (((((set == ",") && (i > 0)) && ((i + 1) < sets.length)) && (count(sets[i - 1]) == 1)) && (count(sets[i + 1]) == 1)) {
				set = "${sets[i - 1]},${sets[i + 1]}";
				i++;
				output.removeAt(output.length - 1);
			}
			output.add(ClassMemberText.processSet(set));
		}
		return StringJoin.joinStringIEnumerable("", output);
	}

	static String processSet(String input) {
		int count = CharSpan.countCharSpanChar(chars(input), 0, input.length, 126);
		if (count <= 1) {
			return input;
		}
		bool startingTilde = false;
		if (((count.remainder(2)) != 0) && input.startsWith(String.fromCharCode(126))) {
			input = input.substring(1, input.length);
			startingTilde = true;
		}
		Uint16List chars_ = chars(input);
		int first = ArrayIndexOf.indexOfCharArrayChar(chars_, 126);
		int last = ArrayIndexOf.lastIndexOfCharArrayChar(chars_, 126);
		while (((first != (-1)) && (last != (-1))) && (first != last)) {
			chars_[first] = 60;
			chars_[last] = 62;
			first = ArrayIndexOf.indexOfCharArrayChar(chars_, 126);
			last = ArrayIndexOf.lastIndexOfCharArrayChar(chars_, 126);
		}
		return startingTilde ? "~${String.fromCharCodes(chars_, 0, chars_.length)}" : (String.fromCharCodes(chars_, 0, chars_.length));
	}

	String get classifierStyle {
		String t8045_s;
		return ((t8045_s = this.classifier) == "*") ? "font-style:italic;" : ((t8045_s == "\$") ? "text-decoration:underline;" : "");
	}

	static String trim(String text) {
		int trimmed_p = ClassLexer.trim(chars(text), 0, text.length);
		Uint16List trimmed_a = chars(text);
		int trimmed_o = trimmed_p ~/ 67108864;
		int trimmed_n = trimmed_p % 67108864;
		return (trimmed_n == text.length) ? text : (String.fromCharCodes(trimmed_a, trimmed_o, trimmed_o + trimmed_n));
	}
}
