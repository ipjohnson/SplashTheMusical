// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'dart:typed_data';

import 'char_is_white_space.dart';
import 'string_trim.dart';

abstract final class StringSplit {

	static List<String?> splitStringChar(String text, int separator) {
		int count = 1;
		for (int i = 0; i < text.length; i++) {
			if (text.codeUnitAt(i) == separator) {
				count++;
			}
		}
		List<String?> parts = List<String?>.filled(count, null);
		int at = 0;
		int start = 0;
		for (int i = 0; i < text.length; i++) {
			if (text.codeUnitAt(i) == separator) {
				int t22128_b = i - start;
				parts[at] = text.substring(start, start + t22128_b);
				at++;
				start = i + 1;
			}
		}
		parts[at] = text.substring(start);
		return parts;
	}

	static List<String?> splitStringCharBoolBool(String text, int separator, bool removeEmpty, bool trim) {
		List<String> parts = <String>[];
		int start = 0;
		for (int i = 0; i < text.length; i++) {
			if (text.codeUnitAt(i) == separator) {
				int t22129_b = i - start;
				StringSplit.add(parts, text.substring(start, start + t22129_b), removeEmpty, trim);
				start = i + 1;
			}
		}
		StringSplit.add(parts, text.substring(start), removeEmpty, trim);
		return List<String?>.of(parts, growable: false);
	}

	static List<String?> splitStringCharArrayBoolBool(String text, Uint16List? separators, bool removeEmpty, bool trim) {
		List<String> parts = <String>[];
		int start = 0;
		for (int i = 0; i < text.length; i++) {
			if (StringSplit.isSeparator(text.codeUnitAt(i), separators)) {
				int t22130_b = i - start;
				StringSplit.add(parts, text.substring(start, start + t22130_b), removeEmpty, trim);
				start = i + 1;
			}
		}
		StringSplit.add(parts, text.substring(start), removeEmpty, trim);
		return List<String?>.of(parts, growable: false);
	}

	static List<String?> splitOnText(String text, String? separator, bool removeEmpty, bool trim) {
		if ((separator == null) || (separator!.length == 0)) {
			List<String> parts = <String>[];
			StringSplit.add(parts, text, removeEmpty, trim);
			return List<String?>.of(parts, growable: false);
		}
		List<String> found = <String>[];
		int start = 0;
		int at = 0;
		while ((at + separator!.length) <= text.length) {
			if (StringSplit.isAt(text, at, separator!)) {
				int t22131_b = at - start;
				StringSplit.add(found, text.substring(start, start + t22131_b), removeEmpty, trim);
				at += separator!.length;
				start = at;
			} else {
				at++;
			}
		}
		StringSplit.add(found, text.substring(start), removeEmpty, trim);
		return List<String?>.of(found, growable: false);
	}

	static void add(List<String> parts, String part_, bool removeEmpty, bool trim) {
		String kept = trim ? StringTrim.trimString(part_) : part_;
		if ((!removeEmpty) || (kept.length > 0)) {
			parts.add(kept);
		}
	}

	static bool isAt(String text, int at, String separator) {
		for (int i = 0; i < separator.length; i++) {
			if (text.codeUnitAt(at + i) != separator.codeUnitAt(i)) {
				return false;
			}
		}
		return true;
	}

	static bool isSeparator(int c, Uint16List? separators) {
		if ((separators == null) || (separators!.length == 0)) {
			return CharIsWhiteSpace.isWhiteSpace(c);
		}
		for (int i = 0; i < separators!.length; i++) {
			if (separators![i] == c) {
				return true;
			}
		}
		return false;
	}
}
