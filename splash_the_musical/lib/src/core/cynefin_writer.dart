// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class CynefinWriter {

	static void write(CynefinDocument document, StringBuffer output) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (output == null) {
			throw ArgumentError("ArgumentNullException: output");
		}
		StringBuffer body = StringBuffer();
		(body..write("cynefin-beta\n" ?? ""));
		String? title = null;
		if ((title = document.diagramTitle) != null) {
			String line = (title!.length > 0) ? "title ${title!}" : "title";
			CynefinWriter.checkLine(line, title!, 7);
			(((((body..write("    " ?? "")))..write(line ?? "")))..writeCharCode(10));
		}
		String? accTitle = null;
		if ((accTitle = document.accessibilityTitle) != null) {
			CynefinWriter.checkLine("accTitle: ${accTitle!}", accTitle!, 6);
		}
		String? accDescr = null;
		if ((accDescr = document.accessibilityDescription) != null) {
			if (CharSpan.indexOfAnyCharSpanCharChar(chars(accDescr!), 0, accDescr!.length, 13, 10) < 0) {
				CynefinWriter.checkLine("accDescr: ${accDescr!}", accDescr!, 5);
			} else {
				CynefinWriter.checkLine("accDescr {\n${accDescr!}\n}", accDescr!, 5);
			}
		}
		PreambleWriter.writeAccessibility(body, document, "    ");
		List<CynefinDomainBlock> t8504_l = document.domains;
		int t8505_n = t8504_l.length;
		for (int t8506_i = 0; t8506_i < t8505_n; t8506_i++) {
			CynefinDomainBlock block = t8504_l[t8506_i];
			{
				if (block == null) {
					throw ArgumentError("ArgumentNullException: document");
				}
				(((((body..write("    " ?? "")))..write(CynefinLexer.name(block.domain) ?? "")))..writeCharCode(10));
				List<String> t8507_l = block.items;
				int t8508_n = t8507_l.length;
				for (int t8509_i = 0; t8509_i < t8508_n; t8509_i++) {
					String item = t8507_l[t8509_i];
					{
						if (item == null) {
							throw ArgumentError("ArgumentNullException: document");
						}
						(((body..write("    " ?? "")))..write("    " ?? ""));
						PieWriter.writeLabel(body, item);
						(body..writeCharCode(10));
					}
				}
			}
		}
		List<CynefinTransition> t8510_l = document.transitions;
		int t8511_n = t8510_l.length;
		for (int t8512_i = 0; t8512_i < t8511_n; t8512_i++) {
			CynefinTransition transition = t8510_l[t8512_i];
			{
				if (transition == null) {
					throw ArgumentError("ArgumentNullException: document");
				}
				(((((((body..write("    " ?? "")))..write(CynefinLexer.name(transition.from) ?? "")))..write(" --> " ?? "")))..write(CynefinLexer.name(transition.to) ?? ""));
				String? label = null;
				if ((label = transition.label) != null) {
					(body..write(" : " ?? ""));
					PieWriter.writeLabel(body, label!);
				}
				(body..writeCharCode(10));
			}
		}
		String written = body.toString();
		if ((written.contains("\ufb02\u00b0") || written.contains("\u00b6\u00df")) || (!PieWriter.survives(written))) {
			throw ArgumentError("ArgumentException");
		}
		(output..write(written ?? ""));
	}

	static void checkLine(String statement, String value, int kind) {
		PooledChars read = PooledChars.ofInt(statement.length);
		try {
			int length = (kind == 7) ? CommonTerminals.title(chars(statement), 0, statement.length) : ((kind == 6) ? CommonTerminals.accTitle(chars(statement), 0, statement.length) : CommonTerminals.accDescr(chars(statement), 0, statement.length));
			if (length == statement.length) {
				if (kind == 7) {
					CommonTerminals.titleValue(chars(statement), 0, statement.length, read);
				} else if (kind == 6) {
					CommonTerminals.accTitleValue(chars(statement), 0, statement.length, read);
				} else {
					CommonTerminals.accDescrValue(chars(statement), 0, statement.length, read);
				}
			}
			bool t8519_b = length != statement.length;
			if (!t8519_b) {
				int t8518_p = read.asSpan();
				Uint16List t8515_a = read._items ?? emptyU16;
				int t8516_o = t8518_p ~/ 67108864;
				int t8517_n = t8518_p % 67108864;
				t8519_b = !CharSpan.sequenceEqual(t8515_a, t8516_o, t8517_n, chars(value), 0, value.length);
			}
			if (t8519_b) {
				throw ArgumentError("ArgumentException");
			}
		} finally {
			read.dispose();
		}
	}
}
