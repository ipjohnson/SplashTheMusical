// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class SankeyWriter {

	static void write(SankeyDocument document, StringBuffer output) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (output == null) {
			throw ArgumentError("ArgumentNullException: output");
		}
		if ((document.accessibilityTitle != null) || (document.accessibilityDescription != null)) {
			throw ArgumentError("ArgumentException: A sankey diagram has no accessibility statements, so its accessibility text cannot be written.");
		}
		if (document.links.length == 0) {
			throw ArgumentError("ArgumentException: A sankey diagram needs a link.");
		}
		int start = output.length;
		(((output..write((document.beta ? "sankey-beta" : "sankey") ?? "")))..writeCharCode(10));
		List<SankeyLink> t14536_l = document.links;
		int t14537_n = t14536_l.length;
		for (int t14538_i = 0; t14538_i < t14537_n; t14538_i++) {
			SankeyLink link = t14536_l[t14538_i];
			{
				SankeyWriter.field(link.source, output);
				(output..writeCharCode(44));
				SankeyWriter.field(link.target, output);
				((((output..writeCharCode(44))..write(SankeyNumber.format(link.value) ?? "")))..writeCharCode(10));
			}
		}
		SankeyWriter.checkPrepared(StringBuilderMembers.substring(output, start, output.length - start));
	}

	static void field(String text, StringBuffer output) {
		if (text == null) {
			throw ArgumentError("ArgumentNullException: text");
		}
		if (text.length == 0) {
			(output..writeCharCode(32));
			return;
		}
		if ((PreambleParser.isSpace(text.codeUnitAt(0)) || PreambleParser.isSpace(text.codeUnitAt(text.length - 1))) || text.contains("\n\n")) {
			throw ArgumentError("ArgumentException");
		}
		bool bare = true;
		String t14539_l = text;
		int t14540_n = t14539_l.length;
		for (int t14541_i = 0; t14541_i < t14540_n; t14541_i++) {
			int c = t14539_l.codeUnitAt(t14541_i);
			{
				if (!SankeyLexer.isTextData(c)) {
					bare = false;
					if (!(((c == 34) || (c == 44)) || (c == 10))) {
						throw ArgumentError("ArgumentException");
					}
				}
			}
		}
		if (bare) {
			(output..write(text ?? ""));
			return;
		}
		((((output..writeCharCode(34))..write(StringReplace.replaceStringStringString(text, "\"", "\"\"") ?? "")))..writeCharCode(34));
	}

	static void checkPrepared(String text) {
		PooledChars prepared = PooledChars.ofInt(text.length + 16);
		PooledChars parsed = PooledChars.ofInt(text.length + 16);
		try {
			FlowchartText.prepare(chars(text), 0, text.length, prepared, false, false);
			int t14546_p = prepared.asSpan();
			Uint16List t14543_a = prepared._items ?? emptyU16;
			int t14544_o = t14546_p ~/ 67108864;
			int t14545_n = t14546_p % 67108864;
			SankeyParser.prepareForParsing(t14543_a, t14544_o, t14545_n, parsed);
			int t14550_p = parsed.asSpan();
			Uint16List t14547_a = parsed._items ?? emptyU16;
			int t14548_o = t14550_p ~/ 67108864;
			int t14549_n = t14550_p % 67108864;
			if (!CharSpan.sequenceEqual(t14547_a, t14548_o, t14549_n, chars(text), 0, text.length - 1)) {
				throw ArgumentError("ArgumentException");
			}
		} finally {
			prepared.dispose();
			parsed.dispose();
		}
	}
}
