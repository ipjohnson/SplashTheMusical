// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'dart:typed_data';

import 'char_is_white_space.dart';
import 'index.dart';
import 'invariant_case.dart';
import 'range.dart';
import 'string_chars.dart';

abstract final class CharSpan {

	static bool startsWithCharSpanCharSpan(Uint16List span_a, int span_o, int span_n, Uint16List value_a, int value_o, int value_n) {
		return (value_n <= span_n) && CharSpan.same(span_a, span_o, span_n, 0, value_a, value_o, value_n);
	}

	static bool startsWithCharSpanChar(Uint16List span_a, int span_o, int span_n, int value) {
		return (span_n > 0) && (span_a[span_o] == value);
	}

	static bool startsWithIgnoreCase(Uint16List span_a, int span_o, int span_n, Uint16List value_a, int value_o, int value_n) {
		return (value_n <= span_n) && CharSpan.sameIgnoreCase(span_a, span_o, span_n, 0, value_a, value_o, value_n);
	}

	static bool endsWithCharSpanCharSpan(Uint16List span_a, int span_o, int span_n, Uint16List value_a, int value_o, int value_n) {
		return (value_n <= span_n) && CharSpan.same(span_a, span_o, span_n, span_n - value_n, value_a, value_o, value_n);
	}

	static bool endsWithCharSpanChar(Uint16List span_a, int span_o, int span_n, int value) {
		return (span_n > 0) && (span_a[span_o + (span_n - 1)] == value);
	}

	static bool endsWithIgnoreCase(Uint16List span_a, int span_o, int span_n, Uint16List value_a, int value_o, int value_n) {
		return (value_n <= span_n) && CharSpan.sameIgnoreCase(span_a, span_o, span_n, span_n - value_n, value_a, value_o, value_n);
	}

	static bool sequenceEqual(Uint16List span_a, int span_o, int span_n, Uint16List other_a, int other_o, int other_n) {
		return (span_n == other_n) && CharSpan.same(span_a, span_o, span_n, 0, other_a, other_o, other_n);
	}

	static bool sequenceEqualIgnoreCase(Uint16List span_a, int span_o, int span_n, Uint16List other_a, int other_o, int other_n) {
		return (span_n == other_n) && CharSpan.sameIgnoreCase(span_a, span_o, span_n, 0, other_a, other_o, other_n);
	}

	static int indexOf(Uint16List span_a, int span_o, int span_n, Uint16List value_a, int value_o, int value_n) {
		for (int i = 0; (i + value_n) <= span_n; i++) {
			if (CharSpan.same(span_a, span_o, span_n, i, value_a, value_o, value_n)) {
				return i;
			}
		}
		return -1;
	}

	static int indexOfIgnoreCase(Uint16List span_a, int span_o, int span_n, Uint16List value_a, int value_o, int value_n) {
		for (int i = 0; (i + value_n) <= span_n; i++) {
			if (CharSpan.sameIgnoreCase(span_a, span_o, span_n, i, value_a, value_o, value_n)) {
				return i;
			}
		}
		return -1;
	}

	static int lastIndexOfCharSpanChar(Uint16List span_a, int span_o, int span_n, int value) {
		for (int i = span_n - 1; i >= 0; i--) {
			if (span_a[span_o + i] == value) {
				return i;
			}
		}
		return -1;
	}

	static int lastIndexOfCharSpanCharSpan(Uint16List span_a, int span_o, int span_n, Uint16List value_a, int value_o, int value_n) {
		for (int i = span_n - value_n; i >= 0; i--) {
			if (CharSpan.same(span_a, span_o, span_n, i, value_a, value_o, value_n)) {
				return i;
			}
		}
		return -1;
	}

	static int lastIndexOfIgnoreCase(Uint16List span_a, int span_o, int span_n, Uint16List value_a, int value_o, int value_n) {
		for (int i = span_n - value_n; i >= 0; i--) {
			if (CharSpan.sameIgnoreCase(span_a, span_o, span_n, i, value_a, value_o, value_n)) {
				return i;
			}
		}
		return -1;
	}

	static bool containsCharSpanChar(Uint16List span_a, int span_o, int span_n, int value) {
		for (int i = 0; i < span_n; i++) {
			if (span_a[span_o + i] == value) {
				return true;
			}
		}
		return false;
	}

	static bool containsCharSpanCharSpan(Uint16List span_a, int span_o, int span_n, Uint16List value_a, int value_o, int value_n) {
		return CharSpan.indexOf(span_a, span_o, span_n, value_a, value_o, value_n) >= 0;
	}

	static bool containsIgnoreCase(Uint16List span_a, int span_o, int span_n, Uint16List value_a, int value_o, int value_n) {
		return CharSpan.indexOfIgnoreCase(span_a, span_o, span_n, value_a, value_o, value_n) >= 0;
	}

	static int indexOfAnyCharSpanCharChar(Uint16List span_a, int span_o, int span_n, int value0, int value1) {
		for (int i = 0; i < span_n; i++) {
			int c = span_a[span_o + i];
			if ((c == value0) || (c == value1)) {
				return i;
			}
		}
		return -1;
	}

	static int indexOfAnyCharSpanCharCharChar(Uint16List span_a, int span_o, int span_n, int value0, int value1, int value2) {
		for (int i = 0; i < span_n; i++) {
			int c = span_a[span_o + i];
			if (((c == value0) || (c == value1)) || (c == value2)) {
				return i;
			}
		}
		return -1;
	}

	static int indexOfAnyCharSpanCharSpan(Uint16List span_a, int span_o, int span_n, Uint16List values_a, int values_o, int values_n) {
		for (int i = 0; i < span_n; i++) {
			if (CharSpan.containsCharSpanChar(values_a, values_o, values_n, span_a[span_o + i])) {
				return i;
			}
		}
		return -1;
	}

	static int indexOfAnyExceptCharSpanChar(Uint16List span_a, int span_o, int span_n, int value) {
		for (int i = 0; i < span_n; i++) {
			if (span_a[span_o + i] != value) {
				return i;
			}
		}
		return -1;
	}

	static int indexOfAnyExceptCharSpanCharChar(Uint16List span_a, int span_o, int span_n, int value0, int value1) {
		for (int i = 0; i < span_n; i++) {
			int c = span_a[span_o + i];
			if ((c != value0) && (c != value1)) {
				return i;
			}
		}
		return -1;
	}

	static int indexOfAnyExceptCharSpanCharCharChar(Uint16List span_a, int span_o, int span_n, int value0, int value1, int value2) {
		for (int i = 0; i < span_n; i++) {
			int c = span_a[span_o + i];
			if (((c != value0) && (c != value1)) && (c != value2)) {
				return i;
			}
		}
		return -1;
	}

	static int indexOfAnyExceptCharSpanCharSpan(Uint16List span_a, int span_o, int span_n, Uint16List values_a, int values_o, int values_n) {
		for (int i = 0; i < span_n; i++) {
			if (!CharSpan.containsCharSpanChar(values_a, values_o, values_n, span_a[span_o + i])) {
				return i;
			}
		}
		return -1;
	}

	static int lastIndexOfAnyCharSpanCharChar(Uint16List span_a, int span_o, int span_n, int value0, int value1) {
		for (int i = span_n - 1; i >= 0; i--) {
			int c = span_a[span_o + i];
			if ((c == value0) || (c == value1)) {
				return i;
			}
		}
		return -1;
	}

	static int lastIndexOfAnyCharSpanCharCharChar(Uint16List span_a, int span_o, int span_n, int value0, int value1, int value2) {
		for (int i = span_n - 1; i >= 0; i--) {
			int c = span_a[span_o + i];
			if (((c == value0) || (c == value1)) || (c == value2)) {
				return i;
			}
		}
		return -1;
	}

	static int lastIndexOfAnyCharSpanCharSpan(Uint16List span_a, int span_o, int span_n, Uint16List values_a, int values_o, int values_n) {
		for (int i = span_n - 1; i >= 0; i--) {
			if (CharSpan.containsCharSpanChar(values_a, values_o, values_n, span_a[span_o + i])) {
				return i;
			}
		}
		return -1;
	}

	static int indexOfAnyInRange(Uint16List span_a, int span_o, int span_n, int lowInclusive, int highInclusive) {
		for (int i = 0; i < span_n; i++) {
			if (CharSpan.inRange(span_a[span_o + i], lowInclusive, highInclusive)) {
				return i;
			}
		}
		return -1;
	}

	static int indexOfAnyExceptInRange(Uint16List span_a, int span_o, int span_n, int lowInclusive, int highInclusive) {
		for (int i = 0; i < span_n; i++) {
			if (!CharSpan.inRange(span_a[span_o + i], lowInclusive, highInclusive)) {
				return i;
			}
		}
		return -1;
	}

	static int lastIndexOfAnyInRange(Uint16List span_a, int span_o, int span_n, int lowInclusive, int highInclusive) {
		for (int i = span_n - 1; i >= 0; i--) {
			if (CharSpan.inRange(span_a[span_o + i], lowInclusive, highInclusive)) {
				return i;
			}
		}
		return -1;
	}

	static int lastIndexOfAnyExceptInRange(Uint16List span_a, int span_o, int span_n, int lowInclusive, int highInclusive) {
		for (int i = span_n - 1; i >= 0; i--) {
			if (!CharSpan.inRange(span_a[span_o + i], lowInclusive, highInclusive)) {
				return i;
			}
		}
		return -1;
	}

	static bool containsAnyInRange(Uint16List span_a, int span_o, int span_n, int lowInclusive, int highInclusive) {
		return CharSpan.indexOfAnyInRange(span_a, span_o, span_n, lowInclusive, highInclusive) >= 0;
	}

	static bool containsAnyExceptInRange(Uint16List span_a, int span_o, int span_n, int lowInclusive, int highInclusive) {
		return CharSpan.indexOfAnyExceptInRange(span_a, span_o, span_n, lowInclusive, highInclusive) >= 0;
	}

	static int splitEnd(Uint16List span_a, int span_o, int span_n, int start, int separator) {
		for (int i = start; i < span_n; i++) {
			if (span_a[span_o + i] == separator) {
				return i;
			}
		}
		return span_n;
	}

	static int splitAnyEnd(Uint16List span_a, int span_o, int span_n, int start, Uint16List separators_a, int separators_o, int separators_n) {
		for (int i = start; i < span_n; i++) {
			if ((separators_n == 0) ? CharIsWhiteSpace.isWhiteSpace(span_a[span_o + i]) : CharSpan.containsCharSpanChar(separators_a, separators_o, separators_n, span_a[span_o + i])) {
				return i;
			}
		}
		return span_n;
	}

	static bool isWhiteSpace(Uint16List span_a, int span_o, int span_n) {
		for (int i = 0; i < span_n; i++) {
			if (!CharIsWhiteSpace.isWhiteSpace(span_a[span_o + i])) {
				return false;
			}
		}
		return true;
	}

	static void reverse(Uint16List span_a, int span_o, int span_n) {
		int i = 0;
		int j = span_n - 1;
		while (i < j) {
			int c = span_a[span_o + i];
			span_a[span_o + i] = span_a[span_o + j];
			span_a[span_o + j] = c;
			i++;
			j--;
		}
	}

	static bool tryWrite(Uint16List destination_a, int destination_o, int destination_n, String text, Int32List charsWritten) {
		if (text.length > destination_n) {
			charsWritten[0] = 0;
			return false;
		}
		destination_a.setRange(destination_o, destination_o + text.length, chars(text), 0);
		charsWritten[0] = text.length;
		return true;
	}

	static bool overlapsCharArrayIntIntCharArrayIntIntOutInt(Uint16List array, int offset, int length, Uint16List other, int otherOffset, int otherLength, Int32List elementOffset) {
		int distance = otherOffset - offset;
		if (((((length == 0) || (otherLength == 0)) || (!(identical(array, other)))) || (distance >= length)) || (distance <= (-otherLength))) {
			elementOffset[0] = 0;
			return false;
		}
		elementOffset[0] = distance;
		return true;
	}

	static bool overlapsCharArrayIntIntCharArrayIntInt(Uint16List array, int offset, int length, Uint16List other, int otherOffset, int otherLength) {
		return CharSpan.overlapsCharArrayIntIntCharArrayIntIntOutInt(array, offset, length, other, otherOffset, otherLength, Int32List(1));
	}

	static bool containsAnyCharSpanCharChar(Uint16List span_a, int span_o, int span_n, int value0, int value1) {
		return CharSpan.indexOfAnyCharSpanCharChar(span_a, span_o, span_n, value0, value1) >= 0;
	}

	static bool containsAnyCharSpanCharCharChar(Uint16List span_a, int span_o, int span_n, int value0, int value1, int value2) {
		return CharSpan.indexOfAnyCharSpanCharCharChar(span_a, span_o, span_n, value0, value1, value2) >= 0;
	}

	static bool containsAnyCharSpanCharSpan(Uint16List span_a, int span_o, int span_n, Uint16List values_a, int values_o, int values_n) {
		return CharSpan.indexOfAnyCharSpanCharSpan(span_a, span_o, span_n, values_a, values_o, values_n) >= 0;
	}

	static bool containsAnyExceptCharSpanChar(Uint16List span_a, int span_o, int span_n, int value) {
		return CharSpan.indexOfAnyExceptCharSpanChar(span_a, span_o, span_n, value) >= 0;
	}

	static bool containsAnyExceptCharSpanCharChar(Uint16List span_a, int span_o, int span_n, int value0, int value1) {
		return CharSpan.indexOfAnyExceptCharSpanCharChar(span_a, span_o, span_n, value0, value1) >= 0;
	}

	static bool containsAnyExceptCharSpanCharCharChar(Uint16List span_a, int span_o, int span_n, int value0, int value1, int value2) {
		return CharSpan.indexOfAnyExceptCharSpanCharCharChar(span_a, span_o, span_n, value0, value1, value2) >= 0;
	}

	static bool containsAnyExceptCharSpanCharSpan(Uint16List span_a, int span_o, int span_n, Uint16List values_a, int values_o, int values_n) {
		return CharSpan.indexOfAnyExceptCharSpanCharSpan(span_a, span_o, span_n, values_a, values_o, values_n) >= 0;
	}

	static int countCharSpanChar(Uint16List span_a, int span_o, int span_n, int value) {
		int count = 0;
		for (int i = 0; i < span_n; i++) {
			if (span_a[span_o + i] == value) {
				count++;
			}
		}
		return count;
	}

	static int countCharSpanCharSpan(Uint16List span_a, int span_o, int span_n, Uint16List value_a, int value_o, int value_n) {
		if (value_n == 0) {
			return 0;
		}
		int count = 0;
		int i = 0;
		while ((i + value_n) <= span_n) {
			if (CharSpan.same(span_a, span_o, span_n, i, value_a, value_o, value_n)) {
				count++;
				i += value_n;
			} else {
				i++;
			}
		}
		return count;
	}

	static int trimCharSpan(Uint16List span_a, int span_o, int span_n) {
		int start = CharSpan.start(span_a, span_o, span_n, 0, span_n);
		int t22083_s = CharSpan.end(span_a, span_o, span_n, start, span_n) - start;
		return (span_o + start) * 67108864 + t22083_s;
	}

	static int trimCharSpanChar(Uint16List span_a, int span_o, int span_n, int trimChar) {
		int start = CharSpan.startOfCharSpanChar(span_a, span_o, span_n, trimChar);
		int t22084_s = CharSpan.endOfCharSpanIntChar(span_a, span_o, span_n, start, trimChar) - start;
		return (span_o + start) * 67108864 + t22084_s;
	}

	static int trimCharSpanCharSpan(Uint16List span_a, int span_o, int span_n, Uint16List trimChars_a, int trimChars_o, int trimChars_n) {
		int start = (trimChars_n == 0) ? CharSpan.start(span_a, span_o, span_n, 0, span_n) : CharSpan.startOfCharSpanCharSpan(span_a, span_o, span_n, trimChars_a, trimChars_o, trimChars_n);
		int end = (trimChars_n == 0) ? CharSpan.end(span_a, span_o, span_n, start, span_n) : CharSpan.endOfCharSpanIntCharSpan(span_a, span_o, span_n, start, trimChars_a, trimChars_o, trimChars_n);
		return (span_o + start) * 67108864 + (end - start);
	}

	static int trimStartCharSpan(Uint16List span_a, int span_o, int span_n) {
		int t22085_s = CharSpan.start(span_a, span_o, span_n, 0, span_n);
		return (span_o + t22085_s) * 67108864 + (span_n - t22085_s);
	}

	static int trimStartCharSpanChar(Uint16List span_a, int span_o, int span_n, int trimChar) {
		int t22086_s = CharSpan.startOfCharSpanChar(span_a, span_o, span_n, trimChar);
		return (span_o + t22086_s) * 67108864 + (span_n - t22086_s);
	}

	static int trimStartCharSpanCharSpan(Uint16List span_a, int span_o, int span_n, Uint16List trimChars_a, int trimChars_o, int trimChars_n) {
		int t22087_s = (trimChars_n == 0) ? CharSpan.start(span_a, span_o, span_n, 0, span_n) : CharSpan.startOfCharSpanCharSpan(span_a, span_o, span_n, trimChars_a, trimChars_o, trimChars_n);
		return (span_o + t22087_s) * 67108864 + (span_n - t22087_s);
	}

	static int trimEndCharSpan(Uint16List span_a, int span_o, int span_n) {
		int t22088_s = CharSpan.end(span_a, span_o, span_n, 0, span_n);
		return span_o * 67108864 + t22088_s;
	}

	static int trimEndCharSpanChar(Uint16List span_a, int span_o, int span_n, int trimChar) {
		int t22089_s = CharSpan.endOfCharSpanIntChar(span_a, span_o, span_n, 0, trimChar);
		return span_o * 67108864 + t22089_s;
	}

	static int trimEndCharSpanCharSpan(Uint16List span_a, int span_o, int span_n, Uint16List trimChars_a, int trimChars_o, int trimChars_n) {
		int t22090_s = (trimChars_n == 0) ? CharSpan.end(span_a, span_o, span_n, 0, span_n) : CharSpan.endOfCharSpanIntCharSpan(span_a, span_o, span_n, 0, trimChars_a, trimChars_o, trimChars_n);
		return span_o * 67108864 + t22090_s;
	}

	static bool isText(Uint16List span_a, int span_o, int span_n, String text) {
		if (span_n != text.length) {
			return false;
		}
		for (int i = 0; i < text.length; i++) {
			if (span_a[span_o + i] != text.codeUnitAt(i)) {
				return false;
			}
		}
		return true;
	}

	static int splitCharSpanRangeSpanCharBoolBool(Uint16List source_a, int source_o, int source_n, List<Range?> destination_a, int destination_o, int destination_n, int separator, bool removeEmpty, bool trim) {
		return CharSpan.splitParts(source_a, source_o, source_n, destination_a, destination_o, destination_n, separator, Uint16List.fromList([]), 0, 0, 0, removeEmpty, trim);
	}

	static int splitCharSpanRangeSpanCharSpanBoolBool(Uint16List source_a, int source_o, int source_n, List<Range?> destination_a, int destination_o, int destination_n, Uint16List separator_a, int separator_o, int separator_n, bool removeEmpty, bool trim) {
		return CharSpan.splitParts(source_a, source_o, source_n, destination_a, destination_o, destination_n, 0, separator_a, separator_o, separator_n, 1, removeEmpty, trim);
	}

	static int splitAny(Uint16List source_a, int source_o, int source_n, List<Range?> destination_a, int destination_o, int destination_n, Uint16List separators_a, int separators_o, int separators_n, bool removeEmpty, bool trim) {
		return CharSpan.splitParts(source_a, source_o, source_n, destination_a, destination_o, destination_n, 0, separators_a, separators_o, separators_n, 2, removeEmpty, trim);
	}

	static int splitParts(Uint16List source_a, int source_o, int source_n, List<Range?> destination_a, int destination_o, int destination_n, int separator, Uint16List separators_a, int separators_o, int separators_n, int kind, bool removeEmpty, bool trim) {
		if (destination_n == 0) {
			return 0;
		}
		if (source_n == 0) {
			if (removeEmpty) {
				return 0;
			}
			destination_a[destination_o] = Range.of();
			return 1;
		}
		int count = 0;
		int start = 0;
		if ((destination_n > 1) && (!((kind == 1) && (separators_n == 0)))) {
			int at = 0;
			while (at < source_n) {
				int length = CharSpan.separatorAt(source_a, source_o, source_n, at, separator, separators_a, separators_o, separators_n, kind);
				if (length == 0) {
					at++;
					continue;
				}
				int first = start;
				int last = at;
				if (trim) {
					first = CharSpan.start(source_a, source_o, source_n, first, last);
					last = CharSpan.end(source_a, source_o, source_n, first, last);
				}
				start = at + length;
				at = start;
				if ((first != last) || (!removeEmpty)) {
					destination_a[destination_o + count] = Range.ofIndexIndex(Index.ofIntBool(first, false), Index.ofIntBool(last, false));
					count++;
					if (count == (destination_n - 1)) {
						start = CharSpan.skipEmpty(source_a, source_o, source_n, start, separator, separators_a, separators_o, separators_n, kind, removeEmpty, trim);
						break;
					}
				}
			}
		}
		int from = start;
		int end = source_n;
		if (trim) {
			from = CharSpan.start(source_a, source_o, source_n, from, end);
			end = CharSpan.end(source_a, source_o, source_n, from, end);
		}
		if ((from != end) || (!removeEmpty)) {
			destination_a[destination_o + count] = Range.ofIndexIndex(Index.ofIntBool(from, false), Index.ofIntBool(end, false));
			count++;
		}
		return count;
	}

	static int skipEmpty(Uint16List source_a, int source_o, int source_n, int start, int separator, Uint16List separators_a, int separators_o, int separators_n, int kind, bool removeEmpty, bool trim) {
		while (removeEmpty && (start < source_n)) {
			int skipped = start;
			if (trim) {
				while (((skipped < source_n) && CharIsWhiteSpace.isWhiteSpace(source_a[source_o + skipped])) && (CharSpan.separatorAt(source_a, source_o, source_n, skipped, separator, separators_a, separators_o, separators_n, kind) == 0)) {
					skipped++;
				}
			}
			int next = (skipped < source_n) ? CharSpan.separatorAt(source_a, source_o, source_n, skipped, separator, separators_a, separators_o, separators_n, kind) : 0;
			if (next == 0) {
				return start;
			}
			start = skipped + next;
		}
		return start;
	}

	static int separatorAt(Uint16List source_a, int source_o, int source_n, int at, int separator, Uint16List separators_a, int separators_o, int separators_n, int kind) {
		if (kind == 0) {
			return (source_a[source_o + at] == separator) ? 1 : 0;
		}
		if (kind == 2) {
			if (separators_n == 0) {
				return CharIsWhiteSpace.isWhiteSpace(source_a[source_o + at]) ? 1 : 0;
			}
			return CharSpan.containsCharSpanChar(separators_a, separators_o, separators_n, source_a[source_o + at]) ? 1 : 0;
		}
		return (((at + separators_n) <= source_n) && CharSpan.same(source_a, source_o, source_n, at, separators_a, separators_o, separators_n)) ? separators_n : 0;
	}

	static bool same(Uint16List span_a, int span_o, int span_n, int at, Uint16List value_a, int value_o, int value_n) {
		for (int i = 0; i < value_n; i++) {
			if (span_a[span_o + (at + i)] != value_a[value_o + i]) {
				return false;
			}
		}
		return true;
	}

	static bool sameIgnoreCase(Uint16List span_a, int span_o, int span_n, int at, Uint16List value_a, int value_o, int value_n) {
		for (int i = 0; i < value_n; i++) {
			int x = span_a[span_o + (at + i)];
			int y = value_a[value_o + i];
			if ((((i + 1) < value_n) && CharSpan.isPair(x, span_a[span_o + ((at + i) + 1)])) && CharSpan.isPair(y, value_a[value_o + (i + 1)])) {
				if (InvariantCase.toUpperInvariantString(String.fromCharCodes(span_a, span_o + (at + i), (span_o + (at + i)) + 2)) != InvariantCase.toUpperInvariantString(String.fromCharCodes(value_a, value_o + i, (value_o + i) + 2))) {
					return false;
				}
				i++;
			} else if ((x != y) && (CharSpan.fold(x) != CharSpan.fold(y))) {
				return false;
			}
		}
		return true;
	}

	static bool inRange(int c, int lowInclusive, int highInclusive) {
		return ((c - lowInclusive) & 65535) <= ((highInclusive - lowInclusive) & 65535);
	}

	static bool isPair(int high, int low) {
		return (((high >= 55296) && (high <= 56319)) && (low >= 56320)) && (low <= 57343);
	}

	static int fold(int c) {
		return (c == 383) ? c : InvariantCase.toUpperInvariantChar(c);
	}

	static int start(Uint16List span_a, int span_o, int span_n, int start, int end) {
		while ((start < end) && CharIsWhiteSpace.isWhiteSpace(span_a[span_o + start])) {
			start++;
		}
		return start;
	}

	static int end(Uint16List span_a, int span_o, int span_n, int start, int end) {
		while ((end > start) && CharIsWhiteSpace.isWhiteSpace(span_a[span_o + (end - 1)])) {
			end--;
		}
		return end;
	}

	static int startOfCharSpanChar(Uint16List span_a, int span_o, int span_n, int trimChar) {
		int start = 0;
		while ((start < span_n) && (span_a[span_o + start] == trimChar)) {
			start++;
		}
		return start;
	}

	static int endOfCharSpanIntChar(Uint16List span_a, int span_o, int span_n, int start, int trimChar) {
		int end = span_n;
		while ((end > start) && (span_a[span_o + (end - 1)] == trimChar)) {
			end--;
		}
		return end;
	}

	static int startOfCharSpanCharSpan(Uint16List span_a, int span_o, int span_n, Uint16List trimChars_a, int trimChars_o, int trimChars_n) {
		int start = 0;
		while ((start < span_n) && CharSpan.containsCharSpanChar(trimChars_a, trimChars_o, trimChars_n, span_a[span_o + start])) {
			start++;
		}
		return start;
	}

	static int endOfCharSpanIntCharSpan(Uint16List span_a, int span_o, int span_n, int start, Uint16List trimChars_a, int trimChars_o, int trimChars_n) {
		int end = span_n;
		while ((end > start) && CharSpan.containsCharSpanChar(trimChars_a, trimChars_o, trimChars_n, span_a[span_o + (end - 1)])) {
			end--;
		}
		return end;
	}
}
