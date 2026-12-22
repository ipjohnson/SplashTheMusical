// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class CssDeclaration {
	late final String property;
	late final String value;
	String? referenceSuffix = null;
	late final String after;
	bool important = false;
	static const String KeyframesPrefix = "-stm-anim-";
	static final SearchValues PathData = SearchValues(chars("MmLlHhVvCcSsQqTtAaZz0123456789.,-+eE "), 0, 37);
	static final SearchValues SourceForbidden = SearchValues(chars(";{}()[]\\<>&!@/*`="), 0, 17);
	static final SearchValues StringForbidden = SearchValues(chars(";{}()[]\\<>&!@/*`=\r\u000c"), 0, 19);
	static final List<String?> Functions = CssDeclaration.buildFunctions();
	static final Set<String> Units = <String>{"px", "em", "rem", "ex", "ch", "pt", "pc", "in", "cm", "mm", "q", "vw", "vh", "vmin", "vmax", "%"};
	static final Set<String> GenericFamilies = <String>{"serif", "sans-serif", "monospace", "cursive", "fantasy", "system-ui", "ui-serif", "ui-sans-serif", "ui-monospace", "ui-rounded", "math", "emoji", "fangsong"};
	static final Set<String> ColorNames = <String>{"aliceblue", "antiquewhite", "aqua", "aquamarine", "azure", "beige", "bisque", "black", "blanchedalmond", "blue", "blueviolet", "brown", "burlywood", "cadetblue", "chartreuse", "chocolate", "coral", "cornflowerblue", "cornsilk", "crimson", "cyan", "darkblue", "darkcyan", "darkgoldenrod", "darkgray", "darkgreen", "darkgrey", "darkkhaki", "darkmagenta", "darkolivegreen", "darkorange", "darkorchid", "darkred", "darksalmon", "darkseagreen", "darkslateblue", "darkslategray", "darkslategrey", "darkturquoise", "darkviolet", "deeppink", "deepskyblue", "dimgray", "dimgrey", "dodgerblue", "firebrick", "floralwhite", "forestgreen", "fuchsia", "gainsboro", "ghostwhite", "gold", "goldenrod", "gray", "green", "greenyellow", "grey", "honeydew", "hotpink", "indianred", "indigo", "ivory", "khaki", "lavender", "lavenderblush", "lawngreen", "lemonchiffon", "lightblue", "lightcoral", "lightcyan", "lightgoldenrodyellow", "lightgray", "lightgreen", "lightgrey", "lightpink", "lightsalmon", "lightseagreen", "lightskyblue", "lightslategray", "lightslategrey", "lightsteelblue", "lightyellow", "lime", "limegreen", "linen", "magenta", "maroon", "mediumaquamarine", "mediumblue", "mediumorchid", "mediumpurple", "mediumseagreen", "mediumslateblue", "mediumspringgreen", "mediumturquoise", "mediumvioletred", "midnightblue", "mintcream", "mistyrose", "moccasin", "navajowhite", "navy", "oldlace", "olive", "olivedrab", "orange", "orangered", "orchid", "palegoldenrod", "palegreen", "paleturquoise", "palevioletred", "papayawhip", "peachpuff", "peru", "pink", "plum", "powderblue", "purple", "rebeccapurple", "red", "rosybrown", "royalblue", "saddlebrown", "salmon", "sandybrown", "seagreen", "seashell", "sienna", "silver", "skyblue", "slateblue", "slategray", "slategrey", "snow", "springgreen", "steelblue", "tan", "teal", "thistle", "tomato", "turquoise", "violet", "wheat", "white", "whitesmoke", "yellow", "yellowgreen"};

	CssDeclaration(String property, String value, String? referenceSuffix, String after, bool important) {
		this.property = property;
		this.value = value;
		this.referenceSuffix = referenceSuffix;
		this.after = after;
		this.important = important;
	}

	static CssDeclaration? fromThemeStringStringBool(String property, String value, bool important) {
		List<String?> text = List<String?>.filled(1, null);
		int? t20710_p;
		return ((((t20710_p = CssDeclaration.kind(property)) != null) && (t20710_p! != 12)) && CssDeclaration.tryThemeValue(value, text)) ? (CssDeclaration(property, text[0]!, null, "", important)) : null;
	}

	static CssDeclaration? animated(String property, String value, bool important) {
		int? kind = CssDeclaration.kind(property);
		return (((kind != null) && (kind! == 12)) && CssDeclaration.isAnimationValue(property, chars(value), 0, value.length, null)) ? (CssDeclaration(property, value, null, "", important)) : null;
	}

	static CssDeclaration? fromThemeStringMermaidValueString(String property, MermaidValue? value, String unit) {
		return CssDeclaration.fromThemeStringStringBool(property, "${(value == null) ? "undefined" : PreambleParser.toJsString(value!)}${unit}", false);
	}

	static CssDeclaration? withReference(String property, String before, String referenceSuffix, String after, bool important) {
		bool t20715_b = ((CssDeclaration.kind(property) == null) || (referenceSuffix.length == 0)) || (!CssDeclaration.isNames(chars(referenceSuffix), 0, referenceSuffix.length));
		if (!t20715_b) {
			Uint16List t20711_a = chars(before);
			int t20712_p = CharSpan.trimCharSpan(t20711_a, 0, before.length);
			int t20713_o = t20712_p ~/ 67108864;
			int t20714_n = t20712_p % 67108864;
			t20715_b = (!(t20714_n == 0)) && (before.contains(String.fromCharCode(59)) || (!CssDeclaration.tryThemeValue(before, List<String?>.filled(1, null))));
		}
		bool t20723_b = t20715_b;
		if (!t20723_b) {
			Uint16List t20716_a = chars(after);
			int t20717_p = CharSpan.trimCharSpan(t20716_a, 0, after.length);
			int t20718_o = t20717_p ~/ 67108864;
			int t20719_n = t20717_p % 67108864;
			int t20720_p = CharSpan.trimEndCharSpanChar(t20716_a, t20718_o, t20719_n, 59);
			int t20721_o = t20720_p ~/ 67108864;
			int t20722_n = t20720_p % 67108864;
			t20723_b = (!(t20722_n == 0)) && (!CssDeclaration.tryThemeValue(after, List<String?>.filled(1, null)));
		}
		if (t20723_b) {
			return null;
		}
		String Placeholder = "url(#)";
		StringBuffer builder = StringBuffer();
		Uint16List t20724_a = chars("${before}url(#)${after}");
		int t20725_p = CharSpan.trimCharSpan(t20724_a, 0, "${before}url(#)${after}".length);
		int t20726_o = t20725_p ~/ 67108864;
		int t20727_n = t20725_p % 67108864;
		int t20728_p = CharSpan.trimEndCharSpanChar(t20724_a, t20726_o, t20727_n, 59);
		int t20729_o = t20728_p ~/ 67108864;
		int t20730_n = t20728_p % 67108864;
		CssText.appendStylis(builder, t20724_a, t20729_o, t20730_n);
		String text = builder.toString();
		int at = text.indexOf("url(#)");
		return CssDeclaration(property, text.substring(0, at), referenceSuffix, text.substring(at + "url(#)".length, text.length), important);
	}

	static CssDeclaration? fromSource(Uint16List declaration_a, int declaration_o, int declaration_n, bool important) {
		int colon = SpanIndexOf.indexOfCharSpanChar(declaration_a, declaration_o, declaration_n, 58);
		if (colon < 0) {
			return null;
		}
		int t20731_p = CharSpan.trimCharSpan(declaration_a, declaration_o, colon);
		int t20732_o = t20731_p ~/ 67108864;
		int t20733_n = t20731_p % 67108864;
		String name = InvariantCase.toLowerInvariantString(String.fromCharCodes(declaration_a, t20732_o, t20732_o + t20733_n));
		int t20734_p = CharSpan.trimCharSpan(declaration_a, declaration_o + (colon + 1), declaration_n - (colon + 1));
		int t20735_o = t20734_p ~/ 67108864;
		int t20736_n = t20734_p % 67108864;
		Uint16List value_a = declaration_a;
		int value_o = t20735_o;
		int value_n = t20736_n;
		int? t20737_p;
		if (((((t20737_p = CssDeclaration.kind(name)) == null) || ((t20737_p! == 11) || (t20737_p! == 12))) || (value_n == 0)) || SearchValues.containsAny(value_a, value_o, value_n, CssDeclaration.SourceForbidden)) {
			return null;
		}
		String? text = (CharSpan.containsAnyCharSpanCharChar(value_a, value_o, value_n, 34, 39) && (t20737_p! != 7)) ? null : (CssDeclaration.cssWideKeyword(value_a, value_o, value_n) ?? ((t20737_p! == 0) ? CssDeclaration.paint(value_a, value_o, value_n, false) : ((t20737_p! == 1) ? CssDeclaration.paint(value_a, value_o, value_n, true) : ((t20737_p! == 2) ? CssDeclaration.length(value_a, value_o, value_n, true, false) : ((t20737_p! == 3) ? CssDeclaration.length(value_a, value_o, value_n, true, true) : ((t20737_p! == 4) ? CssDeclaration.fontSize(value_a, value_o, value_n) : ((t20737_p! == 5) ? CssDeclaration.alpha(value_a, value_o, value_n) : ((t20737_p! == 6) ? CssDeclaration.dasharray(value_a, value_o, value_n) : ((t20737_p! == 7) ? CssDeclaration.fontFamily(value_a, value_o, value_n) : ((t20737_p! == 8) ? CssDeclaration.fontWeight(value_a, value_o, value_n) : ((t20737_p! == 10) ? CssDeclaration.animation(value_a, value_o, value_n) : CssDeclaration.keyword(name, value_a, value_o, value_n))))))))))));
		return (text == null) ? null : (CssDeclaration(name, text!, null, "", important));
	}

	static bool isAllowedText(Uint16List declaration_a, int declaration_o, int declaration_n, String svgId) {
		int colon = SpanIndexOf.indexOfCharSpanChar(declaration_a, declaration_o, declaration_n, 58);
		String? property = (colon <= 0) ? null : (String.fromCharCodes(declaration_a, declaration_o, declaration_o + colon));
		int? t20738_p = null;
		if ((property == null) || ((t20738_p = CssDeclaration.kind(property!)) == null)) {
			return false;
		}
		Uint16List value_a = declaration_a;
		int value_o = declaration_o + (colon + 1);
		int value_n = declaration_n - (colon + 1);
		if (CharSpan.endsWithCharSpanCharSpan(value_a, value_o, value_n, chars("!important"), 0, 10)) {
			int t20739_o = value_o;
			int t20740_n = value_n - "!important".length;
			value_a = value_a;
			value_o = t20739_o;
			value_n = t20740_n;
		}
		if (t20738_p! == 12) {
			return CssDeclaration.isAnimationValue(property!, value_a, value_o, value_n, svgId);
		}
		String prefix = "url(#${svgId}";
		StringBuffer text = StringBuffer();
		int references = 0;
		int t20741_p;
		while ((t20741_p = CharSpan.indexOf(value_a, value_o, value_n, chars("url("), 0, 4)) >= 0) {
			int end = SpanIndexOf.indexOfCharSpanChar(value_a, value_o + t20741_p, value_n - t20741_p, 41);
			if (((end < 0) || (!CharSpan.startsWithCharSpanCharSpan(value_a, value_o + t20741_p, value_n - t20741_p, chars(prefix), 0, prefix.length))) || (!CssDeclaration.isNames(value_a, value_o + (t20741_p + prefix.length), (t20741_p + end) - (t20741_p + prefix.length)))) {
				return false;
			}
			(((text..write((String.fromCharCodes(value_a, value_o, value_o + t20741_p)) ?? "")))..writeCharCode(32));
			int t20742_o = value_o + ((t20741_p + end) + 1);
			int t20743_n = value_n - ((t20741_p + end) + 1);
			value_a = value_a;
			value_o = t20742_o;
			value_n = t20743_n;
			references++;
		}
		(text..write((String.fromCharCodes(value_a, value_o, value_o + value_n)) ?? ""));
		String rest = text.toString();
		bool t20749_b = CssDeclaration.tryThemeValue(rest, List<String?>.filled(1, null));
		if (!t20749_b) {
			bool t20748_b = references > 0;
			if (t20748_b) {
				Uint16List t20744_a = chars(rest);
				int t20745_p = CharSpan.trimCharSpan(t20744_a, 0, rest.length);
				int t20746_o = t20745_p ~/ 67108864;
				int t20747_n = t20745_p % 67108864;
				t20748_b = t20747_n == 0;
			}
			t20749_b = t20748_b;
		}
		return t20749_b;
	}

	static int? kind(String property) {
		return ((property == "fill") || (property == "stroke")) ? 1 : ((((property == "color") || (property == "background-color")) || (property == "stop-color")) ? 0 : ((property == "stroke-width") ? 2 : ((property == "stroke-dashoffset") ? 3 : ((property == "font-size") ? 4 : ((((property == "opacity") || (property == "fill-opacity")) || (property == "stroke-opacity")) ? 5 : ((property == "stroke-dasharray") ? 6 : ((property == "font-family") ? 7 : ((property == "font-weight") ? 8 : (((((((((property == "font-style") || (property == "stroke-linecap")) || (property == "stroke-linejoin")) || (property == "visibility")) || (property == "display")) || (property == "text-decoration")) || (property == "text-anchor")) || (property == "text-align")) ? 9 : ((property == "animation") ? 10 : ((((((((((((((((((((property == "filter") || (property == "margin")) || (property == "--mermaid-font-family")) || (property == "--mermaid-alt-font-family")) || (property == "cursor")) || (property == "position")) || (property == "max-width")) || (property == "padding")) || (property == "background")) || (property == "border")) || (property == "border-radius")) || (property == "pointer-events")) || (property == "z-index")) || (property == "height")) || (property == "overflow")) || (property == "vertical-align")) || (property == "paint-order")) || (property == "shape-rendering")) || (property == "mix-blend-mode")) ? 11 : ((((((((((((((property == "animation-name") || (property == "animation-duration")) || (property == "animation-timing-function")) || (property == "animation-delay")) || (property == "animation-iteration-count")) || (property == "animation-fill-mode")) || (property == "animation-play-state")) || (property == "offset-path")) || (property == "offset-distance")) || (property == "transform-box")) || (property == "transform-origin")) || (property == "translate")) || (property == "scale")) ? 12 : null))))))))))));
	}

	static bool isAnimationValue(String property, Uint16List value_a, int value_o, int value_n, String? svgId) {
		int t20750_p = 0;
		return (property == "animation-name") ? CssDeclaration.isList(value_a, value_o, value_n, svgId) : ((property == "animation-duration") ? CssDeclaration.isTime(value_a, value_o, value_n, false) : ((property == "animation-delay") ? CssDeclaration.isTime(value_a, value_o, value_n, true) : ((property == "animation-timing-function") ? ((CharSpan.isText(value_a, value_o, value_n, "linear") || CharSpan.isText(value_a, value_o, value_n, "step-end")) || CssDeclaration.isCubicBezier(value_a, value_o, value_n)) : ((property == "animation-iteration-count") ? (CharSpan.isText(value_a, value_o, value_n, "1") || CharSpan.isText(value_a, value_o, value_n, "infinite")) : ((property == "animation-fill-mode") ? CharSpan.isText(value_a, value_o, value_n, "both") : ((property == "animation-play-state") ? (CharSpan.isText(value_a, value_o, value_n, "paused") || CharSpan.isText(value_a, value_o, value_n, "running")) : ((property == "offset-path") ? CssDeclaration.isPathFunction(value_a, value_o, value_n) : ((property == "offset-distance") ? (CharSpan.endsWithCharSpanChar(value_a, value_o, value_n, 37) && CssDeclaration.isPlainNumber(value_a, value_o, value_n - 1, false)) : ((property == "transform-box") ? (CharSpan.isText(value_a, value_o, value_n, "fill-box") || CharSpan.isText(value_a, value_o, value_n, "view-box")) : ((property == "transform-origin") ? (CharSpan.isText(value_a, value_o, value_n, "50% 50%") || CharSpan.isText(value_a, value_o, value_n, "0 0")) : ((property == "translate") ? ((((t20750_p = SpanIndexOf.indexOfCharSpanChar(value_a, value_o, value_n, 32)) > 0) && CssDeclaration.isPixels(value_a, value_o, t20750_p)) && CssDeclaration.isPixels(value_a, value_o + (t20750_p + 1), value_n - (t20750_p + 1))) : ((property == "scale") ? CssDeclaration.isPlainNumber(value_a, value_o, value_n, true) : false))))))))))));
	}

	static bool isPixels(Uint16List value_a, int value_o, int value_n) {
		return CharSpan.endsWithCharSpanCharSpan(value_a, value_o, value_n, chars("px"), 0, 2) && CssDeclaration.isPlainNumber(value_a, value_o, value_n - 2, true);
	}

	static bool isList(Uint16List value_a, int value_o, int value_n, String? svgId) {
		Uint16List t20751_a = value_a;
		int t20752_o = value_o;
		int t20753_n = value_n;
		int t20754_c = 44;
		int t20755_s = 0;
		int t20756_e = CharSpan.splitEnd(t20751_a, t20752_o, t20753_n, t20755_s, t20754_c);
		for (; t20755_s <= t20753_n; t20755_s = t20756_e + 1, t20756_e = CharSpan.splitEnd(t20751_a, t20752_o, t20753_n, t20755_s, t20754_c)) {
			{
				Uint16List name_a = value_a;
				int name_o = value_o + t20755_s;
				int name_n = t20756_e - t20755_s;
				int prefix = (svgId == null) ? CharSpan.indexOf(name_a, name_o, name_n, chars("-stm-anim-"), 0, 10) : svgId!.length;
				if (((((!CssText.isIdentifier(name_a, name_o, name_n)) || (prefix <= 0)) || (name_n <= (prefix + "-stm-anim-".length))) || (!CharSpan.startsWithCharSpanCharSpan(name_a, name_o + prefix, name_n - prefix, chars("-stm-anim-"), 0, 10))) || ((svgId != null) && (!CharSpan.startsWithCharSpanCharSpan(name_a, name_o, name_n, chars(svgId!), 0, svgId!.length)))) {
					return false;
				}
			}
		}
		return true;
	}

	static bool isTime(Uint16List value_a, int value_o, int value_n, bool negative) {
		return CharSpan.endsWithCharSpanChar(value_a, value_o, value_n, 115) && CssDeclaration.isPlainNumber(value_a, value_o, value_n - 1, negative);
	}

	static bool isCubicBezier(Uint16List value_a, int value_o, int value_n) {
		if ((!CharSpan.startsWithCharSpanCharSpan(value_a, value_o, value_n, chars("cubic-bezier("), 0, 13)) || (!CharSpan.endsWithCharSpanChar(value_a, value_o, value_n, 41))) {
			return false;
		}
		Uint16List arguments__a = value_a;
		int arguments__o = value_o + "cubic-bezier(".length;
		int arguments__n = (value_n - 1) - "cubic-bezier(".length;
		int count = 0;
		Uint16List t20757_a = arguments__a;
		int t20758_o = arguments__o;
		int t20759_n = arguments__n;
		int t20760_c = 44;
		int t20761_s = 0;
		int t20762_e = CharSpan.splitEnd(t20757_a, t20758_o, t20759_n, t20761_s, t20760_c);
		for (; t20761_s <= t20759_n; t20761_s = t20762_e + 1, t20762_e = CharSpan.splitEnd(t20757_a, t20758_o, t20759_n, t20761_s, t20760_c)) {
			{
				if (!CssDeclaration.isPlainNumber(arguments__a, arguments__o + t20761_s, t20762_e - t20761_s, true)) {
					return false;
				}
				count++;
			}
		}
		return count == 4;
	}

	static bool isPathFunction(Uint16List value_a, int value_o, int value_n) {
		return ((CharSpan.startsWithCharSpanCharSpan(value_a, value_o, value_n, chars("path(\""), 0, 6) && CharSpan.endsWithCharSpanCharSpan(value_a, value_o, value_n, chars("\")"), 0, 2)) && (value_n > 8)) && (!SearchValues.containsAnyExcept(value_a, value_o + 6, (value_n - 2) - 6, CssDeclaration.PathData));
	}

	static bool isPlainNumber(Uint16List value_a, int value_o, int value_n, bool negative) {
		if (negative && CharSpan.startsWithCharSpanChar(value_a, value_o, value_n, 45)) {
			int t20763_o = value_o + 1;
			int t20764_n = value_n - 1;
			value_a = value_a;
			value_o = t20763_o;
			value_n = t20764_n;
		}
		int point = SpanIndexOf.indexOfCharSpanChar(value_a, value_o, value_n, 46);
		Uint16List whole_a = value_a;
		int whole_o = value_o;
		int whole_n = (point < 0) ? value_n : point;
		Uint16List fraction_a = (point < 0) ? (Uint16List.fromList([])) : value_a;
		int fraction_o = (point < 0) ? 0 : (value_o + (point + 1));
		int fraction_n = (point < 0) ? 0 : (value_n - (point + 1));
		return ((!(whole_n == 0)) && (!CharSpan.containsAnyExceptInRange(whole_a, whole_o, whole_n, 48, 57))) && ((point < 0) || ((!(fraction_n == 0)) && (!CharSpan.containsAnyExceptInRange(fraction_a, fraction_o, fraction_n, 48, 57))));
	}

	static List<String?> buildFunctions() {
		return <String?>["rgb", "rgba", "hsl", "hsla", "drop-shadow", "blur"];
	}

	static bool isNames(Uint16List text_a, int text_o, int text_n) {
		Uint16List t20765_a = text_a;
		int t20766_o = text_o;
		int t20767_n = text_n;
		for (int t20768_i = 0; t20768_i < t20767_n; t20768_i++) {
			int c = t20765_a[t20766_o + t20768_i];
			{
				if (!CssText.isNameChar(c)) {
					return false;
				}
			}
		}
		return true;
	}

	static bool tryThemeValue(String value, List<String?> text) {
		text[0] = "";
		Uint16List t20769_a = chars(value);
		int t20770_p = CharSpan.trimEndCharSpan(t20769_a, 0, value.length);
		int t20771_o = t20770_p ~/ 67108864;
		int t20772_n = t20770_p % 67108864;
		Uint16List span_a = t20769_a;
		int span_o = t20771_o;
		int span_n = t20772_n;
		while ((span_n > 0) && (span_a[span_o + (span_n - 1)] == 59)) {
			int t20773_p = CharSpan.trimEndCharSpan(span_a, span_o, span_n - 1);
			int t20774_o = t20773_p ~/ 67108864;
			int t20775_n = t20773_p % 67108864;
			int t20776_o = t20774_o;
			int t20777_n = t20775_n;
			span_a = span_a;
			span_o = t20776_o;
			span_n = t20777_n;
		}
		int t20778_p = CharSpan.trimStartCharSpan(span_a, span_o, span_n);
		int t20779_o = t20778_p ~/ 67108864;
		int t20780_n = t20778_p % 67108864;
		int t20781_o = t20779_o;
		int t20782_n = t20780_n;
		span_a = span_a;
		span_o = t20781_o;
		span_n = t20782_n;
		if (span_n == 0) {
			return false;
		}
		int depth = 0;
		for (int i = 0; i < span_n; i++) {
			int c = span_a[span_o + i];
			if ((c == 34) || (c == 39)) {
				int end = CharSpan.indexOfAnyCharSpanCharCharChar(span_a, span_o + (i + 1), span_n - (i + 1), c, 92, 10);
				if (((end < 0) || (span_a[span_o + ((i + 1) + end)] != c)) || SearchValues.containsAny(span_a, span_o + (i + 1), end, CssDeclaration.StringForbidden)) {
					return false;
				}
				i += end + 1;
			} else if (c == 40) {
				int name = i;
				while ((name > 0) && CssText.isNameChar(span_a[span_o + (name - 1)])) {
					name--;
				}
				if (!CssText.isOneOfIgnoreCase(span_a, span_o + name, i - name, CssDeclaration.Functions)) {
					return false;
				}
				depth++;
			} else if (c == 41) {
				if ((--depth) < 0) {
					return false;
				}
			} else if (!(((CssText.isNameChar(c) || CssText.isWhitespace(c)) || (((((c == 35) || (c == 46)) || (c == 37)) || (c == 43)) || (c == 44))) || ((c == 47) && (depth > 0)))) {
				return false;
			}
		}
		if (depth != 0) {
			return false;
		}
		StringBuffer builder = StringBuffer();
		CssText.appendStylis(builder, span_a, span_o, span_n);
		text[0] = builder.toString();
		return true;
	}

	static String? cssWideKeyword(Uint16List value_a, int value_o, int value_n) {
		return CharSpan.sequenceEqualIgnoreCase(value_a, value_o, value_n, chars("inherit"), 0, 7) ? "inherit" : (CharSpan.sequenceEqualIgnoreCase(value_a, value_o, value_n, chars("initial"), 0, 7) ? "initial" : (CharSpan.sequenceEqualIgnoreCase(value_a, value_o, value_n, chars("unset"), 0, 5) ? "unset" : (CharSpan.sequenceEqualIgnoreCase(value_a, value_o, value_n, chars("revert"), 0, 6) ? "revert" : null)));
	}

	static String? paint(Uint16List value_a, int value_o, int value_n, bool none) {
		if (value_a[value_o] == 35) {
			return CssDeclaration.hexColor(value_a, value_o + 1, value_n - 1);
		}
		String lower = InvariantCase.toLowerInvariantString(String.fromCharCodes(value_a, value_o, value_o + value_n));
		return (((none && (lower == "none")) || ((lower == "transparent") || (lower == "currentcolor"))) || CssDeclaration.ColorNames.contains(lower)) ? lower : null;
	}

	static String? hexColor(Uint16List hex_a, int hex_o, int hex_n) {
		List<int> bits = List<int>.filled(1, 0);
		int t20783_p;
		if ((!(((((t20783_p = hex_n) == 3) || (t20783_p == 4)) || (t20783_p == 6)) || (t20783_p == 8))) || (!IntParse.tryParseUIntCharSpanIntOutUInt(hex_a, hex_o, hex_n, 512, bits))) {
			return null;
		}
		int digit = (hex_n <= 4) ? 4 : 8;
		int count = (hex_n * 4) ~/ digit;
		Int32List channels_a = Int32List.fromList([0, 0, 0, 255]);
		int channels_o = 0;
		int channels_n = 4;
		for (int i = 0; i < count; i++) {
			int channel = ((bits[0] >> ((((count - 1) - i) * digit) & 31)) & (((1 << (digit & 31)).toUnsigned(32)) - 1)).toSigned(32);
			channels_a[channels_o + i] = (digit == 4) ? (channel * 17) : channel;
		}
		if (channels_a[channels_o + 3] == 255) {
			return "rgb(${channels_a[channels_o]}, ${channels_a[channels_o + 1]}, ${channels_a[channels_o + 2]})";
		}
		double alpha = MathRound.roundIn((channels_a[channels_o + 3].toDouble()) / 255.0, 2, 1);
		if ((MathRound.roundIn(alpha * 255.0, 0, 1).toInt()) != channels_a[channels_o + 3]) {
			alpha = MathRound.roundIn((channels_a[channels_o + 3].toDouble()) / 255.0, 3, 1);
		}
		return "rgba(${channels_a[channels_o]}, ${channels_a[channels_o + 1]}, ${channels_a[channels_o + 2]}, ${CssText.number(alpha)})";
	}

	static bool tryNumber(Uint16List token_a, int token_o, int token_n, Float64List number, List<String?> unit) {
		int end = 0;
		int t20784_p;
		int t20785_p;
		int t20786_p;
		while ((end < token_n) && ((CharIsAscii.isAsciiDigit(token_a[token_o + end]) || ((((t20784_p = token_a[token_o + end]) == 46) || (t20784_p == 43)) || (t20784_p == 45))) || (((((t20785_p = token_a[token_o + end]) == 101) || (t20785_p == 69)) && ((end + 1) < token_n)) && (CharIsAscii.isAsciiDigit(token_a[token_o + (end + 1)]) || (((t20786_p = token_a[token_o + (end + 1)]) == 43) || (t20786_p == 45)))))) {
			end++;
		}
		unit[0] = InvariantCase.toLowerInvariantString(String.fromCharCodes(token_a, token_o + end, (token_o + end) + (token_n - end)));
		return (doubleTryParseSpan(token_a, token_o, end, 164, number)) && number[0].isFinite;
	}

	static String? length(Uint16List value_a, int value_o, int value_n, bool unitless, bool negative) {
		Float64List number = Float64List(1);
		List<String?> unit = List<String?>.filled(1, null);
		if (((!CssDeclaration.tryNumber(value_a, value_o, value_n, number, unit)) || ((number[0] < 0.0) && (!negative))) || ((unit[0]!.length == 0) ? (!unitless) : (!CssDeclaration.Units.contains(unit[0]!)))) {
			return null;
		}
		return "${CssText.number(number[0])}${unit[0]!}";
	}

	static String? fontSize(Uint16List value_a, int value_o, int value_n) {
		String lower = InvariantCase.toLowerInvariantString(String.fromCharCodes(value_a, value_o, value_o + value_n));
		if ((((((((((lower == "xx-small") || (lower == "x-small")) || (lower == "small")) || (lower == "medium")) || (lower == "large")) || (lower == "x-large")) || (lower == "xx-large")) || (lower == "xxx-large")) || (lower == "smaller")) || (lower == "larger")) {
			return lower;
		}
		Float64List number = Float64List(1);
		return (CssDeclaration.tryNumber(value_a, value_o, value_n, number, List<String?>.filled(1, null)) && (number[0] == 0.0)) ? "0px" : CssDeclaration.length(value_a, value_o, value_n, false, false);
	}

	static String? alpha(Uint16List value_a, int value_o, int value_n) {
		Float64List number = Float64List(1);
		List<String?> unit = List<String?>.filled(1, null);
		String t20787_p;
		if ((!CssDeclaration.tryNumber(value_a, value_o, value_n, number, unit)) || (!(((t20787_p = unit[0]!) == "") || (t20787_p == "%")))) {
			return null;
		}
		return CssText.number((unit[0]!.length == 0) ? number[0] : (number[0] / 100.0));
	}

	static String? dasharray(Uint16List value_a, int value_o, int value_n) {
		if (CharSpan.sequenceEqualIgnoreCase(value_a, value_o, value_n, chars("none"), 0, 4)) {
			return "none";
		}
		StringBuffer builder = StringBuffer();
		Uint16List t20788_a = value_a;
		int t20789_o = value_o;
		int t20790_n = value_n;
		Uint16List t20791_a = chars(" \t\n\r\u000c,");
		int t20792_o = 0;
		int t20793_n = 6;
		int t20794_s = 0;
		int t20795_e = CharSpan.splitAnyEnd(t20788_a, t20789_o, t20790_n, t20794_s, t20791_a, t20792_o, t20793_n);
		for (; t20794_s <= t20790_n; t20794_s = t20795_e + 1, t20795_e = CharSpan.splitAnyEnd(t20788_a, t20789_o, t20790_n, t20794_s, t20791_a, t20792_o, t20793_n)) {
			{
				if ((t20795_e - t20794_s) == 0) {
					continue;
				}
				String? length = null;
				if ((length = CssDeclaration.length(value_a, value_o + t20794_s, t20795_e - t20794_s, true, false)) == null) {
					return null;
				}
				(((builder..write(((builder.length == 0) ? "" : ",") ?? "")))..write(length! ?? ""));
			}
		}
		return (builder.length == 0) ? null : builder.toString();
	}

	static String? fontWeight(Uint16List value_a, int value_o, int value_n) {
		String lower = InvariantCase.toLowerInvariantString(String.fromCharCodes(value_a, value_o, value_o + value_n));
		if ((((lower == "normal") || (lower == "bold")) || (lower == "bolder")) || (lower == "lighter")) {
			return lower;
		}
		Float64List number = Float64List(1);
		List<String?> unit = List<String?>.filled(1, null);
		double t20797_p = 0.0;
		return ((CssDeclaration.tryNumber(value_a, value_o, value_n, number, unit) && (unit[0]!.length == 0)) && (((t20797_p = number[0]) >= 1.0) && (t20797_p <= 1000.0))) ? CssText.number(number[0]) : null;
	}

	static String? animation(Uint16List value_a, int value_o, int value_n) {
		String? name = null;
		String? duration = null;
		String? timing = null;
		String? count = null;
		Uint16List t20798_a = value_a;
		int t20799_o = value_o;
		int t20800_n = value_n;
		Uint16List t20801_a = chars(" \t\n\r\u000c");
		int t20802_o = 0;
		int t20803_n = 5;
		int t20804_s = 0;
		int t20805_e = CharSpan.splitAnyEnd(t20798_a, t20799_o, t20800_n, t20804_s, t20801_a, t20802_o, t20803_n);
		for (; t20804_s <= t20800_n; t20804_s = t20805_e + 1, t20805_e = CharSpan.splitAnyEnd(t20798_a, t20799_o, t20800_n, t20804_s, t20801_a, t20802_o, t20803_n)) {
			{
				Uint16List token_a = value_a;
				int token_o = value_o + t20804_s;
				int token_n = t20805_e - t20804_s;
				if (token_n == 0) {
					continue;
				}
				String lower = InvariantCase.toLowerInvariantString(String.fromCharCodes(token_a, token_o, token_o + token_n));
				if (((((((lower == "linear") || (lower == "ease")) || (lower == "ease-in")) || (lower == "ease-out")) || (lower == "ease-in-out")) || (lower == "step-start")) || (lower == "step-end")) {
					if (timing != null) {
						return null;
					}
					timing = lower;
				} else if (lower == "infinite") {
					if (count != null) {
						return null;
					}
					count = lower;
				} else {
					int t20806_p = 0;
					if (CharIsAscii.isAsciiDigit(token_a[token_o]) || (((t20806_p = token_a[token_o]) == 46) || (t20806_p == 43))) {
						Float64List number = Float64List(1);
						List<String?> unit = List<String?>.filled(1, null);
						if ((!CssDeclaration.tryNumber(token_a, token_o, token_n, number, unit)) || (number[0] < 0.0)) {
							return null;
						}
						String t20807_p;
						if ((((t20807_p = unit[0]!) == "s") || (t20807_p == "ms")) && (duration == null)) {
							duration = "${CssText.number(number[0])}${unit[0]!}";
						} else if ((unit[0]!.length == 0) && (count == null)) {
							count = CssText.number(number[0]);
						} else {
							return null;
						}
					} else if ((name == null) && MermaidStylesheet.KeyframeNames.contains(String.fromCharCodes(token_a, token_o, token_o + token_n))) {
						name = String.fromCharCodes(token_a, token_o, token_o + token_n);
					} else {
						return null;
					}
				}
			}
		}
		return (name == null) ? null : "${duration ?? "0s"} ${timing ?? "ease"} 0s ${count ?? "1"} normal none running ${name!}";
	}

	static String? fontFamily(Uint16List value_a, int value_o, int value_n) {
		StringBuffer builder = StringBuffer();
		Uint16List t20808_a = value_a;
		int t20809_o = value_o;
		int t20810_n = value_n;
		int t20811_c = 44;
		int t20812_s = 0;
		int t20813_e = CharSpan.splitEnd(t20808_a, t20809_o, t20810_n, t20812_s, t20811_c);
		for (; t20812_s <= t20810_n; t20812_s = t20813_e + 1, t20813_e = CharSpan.splitEnd(t20808_a, t20809_o, t20810_n, t20812_s, t20811_c)) {
			{
				int t20814_p = CharSpan.trimCharSpan(value_a, value_o + t20812_s, t20813_e - t20812_s);
				int t20815_o = t20814_p ~/ 67108864;
				int t20816_n = t20814_p % 67108864;
				Uint16List family_a = value_a;
				int family_o = t20815_o;
				int family_n = t20816_n;
				if (family_n == 0) {
					return null;
				}
				(builder..write(((builder.length == 0) ? "" : ",") ?? ""));
				int t20817_p;
				if (((t20817_p = family_a[family_o]) == 34) || (t20817_p == 39)) {
					if ((((family_n < 2) || (family_a[family_o + (family_n - 1)] != family_a[family_o])) || CharSpan.containsAnyCharSpanCharChar(family_a, family_o + 1, (family_n - 1) - 1, 34, 39)) || CharSpan.containsAnyCharSpanCharCharChar(family_a, family_o + 1, (family_n - 1) - 1, 10, 13, 12)) {
						return null;
					}
					((((builder..writeCharCode(34))..write((String.fromCharCodes(family_a, family_o + 1, (family_o + 1) + ((family_n - 1) - 1))) ?? "")))..writeCharCode(34));
					continue;
				}
				int names = 0;
				StringBuffer words = StringBuffer();
				Uint16List t20818_a = family_a;
				int t20819_o = family_o;
				int t20820_n = family_n;
				Uint16List t20821_a = chars(" \t\n\r\u000c");
				int t20822_o = 0;
				int t20823_n = 5;
				int t20824_s = 0;
				int t20825_e = CharSpan.splitAnyEnd(t20818_a, t20819_o, t20820_n, t20824_s, t20821_a, t20822_o, t20823_n);
				for (; t20824_s <= t20820_n; t20824_s = t20825_e + 1, t20825_e = CharSpan.splitAnyEnd(t20818_a, t20819_o, t20820_n, t20824_s, t20821_a, t20822_o, t20823_n)) {
					{
						if ((t20825_e - t20824_s) == 0) {
							continue;
						}
						if (!CssText.isIdentifier(family_a, family_o + t20824_s, t20825_e - t20824_s)) {
							return null;
						}
						(((words..write((((names++) == 0) ? "" : " ") ?? "")))..write((String.fromCharCodes(family_a, family_o + t20824_s, (family_o + t20824_s) + (t20825_e - t20824_s))) ?? ""));
					}
				}
				String lower = InvariantCase.toLowerInvariantString(words.toString());
				if ((names == 1) && CssDeclaration.GenericFamilies.contains(lower)) {
					(builder..write(lower ?? ""));
				} else if ((names == 1) && (((((lower == "inherit") || (lower == "initial")) || (lower == "unset")) || (lower == "revert")) || (lower == "default"))) {
					return null;
				} else {
					(builder..write(((names == 1) ? words.toString() : "\"${words.toString()}\"") ?? ""));
				}
			}
		}
		return builder.toString();
	}

	static String? keyword(String property, Uint16List value_a, int value_o, int value_n) {
		String lower = InvariantCase.toLowerInvariantString(String.fromCharCodes(value_a, value_o, value_o + value_n));
		bool allowed = (property == "font-style") ? (((lower == "normal") || (lower == "italic")) || (lower == "oblique")) : ((property == "stroke-linecap") ? (((lower == "butt") || (lower == "round")) || (lower == "square")) : ((property == "stroke-linejoin") ? (((((lower == "miter") || (lower == "round")) || (lower == "bevel")) || (lower == "arcs")) || (lower == "miter-clip")) : ((property == "visibility") ? (((lower == "visible") || (lower == "hidden")) || (lower == "collapse")) : ((property == "display") ? (((((((((lower == "none") || (lower == "inline")) || (lower == "block")) || (lower == "inline-block")) || (lower == "flex")) || (lower == "inline-flex")) || (lower == "grid")) || (lower == "inline-grid")) || (lower == "contents")) : ((property == "text-decoration") ? ((((lower == "none") || (lower == "underline")) || (lower == "overline")) || (lower == "line-through")) : ((property == "text-anchor") ? (((lower == "start") || (lower == "middle")) || (lower == "end")) : ((property == "text-align") ? ((((((lower == "start") || (lower == "end")) || (lower == "left")) || (lower == "right")) || (lower == "center")) || (lower == "justify")) : false)))))));
		return allowed ? lower : null;
	}
}
