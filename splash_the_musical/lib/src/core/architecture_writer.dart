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
		List<ArchitectureGroup> t7123_l = document.groups;
		int t7124_n = t7123_l.length;
		for (int t7125_i = 0; t7125_i < t7124_n; t7125_i++) {
			ArchitectureGroup group = t7123_l[t7125_i];
			{
				(((body..write("    " ?? "")))..write("group " ?? ""));
				ArchitectureWriter.writeId(body, group.id, (group.icon != null) ? "(" : ((group.title != null) ? "[" : ((group.parent != null) ? " " : "\n")));
				ArchitectureWriter.writeIcon(body, group.icon);
				ArchitectureWriter.writeTitle(body, group.title);
				ArchitectureWriter.writeParent(body, group.parent);
			}
		}
		List<ArchitectureService> t7126_l = document.services;
		int t7127_n = t7126_l.length;
		for (int t7128_i = 0; t7128_i < t7127_n; t7128_i++) {
			ArchitectureService service = t7126_l[t7128_i];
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
		List<ArchitectureJunction> t7129_l = document.junctions;
		int t7130_n = t7129_l.length;
		for (int t7131_i = 0; t7131_i < t7130_n; t7131_i++) {
			ArchitectureJunction junction = t7129_l[t7131_i];
			{
				(((body..write("    " ?? "")))..write("junction " ?? ""));
				ArchitectureWriter.writeId(body, junction.id, (junction.parent != null) ? " " : "\n");
				ArchitectureWriter.writeParent(body, junction.parent);
			}
		}
		List<ArchitectureEdge> t7132_l = document.edges;
		int t7133_n = t7132_l.length;
		for (int t7134_i = 0; t7134_i < t7133_n; t7134_i++) {
			ArchitectureEdge edge = t7132_l[t7134_i];
			{
				ArchitectureWriter.writeEdge(body, edge);
			}
		}
		List<ArchitectureAlignment> t7135_l = document.alignments;
		int t7136_n = t7135_l.length;
		for (int t7137_i = 0; t7137_i < t7136_n; t7137_i++) {
			ArchitectureAlignment alignment = t7135_l[t7137_i];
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
		int t7139_p;
		for (int i = ((title!.length > 0) && (((t7139_p = title!.codeUnitAt(0)) == 34) || (t7139_p == 39))) ? 1 : 0; i < forms.length; i++) {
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
			int t7144_p = read.asSpan();
			Uint16List t7141_a = read._items ?? emptyU16;
			int t7142_o = t7144_p ~/ 67108864;
			int t7143_n = t7144_p % 67108864;
			return CharSpan.sequenceEqual(t7141_a, t7142_o, t7143_n, chars(title), 0, title.length);
		} finally {
			read.dispose();
		}
	}

	static void writeString(StringBuffer body, String value) {
		(body..writeCharCode(34));
		String t7145_l = value;
		int t7146_n = t7145_l.length;
		for (int t7147_i = 0; t7147_i < t7146_n; t7147_i++) {
			int c = t7145_l.codeUnitAt(t7147_i);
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
			bool t7153_b = length != statement.length;
			if (!t7153_b) {
				int t7152_p = read.asSpan();
				Uint16List t7149_a = read._items ?? emptyU16;
				int t7150_o = t7152_p ~/ 67108864;
				int t7151_n = t7152_p % 67108864;
				t7153_b = !CharSpan.sequenceEqual(t7149_a, t7150_o, t7151_n, chars(value), 0, value.length);
			}
			if (t7153_b) {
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
			int t7158_p = prepared.asSpan();
			Uint16List t7155_a = prepared._items ?? emptyU16;
			int t7156_o = t7158_p ~/ 67108864;
			int t7157_n = t7158_p % 67108864;
			FlowchartText.restore(t7155_a, t7156_o, t7157_n, restored);
			int t7162_p = restored.asSpan();
			Uint16List t7159_a = restored._items ?? emptyU16;
			int t7160_o = t7162_p ~/ 67108864;
			int t7161_n = t7162_p % 67108864;
			return CharSpan.sequenceEqual(t7159_a, t7160_o, t7161_n, chars("${text}\n"), 0, "${text}\n".length);
		} finally {
			prepared.dispose();
			restored.dispose();
		}
	}
}
