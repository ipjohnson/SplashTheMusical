// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class OpenTypeKerningGlyphRanges {
	late final Int32List _starts;
	late final Int32List _ends;
	late final Int32List _values;
	bool _consecutive = false;

	OpenTypeKerningGlyphRanges(Int32List starts, Int32List ends, Int32List values, bool consecutive) {
		this._starts = starts;
		this._ends = ends;
		this._values = values;
		this._consecutive = consecutive;
	}

	int find(int glyph) {
		int lo = 0;
		int hi = this._starts.length - 1;
		while (lo <= hi) {
			int mid = (((lo + hi).toUnsigned(32)) >> 1).toSigned(32);
			if (glyph < this._starts[mid]) {
				hi = mid - 1;
			} else if (glyph > this._ends[mid]) {
				lo = mid + 1;
			} else {
				return this._consecutive ? (this._values[mid] + (glyph - this._starts[mid])) : this._values[mid];
			}
		}
		return -1;
	}
}
