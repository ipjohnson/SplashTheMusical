// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FontTableTextMeasurer implements ITextMeasurer {
	final List<AsciiWidths?> _ascii = List<AsciiWidths?>.filled(8, null);
	final List<FontTableTextMeasurerFamilyChoice?> _families = List<FontTableTextMeasurerFamilyChoice?>.filled(8, null);

	TextMetrics measure(Uint16List text_a, int text_o, int text_n, FontSpec font) {
		int family = this.familyOf(font.family);
		int index = ((4 * family) + ((font.weight > 500) ? 1 : 0)) + ((font.style == 0) ? 0 : 2);
		FontFace face = FontTables.face(index);
		AsciiWidths ascii = this._ascii[index] ?? AsciiWidths.publish(this._ascii, index, AsciiWidths.ofFontFace(face));
		int units = 0;
		int previous = 0;
		for (int i = 0; i < text_n; i++) {
			int c = text_a[text_o + i];
			if (AsciiWidths.holds(c)) {
				int width = ascii.advance(c);
				if (width >= 0) {
					units += width + ((previous == 0) ? 0 : (AsciiWidths.holds(previous) ? ascii.kerning(previous, c) : face.kerning(previous, c)));
					previous = c;
					continue;
				}
			}
			int advance = face.advance(c);
			if (advance >= 0) {
				units += advance + ((previous == 0) ? 0 : face.kerning(previous, c));
				previous = c;
				continue;
			}
			previous = 0;
			if ((CharSurrogate.isHighSurrogate(c) && ((i + 1) < text_n)) && CharSurrogate.isLowSurrogate(text_a[text_o + (i + 1)])) {
				units += FontTableTextMeasurer.fallback(CharSurrogate.convertToUtf32(c, text_a[text_o + (i + 1)]), face.unitsPerEm, face.fallbackAdvance);
				i++;
			} else {
				units += FontTableTextMeasurer.fallback(c, face.unitsPerEm, face.fallbackAdvance);
			}
		}
		double scale = font.size / (face.unitsPerEm.toDouble());
		TextMetrics t22627_new = TextMetrics.ofDoubleDoubleDouble((units.toDouble()) * scale, (face.ascender.toDouble()) * scale, ((-face.descender).toDouble()) * scale);
		t22627_new.xHeight = (face.xHeight.toDouble()) * scale;
		return t22627_new;
	}

	TextInk? ink(Uint16List text_a, int text_o, int text_n, FontSpec font) {
		FontFace face = FontTables.face(((4 * this.familyOf(font.family)) + ((font.weight > 500) ? 1 : 0)) + ((font.style == 0) ? 0 : 2));
		int pen = 0;
		int left = 2147483647;
		int top = 2147483647;
		int right = -2147483648;
		int bottom = -2147483648;
		int previous = 0;
		for (int i = 0; i < text_n; i++) {
			int c = text_a[text_o + i];
			int advance = face.advance(c);
			if (advance < 0) {
				previous = 0;
				if ((CharSurrogate.isHighSurrogate(c) && ((i + 1) < text_n)) && CharSurrogate.isLowSurrogate(text_a[text_o + (i + 1)])) {
					pen += FontTableTextMeasurer.fallback(CharSurrogate.convertToUtf32(c, text_a[text_o + (i + 1)]), face.unitsPerEm, face.fallbackAdvance);
					i++;
				} else {
					pen += FontTableTextMeasurer.fallback(c, face.unitsPerEm, face.fallbackAdvance);
				}
				continue;
			}
			pen += (previous == 0) ? 0 : face.kerning(previous, c);
			previous = c;
			Int32List xMin = Int32List(1);
			Int32List yMin = Int32List(1);
			Int32List xMax = Int32List(1);
			Int32List yMax = Int32List(1);
			if (face.ink(c, xMin, yMin, xMax, yMax) && ((xMin[0] != xMax[0]) || (yMin[0] != yMax[0]))) {
				left = math.min(left, pen + (xMin[0])).toSigned(32);
				right = math.max(right, pen + (xMax[0])).toSigned(32);
				top = math.min(top, -yMax[0]);
				bottom = math.max(bottom, -yMin[0]);
			}
			pen += advance;
		}
		if (left > right) {
			return null;
		}
		double scale = font.size / (face.unitsPerEm.toDouble());
		return TextInk.ofDoubleDoubleDoubleDouble((left.toDouble()) * scale, (top.toDouble()) * scale, (right.toDouble()) * scale, (bottom.toDouble()) * scale);
	}

	static int faceIndexFontSpec(FontSpec font) {
		return ((4 * FontTableTextMeasurer.family(chars(font.family), 0, font.family.length)) + ((font.weight > 500) ? 1 : 0)) + ((font.style == 0) ? 0 : 2);
	}

	static int family(Uint16List families_a, int families_o, int families_n) {
		Uint16List t22628_a = families_a;
		int t22629_o = families_o;
		int t22630_n = families_n;
		int t22631_c = 44;
		int t22632_s = 0;
		int t22633_e = CharSpan.splitEnd(t22628_a, t22629_o, t22630_n, t22632_s, t22631_c);
		for (; t22632_s <= t22630_n; t22632_s = t22633_e + 1, t22633_e = CharSpan.splitEnd(t22628_a, t22629_o, t22630_n, t22632_s, t22631_c)) {
			{
				int t22634_p = CharSpan.trimCharSpan(families_a, families_o + t22632_s, t22633_e - t22632_s);
				int t22635_o = t22634_p ~/ 67108864;
				int t22636_n = t22634_p % 67108864;
				Uint16List name_a = families_a;
				int name_o = t22635_o;
				int name_n = t22636_n;
				int t22637_p = 0;
				if (((name_n >= 2) && (((t22637_p = name_a[name_o]) == 34) || (t22637_p == 39))) && (name_a[name_o + (name_n - 1)] == name_a[name_o])) {
					int t22638_p = CharSpan.trimCharSpan(name_a, name_o + 1, (name_n - 1) - 1);
					int t22639_o = t22638_p ~/ 67108864;
					int t22640_n = t22638_p % 67108864;
					int t22641_o = t22639_o;
					int t22642_n = t22640_n;
					name_a = name_a;
					name_o = t22641_o;
					name_n = t22642_n;
				}
				int family = FontTables.findFamily(name_a, name_o, name_n);
				if (family >= 0) {
					return family;
				}
			}
		}
		return 0;
	}

	int familyOf(String families) {
		for (int i = 0; i < this._families.length; i++) {
			FontTableTextMeasurerFamilyChoice? kept = null;
			if (((kept = this._families[i]) != null) && (kept!.families == families)) {
				return kept!.family;
			}
		}
		int family = FontTableTextMeasurer.family(chars(families), 0, families.length);
		for (int i = 0; i < this._families.length; i++) {
			if (this._families[i] == null) {
				{
					List<FontTableTextMeasurerFamilyChoice?> t17_atomic = this._families;
					FontTableTextMeasurerFamilyChoice t18_atomic = FontTableTextMeasurerFamilyChoice(families, family);
					if (identical(t17_atomic[i], null)) {
						t17_atomic[i] = t18_atomic;
					}
				}
				break;
			}
		}
		return family;
	}

	static int fallback(int codePoint, int unitsPerEm, int letterAdvance) {
		int t22644_s = CharCategory.getUnicodeCategoryInt(codePoint);
		if ((((t22644_s == 5) || (t22644_s == 7)) || (t22644_s == 15)) || (t22644_s == 14)) {
			return 0;
		}
		return FontTableTextMeasurer.isWide(codePoint) ? unitsPerEm : letterAdvance;
	}

	static bool isWide(int c) {
		return ((((((((((((((c >= 4352) && (c <= 4447)) || ((c >= 11904) && (c <= 12350))) || ((c >= 12353) && (c <= 13311))) || ((c >= 13312) && (c <= 19903))) || ((c >= 19968) && (c <= 40959))) || ((c >= 40960) && (c <= 42191))) || ((c >= 44032) && (c <= 55203))) || ((c >= 63744) && (c <= 64255))) || ((c >= 65072) && (c <= 65103))) || ((c >= 65280) && (c <= 65376))) || ((c >= 65504) && (c <= 65510))) || ((c >= 9728) && (c <= 10175))) || ((c >= 126976) && (c <= 129791))) || ((c >= 131072) && (c <= 262141));
	}
}
