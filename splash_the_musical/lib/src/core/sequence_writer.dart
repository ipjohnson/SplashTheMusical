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
		List<SequenceStatement> t15110_l = statements;
		int t15111_n = t15110_l.length;
		for (int t15112_i = 0; t15112_i < t15111_n; t15112_i++) {
			SequenceStatement statement = t15110_l[t15112_i];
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
		SequenceStatement t15114_s = statement;
		if ((participant = t15114_s is SequenceParticipant ? t15114_s as SequenceParticipant : null) != null) {
			SequenceWriter.writeParticipant(participant!, output);
		} else if ((destroy = t15114_s is SequenceDestroy ? t15114_s as SequenceDestroy : null) != null) {
			(output..write("destroy " ?? ""));
			SequenceWriter.writeId(destroy!.id, "\n", 3, output);
			(output..writeCharCode(10));
		} else if ((box = t15114_s is SequenceBox ? t15114_s as SequenceBox : null) != null) {
			SequenceWriter.writeBox(box!, output, depth);
		} else if ((message = t15114_s is SequenceMessage ? t15114_s as SequenceMessage : null) != null) {
			SequenceWriter.writeMessage(message!, output);
		} else if ((note = t15114_s is SequenceNote ? t15114_s as SequenceNote : null) != null) {
			int t15115_s;
			(((output..write("Note " ?? "")))..write((((t15115_s = note!.placement) == 0) ? "left of " : ((t15115_s == 1) ? "right of " : ((t15115_s == 2) ? "over " : (throw ArgumentError("ArgumentOutOfRangeException: statement"))))) ?? ""));
			SequenceWriter.writeActor(note!.actor, (note!.secondActor == null) ? ":" : ",", output);
			String? second = null;
			if ((second = note!.secondActor) != null) {
				(output..writeCharCode(44));
				SequenceWriter.writeActor(second!, ":", output);
			}
			SequenceWriter.writeText(note!.text, note!.wrap, output);
		} else if ((activation = t15114_s is SequenceActivation ? t15114_s as SequenceActivation : null) != null) {
			(output..write((activation!.active ? "activate " : "deactivate ") ?? ""));
			SequenceWriter.writeId(activation!.id, "\n", 3, output);
			(output..writeCharCode(10));
		} else if ((autonumber = t15114_s is SequenceAutonumber ? t15114_s as SequenceAutonumber : null) != null) {
			SequenceWriter.writeAutonumber(autonumber!, output);
		} else if ((data = t15114_s is SequenceActorData ? t15114_s as SequenceActorData : null) != null) {
			int t15117_s;
			(output..write((((t15117_s = data!.kind) == 0) ? "links " : ((t15117_s == 1) ? "link " : ((t15117_s == 2) ? "properties " : ((t15117_s == 3) ? "details " : (throw ArgumentError("ArgumentOutOfRangeException: statement")))))) ?? ""));
			SequenceWriter.writeActor(data!.actor, ":", output);
			SequenceWriter.writeText(data!.text, null, output);
		} else if ((block = t15114_s is SequenceBlock ? t15114_s as SequenceBlock : null) != null) {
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
			bool t15123_b = metadata!.contains(String.fromCharCode(125));
			if (!t15123_b) {
				int t15122_p = StateLexer.trim(chars(metadata!), 0, metadata!.length);
				Uint16List t15119_a = chars(metadata!);
				int t15120_o = t15122_p ~/ 67108864;
				int t15121_n = t15122_p % 67108864;
				t15123_b = t15121_n != metadata!.length;
			}
			if (t15123_b) {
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
		String t15125_b = box.color;
		if (t15125_b == null) {
			throw ArgumentError("ArgumentNullException: box.Color");
		}
		if ((t15125_b ?? "").isEmpty) {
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
		Uint16List t15126_a = chars(SequenceWriter.encode(text));
		SequenceBoxData.parse(t15126_a, 0, t15126_a.length, color_a, color_o, color_n, title_a, title_o, title_n, wrap);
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
		int t15127_p;
		bool reverse = ((t15127_p = message.modifier) == 4) || (t15127_p == 5);
		String arrow = SequenceWriter.arrow(message.arrow);
		SequenceWriter.writeActor(message.from, reverse ? "()" : arrow, output);
		if (reverse) {
			(output..write("()" ?? ""));
		}
		(output..write(arrow ?? ""));
		int t15128_s = message.modifier;
		if (t15128_s == 1) {
			(output..writeCharCode(43));
		} else if (t15128_s == 2) {
			(output..write(((arrow.codeUnitAt(arrow.length - 1) == 45) ? " -" : "-") ?? ""));
			int t15129_p;
			if ((((t15129_p = message.to.codeUnitAt(0)) == 120) || (t15129_p == 88)) || (t15129_p == 124)) {
				(output..writeCharCode(32));
			}
		} else if ((t15128_s == 3) || (t15128_s == 5)) {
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
		double? t15130_p;
		if ((t15130_p = autonumber.start) != null) {
			((output..writeCharCode(32))..write(SequenceWriter.number(t15130_p!) ?? ""));
			double? t15131_p;
			if ((t15131_p = autonumber.step) != null) {
				((output..writeCharCode(32))..write(SequenceWriter.number(t15131_p!) ?? ""));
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
		int t15132_s;
		String keyword = ((t15132_s = block.kind) == 0) ? "loop" : ((t15132_s == 1) ? "rect" : ((t15132_s == 2) ? "opt" : ((t15132_s == 3) ? "alt" : ((t15132_s == 4) ? "par" : ((t15132_s == 5) ? "par_over" : ((t15132_s == 6) ? "critical" : ((t15132_s == 7) ? "break" : (throw ArgumentError("ArgumentOutOfRangeException: block")))))))));
		int t15133_s;
		String? separator = ((t15133_s = block.kind) == 3) ? "else" : (((t15133_s == 4) || (t15133_s == 5)) ? "and" : ((t15133_s == 6) ? "option" : null));
		if ((separator == null) && (block.sections.length > 0)) {
			throw ArgumentError("ArgumentException");
		}
		(output..write(keyword ?? ""));
		SequenceWriter.writeRestOfLine(block.text, block.wrap, output);
		(output..writeCharCode(10));
		SequenceWriter.writeStatements(block.statements, output, depth + 1, false);
		List<SequenceBlockSection> t15134_l = block.sections;
		int t15135_n = t15134_l.length;
		for (int t15136_i = 0; t15136_i < t15135_n; t15136_i++) {
			SequenceBlockSection section = t15134_l[t15136_i];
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
		int t15140_p = StateLexer.trim(chars(id), 0, id.length);
		Uint16List t15137_a = chars(id);
		int t15138_o = t15140_p ~/ 67108864;
		int t15139_n = t15140_p % 67108864;
		if (((t15139_n != id.length) || (SequenceLexer.matchInitial(chars("${encoded}${follow}"), 0, "${encoded}${follow}".length, 0, length, Int32List(1)) != 46)) || (length[0] != encoded.length)) {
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
		int t15144_p = StateLexer.trim(chars(id), 0, id.length);
		Uint16List t15141_a = chars(id);
		int t15142_o = t15144_p ~/ 67108864;
		int t15143_n = t15144_p % 67108864;
		bool t15149_b = ((t15143_n != id.length) || (SequenceLexer.matchId(chars(text), 0, text.length, 0, length, read) != 46)) || (read[0] != next);
		if (!t15149_b) {
			int t15148_p = StateLexer.trim(chars(text), 0, length[0]);
			Uint16List t15145_a = chars(text);
			int t15146_o = t15148_p ~/ 67108864;
			int t15147_n = t15148_p % 67108864;
			t15149_b = t15147_n != encoded.length;
		}
		if (t15149_b) {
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
		bool t15155_b = text.contains(String.fromCharCode(10));
		if (!t15155_b) {
			bool t15154_b = trimmed;
			if (t15154_b) {
				int t15153_p = StateLexer.trim(chars(text), 0, text.length);
				Uint16List t15150_a = chars(text);
				int t15151_o = t15153_p ~/ 67108864;
				int t15152_n = t15153_p % 67108864;
				t15154_b = t15152_n != text.length;
			}
			t15155_b = t15154_b;
		}
		bool t15157_b = t15155_b;
		if (!t15157_b) {
			Uint16List t15156_a = chars(SequenceWriter.encode(text));
			t15157_b = CharSpan.indexOfAnyCharSpanCharChar(t15156_a, 0, t15156_a.length, 35, 59) >= 0;
		}
		if (t15157_b) {
			throw ArgumentError("ArgumentException");
		}
	}

	static void checkAccessibility(SequenceDocument document) {
		String? title = null;
		if ((title = document.accessibilityTitle) != null) {
			SequenceWriter.checkText(title!);
			bool t15163_b = title!.contains(String.fromCharCode(10));
			if (!t15163_b) {
				int t15162_p = StateLexer.trim(chars(title!), 0, title!.length);
				Uint16List t15159_a = chars(title!);
				int t15160_o = t15162_p ~/ 67108864;
				int t15161_n = t15162_p % 67108864;
				t15163_b = t15161_n != title!.length;
			}
			if (t15163_b) {
				throw ArgumentError("ArgumentException");
			}
		}
		String? description = null;
		if ((description = document.accessibilityDescription) != null) {
			SequenceWriter.checkText(description!);
			int t15168_p = StateLexer.trim(chars(description!), 0, description!.length);
			Uint16List t15165_a = chars(description!);
			int t15166_o = t15168_p ~/ 67108864;
			int t15167_n = t15168_p % 67108864;
			if ((t15167_n != description!.length) || (description!.contains(String.fromCharCode(10)) && description!.contains(String.fromCharCode(125)))) {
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
		Uint16List t15169_a = chars(text);
		int t15170_o = 0;
		int t15171_n = text.length;
		int t15172_c = 10;
		int t15173_s = 0;
		int t15174_e = CharSpan.splitEnd(t15169_a, t15170_o, t15171_n, t15173_s, t15172_c);
		for (; t15173_s <= t15171_n; t15173_s = t15174_e + 1, t15174_e = CharSpan.splitEnd(t15169_a, t15170_o, t15171_n, t15173_s, t15172_c)) {
			{
				Uint16List line_a = chars(text);
				int line_o = t15173_s;
				int line_n = t15174_e - t15173_s;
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
		int t15175_p;
		for (int colon = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o, rest_n, 58); colon >= 0; colon = ((t15175_p = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o + (colon + 1), rest_n - (colon + 1), 58)) >= 0) ? ((colon + 1) + t15175_p) : (-1)) {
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
		int t15176_b = text.length + 8;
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
			int t15181_p = output.asSpan();
			Uint16List t15178_a = output._items ?? emptyU16;
			int t15179_o = t15181_p ~/ 67108864;
			int t15180_n = t15181_p % 67108864;
			return String.fromCharCodes(t15178_a, t15179_o, t15179_o + t15180_n);
		} finally {
			output.dispose();
		}
	}

	static String arrow(int arrow) {
		List<(String, int)?> t15182_l = SequenceLexer.Arrows;
		int t15183_n = t15182_l.length;
		for (int t15184_i = 0; t15184_i < t15183_n; t15184_i++) {
			(String, int) t15185_e = t15182_l[t15184_i]!;
			String pattern = t15185_e.$1;
			int value = t15185_e.$2;
			{
				if (value == arrow) {
					return pattern!;
				}
			}
		}
		throw ArgumentError("ArgumentOutOfRangeException: arrow");
	}
}
