// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class OpenTypeKerningGlyphRangesBuilder {
	final List<(int, int, int)> _ranges = <(int, int, int)>[];
	bool _consecutive = false;

	void add(int start, int end, int value, bool consecutive) {
		this._consecutive = consecutive;
		if (start > end) {
			return;
		}
		if (this._ranges.length > 0) {
			(int, int, int) t21763_t = this._ranges[this._ranges.length - 1];
			int lastStart = t21763_t.$1;
			int lastEnd = t21763_t.$2;
			int lastValue = t21763_t.$3;
			bool follows = consecutive ? (value == (lastValue + (start - lastStart))) : (value == lastValue);
			if ((start == (lastEnd + 1)) && follows) {
				this._ranges[this._ranges.length - 1] = (lastStart, end, lastValue);
				return;
			}
		}
		this._ranges.add((start, end, value));
	}

	OpenTypeKerningGlyphRanges build() {
		this._ranges.sort(((int, int, int) a, (int, int, int) b) => a.$1.compareTo(b.$1));
		Int32List starts = Int32List(this._ranges.length);
		Int32List ends = Int32List(this._ranges.length);
		Int32List values = Int32List(this._ranges.length);
		for (int i = 0; i < this._ranges.length; i++) {
			(int, int, int) t21764_t = this._ranges[i];
			starts[i] = t21764_t.$1;
			ends[i] = t21764_t.$2;
			values[i] = t21764_t.$3;
		}
		return OpenTypeKerningGlyphRanges(starts, ends, values, this._consecutive);
	}
}
