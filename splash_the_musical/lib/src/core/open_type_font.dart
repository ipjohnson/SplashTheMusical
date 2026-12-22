// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class OpenTypeFont {
	late final Int32List _advances;
	int unitsPerEm = 0;
	int hheaAscender = 0;
	int hheaDescender = 0;
	int ascent = 0;
	int descent = 0;
	int lineGap = 0;
	int xHeight = 0;
	int weight = 0;
	int style = 0;
	int fallbackAdvance = 0;
	late final OpenTypeCharacterMap characters;
	late final OpenTypeKerning kerning;

	OpenTypeFont(int unitsPerEm, int hheaAscender, int hheaDescender, (int, int, int) lineBox, int xHeight, int weight, int style, Int32List advances, OpenTypeCharacterMap characters, OpenTypeKerning kerning) {
		this.unitsPerEm = unitsPerEm;
		this.hheaAscender = hheaAscender;
		this.hheaDescender = hheaDescender;
		(int, int, int) t21731_t = lineBox;
		this.ascent = t21731_t.$1;
		this.descent = t21731_t.$2;
		this.lineGap = t21731_t.$3;
		this.xHeight = xHeight;
		this.weight = weight;
		this.style = style;
		this._advances = advances;
		this.characters = characters;
		this.kerning = kerning;
		int letters = 0;
		int sum = 0;
		for (int c = 97; c <= 122; c++) {
			int glyph = characters.glyph(c);
			if (glyph != 0) {
				letters++;
				sum += this.advance(glyph);
			}
		}
		this.fallbackAdvance = (letters == 0) ? (unitsPerEm ~/ 2) : (MathRound.roundDouble((sum.toDouble()) / (letters.toDouble())).toInt());
	}

	int advance(int glyph) {
		return this._advances[math.min(glyph, this._advances.length - 1)];
	}

	static OpenTypeFont read(Int32List file_a, int file_o, int file_n) {
		FontData head = OpenTypeFont.table(file_a, file_o, file_n, "head", true);
		FontData hhea = OpenTypeFont.table(file_a, file_o, file_n, "hhea", true);
		FontData maxp = OpenTypeFont.table(file_a, file_o, file_n, "maxp", true);
		FontData hmtx = OpenTypeFont.table(file_a, file_o, file_n, "hmtx", true);
		FontData cmap = OpenTypeFont.table(file_a, file_o, file_n, "cmap", true);
		FontData os2 = OpenTypeFont.table(file_a, file_o, file_n, "OS/2", false);
		FontData kern = OpenTypeFont.table(file_a, file_o, file_n, "kern", false);
		FontData gpos = OpenTypeFont.table(file_a, file_o, file_n, "GPOS", false);
		int unitsPerEm = head.u16(18);
		if ((unitsPerEm < 16) || (unitsPerEm > 16384)) {
			throw head.invalid("gives ${unitsPerEm} units per em, outside 16 to 16384");
		}
		if (maxp.u16(4) == 0) {
			throw maxp.invalid("gives no glyphs");
		}
		int metricCount = hhea.u16(34);
		if (metricCount == 0) {
			throw hhea.invalid("gives no horizontal metrics");
		}
		hmtx.require(0, metricCount, 4);
		Int32List advances = Int32List(metricCount);
		for (int g = 0; g < advances.length; g++) {
			advances[g] = hmtx.u16(4 * g) & 0xFFFF;
		}
		int ascender = hhea.s16(4);
		int descender = hhea.s16(6);
		int lineBox_1 = ascender;
		int lineBox_2 = -descender;
		int lineBox_3 = hhea.s16(8);
		int weight = 400;
		int style = ((head.u16(44) & 2) != 0) ? 1 : 0;
		int xHeight = 0;
		if (os2.length >= 78) {
			int weightClass = os2.u16(4);
			weight = ((weightClass >= 1) && (weightClass <= 9)) ? (weightClass * 100) : (((weightClass >= 1) && (weightClass <= 1000)) ? weightClass : 400);
			int selection = os2.u16(62);
			style = ((selection & 1) != 0) ? 1 : (((selection & 512) != 0) ? 2 : style);
			int typo_1 = os2.s16(68);
			int typo_2 = -os2.s16(70);
			int typo_3 = os2.s16(72);
			if ((selection & 128) != 0) {
				int t21732_d = typo_1;
				int t21733_d = typo_2;
				int t21734_d = typo_3;
				lineBox_1 = t21732_d;
				lineBox_2 = t21733_d;
				lineBox_3 = t21734_d;
			} else if ((ascender == 0) && (descender == 0)) {
				(int, int, int) t21735_t = ((typo_1 != 0) || (typo_2 != 0)) ? (typo_1, typo_2, typo_3) : (os2.u16(74), os2.u16(76), 0);
				lineBox_1 = t21735_t.$1;
				lineBox_2 = t21735_t.$2;
				lineBox_3 = t21735_t.$3;
			}
			if ((os2.u16(0) >= 2) && (os2.length >= 88)) {
				xHeight = os2.s16(86);
			}
		}
		OpenTypeKerning kerning = OpenTypeKerning.None;
		if ((gpos.length > 0) && OpenTypeKerning.hasKernFeature(gpos)) {
			kerning = OpenTypeKerning.fromGpos(gpos);
		} else if (kern.length > 0) {
			kerning = OpenTypeKerning.fromKernTable(kern);
		}
		return OpenTypeFont(unitsPerEm, ascender, descender, (lineBox_1, lineBox_2, lineBox_3), xHeight, weight, style, advances, OpenTypeCharacterMap.read(cmap), kerning);
	}

	static FontData table(Int32List file_a, int file_o, int file_n, String tag, bool required_) {
		FontData directory = FontData.ofStringByteSpan("table directory", file_a, file_o, file_n);
		int version = directory.u32(0);
		if (((version == 65536) || (version == 1330926671)) || (version == 1953658213)) {
		} else if (version == 1953784678) {
			throw InvalidDataException("The file is a font collection. Pass each face of it as its own font file.");
		} else if ((version == 2001684038) || (version == 2001684018)) {
			throw InvalidDataException("The file is a WOFF font. Pass the TrueType or OpenType font file it compresses.");
		} else {
			throw InvalidDataException("The file is not a TrueType or OpenType font.");
		}
		int count = directory.u16(4);
		directory.require(12, count, 16);
		int wanted = (((((tag.codeUnitAt(0).toUnsigned(32)) << 24).toUnsigned(32)) | (((tag.codeUnitAt(1).toUnsigned(32)) << 16).toUnsigned(32))) | (((tag.codeUnitAt(2).toUnsigned(32)) << 8).toUnsigned(32))) | (tag.codeUnitAt(3).toUnsigned(32));
		for (int i = 0; i < count; i++) {
			int record = 12 + (16 * i);
			if (directory.u32(record) == wanted) {
				int offset = directory.u32(record + 8);
				int length = directory.u32(record + 12);
				if ((offset + length) > (file_n)) {
					throw InvalidDataException("The font's ${tag} table ends at byte ${offset + length} of a file of ${file_n} bytes.");
				}
				return FontData.ofStringByteSpan(tag, file_a, file_o + (offset.toSigned(32)), length.toSigned(32));
			}
		}
		if (required_) {
			throw InvalidDataException("The font has no ${tag} table.");
		}
		return FontData.ofStringByteSpan(tag, Int32List.fromList([]), 0, 0);
	}
}
