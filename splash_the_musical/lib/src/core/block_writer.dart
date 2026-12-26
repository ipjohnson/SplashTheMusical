// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class BlockWriter {

	static void write(BlockDocument document, StringBuffer output) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (output == null) {
			throw ArgumentError("ArgumentNullException: output");
		}
		if ((document.accessibilityTitle != null) || (document.accessibilityDescription != null)) {
			throw ArgumentError("ArgumentException: A block diagram has no accessibility title or description.");
		}
		if (document.statements.length == 0) {
			throw ArgumentError("ArgumentException: A block diagram needs a statement.");
		}
		StringBuffer body = StringBuffer();
		(body..write("block\n" ?? ""));
		List<int> added = <int>[];
		BlockWriter.writeStatements(document.statements, 1, body, added);
		String written = body.toString();
		StringBuffer expected = StringBuffer(written ?? "");
		for (int i = added.length - 1; i >= 0; i--) {
			int end = written.indexOf(String.fromCharCode(10), added[i]);
			StringBuilderMembers.remove(expected, added[i], end - added[i]);
		}
		BlockWriter.checkPrepared(written, expected.toString());
		(output..write(written ?? ""));
	}

	static void writeStatements(List<BlockStatement> statements, int depth, StringBuffer output, List<int> added) {
		List<BlockStatement> t7519_l = statements;
		int t7520_n = t7519_l.length;
		for (int t7521_i = 0; t7521_i < t7520_n; t7521_i++) {
			BlockStatement statement = t7519_l[t7521_i];
			{
				int lineStart = output.length;
				StringBuilderAppend.append(output, 32, depth * 2);
				BlockComposite? composite = null;
				if ((composite = statement is BlockComposite ? statement as BlockComposite : null) != null) {
					if (composite!.statements.length == 0) {
						throw ArgumentError("ArgumentException: A composite block needs a statement.");
					}
					BlockStatement? t7522_s = composite!.header;
					if (t7522_s == null) {
						(output..write("block" ?? ""));
					} else if ((t7522_s is BlockNode) || (t7522_s is BlockEdge)) {
						(output..write("block:" ?? ""));
						BlockWriter.writeNodeStatement(composite!.header!, output);
					} else {
						throw ArgumentError("ArgumentException");
					}
					BlockWriter.endLine(output, lineStart, added);
					BlockWriter.writeStatements(composite!.statements, depth + 1, output, added);
					(StringBuilderAppend.append(output, 32, depth * 2)..write("end\n" ?? ""));
					continue;
				}
				BlockWriter.writeStatement(statement, output);
				BlockWriter.endLine(output, lineStart, added);
			}
		}
	}

	static void writeStatement(BlockStatement statement, StringBuffer output) {
		BlockColumns? columns = null;
		BlockSpace? space = null;
		BlockClassDefinition? definition = null;
		BlockClassAssignment? assignment = null;
		BlockStyle? style = null;
		BlockStatement t7523_s = statement;
		if ((t7523_s is BlockNode) || (t7523_s is BlockEdge)) {
			BlockWriter.writeNodeStatement(statement, output);
		} else if ((columns = t7523_s is BlockColumns ? t7523_s as BlockColumns : null) != null) {
			int? t7524_p;
			if (((t7524_p = columns!.columns) != null) && (t7524_p! < 0)) {
				throw ArgumentError("ArgumentException");
			}
			int? t7525_p;
			(((output..write("columns " ?? "")))..write((((t7525_p = columns!.columns) != null) ? t7525_p!.toString() : "auto") ?? ""));
		} else if ((space = t7523_s is BlockSpace ? t7523_s as BlockSpace : null) != null) {
			if (space!.width < 0) {
				throw ArgumentError("ArgumentException");
			}
			(output..write("space" ?? ""));
			if (space!.width != 1) {
				((output..writeCharCode(58))..write(space!.width.toString() ?? ""));
			}
		} else if ((definition = t7523_s is BlockClassDefinition ? t7523_s as BlockClassDefinition : null) != null) {
			if ((BlockLexer.wordLength(chars(definition!.name), 0, definition!.name.length, 0) != definition!.name.length) || (definition!.name == "DEFAULT")) {
				throw ArgumentError("ArgumentException");
			}
			String css = StringJoin.joinCharIEnumerable(44, definition!.styles);
			if (css.length == 0) {
				throw ArgumentError("ArgumentException: A classDef needs a style.");
			}
			((((((output..write("classDef " ?? "")))..write(definition!.name ?? "")))..writeCharCode(32))..write(BlockWriter.restOfLine(css) ?? ""));
		} else if ((assignment = t7523_s is BlockClassAssignment ? t7523_s as BlockClassAssignment : null) != null) {
			((((((output..write("class " ?? "")))..write(BlockWriter.entityIds(StringJoin.joinCharIEnumerable(44, assignment!.ids)) ?? "")))..writeCharCode(32))..write(BlockWriter.restOfLine(assignment!.className) ?? ""));
		} else if ((style = t7523_s is BlockStyle ? t7523_s as BlockStyle : null) != null) {
			((((((output..write("style " ?? "")))..write(BlockWriter.entityIds(style!.id) ?? "")))..writeCharCode(32))..write(BlockWriter.restOfLine(StringJoin.joinCharIEnumerable(44, style!.styles)) ?? ""));
		} else {
			throw ArgumentError("ArgumentException");
		}
	}

	static void writeNodeStatement(BlockStatement statement, StringBuffer output) {
		BlockNode? single = null;
		if ((single = statement is BlockNode ? statement as BlockNode : null) != null) {
			BlockWriter.writeNode(single!, output, true);
			return;
		}
		BlockEdge edge = statement as BlockEdge;
		if ((edge.nodes.length < 2) || (edge.links.length != (edge.nodes.length - 1))) {
			throw ArgumentError("ArgumentException: An edge needs two nodes or more and one link fewer.");
		}
		for (int i = 0; i < edge.nodes.length; i++) {
			if (i > 0) {
				(output..writeCharCode(32));
				BlockWriter.writeLink(edge.links[i - 1], output);
				(output..writeCharCode(32));
			}
			BlockWriter.writeNode(edge.nodes[i], output, i == 0);
		}
	}

	static void writeNode(BlockNode node, StringBuffer output, bool first) {
		BlockWriter.checkId(node.id);
		(output..write(node.id ?? ""));
		if (node.shape == 15) {
			(output..write("<[" ?? ""));
			BlockWriter.writeLabel(node.label, output);
			(output..write("]>(" ?? ""));
			BlockWriter.writeDirections(node.directions, output);
			(output..writeCharCode(41));
		} else if (node.directions != null) {
			throw ArgumentError("ArgumentException");
		} else if (node.label != null) {
			(String, String) t7526_t = BlockWriter.brackets(node.shape);
			String? start = t7526_t.$1;
			String? end = t7526_t.$2;
			(output..write(start! ?? ""));
			BlockWriter.writeLabel(node.label!, output);
			(output..write(end! ?? ""));
		} else if (node.shape != 0) {
			throw ArgumentError("ArgumentException");
		}
		if (node.width != 1) {
			if ((!first) || (node.width < 0)) {
				throw ArgumentError("ArgumentException");
			}
			((output..writeCharCode(58))..write(node.width.toString() ?? ""));
		}
	}

	static (String, String) brackets(int shape) {
		return (shape == 0) ? ("[", "/]") : ((shape == 1) ? ("[", "]") : ((shape == 2) ? ("(", ")") : ((shape == 3) ? ("((", "))") : ((shape == 4) ? (">", "]") : ((shape == 5) ? ("{", "}") : ((shape == 6) ? ("{{", "}}") : ((shape == 7) ? ("([", "])") : ((shape == 8) ? ("[[", "]]") : ((shape == 9) ? ("[(", ")]") : ((shape == 10) ? ("(((", ")))") : ((shape == 11) ? ("[/", "/]") : ((shape == 12) ? ("[\\", "\\]") : ((shape == 13) ? ("[/", "\\]") : ((shape == 14) ? ("[\\", "/]") : (throw ArgumentError("ArgumentOutOfRangeException: shape"))))))))))))))));
	}

	static void writeLabel(String? label, StringBuffer output) {
		if ((((label == null) || (label!.length == 0)) || label!.contains(String.fromCharCode(34))) || (label!.codeUnitAt(0) == 96)) {
			throw ArgumentError("ArgumentException");
		}
		((((output..writeCharCode(34))..write(label! ?? "")))..writeCharCode(34));
	}

	static void writeDirections(List<String>? directions, StringBuffer output) {
		if ((directions == null) || (directions!.length == 0)) {
			throw ArgumentError("ArgumentException: A block arrow needs a direction.");
		}
		for (int i = 0; i < directions!.length; i++) {
			String direction = directions![i];
			int word_p = StateLexer.trim(chars(direction), 0, direction.length);
			Uint16List word_a = chars(direction);
			int word_o = word_p ~/ 67108864;
			int word_n = word_p % 67108864;
			int start = (word_n == 0) ? 0 : CharSpan.indexOf(chars(direction), 0, direction.length, word_a, word_o, word_n);
			Uint16List leading_a = chars(direction);
			int leading_o = 0;
			int leading_n = start;
			Uint16List trailing_a = chars(direction);
			int trailing_o = start + word_n;
			int trailing_n = direction.length - (start + word_n);
			if ((((!(((((CharSpan.isText(word_a, word_o, word_n, "right") || CharSpan.isText(word_a, word_o, word_n, "left")) || CharSpan.isText(word_a, word_o, word_n, "x")) || CharSpan.isText(word_a, word_o, word_n, "y")) || CharSpan.isText(word_a, word_o, word_n, "up")) || CharSpan.isText(word_a, word_o, word_n, "down"))) || ((i > 0) && (!(leading_n == 0)))) || CharSpan.containsAnyExceptCharSpanCharChar(leading_a, leading_o, leading_n, 32, 9)) || CharSpan.containsAnyExceptCharSpanCharChar(trailing_a, trailing_o, trailing_n, 32, 9)) {
				throw ArgumentError("ArgumentException");
			}
			(((output..write(((i > 0) ? ", " : "") ?? "")))..write(direction ?? ""));
		}
	}

	static void writeLink(BlockLink link, StringBuffer output) {
		if (link.label != null) {
			int t7528_s;
			(((output..write((((t7528_s = link.stroke) == 1) ? "==" : ((t7528_s == 2) ? "-." : "--")) ?? "")))..writeCharCode(32));
			BlockWriter.writeLabel(link.label!, output);
			(output..writeCharCode(32));
		} else {
			int t7529_p;
			if (((t7529_p = link.start) == 2) || (t7529_p == 3)) {
				throw ArgumentError("ArgumentException: A link without a label cannot start with a circle or a cross, which the lexer reads as an id.");
			}
		}
		int t7530_s;
		(output..write((((t7530_s = link.start) == 1) ? "<" : ((t7530_s == 2) ? "o" : ((t7530_s == 3) ? "x" : ""))) ?? ""));
		int t7531_s;
		String end = ((t7531_s = link.end) == 1) ? ">" : ((t7531_s == 2) ? "o" : ((t7531_s == 3) ? "x" : ""));
		int t7532_s;
		(output..write((((t7532_s = link.stroke) == 1) ? ((end.length == 0) ? "===" : "==${end}") : ((t7532_s == 2) ? "-.-${end}" : ((end.length == 0) ? "---" : "--${end}"))) ?? ""));
	}

	static void checkId(String id) {
		if (id == null) {
			throw ArgumentError("ArgumentNullException: id");
		}
		if ((id ?? "").isEmpty) {
			throw ArgumentError("ArgumentException: id");
		}
		String t7533_l = id;
		int t7534_n = t7533_l.length;
		for (int t7535_i = 0; t7535_i < t7534_n; t7535_i++) {
			int c = t7533_l.codeUnitAt(t7535_i);
			{
				if (!BlockLexer.isNodeIdChar(c)) {
					throw ArgumentError("ArgumentException");
				}
			}
		}
		if ((((((((id.codeUnitAt(0) == 34) || ((((((id == "class") || (id == "classDef")) || (id == "style")) || (id == "columns")) || (id == "accTitle")) || (id == "accDescr"))) || BlockWriter.startsKeyword(id, "block")) || BlockWriter.startsKeyword(id, "space")) || BlockWriter.startsKeyword(id, "default")) || BlockWriter.startsKeyword(id, "linkStyle")) || BlockWriter.startsKeyword(id, "interpolate")) || BlockWriter.startsKeyword(id, "end")) {
			throw ArgumentError("ArgumentException");
		}
	}

	static bool startsKeyword(String id, String keyword) {
		return id.startsWith(keyword) && ((id.length == keyword.length) || (!StateLexer.isWordChar(id.codeUnitAt(keyword.length))));
	}

	static String entityIds(String ids) {
		if (((ids.length == 0) || (BlockLexer.entityIdsLength(chars(ids), 0, ids.length) != ids.length)) || ids.contains(String.fromCharCode(13))) {
			throw ArgumentError("ArgumentException");
		}
		return ids;
	}

	static String restOfLine(String text) {
		bool t7540_b = text.contains(String.fromCharCode(10));
		if (!t7540_b) {
			int t7539_p = StateLexer.trim(chars(text), 0, text.length);
			Uint16List t7536_a = chars(text);
			int t7537_o = t7539_p ~/ 67108864;
			int t7538_n = t7539_p % 67108864;
			t7540_b = !CharSpan.sequenceEqual(t7536_a, t7537_o, t7538_n, chars(text), 0, text.length);
		}
		if (t7540_b) {
			throw ArgumentError("ArgumentException");
		}
		return text;
	}

	static void endLine(StringBuffer output, int lineStart, List<int> added) {
		String text = StringBuilderMembers.substring(output, lineStart, output.length - lineStart);
		int t7541_s = text.lastIndexOf(String.fromCharCode(10)) + 1;
		String lastLine = text.substring(t7541_s, text.length);
		List<String?> t7542_a = <String?>[";", ";;"];
		int t7543_o = 0;
		int t7544_n = 2;
		for (int t7545_i = 0; t7545_i < t7544_n; t7545_i++) {
			String suffix = t7542_a[t7543_o + t7545_i]!;
			{
				if ((!BlockWriter.survives(lastLine, lastLine)) && BlockWriter.survives("${lastLine}${suffix}", lastLine)) {
					added.add(output.length);
					(((output..write(suffix ?? "")))..writeCharCode(10));
					return;
				}
			}
		}
		(output..writeCharCode(10));
	}

	static bool survives(String line, String expected) {
		PooledChars prepared = PooledChars.ofInt(line.length + 1);
		PooledChars restored = PooledChars.ofInt(line.length + 1);
		try {
			FlowchartText.prepare(chars(line), 0, line.length, prepared, false, false);
			int t7550_p = prepared.asSpan();
			Uint16List t7547_a = prepared._items ?? emptyU16;
			int t7548_o = t7550_p ~/ 67108864;
			int t7549_n = t7550_p % 67108864;
			FlowchartText.restore(t7547_a, t7548_o, t7549_n, restored);
			int t7554_p = restored.asSpan();
			Uint16List t7551_a = restored._items ?? emptyU16;
			int t7552_o = t7554_p ~/ 67108864;
			int t7553_n = t7554_p % 67108864;
			int t7558_p = StateLexer.trimStart(chars(expected), 0, expected.length);
			Uint16List t7555_a = chars(expected);
			int t7556_o = t7558_p ~/ 67108864;
			int t7557_n = t7558_p % 67108864;
			Uint16List t7559_a = chars("${String.fromCharCodes(t7555_a, t7556_o, t7556_o + t7557_n)}\n");
			return CharSpan.sequenceEqual(t7551_a, t7552_o, t7553_n, t7559_a, 0, t7559_a.length);
		} finally {
			prepared.dispose();
			restored.dispose();
		}
	}

	static void checkPrepared(String written, String expected) {
		if ((written.contains("\ufb02\u00b0") || written.contains("\u00b6\u00df")) || (!BlockWriter.survives(written.substring(0, written.length - 1), expected.substring(0, expected.length - 1)))) {
			throw ArgumentError("ArgumentException");
		}
	}
}
