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
		List<SankeyLink> t14705_l = document.links;
		int t14706_n = t14705_l.length;
		for (int t14707_i = 0; t14707_i < t14706_n; t14707_i++) {
			SankeyLink link = t14705_l[t14707_i];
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
		String t14708_l = text;
		int t14709_n = t14708_l.length;
		for (int t14710_i = 0; t14710_i < t14709_n; t14710_i++) {
			int c = t14708_l.codeUnitAt(t14710_i);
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
			int t14715_p = prepared.asSpan();
			Uint16List t14712_a = prepared._items ?? emptyU16;
			int t14713_o = t14715_p ~/ 67108864;
			int t14714_n = t14715_p % 67108864;
			SankeyParser.prepareForParsing(t14712_a, t14713_o, t14714_n, parsed);
			int t14719_p = parsed.asSpan();
			Uint16List t14716_a = parsed._items ?? emptyU16;
			int t14717_o = t14719_p ~/ 67108864;
			int t14718_n = t14719_p % 67108864;
			if (!CharSpan.sequenceEqual(t14716_a, t14717_o, t14718_n, chars(text), 0, text.length - 1)) {
				throw ArgumentError("ArgumentException");
			}
		} finally {
			prepared.dispose();
			parsed.dispose();
		}
	}
}
