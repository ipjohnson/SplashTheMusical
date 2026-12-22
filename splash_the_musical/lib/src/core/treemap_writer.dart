// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class TreemapWriter {

	static void write(TreemapDocument document, StringBuffer output) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (output == null) {
			throw ArgumentError("ArgumentNullException: output");
		}
		StringBuffer body = StringBuffer();
		(body..write((document.beta ? "treemap-beta\n" : "treemap\n") ?? ""));
		String? title = null;
		if ((title = document.diagramTitle) != null) {
			String line = (title!.length > 0) ? "title ${title!}" : "title";
			TreemapWriter.checkLine(line, title!, 2);
			(((body..write(line ?? "")))..writeCharCode(10));
		}
		String? accTitle = null;
		if ((accTitle = document.accessibilityTitle) != null) {
			TreemapWriter.checkLine("accTitle: ${accTitle!}", accTitle!, 1);
		}
		String? accDescr = null;
		if ((accDescr = document.accessibilityDescription) != null) {
			TreemapWriter.checkLine((CharSpan.indexOfAnyCharSpanCharChar(chars(accDescr!), 0, accDescr!.length, 13, 10) < 0) ? "accDescr: ${accDescr!}" : "accDescr {\n${accDescr!}\n}", accDescr!, 0);
		}
		PreambleWriter.writeAccessibility(body, document, "");
		List<TreemapNode> t16480_l = document.nodes;
		int t16481_n = t16480_l.length;
		for (int t16482_i = 0; t16482_i < t16481_n; t16482_i++) {
			TreemapNode node = t16480_l[t16482_i];
			{
				TreemapWriter.writeNode(body, node, 0);
			}
		}
		List<TreemapClassDef> t16483_l = document.classDefs;
		int t16484_n = t16483_l.length;
		for (int t16485_i = 0; t16485_i < t16484_n; t16485_i++) {
			TreemapClassDef classDef = t16483_l[t16485_i];
			{
				TreemapWriter.writeClassDef(body, classDef);
			}
		}
		String written = body.toString();
		if ((written.contains("\ufb02\u00b0") || written.contains("\u00b6\u00df")) || (!TreemapWriter.survives(written))) {
			throw ArgumentError("ArgumentException");
		}
		(output..write(written ?? ""));
	}

	static void writeNode(StringBuffer output, TreemapNode node, int depth) {
		if (node == null) {
			throw ArgumentError("ArgumentNullException: node");
		}
		String t16486_b = node.name;
		if (t16486_b == null) {
			throw ArgumentError("ArgumentNullException: node.Name");
		}
		StringBuilderAppend.append(output, 32, depth * 2);
		int quote = (!node.name.contains(String.fromCharCode(34))) ? 34 : ((!node.name.contains(String.fromCharCode(39))) ? 39 : (throw ArgumentError("ArgumentException")));
		((((output..writeCharCode(quote))..write(node.name ?? "")))..writeCharCode(quote));
		double? t16487_p;
		if ((t16487_p = node.value) != null) {
			if (node.children.length > 0) {
				throw ArgumentError("ArgumentException");
			}
			(output..write(": " ?? ""));
			TreemapWriter.writeNumber(output, t16487_p!);
		}
		String? className = null;
		if ((className = node.className) != null) {
			if (!TreemapWriter.isClassName(className!)) {
				throw ArgumentError("ArgumentException");
			}
			(((output..write(":::" ?? "")))..write(className! ?? ""));
		}
		(output..writeCharCode(10));
		List<TreemapNode> t16489_l = node.children;
		int t16490_n = t16489_l.length;
		for (int t16491_i = 0; t16491_i < t16490_n; t16491_i++) {
			TreemapNode child = t16489_l[t16491_i];
			{
				TreemapWriter.writeNode(output, child, depth + 1);
			}
		}
	}

	static void writeClassDef(StringBuffer output, TreemapClassDef classDef) {
		if (classDef == null) {
			throw ArgumentError("ArgumentNullException: classDef");
		}
		String name = classDef.name ?? "";
		String styles = classDef.styles ?? "";
		if ((((name.length < 2) || (TreemapLexer.id(chars(name), 0, name.length) != name.length)) || ((styles.length > 0) && PreambleParser.isSpace(styles.codeUnitAt(0)))) || (CharSpan.indexOfAnyCharSpanCharSpan(chars(styles), 0, styles.length, chars(";\r\n"), 0, 3) >= 0)) {
			throw ArgumentError("ArgumentException");
		}
		(((output..write("classDef " ?? "")))..write(name ?? ""));
		if (styles.length == 0) {
			(output..write(";\n" ?? ""));
		} else {
			((((output..writeCharCode(32))..write(styles ?? "")))..writeCharCode(10));
		}
	}

	static bool isClassName(String name) {
		return ((((name.length > 0) && (TreemapLexer.id(chars(name), 0, name.length) == name.length)) && (name != "classDef")) && (!name.startsWith("title"))) && (!name.startsWith("treemap"));
	}

	static void writeNumber(StringBuffer output, double value) {
		if (value.isNaN) {
			(output..writeCharCode(46));
			return;
		}
		if (DoubleTests.isNegative(value)) {
			throw ArgumentError("ArgumentException");
		}
		PieWriter.writeNumber(output, value);
	}

	static void checkLine(String statement, String value, int kind) {
		PooledChars read = PooledChars.ofInt(statement.length);
		try {
			int length = (kind == 2) ? CommonTerminals.title(chars(statement), 0, statement.length) : ((kind == 1) ? CommonTerminals.accTitle(chars(statement), 0, statement.length) : CommonTerminals.accDescr(chars(statement), 0, statement.length));
			if (length == statement.length) {
				if (kind == 2) {
					CommonTerminals.titleValue(chars(statement), 0, statement.length, read);
				} else if (kind == 1) {
					CommonTerminals.accTitleValue(chars(statement), 0, statement.length, read);
				} else {
					CommonTerminals.accDescrValue(chars(statement), 0, statement.length, read);
				}
			}
			bool t16497_b = length != statement.length;
			if (!t16497_b) {
				int t16496_p = read.asSpan();
				Uint16List t16493_a = read._items ?? emptyU16;
				int t16494_o = t16496_p ~/ 67108864;
				int t16495_n = t16496_p % 67108864;
				t16497_b = !CharSpan.sequenceEqual(t16493_a, t16494_o, t16495_n, chars(value), 0, value.length);
			}
			if (t16497_b) {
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
			int t16502_p = prepared.asSpan();
			Uint16List t16499_a = prepared._items ?? emptyU16;
			int t16500_o = t16502_p ~/ 67108864;
			int t16501_n = t16502_p % 67108864;
			FlowchartText.restore(t16499_a, t16500_o, t16501_n, restored);
			int t16506_p = restored.asSpan();
			Uint16List t16503_a = restored._items ?? emptyU16;
			int t16504_o = t16506_p ~/ 67108864;
			int t16505_n = t16506_p % 67108864;
			return CharSpan.sequenceEqual(t16503_a, t16504_o, t16505_n, chars("${text}\n"), 0, "${text}\n".length);
		} finally {
			prepared.dispose();
			restored.dispose();
		}
	}
}
