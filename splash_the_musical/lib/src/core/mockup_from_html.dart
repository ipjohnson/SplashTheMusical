// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupFromHtml {
	final List<MockupRule> _rules = <MockupRule>[];
	final List<MockupRule> _rootRules = <MockupRule>[];
	static final List<String?> InlineLevel = MockupFromHtml.buildInlineLevel();
	static final List<String?> InlineTags = MockupFromHtml.buildInlineTags();
	static final List<String?> ButtonTypes = MockupFromHtml.buildButtonTypes();
	final List<MermaidDiagnostic> _diagnostics = <MermaidDiagnostic>[];
	late final ResourceLimits _limits;
	final List<MockupElement> _body = <MockupElement>[];
	final Map<HtmlElement, List<MockupDeclaration>> _hints = <HtmlElement, List<MockupDeclaration>>{};
	int _kept = 0;

	MockupFromHtml(ResourceLimits limits) {
		this._limits = limits;
	}

	void prepareAttributes(HtmlElement html, String name, HtmlElement element) {
		String tag = element.name;
		bool picture = (tag == "img") && (name != "img");
		bool button = (name == "input") && (tag == "button");
		List<MockupDeclaration>? hints = null;
		List<HtmlAttribute> t19670_l = html.attributes;
		int t19671_n = t19670_l.length;
		for (int t19672_i = 0; t19672_i < t19671_n; t19672_i++) {
			HtmlAttribute attribute = t19670_l[t19672_i];
			{
				String key = MockupFromHtml.lower(attribute.name);
				if (((key == "type") || (key == "value")) && button) {
				} else if ((key == "type") && (tag == "input")) {
					HtmlAttribute t19673_new = attribute.copy();
					t19673_new.value = InvariantCase.toLowerInvariantString(StringTrim.trimString(attribute.value));
					element.attributes.add(t19673_new);
				} else if (key == "hidden") {
					hints = hints ?? (<MockupDeclaration>[]);
					hints!.insert(0, MockupDeclaration("display", "none", attribute.line, attribute.column, attribute.name.length));
				} else if (((key == "width") || (key == "height")) && (tag == "img")) {
					hints = hints ?? (<MockupDeclaration>[]);
					this.readSize(attribute, key, hints!);
				} else if ((key == "aria-label") && picture) {
					HtmlAttribute t19674_new = attribute.copy();
					t19674_new.name = "alt";
					t19674_new.value = MockupFromHtml.escape(attribute.value);
					element.attributes.add(t19674_new);
				} else if ((!(((((key == "id") || (key == "class")) || (key == "style")) || (key == "alt")) || (key == "src"))) && picture) {
				} else if (key == "class") {
					HtmlAttribute t19675_new = attribute.copy();
					t19675_new.value = MockupFromHtml.collapse(attribute.value);
					element.attributes.add(t19675_new);
				} else if (((key == "checked") || (key == "selected")) || (key == "open")) {
					HtmlAttribute t19676_new = attribute.copy();
					t19676_new.value = "";
					t19676_new.hasValue = false;
					element.attributes.add(t19676_new);
				} else if (((((key == "value") || (key == "placeholder")) || (key == "alt")) || (key == "href")) || (key == "name")) {
					HtmlAttribute t19677_new = attribute.copy();
					t19677_new.value = MockupFromHtml.escape(attribute.value);
					element.attributes.add(t19677_new);
				} else if ((((key == "in") || (key == "each")) || (key == "if")) || (key == "slot")) {
					this.warnStringStringHtmlAttribute("UnknownAttribute", "The attribute '${attribute.name}' of '<${html.name}>' is dropped, because '${key}' is a mockup's attribute of states, data or components, and a mockup converted from HTML has none.", attribute);
				} else {
					element.attributes.add(attribute);
				}
			}
		}
		if (hints != null) {
			this._hints[element] = hints!;
		}
	}

	void readSize(HtmlAttribute attribute, String key, List<MockupDeclaration> hints) {
		String value = StringTrim.trimString(attribute.value);
		String number = StringIgnoreCase.endsWithIgnoreCase(value, "px") ? value.substring(0, value.length - 2) : value;
		if (MockupElement.tryNumber(number, Float64List(1))) {
			hints.add(MockupDeclaration(key, "${number}px", attribute.line, attribute.column, attribute.name.length));
		} else {
			this.warnValue(attribute, "The ${key} '${attribute.value}' is dropped, because it is not a number of pixels. Set the size in a rule or a style attribute.");
		}
	}

	void readBodyAttributes(HtmlElement body) {
		List<HtmlAttribute> t19678_l = body.attributes;
		int t19679_n = t19678_l.length;
		for (int t19680_i = 0; t19680_i < t19679_n; t19680_i++) {
			HtmlAttribute attribute = t19678_l[t19680_i];
			{
				if (MockupFromHtml.lower(attribute.name) == "style") {
					MockupRule rule = MockupRule();
					rule.line = attribute.line;
					rule.column = attribute.column;
					List<MockupSelector?> root = List<MockupSelector?>.filled(1, null);
					MockupSelector.tryParse(chars(":root"), 0, 5, root, List<String?>.filled(1, null), null);
					root[0]!.text = ":root";
					rule.selectors.add(root[0]!);
					this.readDeclarations(attribute.value, MockupTextPlace.ofIntIntInt(attribute.valueLine, attribute.valueColumn, 0), rule.declarations);
					this._rootRules.add(rule);
				} else {
					this.warnStringStringHtmlAttribute("UnknownAttribute", "The attribute '${attribute.name}' of '<body>' is dropped, because the canvas takes none. Style the canvas with a rule for 'body' or ':root'.", attribute);
				}
			}
		}
	}

	void warnValue(HtmlAttribute attribute, String message) {
		this.warnStringStringIntIntInt("InvalidValue", message, attribute.valueLine, attribute.valueColumn, attribute.valueLength);
	}

	void readStyleSheet(HtmlText css) {
		String text = css.text;
		MockupTextPlace place = MockupTextPlace.ofIntIntInt(css.line, css.column, 0);
		int at = 0;
		while (true) {
			at = MockupFromHtml.skipSpace(text, at);
			if (at >= text.length) {
				return;
			}
			if (CharSpan.startsWithCharSpanCharSpan(chars(text), at, text.length - at, chars("<!--"), 0, 4) || CharSpan.startsWithCharSpanCharSpan(chars(text), at, text.length - at, chars("-->"), 0, 3)) {
				at += (text.codeUnitAt(at) == 60) ? 4 : 3;
				continue;
			}
			Int32List open = Int32List(1);
			int end = MockupFromHtml.statementEnd(text, at, open);
			(int, int) t19681_t = place.at(chars(text), 0, text.length, at);
			int line = t19681_t.$1;
			int column = t19681_t.$2;
			if (text.codeUnitAt(at) == 64) {
				int word = at + 1;
				while ((word < text.length) && MockupFromHtml.cssNameChar(text.codeUnitAt(word))) {
					word++;
				}
				String name = text.substring(at, word);
				this.warnStringStringIntIntInt("UnknownSelector", "The at-rule '${name}' is dropped with what it holds. A mockup draws one canvas of one size, so it takes no media query, and STM fetches no import or font.", line, column, name.length);
			} else if (open[0] < 0) {
				String junk = StringTrim.trimString(text.substring(at, end));
				this.warnStringStringIntIntInt("UnknownSelector", "'${junk}' is dropped, because it is not a rule. A rule is a selector and its declarations in braces, such as '.card { padding: 8px }'.", line, column, junk.length);
			} else {
				this.readRule(text, place, at, open[0], end);
			}
			at = end;
		}
	}

	void readRule(String text, MockupTextPlace place, int start, int open, int end) {
		(int, int) t19682_t = place.at(chars(text), 0, text.length, start);
		int line = t19682_t.$1;
		int column = t19682_t.$2;
		MockupRule rule = MockupRule();
		rule.line = line;
		rule.column = column;
		int depth = 0;
		int from = start;
		for (int i = start; i <= open; i++) {
			int t19683_p = 0;
			if ((i < open) && (((t19683_p = text.codeUnitAt(i)) == 40) || (t19683_p == 91))) {
				depth++;
			} else {
				int t19684_p = 0;
				if ((i < open) && (((t19684_p = text.codeUnitAt(i)) == 41) || (t19684_p == 93))) {
					depth--;
				} else if ((i == open) || ((text.codeUnitAt(i) == 44) && (depth == 0))) {
					this.readSelector(text, place, from, i, rule);
					from = i + 1;
				}
			}
		}
		if (rule.selectors.length == 0) {
			return;
		}
		int close = ((end > (open + 1)) && (text.codeUnitAt(end - 1) == 125)) ? (end - 1) : end;
		(int, int) t19685_t = place.at(chars(text), 0, text.length, open + 1);
		int blockLine = t19685_t.$1;
		int blockColumn = t19685_t.$2;
		this.readDeclarations(text.substring(open + 1, close), MockupTextPlace.ofIntIntInt(blockLine, blockColumn, 0), rule.declarations);
		List<MockupRule> t19686_l = this.splitByTable(rule);
		int t19687_n = t19686_l.length;
		for (int t19688_i = 0; t19688_i < t19687_n; t19688_i++) {
			MockupRule part_ = t19686_l[t19688_i];
			{
				if (part_.declarations.length > 0) {
					this._rules.add(part_);
				}
			}
		}
	}

	void readSelector(String text, MockupTextPlace place, int from, int to, MockupRule rule) {
		String written = text.substring(from, to);
		String trimmed = StringTrim.trimString(written);
		(int, int) t19689_t = place.at(chars(text), 0, text.length, (from + written.length) - StringTrim.trimStartString(written).length);
		int line = t19689_t.$1;
		int column = t19689_t.$2;
		if (trimmed.length == 0) {
			this.warnStringStringIntIntInt("UnknownSelector", "An empty selector of a list is dropped.", line, column, 0);
			return;
		}
		String rooted = MockupFromHtml.rootOf(trimmed);
		List<MockupSelector?> selector = List<MockupSelector?>.filled(1, null);
		List<String?> error = List<String?>.filled(1, null);
		if (!MockupSelector.tryParse(chars(rooted), 0, rooted.length, selector, error, null)) {
			this.warnStringStringIntIntInt("UnknownSelector", "The selector '${trimmed}' is dropped. ${error[0]!}", line, column, trimmed.length);
			return;
		}
		String? state = null;
		if ((state = MockupFromHtml.stateClass(selector[0]!.compounds)) != null) {
			this.warnStringStringIntIntInt("UnknownState", "The selector '${trimmed}' is dropped, because the class '${state!}' names a state, and a mockup converted from HTML has none.", line, column, trimmed.length);
			return;
		}
		List<MockupSelector> t19691_l = rule.selectors;
		int t19692_n = t19691_l.length;
		for (int t19693_i = 0; t19693_i < t19692_n; t19693_i++) {
			MockupSelector kept = t19691_l[t19693_i];
			{
				if (kept.text == rooted) {
					return;
				}
			}
		}
		selector[0]!.text = rooted;
		selector[0]!.line = line;
		selector[0]!.column = column;
		rule.selectors.add(selector[0]!);
	}

	static String rootOf(String selector) {
		bool html = MockupFromHtml.startsWithTag(selector, "html");
		if ((!html) && (!MockupFromHtml.startsWithTag(selector, "body"))) {
			return selector;
		}
		String rest = selector.substring(4, selector.length);
		if (html) {
			String after = StringTrim.trimStartString(rest);
			if (after.startsWith(String.fromCharCode(62))) {
				after = StringTrim.trimStartString(after.substring(1, after.length));
			}
			if (MockupFromHtml.startsWithTag(after, "body")) {
				rest = after.substring(4, after.length);
			}
		}
		return ":root${rest}";
	}

	static bool startsWithTag(String selector, String tag) {
		int t19694_p = 0;
		return StringIgnoreCase.startsWithIgnoreCase(selector, tag) && ((selector.length == tag.length) || (((((((((((t19694_p = selector.codeUnitAt(tag.length)) == 32) || (t19694_p == 9)) || (t19694_p == 10)) || (t19694_p == 13)) || (t19694_p == 12)) || (t19694_p == 62)) || (t19694_p == 46)) || (t19694_p == 35)) || (t19694_p == 58)) || (t19694_p == 91)));
	}

	static String? stateClass(List<MockupCompound> compounds) {
		List<MockupCompound> t19695_l = compounds;
		int t19696_n = t19695_l.length;
		for (int t19697_i = 0; t19697_i < t19696_n; t19697_i++) {
			MockupCompound compound = t19695_l[t19697_i];
			{
				List<String> t19698_l = compound.classes;
				int t19699_n = t19698_l.length;
				for (int t19700_i = 0; t19700_i < t19699_n; t19700_i++) {
					String name = t19698_l[t19700_i];
					{
						if (name.startsWith("state-")) {
							return name;
						}
					}
				}
				String? inner = null;
				if ((inner = MockupFromHtml.stateClass(compound.not)) != null) {
					return inner!;
				}
			}
		}
		return null;
	}

	List<MockupRule> splitByTable(MockupRule rule) {
		List<String> kinds = <String>[];
		List<MockupSelector> t19702_l = rule.selectors;
		int t19703_n = t19702_l.length;
		for (int t19704_i = 0; t19704_i < t19703_n; t19704_i++) {
			MockupSelector selector = t19702_l[t19704_i];
			{
				String kind = MockupFromHtml.tableKind(selector.compounds[selector.compounds.length - 1].tag);
				if (!kinds.contains(kind)) {
					kinds.add(kind);
				}
			}
		}
		if ((kinds != null) && ((kinds.length == 1) && (kinds[0] == "box"))) {
			return <MockupRule>[rule];
		}
		List<MockupRule> parts = <MockupRule>[];
		List<String> t19706_l = kinds;
		int t19707_n = t19706_l.length;
		for (int t19708_i = 0; t19708_i < t19707_n; t19708_i++) {
			String kind = t19706_l[t19708_i];
			{
				MockupRule part_ = MockupRule();
				part_.line = rule.line;
				part_.column = rule.column;
				List<MockupSelector> t19709_l = rule.selectors;
				int t19710_n = t19709_l.length;
				for (int t19711_i = 0; t19711_i < t19710_n; t19711_i++) {
					MockupSelector selector = t19709_l[t19711_i];
					{
						if (MockupFromHtml.tableKind(selector.compounds[selector.compounds.length - 1].tag) == kind) {
							part_.selectors.add(selector);
						}
					}
				}
				listAddRange(part_.declarations, rule.declarations);
				this.dropTableSpacingStringList(kind, part_.declarations);
				parts.add(part_);
			}
		}
		return parts;
	}

	static String tableKind(String? tag) {
		return ((((tag == "tr") || (tag == "thead")) || (tag == "tbody")) || (tag == "tfoot")) ? "row" : (((tag == "td") || (tag == "th")) ? "cell" : "box");
	}

	void dropTableSpacingStringList(String tag, List<MockupDeclaration> declarations) {
		String kind = (((tag == "row") || (tag == "cell")) || (tag == "box")) ? tag : MockupFromHtml.tableKind(tag);
		if (kind == "box") {
			return;
		}
		for (int i = declarations.length - 1; i >= 0; i--) {
			MockupDeclaration declaration = declarations[i];
			String property = declaration.property;
			bool spacing = property.startsWith("margin") || (((kind == "row") && (property.startsWith("padding") || property.startsWith("border"))) && (!property.endsWith("radius")));
			if (spacing && (!MockupFromHtml.isNothing(declaration.value))) {
				declarations.removeAt(i);
				this.warnStringStringIntIntInt("InvalidValue", (kind == "row") ? "'${property}: ${declaration.value}' is dropped, because a table's row draws no border and has no padding or margin. Put it on the row's cells, such as 'tr td { ${property}: ${declaration.value} }'." : "'${property}: ${declaration.value}' is dropped, because the cells of a table touch, so a cell has no margin. Space what it holds with its padding.", declaration.line, declaration.column, declaration.length);
			}
		}
	}

	static bool isNothing(String value) {
		Uint16List t19712_a = chars(value);
		int t19713_o = 0;
		int t19714_n = value.length;
		int t19715_c = 32;
		int t19716_s = 0;
		int t19717_e = CharSpan.splitEnd(t19712_a, t19713_o, t19714_n, t19716_s, t19715_c);
		for (; t19716_s <= t19714_n; t19716_s = t19717_e + 1, t19717_e = CharSpan.splitEnd(t19712_a, t19713_o, t19714_n, t19716_s, t19715_c)) {
			{
				Uint16List word_a = chars(value);
				int word_o = t19716_s;
				int word_n = t19717_e - t19716_s;
				if ((word_n > 0) && (!((CharSpan.isText(word_a, word_o, word_n, "0") || CharSpan.isText(word_a, word_o, word_n, "0px")) || CharSpan.isText(word_a, word_o, word_n, "none")))) {
					return false;
				}
			}
		}
		return true;
	}

	void dropped(MermaidDiagnostic problem, String text, MockupTextPlace place, List<MockupDeclaration> into) {
		int offset = MockupFromHtml.offsetOf(text, place, problem.line, problem.column);
		String t19719_c;
		if (((offset >= 0) && (problem.length > 0)) && ((offset + problem.length) <= text.length)) {
			int t19718_b = problem.length;
			t19719_c = StringTrim.trimString(text.substring(offset, offset + t19718_b));
		} else {
			t19719_c = "";
		}
		String written = t19719_c;
		if (StringIgnoreCase.endsWithIgnoreCase(written, "!important") && (offset > 0)) {
			int start = text.lastIndexOf(String.fromCharCode(59), offset - 1) + 1;
			String declaration = text.substring(start, offset);
			int t19720_p;
			String name = ((t19720_p = declaration.indexOf(String.fromCharCode(58))) > 0) ? StringTrim.trimString(declaration.substring(0, t19720_p)) : "";
			String value = StringTrim.trimString(written.substring(0, written.length - "!important".length));
			(int, int) t19721_t = place.at(chars(text), 0, text.length, (start + declaration.length) - StringTrim.trimStartString(declaration).length);
			int line = t19721_t.$1;
			int column = t19721_t.$2;
			MockupDeclaration kept = MockupDeclaration(name, value, line, column, (offset + problem.length) - start);
			if ((name.length > 0) && (MockupProperties.check(kept) == null)) {
				into.add(kept);
				this.warnStringStringIntIntInt("InvalidValue", "'!important' is dropped from '${name}: ${written}', and the declaration is kept. A rule wins by its selector's specificity or by coming later.", line, column, kept.length);
				return;
			}
			String? measured = null;
			if ((name == "font-family") && ((measured = MockupFromHtml.measuredFamily(value)) != null)) {
				into.add(MockupDeclaration("font-family", measured!, line, column, kept.length));
				this.warnStringStringIntIntInt("Approximated", "'${name}: ${written}' is kept as 'font-family: ${measured!}', without '!important' and as the first of its families STM measures, because a mockup's font-family is one family. A rule wins by its selector's specificity or by coming later.", line, column, kept.length);
				return;
			}
		}
		int colon = written.indexOf(String.fromCharCode(58));
		String? family = null;
		if (((colon > 0) && (StringTrim.trimString(written.substring(0, colon)) == "font-family")) && ((family = MockupFromHtml.measuredFamily(written.substring(colon + 1, written.length))) != null)) {
			into.add(MockupDeclaration("font-family", family!, problem.line, problem.column, problem.length));
			this.warnStringStringIntIntInt("Approximated", "'${written}' is kept as 'font-family: ${family!}', the first of its families STM measures, because a mockup's font-family is one family.", problem.line, problem.column, problem.length);
			return;
		}
		String message = (written.length == 0) ? "A declaration is dropped. ${problem.message}" : (problem.message.contains(written) ? "The declaration is dropped. ${problem.message}" : "'${written}' is dropped. ${problem.message}");
		this.warnStringStringIntIntInt(problem.code ?? "InvalidValue", message, problem.line, problem.column, problem.length);
	}

	static String? measuredFamily(String families) {
		Uint16List t19724_a = chars(families);
		int t19725_o = 0;
		int t19726_n = families.length;
		int t19727_c = 44;
		int t19728_s = 0;
		int t19729_e = CharSpan.splitEnd(t19724_a, t19725_o, t19726_n, t19728_s, t19727_c);
		for (; t19728_s <= t19726_n; t19728_s = t19729_e + 1, t19729_e = CharSpan.splitEnd(t19724_a, t19725_o, t19726_n, t19728_s, t19727_c)) {
			{
				Uint16List t19730_a = chars(families);
				int t19731_p = CharSpan.trimCharSpan(t19730_a, t19728_s, t19729_e - t19728_s);
				int t19732_o = t19731_p ~/ 67108864;
				int t19733_n = t19731_p % 67108864;
				int t19734_p = CharSpan.trimCharSpanChar(t19730_a, t19732_o, t19733_n, 34);
				int t19735_o = t19734_p ~/ 67108864;
				int t19736_n = t19734_p % 67108864;
				int t19737_p = CharSpan.trimCharSpanChar(t19730_a, t19735_o, t19736_n, 39);
				int t19738_o = t19737_p ~/ 67108864;
				int t19739_n = t19737_p % 67108864;
				String family = String.fromCharCodes(t19730_a, t19738_o, t19738_o + t19739_n);
				if ((family.length > 0) && (MockupProperties.check(MockupDeclaration("font-family", family, 0, 0, 0)) == null)) {
					return family;
				}
			}
		}
		return null;
	}

	static int offsetOf(String text, MockupTextPlace place, int line, int column) {
		if (line == place.line) {
			return column - place.column;
		}
		int start = 0;
		for (int current = place.line; current < line; current++) {
			int next = text.indexOf(String.fromCharCode(10), start);
			if (next < 0) {
				return -1;
			}
			start = next + 1;
		}
		return ((start + column) - 1) - place.indent;
	}

	static int statementEnd(String text, int from, Int32List open) {
		open[0] = -1;
		int depth = 0;
		for (int i = from; i < text.length; i++) {
			int c = text.codeUnitAt(i);
			if (((c == 47) && ((i + 1) < text.length)) && (text.codeUnitAt(i + 1) == 42)) {
				int close = text.indexOf("*/", i + 2);
				i = (close < 0) ? text.length : (close + 1);
			} else if ((c == 34) || (c == 39)) {
				int close = text.indexOf(String.fromCharCode(c), i + 1);
				i = (close < 0) ? text.length : close;
			} else if ((c == 59) && (open[0] < 0)) {
				return i + 1;
			} else if (c == 123) {
				open[0] = (open[0] < 0) ? i : open[0];
				depth++;
			} else if (c == 125) {
				if (depth <= 1) {
					return i + 1;
				}
				depth--;
			}
		}
		return text.length;
	}

	static int skipSpace(String text, int at) {
		while (at < text.length) {
			if (MockupFromHtml.isHtmlSpace(text.codeUnitAt(at))) {
				at++;
			} else if (CharSpan.startsWithCharSpanCharSpan(chars(text), at, text.length - at, chars("/*"), 0, 2)) {
				int close = text.indexOf("*/", at + 2);
				at = (close < 0) ? text.length : (close + 2);
			} else {
				break;
			}
		}
		return at;
	}

	static bool cssNameChar(int c) {
		return CharIsAscii.isAsciiLetterOrDigit(c) || ((c == 45) || (c == 95));
	}

	static List<String?> buildInlineLevel() {
		return <String?>["span", "a", "strong", "b", "em", "i", "u", "s", "mark", "small", "code", "kbd", "label", "button", "input", "select", "textarea", "img", "progress", "icon"];
	}

	void addBrowserDefaults() {
		List<MockupRule> defaults = <MockupRule>[];
		List<String> boxes = <String>[];
		List<String> runs = <String>[];
		MockupFromHtml.tagsOf(this._body, boxes, runs);
		MockupRule inline = MockupRule();
		List<String?> t19740_a = MockupFromHtml.InlineLevel;
		int t19741_o = 0;
		int t19742_n = MockupFromHtml.InlineLevel.length;
		for (int t19743_i = 0; t19743_i < t19742_n; t19743_i++) {
			String tag = t19740_a[t19741_o + t19743_i]!;
			{
				List<MockupSelector?> selector = List<MockupSelector?>.filled(1, null);
				if ((boxes.contains(tag) && (!runs.contains(tag))) && MockupSelector.tryParse(chars(tag), 0, tag.length, selector, List<String?>.filled(1, null), null)) {
					selector[0]!.text = tag;
					inline.selectors.add(selector[0]!);
				}
			}
		}
		if (inline.selectors.length > 0) {
			inline.declarations.add(MockupDeclaration("display", "inline-block", 0, 0, 0));
			defaults.add(inline);
		}
		List<MockupRule> t19744_l = this._rules;
		int t19745_n = t19744_l.length;
		for (int t19746_i = 0; t19746_i < t19745_n; t19746_i++) {
			MockupRule rule = t19744_l[t19746_i];
			{
				MockupDeclaration? row = null;
				if ((row = MockupFromHtml.rowOf(rule.declarations)) != null) {
					MockupRule rowRule = MockupRule();
					rowRule.line = rule.line;
					rowRule.column = rule.column;
					listAddRange(rowRule.selectors, rule.selectors);
					rowRule.declarations.add(row!);
					defaults.add(rowRule);
				}
			}
		}
		ListMembers.insertRange<MockupRule>(this._rules, 0, defaults);
		MockupFromHtml.addRows(this._body);
	}

	static void addRows(List<MockupElement> elements) {
		List<MockupElement> t19748_l = elements;
		int t19749_n = t19748_l.length;
		for (int t19750_i = 0; t19750_i < t19749_n; t19750_i++) {
			MockupElement element = t19748_l[t19750_i];
			{
				MockupDeclaration? row = null;
				if ((row = MockupFromHtml.rowOf(element.style)) != null) {
					element.style.insert(0, row!);
				}
				MockupFromHtml.addRows(element.children);
			}
		}
	}

	static MockupDeclaration? rowOf(List<MockupDeclaration> declarations) {
		MockupDeclaration? display = null;
		List<MockupDeclaration> t19752_l = declarations;
		int t19753_n = t19752_l.length;
		for (int t19754_i = 0; t19754_i < t19753_n; t19754_i++) {
			MockupDeclaration declaration = t19752_l[t19754_i];
			{
				String t19755_p;
				if (((t19755_p = declaration.property) == "flex-direction") || (t19755_p == "flex-flow")) {
					return null;
				}
				display = (declaration.property == "display") ? declaration : display;
			}
		}
		MockupDeclaration? t19756_p;
		return (((t19756_p = display) != null) && (t19756_p!.value == "flex")) ? (MockupDeclaration("flex-direction", "row", display!.line, display!.column, display!.length)) : null;
	}

	static void tagsOf(List<MockupElement> elements, List<String> boxes, List<String> runs) {
		List<MockupElement> t19758_l = elements;
		int t19759_n = t19758_l.length;
		for (int t19760_i = 0; t19760_i < t19759_n; t19760_i++) {
			MockupElement element = t19758_l[t19760_i];
			{
				if (!boxes.contains(element.tag)) {
					boxes.add(element.tag);
				}
				MockupFromHtml.runTagsOf(element.runs, runs);
				MockupFromHtml.tagsOf(element.children, boxes, runs);
			}
		}
	}

	static void runTagsOf(List<MockupRun>? line, List<String> runs) {
		List<MockupRun> t19761_l = line ?? (<MockupRun>[]);
		int t19762_n = t19761_l.length;
		for (int t19763_i = 0; t19763_i < t19762_n; t19763_i++) {
			MockupRun run = t19761_l[t19763_i];
			{
				MockupElement? element = null;
				if ((element = run.element) != null) {
					if (!runs.contains(element!.tag)) {
						runs.add(element!.tag);
					}
					MockupFromHtml.runTagsOf(element!.runs, runs);
				}
			}
		}
	}

	String verified(MockupDocument document) {
		listAddRange(this._rules, this._rootRules);
		this.addBrowserDefaults();
		int attempts = 1;
		List<MockupRule> t19765_l = this._rules;
		int t19766_n = t19765_l.length;
		for (int t19767_i = 0; t19767_i < t19766_n; t19767_i++) {
			MockupRule rule = t19765_l[t19767_i];
			{
				attempts += rule.declarations.length;
			}
		}
		while (true) {
			String text = this.write(document);
			List<MockupDocument?> parsed = List<MockupDocument?>.filled(1, null);
			MermaidDiagnostic? t19768_p;
			if ((t19768_p = this.problem(text, parsed)) == null) {
				return text;
			}
			if ((((attempts--) > 0) && (parsed[0] != null)) && (this.dropRefused(t19768_p!, parsed[0]!) || this.dropTableSpacingMermaidDiagnosticMockupDocument(t19768_p!, parsed[0]!))) {
				continue;
			}
			MockupElement? element = null;
			if ((parsed[0] != null) && ((element = MockupFromHtml.find(parsed[0]!.body, this._body, t19768_p!)) != null)) {
				this._diagnostics.add(MockupProblems.error(t19768_p!.code ?? "InvalidValue", "${t19768_p!.message} The mockup the converter writes has this error, so change the HTML and convert it again.", element!.line, element!.column, 0, null));
			} else {
				this._diagnostics.add(MockupProblems.error(t19768_p!.code ?? "InvalidValue", "The mockup the converter writes has this error at its line ${t19768_p!.line}, column ${t19768_p!.column}: ${t19768_p!.message}", 0, 0, 0, null));
			}
			return text;
		}
	}

	String write(MockupDocument document) {
		StringBuffer css = StringBuffer();
		List<MockupRule> t19770_l = this._rules;
		int t19771_n = t19770_l.length;
		for (int t19772_i = 0; t19772_i < t19771_n; t19772_i++) {
			MockupRule rule = t19770_l[t19772_i];
			{
				for (int i = 0; i < rule.selectors.length; i++) {
					(((css..write(((i == 0) ? "" : ", ") ?? "")))..write(rule.selectors[i].text ?? ""));
				}
				(css..write(" { " ?? ""));
				MockupFromHtml.appendDeclarations(css, rule.declarations);
				(css..write(" }\n" ?? ""));
			}
		}
		document.styleText = css.toString();
		MockupFromHtml.setStyleTexts(this._body);
		StringBuffer output = StringBuffer();
		MockupWriter.write(document, output);
		return output.toString();
	}

	static void setStyleTexts(List<MockupElement> elements) {
		List<MockupElement> t19773_l = elements;
		int t19774_n = t19773_l.length;
		for (int t19775_i = 0; t19775_i < t19774_n; t19775_i++) {
			MockupElement element = t19773_l[t19775_i];
			{
				if (element.style.length > 0) {
					StringBuffer style = StringBuffer();
					MockupFromHtml.appendDeclarations(style, element.style);
					element.styleText = style.toString();
				} else {
					element.styleText = null;
				}
				MockupFromHtml.setStyleTexts(element.children);
			}
		}
	}

	static void appendDeclarations(StringBuffer css, List<MockupDeclaration> declarations) {
		for (int i = 0; i < declarations.length; i++) {
			(((((((css..write(((i == 0) ? "" : "; ") ?? "")))..write(declarations[i].property ?? "")))..write(": " ?? "")))..write(declarations[i].value ?? ""));
		}
	}

	MermaidDiagnostic? problem(String text, List<MockupDocument?> parsed) {
		List<MermaidDiagnostic> diagnostics = <MermaidDiagnostic>[];
		parsed[0] = MockupParser.parse(chars(text), 0, text.length, MockupParseContext(0, this._limits, Checkpoint.start(this._limits, CancellationToken.none), diagnostics));
		List<MermaidDiagnostic> t19776_l = diagnostics;
		int t19777_n = t19776_l.length;
		for (int t19778_i = 0; t19778_i < t19777_n; t19778_i++) {
			MermaidDiagnostic diagnostic = t19776_l[t19778_i];
			{
				if (diagnostic.severity == 0) {
					return diagnostic;
				}
			}
		}
		if (parsed[0] == null) {
			return MockupProblems.error("Yaml", "The mockup does not parse.", 0, 0, 0, null);
		}
		try {
			MockupRenderContext t19780_new = MockupRenderContext(Checkpoint.start(this._limits, CancellationToken.none), TextMeasurer.default_, "stm", null, null);
			t19780_new.limits = this._limits;
			MockupLayoutStep.run(parsed[0]!, t19780_new);
		} catch (t19779_e) {
			if (t19779_e is MermaidParseException) {
				MermaidParseException exception = t19779_e;
				return exception.diagnostics[0];
			} else {
				rethrow;
			}
		}
		return null;
	}

	bool dropRefused(MermaidDiagnostic problem, MockupDocument parsed) {
		if (parsed.rules.length == this._rules.length) {
			for (int i = 0; i < this._rules.length; i++) {
				List<MockupDeclaration> written = parsed.rules[i].declarations;
				List<MockupDeclaration> mine = this._rules[i].declarations;
				if (this.dropAt(problem, written, mine)) {
					if (mine.length == 0) {
						this._rules.removeAt(i);
					}
					return true;
				}
			}
		}
		return this.dropIn(problem, parsed.body, this._body);
	}

	bool dropIn(MermaidDiagnostic problem, List<MockupElement> written, List<MockupElement> mine) {
		if (written.length != mine.length) {
			return false;
		}
		for (int i = 0; i < written.length; i++) {
			if (this.dropAt(problem, written[i].style, mine[i].style) || this.dropIn(problem, written[i].children, mine[i].children)) {
				return true;
			}
		}
		return false;
	}

	bool dropAt(MermaidDiagnostic problem, List<MockupDeclaration> written, List<MockupDeclaration> mine) {
		if (written.length != mine.length) {
			return false;
		}
		for (int j = 0; j < written.length; j++) {
			if ((written[j].line == problem.line) && (written[j].column == problem.column)) {
				MockupDeclaration declaration = mine[j];
				mine.removeAt(j);
				this.warnStringStringIntIntInt(problem.code ?? "InvalidValue", "'${declaration.property}: ${declaration.value}' is dropped. ${problem.message}", declaration.line, declaration.column, declaration.length);
				return true;
			}
		}
		return false;
	}

	bool dropTableSpacingMermaidDiagnosticMockupDocument(MermaidDiagnostic problem, MockupDocument parsed) {
		MockupElement? element = null;
		if (((element = MockupFromHtml.find(parsed.body, this._body, problem)) == null) || (MockupFromHtml.tableKind(element!.tag) == "box")) {
			return false;
		}
		int before = this._diagnostics.length;
		for (int i = this._rules.length - 1; i >= 0; i--) {
			List<MockupSelector> t19782_l = this._rules[i].selectors;
			int t19783_n = t19782_l.length;
			for (int t19784_i = 0; t19784_i < t19783_n; t19784_i++) {
				MockupSelector selector = t19782_l[t19784_i];
				{
					MockupCompound subject = selector.compounds[selector.compounds.length - 1];
					if ((((subject.tag == null) || (subject.tag! == element!.tag)) && ((subject.id == null) || (subject.id! == element!.id))) && MockupFromHtml.holds(element!.classes, subject.classes)) {
						this.dropTableSpacingStringList(element!.tag, this._rules[i].declarations);
						break;
					}
				}
			}
			if (this._rules[i].declarations.length == 0) {
				this._rules.removeAt(i);
			}
		}
		this.dropTableSpacingStringList(element!.tag, element!.style);
		return this._diagnostics.length > before;
	}

	static bool holds(List<String> classes, List<String> names) {
		List<String> t19785_l = names;
		int t19786_n = t19785_l.length;
		for (int t19787_i = 0; t19787_i < t19786_n; t19787_i++) {
			String name = t19785_l[t19787_i];
			{
				if (!classes.contains(name)) {
					return false;
				}
			}
		}
		return true;
	}

	static MockupElement? find(List<MockupElement> written, List<MockupElement> mine, MermaidDiagnostic problem) {
		for (int i = 0; (i < written.length) && (i < mine.length); i++) {
			if ((written[i].line == problem.line) && (written[i].column == problem.column)) {
				return mine[i];
			}
			MockupElement? inner = null;
			if ((inner = MockupFromHtml.find(written[i].children, mine[i].children, problem)) != null) {
				return inner!;
			}
		}
		return null;
	}

	static List<String?> buildInlineTags() {
		return <String?>["abbr", "cite", "time", "sup", "sub", "q", "var", "dfn", "ins", "del", "samp", "data", "bdi", "bdo", "font", "tt", "big"];
	}

	static List<String?> buildButtonTypes() {
		return <String?>["submit", "button", "reset", "image"];
	}

	static String? convert(String html, double canvasWidth, List<MermaidDiagnostic> diagnostics, ResourceLimits limits) {
		MockupFromHtml converter = MockupFromHtml(limits);
		try {
			return converter.run(html, canvasWidth);
		} finally {
			List<(MermaidDiagnostic, int)> ordered = <(MermaidDiagnostic, int)>[];
			for (int i = 0; i < converter._diagnostics.length; i++) {
				ordered.add((converter._diagnostics[i], i));
			}
			ordered.sort(((MermaidDiagnostic, int) a, (MermaidDiagnostic, int) b) => (a.$1.line != b.$1.line) ? a.$1.line.compareTo(b.$1.line) : ((a.$1.column != b.$1.column) ? a.$1.column.compareTo(b.$1.column) : a.$2.compareTo(b.$2)));
			List<(MermaidDiagnostic, int)> t19790_l = ordered;
			int t19791_n = t19790_l.length;
			for (int t19792_i = 0; t19792_i < t19791_n; t19792_i++) {
				(MermaidDiagnostic, int) t19793_e = t19790_l[t19792_i];
				MermaidDiagnostic diagnostic = t19793_e.$1;
				{
					diagnostics.add(diagnostic);
				}
			}
		}
	}

	void readDeclarations(String text, MockupTextPlace place, List<MockupDeclaration> into) {
		MockupCssReader.readDeclarations(chars(text), 0, text.length, place, into, (MermaidDiagnostic problem) => this.dropped(problem, text, place, into));
	}

	void mapped(HtmlElement html, MockupElement element) {
		List<List<MockupDeclaration>?> hints = List<List<MockupDeclaration>?>.filled(1, null);
		if (dictionaryTryGetValue<HtmlElement, List<MockupDeclaration>>(this._hints, html, hints, null)) {
			ListMembers.insertRange<MockupDeclaration>(element.style, 0, hints[0]!);
		}
		this.dropTableSpacingStringList(element.tag, element.style);
	}

	String? run(String html, double canvasWidth) {
		List<MermaidDiagnostic> read = <MermaidDiagnostic>[];
		List<HtmlNode> nodes = HtmlReader.read(chars(html), 0, html.length, read, this._limits, 1, 1, 0, Checkpoint());
		List<MermaidDiagnostic> t19794_l = read;
		int t19795_n = t19794_l.length;
		for (int t19796_i = 0; t19796_i < t19795_n; t19796_i++) {
			MermaidDiagnostic problem = t19794_l[t19796_i];
			{
				this.warnStringStringIntIntInt("Html", "${problem.message} It is read as a browser recovers from it.", problem.line, problem.column, problem.length);
			}
		}
		List<HtmlNode> tree = <HtmlNode>[];
		this.prepareFlow(nodes, null, tree);
		if (this._kept == 0) {
			this._diagnostics.add(MockupProblems.error("Html", "The file holds no HTML element to draw. A prototype is HTML with its elements in the body, such as '<main><h1>Plans</h1></main>'.", 0, 0, 0, null));
			return null;
		}
		MockupParseContext context = MockupParseContext(0, this._limits, Checkpoint.start(this._limits, CancellationToken.none), this._diagnostics);
		MockupParser.readConverted(tree, this._body, context, this);
		MockupDocument document = MockupDocument();
		document.body = this._body;
		document.preset = "none";
		document.defaultPreset = "wireframe";
		document.canvasWidth = canvasWidth;
		return this.verified(document);
	}

	void expand(List<HtmlNode> nodes, List<HtmlNode> into) {
		List<HtmlNode> t19797_l = nodes;
		int t19798_n = t19797_l.length;
		for (int t19799_i = 0; t19799_i < t19798_n; t19799_i++) {
			HtmlNode node = t19797_l[t19799_i];
			{
				HtmlElement? element = null;
				if ((element = node is HtmlElement ? node as HtmlElement : null) == null) {
					into.add(node);
					continue;
				}
				String t19800_s = MockupFromHtml.lower(element!.name);
				if ((t19800_s == "html") || (t19800_s == "head")) {
					this.expand(element!.children, into);
				} else if (t19800_s == "body") {
					this.readBodyAttributes(element!);
					this.expand(element!.children, into);
				} else if (t19800_s == "style") {
					HtmlText? css = null;
					HtmlNode t19802_p;
					List<HtmlNode> t19801_p;
					if (((t19801_p = element!.children) != null) && ((t19801_p.length == 1) && ((css = ((t19802_p = t19801_p[0]) is HtmlText) ? (t19802_p as HtmlText?) : null) != null))) {
						this.readStyleSheet(css!);
					}
				} else if (((t19800_s == "meta") || (t19800_s == "title")) || (t19800_s == "base")) {
				} else if (t19800_s == "script") {
					this.warnStringStringHtmlElement("UnknownTag", "'<script>' is dropped, because a mockup runs no script. Write the screen as the script would leave it.", element!);
				} else if (t19800_s == "template") {
					this.warnStringStringHtmlElement("UnknownTag", "'<template>' is dropped, because a browser draws it only once a script uses it.", element!);
				} else if (t19800_s == "noscript") {
					this.warnStringStringHtmlElement("UnknownTag", "'<noscript>' is dropped with what it holds, because a browser that runs scripts does not draw it.", element!);
				} else if (t19800_s == "link") {
					this.warnStringStringHtmlElement("UnknownTag", "'<link>' is dropped, because STM fetches no file. Put the rules in a '<style>' block.", element!);
				} else if (t19800_s == "datalist") {
					this.warnStringStringHtmlElement("UnknownTag", "'<datalist>' is dropped, because it draws nothing until a person types.", element!);
				} else {
					into.add(element!);
				}
			}
		}
	}

	void prepareFlow(List<HtmlNode> nodes, String? parent, List<HtmlNode> into) {
		List<HtmlNode> expanded = <HtmlNode>[];
		this.expand(nodes, expanded);
		this.prepareEach(expanded, parent, into);
	}

	void prepareEach(List<HtmlNode> expanded, String? parent, List<HtmlNode> into) {
		List<HtmlNode> t19803_l = expanded;
		int t19804_n = t19803_l.length;
		for (int t19805_i = 0; t19805_i < t19804_n; t19805_i++) {
			HtmlNode node = t19803_l[t19805_i];
			{
				HtmlText? text = null;
				if ((text = node is HtmlText ? node as HtmlText : null) != null) {
					into.add(MockupFromHtml.escaped(text!));
				} else {
					HtmlElement? element = null;
					if ((element = this.prepared(node as HtmlElement, parent, false)) != null) {
						into.add(element!);
					}
				}
			}
		}
	}

	HtmlElement? prepared(HtmlElement html, String? parent, bool first) {
		String name = MockupFromHtml.lower(html.name);
		String? tag = this.tagOf(html, name, parent, first);
		if (tag == null) {
			return null;
		}
		this._kept++;
		HtmlElement element = HtmlElement(tag!, html.line, html.column, html.length);
		this.prepareAttributes(html, name, element);
		String t19807_s = tag!;
		if ((t19807_s == "img") || (t19807_s == "progress")) {
		} else if ((t19807_s == "button") && (name == "input")) {
			MockupFromHtml.buttonText(html, element);
		} else if (t19807_s == "pre") {
			this.preparePre(html, element);
		} else if (t19807_s == "select") {
			this.prepareOptions(html, element);
		} else if (t19807_s == "table") {
			this.prepareTable(html, element);
		} else if ((((t19807_s == "thead") || (t19807_s == "tbody")) || (t19807_s == "tfoot")) || (t19807_s == "tr")) {
			this.prepareRows(html, element, (tag! == "tr") ? "td" : "tr");
		} else if ((t19807_s == "ul") || (t19807_s == "ol")) {
			this.prepareItems(html, element);
		} else if ((t19807_s == "details") || (t19807_s == "fieldset")) {
			this.prepareFirst(html, element);
		} else {
			this.prepareFlow(html.children, tag!, element.children);
		}
		return element;
	}

	String? tagOf(HtmlElement html, String name, String? parent, bool first) {
		HtmlAttribute? typed = null;
		String t19808_s = name;
		if ((t19808_s == "svg") || (t19808_s == "canvas")) {
			this.warnStringStringHtmlElement("UnknownTag", "'<${html.name}>' is drawn as an img placeholder, because STM draws no inline SVG or canvas. An icon the host has is '<icon name=\"material-symbols:search\">'.", html);
			return "img";
		} else if (t19808_s == "menu") {
			this.warnStringStringHtmlElement("UnknownTag", "'<menu>' is drawn as a ul, the list a browser draws it as.", html);
			return "ul";
		} else if ((t19808_s == "input") && ((typed = html.attribute("type")) != null)) {
			String type = InvariantCase.toLowerInvariantString(StringTrim.trimString(typed!.value));
			if (type == "hidden") {
				this.warnStringStringHtmlElement("UnknownTag", "An input of type hidden is dropped, because it draws nothing.", html);
				return null;
			}
			return (ArrayIndexOf.indexOfStringArrayString(MockupFromHtml.ButtonTypes, type) >= 0) ? "button" : "input";
		} else if ((t19808_s == "summary") || (t19808_s == "legend")) {
			return first ? name : "div";
		} else if (t19808_s == "caption") {
			return (parent == "table") ? name : "div";
		} else if ((((((t19808_s == "tr") && (!((((parent == "table") || (parent == "thead")) || (parent == "tbody")) || (parent == "tfoot")))) || ((((t19808_s == "thead") || (t19808_s == "tbody")) || (t19808_s == "tfoot")) && (parent != "table"))) || (((t19808_s == "th") || (t19808_s == "td")) && (parent != "tr"))) || ((t19808_s == "li") && (!((parent == "ul") || (parent == "ol"))))) || ((t19808_s == "option") && (parent != "select"))) {
			this.warnStringStringHtmlElement("InvalidElement", "'<${html.name}>' is drawn as a div, because it stands outside ${MockupFromHtml.outside(name)}.", html);
			return "div";
		} else if (t19808_s == "slot") {
		} else {
			if ((name == "br") || MockupFromHtml.isTag(name)) {
				return name;
			}
		}
		if (ArrayIndexOf.indexOfStringArrayString(MockupFromHtml.InlineTags, name) >= 0) {
			this.warnStringStringHtmlElement("UnknownTag", "'<${html.name}>' is drawn as a span, because a mockup has no tag '${name}'.", html);
			return "span";
		}
		this.warnStringStringHtmlElement("UnknownTag", "'<${html.name}>' is drawn as a div, because a mockup has no tag '${name}'. stm mockup --reference lists the tags.", html);
		return "div";
	}

	static String outside(String tag) {
		return (tag == "tr") ? "a table" : (((tag == "th") || (tag == "td")) ? "a row" : ((tag == "li") ? "a ul or an ol" : ((tag == "option") ? "a select" : "a table")));
	}

	static void buttonText(HtmlElement html, HtmlElement button) {
		HtmlAttribute? value = null;
		if ((value = html.attribute("value")) != null) {
			if (value!.value.length > 0) {
				button.children.add(HtmlText(MockupFromHtml.escape(value!.value), value!.valueLine, value!.valueColumn, value!.valueLength));
			}
			return;
		}
		String type = InvariantCase.toLowerInvariantString(StringTrim.trimString(html.attribute("type")!.value));
		String? text = (type == "reset") ? "Reset" : ((type == "submit") ? "Submit" : null);
		if (text != null) {
			button.children.add(HtmlText(text!, html.line, html.column, 0));
		}
	}

	void preparePre(HtmlElement html, HtmlElement pre) {
		List<HtmlNode> inner = <HtmlNode>[];
		this.expand(html.children, inner);
		HtmlElement? code = null;
		bool others = false;
		List<HtmlNode> t19811_l = inner;
		int t19812_n = t19811_l.length;
		for (int t19813_i = 0; t19813_i < t19812_n; t19813_i++) {
			HtmlNode node = t19811_l[t19813_i];
			{
				HtmlElement? element = null;
				if ((((element = node is HtmlElement ? node as HtmlElement : null) != null) && element!.is_("code")) && (code == null)) {
					code = element!;
				} else {
					HtmlText? text = null;
					if ((node is HtmlElement) || (((text = node is HtmlText ? node as HtmlText : null) != null) && (!MockupFromHtml.isSpace(text!.text)))) {
						others = true;
					}
				}
			}
		}
		if ((code != null) && (!others)) {
			this._kept++;
			HtmlElement child = HtmlElement("code", code!.line, code!.column, code!.length);
			this.prepareAttributes(code!, "code", child);
			List<HtmlNode> codeInner = <HtmlNode>[];
			this.expand(code!.children, codeInner);
			this.setPreText(child, codeInner);
			pre.children.add(child);
			return;
		}
		this.setPreText(pre, inner);
	}

	void setPreText(HtmlElement element, List<HtmlNode> inner) {
		List<HtmlNode> t19814_l = inner;
		int t19815_n = t19814_l.length;
		for (int t19816_i = 0; t19816_i < t19815_n; t19816_i++) {
			HtmlNode node = t19814_l[t19816_i];
			{
				HtmlElement? tagged = null;
				if (((tagged = node is HtmlElement ? node as HtmlElement : null) != null) && (!tagged!.is_("br"))) {
					this.warnStringStringHtmlElement("InvalidElement", "'<${tagged!.name}>' in a pre is dropped and its text kept, because a pre holds its text as written.", tagged!);
				}
			}
		}
		String text = MockupFromHtml.textOf(inner);
		if (text.length > 0) {
			(int, int) t19817_t = MockupFromHtml.firstPlace(inner);
			int place_1 = t19817_t.$1;
			int place_2 = t19817_t.$2;
			element.children.add(HtmlText(MockupFromHtml.escape(text), place_1, place_2, text.length));
		}
	}

	void prepareOptions(HtmlElement html, HtmlElement select) {
		List<HtmlNode> inner = <HtmlNode>[];
		this.expand(html.children, inner);
		List<HtmlElement> options = <HtmlElement>[];
		List<HtmlNode> t19818_l = inner;
		int t19819_n = t19818_l.length;
		for (int t19820_i = 0; t19820_i < t19819_n; t19820_i++) {
			HtmlNode node = t19818_l[t19820_i];
			{
				HtmlText? text = null;
				if ((text = node is HtmlText ? node as HtmlText : null) != null) {
					if (!MockupFromHtml.isSpace(text!.text)) {
						this.warnStringStringIntIntInt("InvalidElement", "Text in a select is dropped, because a select holds only options.", text!.line, text!.column, text!.length);
					}
				} else {
					HtmlElement? element = null;
					if (((element = node is HtmlElement ? node as HtmlElement : null) != null) && element!.is_("option")) {
						options.add(element!);
					} else {
						HtmlElement? group = null;
						if (((group = node is HtmlElement ? node as HtmlElement : null) != null) && group!.is_("optgroup")) {
							this.warnStringStringHtmlElement("UnknownTag", "'<optgroup>' is dropped and its options are kept in the select, because a mockup has no tag 'optgroup'.", group!);
							List<HtmlNode> t19821_l = group!.children;
							int t19822_n = t19821_l.length;
							for (int t19823_i = 0; t19823_i < t19822_n; t19823_i++) {
								HtmlNode child = t19821_l[t19823_i];
								{
									HtmlElement? option = null;
									if (((option = child is HtmlElement ? child as HtmlElement : null) != null) && option!.is_("option")) {
										options.add(option!);
									}
								}
							}
						} else {
							HtmlElement? other = null;
							if ((other = node is HtmlElement ? node as HtmlElement : null) != null) {
								this.warnStringStringHtmlElement("InvalidElement", "'<${other!.name}>' is dropped, because a select holds only options.", other!);
							}
						}
					}
				}
			}
		}
		bool selected = false;
		List<HtmlElement> t19824_l = options;
		int t19825_n = t19824_l.length;
		for (int t19826_i = 0; t19826_i < t19825_n; t19826_i++) {
			HtmlElement option = t19824_l[t19826_i];
			{
				HtmlElement? prepared = null;
				if ((prepared = this.prepared(option, "select", false)) == null) {
					continue;
				}
				int flag = -1;
				for (int i = 0; (i < prepared!.attributes.length) && (flag < 0); i++) {
					flag = StringIgnoreCase.equalsIgnoreCase(prepared!.attributes[i].name, "selected") ? i : (-1);
				}
				if ((flag >= 0) && selected) {
					prepared!.attributes.removeAt(flag);
					this.warnStringStringHtmlElement("InvalidElement", "'selected' is dropped from a second option, because a select shows one.", option);
				}
				selected |= flag >= 0;
				select.children.add(prepared!);
			}
		}
		if (select.children.length > 0) {
			for (int i = select.attributes.length - 1; i >= 0; i--) {
				HtmlAttribute attribute = select.attributes[i];
				String t19828_p;
				if (((t19828_p = MockupFromHtml.lower(attribute.name)) == "value") || (t19828_p == "placeholder")) {
					select.attributes.removeAt(i);
					this.warnStringStringHtmlAttribute("InvalidElement", "The select's ${MockupFromHtml.lower(attribute.name)} is dropped, because a select with options shows the selected one.", attribute);
				}
			}
		}
	}

	void prepareTable(HtmlElement html, HtmlElement table) {
		List<HtmlNode> inner = <HtmlNode>[];
		this.expand(html.children, inner);
		HtmlElement? caption = null;
		HtmlElement? head = null;
		HtmlElement? foot = null;
		List<HtmlElement> rows = <HtmlElement>[];
		List<HtmlNode> t19829_l = inner;
		int t19830_n = t19829_l.length;
		for (int t19831_i = 0; t19831_i < t19830_n; t19831_i++) {
			HtmlNode node = t19829_l[t19831_i];
			{
				HtmlText? text = null;
				if ((text = node is HtmlText ? node as HtmlText : null) != null) {
					if (!MockupFromHtml.isSpace(text!.text)) {
						this.warnStringStringIntIntInt("InvalidElement", "Text directly in a table is dropped. Put it in a cell.", text!.line, text!.column, text!.length);
					}
					continue;
				}
				HtmlElement element = node as HtmlElement;
				String t19832_s = MockupFromHtml.lower(element.name);
				if ((t19832_s == "caption") && (caption == null)) {
					caption = this.prepared(element, "table", false);
				} else if ((t19832_s == "thead") && (head == null)) {
					head = this.prepared(element, "table", false);
				} else if ((t19832_s == "tfoot") && (foot == null)) {
					foot = this.prepared(element, "table", false);
				} else if ((t19832_s == "thead") || (t19832_s == "tfoot")) {
					HtmlElement? group = null;
					if ((group = this.prepared(element, "table", false)) != null) {
						rows.add(this.renamed(group!, "tbody"));
					}
				} else if ((t19832_s == "tbody") || (t19832_s == "tr")) {
					HtmlElement? row = null;
					if ((row = this.prepared(element, "table", false)) != null) {
						rows.add(row!);
					}
				} else if ((t19832_s == "colgroup") || (t19832_s == "col")) {
					this.warnStringStringHtmlElement("UnknownTag", "'<${element.name}>' is dropped, because a mockup has no columns of their own. Give a column its width on a cell.", element);
				} else {
					this.warnStringStringHtmlElement("InvalidElement", "'<${element.name}>' is dropped, because a table holds only a caption, thead, tbody, tfoot and tr. Put it in a cell.", element);
				}
			}
		}
		if (caption != null) {
			table.children.add(caption!);
		}
		if (head != null) {
			table.children.add(head!);
		}
		listAddRange(table.children, rows);
		if (foot != null) {
			table.children.add(foot!);
		}
	}

	void prepareRows(HtmlElement html, HtmlElement group, String cell) {
		List<HtmlNode> inner = <HtmlNode>[];
		this.expand(html.children, inner);
		List<HtmlNode> t19835_l = inner;
		int t19836_n = t19835_l.length;
		for (int t19837_i = 0; t19837_i < t19836_n; t19837_i++) {
			HtmlNode node = t19835_l[t19837_i];
			{
				HtmlText? text = null;
				if ((text = node is HtmlText ? node as HtmlText : null) != null) {
					if (!MockupFromHtml.isSpace(text!.text)) {
						this.warnStringStringIntIntInt("InvalidElement", "Text directly in a ${group.name} is dropped. Put it in a cell.", text!.line, text!.column, text!.length);
					}
					continue;
				}
				HtmlElement element = node as HtmlElement;
				if ((cell == "td") ? (element.is_("td") || element.is_("th")) : element.is_("tr")) {
					HtmlElement? child = null;
					if ((child = this.prepared(element, group.name, false)) != null) {
						group.children.add(child!);
					}
				} else {
					this.warnStringStringHtmlElement("InvalidElement", (cell == "td") ? "'<${element.name}>' is dropped, because a row holds only th and td cells. Put it in a cell." : "'<${element.name}>' is dropped, because a ${group.name} holds only tr rows. Put it in a cell.", element);
				}
			}
		}
	}

	void prepareItems(HtmlElement html, HtmlElement list) {
		List<HtmlNode> inner = <HtmlNode>[];
		this.expand(html.children, inner);
		List<HtmlNode> segment = <HtmlNode>[];
		List<HtmlNode> t19839_l = inner;
		int t19840_n = t19839_l.length;
		for (int t19841_i = 0; t19841_i < t19840_n; t19841_i++) {
			HtmlNode node = t19839_l[t19841_i];
			{
				HtmlElement? element = null;
				if (((element = node is HtmlElement ? node as HtmlElement : null) != null) && element!.is_("li")) {
					this.looseItem(list, segment);
					HtmlElement? item = null;
					if ((item = this.prepared(element!, list.name, false)) != null) {
						list.children.add(item!);
					}
				} else {
					segment.add(node);
				}
			}
		}
		this.looseItem(list, segment);
	}

	void looseItem(HtmlElement list, List<HtmlNode> segment) {
		bool empty = true;
		List<HtmlNode> t19843_l = segment;
		int t19844_n = t19843_l.length;
		for (int t19845_i = 0; t19845_i < t19844_n; t19845_i++) {
			HtmlNode node = t19843_l[t19845_i];
			{
				HtmlText? text = null;
				empty &= ((text = node is HtmlText ? node as HtmlText : null) != null) && MockupFromHtml.isSpace(text!.text);
			}
		}
		if (!empty) {
			(int, int) t19846_t = MockupFromHtml.firstPlace(segment);
			int place_1 = t19846_t.$1;
			int place_2 = t19846_t.$2;
			HtmlElement item = HtmlElement("li", place_1, place_2, 0);
			HtmlAttribute t19847_new = HtmlAttribute("style", "list-style-type: none", place_1, place_2, place_1, place_2);
			t19847_new.hasValue = true;
			item.attributes.add(t19847_new);
			this.prepareEach(segment, "li", item.children);
			list.children.add(item);
		}
		segment.clear();
	}

	void prepareFirst(HtmlElement html, HtmlElement owner) {
		String firstOf = (owner.name == "details") ? "summary" : "legend";
		List<HtmlNode> inner = <HtmlNode>[];
		this.expand(html.children, inner);
		HtmlElement? first = null;
		List<HtmlNode> t19848_l = inner;
		int t19849_n = t19848_l.length;
		for (int t19850_i = 0; t19850_i < t19849_n; t19850_i++) {
			HtmlNode node = t19848_l[t19850_i];
			{
				HtmlElement? element = null;
				if (((element = node is HtmlElement ? node as HtmlElement : null) != null) && element!.is_(firstOf)) {
					first = element!;
					break;
				}
			}
		}
		HtmlElement? leading = null;
		if ((first != null) && ((leading = this.prepared(first!, owner.name, true)) != null)) {
			owner.children.add(leading!);
		} else if (owner.name == "details") {
			HtmlElement summary = HtmlElement("summary", owner.line, owner.column, 0);
			summary.children.add(HtmlText("Details", owner.line, owner.column, 0));
			owner.children.add(summary);
		}
		List<HtmlNode> t19852_l = inner;
		int t19853_n = t19852_l.length;
		for (int t19854_i = 0; t19854_i < t19853_n; t19854_i++) {
			HtmlNode node = t19852_l[t19854_i];
			{
				if (identical(node, first)) {
					continue;
				}
				HtmlText? text = null;
				if ((text = node is HtmlText ? node as HtmlText : null) != null) {
					owner.children.add(MockupFromHtml.escaped(text!));
				} else {
					HtmlElement? child = null;
					if ((child = this.prepared(node as HtmlElement, owner.name, false)) != null) {
						owner.children.add(child!);
					}
				}
			}
		}
	}

	HtmlElement renamed(HtmlElement element, String tag) {
		HtmlElement copy = HtmlElement(tag, element.line, element.column, element.length);
		listAddRange(copy.attributes, element.attributes);
		listAddRange(copy.children, element.children);
		List<List<MockupDeclaration>?> hints = List<List<MockupDeclaration>?>.filled(1, null);
		if (dictionaryTryGetValue<HtmlElement, List<MockupDeclaration>>(this._hints, element, hints, null)) {
			this._hints[copy] = hints[0]!;
		}
		return copy;
	}

	static String textOf(List<HtmlNode> nodes) {
		StringBuffer text = StringBuffer();
		MockupFromHtml.appendText(nodes, text);
		return text.toString();
	}

	static void appendText(List<HtmlNode> nodes, StringBuffer text) {
		List<HtmlNode> t19856_l = nodes;
		int t19857_n = t19856_l.length;
		for (int t19858_i = 0; t19858_i < t19857_n; t19858_i++) {
			HtmlNode node = t19856_l[t19858_i];
			{
				HtmlText? run = null;
				if ((run = node is HtmlText ? node as HtmlText : null) != null) {
					(text..write(run!.text ?? ""));
				} else {
					HtmlElement? element = null;
					if (((element = node is HtmlElement ? node as HtmlElement : null) != null) && element!.is_("br")) {
						(text..writeCharCode(10));
					} else {
						HtmlElement? inner = null;
						if (((((inner = node is HtmlElement ? node as HtmlElement : null) != null) && (!inner!.is_("script"))) && (!inner!.is_("style"))) && (!inner!.is_("template"))) {
							MockupFromHtml.appendText(inner!.children, text);
						}
					}
				}
			}
		}
	}

	static String collapse(String text) {
		int t19859_b = text.length;
		StringBuffer collapsed = StringBuffer();
		bool space = false;
		String t19860_l = text;
		int t19861_n = t19860_l.length;
		for (int t19862_i = 0; t19862_i < t19861_n; t19862_i++) {
			int c = t19860_l.codeUnitAt(t19862_i);
			{
				if (MockupFromHtml.isHtmlSpace(c)) {
					space = collapsed.length > 0;
					continue;
				}
				if (space) {
					(collapsed..writeCharCode(32));
					space = false;
				}
				(collapsed..writeCharCode(c));
			}
		}
		return collapsed.toString();
	}

	static bool isHtmlSpace(int c) {
		return ((((c == 32) || (c == 9)) || (c == 10)) || (c == 13)) || (c == 12);
	}

	static bool isSpace(String text) {
		String t19863_l = text;
		int t19864_n = t19863_l.length;
		for (int t19865_i = 0; t19865_i < t19864_n; t19865_i++) {
			int c = t19863_l.codeUnitAt(t19865_i);
			{
				if (!MockupFromHtml.isHtmlSpace(c)) {
					return false;
				}
			}
		}
		return true;
	}

	static HtmlText escaped(HtmlText text) {
		String escaped = MockupFromHtml.escape(text.text);
		return (escaped.length == text.text.length) ? text : (HtmlText(escaped, text.line, text.column, text.length));
	}

	static String escape(String text) {
		if (!text.contains(String.fromCharCode(36))) {
			return text;
		}
		int t19866_b = text.length + 4;
		StringBuffer escaped = StringBuffer();
		for (int i = 0; i < text.length; i++) {
			(escaped..writeCharCode(text.codeUnitAt(i)));
			int t19867_p = 0;
			if (((text.codeUnitAt(i) == 36) && ((i + 1) < text.length)) && (CharCategory.isLetter(text.codeUnitAt(i + 1)) || ((((t19867_p = text.codeUnitAt(i + 1)) == 95) || (t19867_p == 123)) || (t19867_p == 36)))) {
				(escaped..writeCharCode(36));
			}
		}
		return escaped.toString();
	}

	static (int, int) firstPlace(List<HtmlNode> nodes) {
		List<HtmlNode> t19868_l = nodes;
		int t19869_n = t19868_l.length;
		for (int t19870_i = 0; t19870_i < t19869_n; t19870_i++) {
			HtmlNode node = t19868_l[t19870_i];
			{
				HtmlText? text = null;
				if ((node is HtmlElement) || (((text = node is HtmlText ? node as HtmlText : null) != null) && (!MockupFromHtml.isSpace(text!.text)))) {
					return (node.line, node.column);
				}
			}
		}
		return (nodes.length > 0) ? (nodes[0].line, nodes[0].column) : (0, 0);
	}

	static bool isTag(String name) {
		List<(List<String?>, String)?> t19872_l = MockupParser.TagGroups;
		int t19873_n = t19872_l.length;
		for (int t19874_i = 0; t19874_i < t19873_n; t19874_i++) {
			(List<String?>, String) t19875_e = t19872_l[t19874_i]!;
			List<String?> tags = t19875_e.$1;
			{
				if (ArrayIndexOf.indexOfStringArrayString(tags!, name) >= 0) {
					return true;
				}
			}
		}
		return false;
	}

	static String lower(String name) {
		return InvariantCase.toLowerInvariantString(name);
	}

	void warnStringStringIntIntInt(String code, String message, int line, int column, int length) {
		this._diagnostics.add(MockupProblems.warning(code, message, line, column, length, null));
	}

	void warnStringStringHtmlElement(String code, String message, HtmlElement element) {
		this.warnStringStringIntIntInt(code, message, element.line, element.column, element.length);
	}

	void warnStringStringHtmlAttribute(String code, String message, HtmlAttribute attribute) {
		this.warnStringStringIntIntInt(code, message, attribute.line, attribute.column, attribute.name.length);
	}
}
