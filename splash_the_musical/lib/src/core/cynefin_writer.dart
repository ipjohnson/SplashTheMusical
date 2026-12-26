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
		List<CynefinDomainBlock> t8556_l = document.domains;
		int t8557_n = t8556_l.length;
		for (int t8558_i = 0; t8558_i < t8557_n; t8558_i++) {
			CynefinDomainBlock block = t8556_l[t8558_i];
			{
				if (block == null) {
					throw ArgumentError("ArgumentNullException: document");
				}
				(((((body..write("    " ?? "")))..write(CynefinLexer.name(block.domain) ?? "")))..writeCharCode(10));
				List<String> t8559_l = block.items;
				int t8560_n = t8559_l.length;
				for (int t8561_i = 0; t8561_i < t8560_n; t8561_i++) {
					String item = t8559_l[t8561_i];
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
		List<CynefinTransition> t8562_l = document.transitions;
		int t8563_n = t8562_l.length;
		for (int t8564_i = 0; t8564_i < t8563_n; t8564_i++) {
			CynefinTransition transition = t8562_l[t8564_i];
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
			bool t8571_b = length != statement.length;
			if (!t8571_b) {
				int t8570_p = read.asSpan();
				Uint16List t8567_a = read._items ?? emptyU16;
				int t8568_o = t8570_p ~/ 67108864;
				int t8569_n = t8570_p % 67108864;
				t8571_b = !CharSpan.sequenceEqual(t8567_a, t8568_o, t8569_n, chars(value), 0, value.length);
			}
			if (t8571_b) {
				throw ArgumentError("ArgumentException");
			}
		} finally {
			read.dispose();
		}
	}
}
