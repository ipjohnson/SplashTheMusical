// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FontFace {
	int unitsPerEm = 0;
	int ascender = 0;
	int descender = 0;
	int xHeight = 0;
	int fallbackAdvance = 0;
	late Int32List rangeStarts_a;
	int _rangeStarts_o = 0;
	int _rangeStarts_n = 0;
	late Int32List rangeEnds_a;
	int _rangeEnds_o = 0;
	int _rangeEnds_n = 0;
	late Int32List rangeOffsets_a;
	int _rangeOffsets_o = 0;
	int _rangeOffsets_n = 0;
	late Int32List advances_a;
	int _advances_o = 0;
	int _advances_n = 0;
	late Int32List kerningPairs_a;
	int _kerningPairs_o = 0;
	int _kerningPairs_n = 0;
	late Int32List kerningValues_a;
	int _kerningValues_o = 0;
	int _kerningValues_n = 0;
	late Int32List ink_a;
	int _ink_o = 0;
	int _ink_n = 0;

	FontFace.ofIntIntIntIntIntByteSpanByteSpanByteSpanByteSpanByteSpanByteSpanByteSpan(int unitsPerEm, int ascender, int descender, int xHeight, int fallbackAdvance, Int32List rangeStarts_a, int rangeStarts_o, int rangeStarts_n, Int32List rangeEnds_a, int rangeEnds_o, int rangeEnds_n, Int32List rangeOffsets_a, int rangeOffsets_o, int rangeOffsets_n, Int32List advances_a, int advances_o, int advances_n, Int32List kerningPairs_a, int kerningPairs_o, int kerningPairs_n, Int32List kerningValues_a, int kerningValues_o, int kerningValues_n, Int32List ink_a, int ink_o, int ink_n) {
		this.unitsPerEm = unitsPerEm;
		this.ascender = ascender;
		this.descender = descender;
		this.xHeight = xHeight;
		this.fallbackAdvance = fallbackAdvance;
		int t21653_o = rangeStarts_o;
		int t21654_n = rangeStarts_n;
		this.rangeStarts_a = rangeStarts_a;
		this._rangeStarts_o = t21653_o;
		this._rangeStarts_n = t21654_n;
		int t21655_o = rangeEnds_o;
		int t21656_n = rangeEnds_n;
		this.rangeEnds_a = rangeEnds_a;
		this._rangeEnds_o = t21655_o;
		this._rangeEnds_n = t21656_n;
		int t21657_o = rangeOffsets_o;
		int t21658_n = rangeOffsets_n;
		this.rangeOffsets_a = rangeOffsets_a;
		this._rangeOffsets_o = t21657_o;
		this._rangeOffsets_n = t21658_n;
		int t21659_o = advances_o;
		int t21660_n = advances_n;
		this.advances_a = advances_a;
		this._advances_o = t21659_o;
		this._advances_n = t21660_n;
		int t21661_o = kerningPairs_o;
		int t21662_n = kerningPairs_n;
		this.kerningPairs_a = kerningPairs_a;
		this._kerningPairs_o = t21661_o;
		this._kerningPairs_n = t21662_n;
		int t21663_o = kerningValues_o;
		int t21664_n = kerningValues_n;
		this.kerningValues_a = kerningValues_a;
		this._kerningValues_o = t21663_o;
		this._kerningValues_n = t21664_n;
		int t21665_o = ink_o;
		int t21666_n = ink_n;
		this.ink_a = ink_a;
		this._ink_o = t21665_o;
		this._ink_n = t21666_n;
	}

	FontFace();

	bool ink(int c, Int32List xMin, Int32List yMin, Int32List xMax, Int32List yMax) {
		int at = 8 * (c - 32);
		if (((c < 32) || (c > 126)) || ((at + 8) > this._ink_n)) {
			xMin[0] = yMin[0] = xMax[0] = yMax[0] = 0;
			return false;
		}
		xMin[0] = BinaryPrimitives.readInt16LittleEndian(this.ink_a, this._ink_o + at, this._ink_n - at);
		yMin[0] = BinaryPrimitives.readInt16LittleEndian(this.ink_a, this._ink_o + (at + 2), this._ink_n - (at + 2));
		xMax[0] = BinaryPrimitives.readInt16LittleEndian(this.ink_a, this._ink_o + (at + 4), this._ink_n - (at + 4));
		yMax[0] = BinaryPrimitives.readInt16LittleEndian(this.ink_a, this._ink_o + (at + 6), this._ink_n - (at + 6));
		return true;
	}

	int advance(int c) {
		int first = FontFace.u16(this.rangeStarts_a, this._rangeStarts_o, this._rangeStarts_n, 0);
		if (((c - first).toUnsigned(32)) <= ((FontFace.u16(this.rangeEnds_a, this._rangeEnds_o, this._rangeEnds_n, 0) - first).toUnsigned(32))) {
			return FontFace.u16(this.advances_a, this._advances_o, this._advances_n, c - first);
		}
		int lo = 0;
		int hi = (this._rangeStarts_n ~/ 2) - 1;
		while (lo <= hi) {
			int mid = (((lo + hi).toUnsigned(32)) >> 1).toSigned(32);
			if (c < FontFace.u16(this.rangeStarts_a, this._rangeStarts_o, this._rangeStarts_n, mid)) {
				hi = mid - 1;
			} else if (c > FontFace.u16(this.rangeEnds_a, this._rangeEnds_o, this._rangeEnds_n, mid)) {
				lo = mid + 1;
			} else {
				return FontFace.u16(this.advances_a, this._advances_o, this._advances_n, FontFace.u16(this.rangeOffsets_a, this._rangeOffsets_o, this._rangeOffsets_n, mid) + (c - FontFace.u16(this.rangeStarts_a, this._rangeStarts_o, this._rangeStarts_n, mid)));
			}
		}
		return -1;
	}

	int kerning(int left, int right) {
		int pair = (((left.toUnsigned(32)) << 16).toUnsigned(32)) | (right.toUnsigned(32));
		int lo = 0;
		int hi = (this._kerningPairs_n ~/ 4) - 1;
		while (lo <= hi) {
			int mid = (((lo + hi).toUnsigned(32)) >> 1).toSigned(32);
			int value = BinaryPrimitives.readUInt32LittleEndian(this.kerningPairs_a, this._kerningPairs_o + (4 * mid), this._kerningPairs_n - (4 * mid));
			if (pair < value) {
				hi = mid - 1;
			} else if (pair > value) {
				lo = mid + 1;
			} else {
				return BinaryPrimitives.readInt16LittleEndian(this.kerningValues_a, this._kerningValues_o + (2 * mid), this._kerningValues_n - (2 * mid));
			}
		}
		return 0;
	}

	static int u16(Int32List table_a, int table_o, int table_n, int index) {
		return BinaryPrimitives.readUInt16LittleEndian(table_a, table_o + (2 * index), table_n - (2 * index));
	}
}
