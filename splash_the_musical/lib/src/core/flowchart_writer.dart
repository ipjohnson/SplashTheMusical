// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class FlowchartWriter {
	static const String Indent = "    ";
	static const String Placeholder = "\"_\"";

	static void write(FlowchartDocument document, StringBuffer output) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (output == null) {
			throw ArgumentError("ArgumentNullException: output");
		}
		(FlowchartWriterWriter(document, output)).write();
	}

	static bool isPlainTextString(String label) {
		return FlowchartWriter.isPlainTextStringBool(label, false);
	}

	static bool isStringText(String label) {
		return (((((label.length > 0) && (!PreambleParser.isSpace(label.codeUnitAt(0)))) && (!PreambleParser.isSpace(label.codeUnitAt(label.length - 1)))) && (label.codeUnitAt(0) != 96)) && (CharSpan.indexOfAnyCharSpanCharCharChar(chars(label), 0, label.length, 34, 13, 64258) < 0)) && FlowchartWriter.survivesPreparation(label);
	}

	static bool isMarkdownText(String label) {
		return FlowchartWriter.isStringText(label) && (!label.contains(String.fromCharCode(96)));
	}

	static bool endsWith(List<String> list, List<String> end) {
		int start = list.length - end.length;
		for (int i = 0; i < end.length; i++) {
			if (!(list[start + i] == end[i])) {
				return false;
			}
		}
		return true;
	}

	static bool isPlainTextStringBool(String label, bool trapezoid) {
		int t11475_p = 0;
		if ((((((((label.length == 0) || PreambleParser.isSpace(label.codeUnitAt(0))) || PreambleParser.isSpace(label.codeUnitAt(label.length - 1))) || ((((((t11475_p = label.codeUnitAt(0)) == 45) || (t11475_p == 47)) || (t11475_p == 92)) || (t11475_p == 62)) || (t11475_p == 60))) || (CharSpan.indexOfAnyCharSpanCharSpan(chars(label), 0, label.length, chars("[](){}|\"\r"), 0, 9) >= 0)) || label.contains(String.fromCharCode(64258))) || label.contains("~~")) || (trapezoid && (CharSpan.indexOfAnyCharSpanCharChar(chars(label), 0, label.length, 47, 92) >= 0))) {
			return false;
		}
		return FlowchartWriter.survivesPreparation(label);
	}

	static bool survivesPreparation(String text) {
		if (text.contains("%%{") || FlowchartWriter.opensTag(text, Int32List(1))) {
			return false;
		}
		for (int at = text.indexOf("%%"); at >= 0; at = text.indexOf("%%", at + 1)) {
			int lineStart = at;
			while (((lineStart > 0) && (text.codeUnitAt(lineStart - 1) != 10)) && PreambleParser.isSpace(text.codeUnitAt(lineStart - 1))) {
				lineStart--;
			}
			if ((lineStart > 0) && (text.codeUnitAt(lineStart - 1) == 10)) {
				return false;
			}
		}
		for (int at = text.indexOf(String.fromCharCode(125)); at >= 0; at = text.indexOf(String.fromCharCode(125), at + 1)) {
			int lastBreak = -1;
			for (int i = at + 1; (i < text.length) && PreambleParser.isSpace(text.codeUnitAt(i)); i++) {
				lastBreak = (text.codeUnitAt(i) == 10) ? i : lastBreak;
			}
			if (lastBreak > (at + 1)) {
				return false;
			}
		}
		return true;
	}

	static bool opensTag(String text, Int32List at) {
		int close = text.lastIndexOf(String.fromCharCode(62));
		for (at[0] = text.indexOf(String.fromCharCode(60), close + 1); at[0] >= 0; at[0] = text.indexOf(String.fromCharCode(60), at[0] + 1)) {
			if (((at[0] + 1) < text.length) && FlowchartText.isWordChar(text.codeUnitAt(at[0] + 1))) {
				return true;
			}
		}
		return false;
	}

	static bool isIdText(String id) {
		if (id.length == 0) {
			return false;
		}
		String t11476_l = id;
		int t11477_n = t11476_l.length;
		for (int t11478_i = 0; t11478_i < t11477_n; t11478_i++) {
			int c = t11476_l.codeUnitAt(t11478_i);
			{
				if ((!CharIsAscii.isAsciiLetterOrDigit(c)) && ((!(c == 95)) && (!(c == 45)))) {
					return false;
				}
			}
		}
		return true;
	}

	static (String, String)? brackets(String? shape) {
		return (shape == "square") ? ("[", "]") : ((shape == "round") ? ("(", ")") : ((shape == "circle") ? ("((", "))") : ((shape == "doublecircle") ? ("(((", ")))") : ((shape == "ellipse") ? ("(-", "-)") : ((shape == "stadium") ? ("([", "])") : ((shape == "subroutine") ? ("[[", "]]") : ((shape == "cylinder") ? ("[(", ")]") : ((shape == "diamond") ? ("{", "}") : ((shape == "hexagon") ? ("{{", "}}") : ((shape == "odd") ? (">", "]") : ((shape == "trapezoid") ? ("[/", "\\]") : ((shape == "inv_trapezoid") ? ("[\\", "/]") : ((shape == "lean_right") ? ("[/", "/]") : ((shape == "lean_left") ? ("[\\", "\\]") : null))))))))))))));
	}

	static String? encode(String label, int type, bool trapezoid) {
		return ((type == 1) && (label.length == 0)) ? "\" \"" : ((type == 1) ? (FlowchartWriter.isStringText(label) ? "\"${label}\"" : null) : ((type == 2) ? (FlowchartWriter.isMarkdownText(label) ? "\"`${label}`\"" : null) : ((label.length == 0) ? " " : (FlowchartWriter.isPlainTextStringBool(label, trapezoid) ? label : null))));
	}

	static void appendYamlString(StringBuffer output, String text) {
		(output..writeCharCode(34));
		Int32List tag = Int32List(1);
		int openTag = FlowchartWriter.opensTag(text, tag) ? tag[0] : text.length;
		for (int i = 0; i < text.length; i++) {
			int c = text.codeUnitAt(i);
			if ((c == 60) && (i >= openTag)) {
				(output..write("\\x3C" ?? ""));
			} else if (c == 34) {
				(output..write("\\x22" ?? ""));
			} else if (c == 37) {
				(output..write("\\x25" ?? ""));
			} else if (c == 92) {
				(output..write("\\\\" ?? ""));
			} else if (c == 10) {
				(output..write("\\n" ?? ""));
			} else if (c == 13) {
				(output..write("\\r" ?? ""));
			} else if (c == 9) {
				(output..write("\\t" ?? ""));
			} else {
				if (((((c < 32) || ((c >= 127) && (c <= 159))) || (c == 8232)) || (c == 8233)) || (c == 65279)) {
					(((output..write("\\u" ?? "")))..write(NumberFormat.toHex(c, 4, true) ?? ""));
				} else {
					(output..writeCharCode(c));
				}
			}
		}
		(output..writeCharCode(34));
	}

	static void appendYamlValue(StringBuffer output, MermaidValue value) {
		int t11479_s = value.kind;
		if (t11479_s == 0) {
			(output..write("null" ?? ""));
		} else if (t11479_s == 1) {
			(output..write((value.boolean_ ? "true" : "false") ?? ""));
		} else if (t11479_s == 2) {
			double number = value.number;
			(output..write((number.isNaN ? ".nan" : ((number == double.infinity) ? ".inf" : ((number == double.negativeInfinity) ? "-.inf" : JsNumber.toString_(number)))) ?? ""));
		} else if (t11479_s == 3) {
			FlowchartWriter.appendYamlString(output, value.string);
		} else if (t11479_s == 4) {
			(output..writeCharCode(91));
			for (int i = 0; i < value.items.length; i++) {
				(output..write(((i > 0) ? ", " : "") ?? ""));
				FlowchartWriter.appendYamlValue(output, value.items[i]);
			}
			(output..writeCharCode(93));
		} else {
			(output..writeCharCode(123));
			bool first = true;
			for (final MapEntry(key: key, value: entry) in value.entries.entries) {
				{
					(output..write((first ? "" : ", ") ?? ""));
					first = false;
					FlowchartWriter.appendYamlString(output, key);
					(output..write(": " ?? ""));
					FlowchartWriter.appendYamlValue(output, entry);
				}
			}
			(output..writeCharCode(125));
		}
	}

	static String linkText(int type, int stroke, int? length) {
		int count = (length ?? 1).clamp(1, 10);
		(String, String) t11481_t = (type == 1) ? ("", ">") : ((type == 2) ? ("", "o") : ((type == 3) ? ("", "x") : ((type == 4) ? ("<", ">") : ((type == 5) ? ("o", "o") : ((type == 6) ? ("x", "x") : ("", ""))))));
		String? start = t11481_t.$1;
		String? end = t11481_t.$2;
		return (stroke == 1) ? "${start!}${StringRepeat.repeat(61, count + 1)}${(end!.length > 0) ? end! : "="}" : ((stroke == 2) ? "${start!}-${StringRepeat.repeat(46, count)}-${end!}" : ((stroke == 3) ? StringRepeat.repeat(126, count + 2) : "${start!}${StringRepeat.repeat(45, count + 1)}${(end!.length > 0) ? end! : "-"}"));
	}

	static String startLinkText(int type, int stroke) {
		String start = (type == 4) ? "<" : ((type == 5) ? "o" : ((type == 6) ? "x" : ""));
		return "${start}${(stroke == 1) ? "==" : ((stroke == 2) ? "-." : "--")}";
	}

	static int singleEnded(int type) {
		return (type == 4) ? 1 : ((type == 5) ? 2 : ((type == 6) ? 3 : type));
	}

	static bool isEdgeText(String label, int stroke) {
		return (((((label.length > 0) && (!PreambleParser.isSpace(label.codeUnitAt(0)))) && (!PreambleParser.isSpace(label.codeUnitAt(label.length - 1)))) && (CharSpan.indexOfAnyCharSpanCharCharChar(chars(label), 0, label.length, 34, 13, 64258) < 0)) && (!label.contains(String.fromCharCode((stroke == 1) ? 61 : ((stroke == 2) ? 46 : 45))))) && FlowchartWriter.survivesPreparation(label);
	}
}
