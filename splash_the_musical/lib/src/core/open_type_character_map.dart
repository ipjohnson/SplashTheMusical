// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class OpenTypeCharacterMap {
	late final Int32List _ascii;
	late final Int32List _starts;
	late final Int32List _ends;
	late final Int32List _glyphs;

	OpenTypeCharacterMap(List<int> starts, List<int> ends, List<int> glyphs) {
		this._starts = Int32List.fromList(<int>[...starts]);
		this._ends = Int32List.fromList(<int>[...ends]);
		this._glyphs = Int32List.fromList(<int>[...glyphs]);
		this._ascii = Int32List(128);
		for (int c = 0; c < 128; c++) {
			this._ascii[c] = this.search(c) & 0xFFFF;
		}
	}

	int get runCount {
		return this._starts.length;
	}

	(int, int, int) run(int index) {
		return (this._starts[index], this._ends[index], this._glyphs[index]);
	}

	int glyph(int codePoint) {
		return ((codePoint.toUnsigned(32)) < 128) ? this._ascii[codePoint] : this.search(codePoint);
	}

	static OpenTypeCharacterMap read(FontData cmap) {
		int count = cmap.u16(2);
		cmap.require(4, count, 8);
		int format12 = -1;
		int format4 = -1;
		for (int i = 0; i < count; i++) {
			int record = 4 + (8 * i);
			int platform = cmap.u16(record);
			int encoding = cmap.u16(record + 2);
			int offset = cmap.u32(record + 4);
			int format = cmap.u16(offset);
			bool full = ((platform == 3) && (encoding == 10)) || ((platform == 0) && ((encoding == 4) || (encoding == 6)));
			bool bmp = ((platform == 3) && (encoding == 1)) || ((platform == 0) && (encoding <= 3));
			if (((format == 12) && full) && (format12 < 0)) {
				format12 = offset;
			} else if (((format == 4) && bmp) && ((format4 < 0) || ((platform == 3) && (encoding == 1)))) {
				format4 = offset;
			}
		}
		List<int> starts = <int>[];
		List<int> ends = <int>[];
		List<int> glyphs = <int>[];
		if (format12 >= 0) {
			OpenTypeCharacterMap.format12(cmap.from(format12), starts, ends, glyphs);
		} else if (format4 >= 0) {
			OpenTypeCharacterMap.format4(cmap.from(format4), starts, ends, glyphs);
		} else {
			throw cmap.invalid("has no Unicode subtable of format 4 or 12");
		}
		return OpenTypeCharacterMap(starts, ends, glyphs);
	}

	static void format4(FontData table, List<int> starts, List<int> ends, List<int> glyphs) {
		int segments = table.u16(6) ~/ 2;
		int endsAt = 14;
		int startsAt = (endsAt + (2 * segments)) + 2;
		int deltasAt = startsAt + (2 * segments);
		int rangeOffsetsAt = deltasAt + (2 * segments);
		table.require(rangeOffsetsAt, segments, 2);
		int next = 0;
		for (int s = 0; s < segments; s++) {
			int end = math.min(table.u16(endsAt + (2 * s)), 65534);
			int first = table.u16(startsAt + (2 * s));
			int start = math.max(first, next);
			int delta = table.s16(deltasAt + (2 * s));
			int rangeOffset = table.u16(rangeOffsetsAt + (2 * s));
			for (int c = start; c <= end; c++) {
				int glyph;
				if (rangeOffset == 0) {
					glyph = (c + delta) & 65535;
				} else {
					glyph = table.u16(((rangeOffsetsAt + (2 * s)) + rangeOffset) + (2 * (c - first)));
					if (glyph != 0) {
						glyph = (glyph + delta) & 65535;
					}
				}
				if (glyph != 0) {
					OpenTypeCharacterMap.add(c, c, glyph, starts, ends, glyphs);
				}
			}
			next = math.max(next, end + 1);
		}
	}

	static void format12(FontData table, List<int> starts, List<int> ends, List<int> glyphs) {
		int count = table.u32(12);
		table.require(16, count, 12);
		int next = 0;
		for (int g = 0; g < (count); g++) {
			int record = 16 + (12 * g);
			int start = table.u32(record);
			int end = math.min(table.u32(record + 4), 1114111);
			int glyph = table.u32(record + 8);
			if (start < next) {
				glyph += next - start;
				start = next;
			}
			end = math.min(end, start + (65535 - glyph));
			if (start <= end) {
				if (glyph == 0) {
					glyph = 1;
					start++;
				}
				if (start <= end) {
					OpenTypeCharacterMap.add(start.toSigned(32), end.toSigned(32), glyph.toSigned(32), starts, ends, glyphs);
				}
				next = end + 1;
			}
		}
	}

	static void add(int start, int end, int glyph, List<int> starts, List<int> ends, List<int> glyphs) {
		if (((ends.length > 0) && (start == (ends[ends.length - 1] + 1))) && (glyph == (glyphs[glyphs.length - 1] + (start - starts[starts.length - 1])))) {
			ends[ends.length - 1] = end;
			return;
		}
		starts.add(start);
		ends.add(end);
		glyphs.add(glyph);
	}

	int search(int codePoint) {
		int lo = 0;
		int hi = this._starts.length - 1;
		while (lo <= hi) {
			int mid = (((lo + hi).toUnsigned(32)) >> 1).toSigned(32);
			if (codePoint < this._starts[mid]) {
				hi = mid - 1;
			} else if (codePoint > this._ends[mid]) {
				lo = mid + 1;
			} else {
				return this._glyphs[mid] + (codePoint - this._starts[mid]);
			}
		}
		return 0;
	}
}
