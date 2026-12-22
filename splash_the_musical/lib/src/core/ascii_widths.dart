// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AsciiWidths {
	static const int First = 32;
	static const int Count = 95;
	late final Int32List _advances;
	Int32List? _kerningIndexes = null;
	late final Int32List _kerningValues;
	late final Int32List _glyphs;

	AsciiWidths(Int32List advances, Int32List kerning, Int32List glyphs) {
		this._advances = advances;
		this._glyphs = glyphs;
		List<int> values = <int>[0];
		Int32List indexes = Int32List(kerning.length);
		for (int at = 0; at < kerning.length; at++) {
			int value = kerning[at];
			int index = values.indexOf(value);
			if (index < 0) {
				index = values.length;
				values.add(value);
			}
			if (index > 255) {
				this._kerningIndexes = null;
				this._kerningValues = kerning;
				return;
			}
			indexes[at] = index & 0xFF;
		}
		this._kerningIndexes = indexes;
		this._kerningValues = Int32List.fromList(<int>[...values]);
	}

	static bool holds(int c) {
		return ((c - 32).toUnsigned(32)) < 95;
	}

	static AsciiWidths ofFontFace(FontFace face) {
		Int32List advances = Int32List(95);
		Int32List kerning = Int32List(9025);
		for (int left = 0; left < 95; left++) {
			advances[left] = face.advance((32 + left) & 0xFFFF);
			for (int right = 0; right < 95; right++) {
				kerning[(left * 95) + right] = face.kerning((32 + left) & 0xFFFF, (32 + right) & 0xFFFF);
			}
		}
		return AsciiWidths(advances, kerning, Int32List.fromList([]));
	}

	static AsciiWidths ofOpenTypeFont(OpenTypeFont face) {
		Int32List advances = Int32List(95);
		Int32List glyphs = Int32List(95);
		for (int i = 0; i < 95; i++) {
			glyphs[i] = face.characters.glyph(32 + i);
			advances[i] = (glyphs[i] == 0) ? (-1) : face.advance(glyphs[i]);
		}
		Int32List kerning = Int32List(9025);
		for (int left = 0; left < 95; left++) {
			for (int right = 0; right < 95; right++) {
				if ((glyphs[left] != 0) && (glyphs[right] != 0)) {
					kerning[(left * 95) + right] = face.kerning.kerning(glyphs[left], glyphs[right]);
				}
			}
		}
		return AsciiWidths(advances, kerning, glyphs);
	}

	int glyph(int c) {
		return this._glyphs[c - 32];
	}

	int advance(int c) {
		return this._advances[c - 32];
	}

	int kerning(int left, int right) {
		int at = ((left - 32) * 95) + (right - 32);
		Int32List? indexes = null;
		return ((indexes = this._kerningIndexes) != null) ? this._kerningValues[indexes![at]] : this._kerningValues[at];
	}

	static AsciiWidths publish(List<AsciiWidths?> tables, int index, AsciiWidths table) {
		return (() {
			AsciiWidths? t14_atomic = tables[index];
			if (identical(t14_atomic, null)) {
				tables[index] = table;
			}
			return t14_atomic;
		})() ?? table;
	}
}
