// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class DiagramDetector {
	static final List<String?> AnywhereC4 = DiagramDetector.buildAnywhereC4();

	static List<String?> buildAnywhereC4() {
		return <String?>["C4Container", "C4Component", "C4Dynamic", "C4Deployment"];
	}

	static String? detect(Uint16List source_a, int source_o, int source_n, int bodyStart, Int32List keyword) {
		Uint16List body_a = source_a;
		int body_o = source_o + bodyStart;
		int body_n = source_n - bodyStart;
		int start = DiagramDetector.skipIgnored(body_a, body_o, body_n, 0);
		keyword[0] = bodyStart + start;
		Uint16List text_a = body_a;
		int text_o = body_o + start;
		int text_n = body_n - start;
		if (DiagramDetector.isError(body_a, body_o, body_n, start)) {
			return "error";
		}
		int t8625_p = 0;
		if (((text_n > 0) && ((((((((t8625_p = text_a[text_o]) == 111) || (t8625_p == 123)) || (t8625_p == 35)) || (t8625_p == 34)) || (t8625_p == 39)) || (t8625_p == 45)) || (t8625_p == 65279))) && OpenApiDetector.isSpec(text_a, text_o, text_n, OpenApiDetector.hasFrontMatter(source_a, source_o, keyword[0]))) {
			return "openapi";
		}
		if (CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("---"), 0, 3)) {
			return "---";
		}
		if (CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("flowchart-elk"), 0, 13)) {
			return "flowchart-elk";
		}
		if (CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("mindmap"), 0, 7)) {
			return "mindmap";
		}
		if (CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("architecture"), 0, 12)) {
			return "architecture";
		}
		if (DiagramDetector.word(body_a, body_o, body_n, start, "agentflow-beta", false)) {
			return "agentflow";
		}
		if (CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("C4Context"), 0, 9) || DiagramDetector.hasAnywhereC4(body_a, body_o, body_n)) {
			return "c4";
		}
		if (text_n == 0) {
			return null;
		}
		int t8626_s;
		return (((t8626_s = text_a[text_o]) == 107) && DiagramDetector.prefix(text_a, text_o, text_n, "kanban")) ? "kanban" : (((t8626_s == 99) && DiagramDetector.prefix(text_a, text_o, text_n, "classDiagram")) ? "classDiagram" : (((t8626_s == 101) && DiagramDetector.prefix(text_a, text_o, text_n, "erDiagram")) ? "er" : (((t8626_s == 103) && DiagramDetector.prefix(text_a, text_o, text_n, "gantt")) ? "gantt" : (((t8626_s == 105) && DiagramDetector.prefix(text_a, text_o, text_n, "info")) ? "info" : (((t8626_s == 112) && DiagramDetector.prefix(text_a, text_o, text_n, "pie")) ? "pie" : (((t8626_s == 114) && DiagramDetector.prefix(text_a, text_o, text_n, "requirement")) ? "requirement" : (((t8626_s == 115) && DiagramDetector.prefix(text_a, text_o, text_n, "sequenceDiagram")) ? "sequence" : (((t8626_s == 115) && DiagramDetector.word(body_a, body_o, body_n, start, "swimlane-beta", false)) ? "swimlane" : ((((t8626_s == 103) || (t8626_s == 102)) && (DiagramDetector.prefix(text_a, text_o, text_n, "graph") || DiagramDetector.prefix(text_a, text_o, text_n, "flowchart"))) ? "flowchart-v2" : (((t8626_s == 116) && DiagramDetector.prefix(text_a, text_o, text_n, "timeline")) ? "timeline" : (((t8626_s == 103) && DiagramDetector.prefix(text_a, text_o, text_n, "gitGraph")) ? "gitGraph" : (((t8626_s == 115) && DiagramDetector.prefix(text_a, text_o, text_n, "stateDiagram")) ? "stateDiagram" : (((t8626_s == 106) && DiagramDetector.prefix(text_a, text_o, text_n, "journey")) ? "journey" : (((t8626_s == 113) && DiagramDetector.prefix(text_a, text_o, text_n, "quadrantChart")) ? "quadrantChart" : (((t8626_s == 115) && DiagramDetector.prefix(text_a, text_o, text_n, "sankey")) ? "sankey" : (((t8626_s == 112) && DiagramDetector.prefix(text_a, text_o, text_n, "packet")) ? "packet" : (((t8626_s == 120) && DiagramDetector.prefix(text_a, text_o, text_n, "xychart")) ? "xychart" : (((t8626_s == 98) && DiagramDetector.prefix(text_a, text_o, text_n, "block")) ? "block" : (((t8626_s == 101) && DiagramDetector.prefix(text_a, text_o, text_n, "eventmodeling")) ? "eventmodeling" : (((t8626_s == 116) && DiagramDetector.prefix(text_a, text_o, text_n, "treeView-beta")) ? "treeView" : (((t8626_s == 114) && DiagramDetector.prefix(text_a, text_o, text_n, "radar-beta")) ? "radar" : ((((t8626_s == 105) || (t8626_s == 73)) && DiagramDetector.word(body_a, body_o, body_n, start, "ishikawa", true)) ? "ishikawa" : (((t8626_s == 116) && DiagramDetector.prefix(text_a, text_o, text_n, "treemap")) ? "treemap" : ((((t8626_s == 114) || (t8626_s == 82)) && DiagramDetector.prefixIgnoreCase(text_a, text_o, text_n, "railroad-beta")) ? "railroad" : ((((t8626_s == 114) || (t8626_s == 82)) && DiagramDetector.prefixIgnoreCase(text_a, text_o, text_n, "railroad-ebnf-beta")) ? "railroadEbnf" : ((((t8626_s == 114) || (t8626_s == 82)) && DiagramDetector.prefixIgnoreCase(text_a, text_o, text_n, "railroad-abnf-beta")) ? "railroadAbnf" : ((((t8626_s == 114) || (t8626_s == 82)) && DiagramDetector.prefixIgnoreCase(text_a, text_o, text_n, "railroad-peg-beta")) ? "railroadPeg" : (((t8626_s == 118) && DiagramDetector.prefix(text_a, text_o, text_n, "venn-beta")) ? "venn" : ((((t8626_s == 119) || (t8626_s == 87)) && DiagramDetector.prefixIgnoreCase(text_a, text_o, text_n, "wardley-beta")) ? "wardley" : (((t8626_s == 99) && (DiagramDetector.prefix(text_a, text_o, text_n, "cynefin-beta") && DiagramDetector.endsOrSpace(body_a, body_o, body_n, start + "cynefin-beta".length, true))) ? "cynefin" : (((t8626_s == 117) && (DiagramDetector.prefix(text_a, text_o, text_n, "usecase-beta") && DiagramDetector.endsOrSpace(body_a, body_o, body_n, start + "usecase-beta".length, false))) ? "usecase" : (((t8626_s == 122) && DiagramDetector.prefix(text_a, text_o, text_n, "zenuml")) ? "zenuml" : (((t8626_s == 106) && DiagramDetector.word(body_a, body_o, body_n, start, "json", false)) ? "data" : (((t8626_s == 121) && DiagramDetector.word(body_a, body_o, body_n, start, "yaml", false)) ? "data" : (((t8626_s == 116) && DiagramDetector.word(body_a, body_o, body_n, start, "toml", false)) ? "data" : null)))))))))))))))))))))))))))))))))));
	}

	static bool endsOrSpace(Uint16List body_a, int body_o, int body_n, int at, bool colon) {
		int? t8627_p;
		return (((t8627_p = DiagramDetector.next(body_a, body_o, body_n, at)) == null) || PreambleParser.isSpace(t8627_p!)) || (colon && (t8627_p! == 58));
	}

	static String detectedText(Uint16List body_a, int body_o, int body_n) {
		StringBuffer text = StringBuffer();
		int at = 0;
		while (at < body_n) {
			int next = CharSpan.indexOf(body_a, body_o + at, body_n - at, chars("%%{"), 0, 3);
			if (next < 0) {
				(text..write((String.fromCharCodes(body_a, body_o + at, (body_o + at) + (body_n - at))) ?? ""));
				break;
			}
			(text..write((String.fromCharCodes(body_a, body_o + at, (body_o + at) + next)) ?? ""));
			at += next;
			int length = DirectiveReader.matchLength(body_a, body_o + at, body_n - at);
			if (length == 0) {
				(text..writeCharCode(37));
				at++;
			} else {
				at += length;
			}
		}
		String withoutDirectives = StringBuilderMembers.replaceStringBuilderCharChar(StringBuilderMembers.replaceStringBuilderStringString(text, "\r\n", "\n"), 13, 10).toString();
		return DiagramDetector.stripAnyComments(DiagramDetector.cleanupComments(withoutDirectives));
	}

	static int skipIgnored(Uint16List body_a, int body_o, int body_n, int at) {
		while (true) {
			while ((at < body_n) && PreambleParser.isSpace(body_a[body_o + at])) {
				at++;
			}
			if (!CharSpan.startsWithCharSpanCharSpan(body_a, body_o + at, body_n - at, chars("%%"), 0, 2)) {
				return at;
			}
			int directive = DirectiveReader.matchLength(body_a, body_o + at, body_n - at);
			if (directive > 0) {
				at += directive;
				continue;
			}
			int lineEnd = CharSpan.indexOfAnyCharSpanCharChar(body_a, body_o + at, body_n - at, 13, 10);
			if (lineEnd >= 0) {
				at += lineEnd + 1;
				continue;
			}
			return (((at + 2) < body_n) && (body_a[body_o + (at + 2)] != 123)) ? body_n : at;
		}
	}

	static bool isError(Uint16List body_a, int body_o, int body_n, int start) {
		String Error = "error";
		if (((body_n - start) < "error".length) || (!CharSpan.sequenceEqualIgnoreCase(body_a, body_o + start, "error".length, chars("error"), 0, 5))) {
			return false;
		}
		int at = start + "error".length;
		bool lineStart = false;
		while (true) {
			while ((at < body_n) && PreambleParser.isSpace(body_a[body_o + at])) {
				int t8628_p;
				lineStart |= ((t8628_p = body_a[body_o + at]) == 13) || (t8628_p == 10);
				at++;
			}
			if (at == body_n) {
				return true;
			}
			if (!CharSpan.startsWithCharSpanCharSpan(body_a, body_o + at, body_n - at, chars("%%"), 0, 2)) {
				return false;
			}
			int directive = DirectiveReader.matchLength(body_a, body_o + at, body_n - at);
			if (directive > 0) {
				at += directive;
				continue;
			}
			int lineEnd = CharSpan.indexOfAnyCharSpanCharChar(body_a, body_o + at, body_n - at, 13, 10);
			if (lineEnd >= 0) {
				at += lineEnd;
				continue;
			}
			return (lineStart && ((at + 2) < body_n)) && (body_a[body_o + (at + 2)] != 123);
		}
	}

	static bool hasAnywhereC4(Uint16List body_a, int body_o, int body_n) {
		bool found = false;
		List<String?> t8629_a = DiagramDetector.AnywhereC4;
		int t8630_o = 0;
		int t8631_n = DiagramDetector.AnywhereC4.length;
		for (int t8632_i = 0; t8632_i < t8631_n; t8632_i++) {
			String keyword = t8629_a[t8630_o + t8632_i]!;
			{
				found |= CharSpan.containsCharSpanCharSpan(body_a, body_o, body_n, chars(keyword), 0, keyword.length);
			}
		}
		if (!found) {
			return false;
		}
		String text = DiagramDetector.detectedText(body_a, body_o, body_n);
		List<String?> t8633_a = DiagramDetector.AnywhereC4;
		int t8634_o = 0;
		int t8635_n = DiagramDetector.AnywhereC4.length;
		for (int t8636_i = 0; t8636_i < t8635_n; t8636_i++) {
			String keyword = t8633_a[t8634_o + t8636_i]!;
			{
				if (text.contains(keyword)) {
					return true;
				}
			}
		}
		return false;
	}

	static bool prefix(Uint16List text_a, int text_o, int text_n, String keyword) {
		return CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars(keyword), 0, keyword.length);
	}

	static bool prefixIgnoreCase(Uint16List text_a, int text_o, int text_n, String keyword) {
		return (text_n >= keyword.length) && Ascii.equalsIgnoreCase(text_a, text_o, keyword.length, chars(keyword), 0, keyword.length);
	}

	static bool word(Uint16List body_a, int body_o, int body_n, int start, String keyword, bool ignoreCase) {
		Uint16List text_a = body_a;
		int text_o = body_o + start;
		int text_n = body_n - start;
		if (!(ignoreCase ? DiagramDetector.prefixIgnoreCase(text_a, text_o, text_n, keyword) : DiagramDetector.prefix(text_a, text_o, text_n, keyword))) {
			return false;
		}
		int? t8637_p;
		return ((t8637_p = DiagramDetector.next(body_a, body_o, body_n, start + keyword.length)) == null) || (!(CharIsAscii.isAsciiLetterOrDigit(t8637_p!) || (t8637_p! == 95)));
	}

	static int? next(Uint16List body_a, int body_o, int body_n, int at) {
		while ((at < body_n) && CharSpan.startsWithCharSpanCharSpan(body_a, body_o + at, body_n - at, chars("%%"), 0, 2)) {
			int directive = DirectiveReader.matchLength(body_a, body_o + at, body_n - at);
			if (directive == 0) {
				return (CharSpan.indexOfAnyCharSpanCharChar(body_a, body_o + at, body_n - at, 13, 10) >= 0) ? 10 : 37;
			}
			at += directive;
		}
		return (at < body_n) ? body_a[body_o + at] : null;
	}

	static String cleanupComments(String text) {
		int t8638_b = text.length;
		StringBuffer result = StringBuffer();
		int at = 0;
		while (at < text.length) {
			int lineEnd = text.indexOf(String.fromCharCode(10), at);
			int end = (lineEnd < 0) ? text.length : (lineEnd + 1);
			Uint16List line_a = chars(text);
			int line_o = at;
			int line_n = end - at;
			int indent = 0;
			while (((indent < line_n) && (line_a[line_o + indent] != 10)) && PreambleParser.isSpace(line_a[line_o + indent])) {
				indent++;
			}
			Uint16List content_a = line_a;
			int content_o = line_o + indent;
			int content_n = line_n - indent;
			int t8639_p = 0;
			bool isComment = (CharSpan.startsWithCharSpanCharSpan(content_a, content_o, content_n, chars("%%"), 0, 2) && (content_n > 2)) && ((!((t8639_p = content_a[content_o + 2]) == 123)) && (!(t8639_p == 10)));
			if (!isComment) {
				(result..write((String.fromCharCodes(line_a, line_o, line_o + line_n)) ?? ""));
			}
			at = end;
		}
		int start = 0;
		while ((start < result.length) && PreambleParser.isSpace(result.toString().codeUnitAt(start))) {
			start++;
		}
		return StringBuilderMembers.substring(result, start, result.length - start);
	}

	static String stripAnyComments(String text) {
		int t8640_b = text.length;
		StringBuffer result = StringBuffer();
		int consumed = 0;
		int searchFrom = 0;
		while (searchFrom < text.length) {
			int marker = text.indexOf("%%", searchFrom);
			if (marker < 0) {
				break;
			}
			int lineEnd = text.indexOf(String.fromCharCode(10), marker);
			if (lineEnd < 0) {
				break;
			}
			int start = marker;
			while ((start > consumed) && PreambleParser.isSpace(text.codeUnitAt(start - 1))) {
				start--;
			}
			(StringBuilderMembers.append(result, text, consumed, start - consumed)..writeCharCode(10));
			consumed = lineEnd + 1;
			searchFrom = consumed;
		}
		return StringBuilderMembers.append(result, text, consumed, text.length - consumed).toString();
	}
}
