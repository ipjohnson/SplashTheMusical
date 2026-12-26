// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class SvgValues {
	static const String SvgNamespace = "http://www.w3.org/2000/svg";
	static const String XLinkNamespace = "http://www.w3.org/1999/xlink";
	static const String EmptySvg = "<svg xmlns=\"http://www.w3.org/2000/svg\"></svg>";
	static final Set<String> Elements = <String>{"svg", "g", "defs", "title", "desc", "rect", "circle", "ellipse", "polygon", "polyline", "line", "path", "text", "tspan", "marker", "image", "clipPath", "mask", "linearGradient", "radialGradient", "stop", "filter", "feGaussianBlur", "feOffset", "feBlend", "feFlood", "feComposite", "feMerge", "feMergeNode", "feDropShadow", "feColorMatrix", "feMorphology", "animateMotion", "animateTransform", "metadata"};
	static final Set<String> Attributes = <String>{"id", "class", "transform", "role", "xmlns", "viewBox", "preserveAspectRatio", "width", "height", "x", "y", "cx", "cy", "r", "rx", "ry", "x1", "y1", "x2", "y2", "points", "d", "fill", "stroke", "stroke-width", "stroke-dasharray", "stroke-dashoffset", "stroke-linecap", "stroke-linejoin", "stroke-miterlimit", "stroke-opacity", "fill-opacity", "fill-rule", "clip-rule", "opacity", "font-family", "font-size", "font-weight", "font-style", "text-anchor", "dominant-baseline", "alignment-baseline", "baseline-shift", "text-decoration", "letter-spacing", "paint-order", "word-spacing", "direction", "unicode-bidi", "writing-mode", "color", "color-interpolation", "color-interpolation-filters", "marker-end", "marker-start", "marker-mid", "markerWidth", "markerHeight", "markerUnits", "refX", "refY", "orient", "offset", "stop-color", "stop-opacity", "gradientUnits", "gradientTransform", "spreadMethod", "fx", "fy", "fr", "in", "in2", "result", "stdDeviation", "dx", "dy", "mode", "flood-color", "flood-opacity", "operator", "k1", "k2", "k3", "k4", "type", "values", "filterUnits", "primitiveUnits", "clipPathUnits", "maskUnits", "maskContentUnits", "display", "visibility", "patternUnits", "patternContentUnits", "patternTransform", "filter", "clip-path", "pointer-events", "attributeName", "begin", "dur", "path", "pathLength", "name"};
	static final Set<String> WriterElements = <String>{...SvgValues.without(SvgValues.Elements, "image")};
	static final Set<String> WriterAttributes = <String>{...SvgValues.without(SvgValues.Attributes, "xmlns")};
	static final Set<String> AttributeOutputElements = <String>{"svg", "g", "defs", "title", "desc", "rect", "circle", "ellipse", "polygon", "polyline", "line", "path", "text", "tspan", "clipPath", "mask", "linearGradient", "radialGradient", "stop"};
	static final Set<String> AttributeOutputAttributes = <String>{"id", "class", "transform", "role", "viewBox", "preserveAspectRatio", "width", "height", "x", "y", "cx", "cy", "r", "rx", "ry", "x1", "y1", "x2", "y2", "points", "d", "fill", "stroke", "stroke-width", "stroke-dasharray", "stroke-linecap", "stroke-linejoin", "stroke-miterlimit", "stroke-opacity", "fill-opacity", "fill-rule", "opacity", "font-family", "font-size", "font-weight", "text-anchor", "text-decoration", "dx", "dy", "offset", "stop-color", "stop-opacity", "gradientUnits", "display", "visibility", "clip-path", "name"};
	static final Set<String> AttributeOutputFoldedElements = <String>{"marker", "filter"};
	static final Set<String> AttributeOutputFoldedAttributes = <String>{"marker-start", "marker-end", "markerWidth", "markerHeight", "markerUnits", "refX", "refY", "orient", "dominant-baseline", "alignment-baseline", "color", "stroke-dashoffset", "font-style", "filter"};
	static final Set<String> PaintAttributes = <String>{"color", "fill", "stroke", "stop-color", "flood-color"};
	static final Set<String> ReferenceAttributes = <String>{"marker-start", "marker-mid", "marker-end", "filter", "clip-path"};
	static final List<String?> ColorFunctions = SvgValues.buildColorFunctions();
	static final SearchValues ColorArgument = SearchValues(chars("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789#%.,/+- \t\n\r\u000c\u000b"), 0, 75);
	static final SearchValues HexDigits = SearchValues(chars("0123456789abcdefABCDEF"), 0, 22);
	static final SearchValues Base64Characters = SearchValues(chars("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/"), 0, 64);

	static List<String?> buildColorFunctions() {
		return <String?>["rgb", "rgba", "hsl", "hsla", "hwb", "lab", "lch", "oklab", "oklch", "color"];
	}

	static bool isAllowedValueStringCharSpan(String name, Uint16List value_a, int value_o, int value_n) {
		return SvgValues.isAllowedValueSvgValueGrammarCharSpan(SvgValues.grammarOf(name), value_a, value_o, value_n);
	}

	static bool isAllowedValueSvgValueGrammarCharSpan(int grammar, Uint16List value_a, int value_o, int value_n) {
		return (grammar == 1) ? SvgValues.isAllowedPaint(value_a, value_o, value_n) : ((grammar == 2) ? SvgValues.isAllowedLocalReference(value_a, value_o, value_n) : ((grammar == 3) ? CharSpan.isText(value_a, value_o, value_n, "transform") : true));
	}

	static int grammarOf(String name) {
		return SvgValues.PaintAttributes.contains(name) ? 1 : (SvgValues.ReferenceAttributes.contains(name) ? 2 : ((name == "attributeName") ? 3 : 0));
	}

	static bool isDataOrAriaName(Uint16List name_a, int name_o, int name_n) {
		if ((!(CharSpan.startsWithCharSpanCharSpan(name_a, name_o, name_n, chars("data-"), 0, 5) || CharSpan.startsWithCharSpanCharSpan(name_a, name_o, name_n, chars("aria-"), 0, 5))) || (name_n == 5)) {
			return false;
		}
		Uint16List t22310_a = name_a;
		int t22311_o = name_o + 5;
		int t22312_n = name_n - 5;
		for (int t22313_i = 0; t22313_i < t22312_n; t22313_i++) {
			int c = t22310_a[t22311_o + t22313_i];
			{
				if (!(CharIsAscii.isAsciiLetterOrDigit(c) || (((c == 45) || (c == 95)) || (c == 46)))) {
					return false;
				}
			}
		}
		return true;
	}

	static bool isAllowedLocalReference(Uint16List value_a, int value_o, int value_n) {
		return CharSpan.isText(value_a, value_o, value_n, "none") || SvgValues.isLocalUrl(value_a, value_o, value_n);
	}

	static bool isAllowedPaint(Uint16List value_a, int value_o, int value_n) {
		int t22314_p = CharSpan.trimCharSpan(value_a, value_o, value_n);
		int t22315_o = t22314_p ~/ 67108864;
		int t22316_n = t22314_p % 67108864;
		Uint16List trimmed_a = value_a;
		int trimmed_o = t22315_o;
		int trimmed_n = t22316_n;
		int t22317_p;
		return (((t22317_p = trimmed_n) > 0) && (t22317_p <= 512)) && (((SvgValues.isLocalUrl(trimmed_a, trimmed_o, trimmed_n) || SvgValues.isHexColor(trimmed_a, trimmed_o, trimmed_n)) || SvgValues.isNamedColor(trimmed_a, trimmed_o, trimmed_n)) || SvgValues.isColorFunction(trimmed_a, trimmed_o, trimmed_n));
	}

	static bool isLocalUrl(Uint16List value_a, int value_o, int value_n) {
		if ((((value_n > 512) || (!CharSpan.startsWithCharSpanCharSpan(value_a, value_o, value_n, chars("url(#"), 0, 5))) || (!CharSpan.endsWithCharSpanChar(value_a, value_o, value_n, 41))) || (value_n == 6)) {
			return false;
		}
		Uint16List id_a = value_a;
		int id_o = value_o + 5;
		int id_n = (value_n - 1) - 5;
		if (!(CharIsAscii.isAsciiLetter(id_a[id_o]) || (id_a[id_o] == 95))) {
			return false;
		}
		Uint16List t22318_a = id_a;
		int t22319_o = id_o;
		int t22320_n = id_n;
		for (int t22321_i = 0; t22321_i < t22320_n; t22321_i++) {
			int c = t22318_a[t22319_o + t22321_i];
			{
				if (!(CharIsAscii.isAsciiLetterOrDigit(c) || ((((c == 95) || (c == 46)) || (c == 58)) || (c == 45)))) {
					return false;
				}
			}
		}
		return true;
	}

	static bool isHexColor(Uint16List value_a, int value_o, int value_n) {
		int t22322_p;
		return ((((((t22322_p = value_n) == 4) || (t22322_p == 5)) || (t22322_p == 7)) || (t22322_p == 9)) && (value_a[value_o] == 35)) && (!SearchValues.containsAnyExcept(value_a, value_o + 1, value_n - 1, SvgValues.HexDigits));
	}

	static bool isNamedColor(Uint16List value_a, int value_o, int value_n) {
		if (!CharIsAscii.isAsciiLetter(value_a[value_o])) {
			return false;
		}
		Uint16List t22323_a = value_a;
		int t22324_o = value_o;
		int t22325_n = value_n;
		for (int t22326_i = 0; t22326_i < t22325_n; t22326_i++) {
			int c = t22323_a[t22324_o + t22326_i];
			{
				if (!(CharIsAscii.isAsciiLetter(c) || (c == 45))) {
					return false;
				}
			}
		}
		return true;
	}

	static bool isColorFunction(Uint16List value_a, int value_o, int value_n) {
		int open = SpanIndexOf.indexOfCharSpanChar(value_a, value_o, value_n, 40);
		if ((open <= 0) || (value_a[value_o + (value_n - 1)] != 41)) {
			return false;
		}
		Uint16List arguments__a = value_a;
		int arguments__o = value_o + (open + 1);
		int arguments__n = (value_n - 1) - (open + 1);
		return ((!(arguments__n == 0)) && (!SearchValues.containsAnyExcept(arguments__a, arguments__o, arguments__n, SvgValues.ColorArgument))) && CssText.isOneOfIgnoreCase(value_a, value_o, open, SvgValues.ColorFunctions);
	}

	static (Int32List, bool)? decodeImageDataUri(String value, bool Function(String) isCleanSvg) {
		String Png = "data:image/png;base64,";
		String Svg = "data:image/svg+xml;base64,";
		bool isPng = value.startsWith("data:image/png;base64,");
		if ((!isPng) && (!value.startsWith("data:image/svg+xml;base64,"))) {
			return null;
		}
		int t22327_s = isPng ? "data:image/png;base64,".length : "data:image/svg+xml;base64,".length;
		Uint16List payload_a = chars(value);
		int payload_o = t22327_s;
		int payload_n = value.length - t22327_s;
		int t22328_p = CharSpan.trimEndCharSpanChar(payload_a, payload_o, payload_n, 61);
		int t22329_o = t22328_p ~/ 67108864;
		int t22330_n = t22328_p % 67108864;
		Uint16List data_a = payload_a;
		int data_o = t22329_o;
		int data_n = t22330_n;
		if ((((payload_n == 0) || ((payload_n.remainder(4)) != 0)) || ((payload_n - data_n) > 2)) || SearchValues.containsAnyExcept(data_a, data_o, data_n, SvgValues.Base64Characters)) {
			return null;
		}
		Int32List bytes = Base64.fromBase64String(String.fromCharCodes(payload_a, payload_o, payload_o + payload_n));
		if (isPng) {
			Int32List signature_a = Int32List.fromList([137, 80, 78, 71, 13, 10, 26, 10]);
			int signature_o = 0;
			int signature_n = 8;
			return SpanSequence.startsWithIntSpanIntSpan(bytes, 0, bytes.length, signature_a, signature_o, signature_n) ? (bytes, true) : null;
		}
		String svg;
		try {
			svg = (Utf8Encoding.ofBoolBool(false, true)).getStringByteArray(bytes);
		} catch (t22331_e) {
			if (t22331_e is DecoderFallbackException) {
				return null;
			} else {
				rethrow;
			}
		}
		return isCleanSvg(svg) ? (bytes, false) : null;
	}

	static List<String> without(Set<String> names, String name) {
		List<String> kept = <String>[];
		for (final String text in names) {
			{
				if (text != name) {
					kept.add(text);
				}
			}
		}
		return kept;
	}
}
