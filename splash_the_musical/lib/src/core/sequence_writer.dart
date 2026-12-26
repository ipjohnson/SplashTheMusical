// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class SequenceWriter {

	static void write(SequenceDocument document, StringBuffer output) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (output == null) {
			throw ArgumentError("ArgumentNullException: output");
		}
		int start = output.length;
		(output..write("sequenceDiagram\n" ?? ""));
		String? title = null;
		if ((title = document.diagramTitle) != null) {
			if (title!.length == 0) {
				throw ArgumentError("ArgumentException: A title needs text.");
			}
			SequenceWriter.checkLine(title!, false);
			(((((output..write("  title " ?? "")))..write(title! ?? "")))..writeCharCode(10));
		}
		SequenceWriter.checkAccessibility(document);
		PreambleWriter.writeAccessibility(output, document, "  ");
		SequenceWriter.writeStatements(document.statements, output, 1, false);
		SequenceWriter.checkSemicolons(StringBuilderMembers.substring(output, start, output.length - start));
	}

	static void writeStatements(List<SequenceStatement> statements, StringBuffer output, int depth, bool inBox) {
		List<SequenceStatement> t15279_l = statements;
		int t15280_n = t15279_l.length;
		for (int t15281_i = 0; t15281_i < t15280_n; t15281_i++) {
			SequenceStatement statement = t15279_l[t15281_i];
			{
				StringBuilderAppend.append(output, 32, depth * 2);
				if (inBox && (!(((statement is SequenceParticipant) && ((statement as SequenceParticipant).created == false)) || (statement is SequenceDestroy)))) {
					throw ArgumentError("ArgumentException");
				}
				SequenceWriter.writeStatement(statement, output, depth);
			}
		}
	}

	static void writeStatement(SequenceStatement statement, StringBuffer output, int depth) {
		SequenceParticipant? participant = null;
		SequenceDestroy? destroy = null;
		SequenceBox? box = null;
		SequenceMessage? message = null;
		SequenceNote? note = null;
		SequenceActivation? activation = null;
		SequenceAutonumber? autonumber = null;
		SequenceActorData? data = null;
		SequenceBlock? block = null;
		SequenceStatement t15283_s = statement;
		if ((participant = t15283_s is SequenceParticipant ? t15283_s as SequenceParticipant : null) != null) {
			SequenceWriter.writeParticipant(participant!, output);
		} else if ((destroy = t15283_s is SequenceDestroy ? t15283_s as SequenceDestroy : null) != null) {
			(output..write("destroy " ?? ""));
			SequenceWriter.writeId(destroy!.id, "\n", 3, output);
			(output..writeCharCode(10));
		} else if ((box = t15283_s is SequenceBox ? t15283_s as SequenceBox : null) != null) {
			SequenceWriter.writeBox(box!, output, depth);
		} else if ((message = t15283_s is SequenceMessage ? t15283_s as SequenceMessage : null) != null) {
			SequenceWriter.writeMessage(message!, output);
		} else if ((note = t15283_s is SequenceNote ? t15283_s as SequenceNote : null) != null) {
			int t15284_s;
			(((output..write("Note " ?? "")))..write((((t15284_s = note!.placement) == 0) ? "left of " : ((t15284_s == 1) ? "right of " : ((t15284_s == 2) ? "over " : (throw ArgumentError("ArgumentOutOfRangeException: statement"))))) ?? ""));
			SequenceWriter.writeActor(note!.actor, (note!.secondActor == null) ? ":" : ",", output);
			String? second = null;
			if ((second = note!.secondActor) != null) {
				(output..writeCharCode(44));
				SequenceWriter.writeActor(second!, ":", output);
			}
			SequenceWriter.writeText(note!.text, note!.wrap, output);
		} else if ((activation = t15283_s is SequenceActivation ? t15283_s as SequenceActivation : null) != null) {
			(output..write((activation!.active ? "activate " : "deactivate ") ?? ""));
			SequenceWriter.writeId(activation!.id, "\n", 3, output);
			(output..writeCharCode(10));
		} else if ((autonumber = t15283_s is SequenceAutonumber ? t15283_s as SequenceAutonumber : null) != null) {
			SequenceWriter.writeAutonumber(autonumber!, output);
		} else if ((data = t15283_s is SequenceActorData ? t15283_s as SequenceActorData : null) != null) {
			int t15286_s;
			(output..write((((t15286_s = data!.kind) == 0) ? "links " : ((t15286_s == 1) ? "link " : ((t15286_s == 2) ? "properties " : ((t15286_s == 3) ? "details " : (throw ArgumentError("ArgumentOutOfRangeException: statement")))))) ?? ""));
			SequenceWriter.writeActor(data!.actor, ":", output);
			SequenceWriter.writeText(data!.text, null, output);
		} else if ((block = t15283_s is SequenceBlock ? t15283_s as SequenceBlock : null) != null) {
			SequenceWriter.writeBlock(block!, output, depth);
		} else {
			throw ArgumentError("ArgumentException");
		}
	}

	static void writeParticipant(SequenceParticipant participant, StringBuffer output) {
		if (participant.created) {
			(output..write("create " ?? ""));
		}
		(output..write(((participant.kind == 1) ? "actor " : "participant ") ?? ""));
		String? metadata = null;
		if ((metadata = participant.metadata) != null) {
			bool t15292_b = metadata!.contains(String.fromCharCode(125));
			if (!t15292_b) {
				int t15291_p = StateLexer.trim(chars(metadata!), 0, metadata!.length);
				Uint16List t15288_a = chars(metadata!);
				int t15289_o = t15291_p ~/ 67108864;
				int t15290_n = t15291_p % 67108864;
				t15292_b = t15290_n != metadata!.length;
			}
			if (t15292_b) {
				throw ArgumentError("ArgumentException");
			}
			SequenceWriter.checkText(metadata!);
			SequenceWriter.writeId(participant.id, "@{", 0, output);
			(((((output..write("@{ " ?? "")))..write(metadata! ?? "")))..write(" }" ?? ""));
		} else if (participant.description != null) {
			SequenceWriter.writeId(participant.id, " as x", 2, output);
		} else {
			SequenceWriter.writeId(participant.id, "\n", 3, output);
		}
		String? description = null;
		if ((description = participant.description) != null) {
			(output..write(" as" ?? ""));
			SequenceWriter.writeRestOfLine(description!, participant.wrap, output);
		} else if (participant.wrap != null) {
			throw ArgumentError("ArgumentException: Only a participant with a description has a wrap setting.");
		}
		(output..writeCharCode(10));
	}

	static void writeBox(SequenceBox box, StringBuffer output, int depth) {
		String t15294_b = box.color;
		if (t15294_b == null) {
			throw ArgumentError("ArgumentNullException: box.Color");
		}
		if ((t15294_b ?? "").isEmpty) {
			throw ArgumentError("ArgumentException: box.Color");
		}
		StringBuffer line = StringBuffer(box.color ?? "");
		if ((box.wrap != null) || (box.title != null)) {
			((((line..writeCharCode(32))..write(SequenceWriter.wrapPrefix(box.wrap) ?? "")))..write(box.title ?? ""));
		}
		String text = line.toString();
		SequenceWriter.checkLine(text, true);
		List<Uint16List?> color_a = List<Uint16List?>.filled(1, null);
		Int32List color_o = Int32List(1);
		Int32List color_n = Int32List(1);
		List<Uint16List?> title_a = List<Uint16List?>.filled(1, null);
		Int32List title_o = Int32List(1);
		Int32List title_n = Int32List(1);
		List<bool?> wrap = List<bool?>.filled(1, null);
		Uint16List t15295_a = chars(SequenceWriter.encode(text));
		SequenceBoxData.parse(t15295_a, 0, t15295_a.length, color_a, color_o, color_n, title_a, title_o, title_n, wrap);
		String readColor = (color_n[0] == 0) ? "transparent" : SequenceWriter.restore(color_a[0]!, color_o[0], color_n[0]);
		String? readTitle = (title_n[0] == 0) ? null : SequenceWriter.restore(title_a[0]!, title_o[0], title_n[0]);
		if (((readColor != box.color) || (readTitle != box.title)) || (!SequenceWriter.sameWrap(wrap[0], box.wrap))) {
			throw ArgumentError("ArgumentException");
		}
		(((((output..write("box " ?? "")))..write(text ?? "")))..writeCharCode(10));
		SequenceWriter.writeStatements(box.statements, output, depth + 1, true);
		(StringBuilderAppend.append(output, 32, depth * 2)..write("end\n" ?? ""));
	}

	static void writeMessage(SequenceMessage message, StringBuffer output) {
		int t15296_p;
		bool reverse = ((t15296_p = message.modifier) == 4) || (t15296_p == 5);
		String arrow = SequenceWriter.arrow(message.arrow);
		SequenceWriter.writeActor(message.from, reverse ? "()" : arrow, output);
		if (reverse) {
			(output..write("()" ?? ""));
		}
		(output..write(arrow ?? ""));
		int t15297_s = message.modifier;
		if (t15297_s == 1) {
			(output..writeCharCode(43));
		} else if (t15297_s == 2) {
			(output..write(((arrow.codeUnitAt(arrow.length - 1) == 45) ? " -" : "-") ?? ""));
			int t15298_p;
			if ((((t15298_p = message.to.codeUnitAt(0)) == 120) || (t15298_p == 88)) || (t15298_p == 124)) {
				(output..writeCharCode(32));
			}
		} else if ((t15297_s == 3) || (t15297_s == 5)) {
			(output..write("()" ?? ""));
		}
		SequenceWriter.writeActor(message.to, ":", output);
		SequenceWriter.writeText(message.text, message.wrap, output);
	}

	static void writeAutonumber(SequenceAutonumber autonumber, StringBuffer output) {
		(output..write("autonumber" ?? ""));
		if (!autonumber.visible) {
			if ((autonumber.start != null) || (autonumber.step != null)) {
				throw ArgumentError("ArgumentException: autonumber off has no start or step.");
			}
			(output..write(" off\n" ?? ""));
			return;
		}
		double? t15299_p;
		if ((t15299_p = autonumber.start) != null) {
			((output..writeCharCode(32))..write(SequenceWriter.number(t15299_p!) ?? ""));
			double? t15300_p;
			if ((t15300_p = autonumber.step) != null) {
				((output..writeCharCode(32))..write(SequenceWriter.number(t15300_p!) ?? ""));
			}
		} else if (autonumber.step != null) {
			throw ArgumentError("ArgumentException: An autonumber step needs a start.");
		}
		(output..writeCharCode(10));
	}

	static String number(double value) {
		String text = DoubleFormat.places(value, 2);
		if (((!value.isFinite) || (value < 0.0)) || ((doubleParse(text, 231)) != value)) {
			throw ArgumentError("ArgumentException");
		}
		return text;
	}

	static void writeBlock(SequenceBlock block, StringBuffer output, int depth) {
		int t15301_s;
		String keyword = ((t15301_s = block.kind) == 0) ? "loop" : ((t15301_s == 1) ? "rect" : ((t15301_s == 2) ? "opt" : ((t15301_s == 3) ? "alt" : ((t15301_s == 4) ? "par" : ((t15301_s == 5) ? "par_over" : ((t15301_s == 6) ? "critical" : ((t15301_s == 7) ? "break" : (throw ArgumentError("ArgumentOutOfRangeException: block")))))))));
		int t15302_s;
		String? separator = ((t15302_s = block.kind) == 3) ? "else" : (((t15302_s == 4) || (t15302_s == 5)) ? "and" : ((t15302_s == 6) ? "option" : null));
		if ((separator == null) && (block.sections.length > 0)) {
			throw ArgumentError("ArgumentException");
		}
		(output..write(keyword ?? ""));
		SequenceWriter.writeRestOfLine(block.text, block.wrap, output);
		(output..writeCharCode(10));
		SequenceWriter.writeStatements(block.statements, output, depth + 1, false);
		List<SequenceBlockSection> t15303_l = block.sections;
		int t15304_n = t15303_l.length;
		for (int t15305_i = 0; t15305_i < t15304_n; t15305_i++) {
			SequenceBlockSection section = t15303_l[t15305_i];
			{
				(StringBuilderAppend.append(output, 32, depth * 2)..write(separator ?? ""));
				SequenceWriter.writeRestOfLine(section.text, section.wrap, output);
				(output..writeCharCode(10));
				SequenceWriter.writeStatements(section.statements, output, depth + 1, false);
			}
		}
		(StringBuilderAppend.append(output, 32, depth * 2)..write("end" ?? ""));
		(output..writeCharCode(10));
	}

	static void writeActor(String id, String follow, StringBuffer output) {
		if (id == null) {
			throw ArgumentError("ArgumentNullException: id");
		}
		if ((id ?? "").isEmpty) {
			throw ArgumentError("ArgumentException: id");
		}
		SequenceWriter.checkText(id);
		String encoded = SequenceWriter.encode(id);
		Int32List length = Int32List(1);
		int t15309_p = StateLexer.trim(chars(id), 0, id.length);
		Uint16List t15306_a = chars(id);
		int t15307_o = t15309_p ~/ 67108864;
		int t15308_n = t15309_p % 67108864;
		if (((t15308_n != id.length) || (SequenceLexer.matchInitial(chars("${encoded}${follow}"), 0, "${encoded}${follow}".length, 0, length, Int32List(1)) != 46)) || (length[0] != encoded.length)) {
			throw ArgumentError("ArgumentException");
		}
		(output..write(id ?? ""));
	}

	static void writeId(String id, String follow, int next, StringBuffer output) {
		if (id == null) {
			throw ArgumentError("ArgumentNullException: id");
		}
		if ((id ?? "").isEmpty) {
			throw ArgumentError("ArgumentException: id");
		}
		SequenceWriter.checkText(id);
		String encoded = SequenceWriter.encode(id);
		String text = "${encoded}${follow}";
		Int32List length = Int32List(1);
		Int32List read = Int32List(1);
		int t15313_p = StateLexer.trim(chars(id), 0, id.length);
		Uint16List t15310_a = chars(id);
		int t15311_o = t15313_p ~/ 67108864;
		int t15312_n = t15313_p % 67108864;
		bool t15318_b = ((t15312_n != id.length) || (SequenceLexer.matchId(chars(text), 0, text.length, 0, length, read) != 46)) || (read[0] != next);
		if (!t15318_b) {
			int t15317_p = StateLexer.trim(chars(text), 0, length[0]);
			Uint16List t15314_a = chars(text);
			int t15315_o = t15317_p ~/ 67108864;
			int t15316_n = t15317_p % 67108864;
			t15318_b = t15316_n != encoded.length;
		}
		if (t15318_b) {
			throw ArgumentError("ArgumentException");
		}
		(output..write(id ?? ""));
	}

	static void writeText(String text, bool? wrap, StringBuffer output) {
		if (text == null) {
			throw ArgumentError("ArgumentNullException: text");
		}
		SequenceWriter.checkMessage(text, wrap);
		(output..writeCharCode(58));
		if ((text.length > 0) || (wrap != null)) {
			((((output..writeCharCode(32))..write(SequenceWriter.wrapPrefix(wrap) ?? "")))..write(text ?? ""));
		}
		(output..writeCharCode(10));
	}

	static void writeRestOfLine(String text, bool? wrap, StringBuffer output) {
		if (text == null) {
			throw ArgumentError("ArgumentNullException: text");
		}
		SequenceWriter.checkMessage(text, wrap);
		if ((text.length > 0) || (wrap != null)) {
			((((output..writeCharCode(32))..write(SequenceWriter.wrapPrefix(wrap) ?? "")))..write(text ?? ""));
		}
	}

	static String wrapPrefix(bool? wrap) {
		return ((wrap != null) && (wrap! == true)) ? "wrap:" : (((wrap != null) && (wrap! == false)) ? "nowrap:" : "");
	}

	static bool sameWrap(bool? a, bool? b) {
		return (a == null) ? (b == null) : ((b != null) && (a! == b!));
	}

	static void checkMessage(String text, bool? wrap) {
		SequenceWriter.checkLine(text, true);
		if ((wrap == null) && (SequenceText.wrapPrefixLength(chars(text), 0, text.length, List<bool?>.filled(1, null)) > 0)) {
			throw ArgumentError("ArgumentException");
		}
	}

	static void checkLine(String text, bool trimmed) {
		SequenceWriter.checkText(text);
		bool t15324_b = text.contains(String.fromCharCode(10));
		if (!t15324_b) {
			bool t15323_b = trimmed;
			if (t15323_b) {
				int t15322_p = StateLexer.trim(chars(text), 0, text.length);
				Uint16List t15319_a = chars(text);
				int t15320_o = t15322_p ~/ 67108864;
				int t15321_n = t15322_p % 67108864;
				t15323_b = t15321_n != text.length;
			}
			t15324_b = t15323_b;
		}
		bool t15326_b = t15324_b;
		if (!t15326_b) {
			Uint16List t15325_a = chars(SequenceWriter.encode(text));
			t15326_b = CharSpan.indexOfAnyCharSpanCharChar(t15325_a, 0, t15325_a.length, 35, 59) >= 0;
		}
		if (t15326_b) {
			throw ArgumentError("ArgumentException");
		}
	}

	static void checkAccessibility(SequenceDocument document) {
		String? title = null;
		if ((title = document.accessibilityTitle) != null) {
			SequenceWriter.checkText(title!);
			bool t15332_b = title!.contains(String.fromCharCode(10));
			if (!t15332_b) {
				int t15331_p = StateLexer.trim(chars(title!), 0, title!.length);
				Uint16List t15328_a = chars(title!);
				int t15329_o = t15331_p ~/ 67108864;
				int t15330_n = t15331_p % 67108864;
				t15332_b = t15330_n != title!.length;
			}
			if (t15332_b) {
				throw ArgumentError("ArgumentException");
			}
		}
		String? description = null;
		if ((description = document.accessibilityDescription) != null) {
			SequenceWriter.checkText(description!);
			int t15337_p = StateLexer.trim(chars(description!), 0, description!.length);
			Uint16List t15334_a = chars(description!);
			int t15335_o = t15337_p ~/ 67108864;
			int t15336_n = t15337_p % 67108864;
			if ((t15336_n != description!.length) || (description!.contains(String.fromCharCode(10)) && description!.contains(String.fromCharCode(125)))) {
				throw ArgumentError("ArgumentException");
			}
		}
	}

	static void checkText(String text) {
		if ((((text.contains(String.fromCharCode(13)) || text.contains("%%{")) || text.contains(String.fromCharCode(64258))) || text.contains("\u00b6\u00df")) || SequenceWriter.startsCommentLine(text)) {
			throw ArgumentError("ArgumentException");
		}
	}

	static bool startsCommentLine(String text) {
		for (int at = text.indexOf(String.fromCharCode(10)); at >= 0; at = text.indexOf(String.fromCharCode(10), at + 1)) {
			Uint16List rest_a = chars(text);
			int rest_o = at + 1;
			int rest_n = text.length - (at + 1);
			int space = 0;
			while ((space < rest_n) && PreambleParser.isSpace(rest_a[rest_o + space])) {
				space++;
			}
			if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o + space, rest_n - space, chars("%%"), 0, 2)) {
				return true;
			}
		}
		return false;
	}

	static void checkSemicolons(String text) {
		Uint16List t15338_a = chars(text);
		int t15339_o = 0;
		int t15340_n = text.length;
		int t15341_c = 10;
		int t15342_s = 0;
		int t15343_e = CharSpan.splitEnd(t15338_a, t15339_o, t15340_n, t15342_s, t15341_c);
		for (; t15342_s <= t15340_n; t15342_s = t15343_e + 1, t15343_e = CharSpan.splitEnd(t15338_a, t15339_o, t15340_n, t15342_s, t15341_c)) {
			{
				Uint16List line_a = chars(text);
				int line_o = t15342_s;
				int line_n = t15343_e - t15342_s;
				if (SequenceWriter.dropsSemicolon(line_a, line_o, line_n, "style") || SequenceWriter.dropsSemicolon(line_a, line_o, line_n, "classDef")) {
					throw ArgumentError("ArgumentException");
				}
			}
		}
	}

	static bool dropsSemicolon(Uint16List line_a, int line_o, int line_n, String keyword) {
		int at = CharSpan.indexOf(line_a, line_o, line_n, chars(keyword), 0, keyword.length);
		if (at < 0) {
			return false;
		}
		Uint16List rest_a = line_a;
		int rest_o = line_o + (at + keyword.length);
		int rest_n = line_n - (at + keyword.length);
		int t15344_p;
		for (int colon = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o, rest_n, 58); colon >= 0; colon = ((t15344_p = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o + (colon + 1), rest_n - (colon + 1), 58)) >= 0) ? ((colon + 1) + t15344_p) : (-1)) {
			int hash = colon + 1;
			while (((hash < rest_n) && (rest_a[rest_o + hash] != 35)) && (!PreambleParser.isSpace(rest_a[rest_o + hash]))) {
				hash++;
			}
			if (((hash < rest_n) && (rest_a[rest_o + hash] == 35)) && CharSpan.containsCharSpanChar(rest_a, rest_o + hash, rest_n - hash, 59)) {
				return true;
			}
		}
		return false;
	}

	static String encode(String text) {
		if (!text.contains(String.fromCharCode(35))) {
			return text;
		}
		int t15345_b = text.length + 8;
		StringBuffer output = StringBuffer();
		int at = 0;
		while (at < text.length) {
			int end = at + 1;
			while (((text.codeUnitAt(at) == 35) && (end < text.length)) && FlowchartText.isWordChar(text.codeUnitAt(end))) {
				end++;
			}
			if ((((text.codeUnitAt(at) == 35) && (end > (at + 1))) && (end < text.length)) && (text.codeUnitAt(end) == 59)) {
				Uint16List inner_a = chars(text);
				int inner_o = at + 1;
				int inner_n = (end - at) - 1;
				(((((output..write((CharSpan.containsAnyExceptInRange(inner_a, inner_o, inner_n, 48, 57) ? "\ufb02\u00b0" : "\ufb02\u00b0\u00b0") ?? "")))..write((String.fromCharCodes(inner_a, inner_o, inner_o + inner_n)) ?? "")))..write("\u00b6\u00df" ?? ""));
				at = end + 1;
				continue;
			}
			(output..writeCharCode(text.codeUnitAt(at)));
			at++;
		}
		return output.toString();
	}

	static String restore(Uint16List text_a, int text_o, int text_n) {
		PooledChars output = PooledChars.ofInt(text_n);
		try {
			FlowchartText.restore(text_a, text_o, text_n, output);
			int t15350_p = output.asSpan();
			Uint16List t15347_a = output._items ?? emptyU16;
			int t15348_o = t15350_p ~/ 67108864;
			int t15349_n = t15350_p % 67108864;
			return String.fromCharCodes(t15347_a, t15348_o, t15348_o + t15349_n);
		} finally {
			output.dispose();
		}
	}

	static String arrow(int arrow) {
		List<(String, int)?> t15351_l = SequenceLexer.Arrows;
		int t15352_n = t15351_l.length;
		for (int t15353_i = 0; t15353_i < t15352_n; t15353_i++) {
			(String, int) t15354_e = t15351_l[t15353_i]!;
			String pattern = t15354_e.$1;
			int value = t15354_e.$2;
			{
				if (value == arrow) {
					return pattern!;
				}
			}
		}
		throw ArgumentError("ArgumentOutOfRangeException: arrow");
	}
}
