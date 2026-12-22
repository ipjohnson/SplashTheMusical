// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FontFileTextMeasurer implements ITextMeasurer {
	late final List<OpenTypeFont?> _faces;
	late final List<AsciiWidths?> _ascii;
	late final String family;

	FontFileTextMeasurer(String family, List<OpenTypeFont?> faces) {
		this.family = family;
		this._faces = faces;
		this._ascii = List<AsciiWidths?>.filled(faces.length, null);
	}

	static FontFileTextMeasurer fromBytes(String family, List<Int32List> fontFiles) {
		if (family == null) {
			throw ArgumentError("ArgumentNullException: family");
		}
		if (CharIsWhiteSpace.isNullOrWhiteSpace(family)) {
			throw ArgumentError("ArgumentException: family");
		}
		if (fontFiles == null) {
			throw ArgumentError("ArgumentNullException: fontFiles");
		}
		List<OpenTypeFont> faces = <OpenTypeFont>[];
		List<Int32List> t21667_l = fontFiles;
		int t21668_n = t21667_l.length;
		for (int t21669_i = 0; t21669_i < t21668_n; t21669_i++) {
			Int32List file = t21667_l[t21669_i];
			{
				if (file == null) {
					throw ArgumentError("ArgumentNullException: fontFiles");
				}
				faces.add(FontFileTextMeasurer.read(family, faces.length, file, 0, file.length));
			}
		}
		return FontFileTextMeasurer.build(family, faces);
	}

	static FontFileTextMeasurer fromStreams(String family, List<MemoryStream> fontFiles) {
		if (family == null) {
			throw ArgumentError("ArgumentNullException: family");
		}
		if (CharIsWhiteSpace.isNullOrWhiteSpace(family)) {
			throw ArgumentError("ArgumentException: family");
		}
		if (fontFiles == null) {
			throw ArgumentError("ArgumentNullException: fontFiles");
		}
		List<OpenTypeFont> faces = <OpenTypeFont>[];
		List<MemoryStream> t21670_l = fontFiles;
		int t21671_n = t21670_l.length;
		for (int t21672_i = 0; t21672_i < t21671_n; t21672_i++) {
			MemoryStream stream = t21670_l[t21672_i];
			{
				if (stream == null) {
					throw ArgumentError("ArgumentNullException: fontFiles");
				}
				MemoryStream copy = MemoryStream.of();
				try {
					stream.copyTo(copy);
					Int32List t21673_a = copy.getBuffer();
					faces.add(FontFileTextMeasurer.read(family, faces.length, t21673_a, 0, copy.length.toSigned(32)));
				} finally {
					copy.dispose();
				}
			}
		}
		return FontFileTextMeasurer.build(family, faces);
	}

	TextMetrics measure(Uint16List text_a, int text_o, int text_n, FontSpec font) {
		int index = this.faceIndexIntFontStyle(font.weight, font.style);
		OpenTypeFont? face = this._faces[index];
		AsciiWidths ascii = this._ascii[index] ?? AsciiWidths.publish(this._ascii, index, AsciiWidths.ofOpenTypeFont(face!));
		int units = 0;
		int previous = 0;
		int previousAscii = 0;
		for (int i = 0; i < text_n; i++) {
			int c = text_a[text_o + i];
			if (AsciiWidths.holds(c)) {
				int width = ascii.advance(c);
				if (width >= 0) {
					int asciiGlyph = ascii.glyph(c);
					units += width + ((previous == 0) ? 0 : ((previousAscii != 0) ? ascii.kerning(previousAscii, c) : face!.kerning.kerning(previous, asciiGlyph)));
					previous = asciiGlyph;
					previousAscii = c;
					continue;
				}
			}
			previousAscii = 0;
			int codePoint = text_a[text_o + i];
			if ((CharSurrogate.isHighSurrogate(text_a[text_o + i]) && ((i + 1) < text_n)) && CharSurrogate.isLowSurrogate(text_a[text_o + (i + 1)])) {
				codePoint = CharSurrogate.convertToUtf32(text_a[text_o + i], text_a[text_o + (i + 1)]);
				i++;
			}
			int glyph = face!.characters.glyph(codePoint);
			if (glyph != 0) {
				units += face!.advance(glyph) + ((previous == 0) ? 0 : face!.kerning.kerning(previous, glyph));
				previous = glyph;
			} else {
				previous = 0;
				units += FontTableTextMeasurer.fallback(codePoint, face!.unitsPerEm, face!.fallbackAdvance);
			}
		}
		double scale = font.size / (face!.unitsPerEm.toDouble());
		TextMetrics t21675_new = TextMetrics.ofDoubleDoubleDouble((units.toDouble()) * scale, (face!.ascent.toDouble()) * scale, (face!.descent.toDouble()) * scale);
		t21675_new.xHeight = (face!.xHeight.toDouble()) * scale;
		return t21675_new;
	}

	int faceIndexIntFontStyle(int weight, int style) {
		Int32List order_a = (style == 1) ? (Int32List.fromList([1, 2, 0])) : ((style == 2) ? (Int32List.fromList([2, 1, 0])) : (Int32List.fromList([0, 2, 1])));
		int order_o = 0;
		int order_n = 3;
		Int32List t21676_a = order_a;
		int t21677_o = order_o;
		int t21678_n = order_n;
		for (int t21679_i = 0; t21679_i < t21678_n; t21679_i++) {
			int wanted = t21676_a[t21677_o + t21679_i];
			{
				int best = -1;
				for (int i = 0; i < this._faces.length; i++) {
					if ((this._faces[i]!.style == wanted) && ((best < 0) || FontFileTextMeasurer.nearer(this._faces[i]!.weight, this._faces[best]!.weight, weight))) {
						best = i;
					}
				}
				if (best >= 0) {
					return best;
				}
			}
		}
		return 0;
	}

	static bool nearer(int a, int b, int wanted) {
		return FontFileTextMeasurer.rank(a, wanted) < FontFileTextMeasurer.rank(b, wanted);
	}

	static int rank(int weight, int wanted) {
		if (weight == wanted) {
			return 0;
		}
		if ((wanted >= 400) && (wanted <= 500)) {
			if ((weight > wanted) && (weight <= 500)) {
				return weight - wanted;
			}
			return (weight < wanted) ? (1000 + (wanted - weight)) : (2000 + (weight - wanted));
		}
		if (wanted < 400) {
			return (weight < wanted) ? (wanted - weight) : (1000 + (weight - wanted));
		}
		return (weight > wanted) ? (weight - wanted) : (1000 + (wanted - weight));
	}

	static OpenTypeFont read(String family, int index, Int32List file_a, int file_o, int file_n) {
		try {
			return OpenTypeFont.read(file_a, file_o, file_n);
		} catch (t21680_e) {
			if (t21680_e is InvalidDataException) {
				InvalidDataException exception = t21680_e;
				throw InvalidDataException("InvalidDataException");
			} else {
				rethrow;
			}
		}
	}

	static FontFileTextMeasurer build(String family, List<OpenTypeFont> faces) {
		if (faces.length == 0) {
			throw ArgumentError("ArgumentException: A measurer needs at least one font file.");
		}
		for (int i = 0; i < faces.length; i++) {
			for (int j = 0; j < i; j++) {
				if ((faces[i].weight == faces[j].weight) && (faces[i].style == faces[j].style)) {
					throw ArgumentError("ArgumentException");
				}
			}
		}
		return FontFileTextMeasurer(family, List<OpenTypeFont?>.of(<OpenTypeFont?>[...faces], growable: false));
	}
}
