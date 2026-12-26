// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class MockupWriter {

	static void writeHtml(StringBuffer output, MockupDocument document) {
		StringBuffer html = StringBuffer();
		bool styleInHtml = (document.styleText.length > 0) && (!StringIgnoreCase.containsIgnoreCase(document.styleText, "</style"));
		if (styleInHtml) {
			(((((html..write("<style>\n" ?? "")))..write(document.styleText ?? "")))..write("</style>\n" ?? ""));
		}
		List<MockupElement> t20857_l = document.body;
		int t20858_n = t20857_l.length;
		for (int t20859_i = 0; t20859_i < t20858_n; t20859_i++) {
			MockupElement element = t20857_l[t20859_i];
			{
				MockupWriter.writeHtmlElement(html, element, document, "");
			}
		}
		(output..write("html:" ?? ""));
		if (html.length == 0) {
			(output..write(" \"\"\n" ?? ""));
		} else {
			MockupWriter.writeBlockText(output, html.toString(), "  ");
		}
		if ((document.styleText.length > 0) && (!styleInHtml)) {
			(output..write("style:" ?? ""));
			MockupWriter.writeBlockText(output, document.styleText, "  ");
		}
	}

	static void writeHtmlElement(StringBuffer html, MockupElement element, MockupDocument document, String indent) {
		(html..write(indent ?? ""));
		MockupWriter.writeStartTag(html, element, document);
		String t20860_p;
		if ((((t20860_p = element.tag) == "input") || (t20860_p == "img")) || (t20860_p == "hr")) {
			(html..writeCharCode(10));
			return;
		}
		String? value = null;
		if ((element.tag == "textarea") && ((value = element.value) != null)) {
			(html..write((value!.startsWith(String.fromCharCode(10)) ? "\n" : "") ?? ""));
			MockupWriter.escape(html, value!, false);
		} else {
			List<MockupRun>? runs = null;
			if ((runs = element.runs) != null) {
				MockupWriter.writeHtmlRuns(html, runs!);
			} else {
				String? text = null;
				if ((text = element.text) != null) {
					(html..write((((element.tag == "pre") && text!.startsWith(String.fromCharCode(10))) ? "\n" : "") ?? ""));
					MockupWriter.escape(html, text!, false);
				} else if (element.children.length > 0) {
					(html..writeCharCode(10));
					List<MockupElement> t20864_l = element.children;
					int t20865_n = t20864_l.length;
					for (int t20866_i = 0; t20866_i < t20865_n; t20866_i++) {
						MockupElement child = t20864_l[t20866_i];
						{
							MockupWriter.writeHtmlElement(html, child, document, "${indent}  ");
						}
					}
					(html..write(indent ?? ""));
				}
			}
		}
		(((((html..write("</" ?? "")))..write(element.tag ?? "")))..write(">\n" ?? ""));
	}

	static void writeStartTag(StringBuffer html, MockupElement element, MockupDocument document) {
		((html..writeCharCode(60))..write(element.tag ?? ""));
		MockupWriter.writeHtmlAttribute(html, "id", element.id);
		String classes = StringJoin.joinCharIEnumerable(32, element.classes);
		String? raw = null;
		if ((raw = MockupWriter.rawOr(element, "class", null)) != null) {
			classes = (classes.length == 0) ? raw! : "${classes} ${raw!}";
		}
		MockupWriter.writeHtmlAttribute(html, "class", (classes.length == 0) ? null : classes);
		List<MockupRawAttribute> t20868_l = element.props ?? (<MockupRawAttribute>[]);
		int t20869_n = t20868_l.length;
		for (int t20870_i = 0; t20870_i < t20869_n; t20870_i++) {
			MockupRawAttribute prop = t20868_l[t20870_i];
			{
				MockupWriter.writeHtmlAttribute(html, prop.name, prop.text);
			}
		}
		MockupWriter.writeHtmlAttribute(html, "style", MockupWriter.rawOr(element, "style", element.styleText));
		MockupWriter.writeHtmlAttribute(html, "in", MockupWriter.rawOr(element, "in", null) ?? MockupWriter.stateWords(document, element.in_));
		MockupWriter.writeHtmlAttribute(html, "each", element.each);
		MockupWriter.writeHtmlAttribute(html, "if", element.if_);
		MockupWriter.writeHtmlAttribute(html, "slot", element.slot);
		MockupWriter.writeHtmlAttribute(html, "colspan", MockupWriter.rawOr(element, "colspan", (element.columnSpan == null) ? null : element.columnSpan!.toString()));
		MockupWriter.writeHtmlAttribute(html, "value", (element.tag == "textarea") ? null : MockupWriter.rawOr(element, "value", element.value));
		MockupWriter.writeHtmlAttribute(html, "placeholder", element.placeholder);
		MockupWriter.writeHtmlAttribute(html, "type", MockupWriter.rawOr(element, "type", element.type));
		MockupWriter.writeHtmlFlag(html, "checked", MockupWriter.rawOr(element, "checked", null), element.checked_);
		MockupWriter.writeHtmlFlag(html, "selected", MockupWriter.rawOr(element, "selected", null), element.selected);
		MockupWriter.writeHtmlAttribute(html, "max", MockupWriter.rawOr(element, "max", element.max));
		MockupWriter.writeHtmlFlag(html, "open", MockupWriter.rawOr(element, "open", null), element.open);
		MockupWriter.writeHtmlAttribute(html, "name", element.name);
		MockupWriter.writeHtmlAttribute(html, "alt", element.alt);
		MockupWriter.writeHtmlAttribute(html, "href", element.href);
		(html..writeCharCode(62));
	}

	static String? stateWords(MockupDocument document, List<String>? slugs) {
		if (slugs == null) {
			return null;
		}
		StringBuffer words = StringBuffer();
		List<String> t20871_l = slugs!;
		int t20872_n = t20871_l.length;
		for (int t20873_i = 0; t20873_i < t20872_n; t20873_i++) {
			String slug = t20871_l[t20873_i];
			{
				String name = MockupWriter.stateName(document, slug);
				(((words..write(((words.length == 0) ? "" : " ") ?? "")))..write((((name.length == 0) || (CharSpan.indexOfAnyCharSpanCharSpan(chars(name), 0, name.length, chars(" \t\n\r\u000c"), 0, 5) >= 0)) ? slug : name) ?? ""));
			}
		}
		return words.toString();
	}

	static void writeHtmlRuns(StringBuffer html, List<MockupRun> runs) {
		MockupRun? previous = null;
		List<MockupRun> t20874_l = runs;
		int t20875_n = t20874_l.length;
		for (int t20876_i = 0; t20876_i < t20875_n; t20876_i++) {
			MockupRun run = t20874_l[t20876_i];
			{
				if ((((previous != null) && (!previous!.isBreak)) && (!run.isBreak)) && MockupRun.spaced(previous!, run)) {
					(html..writeCharCode(32));
				}
				previous = run;
				MockupElement? element = null;
				if ((element = run.element) == null) {
					MockupWriter.escape(html, run.text ?? "", false);
					continue;
				}
				((html..writeCharCode(60))..write(element!.tag ?? ""));
				MockupWriter.writeHtmlAttribute(html, "class", (element!.classes.length == 0) ? null : StringJoin.joinCharIEnumerable(32, element!.classes));
				MockupWriter.writeHtmlAttribute(html, "href", element!.href);
				(html..writeCharCode(62));
				if (element!.tag == "br") {
					continue;
				}
				List<MockupRun>? inner = null;
				if ((inner = element!.runs) != null) {
					MockupWriter.writeHtmlRuns(html, inner!);
				} else {
					MockupWriter.escape(html, element!.text ?? "", false);
				}
				(((((html..write("</" ?? "")))..write(element!.tag ?? "")))..writeCharCode(62));
			}
		}
	}

	static void writeHtmlAttribute(StringBuffer html, String name, String? value) {
		if (value == null) {
			return;
		}
		((((html..writeCharCode(32))..write(name ?? "")))..write("=\"" ?? ""));
		MockupWriter.escape(html, value!, true);
		(html..writeCharCode(34));
	}

	static void writeHtmlFlag(StringBuffer html, String name, String? raw, bool on) {
		if (raw != null) {
			MockupWriter.writeHtmlAttribute(html, name, raw!);
		} else if (on) {
			((html..writeCharCode(32))..write(name ?? ""));
		}
	}

	static void escape(StringBuffer html, String text, bool attribute) {
		String t20879_l = text;
		int t20880_n = t20879_l.length;
		for (int t20881_i = 0; t20881_i < t20880_n; t20881_i++) {
			int c = t20879_l.codeUnitAt(t20881_i);
			{
				if (c == 38) {
					(html..write("&amp;" ?? ""));
				} else if (c == 60) {
					(html..write("&lt;" ?? ""));
				} else if (c == 62) {
					(html..write("&gt;" ?? ""));
				} else if ((c == 34) && attribute) {
					(html..write("&quot;" ?? ""));
				} else {
					(html..writeCharCode(c));
				}
			}
		}
	}

	static void write(MockupDocument document, StringBuffer output) {
		(((output..write("mockup" ?? "")))..writeCharCode(10));
		if (document.htmlForm) {
			MockupWriter.writeHtml(output, document);
		} else {
			MockupWriter.writeBody(output, document);
		}
		if (document.preset != document.defaultPreset) {
			(output..write("preset: " ?? ""));
			MockupWriter.writeText(output, document.preset, false);
			(output..writeCharCode(10));
		}
		if ((document.canvasWidth != 800.0) || (document.canvasHeight != null)) {
			(((output..write("canvas: { width: " ?? "")))..write(MockupWriter.pixels(document.canvasWidth) ?? ""));
			double? t20882_p;
			if ((t20882_p = document.canvasHeight) != null) {
				(((output..write(", height: " ?? "")))..write(MockupWriter.pixels(t20882_p!) ?? ""));
			}
			(output..write(" }\n" ?? ""));
		}
		if (document.states.length > 0) {
			(output..write("states: [" ?? ""));
			for (int i = 0; i < document.states.length; i++) {
				(output..write(((i == 0) ? "" : ", ") ?? ""));
				MockupWriter.writeText(output, document.states[i].name, true);
			}
			(output..write("]\n" ?? ""));
		}
		if (document.data.length > 0) {
			(output..write("data:\n" ?? ""));
			List<MockupDataSet> t20883_l = document.data;
			int t20884_n = t20883_l.length;
			for (int t20885_i = 0; t20885_i < t20884_n; t20885_i++) {
				MockupDataSet set = t20883_l[t20885_i];
				{
					MockupWriter.writeSet(output, set);
				}
			}
		}
		int? t20886_p;
		if ((t20886_p = document.fillSeed) != null) {
			(output..write(((t20886_p! == 1) ? "fill: auto\n" : "fill: { seed: ${t20886_p!.toString()} }\n") ?? ""));
		}
		if (document.components.length > 0) {
			(output..write("components:\n" ?? ""));
			List<MockupComponent> t20887_l = document.components;
			int t20888_n = t20887_l.length;
			for (int t20889_i = 0; t20889_i < t20888_n; t20889_i++) {
				MockupComponent component = t20887_l[t20889_i];
				{
					MockupWriter.writeComponent(output, component, document);
				}
			}
		}
		if (document.uses.length > 0) {
			(output..write("use: [" ?? ""));
			for (int i = 0; i < document.uses.length; i++) {
				(output..write(((i == 0) ? "" : ", ") ?? ""));
				MockupWriter.writeText(output, document.uses[i].name, true);
			}
			(output..write("]\n" ?? ""));
		}
	}

	static void writeBody(StringBuffer output, MockupDocument document) {
		if (document.body.length == 0) {
			(output..write("body: []\n" ?? ""));
		} else {
			(output..write("body:\n" ?? ""));
			List<MockupElement> t20890_l = document.body;
			int t20891_n = t20890_l.length;
			for (int t20892_i = 0; t20892_i < t20891_n; t20892_i++) {
				MockupElement element = t20890_l[t20892_i];
				{
					MockupWriter.writeElement(output, element, document, "  ");
				}
			}
		}
		if (document.styleText.length > 0) {
			(output..write("style:" ?? ""));
			MockupWriter.writeBlockText(output, document.styleText, "  ");
		}
	}

	static void writeComponent(StringBuffer output, MockupComponent component, MockupDocument document) {
		(((((output..write("  " ?? "")))..write(component.name ?? "")))..write(":\n" ?? ""));
		if (component.props.length > 0) {
			(((((output..write("  " ?? "")))..write("  " ?? "")))..write("props:\n" ?? ""));
			List<MockupProp> t20893_l = component.props;
			int t20894_n = t20893_l.length;
			for (int t20895_i = 0; t20895_i < t20894_n; t20895_i++) {
				MockupProp prop = t20893_l[t20895_i];
				{
					(((((((((output..write("  " ?? "")))..write("  " ?? "")))..write("  " ?? "")))..write(prop.name ?? "")))..writeCharCode(58));
					String? value = null;
					if ((value = prop.default_) != null) {
						(output..writeCharCode(32));
						MockupWriter.writeText(output, value!, false);
					}
					(output..writeCharCode(10));
				}
			}
		}
		String? style = null;
		if (((style = component.styleText) != null) && (style!.length > 0)) {
			(((((output..write("  " ?? "")))..write("  " ?? "")))..write("style:" ?? ""));
			MockupWriter.writeBlockText(output, style!, "      ");
		}
		MockupElement? root = null;
		if ((root = component.root) != null) {
			(((((output..write("  " ?? "")))..write("  " ?? "")))..write("body:\n" ?? ""));
			MockupWriter.writeElement(output, root!, document, "      ");
		}
	}

	static void writeSet(StringBuffer output, MockupDataSet set) {
		(output..write("  " ?? ""));
		MockupWriter.writeText(output, set.name, false);
		(output..writeCharCode(58));
		int? t20900_p;
		if ((t20900_p = set.count) != null) {
			((((output..writeCharCode(32))..write(t20900_p!.toString() ?? "")))..writeCharCode(10));
			return;
		}
		MockupRow? record = null;
		if ((record = set.record) != null) {
			if (record!.values.contains(null)) {
				(output..writeCharCode(10));
				MockupWriter.writeRow(output, record!, "    ", "    ");
			} else {
				(output..writeCharCode(32));
				MockupWriter.writeRow(output, record!, "", "");
			}
			return;
		}
		if (set.rows.length == 0) {
			(output..write(" []\n" ?? ""));
			return;
		}
		(output..writeCharCode(10));
		List<MockupRow> t20902_l = set.rows;
		int t20903_n = t20902_l.length;
		for (int t20904_i = 0; t20904_i < t20903_n; t20904_i++) {
			MockupRow row = t20902_l[t20904_i];
			{
				(((((output..write("  " ?? "")))..write("  " ?? "")))..write("- " ?? ""));
				MockupWriter.writeRow(output, row, "", "      ");
			}
		}
	}

	static void writeRow(StringBuffer output, MockupRow row, String first, String indent) {
		if (row.values.contains(null)) {
			for (int i = 0; i < row.fields.length; i++) {
				(((((output..write(((i == 0) ? first : indent) ?? "")))..write(row.fields[i] ?? "")))..writeCharCode(58));
				String? value = null;
				if ((value = row.values[i]) != null) {
					(output..writeCharCode(32));
					MockupWriter.writeText(output, value!, false);
				}
				(output..writeCharCode(10));
			}
			return;
		}
		(((output..write(first ?? "")))..writeCharCode(123));
		for (int i = 0; i < row.fields.length; i++) {
			(((((output..write(((i == 0) ? " " : ", ") ?? "")))..write(row.fields[i] ?? "")))..write(": " ?? ""));
			MockupWriter.writeText(output, row.values[i]!, true);
		}
		(output..write(((row.fields.length == 0) ? "}\n" : " }\n") ?? ""));
	}

	static void writeElement(StringBuffer output, MockupElement element, MockupDocument document, String indent) {
		(((output..write(indent ?? "")))..write("- " ?? ""));
		MockupWriter.writeKey(output, element);
		(output..writeCharCode(58));
		if (element.tag == "slot") {
			String? slot = null;
			(output..write(((((slot = element.slot) != null) && (slot!.length > 0)) ? " ${slot!}\n" : "\n") ?? ""));
			return;
		}
		int attributes = MockupWriter.attributeCount(element);
		List<MockupRun>? runs = null;
		if ((((runs = element.runs) != null) && (attributes == 1)) && MockupWriter.readsAsRuns(element.tag, runs!)) {
			(output..writeCharCode(10));
			MockupWriter.writeRuns(output, runs!, "${indent}    ");
			return;
		}
		if ((element.children.length == 0) && (element.runs == null)) {
			if (attributes == 0) {
				(output..writeCharCode(10));
			} else {
				String? lines = null;
				if (((attributes == 1) && ((lines = element.text) != null)) && lines!.contains(String.fromCharCode(10))) {
					MockupWriter.writeBlockText(output, lines!, "${indent}    ");
				} else {
					MockupRawAttribute? text = null;
					String? scalar = null;
					List<MockupRawAttribute>? t20910_p = null;
					if ((attributes == 1) && ((scalar = element.text ?? (((element.tag == "icon") ? element.name : null) ?? ((((t20910_p = element.props) != null) && ((t20910_p!.length == 1) && (((text = t20910_p![0]) != null) && (text!.name == "text")))) ? text!.text : null))) != null)) {
						(output..writeCharCode(32));
						MockupWriter.writeText(output, scalar!, false);
						(output..writeCharCode(10));
					} else {
						(output..write(" { " ?? ""));
						MockupWriter.writeAttributes(output, element, document, true, "");
						(output..write(" }\n" ?? ""));
					}
				}
			}
			return;
		}
		(output..writeCharCode(10));
		String inner = "${indent}    ";
		if (element.runs != null) {
			MockupWriter.writeAttributes(output, element, document, false, inner);
			return;
		}
		if ((attributes > 0) || MockupWriter.takesRuns(element.tag)) {
			MockupWriter.writeAttributes(output, element, document, false, inner);
			(((output..write(inner ?? "")))..write("children:\n" ?? ""));
			inner = "${inner}  ";
		}
		List<MockupElement> t20914_l = element.children;
		int t20915_n = t20914_l.length;
		for (int t20916_i = 0; t20916_i < t20915_n; t20916_i++) {
			MockupElement child = t20914_l[t20916_i];
			{
				MockupWriter.writeElement(output, child, document, inner);
			}
		}
	}

	static void writeKey(StringBuffer output, MockupElement element) {
		if (((element.tag != "div") || (element.id != null)) || (element.classes.length == 0)) {
			(output..write(element.tag ?? ""));
		}
		String? id = null;
		if ((id = element.id) != null) {
			((output..writeCharCode(35))..write(id! ?? ""));
		}
		List<String> t20918_l = element.classes;
		int t20919_n = t20918_l.length;
		for (int t20920_i = 0; t20920_i < t20919_n; t20920_i++) {
			String name = t20918_l[t20920_i];
			{
				((output..writeCharCode(46))..write(name ?? ""));
			}
		}
	}

	static int attributeCount(MockupElement element) {
		int count = 0;
		count += ((element.text == null) && (element.runs == null)) ? 0 : 1;
		count += (element.styleText == null) ? 0 : 1;
		count += (element.in_ == null) ? 0 : 1;
		count += (element.columnSpan == null) ? 0 : 1;
		count += (element.value == null) ? 0 : 1;
		count += (element.placeholder == null) ? 0 : 1;
		count += (element.type == null) ? 0 : 1;
		count += element.checked_ ? 1 : 0;
		count += element.selected ? 1 : 0;
		count += (element.max == null) ? 0 : 1;
		count += element.open ? 1 : 0;
		count += (element.name == null) ? 0 : 1;
		count += (element.alt == null) ? 0 : 1;
		count += (element.href == null) ? 0 : 1;
		count += (element.each == null) ? 0 : 1;
		count += (element.if_ == null) ? 0 : 1;
		count += (element.raw == null) ? 0 : element.raw!.length;
		count += (element.props == null) ? 0 : element.props!.length;
		count += (element.slot == null) ? 0 : 1;
		return count;
	}

	static void writeAttributes(StringBuffer output, MockupElement element, MockupDocument document, bool flow, String indent) {
		List<bool> first = List<bool>.filled(1, false);
		first[0] = true;
		List<MockupRun>? runs = null;
		if ((runs = element.runs) != null) {
			(((output..write(indent ?? "")))..write("text:\n" ?? ""));
			MockupWriter.writeRuns(output, runs!, "${indent}  ");
			first[0] = false;
		}
		MockupWriter.writeAttribute(output, "text", element.text, flow, indent, first);
		List<MockupRawAttribute> t20922_l = element.props ?? (<MockupRawAttribute>[]);
		int t20923_n = t20922_l.length;
		for (int t20924_i = 0; t20924_i < t20923_n; t20924_i++) {
			MockupRawAttribute prop = t20922_l[t20924_i];
			{
				MockupWriter.writeAttribute(output, prop.name, prop.text, flow, indent, first);
			}
		}
		MockupWriter.writeAttribute(output, "style", MockupWriter.rawOr(element, "style", element.styleText), flow, indent, first);
		MockupWriter.writeAttribute(output, "class", MockupWriter.rawOr(element, "class", null), flow, indent, first);
		MockupWriter.writeAttribute(output, "in", MockupWriter.rawOr(element, "in", null), flow, indent, first);
		List<String>? states = null;
		if ((states = element.in_) != null) {
			MockupWriter.key(output, "in", flow, indent, first);
			if (states!.length == 1) {
				MockupWriter.writeText(output, MockupWriter.stateName(document, states![0]), flow);
			} else {
				(output..writeCharCode(91));
				for (int i = 0; i < states!.length; i++) {
					(output..write(((i == 0) ? "" : ", ") ?? ""));
					MockupWriter.writeText(output, MockupWriter.stateName(document, states![i]), true);
				}
				(output..writeCharCode(93));
			}
			(output..write((flow ? "" : "\n") ?? ""));
		}
		MockupWriter.writeAttribute(output, "each", element.each, flow, indent, first);
		MockupWriter.writeAttribute(output, "if", element.if_, flow, indent, first);
		MockupWriter.writeAttribute(output, "slot", element.slot, flow, indent, first);
		MockupWriter.writeAttribute(output, "colspan", MockupWriter.rawOr(element, "colspan", (element.columnSpan == null) ? null : element.columnSpan!.toString()), flow, indent, first);
		MockupWriter.writeAttribute(output, "value", MockupWriter.rawOr(element, "value", element.value), flow, indent, first);
		MockupWriter.writeAttribute(output, "placeholder", element.placeholder, flow, indent, first);
		MockupWriter.writeAttribute(output, "type", MockupWriter.rawOr(element, "type", element.type), flow, indent, first);
		MockupWriter.writeAttribute(output, "checked", MockupWriter.rawOr(element, "checked", element.checked_ ? "true" : null), flow, indent, first);
		MockupWriter.writeAttribute(output, "selected", MockupWriter.rawOr(element, "selected", element.selected ? "true" : null), flow, indent, first);
		MockupWriter.writeAttribute(output, "max", MockupWriter.rawOr(element, "max", element.max), flow, indent, first);
		MockupWriter.writeAttribute(output, "open", MockupWriter.rawOr(element, "open", element.open ? "true" : null), flow, indent, first);
		MockupWriter.writeAttribute(output, "name", element.name, flow, indent, first);
		MockupWriter.writeAttribute(output, "alt", element.alt, flow, indent, first);
		MockupWriter.writeAttribute(output, "href", element.href, flow, indent, first);
	}

	static String? rawOr(MockupElement element, String name, String? value) {
		List<MockupRawAttribute>? raw = null;
		if ((raw = element.raw) != null) {
			List<MockupRawAttribute> t20927_l = raw!;
			int t20928_n = t20927_l.length;
			for (int t20929_i = 0; t20929_i < t20928_n; t20929_i++) {
				MockupRawAttribute attribute = t20927_l[t20929_i];
				{
					if (attribute.name == name) {
						return attribute.text;
					}
				}
			}
		}
		return value;
	}

	static bool readsAsRuns(String tag, List<MockupRun> runs) {
		if (MockupWriter.takesRuns(tag)) {
			return true;
		}
		List<MockupRun> t20930_l = runs;
		int t20931_n = t20930_l.length;
		for (int t20932_i = 0; t20932_i < t20931_n; t20932_i++) {
			MockupRun run = t20930_l[t20932_i];
			{
				if (run.element == null) {
					return true;
				}
			}
		}
		return false;
	}

	static bool takesRuns(String tag) {
		return ((((((tag == "p") || (tag == "h1")) || (tag == "h2")) || (tag == "h3")) || (tag == "h4")) || (tag == "h5")) || (tag == "h6");
	}

	static void writeRuns(StringBuffer output, List<MockupRun> runs, String indent) {
		List<MockupRun> t20933_l = runs;
		int t20934_n = t20933_l.length;
		for (int t20935_i = 0; t20935_i < t20934_n; t20935_i++) {
			MockupRun run = t20933_l[t20935_i];
			{
				(((output..write(indent ?? "")))..write("- " ?? ""));
				MockupElement? element = null;
				if ((element = run.element) == null) {
					MockupWriter.writeText(output, run.text ?? "", false);
					(output..writeCharCode(10));
					continue;
				}
				MockupWriter.writeKey(output, element!);
				(output..writeCharCode(58));
				List<MockupRun>? inner = null;
				if ((inner = element!.runs) != null) {
					(output..writeCharCode(10));
					if (element!.href == null) {
						MockupWriter.writeRuns(output, inner!, "${indent}    ");
						continue;
					}
					(((((((output..write(indent ?? "")))..write("  " ?? "")))..write("  " ?? "")))..write("text:\n" ?? ""));
					MockupWriter.writeRuns(output, inner!, "${indent}      ");
					(((((((output..write(indent ?? "")))..write("  " ?? "")))..write("  " ?? "")))..write("href: " ?? ""));
					MockupWriter.writeText(output, element!.href!, false);
					(output..writeCharCode(10));
					continue;
				}
				if (element!.href != null) {
					List<bool> first = List<bool>.filled(1, false);
					first[0] = true;
					(output..write(" { " ?? ""));
					MockupWriter.writeAttribute(output, "text", element!.text, true, "", first);
					MockupWriter.writeAttribute(output, "href", element!.href!, true, "", first);
					(output..write(" }\n" ?? ""));
					continue;
				}
				String? text = null;
				if ((text = element!.text) != null) {
					(output..writeCharCode(32));
					MockupWriter.writeText(output, text!, false);
				}
				(output..writeCharCode(10));
			}
		}
	}

	static void writeAttribute(StringBuffer output, String name, String? value, bool flow, String indent, List<bool> first) {
		if (value == null) {
			return;
		}
		MockupWriter.key(output, name, flow, indent, first);
		MockupWriter.writeText(output, value!, flow);
		(output..write((flow ? "" : "\n") ?? ""));
	}

	static void key(StringBuffer output, String name, bool flow, String indent, List<bool> first) {
		(((((output..write((flow ? (first[0] ? "" : ", ") : indent) ?? "")))..write(name ?? "")))..write(": " ?? ""));
		first[0] = false;
	}

	static String stateName(MockupDocument document, String slug) {
		List<MockupState> t20939_l = document.states;
		int t20940_n = t20939_l.length;
		for (int t20941_i = 0; t20941_i < t20940_n; t20941_i++) {
			MockupState state = t20939_l[t20941_i];
			{
				if (state.slug == slug) {
					return state.name;
				}
			}
		}
		throw ArgumentError("ArgumentException");
	}

	static void writeText(StringBuffer output, String text, bool flow) {
		if (MockupWriter.isPlain(chars(text), 0, text.length, flow)) {
			(output..write(text ?? ""));
		} else {
			PreambleWriter.writeQuoted(output, text, false);
		}
	}

	static bool isPlain(Uint16List text_a, int text_o, int text_n, bool flow) {
		int t20942_p = 0;
		if (((text_n == 0) || (((t20942_p = text_a[text_o + (text_n - 1)]) == 32) || (t20942_p == 58))) || (CharSpan.indexOf(text_a, text_o, text_n, chars("%%{"), 0, 3) >= 0)) {
			return false;
		}
		int t20943_s = text_a[text_o];
		if (((((((((((((((((t20943_s == 32) || (t20943_s == 44)) || (t20943_s == 91)) || (t20943_s == 93)) || (t20943_s == 123)) || (t20943_s == 125)) || (t20943_s == 35)) || (t20943_s == 38)) || (t20943_s == 42)) || (t20943_s == 33)) || (t20943_s == 124)) || (t20943_s == 62)) || (t20943_s == 39)) || (t20943_s == 34)) || (t20943_s == 37)) || (t20943_s == 64)) || (t20943_s == 96)) {
			return false;
		} else if ((((t20943_s == 45) || (t20943_s == 63)) || (t20943_s == 58)) && ((text_n == 1) || (text_a[text_o + 1] == 32))) {
			return false;
		}
		for (int i = 0; i < text_n; i++) {
			int c = text_a[text_o + i];
			if (((PreambleWriter.needsEscape(c, false) || ((c == 58) && (text_a[text_o + (i + 1)] == 32))) || (((c == 35) && (i > 0)) && (text_a[text_o + (i - 1)] == 32))) || (flow && (((((c == 44) || (c == 91)) || (c == 93)) || (c == 123)) || (c == 125)))) {
				return false;
			}
		}
		return true;
	}

	static void writeBlockText(StringBuffer output, String text, String indent) {
		int end = text.length;
		while ((end > 0) && (text.codeUnitAt(end - 1) == 10)) {
			end--;
		}
		Uint16List body_a = chars(text);
		int body_o = 0;
		int body_n = end;
		if (!MockupWriter.isBlockSafe(body_a, body_o, body_n)) {
			(output..writeCharCode(32));
			PreambleWriter.writeQuoted(output, text, false);
			(output..writeCharCode(10));
			return;
		}
		int breaks = text.length - end;
		(output..write(((breaks == 0) ? " |-\n" : ((breaks == 1) ? " |\n" : " |+\n")) ?? ""));
		Uint16List t20944_a = body_a;
		int t20945_o = body_o;
		int t20946_n = body_n;
		int t20947_c = 10;
		int t20948_s = 0;
		int t20949_e = CharSpan.splitEnd(t20944_a, t20945_o, t20946_n, t20948_s, t20947_c);
		for (; t20948_s <= t20946_n; t20948_s = t20949_e + 1, t20949_e = CharSpan.splitEnd(t20944_a, t20945_o, t20946_n, t20948_s, t20947_c)) {
			{
				Uint16List line_a = body_a;
				int line_o = body_o + t20948_s;
				int line_n = t20949_e - t20948_s;
				if (line_n > 0) {
					(((output..write(indent ?? "")))..write((String.fromCharCodes(line_a, line_o, line_o + line_n)) ?? ""));
				}
				(output..writeCharCode(10));
			}
		}
		StringBuilderAppend.append(output, 10, (breaks > 1) ? (breaks - 1) : 0);
	}

	static bool isBlockSafe(Uint16List body_a, int body_o, int body_n) {
		int t20950_p = 0;
		if (((body_n == 0) || (((t20950_p = body_a[body_o]) == 32) || (t20950_p == 10))) || (CharSpan.indexOf(body_a, body_o, body_n, chars("%%{"), 0, 3) >= 0)) {
			return false;
		}
		Uint16List t20951_a = body_a;
		int t20952_o = body_o;
		int t20953_n = body_n;
		for (int t20954_i = 0; t20954_i < t20953_n; t20954_i++) {
			int c = t20951_a[t20952_o + t20954_i];
			{
				if ((!((c == 10) || (c == 9))) && PreambleWriter.needsEscape(c, false)) {
					return false;
				}
			}
		}
		Uint16List t20955_a = body_a;
		int t20956_o = body_o;
		int t20957_n = body_n;
		int t20958_c = 10;
		int t20959_s = 0;
		int t20960_e = CharSpan.splitEnd(t20955_a, t20956_o, t20957_n, t20959_s, t20958_c);
		for (; t20959_s <= t20957_n; t20959_s = t20960_e + 1, t20960_e = CharSpan.splitEnd(t20955_a, t20956_o, t20957_n, t20959_s, t20958_c)) {
			{
				Uint16List line_a = body_a;
				int line_o = body_o + t20959_s;
				int line_n = t20960_e - t20959_s;
				if ((line_n > 0) && (CharSpan.indexOfAnyExceptCharSpanChar(line_a, line_o, line_n, 32) < 0)) {
					return false;
				}
			}
		}
		return true;
	}

	static String pixels(double value) {
		String text = DoubleToString.format(value);
		int e = text.indexOf(String.fromCharCode(69));
		if (e < 0) {
			return text;
		}
		String digits = StringReplace.replaceStringStringString(text.substring(0, e), ".", "");
		int exponent = IntParse.parseCharSpanInt(chars(text), e + 1, text.length - (e + 1), 4);
		return (exponent < 0) ? "0.${StringRepeat.repeat(48, (-exponent) - 1)}${digits}" : "${digits}${StringRepeat.repeat(48, exponent - (digits.length - 1))}";
	}
}
