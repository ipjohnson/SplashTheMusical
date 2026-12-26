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
		List<TreemapNode> t16649_l = document.nodes;
		int t16650_n = t16649_l.length;
		for (int t16651_i = 0; t16651_i < t16650_n; t16651_i++) {
			TreemapNode node = t16649_l[t16651_i];
			{
				TreemapWriter.writeNode(body, node, 0);
			}
		}
		List<TreemapClassDef> t16652_l = document.classDefs;
		int t16653_n = t16652_l.length;
		for (int t16654_i = 0; t16654_i < t16653_n; t16654_i++) {
			TreemapClassDef classDef = t16652_l[t16654_i];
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
		String t16655_b = node.name;
		if (t16655_b == null) {
			throw ArgumentError("ArgumentNullException: node.Name");
		}
		StringBuilderAppend.append(output, 32, depth * 2);
		int quote = (!node.name.contains(String.fromCharCode(34))) ? 34 : ((!node.name.contains(String.fromCharCode(39))) ? 39 : (throw ArgumentError("ArgumentException")));
		((((output..writeCharCode(quote))..write(node.name ?? "")))..writeCharCode(quote));
		double? t16656_p;
		if ((t16656_p = node.value) != null) {
			if (node.children.length > 0) {
				throw ArgumentError("ArgumentException");
			}
			(output..write(": " ?? ""));
			TreemapWriter.writeNumber(output, t16656_p!);
		}
		String? className = null;
		if ((className = node.className) != null) {
			if (!TreemapWriter.isClassName(className!)) {
				throw ArgumentError("ArgumentException");
			}
			(((output..write(":::" ?? "")))..write(className! ?? ""));
		}
		(output..writeCharCode(10));
		List<TreemapNode> t16658_l = node.children;
		int t16659_n = t16658_l.length;
		for (int t16660_i = 0; t16660_i < t16659_n; t16660_i++) {
			TreemapNode child = t16658_l[t16660_i];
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
			bool t16666_b = length != statement.length;
			if (!t16666_b) {
				int t16665_p = read.asSpan();
				Uint16List t16662_a = read._items ?? emptyU16;
				int t16663_o = t16665_p ~/ 67108864;
				int t16664_n = t16665_p % 67108864;
				t16666_b = !CharSpan.sequenceEqual(t16662_a, t16663_o, t16664_n, chars(value), 0, value.length);
			}
			if (t16666_b) {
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
			int t16671_p = prepared.asSpan();
			Uint16List t16668_a = prepared._items ?? emptyU16;
			int t16669_o = t16671_p ~/ 67108864;
			int t16670_n = t16671_p % 67108864;
			FlowchartText.restore(t16668_a, t16669_o, t16670_n, restored);
			int t16675_p = restored.asSpan();
			Uint16List t16672_a = restored._items ?? emptyU16;
			int t16673_o = t16675_p ~/ 67108864;
			int t16674_n = t16675_p % 67108864;
			return CharSpan.sequenceEqual(t16672_a, t16673_o, t16674_n, chars("${text}\n"), 0, "${text}\n".length);
		} finally {
			prepared.dispose();
			restored.dispose();
		}
	}
}
