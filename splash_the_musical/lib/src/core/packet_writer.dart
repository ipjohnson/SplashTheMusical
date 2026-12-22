// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class PacketWriter {

	static void write(PacketDocument document, StringBuffer output) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (output == null) {
			throw ArgumentError("ArgumentNullException: output");
		}
		StringBuffer body = StringBuffer();
		(body..write("packet\n" ?? ""));
		String? title = null;
		if ((title = document.diagramTitle) != null) {
			String line = (title!.length > 0) ? "title ${title!}" : "title";
			PacketWriter.checkLine(line, title!, 7);
			(((((body..write("    " ?? "")))..write(line ?? "")))..writeCharCode(10));
		}
		String? accTitle = null;
		if ((accTitle = document.accessibilityTitle) != null) {
			PacketWriter.checkLine("accTitle: ${accTitle!}", accTitle!, 6);
		}
		String? accDescr = null;
		if ((accDescr = document.accessibilityDescription) != null) {
			if (CharSpan.indexOfAnyCharSpanCharChar(chars(accDescr!), 0, accDescr!.length, 13, 10) < 0) {
				PacketWriter.checkLine("accDescr: ${accDescr!}", accDescr!, 5);
			} else {
				PacketWriter.checkLine("accDescr {\n${accDescr!}\n}", accDescr!, 5);
			}
		}
		PreambleWriter.writeAccessibility(body, document, "    ");
		String? error = null;
		if ((error = PacketParser.blockError(List<PacketBlock?>.of(document.blocks, growable: false), 0, document.blocks.length)) != null) {
			throw ArgumentError("ArgumentException");
		}
		List<PacketBlock> t13344_l = document.blocks;
		int t13345_n = t13344_l.length;
		for (int t13346_i = 0; t13346_i < t13345_n; t13346_i++) {
			PacketBlock block = t13344_l[t13346_i];
			{
				(body..write("    " ?? ""));
				PacketWriter.writeRange(body, block);
				(body..write(": " ?? ""));
				PieWriter.writeLabel(body, block.label);
				(body..writeCharCode(10));
			}
		}
		String written = body.toString();
		if ((written.contains("\ufb02\u00b0") || written.contains("\u00b6\u00df")) || (!PieWriter.survives(written))) {
			throw ArgumentError("ArgumentException");
		}
		(output..write(written ?? ""));
	}

	static void writeRange(StringBuffer output, PacketBlock block) {
		String t13347_b = block.label;
		if (t13347_b == null) {
			throw ArgumentError("ArgumentNullException: block");
		}
		double? start = block.start;
		double? bits = block.bits;
		if ((start != null) && (!(bits != null))) {
			PacketWriter.writeNumber(output, start!);
			double? t13348_p;
			if ((t13348_p = block.end) != null) {
				(output..writeCharCode(45));
				PacketWriter.writeNumber(output, t13348_p!);
			}
		} else if (((!(start != null)) && (block.end == null)) && (bits != null)) {
			(output..writeCharCode(43));
			PacketWriter.writeNumber(output, bits!);
		} else {
			throw ArgumentError("ArgumentException: A packet block has a start, with or without an end, or a width alone.");
		}
	}

	static void writeNumber(StringBuffer output, double value) {
		if (DoubleTests.isNegative(value) || (!(DoubleTests.isInteger(value) || (value == double.infinity)))) {
			throw ArgumentError("ArgumentException");
		}
		PieWriter.writeNumber(output, value);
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
			bool t13354_b = length != statement.length;
			if (!t13354_b) {
				int t13353_p = read.asSpan();
				Uint16List t13350_a = read._items ?? emptyU16;
				int t13351_o = t13353_p ~/ 67108864;
				int t13352_n = t13353_p % 67108864;
				t13354_b = !CharSpan.sequenceEqual(t13350_a, t13351_o, t13352_n, chars(value), 0, value.length);
			}
			if (t13354_b) {
				throw ArgumentError("ArgumentException");
			}
		} finally {
			read.dispose();
		}
	}
}
