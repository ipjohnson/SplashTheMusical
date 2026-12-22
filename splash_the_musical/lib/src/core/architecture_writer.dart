// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class ArchitectureWriter {

	static void write(ArchitectureDocument document, StringBuffer output) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (output == null) {
			throw ArgumentError("ArgumentNullException: output");
		}
		StringBuffer body = StringBuffer();
		(body..write("architecture-beta\n" ?? ""));
		String? title = null;
		if ((title = document.diagramTitle) != null) {
			String line = (title!.length > 0) ? "title ${title!}" : "title";
			ArchitectureWriter.checkLine(line, title!, 16);
			(((((body..write("    " ?? "")))..write(line ?? "")))..writeCharCode(10));
		}
		String? accTitle = null;
		if ((accTitle = document.accessibilityTitle) != null) {
			ArchitectureWriter.checkLine("accTitle: ${accTitle!}", accTitle!, 15);
		}
		String? accDescr = null;
		if ((accDescr = document.accessibilityDescription) != null) {
			ArchitectureWriter.checkLine((CharSpan.indexOfAnyCharSpanCharChar(chars(accDescr!), 0, accDescr!.length, 13, 10) < 0) ? "accDescr: ${accDescr!}" : "accDescr {\n${accDescr!}\n}", accDescr!, 14);
		}
		PreambleWriter.writeAccessibility(body, document, "    ");
		List<ArchitectureGroup> t7071_l = document.groups;
		int t7072_n = t7071_l.length;
		for (int t7073_i = 0; t7073_i < t7072_n; t7073_i++) {
			ArchitectureGroup group = t7071_l[t7073_i];
			{
				(((body..write("    " ?? "")))..write("group " ?? ""));
				ArchitectureWriter.writeId(body, group.id, (group.icon != null) ? "(" : ((group.title != null) ? "[" : ((group.parent != null) ? " " : "\n")));
				ArchitectureWriter.writeIcon(body, group.icon);
				ArchitectureWriter.writeTitle(body, group.title);
				ArchitectureWriter.writeParent(body, group.parent);
			}
		}
		List<ArchitectureService> t7074_l = document.services;
		int t7075_n = t7074_l.length;
		for (int t7076_i = 0; t7076_i < t7075_n; t7076_i++) {
			ArchitectureService service = t7074_l[t7076_i];
			{
				(((body..write("    " ?? "")))..write("service " ?? ""));
				ArchitectureWriter.writeId(body, service.id, (service.icon != null) ? "(" : ((service.title != null) ? "[" : " "));
				if (service.iconText != null) {
					if (service.icon != null) {
						throw ArgumentError("ArgumentException");
					}
					(body..writeCharCode(32));
					ArchitectureWriter.writeString(body, service.iconText!);
				}
				ArchitectureWriter.writeIcon(body, service.icon);
				ArchitectureWriter.writeTitle(body, service.title);
				ArchitectureWriter.writeParent(body, service.parent);
			}
		}
		List<ArchitectureJunction> t7077_l = document.junctions;
		int t7078_n = t7077_l.length;
		for (int t7079_i = 0; t7079_i < t7078_n; t7079_i++) {
			ArchitectureJunction junction = t7077_l[t7079_i];
			{
				(((body..write("    " ?? "")))..write("junction " ?? ""));
				ArchitectureWriter.writeId(body, junction.id, (junction.parent != null) ? " " : "\n");
				ArchitectureWriter.writeParent(body, junction.parent);
			}
		}
		List<ArchitectureEdge> t7080_l = document.edges;
		int t7081_n = t7080_l.length;
		for (int t7082_i = 0; t7082_i < t7081_n; t7082_i++) {
			ArchitectureEdge edge = t7080_l[t7082_i];
			{
				ArchitectureWriter.writeEdge(body, edge);
			}
		}
		List<ArchitectureAlignment> t7083_l = document.alignments;
		int t7084_n = t7083_l.length;
		for (int t7085_i = 0; t7085_i < t7084_n; t7085_i++) {
			ArchitectureAlignment alignment = t7083_l[t7085_i];
			{
				if (alignment.members.length < 2) {
					throw ArgumentError("ArgumentException: An align statement needs at least two members.");
				}
				(((body..write("    " ?? "")))..write(((alignment.direction == 0) ? "align row" : "align column") ?? ""));
				for (int i = 0; i < alignment.members.length; i++) {
					(body..writeCharCode(32));
					ArchitectureWriter.writeId(body, alignment.members[i], ((i + 1) < alignment.members.length) ? " " : "\n");
				}
				(body..writeCharCode(10));
			}
		}
		String written = body.toString();
		if ((written.contains("\ufb02\u00b0") || written.contains("\u00b6\u00df")) || (!ArchitectureWriter.survives(written))) {
			throw ArgumentError("ArgumentException");
		}
		(output..write(written ?? ""));
	}

	static void writeEdge(StringBuffer body, ArchitectureEdge edge) {
		(body..write("    " ?? ""));
		ArchitectureWriter.writeId(body, edge.lhsId, edge.lhsGroup ? "{group}:" : ":");
		if (edge.lhsGroup) {
			(body..write("{group}" ?? ""));
		}
		(((body..writeCharCode(58))..writeCharCode(ArchitectureWriter.letter(edge.lhsDir)))..writeCharCode(32));
		if (edge.lhsInto) {
			(body..writeCharCode(60));
		}
		String? title = null;
		if ((title = edge.title) != null) {
			(body..writeCharCode(45));
			ArchitectureWriter.writeTitle(body, title!);
			(body..writeCharCode(45));
		} else {
			(body..write("--" ?? ""));
		}
		if (edge.rhsInto) {
			(body..writeCharCode(62));
		}
		(((body..writeCharCode(32))..writeCharCode(ArchitectureWriter.letter(edge.rhsDir)))..writeCharCode(58));
		ArchitectureWriter.writeId(body, edge.rhsId, edge.rhsGroup ? "{group}\n" : "\n");
		if (edge.rhsGroup) {
			(body..write("{group}" ?? ""));
		}
		(body..writeCharCode(10));
	}

	static int letter(int direction) {
		return (direction == 0) ? 76 : ((direction == 1) ? 82 : ((direction == 2) ? 84 : ((direction == 3) ? 66 : (throw ArgumentError("ArgumentOutOfRangeException: direction")))));
	}

	static void writeId(StringBuffer body, String id, String next) {
		if (id == null) {
			throw ArgumentError("ArgumentNullException: id");
		}
		String text = "${id}${next}";
		List<int?> kind = List<int?>.filled(1, null);
		Int32List length = Int32List(1);
		if (((!ArchitectureLexer.matchCharSpanOutNullableArchitectureTokenKindOutInt(chars(text), 0, text.length, kind, length)) || ((kind[0] == null) || (kind[0]! != 18))) || (length[0] != id.length)) {
			throw ArgumentError("ArgumentException");
		}
		(body..write(id ?? ""));
	}

	static void writeParent(StringBuffer body, String? parent) {
		if (parent != null) {
			(body..write(" in " ?? ""));
			ArchitectureWriter.writeId(body, parent!, "\n");
		}
		(body..writeCharCode(10));
	}

	static void writeIcon(StringBuffer body, String? icon) {
		if (icon == null) {
			return;
		}
		String text = "(${icon!})";
		if (ArchitectureLexer.icon(chars(text), 0, text.length) != text.length) {
			throw ArgumentError("ArgumentException");
		}
		(body..write(text ?? ""));
	}

	static void writeTitle(StringBuffer body, String? title) {
		if (title == null) {
			return;
		}
		List<String?> forms = <String?>["[${title!}]", "[\"${StringReplace.replaceStringStringString(title!, "\"", "\\\"")}\"]", "['${StringReplace.replaceStringStringString(title!, "'", "\\'")}']"];
		int t7087_p;
		for (int i = ((title!.length > 0) && (((t7087_p = title!.codeUnitAt(0)) == 34) || (t7087_p == 39))) ? 1 : 0; i < forms.length; i++) {
			if (ArchitectureWriter.readsBack(forms[i]!, title!)) {
				(body..write(forms[i]! ?? ""));
				return;
			}
		}
		throw ArgumentError("ArgumentException");
	}

	static bool readsBack(String text, String title) {
		if (ArchitectureLexer.archTitle(chars(text), 0, text.length) != text.length) {
			return false;
		}
		PooledChars read = PooledChars.ofInt(text.length);
		try {
			ArchitectureParser.readTitle(chars(text), 0, text.length, read);
			int t7092_p = read.asSpan();
			Uint16List t7089_a = read._items ?? emptyU16;
			int t7090_o = t7092_p ~/ 67108864;
			int t7091_n = t7092_p % 67108864;
			return CharSpan.sequenceEqual(t7089_a, t7090_o, t7091_n, chars(title), 0, title.length);
		} finally {
			read.dispose();
		}
	}

	static void writeString(StringBuffer body, String value) {
		(body..writeCharCode(34));
		String t7093_l = value;
		int t7094_n = t7093_l.length;
		for (int t7095_i = 0; t7095_i < t7094_n; t7095_i++) {
			int c = t7093_l.codeUnitAt(t7095_i);
			{
				if (c == 34) {
					(body..write("\\\"" ?? ""));
				} else if (c == 92) {
					(body..write("\\\\" ?? ""));
				} else if (c == 10) {
					(body..write("\\n" ?? ""));
				} else if (c == 13) {
					(body..write("\\r" ?? ""));
				} else {
					(body..writeCharCode(c));
				}
			}
		}
		(body..writeCharCode(34));
	}

	static void checkLine(String statement, String value, int kind) {
		PooledChars read = PooledChars.ofInt(statement.length);
		try {
			int length = (kind == 16) ? CommonTerminals.title(chars(statement), 0, statement.length) : ((kind == 15) ? CommonTerminals.accTitle(chars(statement), 0, statement.length) : CommonTerminals.accDescr(chars(statement), 0, statement.length));
			if (length == statement.length) {
				if (kind == 16) {
					CommonTerminals.titleValue(chars(statement), 0, statement.length, read);
				} else if (kind == 15) {
					CommonTerminals.accTitleValue(chars(statement), 0, statement.length, read);
				} else {
					CommonTerminals.accDescrValue(chars(statement), 0, statement.length, read);
				}
			}
			bool t7101_b = length != statement.length;
			if (!t7101_b) {
				int t7100_p = read.asSpan();
				Uint16List t7097_a = read._items ?? emptyU16;
				int t7098_o = t7100_p ~/ 67108864;
				int t7099_n = t7100_p % 67108864;
				t7101_b = !CharSpan.sequenceEqual(t7097_a, t7098_o, t7099_n, chars(value), 0, value.length);
			}
			if (t7101_b) {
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
			int t7106_p = prepared.asSpan();
			Uint16List t7103_a = prepared._items ?? emptyU16;
			int t7104_o = t7106_p ~/ 67108864;
			int t7105_n = t7106_p % 67108864;
			FlowchartText.restore(t7103_a, t7104_o, t7105_n, restored);
			int t7110_p = restored.asSpan();
			Uint16List t7107_a = restored._items ?? emptyU16;
			int t7108_o = t7110_p ~/ 67108864;
			int t7109_n = t7110_p % 67108864;
			return CharSpan.sequenceEqual(t7107_a, t7108_o, t7109_n, chars("${text}\n"), 0, "${text}\n".length);
		} finally {
			prepared.dispose();
			restored.dispose();
		}
	}
}
