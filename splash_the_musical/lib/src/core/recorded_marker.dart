// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RecordedMarker {
	String id = "";
	late ComputedStyle style;
	final PooledBufferWriter content = PooledBufferWriter(0);
	double refX = 0.0;
	double refY = 0.0;
	bool userSpace = false;
	String? orient = null;
	double angle = 0.0;
	double scaleX = 0.0;
	double scaleY = 0.0;
	ViewportClip clip = ViewportClip();

	static RecordedMarker read(CssElement marker, String id, RecordedMarker? reuse) {
		double alignFn(Uint16List align_a, int align_o, int align_n, double space) => CharSpan.endsWithIgnoreCase(align_a, align_o, align_n, chars("Mid"), 0, 3) ? (space / 2.0) : (CharSpan.endsWithIgnoreCase(align_a, align_o, align_n, chars("Max"), 0, 3) ? space : 0.0);
		double width = RecordedMarker.length(marker, "markerWidth") ?? 3.0;
		double height = RecordedMarker.length(marker, "markerHeight") ?? 3.0;
		List<Uint16List?> orient_a = List<Uint16List?>.filled(1, null);
		Int32List orient_o = Int32List(1);
		Int32List orient_n = Int32List(1);
		bool hasOrient = marker.tryAttribute("orient", orient_a, orient_o, orient_n);
		Uint16List t22015_a = orient_a[0]!;
		int t22016_p = CharSpan.trimCharSpan(t22015_a, orient_o[0], orient_n[0]);
		int t22017_o = t22016_p ~/ 67108864;
		int t22018_n = t22016_p % 67108864;
		int t22019_o = t22017_o;
		int t22020_n = t22018_n;
		orient_a[0] = t22015_a;
		orient_o[0] = t22019_o;
		orient_n[0] = t22020_n;
		List<Uint16List?> units_a = List<Uint16List?>.filled(1, null);
		Int32List units_o = Int32List(1);
		Int32List units_n = Int32List(1);
		marker.tryAttribute("markerUnits", units_a, units_o, units_n);
		double sx = 1.0;
		double sy = 1.0;
		double tx = 0.0;
		double ty = 0.0;
		double bx = 0.0;
		double by = 0.0;
		bool drawn = (width > 0.0) && (height > 0.0);
		List<Uint16List?> viewBox_a = List<Uint16List?>.filled(1, null);
		Int32List viewBox_o = Int32List(1);
		Int32List viewBox_n = Int32List(1);
		if (marker.tryAttribute("viewBox", viewBox_a, viewBox_o, viewBox_n)) {
			List<Range?> t22021_a = Range.newArray(5);
			List<Range?> parts_a = t22021_a;
			int parts_o = 0;
			int parts_n = t22021_a.length;
			int count = RecordedMarker.tokens(viewBox_a[0]!, viewBox_o[0], viewBox_n[0], " ,\t\n\r", parts_a, parts_o, parts_n);
			double? t22022_p = null;
			double? t22023_p = null;
			double? t22024_p = null;
			double? t22025_p = null;
			if (((((count != 4) || ((t22022_p = RecordedMarker.number(viewBox_a[0]!, viewBox_o[0] + parts_a[parts_o]!.offsetIn(viewBox_n[0]), parts_a[parts_o]!.lengthIn(viewBox_n[0]))) == null)) || ((t22023_p = RecordedMarker.number(viewBox_a[0]!, viewBox_o[0] + parts_a[parts_o + 1]!.offsetIn(viewBox_n[0]), parts_a[parts_o + 1]!.lengthIn(viewBox_n[0]))) == null)) || ((t22024_p = RecordedMarker.number(viewBox_a[0]!, viewBox_o[0] + parts_a[parts_o + 2]!.offsetIn(viewBox_n[0]), parts_a[parts_o + 2]!.lengthIn(viewBox_n[0]))) == null)) || ((t22025_p = RecordedMarker.number(viewBox_a[0]!, viewBox_o[0] + parts_a[parts_o + 3]!.offsetIn(viewBox_n[0]), parts_a[parts_o + 3]!.lengthIn(viewBox_n[0]))) == null)) {
				throw FormatException("The marker's viewBox '${String.fromCharCodes(viewBox_a[0]!, viewBox_o[0], viewBox_o[0] + viewBox_n[0])}' is not four numbers.");
			}
			drawn &= (t22024_p! > 0.0) && (t22025_p! > 0.0);
			if (drawn) {
				double t22026_d = t22022_p!;
				double t22027_d = t22023_p!;
				bx = t22026_d;
				by = t22027_d;
				double t22028_d = width / t22024_p!;
				double t22029_d = height / t22025_p!;
				sx = t22028_d;
				sy = t22029_d;
				List<Uint16List?> given_a = List<Uint16List?>.filled(1, null);
				Int32List given_o = Int32List(1);
				Int32List given_n = Int32List(1);
				bool t22030_t = marker.tryAttribute("preserveAspectRatio", given_a, given_o, given_n);
				Uint16List aspect_a = t22030_t ? given_a[0]! : chars("xMidYMid meet");
				int aspect_o = t22030_t ? given_o[0] : 0;
				int aspect_n = t22030_t ? given_n[0] : 13;
				List<Range?> t22031_a = Range.newArray(3);
				List<Range?> words_a = t22031_a;
				int words_o = 0;
				int words_n = t22031_a.length;
				int wordCount = RecordedMarker.tokens(aspect_a, aspect_o, aspect_n, " ", words_a, words_o, words_n);
				Uint16List align_a = (wordCount > 0) ? aspect_a : (Uint16List.fromList([]));
				int align_o = (wordCount > 0) ? (aspect_o + words_a[words_o]!.offsetIn(aspect_n)) : 0;
				int align_n = (wordCount > 0) ? words_a[words_o]!.lengthIn(aspect_n) : 0;
				if (align_n == 8) {
					sx = sy = ((wordCount > 1) && CharSpan.sequenceEqual(aspect_a, aspect_o + words_a[words_o + 1]!.offsetIn(aspect_n), words_a[words_o + 1]!.lengthIn(aspect_n), chars("slice"), 0, 5)) ? math.max(sx, sy) : math.min(sx, sy);
					tx = alignFn(align_a, align_o, 4, width - (t22024_p! * sx));
					ty = alignFn(align_a, align_o + 4, align_n - 4, height - (t22025_p! * sy));
				} else if ((wordCount != 1) || (!CharSpan.sequenceEqual(align_a, align_o, align_n, chars("none"), 0, 4))) {
					throw FormatException("The marker's preserveAspectRatio '${String.fromCharCodes(aspect_a, aspect_o, aspect_o + aspect_n)}' is not one a browser reads.");
				}
			}
		}
		String? auto = CharSpan.sequenceEqual(orient_a[0]!, orient_o[0], orient_n[0], chars("auto"), 0, 4) ? "auto" : (CharSpan.sequenceEqual(orient_a[0]!, orient_o[0], orient_n[0], chars("auto-start-reverse"), 0, 18) ? "auto-start-reverse" : null);
		RecordedMarker recorded = reuse ?? (RecordedMarker());
		recorded.content.reset();
		recorded.id = id;
		recorded.style = marker.style!;
		recorded.refX = RecordedMarker.length(marker, "refX") ?? 0.0;
		recorded.refY = RecordedMarker.length(marker, "refY") ?? 0.0;
		Uint16List t22032_a = units_a[0]!;
		int t22033_p = CharSpan.trimCharSpan(t22032_a, units_o[0], units_n[0]);
		int t22034_o = t22033_p ~/ 67108864;
		int t22035_n = t22033_p % 67108864;
		recorded.userSpace = CharSpan.sequenceEqual(t22032_a, t22034_o, t22035_n, chars("userSpaceOnUse"), 0, 14);
		recorded.orient = auto;
		recorded.angle = ((!hasOrient) || (auto != null)) ? 0.0 : RecordedMarker.degrees(orient_a[0]!, orient_o[0], orient_n[0]);
		recorded.scaleX = drawn ? sx : 0.0;
		recorded.scaleY = drawn ? sy : 0.0;
		recorded.clip = drawn ? (ViewportClip.ofDoubleDoubleDoubleDouble(bx - (tx / sx), by - (ty / sy), width / sx, height / sy)) : (ViewportClip());
		return recorded;
	}

	static int tokens(Uint16List text_a, int text_o, int text_n, String separators, List<Range?> words_a, int words_o, int words_n) {
		int count = 0;
		int at = 0;
		while (at < text_n) {
			while ((at < text_n) && separators.contains(String.fromCharCode(text_a[text_o + at]))) {
				at++;
			}
			int start = at;
			while ((at < text_n) && (!separators.contains(String.fromCharCode(text_a[text_o + at])))) {
				at++;
			}
			if (at > start) {
				if (count < words_n) {
					words_a[words_o + count] = Range.ofIndexIndex(Index.ofIntBool(start, false), Index.ofIntBool(at, false));
				}
				count++;
			}
		}
		return count;
	}

	bool appendTransform(CssDocument into, MarkerEnds ends, bool atStart, double strokeWidth, String? elementTransform) {
		void n(double value) => into.appendNumber((value == 0.0) ? 0.0 : value);
		double k = this.userSpace ? 1.0 : strokeWidth;
		if (((this.scaleX == 0.0) || (this.scaleY == 0.0)) || (k <= 0.0)) {
			return false;
		}
		String? t22036_s;
		double angle = ((t22036_s = this.orient) == "auto") ? (atStart ? ends.startAngle : ends.endAngle) : ((t22036_s == "auto-start-reverse") ? (atStart ? (ends.startAngle + 180.0) : ends.endAngle) : this.angle);
		if (elementTransform != null) {
			into.append(chars(elementTransform!), 0, elementTransform!.length);
			into.append(chars(" "), 0, 1);
		}
		into.append(chars("translate("), 0, 10);
		n(atStart ? ends.startX : ends.endX);
		into.append(chars(", "), 0, 2);
		n(atStart ? ends.startY : ends.endY);
		into.append(chars(") rotate("), 0, 9);
		n(angle);
		into.append(chars(") scale("), 0, 8);
		n(k * this.scaleX);
		if (this.scaleX != this.scaleY) {
			into.append(chars(", "), 0, 2);
			n(k * this.scaleY);
		}
		into.append(chars(") translate("), 0, 12);
		n(-this.refX);
		into.append(chars(", "), 0, 2);
		n(-this.refY);
		into.append(chars(")"), 0, 1);
		return true;
	}

	static double degrees(Uint16List orient_a, int orient_o, int orient_n) {
		Uint16List text_a = orient_a;
		int text_o = orient_o;
		int text_n = orient_n;
		(int, double) t22037_t = CharSpan.endsWithCharSpanCharSpan(text_a, text_o, text_n, chars("grad"), 0, 4) ? (4, 0.9) : (CharSpan.endsWithCharSpanCharSpan(text_a, text_o, text_n, chars("turn"), 0, 4) ? (4, 360.0) : (CharSpan.endsWithCharSpanCharSpan(text_a, text_o, text_n, chars("deg"), 0, 3) ? (3, 1.0) : (CharSpan.endsWithCharSpanCharSpan(text_a, text_o, text_n, chars("rad"), 0, 3) ? (3, 57.29577951308232) : (0, 1.0))));
		int unit = t22037_t.$1;
		double factor = t22037_t.$2;
		double? t22038_p;
		return ((t22038_p = RecordedMarker.number(text_a, text_o, text_n - unit)) != null) ? (t22038_p! * factor) : (throw FormatException("The marker's orient '${String.fromCharCodes(orient_a, orient_o, orient_o + orient_n)}' is not auto, auto-start-reverse or an angle."));
	}

	static double? length(CssElement marker, String name) {
		List<Uint16List?> text_a = List<Uint16List?>.filled(1, null);
		Int32List text_o = Int32List(1);
		Int32List text_n = Int32List(1);
		if (!marker.tryAttribute(name, text_a, text_o, text_n)) {
			return null;
		}
		Uint16List t22039_a = text_a[0]!;
		int t22040_p = CharSpan.trimCharSpan(t22039_a, text_o[0], text_n[0]);
		int t22041_o = t22040_p ~/ 67108864;
		int t22042_n = t22040_p % 67108864;
		Uint16List trimmed_a = t22039_a;
		int trimmed_o = t22041_o;
		int trimmed_n = t22042_n;
		bool t22043_t = CharSpan.endsWithCharSpanCharSpan(trimmed_a, trimmed_o, trimmed_n, chars("px"), 0, 2);
		return RecordedMarker.number(trimmed_a, trimmed_o, t22043_t ? (trimmed_n - 2) : trimmed_n) ?? (throw FormatException("The marker's ${name} '${String.fromCharCodes(text_a[0]!, text_o[0], text_o[0] + text_n[0])}' is not a number."));
	}

	static double? number(Uint16List text_a, int text_o, int text_n) {
		Float64List number = Float64List(1);
		return ((doubleTryParseSpan(text_a, text_o, text_n, 167, number)) && number[0].isFinite) ? number[0] : null;
	}
}
