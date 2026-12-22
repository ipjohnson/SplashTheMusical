// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class FlowchartLabels {
	static final Set<String> AllowedTags = <String>{"a", "abbr", "acronym", "address", "area", "article", "aside", "audio", "b", "bdi", "bdo", "big", "blink", "blockquote", "body", "br", "button", "canvas", "caption", "center", "cite", "code", "col", "colgroup", "content", "data", "datalist", "dd", "decorator", "del", "details", "dfn", "dialog", "dir", "div", "dl", "dt", "element", "em", "fieldset", "figcaption", "figure", "font", "footer", "form", "h1", "h2", "h3", "h4", "h5", "h6", "head", "header", "hgroup", "hr", "html", "i", "img", "input", "ins", "kbd", "label", "legend", "li", "main", "map", "mark", "marquee", "menu", "menuitem", "meter", "nav", "nobr", "ol", "optgroup", "option", "output", "p", "picture", "pre", "progress", "q", "rp", "rt", "ruby", "s", "samp", "search", "section", "select", "shadow", "slot", "small", "source", "spacer", "span", "strike", "strong", "style", "sub", "summary", "sup", "table", "tbody", "td", "template", "textarea", "tfoot", "th", "thead", "time", "tr", "track", "tt", "u", "ul", "var", "video", "wbr", ...FlowchartLabels.svgTags.cast<String>(), ...FlowchartLabels.svgFilterTags.cast<String>(), ...FlowchartLabels.mathMlTags.cast<String>()};
	static final Set<String> AllSvgTags = <String>{...FlowchartLabels.svgTags.cast<String>(), ...FlowchartLabels.svgFilterTags.cast<String>(), ...FlowchartLabels.svgDisallowedTags.cast<String>()};
	static final Set<String> AllMathMlTags = <String>{...FlowchartLabels.mathMlTags.cast<String>(), ...FlowchartLabels.mathMlDisallowedTags.cast<String>()};
	static final Set<String> CommonSvgAndHtmlTags = <String>{"title", "style", "font", "a", "script"};
	static final Set<String> ForbidContents = <String>{"annotation-xml", "audio", "colgroup", "desc", "foreignobject", "head", "iframe", "math", "mi", "mn", "mo", "ms", "mtext", "noembed", "noframes", "noscript", "plaintext", "script", "selectedcontent", "style", "svg", "template", "thead", "title", "video", "xmp"};
	static final Set<String> VoidTags = <String>{"area", "base", "basefont", "bgsound", "br", "col", "embed", "frame", "hr", "img", "input", "keygen", "link", "meta", "param", "source", "track", "wbr"};
	static final Set<String> IgnoredInBody = <String>{"body", "caption", "col", "colgroup", "frame", "head", "html", "tbody", "td", "tfoot", "th", "thead", "tr"};
	static final SearchValues WordCharsAndDigits = SearchValues(chars("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789"), 0, 62);

	static String textStringFlowchartLabelTypeBoolList(String label, int type, bool htmlLabels, List<String>? icons) {
		return FlowchartLabels.textStringFlowchartLabelTypeBoolListBool(label, type, htmlLabels, icons, true);
	}

	static String markdownRunText(String run, bool htmlLabels) {
		return FlowchartLabels.textStringFlowchartLabelTypeBoolListBool(run, 0, htmlLabels, null, !htmlLabels);
	}

	static String textStringFlowchartLabelTypeBoolListBool(String label, int type, bool htmlLabels, List<String>? icons, bool backslashBreaks) {
		if (!htmlLabels) {
			return FlowchartLabels.svgText(FlowchartLabels.svgLines(label, type));
		}
		int t10307_b = label.length + 8;
		StringBuffer html = StringBuffer();
		FlowchartLabels.withHtmlEntities(chars(label), 0, label.length, html);
		String text = html.toString();
		(html..clear());
		if (type == 2) {
			FlowchartLabels.markdownText(chars(text), 0, text.length, html);
		} else if (backslashBreaks) {
			FlowchartLabels.lineBreaks(chars(text), 0, text.length, html);
		} else {
			(html..write(text ?? ""));
		}
		text = html.toString();
		(html..clear());
		FlowchartLabels.replaceIcons(chars(text), 0, text.length, html, icons);
		Uint16List t10308_a = chars(html.toString());
		return FlowchartLabels.htmlText(t10308_a, 0, t10308_a.length);
	}

	static List<List<LabelRun>> svgLines(String label, int type) {
		int t10309_b = label.length + 8;
		StringBuffer html = StringBuffer();
		FlowchartLabels.withHtmlEntities(chars(label), 0, label.length, html);
		String entities = html.toString();
		(html..clear());
		FlowchartLabels.sanitize(chars(entities), 0, entities.length, html, null);
		String text = html.toString();
		bool markdown = type == 2;
		List<List<LabelRun>> lines = <List<LabelRun>>[];
		Uint16List span_a = chars(text);
		int span_o = 0;
		int span_n = span_a.length;
		int lineStart = 0;
		for (int i = 0; i <= span_n; i++) {
			int breakLength = (i == span_n) ? 0 : ((span_a[span_o + i] == 10) ? 1 : (((((span_a[span_o + i] == 92) && (!markdown)) && ((i + 1) < span_n)) && (span_a[span_o + (i + 1)] == 110)) ? 2 : ((span_a[span_o + i] == 60) ? FlowchartLabels.breakTagLength(span_a, span_o + i, span_n - i) : 0)));
			if ((i < span_n) && (breakLength == 0)) {
				continue;
			}
			List<LabelRun> words = <LabelRun>[];
			if (markdown) {
				List<(String, bool, bool)> t10310_l = FlowchartLabelText.markdownRuns(String.fromCharCodes(span_a, span_o + lineStart, (span_o + lineStart) + (i - lineStart)));
				int t10311_n = t10310_l.length;
				for (int t10312_i = 0; t10312_i < t10311_n; t10312_i++) {
					(String, bool, bool) t10313_e = t10310_l[t10312_i];
					String run = t10313_e.$1;
					bool bold = t10313_e.$2;
					bool italic = t10313_e.$3;
					{
						FlowchartLabels.spaceSeparatedWords(chars(run!), 0, run!.length, bold, italic, words);
					}
				}
				if (words.length > 0) {
					lines.add(words);
				}
			} else {
				int t10314_p = CharSpan.trimCharSpan(span_a, span_o + lineStart, i - lineStart);
				int t10315_o = t10314_p ~/ 67108864;
				int t10316_n = t10314_p % 67108864;
				FlowchartLabels.words(span_a, t10315_o, t10316_n, words);
				lines.add(words);
			}
			i += math.max(breakLength, 1) - 1;
			lineStart = i + 1;
		}
		return lines;
	}

	static String htmlTextOf(String label) {
		int t10317_b = label.length + 8;
		StringBuffer html = StringBuffer();
		FlowchartLabels.withHtmlEntities(chars(label), 0, label.length, html);
		Uint16List t10318_a = chars(html.toString());
		return FlowchartLabels.htmlText(t10318_a, 0, t10318_a.length);
	}

	static String svgText(List<List<LabelRun>> lines) {
		StringBuffer output = StringBuffer();
		List<List<LabelRun>> t10319_l = lines;
		int t10320_n = t10319_l.length;
		for (int t10321_i = 0; t10321_i < t10320_n; t10321_i++) {
			List<LabelRun> line = t10319_l[t10321_i];
			{
				for (int i = 0; i < line.length; i++) {
					if (i > 0) {
						(output..writeCharCode(32));
					}
					(output..write(line[i].text ?? ""));
				}
			}
		}
		return output.toString();
	}

	static String decodeSvgWord(Uint16List word_a, int word_o, int word_n) {
		return CharSpan.containsCharSpanChar(word_a, word_o, word_n, 38) ? StringReplace.replaceStringStringString(StringReplace.replaceStringStringString(StringReplace.replaceStringStringString(String.fromCharCodes(word_a, word_o, word_o + word_n), "&lt;", "<"), "&gt;", ">"), "&amp;", "&") : (String.fromCharCodes(word_a, word_o, word_o + word_n));
	}

	static int breakTagLength(Uint16List text_a, int text_o, int text_n) {
		if ((text_n < 4) || (!CharSpan.sequenceEqualIgnoreCase(text_a, text_o + 1, 3 - 1, chars("br"), 0, 2))) {
			return 0;
		}
		int at = 3;
		while ((at < text_n) && CharIsWhiteSpace.isWhiteSpace(text_a[text_o + at])) {
			at++;
		}
		if ((at < text_n) && (text_a[text_o + at] == 47)) {
			at++;
		}
		return ((at < text_n) && (text_a[text_o + at] == 62)) ? (at + 1) : 0;
	}

	static void words(Uint16List line_a, int line_o, int line_n, List<LabelRun> output) {
		int i = 0;
		while (i < line_n) {
			int end;
			int t10322_p = 0;
			if ((line_a[line_o + i] == 60) && ((t10322_p = SpanIndexOf.indexOfCharSpanChar(line_a, line_o + (i + 1), line_n - (i + 1), 62)) > 0)) {
				end = ((i + 1) + t10322_p) + 1;
			} else {
				int t10323_p = 0;
				if (CharIsWhiteSpace.isWhiteSpace(line_a[line_o + i]) || (((t10323_p = line_a[line_o + i]) == 60) || (t10323_p == 62))) {
					i++;
					continue;
				} else {
					end = i;
					int t10324_p;
					while (((end < line_n) && (!CharIsWhiteSpace.isWhiteSpace(line_a[line_o + end]))) && (!(((t10324_p = line_a[line_o + end]) == 60) || (t10324_p == 62)))) {
						end++;
					}
				}
			}
			output.add(LabelRun.ofStringBoolBool(FlowchartLabels.decodeSvgWord(line_a, line_o + i, end - i), false, false));
			i = end;
		}
	}

	static void spaceSeparatedWords(Uint16List text_a, int text_o, int text_n, bool bold, bool italic, List<LabelRun> output) {
		Uint16List t10325_a = text_a;
		int t10326_o = text_o;
		int t10327_n = text_n;
		int t10328_c = 32;
		int t10329_s = 0;
		int t10330_e = CharSpan.splitEnd(t10325_a, t10326_o, t10327_n, t10329_s, t10328_c);
		for (; t10329_s <= t10327_n; t10329_s = t10330_e + 1, t10330_e = CharSpan.splitEnd(t10325_a, t10326_o, t10327_n, t10329_s, t10328_c)) {
			{
				if (t10330_e > t10329_s) {
					output.add(LabelRun.ofStringBoolBool(FlowchartLabels.decodeSvgWord(text_a, text_o + t10329_s, t10330_e - t10329_s), bold, italic));
				}
			}
		}
	}

	static String sanitizedString(String text) {
		return FlowchartLabels.sanitizedStringList(text, null);
	}

	static String sanitizedStringList(String text, List<Range>? removed) {
		if (!text.contains(String.fromCharCode(60))) {
			return text;
		}
		int t10331_b = text.length;
		StringBuffer output = StringBuffer();
		FlowchartLabels.sanitize(chars(text), 0, text.length, output, removed);
		return output.toString();
	}

	static String subgraphTitle(String title) {
		return title.contains(String.fromCharCode(60)) ? StringTrim.trimString(FlowchartLabels.sanitizedString(title)) : title;
	}

	static void sanitize(Uint16List html_a, int html_o, int html_n, StringBuffer output, List<Range>? removed) {
		void escaped(String text, StringBuffer output) {
			String t10332_l = text;
			int t10333_n = t10332_l.length;
			for (int t10334_i = 0; t10334_i < t10333_n; t10334_i++) {
				int c = t10332_l.codeUnitAt(t10334_i);
				{
					if (c == 38) {
						(output..write("&amp;" ?? ""));
					} else if (c == 60) {
						(output..write("&lt;" ?? ""));
					} else if (c == 62) {
						(output..write("&gt;" ?? ""));
					} else {
						(output..writeCharCode(c));
					}
				}
			}
		}
		if (!CharSpan.containsCharSpanChar(html_a, html_o, html_n, 60)) {
			(output..write((String.fromCharCodes(html_a, html_o, html_o + html_n)) ?? ""));
			return;
		}
		List<FlowchartLabelsOpenElement> open = <FlowchartLabelsOpenElement>[];
		Int32List removing = Int32List(1);
		removing[0] = 0;
		int removingFrom = 0;
		StringBuffer text = StringBuffer();
		int i = 0;
		while (i < html_n) {
			int c = html_a[html_o + i];
			if (c == 38) {
				(text..clear());
				i += FlowchartLabels.entity(html_a, html_o + i, html_n - i, text);
				if (removing[0] == 0) {
					escaped(text.toString(), output);
				}
				continue;
			}
			FlowchartLabelsTagToken tag = (c == 60) ? FlowchartLabels.tag(html_a, html_o, html_n, i) : (FlowchartLabelsTagToken());
			if (tag.end == 0) {
				if (removing[0] == 0) {
					escaped(String.fromCharCode(c), output);
				}
				i++;
				continue;
			}
			if (tag.end < 0) {
				if (removing[0] == 0) {
					if (removed != null) {
						removed!.add(Range.ofIndexIndex(Index.ofIntBool(i, false), Index.ofIntBool(html_n, false)));
					}
				}
				break;
			}
			if (tag.kind == 2) {
				int t10338_p = tag.name(html_a, html_o, html_n);
				Uint16List t10335_a = html_a;
				int t10336_o = t10338_p ~/ 67108864;
				int t10337_n = t10338_p % 67108864;
				int end = FlowchartLabels.skipElement(html_a, html_o, html_n, tag.end + 1, t10335_a, t10336_o, t10337_n);
				if (removing[0] == 0) {
					if (removed != null) {
						removed!.add(Range.ofIndexIndex(Index.ofIntBool(i, false), Index.ofIntBool(end, false)));
					}
				}
				i = end;
				continue;
			}
			int removingBefore = removing[0];
			int written = output.length;
			if (tag.kind == 1) {
				int t10342_p = tag.name(html_a, html_o, html_n);
				Uint16List t10339_a = html_a;
				int t10340_o = t10342_p ~/ 67108864;
				int t10341_n = t10342_p % 67108864;
				String name = InvariantCase.toLowerInvariantString(String.fromCharCodes(t10339_a, t10340_o, t10340_o + t10341_n));
				if (html_a[html_o + (i + 1)] == 47) {
					FlowchartLabels.endTag(name, open, removing, output);
				} else {
					FlowchartLabels.startTag(html_a, html_o, html_n, tag, name, open, removing, output);
				}
			}
			if ((removingBefore == 0) && (removing[0] > 0)) {
				removingFrom = i;
			} else if ((removingBefore > 0) && (removing[0] == 0)) {
				if (removed != null) {
					removed!.add(Range.ofIndexIndex(Index.ofIntBool(removingFrom, false), Index.ofIntBool(tag.end + 1, false)));
				}
			} else if ((removing[0] == 0) && (output.length == written)) {
				if (removed != null) {
					removed!.add(Range.ofIndexIndex(Index.ofIntBool(i, false), Index.ofIntBool(tag.end + 1, false)));
				}
			}
			i = tag.end + 1;
		}
		if (removing[0] > 0) {
			if (removed != null) {
				removed!.add(Range.ofIndexIndex(Index.ofIntBool(removingFrom, false), Index.ofIntBool(html_n, false)));
			}
		}
		for (int e = open.length - 1; e >= 0; e--) {
			FlowchartLabels.close(open[e], removing, output);
		}
	}

	static void startTag(Uint16List html_a, int html_o, int html_n, FlowchartLabelsTagToken tag, String name, List<FlowchartLabelsOpenElement> open, Int32List removing, StringBuffer output) {
		int parent = (open.length > 0) ? open[open.length - 1].namespace_ : 0;
		if (parent == 0) {
			if (FlowchartLabels.IgnoredInBody.contains(name)) {
				return;
			}
			if (name == "image") {
				name = "img";
			}
		}
		int ns = (parent != 0) ? parent : ((name == "svg") ? 1 : ((name == "math") ? 2 : 0));
		bool validNamespace = (ns == 1) ? ((parent == 0) ? (name == "svg") : FlowchartLabels.AllSvgTags.contains(name)) : ((ns == 2) ? ((parent == 0) ? (name == "math") : FlowchartLabels.AllMathMlTags.contains(name)) : ((!FlowchartLabels.AllMathMlTags.contains(name)) && (FlowchartLabels.CommonSvgAndHtmlTags.contains(name) || (!FlowchartLabels.AllSvgTags.contains(name)))));
		int action = (!FlowchartLabels.AllowedTags.contains(name)) ? (FlowchartLabels.ForbidContents.contains(name) ? 2 : 1) : (validNamespace ? 0 : 2);
		if ((action == 0) && (removing[0] == 0)) {
			((output..writeCharCode(60))..write(name ?? ""));
			FlowchartLabels.attributes(html_a, html_o + tag.nameEnd, tag.end - tag.nameEnd, output);
			(output..writeCharCode(62));
		}
		bool empty = (ns == 0) ? FlowchartLabels.VoidTags.contains(name) : (html_a[html_o + (tag.end - 1)] == 47);
		if (!empty) {
			open.add(FlowchartLabelsOpenElement.ofStringFlowchartLabelsElementNamespaceFlowchartLabelsElementAction(name, ns, action));
			if (action == 2) {
				removing[0]++;
			}
		}
	}

	static void endTag(String name, List<FlowchartLabelsOpenElement> open, Int32List removing, StringBuffer output) {
		int at = ListMembers.findLastIndex<FlowchartLabelsOpenElement>(open, (FlowchartLabelsOpenElement e) => e.name == name);
		if (at < 0) {
			if ((removing[0] == 0) && ((open.length == 0) || (open[open.length - 1].namespace_ == 0))) {
				if (name == "br") {
					(output..write("<br>" ?? ""));
				} else if (name == "p") {
					(output..write("<p></p>" ?? ""));
				}
			}
			return;
		}
		for (int e = open.length - 1; e >= at; e--) {
			FlowchartLabels.close(open[e], removing, output);
			open.removeAt(e);
		}
	}

	static void close(FlowchartLabelsOpenElement element, Int32List removing, StringBuffer output) {
		if (element.action == 2) {
			removing[0]--;
		} else if ((element.action == 0) && (removing[0] == 0)) {
			(((((output..write("</" ?? "")))..write(element.name ?? "")))..writeCharCode(62));
		}
	}

	static void attributes(Uint16List tag_a, int tag_o, int tag_n, StringBuffer output) {
		List<String>? seen = null;
		StringBuffer value = StringBuffer();
		int i = 0;
		while (i < tag_n) {
			if (CharIsWhiteSpace.isWhiteSpace(tag_a[tag_o + i]) || (tag_a[tag_o + i] == 47)) {
				i++;
				continue;
			}
			int nameStart = i;
			i++;
			int t10343_p;
			while (((i < tag_n) && (!CharIsWhiteSpace.isWhiteSpace(tag_a[tag_o + i]))) && (!(((t10343_p = tag_a[tag_o + i]) == 47) || (t10343_p == 61)))) {
				i++;
			}
			String name = InvariantCase.toLowerInvariantString(String.fromCharCodes(tag_a, tag_o + nameStart, (tag_o + nameStart) + (i - nameStart)));
			while ((i < tag_n) && CharIsWhiteSpace.isWhiteSpace(tag_a[tag_o + i])) {
				i++;
			}
			(value..clear());
			if ((i < tag_n) && (tag_a[tag_o + i] == 61)) {
				i++;
				while ((i < tag_n) && CharIsWhiteSpace.isWhiteSpace(tag_a[tag_o + i])) {
					i++;
				}
				int t10344_p = 0;
				int quote = ((i < tag_n) && (((t10344_p = tag_a[tag_o + i]) == 34) || (t10344_p == 39))) ? tag_a[tag_o + i] : 0;
				int start = (quote != 0) ? (i + 1) : i;
				int end = start;
				while ((end < tag_n) && ((quote != 0) ? (tag_a[tag_o + end] != quote) : (!CharIsWhiteSpace.isWhiteSpace(tag_a[tag_o + end])))) {
					end++;
				}
				Uint16List raw_a = tag_a;
				int raw_o = tag_o + start;
				int raw_n = end - start;
				int at = 0;
				while (at < raw_n) {
					if (raw_a[raw_o + at] == 38) {
						at += FlowchartLabels.entity(raw_a, raw_o + at, raw_n - at, value);
					} else {
						(value..writeCharCode(raw_a[raw_o + at]));
						at++;
					}
				}
				i = ((quote != 0) && (end < tag_n)) ? (end + 1) : end;
			}
			seen = seen ?? (<String>[]);
			if (seen!.contains(name)) {
				continue;
			}
			seen!.add(name);
			((((output..writeCharCode(32))..write(name ?? "")))..write("=\"" ?? ""));
			String t10345_l = value.toString();
			int t10346_n = t10345_l.length;
			for (int t10347_i = 0; t10347_i < t10346_n; t10347_i++) {
				int c = t10345_l.codeUnitAt(t10347_i);
				{
					if (c == 38) {
						(output..write("&amp;" ?? ""));
					} else if (c == 34) {
						(output..write("&quot;" ?? ""));
					} else if (c == 60) {
						(output..write("&lt;" ?? ""));
					} else if (c == 62) {
						(output..write("&gt;" ?? ""));
					} else if (c == 160) {
						(output..write("&nbsp;" ?? ""));
					} else {
						(output..writeCharCode(c));
					}
				}
			}
			(output..writeCharCode(34));
		}
	}

	static List<String?> get svgTags {
		return <String?>["svg", "a", "altglyph", "altglyphdef", "altglyphitem", "animatecolor", "animatemotion", "animatetransform", "circle", "clippath", "defs", "desc", "ellipse", "filter", "font", "g", "glyph", "glyphref", "hkern", "image", "line", "lineargradient", "marker", "mask", "metadata", "mpath", "path", "pattern", "polygon", "polyline", "radialgradient", "rect", "stop", "style", "switch", "symbol", "text", "textpath", "title", "tref", "tspan", "view", "vkern"];
	}

	static List<String?> get svgFilterTags {
		return <String?>["feblend", "fecolormatrix", "fecomponenttransfer", "fecomposite", "feconvolvematrix", "fediffuselighting", "fedisplacementmap", "fedistantlight", "fedropshadow", "feflood", "fefunca", "fefuncb", "fefuncg", "fefuncr", "fegaussianblur", "feimage", "femerge", "femergenode", "femorphology", "feoffset", "fepointlight", "fespecularlighting", "fespotlight", "fetile", "feturbulence"];
	}

	static List<String?> get svgDisallowedTags {
		return <String?>["animate", "color-profile", "cursor", "discard", "font-face", "font-face-format", "font-face-name", "font-face-src", "font-face-uri", "foreignobject", "hatch", "hatchpath", "mesh", "meshgradient", "meshpatch", "meshrow", "missing-glyph", "script", "set", "solidcolor", "unknown", "use"];
	}

	static List<String?> get mathMlTags {
		return <String?>["math", "menclose", "merror", "mfenced", "mfrac", "mglyph", "mi", "mlabeledtr", "mmultiscripts", "mn", "mo", "mover", "mpadded", "mphantom", "mroot", "mrow", "ms", "mspace", "msqrt", "mstyle", "msub", "msup", "msubsup", "mtable", "mtd", "mtext", "mtr", "munder", "munderover", "mprescripts"];
	}

	static List<String?> get mathMlDisallowedTags {
		return <String?>["maction", "maligngroup", "malignmark", "mlongdiv", "mscarries", "mscarry", "msgroup", "mstack", "msline", "msrow", "semantics", "annotation", "annotation-xml", "mprescripts", "none"];
	}

	static void withHtmlEntities(Uint16List text_a, int text_o, int text_n, StringBuffer output) {
		int hash;
		while ((hash = SpanIndexOf.indexOfCharSpanChar(text_a, text_o, text_n, 35)) >= 0) {
			(output..write((String.fromCharCodes(text_a, text_o, text_o + hash)) ?? ""));
			Uint16List rest_a = text_a;
			int rest_o = text_o + (hash + 1);
			int rest_n = text_n - (hash + 1);
			int length = 0;
			while ((length < rest_n) && FlowchartLabels.isWordChar(rest_a[rest_o + length])) {
				length++;
			}
			if (((length > 0) && (length < rest_n)) && (rest_a[rest_o + length] == 59)) {
				(output..writeCharCode(38));
				if (CharIsAscii.isAsciiDigit(rest_a[rest_o]) && (!CharSpan.containsAnyExceptInRange(rest_a, rest_o, length, 48, 57))) {
					(output..writeCharCode(35));
				}
				(output..write((String.fromCharCodes(rest_a, rest_o, rest_o + (length + 1))) ?? ""));
				int t10348_o = rest_o + (length + 1);
				int t10349_n = rest_n - (length + 1);
				text_a = rest_a;
				text_o = t10348_o;
				text_n = t10349_n;
			} else {
				(output..writeCharCode(35));
				int t10350_o = rest_o;
				int t10351_n = rest_n;
				text_a = rest_a;
				text_o = t10350_o;
				text_n = t10351_n;
			}
		}
		(output..write((String.fromCharCodes(text_a, text_o, text_o + text_n)) ?? ""));
	}

	static void lineBreaks(Uint16List text_a, int text_o, int text_n, StringBuffer output) {
		for (int i = 0; i < text_n; i++) {
			if (text_a[text_o + i] == 10) {
				(output..write("<br>" ?? ""));
			} else if (((text_a[text_o + i] == 92) && ((i + 1) < text_n)) && (text_a[text_o + (i + 1)] == 110)) {
				(output..write("<br>" ?? ""));
				i++;
			} else {
				(output..writeCharCode(text_a[text_o + i]));
			}
		}
	}

	static void markdownText(Uint16List text_a, int text_o, int text_n, StringBuffer output) {
		List<(String?, int)> pieces = <(String?, int)>[];
		List<FlowchartLabelsDelimiterRun> runs = <FlowchartLabelsDelimiterRun>[];
		StringBuffer literal = StringBuffer();
		void flush() {
			if (literal.length > 0) {
				pieces.add((literal.toString(), -1));
				(literal..clear());
			}
		}
		for (int i = 0; i < text_n; i++) {
			int c = text_a[text_o + i];
			if ((((c == 92) && ((i + 1) < text_n)) && CharIsAscii.isAscii(text_a[text_o + (i + 1)])) && FlowchartLabels.isMarkdownPunctuation(text_a[text_o + (i + 1)])) {
				i++;
				int t10352_s;
				if ((t10352_s = text_a[text_o + i]) == 38) {
					(literal..write("&amp;" ?? ""));
				} else if (t10352_s == 60) {
					(literal..write("&lt;" ?? ""));
				} else if (t10352_s == 62) {
					(literal..write("&gt;" ?? ""));
				} else {
					(literal..writeCharCode(text_a[text_o + i]));
				}
			} else if (c == 10) {
				(literal..write("<br>" ?? ""));
				while (((i + 1) < text_n) && (text_a[text_o + (i + 1)] == 32)) {
					i++;
				}
			} else if ((c == 42) || (c == 95)) {
				int length = 1;
				while (((i + length) < text_n) && (text_a[text_o + (i + length)] == c)) {
					length++;
				}
				flush();
				runs.add(FlowchartLabelsDelimiterRun.of(c, length, (i > 0) ? text_a[text_o + (i - 1)] : 32, ((i + length) < text_n) ? text_a[text_o + (i + length)] : 32));
				pieces.add((null, runs.length - 1));
				i += length - 1;
			} else {
				(literal..writeCharCode(c));
			}
		}
		flush();
		FlowchartLabels.matchEmphasis(runs, null);
		List<(String?, int)> t10353_l = pieces;
		int t10354_n = t10353_l.length;
		for (int t10355_i = 0; t10355_i < t10354_n; t10355_i++) {
			(String?, int) t10356_e = t10353_l[t10355_i];
			String? piece = t10356_e.$1;
			int run = t10356_e.$2;
			{
				if (piece != null) {
					(output..write(piece! ?? ""));
				} else {
					StringBuilderAppend.append(output, runs[run].char_, runs[run].count);
				}
			}
		}
	}

	static void matchEmphasis(List<FlowchartLabelsDelimiterRun> runs, List<(int, int, bool)>? matches) {
		int bottomStar = 0;
		int bottomUnderscore = 0;
		for (int c = 0; c < runs.length; c++) {
			FlowchartLabelsDelimiterRun closer = runs[c];
			while ((closer.canClose && (closer.count > 0)) && (!closer.removed)) {
				int bottom = (closer.char_ == 42) ? bottomStar : bottomUnderscore;
				int found = -1;
				for (int o = c - 1; o >= bottom; o--) {
					FlowchartLabelsDelimiterRun opener = runs[o];
					if (((opener.removed || (opener.count == 0)) || (!opener.canOpen)) || (opener.char_ != closer.char_)) {
						continue;
					}
					if ((closer.canOpen && (((opener.length + closer.length).remainder(3)) == 0)) && ((opener.length.remainder(3)) != 0)) {
						continue;
					}
					found = o;
					break;
				}
				if (found < 0) {
					if (closer.char_ == 42) {
						bottomStar = c;
					} else {
						bottomUnderscore = c;
					}
					break;
				}
				int use = ((closer.count >= 2) && (runs[found].count >= 2)) ? 2 : 1;
				if (matches != null) {
					matches!.add((found, c, use == 2));
				}
				runs[found].count -= use;
				closer.count -= use;
				for (int between = found + 1; between < c; between++) {
					runs[between].removed = true;
				}
			}
		}
	}

	static bool isLeftFlanking(int before, int after) {
		return (!CharIsWhiteSpace.isWhiteSpace(after)) && (((!FlowchartLabels.isMarkdownPunctuation(after)) || CharIsWhiteSpace.isWhiteSpace(before)) || FlowchartLabels.isMarkdownPunctuation(before));
	}

	static bool isRightFlanking(int before, int after) {
		return (!CharIsWhiteSpace.isWhiteSpace(before)) && (((!FlowchartLabels.isMarkdownPunctuation(before)) || CharIsWhiteSpace.isWhiteSpace(after)) || FlowchartLabels.isMarkdownPunctuation(after));
	}

	static bool isMarkdownPunctuation(int c) {
		return CharCategory.isPunctuation(c) || CharCategory.isSymbol(c);
	}

	static void replaceIcons(Uint16List text_a, int text_o, int text_n, StringBuffer output, List<String>? icons) {
		int i = 0;
		while (i < text_n) {
			Int32List prefixLength = Int32List(1);
			int t10357_p = 0;
			if ((text_a[text_o + i] == 102) && ((t10357_p = FlowchartLabels.iconLength(text_a, text_o + i, text_n - i, prefixLength)) > 0)) {
				if (icons != null) {
					icons!.add("${String.fromCharCodes(text_a, text_o + i, (text_o + i) + prefixLength[0])}:${String.fromCharCodes(text_a, text_o + ((i + prefixLength[0]) + 1), (text_o + ((i + prefixLength[0]) + 1)) + ((t10357_p - prefixLength[0]) - 1))}");
				}
				i += t10357_p;
				continue;
			}
			(output..writeCharCode(text_a[text_o + i]));
			i++;
		}
	}

	static (int, int) images(String label) {
		Uint16List html_a = chars(label);
		int html_o = 0;
		int html_n = html_a.length;
		int withSource = 0;
		int withoutSource = 0;
		int t10358_p;
		for (int at = SpanIndexOf.indexOfCharSpanChar(html_a, html_o, html_n, 60); (at >= 0) && (at < html_n); at = ((t10358_p = SpanIndexOf.indexOfCharSpanChar(html_a, html_o + (at + 1), html_n - (at + 1), 60)) >= 0) ? ((at + 1) + t10358_p) : (-1)) {
			FlowchartLabelsTagToken tag = FlowchartLabels.tag(html_a, html_o, html_n, at);
			bool t10363_b = (tag.kind != 1) || (tag.end <= 0);
			if (!t10363_b) {
				int t10362_p = tag.name(html_a, html_o, html_n);
				Uint16List t10359_a = html_a;
				int t10360_o = t10362_p ~/ 67108864;
				int t10361_n = t10362_p % 67108864;
				t10363_b = !CharSpan.sequenceEqualIgnoreCase(t10359_a, t10360_o, t10361_n, chars("img"), 0, 3);
			}
			if (t10363_b || (html_a[html_o + (at + 1)] == 47)) {
				continue;
			}
			Uint16List attributes_a = html_a;
			int attributes_o = html_o + tag.nameEnd;
			int attributes_n = tag.end - tag.nameEnd;
			int src = CharSpan.indexOfIgnoreCase(attributes_a, attributes_o, attributes_n, chars("src"), 0, 3);
			if ((src > 0) && CharIsWhiteSpace.isWhiteSpace(attributes_a[attributes_o + (src - 1)])) {
				withSource++;
			} else {
				withoutSource++;
			}
		}
		return (withSource, withoutSource);
	}

	static int iconLength(Uint16List text_a, int text_o, int text_n, Int32List prefixLength) {
		prefixLength[0] = 0;
		if ((text_n < 2) || (text_a[text_o + 1] != 97)) {
			return 0;
		}
		int at = 2;
		int t10364_p = 0;
		if ((at < text_n) && ((((((t10364_p = text_a[text_o + at]) == 98) || (t10364_p == 107)) || (t10364_p == 108)) || (t10364_p == 114)) || (t10364_p == 115))) {
			at++;
		}
		prefixLength[0] = at;
		if (!CharSpan.startsWithCharSpanCharSpan(text_a, text_o + at, text_n - at, chars(":fa-"), 0, 4)) {
			return 0;
		}
		int name = at + 4;
		int end = name;
		while ((end < text_n) && (FlowchartLabels.isWordChar(text_a[text_o + end]) || (text_a[text_o + end] == 45))) {
			end++;
		}
		return (end > name) ? end : 0;
	}

	static String htmlText(Uint16List html_a, int html_o, int html_n) {
		StringBuffer output = StringBuffer();
		int i = 0;
		while (i < html_n) {
			int c = html_a[html_o + i];
			if (c == 38) {
				i += FlowchartLabels.entity(html_a, html_o + i, html_n - i, output);
				continue;
			}
			FlowchartLabelsTagToken tag = (c == 60) ? FlowchartLabels.tag(html_a, html_o, html_n, i) : (FlowchartLabelsTagToken());
			if (tag.end == 0) {
				(output..writeCharCode(c));
				i++;
				continue;
			}
			if (tag.end < 0) {
				break;
			}
			bool t10369_b = tag.kind == 1;
			if (t10369_b) {
				int t10368_p = tag.name(html_a, html_o, html_n);
				Uint16List t10365_a = html_a;
				int t10366_o = t10368_p ~/ 67108864;
				int t10367_n = t10368_p % 67108864;
				t10369_b = CharSpan.sequenceEqualIgnoreCase(t10365_a, t10366_o, t10367_n, chars("br"), 0, 2);
			}
			if (t10369_b) {
				(output..writeCharCode(32));
			}
			int t10374_c;
			if (tag.kind == 2) {
				int t10373_p = tag.name(html_a, html_o, html_n);
				Uint16List t10370_a = html_a;
				int t10371_o = t10373_p ~/ 67108864;
				int t10372_n = t10373_p % 67108864;
				t10374_c = FlowchartLabels.skipElement(html_a, html_o, html_n, tag.end + 1, t10370_a, t10371_o, t10372_n);
			} else {
				t10374_c = tag.end + 1;
			}
			i = t10374_c;
		}
		return output.toString();
	}

	static FlowchartLabelsTagToken tag(Uint16List html_a, int html_o, int html_n, int at) {
		if ((at + 1) >= html_n) {
			return FlowchartLabelsTagToken();
		}
		int next = html_a[html_o + (at + 1)];
		if (CharSpan.startsWithCharSpanCharSpan(html_a, html_o + (at + 1), html_n - (at + 1), chars("!--"), 0, 3)) {
			int end = CharSpan.indexOf(html_a, html_o + (at + 4), html_n - (at + 4), chars("-->"), 0, 3);
			return FlowchartLabelsTagToken.ofFlowchartLabelsTagKindIntIntInt(0, (end < 0) ? (-1) : (((at + 4) + end) + 2), 0, 0);
		}
		if (((next == 33) || (next == 63)) || (((next == 47) && ((at + 2) < html_n)) && (!CharIsAscii.isAsciiLetter(html_a[html_o + (at + 2)])))) {
			int end = SpanIndexOf.indexOfCharSpanChar(html_a, html_o + at, html_n - at, 62);
			return FlowchartLabelsTagToken.ofFlowchartLabelsTagKindIntIntInt(0, (end < 0) ? (-1) : (at + end), 0, 0);
		}
		if (((!CharIsAscii.isAsciiLetter(next)) && (next != 47)) || ((next == 47) && ((at + 2) == html_n))) {
			return FlowchartLabelsTagToken();
		}
		bool closing = next == 47;
		int nameStart = at + (closing ? 2 : 1);
		int nameEnd = nameStart;
		int t10375_p;
		while (((nameEnd < html_n) && (!CharIsWhiteSpace.isWhiteSpace(html_a[html_o + nameEnd]))) && (!(((t10375_p = html_a[html_o + nameEnd]) == 47) || (t10375_p == 62)))) {
			nameEnd++;
		}
		int kind = ((!closing) && FlowchartLabels.isDroppedWithContent(html_a, html_o + nameStart, nameEnd - nameStart)) ? 2 : 1;
		return FlowchartLabelsTagToken.ofFlowchartLabelsTagKindIntIntInt(kind, FlowchartLabels.tagEnd(html_a, html_o, html_n, nameEnd), nameStart, nameEnd);
	}

	static int tagEnd(Uint16List html_a, int html_o, int html_n, int at) {
		int quote = 0;
		for (; at < html_n; at++) {
			int c = html_a[html_o + at];
			if (quote != 0) {
				if (c == quote) {
					quote = 0;
				}
			} else if ((((c == 34) || (c == 39)) && (at > 0)) && (html_a[html_o + (at - 1)] == 61)) {
				quote = c;
			} else if (c == 62) {
				return at;
			}
		}
		return -1;
	}

	static bool isDroppedWithContent(Uint16List name_a, int name_o, int name_n) {
		return ((((((CharSpan.sequenceEqualIgnoreCase(name_a, name_o, name_n, chars("script"), 0, 6) || CharSpan.sequenceEqualIgnoreCase(name_a, name_o, name_n, chars("style"), 0, 5)) || CharSpan.sequenceEqualIgnoreCase(name_a, name_o, name_n, chars("template"), 0, 8)) || CharSpan.sequenceEqualIgnoreCase(name_a, name_o, name_n, chars("title"), 0, 5)) || CharSpan.sequenceEqualIgnoreCase(name_a, name_o, name_n, chars("iframe"), 0, 6)) || CharSpan.sequenceEqualIgnoreCase(name_a, name_o, name_n, chars("noscript"), 0, 8)) || CharSpan.sequenceEqualIgnoreCase(name_a, name_o, name_n, chars("textarea"), 0, 8)) || CharSpan.sequenceEqualIgnoreCase(name_a, name_o, name_n, chars("xmp"), 0, 3);
	}

	static int skipElement(Uint16List html_a, int html_o, int html_n, int at, Uint16List name_a, int name_o, int name_n) {
		for (int i = at; ((i + name_n) + 2) <= html_n; i++) {
			if (((html_a[html_o + i] == 60) && (html_a[html_o + (i + 1)] == 47)) && CharSpan.sequenceEqualIgnoreCase(html_a, html_o + (i + 2), name_n, name_a, name_o, name_n)) {
				int end = SpanIndexOf.indexOfCharSpanChar(html_a, html_o + i, html_n - i, 62);
				return (end < 0) ? html_n : ((i + end) + 1);
			}
		}
		return html_n;
	}

	static int entity(Uint16List text_a, int text_o, int text_n, StringBuffer output) {
		int semicolon = SpanIndexOf.indexOfCharSpanChar(text_a, text_o, text_n, 59);
		if (semicolon > 1) {
			Uint16List name_a = text_a;
			int name_o = text_o + 1;
			int name_n = semicolon - 1;
			int decoded_n = 2;
			int decoded_o = stack.allocU16(decoded_n);
			Uint16List decoded_a = stack.u16;
			final decoded_ma = decoded_a;
			final decoded_mo = decoded_o;
			try {
				if ((name_a[name_o] == 35) && (name_n > 1)) {
					Uint16List digits_a = name_a;
					int digits_o = name_o + 1;
					int digits_n = name_n - 1;
					int t10376_p;
					bool hex = ((t10376_p = digits_a[digits_o]) == 120) || (t10376_p == 88);
					if (hex) {
						int t10377_o = digits_o + 1;
						int t10378_n = digits_n - 1;
						digits_a = digits_a;
						digits_o = t10377_o;
						digits_n = t10378_n;
					}
					Int32List value = Int32List(1);
					if ((!(digits_n == 0)) && IntParse.tryParseCharSpanIntOutInt(digits_a, digits_o, digits_n, hex ? 512 : 0, value)) {
						Rune rune = ((value[0] != 0) && Rune.isValid(value[0])) ? (Rune.ofInt(value[0])) : Rune.replacementChar;
						int t10379_s = rune.encodeToUtf16(decoded_a, decoded_o, decoded_n);
						(output..write((String.fromCharCodes(decoded_a, decoded_o, decoded_o + t10379_s)) ?? ""));
						return semicolon + 1;
					}
				} else if (!SearchValues.containsAnyExcept(name_a, name_o, name_n, FlowchartLabels.WordCharsAndDigits)) {
					Uint16List t10380_a = chars("#${String.fromCharCodes(name_a, name_o, name_o + name_n)};");
					String written = EntityCodes.decodeCharSpan(t10380_a, 0, t10380_a.length);
					if ((written.length > 0) && (written.codeUnitAt(0) != 35)) {
						(output..write(written ?? ""));
						return semicolon + 1;
					}
				}
			} finally {
				stack.freeU16(decoded_ma, decoded_mo);
			}
		}
		Uint16List legacyValue = Uint16List(1);
		int legacy = LegacyCharacterReferences.match(text_a, text_o + 1, text_n - 1, legacyValue);
		if (legacy > 0) {
			(output..writeCharCode(legacyValue[0]));
			return legacy + 1;
		}
		(output..writeCharCode(38));
		return 1;
	}

	static bool isWordChar(int c) {
		return CharIsAscii.isAsciiLetterOrDigit(c) || (c == 95);
	}
}
