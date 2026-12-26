// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class KanbanWriter {

	static void write(KanbanDocument document, StringBuffer output) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (output == null) {
			throw ArgumentError("ArgumentNullException: output");
		}
		StringBuffer body = StringBuffer();
		(body..write("kanban\n" ?? ""));
		List<KanbanNode> nodes = document.nodes;
		for (int i = 0; i < nodes.length; i++) {
			KanbanNode node = nodes[i];
			if ((i > 1) && (nodes[i - 1].indent < nodes[0].indent)) {
				throw ArgumentError("ArgumentException");
			}
			StringBuilderAppend.append(body, 32, node.indent);
			KanbanWriter.writeNode(node, body);
			(body..writeCharCode(10));
			String? icon = null;
			if ((icon = node.icon) != null) {
				if ((icon!.length == 0) || icon!.contains(String.fromCharCode(41))) {
					throw ArgumentError("ArgumentException");
				}
				(((((StringBuilderAppend.append(body, 32, node.indent)..write("::icon(" ?? "")))..write(icon! ?? "")))..write(")\n" ?? ""));
			}
			String? classes = null;
			if ((classes = node.cssClasses) != null) {
				if ((classes!.length == 0) || KanbanWriter.hasLineTerminator(classes!)) {
					throw ArgumentError("ArgumentException");
				}
				(((((StringBuilderAppend.append(body, 32, node.indent)..write(":::" ?? "")))..write(classes! ?? "")))..writeCharCode(10));
			}
		}
		String written = body.toString();
		KanbanWriter.checkPrepared(written);
		(output..write(written ?? ""));
	}

	static void writeNode(KanbanNode node, StringBuffer output) {
		String? id = null;
		if ((id = node.id) != null) {
			if (!KanbanWriter.isId(id!)) {
				throw ArgumentError("ArgumentException");
			}
			(output..write(id! ?? ""));
		}
		String? description = null;
		if ((description = node.description) != null) {
			(String, String) t12986_t = KanbanWriter.delimiters(node.shape);
			String? start = t12986_t.$1;
			String? end = t12986_t.$2;
			(((((output..write(start! ?? "")))..write(KanbanWriter.text(description!, start!, end!) ?? "")))..write(end! ?? ""));
		} else if (node.shape != 0) {
			throw ArgumentError("ArgumentException");
		}
		KanbanMetadata? metadata = null;
		if ((metadata = node.metadata) != null) {
			(output..write("@{" ?? ""));
			bool first = true;
			List<(String, String?)?> t12988_l = <(String, String?)?>[("label", metadata!.label), ("icon", metadata!.icon), ("assigned", metadata!.assigned), ("ticket", metadata!.ticket), ("priority", metadata!.priority)];
			int t12989_n = t12988_l.length;
			for (int t12990_i = 0; t12990_i < t12989_n; t12990_i++) {
				(String, String?) t12991_e = t12988_l[t12990_i]!;
				String key = t12991_e.$1;
				String? value = t12991_e.$2;
				{
					if (value == null) {
						continue;
					}
					if (value!.length == 0) {
						throw ArgumentError("ArgumentException");
					}
					(((((output..write((first ? " " : ", ") ?? "")))..write(key! ?? "")))..write(": " ?? ""));
					FlowchartWriter.appendYamlString(output, value!);
					first = false;
				}
			}
			(output..write(" }" ?? ""));
		}
	}

	static (String, String) delimiters(int shape) {
		return (shape == 1) ? ("(", ")") : ((shape == 2) ? ("[", "]") : ((shape == 3) ? ("((", "))") : ((shape == 4) ? (")", "(") : ((shape == 5) ? ("))", "((") : ((shape == 6) ? ("{{", "}}") : ("(-", ")"))))));
	}

	static String text(String text, String start, String end) {
		if (text.length == 0) {
			throw ArgumentError("ArgumentException: A node's text cannot be empty.");
		}
		if ((((CharSpan.indexOfAnyCharSpanCharSpan(chars(text), 0, text.length, chars(")](}"), 0, 4) < 0) && (text.codeUnitAt(0) != 34)) && (!((start == "(") && (text.codeUnitAt(0) == 45)))) && (!((text == "-") && (end.codeUnitAt(0) == 41)))) {
			return text;
		}
		if (text.contains(String.fromCharCode(34)) || (text.codeUnitAt(0) == 96)) {
			throw ArgumentError("ArgumentException");
		}
		return "\"${text}\"";
	}

	static bool isId(String id) {
		return (((((id.length > 0) && (CharSpan.indexOfAnyCharSpanCharSpan(chars(id), 0, id.length, chars("([\n){}@"), 0, 7) < 0)) && (!PreambleParser.isSpace(id.codeUnitAt(0)))) && (!id.startsWith("%%"))) && (!id.startsWith(":::"))) && (!(StringIgnoreCase.startsWithIgnoreCase(id, "kanban") && ((id.length == 6) || (!FlowchartText.isWordChar(id.codeUnitAt(6))))));
	}

	static bool hasLineTerminator(String text) {
		String t12993_l = text;
		int t12994_n = t12993_l.length;
		for (int t12995_i = 0; t12995_i < t12994_n; t12995_i++) {
			int c = t12993_l.codeUnitAt(t12995_i);
			{
				if (KanbanLexer.isLineTerminator(c)) {
					return true;
				}
			}
		}
		return false;
	}

	static void checkPrepared(String text) {
		PooledChars prepared = PooledChars.ofInt(text.length + 16);
		PooledChars restored = PooledChars.ofInt(text.length + 16);
		try {
			FlowchartText.prepare(chars(text), 0, text.length, prepared, false, false);
			int t13000_p = prepared.asSpan();
			Uint16List t12997_a = prepared._items ?? emptyU16;
			int t12998_o = t13000_p ~/ 67108864;
			int t12999_n = t13000_p % 67108864;
			FlowchartText.restore(t12997_a, t12998_o, t12999_n, restored);
			int same_p = restored.asSpan();
			Uint16List same_a = restored._items ?? emptyU16;
			int same_o = same_p ~/ 67108864;
			int same_n = same_p % 67108864;
			if (((same_n != (text.length + 1)) || (!CharSpan.sequenceEqual(same_a, same_o, text.length, chars(text), 0, text.length))) || (same_a[same_o + (same_n - 1)] != 10)) {
				throw ArgumentError("ArgumentException");
			}
		} finally {
			prepared.dispose();
			restored.dispose();
		}
	}
}
