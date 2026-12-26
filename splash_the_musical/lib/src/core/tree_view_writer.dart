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
			List<TreeViewNode> t16323_l = document.nodes;
			int t16324_n = t16323_l.length;
			for (int t16325_i = 0; t16325_i < t16324_n; t16325_i++) {
				TreeViewNode node = t16323_l[t16325_i];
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
		int t16326_p = 0;
		return (((((((token.length > 0) && (TreeViewLexer.bareName(chars("${token}${annotations}"), 0, "${token}${annotations}".length) == token.length)) && (!(((t16326_p = token.codeUnitAt(token.length - 1)) == 32) || (t16326_p == 9)))) && (!token.startsWith("treeView-beta"))) && (!token.startsWith("%%"))) && (CommonTerminals.title(chars(token), 0, token.length) == 0)) && (CommonTerminals.accTitle(chars(token), 0, token.length) == 0)) && (CommonTerminals.accDescr(chars(token), 0, token.length) == 0);
	}

	static String indented(StringBuffer header, TreeViewDocument document, bool preferQuotes) {
		StringBuffer output = (StringBuffer()..write(header ?? ""));
		List<TreeViewNode> t16327_l = document.nodes;
		int t16328_n = t16327_l.length;
		for (int t16329_i = 0; t16329_i < t16328_n; t16329_i++) {
			TreeViewNode node = t16327_l[t16329_i];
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
		List<TreeViewNode> t16330_l = node.children;
		int t16331_n = t16330_l.length;
		for (int t16332_i = 0; t16332_i < t16331_n; t16332_i++) {
			TreeViewNode child = t16330_l[t16332_i];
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
		List<TreeViewNode> t16333_l = node.children;
		int t16334_n = t16333_l.length;
		for (int t16335_i = 0; t16335_i < t16334_n; t16335_i++) {
			TreeViewNode child = t16333_l[t16335_i];
			{
				TreeViewWriter.writeBoxed(output, child, depth + 1);
			}
		}
	}

	static void writeRow(StringBuffer output, TreeViewNode node, bool preferQuotes) {
		String t16336_b = node.name;
		if (t16336_b == null) {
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
			int t16344_p = prepared.asSpan();
			Uint16List t16341_a = prepared._items ?? emptyU16;
			int t16342_o = t16344_p ~/ 67108864;
			int t16343_n = t16344_p % 67108864;
			if (!TreeViewBoxDrawing.convert(t16341_a, t16342_o, t16343_n, converted, lines, error)) {
				return indented == null;
			}
			if ((indented == null) || (error[0] != null)) {
				return false;
			}
			FlowchartText.prepare(chars(indented!), 0, indented!.length, expected, false, false);
			int t16348_p = converted.asSpan();
			Uint16List t16345_a = converted._items ?? emptyU16;
			int t16346_o = t16348_p ~/ 67108864;
			int t16347_n = t16348_p % 67108864;
			int t16352_p = expected.asSpan();
			Uint16List t16349_a = expected._items ?? emptyU16;
			int t16350_o = t16352_p ~/ 67108864;
			int t16351_n = t16352_p % 67108864;
			return CharSpan.sequenceEqual(t16345_a, t16346_o, t16347_n, t16349_a, t16350_o, t16351_n);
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
			bool t16358_b = length != statement.length;
			if (!t16358_b) {
				int t16357_p = read.asSpan();
				Uint16List t16354_a = read._items ?? emptyU16;
				int t16355_o = t16357_p ~/ 67108864;
				int t16356_n = t16357_p % 67108864;
				t16358_b = !CharSpan.sequenceEqual(t16354_a, t16355_o, t16356_n, chars(value), 0, value.length);
			}
			if (t16358_b) {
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
			int t16363_p = prepared.asSpan();
			Uint16List t16360_a = prepared._items ?? emptyU16;
			int t16361_o = t16363_p ~/ 67108864;
			int t16362_n = t16363_p % 67108864;
			FlowchartText.restore(t16360_a, t16361_o, t16362_n, restored);
			int t16367_p = restored.asSpan();
			Uint16List t16364_a = restored._items ?? emptyU16;
			int t16365_o = t16367_p ~/ 67108864;
			int t16366_n = t16367_p % 67108864;
			return CharSpan.sequenceEqual(t16364_a, t16365_o, t16366_n, chars("${text}\n"), 0, "${text}\n".length);
		} finally {
			prepared.dispose();
			restored.dispose();
		}
	}
}
