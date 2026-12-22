// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class TreeViewWriter {

	static void write(TreeViewDocument document, StringBuffer output) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (output == null) {
			throw ArgumentError("ArgumentNullException: output");
		}
		StringBuffer header = StringBuffer("treeView-beta\n" ?? "");
		String? title = null;
		if ((title = document.diagramTitle) != null) {
			String line = (title!.length > 0) ? "title ${title!}" : "title";
			TreeViewWriter.checkLine(line, title!, 3);
			(((header..write(line ?? "")))..writeCharCode(10));
		}
		String? accTitle = null;
		if ((accTitle = document.accessibilityTitle) != null) {
			TreeViewWriter.checkLine("accTitle: ${accTitle!}", accTitle!, 2);
		}
		String? accDescr = null;
		if ((accDescr = document.accessibilityDescription) != null) {
			TreeViewWriter.checkLine((CharSpan.indexOfAnyCharSpanCharChar(chars(accDescr!), 0, accDescr!.length, 13, 10) < 0) ? "accDescr: ${accDescr!}" : "accDescr {\n${accDescr!}\n}", accDescr!, 1);
		}
		PreambleWriter.writeAccessibility(header, document, "");
		String written = TreeViewWriter.indented(header, document, false);
		if (!TreeViewWriter.readsAsIndented(written, null)) {
			StringBuffer boxed = (StringBuffer()..write(header ?? ""));
			List<TreeViewNode> t16154_l = document.nodes;
			int t16155_n = t16154_l.length;
			for (int t16156_i = 0; t16156_i < t16155_n; t16156_i++) {
				TreeViewNode node = t16154_l[t16156_i];
				{
					TreeViewWriter.writeBoxed(boxed, node, 0);
				}
			}
			String box = boxed.toString();
			if (!TreeViewWriter.readsAsIndented(box, TreeViewWriter.indented(header, document, true))) {
				throw ArgumentError("ArgumentException");
			}
			written = box;
		}
		if ((written.contains("\ufb02\u00b0") || written.contains("\u00b6\u00df")) || (!TreeViewWriter.survives(written))) {
			throw ArgumentError("ArgumentException");
		}
		(output..write(written ?? ""));
	}

	static bool isBare(String token, String annotations) {
		int t16157_p = 0;
		return (((((((token.length > 0) && (TreeViewLexer.bareName(chars("${token}${annotations}"), 0, "${token}${annotations}".length) == token.length)) && (!(((t16157_p = token.codeUnitAt(token.length - 1)) == 32) || (t16157_p == 9)))) && (!token.startsWith("treeView-beta"))) && (!token.startsWith("%%"))) && (CommonTerminals.title(chars(token), 0, token.length) == 0)) && (CommonTerminals.accTitle(chars(token), 0, token.length) == 0)) && (CommonTerminals.accDescr(chars(token), 0, token.length) == 0);
	}

	static String indented(StringBuffer header, TreeViewDocument document, bool preferQuotes) {
		StringBuffer output = (StringBuffer()..write(header ?? ""));
		List<TreeViewNode> t16158_l = document.nodes;
		int t16159_n = t16158_l.length;
		for (int t16160_i = 0; t16160_i < t16159_n; t16160_i++) {
			TreeViewNode node = t16158_l[t16160_i];
			{
				TreeViewWriter.writeIndented(output, node, 0, preferQuotes);
			}
		}
		return output.toString();
	}

	static void writeIndented(StringBuffer output, TreeViewNode node, int depth, bool preferQuotes) {
		if (node == null) {
			throw ArgumentError("ArgumentNullException: node");
		}
		for (int level = 0; level < depth; level++) {
			(output..write("    " ?? ""));
		}
		TreeViewWriter.writeRow(output, node, preferQuotes);
		List<TreeViewNode> t16161_l = node.children;
		int t16162_n = t16161_l.length;
		for (int t16163_i = 0; t16163_i < t16162_n; t16163_i++) {
			TreeViewNode child = t16161_l[t16163_i];
			{
				TreeViewWriter.writeIndented(output, child, depth + 1, preferQuotes);
			}
		}
	}

	static void writeBoxed(StringBuffer output, TreeViewNode node, int depth) {
		if (depth > 0) {
			for (int level = 1; level < depth; level++) {
				(output..write("    " ?? ""));
			}
			(output..write("\u251c\u2500\u2500 " ?? ""));
		}
		TreeViewWriter.writeRow(output, node, true);
		List<TreeViewNode> t16164_l = node.children;
		int t16165_n = t16164_l.length;
		for (int t16166_i = 0; t16166_i < t16165_n; t16166_i++) {
			TreeViewNode child = t16164_l[t16166_i];
			{
				TreeViewWriter.writeBoxed(output, child, depth + 1);
			}
		}
	}

	static void writeRow(StringBuffer output, TreeViewNode node, bool preferQuotes) {
		String t16167_b = node.name;
		if (t16167_b == null) {
			throw ArgumentError("ArgumentNullException: node.Name");
		}
		String name = node.name;
		if ((node.nodeType == 0) && name.endsWith(String.fromCharCode(47))) {
			throw ArgumentError("ArgumentException");
		}
		String token = (node.nodeType == 1) ? "${name}/" : name;
		String annotations = TreeViewWriter.annotations(node);
		if ((!preferQuotes) && TreeViewWriter.isBare(token, annotations)) {
			(output..write(token ?? ""));
		} else if (!token.contains(String.fromCharCode(34))) {
			((((output..writeCharCode(34))..write(token ?? "")))..writeCharCode(34));
		} else if (!token.contains(String.fromCharCode(39))) {
			((((output..writeCharCode(39))..write(token ?? "")))..writeCharCode(39));
		} else if (TreeViewWriter.isBare(token, annotations)) {
			(output..write(token ?? ""));
		} else {
			throw ArgumentError("ArgumentException");
		}
		(((output..write(annotations ?? "")))..writeCharCode(10));
	}

	static String annotations(TreeViewNode node) {
		String name = node.name;
		StringBuffer annotations = StringBuffer();
		String? cssClass = null;
		if ((cssClass = node.cssClass) != null) {
			if ((cssClass!.length == 0) || (TreeViewLexer.classAnnotation(chars(":::${cssClass!}"), 0, ":::${cssClass!}".length) != (cssClass!.length + 3))) {
				throw ArgumentError("ArgumentException");
			}
			(((annotations..write(" :::" ?? "")))..write(cssClass! ?? ""));
		}
		String? icon = null;
		if ((icon = node.icon) != null) {
			if ((icon!.length == 0) || (TreeViewLexer.iconAnnotation(chars("icon(${icon!})"), 0, "icon(${icon!})".length) != (icon!.length + 6))) {
				throw ArgumentError("ArgumentException");
			}
			(((((annotations..write(" icon(" ?? "")))..write(icon! ?? "")))..writeCharCode(41));
		}
		String? description = null;
		if ((description = node.description) != null) {
			if ((((description!.length == 0) || (CharSpan.indexOfAnyCharSpanCharChar(chars(description!), 0, description!.length, 13, 10) >= 0)) || PreambleParser.isSpace(description!.codeUnitAt(0))) || PreambleParser.isSpace(description!.codeUnitAt(description!.length - 1))) {
				throw ArgumentError("ArgumentException");
			}
			(((annotations..write(" ## " ?? "")))..write(description! ?? ""));
		}
		return annotations.toString();
	}

	static bool readsAsIndented(String text, String? indented) {
		PooledChars prepared = PooledChars.ofInt(text.length + 1);
		PooledChars expected = PooledChars.ofInt(text.length + 1);
		PooledChars converted = PooledChars.ofInt(text.length + 1);
		PooledInts lines = PooledInts.ofInt(16);
		try {
			FlowchartText.prepare(chars(text), 0, text.length, prepared, false, false);
			List<String?> error = List<String?>.filled(1, null);
			int t16175_p = prepared.asSpan();
			Uint16List t16172_a = prepared._items ?? emptyU16;
			int t16173_o = t16175_p ~/ 67108864;
			int t16174_n = t16175_p % 67108864;
			if (!TreeViewBoxDrawing.convert(t16172_a, t16173_o, t16174_n, converted, lines, error)) {
				return indented == null;
			}
			if ((indented == null) || (error[0] != null)) {
				return false;
			}
			FlowchartText.prepare(chars(indented!), 0, indented!.length, expected, false, false);
			int t16179_p = converted.asSpan();
			Uint16List t16176_a = converted._items ?? emptyU16;
			int t16177_o = t16179_p ~/ 67108864;
			int t16178_n = t16179_p % 67108864;
			int t16183_p = expected.asSpan();
			Uint16List t16180_a = expected._items ?? emptyU16;
			int t16181_o = t16183_p ~/ 67108864;
			int t16182_n = t16183_p % 67108864;
			return CharSpan.sequenceEqual(t16176_a, t16177_o, t16178_n, t16180_a, t16181_o, t16182_n);
		} finally {
			prepared.dispose();
			expected.dispose();
			converted.dispose();
			lines.dispose();
		}
	}

	static void checkLine(String statement, String value, int kind) {
		PooledChars read = PooledChars.ofInt(statement.length);
		try {
			int length = (kind == 3) ? CommonTerminals.title(chars(statement), 0, statement.length) : ((kind == 2) ? CommonTerminals.accTitle(chars(statement), 0, statement.length) : CommonTerminals.accDescr(chars(statement), 0, statement.length));
			if (length == statement.length) {
				if (kind == 3) {
					CommonTerminals.titleValue(chars(statement), 0, statement.length, read);
				} else if (kind == 2) {
					CommonTerminals.accTitleValue(chars(statement), 0, statement.length, read);
				} else {
					CommonTerminals.accDescrValue(chars(statement), 0, statement.length, read);
				}
			}
			bool t16189_b = length != statement.length;
			if (!t16189_b) {
				int t16188_p = read.asSpan();
				Uint16List t16185_a = read._items ?? emptyU16;
				int t16186_o = t16188_p ~/ 67108864;
				int t16187_n = t16188_p % 67108864;
				t16189_b = !CharSpan.sequenceEqual(t16185_a, t16186_o, t16187_n, chars(value), 0, value.length);
			}
			if (t16189_b) {
				throw ArgumentError("ArgumentException");
			}
		} finally {
			read.dispose();
		}
	}

	static bool survives(String text) {
		PooledChars prepared = PooledChars.ofInt(text.length + 1);
		PooledChars restored = PooledChars.ofInt(text.length + 1);
		try {
			FlowchartText.prepare(chars(text), 0, text.length, prepared, false, false);
			int t16194_p = prepared.asSpan();
			Uint16List t16191_a = prepared._items ?? emptyU16;
			int t16192_o = t16194_p ~/ 67108864;
			int t16193_n = t16194_p % 67108864;
			FlowchartText.restore(t16191_a, t16192_o, t16193_n, restored);
			int t16198_p = restored.asSpan();
			Uint16List t16195_a = restored._items ?? emptyU16;
			int t16196_o = t16198_p ~/ 67108864;
			int t16197_n = t16198_p % 67108864;
			return CharSpan.sequenceEqual(t16195_a, t16196_o, t16197_n, chars("${text}\n"), 0, "${text}\n".length);
		} finally {
			prepared.dispose();
			restored.dispose();
		}
	}
}
