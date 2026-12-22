// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class OpenTypeKerningGposReader {
	final Map<int, OpenTypeKerningPairAdjustment> _subtables = <int, OpenTypeKerningPairAdjustment>{};
	final Map<int, OpenTypeKerningGlyphRanges> _coverages = <int, OpenTypeKerningGlyphRanges>{};
	final Map<int, OpenTypeKerningGlyphRanges> _classes = <int, OpenTypeKerningGlyphRanges>{};
	final Map<int, (int, int)> _pairSets = <int, (int, int)>{};
	int _budget = 0;

	OpenTypeKerningGposReader(int length) {
		this._budget = length;
	}

	OpenTypeKerningPairAdjustment pairAdjustment(FontData gpos, int offset) {
		List<OpenTypeKerningPairAdjustment?> known = List<OpenTypeKerningPairAdjustment?>.filled(1, null);
		if (dictionaryTryGetValue<int, OpenTypeKerningPairAdjustment>(this._subtables, offset, known, null)) {
			return known[0]!;
		}
		FontData subtable = gpos.from(offset);
		int format = subtable.u16(0);
		OpenTypeKerningGlyphRanges coverage = this.coverage(gpos, offset + (subtable.u16(2)));
		int format1 = subtable.u16(4);
		int format2 = subtable.u16(6);
		int size1 = OpenTypeKerningGposReader.valueSize(format1);
		int size2 = OpenTypeKerningGposReader.valueSize(format2);
		int advance1 = OpenTypeKerningGposReader.advanceAt(format1);
		int advance2 = OpenTypeKerningGposReader.advanceAt(format2);
		OpenTypeKerningPairAdjustment result;
		if (format == 1) {
			int setCount = subtable.u16(8);
			subtable.require(10, setCount, 2);
			List<int> seconds = <int>[];
			List<int> values = <int>[];
			List<int> starts = <int>[];
			List<int> counts = <int>[];
			for (int i = 0; i < setCount; i++) {
				int setOffset = offset + (subtable.u16(10 + (2 * i)));
				List<(int, int)?> known2 = List<(int, int)?>.filled(1, null);
				if (!(dictionaryTryGetValue<int, (int, int)>(this._pairSets, setOffset, known2, (0, 0)))) {
					FontData set = gpos.from(setOffset);
					int count = set.u16(0);
					int recordSize = (2 + size1) + size2;
					set.require(2, count, recordSize);
					this.spend(count);
					List<(int, int)> pairs = <(int, int)>[];
					for (int p = 0; p < count; p++) {
						int record = 2 + (p * recordSize);
						int value = ((advance1 >= 0) ? set.s16((record + 2) + advance1) : 0) + ((advance2 >= 0) ? set.s16(((record + 2) + size1) + advance2) : 0);
						pairs.add((set.u16(record) & 0xFFFF, value.toSigned(16)));
					}
					pairs.sort(((int, int) a, (int, int) b) => a.$1 - b.$1);
					known2[0] = (seconds.length, count);
					List<(int, int)> t21757_l = pairs;
					int t21758_n = t21757_l.length;
					for (int t21759_i = 0; t21759_i < t21758_n; t21759_i++) {
						(int, int) t21760_e = t21757_l[t21759_i];
						int second = t21760_e.$1;
						int value = t21760_e.$2;
						{
							seconds.add(second);
							values.add(value);
						}
					}
					this._pairSets[setOffset] = known2[0]!;
				}
				starts.add(known2[0]!.$1);
				counts.add(known2[0]!.$2);
			}
			result = OpenTypeKerningPairSets(coverage, Int32List.fromList(<int>[...starts]), Int32List.fromList(<int>[...counts]), Int32List.fromList(<int>[...seconds]), Int32List.fromList(<int>[...values]));
			this._pairSets.clear();
		} else if (format == 2) {
			OpenTypeKerningGlyphRanges class1 = this.classDefinition(gpos, offset + (subtable.u16(8)));
			OpenTypeKerningGlyphRanges class2 = this.classDefinition(gpos, offset + (subtable.u16(10)));
			int class1Count = subtable.u16(12);
			int class2Count = subtable.u16(14);
			Int32List values = Int32List.fromList([]);
			if ((advance1 >= 0) || (advance2 >= 0)) {
				int recordSize = size1 + size2;
				subtable.require(16, (class1Count) * (class2Count), recordSize);
				this.spend((class1Count) * (class2Count));
				values = Int32List(class1Count * class2Count);
				for (int i = 0; i < values.length; i++) {
					int record = 16 + ((i) * (recordSize));
					values[i] = (((advance1 >= 0) ? subtable.s16(record + (advance1)) : 0) + ((advance2 >= 0) ? subtable.s16((record + (size1)) + (advance2)) : 0)).toSigned(16);
				}
			}
			result = OpenTypeKerningClassPairs(coverage, class1, class2, class1Count, class2Count, values);
		} else {
			throw gpos.invalid("has a pair adjustment subtable of format ${format}");
		}
		this._subtables[offset] = result;
		return result;
	}

	OpenTypeKerningGlyphRanges coverage(FontData gpos, int offset) {
		List<OpenTypeKerningGlyphRanges?> known = List<OpenTypeKerningGlyphRanges?>.filled(1, null);
		if (dictionaryTryGetValue<int, OpenTypeKerningGlyphRanges>(this._coverages, offset, known, null)) {
			return known[0]!;
		}
		FontData table = gpos.from(offset);
		int format = table.u16(0);
		int count = table.u16(2);
		OpenTypeKerningGlyphRangesBuilder ranges = OpenTypeKerningGlyphRangesBuilder();
		if (format == 1) {
			table.require(4, count, 2);
			this.spend(count);
			for (int i = 0; i < count; i++) {
				int glyph = table.u16(4 + (2 * i));
				ranges.add(glyph, glyph, i, true);
			}
		} else if (format == 2) {
			table.require(4, count, 6);
			this.spend(count);
			for (int i = 0; i < count; i++) {
				int record = 4 + (6 * i);
				ranges.add(table.u16(record), table.u16(record + 2), table.u16(record + 4), true);
			}
		} else {
			throw gpos.invalid("has a coverage table of format ${format}");
		}
		OpenTypeKerningGlyphRanges t21761_b = ranges.build();
		this._coverages[offset] = t21761_b;
		return t21761_b;
	}

	OpenTypeKerningGlyphRanges classDefinition(FontData gpos, int offset) {
		List<OpenTypeKerningGlyphRanges?> known = List<OpenTypeKerningGlyphRanges?>.filled(1, null);
		if (dictionaryTryGetValue<int, OpenTypeKerningGlyphRanges>(this._classes, offset, known, null)) {
			return known[0]!;
		}
		FontData table = gpos.from(offset);
		int format = table.u16(0);
		OpenTypeKerningGlyphRangesBuilder ranges = OpenTypeKerningGlyphRangesBuilder();
		if (format == 1) {
			int start = table.u16(2);
			int count = table.u16(4);
			table.require(6, count, 2);
			this.spend(count);
			for (int i = 0; (i < count) && ((start + i) <= 65535); i++) {
				int value = table.u16(6 + (2 * i));
				ranges.add(start + i, start + i, value, false);
			}
		} else if (format == 2) {
			int count = table.u16(2);
			table.require(4, count, 6);
			this.spend(count);
			for (int i = 0; i < count; i++) {
				int record = 4 + (6 * i);
				ranges.add(table.u16(record), table.u16(record + 2), table.u16(record + 4), false);
			}
		} else {
			throw gpos.invalid("has a class definition of format ${format}");
		}
		OpenTypeKerningGlyphRanges t21762_b = ranges.build();
		this._classes[offset] = t21762_b;
		return t21762_b;
	}

	void spend(int values) {
		this._budget -= values;
		if (this._budget < 0) {
			throw InvalidDataException("The font's GPOS table has overlapping kerning records.");
		}
	}

	static int valueSize(int format) {
		return 2 * BitCount.popCount((format.toUnsigned(32)) & 255);
	}

	static int advanceAt(int format) {
		return ((format & 4) == 0) ? (-1) : (2 * BitCount.popCount((format.toUnsigned(32)) & 3));
	}
}
