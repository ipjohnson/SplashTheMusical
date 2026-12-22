// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class MockupWriter {

	static void write(MockupDocument document, StringBuffer output) {
		(((output..write("mockup" ?? "")))..writeCharCode(10));
		if (document.body.length == 0) {
			(output..write("body: []\n" ?? ""));
		} else {
			(output..write("body:\n" ?? ""));
			List<MockupElement> t20132_l = document.body;
			int t20133_n = t20132_l.length;
			for (int t20134_i = 0; t20134_i < t20133_n; t20134_i++) {
				MockupElement element = t20132_l[t20134_i];
				{
					MockupWriter.writeElement(output, element, document, "  ");
				}
			}
		}
		if (document.styleText.length > 0) {
			(output..write("style:" ?? ""));
			MockupWriter.writeBlockText(output, document.styleText, "  ");
		}
		if (document.preset != "wireframe") {
			(output..write("preset: " ?? ""));
			MockupWriter.writeText(output, document.preset, false);
			(output..writeCharCode(10));
		}
		if ((document.canvasWidth != 800.0) || (document.canvasHeight != null)) {
			(((output..write("canvas: { width: " ?? "")))..write(MockupWriter.pixels(document.canvasWidth) ?? ""));
			double? t20135_p;
			if ((t20135_p = document.canvasHeight) != null) {
				(((output..write(", height: " ?? "")))..write(MockupWriter.pixels(t20135_p!) ?? ""));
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
			List<MockupDataSet> t20136_l = document.data;
			int t20137_n = t20136_l.length;
			for (int t20138_i = 0; t20138_i < t20137_n; t20138_i++) {
				MockupDataSet set = t20136_l[t20138_i];
				{
					MockupWriter.writeSet(output, set);
				}
			}
		}
		int? t20139_p;
		if ((t20139_p = document.fillSeed) != null) {
			(output..write(((t20139_p! == 1) ? "fill: auto\n" : "fill: { seed: ${t20139_p!.toString()} }\n") ?? ""));
		}
		if (document.components.length > 0) {
			(output..write("components:\n" ?? ""));
			List<MockupComponent> t20140_l = document.components;
			int t20141_n = t20140_l.length;
			for (int t20142_i = 0; t20142_i < t20141_n; t20142_i++) {
				MockupComponent component = t20140_l[t20142_i];
				{
					MockupWriter.writeComponent(output, component, document);
				}
			}
		}
	}

	static void writeComponent(StringBuffer output, MockupComponent component, MockupDocument document) {
		(((((output..write("  " ?? "")))..write(component.name ?? "")))..write(":\n" ?? ""));
		if (component.props.length > 0) {
			(((((output..write("  " ?? "")))..write("  " ?? "")))..write("props:\n" ?? ""));
			List<MockupProp> t20143_l = component.props;
			int t20144_n = t20143_l.length;
			for (int t20145_i = 0; t20145_i < t20144_n; t20145_i++) {
				MockupProp prop = t20143_l[t20145_i];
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
		int? t20148_p;
		if ((t20148_p = set.count) != null) {
			((((output..writeCharCode(32))..write(t20148_p!.toString() ?? "")))..writeCharCode(10));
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
		List<MockupRow> t20150_l = set.rows;
		int t20151_n = t20150_l.length;
		for (int t20152_i = 0; t20152_i < t20151_n; t20152_i++) {
			MockupRow row = t20150_l[t20152_i];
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
					List<MockupRawAttribute>? t20158_p = null;
					if ((attributes == 1) && ((scalar = element.text ?? (((element.tag == "icon") ? element.name : null) ?? ((((t20158_p = element.props) != null) && ((t20158_p!.length == 1) && (((text = t20158_p![0]) != null) && (text!.name == "text")))) ? text!.text : null))) != null)) {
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
		List<MockupElement> t20162_l = element.children;
		int t20163_n = t20162_l.length;
		for (int t20164_i = 0; t20164_i < t20163_n; t20164_i++) {
			MockupElement child = t20162_l[t20164_i];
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
		List<String> t20166_l = element.classes;
		int t20167_n = t20166_l.length;
		for (int t20168_i = 0; t20168_i < t20167_n; t20168_i++) {
			String name = t20166_l[t20168_i];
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
		List<MockupRawAttribute> t20170_l = element.props ?? (<MockupRawAttribute>[]);
		int t20171_n = t20170_l.length;
		for (int t20172_i = 0; t20172_i < t20171_n; t20172_i++) {
			MockupRawAttribute prop = t20170_l[t20172_i];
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
			List<MockupRawAttribute> t20175_l = raw!;
			int t20176_n = t20175_l.length;
			for (int t20177_i = 0; t20177_i < t20176_n; t20177_i++) {
				MockupRawAttribute attribute = t20175_l[t20177_i];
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
		List<MockupRun> t20178_l = runs;
		int t20179_n = t20178_l.length;
		for (int t20180_i = 0; t20180_i < t20179_n; t20180_i++) {
			MockupRun run = t20178_l[t20180_i];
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
		List<MockupRun> t20181_l = runs;
		int t20182_n = t20181_l.length;
		for (int t20183_i = 0; t20183_i < t20182_n; t20183_i++) {
			MockupRun run = t20181_l[t20183_i];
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
		List<MockupState> t20187_l = document.states;
		int t20188_n = t20187_l.length;
		for (int t20189_i = 0; t20189_i < t20188_n; t20189_i++) {
			MockupState state = t20187_l[t20189_i];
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
		int t20190_p = 0;
		if (((text_n == 0) || (((t20190_p = text_a[text_o + (text_n - 1)]) == 32) || (t20190_p == 58))) || (CharSpan.indexOf(text_a, text_o, text_n, chars("%%{"), 0, 3) >= 0)) {
			return false;
		}
		int t20191_s = text_a[text_o];
		if (((((((((((((((((t20191_s == 32) || (t20191_s == 44)) || (t20191_s == 91)) || (t20191_s == 93)) || (t20191_s == 123)) || (t20191_s == 125)) || (t20191_s == 35)) || (t20191_s == 38)) || (t20191_s == 42)) || (t20191_s == 33)) || (t20191_s == 124)) || (t20191_s == 62)) || (t20191_s == 39)) || (t20191_s == 34)) || (t20191_s == 37)) || (t20191_s == 64)) || (t20191_s == 96)) {
			return false;
		} else if ((((t20191_s == 45) || (t20191_s == 63)) || (t20191_s == 58)) && ((text_n == 1) || (text_a[text_o + 1] == 32))) {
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
		Uint16List t20192_a = body_a;
		int t20193_o = body_o;
		int t20194_n = body_n;
		int t20195_c = 10;
		int t20196_s = 0;
		int t20197_e = CharSpan.splitEnd(t20192_a, t20193_o, t20194_n, t20196_s, t20195_c);
		for (; t20196_s <= t20194_n; t20196_s = t20197_e + 1, t20197_e = CharSpan.splitEnd(t20192_a, t20193_o, t20194_n, t20196_s, t20195_c)) {
			{
				Uint16List line_a = body_a;
				int line_o = body_o + t20196_s;
				int line_n = t20197_e - t20196_s;
				if (line_n > 0) {
					(((output..write(indent ?? "")))..write((String.fromCharCodes(line_a, line_o, line_o + line_n)) ?? ""));
				}
				(output..writeCharCode(10));
			}
		}
		StringBuilderAppend.append(output, 10, (breaks > 1) ? (breaks - 1) : 0);
	}

	static bool isBlockSafe(Uint16List body_a, int body_o, int body_n) {
		int t20198_p = 0;
		if (((body_n == 0) || (((t20198_p = body_a[body_o]) == 32) || (t20198_p == 10))) || (CharSpan.indexOf(body_a, body_o, body_n, chars("%%{"), 0, 3) >= 0)) {
			return false;
		}
		Uint16List t20199_a = body_a;
		int t20200_o = body_o;
		int t20201_n = body_n;
		for (int t20202_i = 0; t20202_i < t20201_n; t20202_i++) {
			int c = t20199_a[t20200_o + t20202_i];
			{
				if ((!((c == 10) || (c == 9))) && PreambleWriter.needsEscape(c, false)) {
					return false;
				}
			}
		}
		Uint16List t20203_a = body_a;
		int t20204_o = body_o;
		int t20205_n = body_n;
		int t20206_c = 10;
		int t20207_s = 0;
		int t20208_e = CharSpan.splitEnd(t20203_a, t20204_o, t20205_n, t20207_s, t20206_c);
		for (; t20207_s <= t20205_n; t20207_s = t20208_e + 1, t20208_e = CharSpan.splitEnd(t20203_a, t20204_o, t20205_n, t20207_s, t20206_c)) {
			{
				Uint16List line_a = body_a;
				int line_o = body_o + t20207_s;
				int line_n = t20208_e - t20207_s;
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
