// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class PreambleParser {
	static const String Fence = "---";

	static bool tryParse(Uint16List source_a, int source_o, int source_n, MermaidDocument document, List<MermaidDiagnostic> diagnostics, ResourceLimits limits, Int32List bodyStart, Checkpoint checkpoint) {
		bodyStart[0] = 0;
		checkpoint.check(0, 0);
		SourceCursor cursor = SourceCursor.ofCharSpan(source_a, source_o, source_n);
		Int32List indentLength = Int32List(1);
		Int32List yamlStart = Int32List(1);
		Int32List yamlEnd = Int32List(1);
		Int32List length = Int32List(1);
		if (PreambleParser.matchFrontMatter(source_a, source_o, source_n, indentLength, yamlStart, yamlEnd, length)) {
			cursor.advance(yamlStart[0]);
			if (!PreambleParser.readFrontMatter(source_a, source_o + yamlStart[0], yamlEnd[0] - yamlStart[0], source_a, source_o, indentLength[0], document, diagnostics, limits, cursor.line, checkpoint)) {
				return false;
			}
			cursor.advance(length[0] - yamlStart[0]);
		}
		bodyStart[0] = PreambleParser.skipToBody(cursor, document, diagnostics, limits, checkpoint);
		PreambleParser.readDirectives(cursor, document, diagnostics, limits, checkpoint);
		return true;
	}

	static bool matchFrontMatter(Uint16List text_a, int text_o, int text_n, Int32List indentLength, Int32List bodyStart, Int32List bodyEnd, Int32List length) {
		bodyStart[0] = bodyEnd[0] = length[0] = 0;
		indentLength[0] = 0;
		while (((indentLength[0] < text_n) && PreambleParser.isSpace(text_a[text_o + indentLength[0]])) && (!PreambleParser.isLineBreak(text_a[text_o + indentLength[0]]))) {
			indentLength[0]++;
		}
		if (!CharSpan.startsWithCharSpanCharSpan(text_a, text_o + indentLength[0], text_n - indentLength[0], chars("---"), 0, 3)) {
			return false;
		}
		int firstOpening = -1;
		int openingRunEnd = indentLength[0] + "---".length;
		for (; (openingRunEnd < text_n) && PreambleParser.isSpace(text_a[text_o + openingRunEnd]); openingRunEnd++) {
			if ((firstOpening < 0) && PreambleParser.isLineBreak(text_a[text_o + openingRunEnd])) {
				firstOpening = openingRunEnd;
			}
		}
		if (firstOpening < 0) {
			return false;
		}
		Uint16List indent_a = text_a;
		int indent_o = text_o;
		int indent_n = indentLength[0];
		int lastClosing = -1;
		for (int i = PreambleParser.nextLineBreak(text_a, text_o, text_n, firstOpening + 1); i >= 0; i = PreambleParser.nextLineBreak(text_a, text_o, text_n, i + 1)) {
			if (PreambleParser.closingEnd(text_a, text_o, text_n, i, indent_a, indent_o, indent_n) >= 0) {
				lastClosing = i;
			}
		}
		if (lastClosing < 0) {
			return false;
		}
		int opening = firstOpening;
		for (int i = firstOpening; (i < openingRunEnd) && (i < lastClosing); i++) {
			if (PreambleParser.isLineBreak(text_a[text_o + i])) {
				opening = i;
			}
		}
		bodyStart[0] = opening + 1;
		for (int i = PreambleParser.nextLineBreak(text_a, text_o, text_n, bodyStart[0]); (i >= 0) && (i <= lastClosing); i = PreambleParser.nextLineBreak(text_a, text_o, text_n, i + 1)) {
			int end = PreambleParser.closingEnd(text_a, text_o, text_n, i, indent_a, indent_o, indent_n);
			if (end >= 0) {
				bodyEnd[0] = i;
				length[0] = end + 1;
				return true;
			}
		}
		return false;
	}

	static int nextLineBreak(Uint16List text_a, int text_o, int text_n, int from) {
		int found = (from < text_n) ? CharSpan.indexOfAnyCharSpanCharChar(text_a, text_o + from, text_n - from, 13, 10) : (-1);
		return (found < 0) ? (-1) : (from + found);
	}

	static int closingEnd(Uint16List text_a, int text_o, int text_n, int at, Uint16List indent_a, int indent_o, int indent_n) {
		if (((!PreambleParser.isLineBreak(text_a[text_o + at])) || (!CharSpan.startsWithCharSpanCharSpan(text_a, text_o + (at + 1), text_n - (at + 1), indent_a, indent_o, indent_n))) || (!CharSpan.startsWithCharSpanCharSpan(text_a, text_o + ((at + 1) + indent_n), text_n - ((at + 1) + indent_n), chars("---"), 0, 3))) {
			return -1;
		}
		int last = -1;
		for (int i = ((at + 1) + indent_n) + "---".length; (i < text_n) && PreambleParser.isSpace(text_a[text_o + i]); i++) {
			if (PreambleParser.isLineBreak(text_a[text_o + i])) {
				last = i;
			}
		}
		return last;
	}

	static bool readFrontMatter(Uint16List yaml_a, int yaml_o, int yaml_n, Uint16List indent_a, int indent_o, int indent_n, MermaidDocument document, List<MermaidDiagnostic> diagnostics, ResourceLimits limits, int firstLine, Checkpoint checkpoint) {
		MermaidValue? t21194_c;
		if (indent_n == 0) {
			t21194_c = YamlReader.read(yaml_a, yaml_o, yaml_n, diagnostics, limits, firstLine, 1, checkpoint, null, false, null);
		} else {
			Uint16List t21193_a = chars(PreambleParser.unindent(yaml_a, yaml_o, yaml_n, indent_a, indent_o, indent_n));
			t21194_c = YamlReader.read(t21193_a, 0, t21193_a.length, diagnostics, limits, firstLine, 1, checkpoint, null, false, null);
		}
		MermaidValue? value = t21194_c;
		if (value == null) {
			return false;
		}
		if (value!.kind != 5) {
			return true;
		}
		document.displayMode = PreambleParser.stringIfTruthy(value!.getItem("displayMode"));
		document.title = PreambleParser.stringIfTruthy(value!.getItem("title"));
		MermaidValue? animation = null;
		if (((animation = value!.getItem("animation")) != null) && (!(animation!.kind == 0))) {
			document.frontMatterAnimation = animation!;
		}
		MermaidValue? config = value!.getItem("config");
		if ((config != null) && PreambleParser.isTruthy(config!)) {
			if (config!.kind == 5) {
				document.frontMatterConfig = config!;
			} else {
				YamlSpan place = PreambleParser.configPlace(yaml_a, yaml_o, yaml_n, indent_a, indent_o, indent_n, limits, firstLine, checkpoint);
				MermaidDiagnostic t21197_new = MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(1, "The front matter config is ignored because it is a ${EnumText.name(config!.kind, Int32List.fromList([0, 1, 2, 3, 4, 5]), <String?>["Null", "Boolean", "Number", "String", "Sequence", "Mapping"])}, not a mapping.", place.line, place.column);
				t21197_new.length = place.length;
				diagnostics.add(t21197_new);
			}
		}
		return true;
	}

	static YamlSpan configPlace(Uint16List yaml_a, int yaml_o, int yaml_n, Uint16List indent_a, int indent_o, int indent_n, ResourceLimits limits, int firstLine, Checkpoint checkpoint) {
		YamlSpans spans = YamlSpans(indent_n);
		MermaidValue? t21199_c;
		if (indent_n == 0) {
			t21199_c = YamlReader.read(yaml_a, yaml_o, yaml_n, <MermaidDiagnostic>[], limits, firstLine, 1, checkpoint, spans, false, null);
		} else {
			Uint16List t21198_a = chars(PreambleParser.unindent(yaml_a, yaml_o, yaml_n, indent_a, indent_o, indent_n));
			t21199_c = YamlReader.read(t21198_a, 0, t21198_a.length, <MermaidDiagnostic>[], limits, firstLine, 1, checkpoint, spans, false, null);
		}
		MermaidValue? root = t21199_c;
		int index = ((root != null) && (root!.kind == 5)) ? root!.indexOfKey("config") : (-1);
		YamlSpan place = (index < 0) ? (YamlSpan()) : spans.value(root!, index);
		return (place.line > 0) ? place : (YamlSpan.ofIntIntInt(firstLine, 1, 0));
	}

	static (MermaidValue, YamlSpan, YamlSpans)? readAnimation(Uint16List source_a, int source_o, int source_n, ResourceLimits limits, Checkpoint checkpoint) {
		PreambleParserFrontMatterSpans? front = null;
		if ((front = PreambleParser.readWithSpans(source_a, source_o, source_n, limits, checkpoint)) == null) {
			return null;
		}
		int index = front!.root.indexOfKey("animation");
		return (index < 0) ? null : (front!.root.entryAt(index).$2, front!.spans.value(front!.root, index), front!.spans);
	}

	static String replaceAnimation(Uint16List source_a, int source_o, int source_n, MermaidValue block, ResourceLimits limits, Checkpoint checkpoint) {
		PreambleParserFrontMatterSpans? front = null;
		if ((front = PreambleParser.readWithSpans(source_a, source_o, source_n, limits, checkpoint)) == null) {
			return String.fromCharCodes(source_a, source_o, source_o + source_n);
		}
		MermaidValue root = front!.root;
		YamlSpans spans = front!.spans;
		int indentLength = front!.indentLength;
		int yamlStart = front!.yamlStart;
		int yamlEnd = front!.yamlEnd;
		int index = root.indexOfKey("animation");
		if (index < 0) {
			return String.fromCharCodes(source_a, source_o, source_o + source_n);
		}
		String indent = String.fromCharCodes(source_a, source_o, source_o + indentLength);
		StringBuffer entry = StringBuffer();
		PreambleWriter.writeAnimation(entry, block);
		YamlSpan key = spans.key(root, index);
		bool last = (index + 1) == root.entries.length;
		YamlSpan next = last ? (YamlSpan()) : spans.key(root, index + 1);
		if ((key.column == (indentLength + 1)) && (last || ((next.line > key.line) && (next.column == (indentLength + 1))))) {
			int start = PreambleParser.lineStart(source_a, source_o, source_n, key.line);
			int end = last ? (yamlEnd + 1) : PreambleParser.lineStart(source_a, source_o, source_n, next.line);
			end = PreambleParser.keepTrailingLines(source_a, source_o, source_n, start, end);
			return "${String.fromCharCodes(source_a, source_o, source_o + start)}${PreambleParser.indented(entry, indent)}${String.fromCharCodes(source_a, source_o + end, (source_o + end) + (source_n - end))}";
		}
		StringBuffer yaml = StringBuffer();
		for (int i = 0; i < root.entries.length; i++) {
			(String, MermaidValue) pair = root.entryAt(i);
			String name = pair.$1;
			MermaidValue value = pair.$2;
			if (i == index) {
				(yaml..write(entry ?? ""));
			} else {
				PreambleWriter.writeEntry(yaml, name, value);
			}
		}
		return "${String.fromCharCodes(source_a, source_o, source_o + yamlStart)}${PreambleParser.indented(yaml, indent)}${String.fromCharCodes(source_a, source_o + (yamlEnd + 1), (source_o + (yamlEnd + 1)) + (source_n - (yamlEnd + 1)))}";
	}

	static PreambleParserFrontMatterSpans? readWithSpans(Uint16List source_a, int source_o, int source_n, ResourceLimits limits, Checkpoint checkpoint) {
		Int32List indentLength = Int32List(1);
		Int32List yamlStart = Int32List(1);
		Int32List yamlEnd = Int32List(1);
		if (!PreambleParser.matchFrontMatter(source_a, source_o, source_n, indentLength, yamlStart, yamlEnd, Int32List(1))) {
			return null;
		}
		SourceCursor cursor = SourceCursor.ofCharSpan(source_a, source_o, source_n);
		cursor.advance(yamlStart[0]);
		YamlSpans spans = YamlSpans(indentLength[0]);
		Uint16List yaml_a = source_a;
		int yaml_o = source_o + yamlStart[0];
		int yaml_n = yamlEnd[0] - yamlStart[0];
		MermaidValue? t21204_c;
		if (indentLength[0] == 0) {
			t21204_c = YamlReader.read(yaml_a, yaml_o, yaml_n, <MermaidDiagnostic>[], limits, cursor.line, 1, checkpoint, spans, false, null);
		} else {
			Uint16List t21203_a = chars(PreambleParser.unindent(yaml_a, yaml_o, yaml_n, source_a, source_o, indentLength[0]));
			t21204_c = YamlReader.read(t21203_a, 0, t21203_a.length, <MermaidDiagnostic>[], limits, cursor.line, 1, checkpoint, spans, false, null);
		}
		MermaidValue? root = t21204_c;
		return ((root != null) && (root!.kind == 5)) ? (PreambleParserFrontMatterSpans(root!, spans, indentLength[0], yamlStart[0], yamlEnd[0])) : null;
	}

	static int lineStart(Uint16List source_a, int source_o, int source_n, int line) {
		int offset = 0;
		for (int current = 1; (current < line) && (offset < source_n); offset++) {
			if ((source_a[source_o + offset] == 10) || ((source_a[source_o + offset] == 13) && (((offset + 1) >= source_n) || (source_a[source_o + (offset + 1)] != 10)))) {
				current++;
			}
		}
		return offset;
	}

	static int keepTrailingLines(Uint16List source_a, int source_o, int source_n, int start, int end) {
		int kept = end;
		int lineStart = start;
		while (lineStart < end) {
			int lineEnd = lineStart;
			while ((lineEnd < end) && (source_a[source_o + lineEnd] != 10)) {
				lineEnd++;
			}
			int t21206_p = CharSpan.trimCharSpanCharSpan(source_a, source_o + lineStart, lineEnd - lineStart, chars(" \t\r"), 0, 3);
			int t21207_o = t21206_p ~/ 67108864;
			int t21208_n = t21206_p % 67108864;
			Uint16List text_a = source_a;
			int text_o = t21207_o;
			int text_n = t21208_n;
			if ((!(text_n == 0)) && (text_a[text_o] != 35)) {
				kept = math.min(end, lineEnd + 1);
			}
			lineStart = lineEnd + 1;
		}
		return kept;
	}

	static String indented(StringBuffer text, String indent) {
		if (indent.length == 0) {
			return text.toString();
		}
		List<String?> lines = text.toString().split(String.fromCharCode(10));
		for (int i = 0; i < lines.length; i++) {
			if ((i != (lines.length - 1)) || (lines[i]!.length != 0)) {
				lines[i] = "${indent}${lines[i]!}";
			}
		}
		return StringJoin.joinCharStringArray(10, lines);
	}

	static String unindent(Uint16List yaml_a, int yaml_o, int yaml_n, Uint16List indent_a, int indent_o, int indent_n) {
		StringBuffer builder = StringBuffer();
		while (true) {
			int lineEnd = SpanIndexOf.indexOfCharSpanChar(yaml_a, yaml_o, yaml_n, 10);
			Uint16List line_a = yaml_a;
			int line_o = yaml_o;
			int line_n = (lineEnd < 0) ? yaml_n : (lineEnd + 1);
			bool t21209_t = CharSpan.startsWithCharSpanCharSpan(line_a, line_o, line_n, indent_a, indent_o, indent_n);
			(builder..write((String.fromCharCodes(line_a, t21209_t ? (line_o + indent_n) : line_o, (t21209_t ? (line_o + indent_n) : line_o) + (t21209_t ? (line_n - indent_n) : line_n))) ?? ""));
			if (lineEnd < 0) {
				return builder.toString();
			}
			int t21210_o = yaml_o + (lineEnd + 1);
			int t21211_n = yaml_n - (lineEnd + 1);
			yaml_a = yaml_a;
			yaml_o = t21210_o;
			yaml_n = t21211_n;
		}
	}

	static int skipToBody(SourceCursor cursor, MermaidDocument document, List<MermaidDiagnostic> diagnostics, ResourceLimits limits, Checkpoint checkpoint) {
		while (true) {
			int remaining_p = cursor.remaining;
			Uint16List remaining_a = cursor.source_a;
			int remaining_o = remaining_p ~/ 67108864;
			int remaining_n = remaining_p % 67108864;
			int space = 0;
			while ((space < remaining_n) && PreambleParser.isSpace(remaining_a[remaining_o + space])) {
				space++;
			}
			cursor.advance(space);
			if ((cursor.current != 37) || (cursor.peek(1) != 37)) {
				return cursor.position;
			}
			checkpoint.check(cursor.line, cursor.column);
			if (cursor.peek(2) == 123) {
				int start = cursor.position;
				List<MermaidDirective?> directive = List<MermaidDirective?>.filled(1, null);
				if (!DirectiveReader.tryRead(cursor, diagnostics, limits, directive)) {
					return start;
				}
				document.directives.add(directive[0]!);
				continue;
			}
			int t21215_p = cursor.remaining;
			Uint16List t21212_a = cursor.source_a;
			int t21213_o = t21215_p ~/ 67108864;
			int t21214_n = t21215_p % 67108864;
			int lineEnd = CharSpan.indexOfAnyCharSpanCharChar(t21212_a, t21213_o, t21214_n, 13, 10);
			int t21220_c;
			if (lineEnd < 0) {
				int t21219_p = cursor.remaining;
				Uint16List t21216_a = cursor.source_a;
				int t21217_o = t21219_p ~/ 67108864;
				int t21218_n = t21219_p % 67108864;
				t21220_c = t21218_n;
			} else {
				t21220_c = lineEnd;
			}
			cursor.advance(t21220_c);
		}
	}

	static void readDirectives(SourceCursor cursor, MermaidDocument document, List<MermaidDiagnostic> diagnostics, ResourceLimits limits, Checkpoint checkpoint) {
		while (true) {
			int t21224_p = cursor.remaining;
			Uint16List t21221_a = cursor.source_a;
			int t21222_o = t21224_p ~/ 67108864;
			int t21223_n = t21224_p % 67108864;
			int next = CharSpan.indexOf(t21221_a, t21222_o, t21223_n, chars("%%{"), 0, 3);
			if (next < 0) {
				return;
			}
			cursor.advance(next);
			checkpoint.check(cursor.line, cursor.column);
			List<MermaidDirective?> directive = List<MermaidDirective?>.filled(1, null);
			if (DirectiveReader.tryRead(cursor, diagnostics, limits, directive)) {
				document.directives.add(directive[0]!);
			} else {
				cursor.advance(1);
			}
		}
	}

	static String? stringIfTruthy(MermaidValue? value) {
		return ((value != null) && PreambleParser.isTruthy(value!)) ? PreambleParser.toJsString(value!) : null;
	}

	static bool isTruthy(MermaidValue value) {
		int t21225_s;
		return ((t21225_s = value.kind) == 0) ? false : ((t21225_s == 1) ? value.boolean_ : ((t21225_s == 2) ? ((value.number != 0.0) && (!value.number.isNaN)) : ((t21225_s == 3) ? (value.string.length > 0) : true)));
	}

	static String toJsString(MermaidValue value) {
		int t21226_s = value.kind;
		if (t21226_s == 0) {
			return "null";
		} else if (t21226_s == 1) {
			return value.boolean_ ? "true" : "false";
		} else if (t21226_s == 2) {
			return JsNumber.toString_(value.number);
		} else if (t21226_s == 3) {
			return value.string;
		} else if (t21226_s == 4) {
			StringBuffer builder = StringBuffer();
			for (int i = 0; i < value.items.length; i++) {
				if (i > 0) {
					(builder..writeCharCode(44));
				}
				MermaidValue item = value.items[i];
				if (item.kind != 0) {
					(builder..write(PreambleParser.toJsString(item) ?? ""));
				}
			}
			return builder.toString();
		} else {
			return "[object Object]";
		}
	}

	static bool isSpace(int c) {
		return (c < 128) ? ((c == 32) || (((c - 9).toUnsigned(32)) <= 4)) : ((c == 65279) || (CharIsWhiteSpace.isWhiteSpace(c) && (c != 133)));
	}

	static bool isLineBreak(int c) {
		return (c == 10) || (c == 13);
	}
}
