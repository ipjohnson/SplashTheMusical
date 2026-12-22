// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'char_memory.dart';
import 'index.dart';

final class Range {
	Index _start = Index();
	Index _end = Index();

	Range.of() {
		this._start = Index.start;
		this._end = Index.start;
	}

	Range.ofIndexIndex(Index start, Index end) {
		this._start = start;
		this._end = end;
	}

	Range._copy(Range other) {
		this._start = other._start;
		this._end = other._end;
	}

	Range copy() {
		return Range._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is Range && this._start == other._start && this._end == other._end;
	}

	@override
	int get hashCode => Object.hash(this._start, this._end);

	Index get start {
		return this._start;
	}

	Index get end {
		return this._end;
	}

	static Range get all {
		return Range.ofIndexIndex(Index.start, Index.end);
	}

	static Range startAt(Index start) {
		return Range.ofIndexIndex(start, Index.end);
	}

	static Range endAt(Index end) {
		return Range.ofIndexIndex(Index.start, end);
	}

	String toUtf16String() {
		return "${this._start.toUtf16String()}..${this._end.toUtf16String()}";
	}

	String sliceOf(String text) {
		int start = this.offset(text.length);
		int t22108_b = this._end.getOffset(text.length) - start;
		return text.substring(start, start + t22108_b);
	}

	CharMemory memoryOf(String text) {
		int start = this.offset(text.length);
		return CharMemory.ofStringIntInt(text, start, this._end.getOffset(text.length) - start);
	}

	int offsetIn(int length) {
		return this.offset(length);
	}

	int lengthIn(int length) {
		return this._end.getOffset(length) - this.offset(length);
	}

	static List<Range?> newArray(int count) {
		List<Range?> made = List<Range?>.filled(count, null);
		Range zero = Range.of();
		for (int i = 0; i < count; i++) {
			made[i] = zero;
		}
		return made;
	}

	int offset(int length) {
		int start = this._start.getOffset(length);
		int end = this._end.getOffset(length);
		if ((((end < 0) || (end > length)) || (start < 0)) || (start > end)) {
			throw ArgumentError("ArgumentOutOfRangeException: length");
		}
		return start;
	}
}
