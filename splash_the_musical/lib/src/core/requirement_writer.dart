// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class RequirementWriter {

	static void write(RequirementDocument document, StringBuffer output) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (output == null) {
			throw ArgumentError("ArgumentNullException: output");
		}
		int start = output.length;
		(output..write("requirementDiagram\n" ?? ""));
		PreambleWriter.writeAccessibility(output, document, "  ");
		List<int> directions = <int>[];
		List<RequirementStatement> t14384_l = document.statements;
		int t14385_n = t14384_l.length;
		for (int t14386_i = 0; t14386_i < t14385_n; t14386_i++) {
			RequirementStatement statement = t14384_l[t14386_i];
			{
				(output..write("  " ?? ""));
				RequirementWriter.writeStatement(statement, output, directions);
				(output..writeCharCode(10));
			}
		}
		String text = StringBuilderMembers.substring(output, start, output.length - start);
		RequirementWriter.checkDirections(text, directions, start);
		RequirementWriter.checkSemicolons(text);
	}

	static void writeStatement(RequirementStatement statement, StringBuffer output, List<int> directions) {
		RequirementDefinition? definition = null;
		RequirementElement? element = null;
		RequirementRelationship? relationship = null;
		RequirementClassDefinition? definition_2 = null;
		RequirementStyle? style = null;
		RequirementClassAssignment? assignment = null;
		RequirementDirection? direction = null;
		RequirementStatement t14387_s = statement;
		if ((definition = t14387_s is RequirementDefinition ? t14387_s as RequirementDefinition : null) != null) {
			(((output..write(RequirementWriter.keyword(definition!.kind) ?? "")))..writeCharCode(32));
			RequirementWriter.writeString(definition!.name, output);
			RequirementWriter.writeClasses(definition!.classes, output);
			(output..write(" {\n" ?? ""));
			RequirementWriter.writeField("id", definition!.id, output);
			RequirementWriter.writeField("text", definition!.text, output);
			int? t14388_p;
			if ((t14388_p = definition!.risk) != null) {
				(((((output..write("    risk: " ?? "")))..write(RequirementWriter.risk(t14388_p!) ?? "")))..writeCharCode(10));
			}
			int? t14389_p;
			if ((t14389_p = definition!.verifyMethod) != null) {
				(((((output..write("    verifymethod: " ?? "")))..write(RequirementWriter.verifyMethod(t14389_p!) ?? "")))..writeCharCode(10));
			}
			(output..write("  }" ?? ""));
		} else if ((element = t14387_s is RequirementElement ? t14387_s as RequirementElement : null) != null) {
			(output..write("element " ?? ""));
			RequirementWriter.writeString(element!.name, output);
			RequirementWriter.writeClasses(element!.classes, output);
			(output..write(" {\n" ?? ""));
			RequirementWriter.writeField("type", element!.type, output);
			RequirementWriter.writeField("docref", element!.docRef, output);
			(output..write("  }" ?? ""));
		} else if ((relationship = t14387_s is RequirementRelationship ? t14387_s as RequirementRelationship : null) != null) {
			RequirementWriter.writeString(relationship!.source, output);
			(((((output..write(" - " ?? "")))..write(RequirementWriter.relationship(relationship!.type) ?? "")))..write(" -> " ?? ""));
			RequirementWriter.writeString(relationship!.target, output);
		} else if ((definition_2 = t14387_s is RequirementClassDefinition ? t14387_s as RequirementClassDefinition : null) != null) {
			(output..write("classDef " ?? ""));
			RequirementWriter.writeStyleIds(definition_2!.names, output);
			(output..writeCharCode(32));
			RequirementWriter.writeStyles(definition_2!.styles, output);
		} else if ((style = t14387_s is RequirementStyle ? t14387_s as RequirementStyle : null) != null) {
			(output..write("style " ?? ""));
			RequirementWriter.writeStyleIds(style!.ids, output);
			(output..writeCharCode(32));
			RequirementWriter.writeStyles(style!.styles, output);
		} else if ((assignment = t14387_s is RequirementClassAssignment ? t14387_s as RequirementClassAssignment : null) != null) {
			(output..write("class " ?? ""));
			RequirementWriter.writeStyleIds(assignment!.ids, output);
			(output..writeCharCode(32));
			RequirementWriter.writeStyleIds(assignment!.classes, output);
		} else if ((direction = t14387_s is RequirementDirection ? t14387_s as RequirementDirection : null) != null) {
			String t14390_p;
			if (!(((((t14390_p = direction!.direction) == "TB") || (t14390_p == "BT")) || (t14390_p == "RL")) || (t14390_p == "LR"))) {
				throw ArgumentError("ArgumentException");
			}
			directions.add(output.length);
			(((output..write("direction " ?? "")))..write(direction!.direction ?? ""));
		} else {
			throw ArgumentError("ArgumentException");
		}
	}

	static void writeField(String name, String? value, StringBuffer output) {
		if (value == null) {
			return;
		}
		(((((output..write("    " ?? "")))..write(name ?? "")))..write(": " ?? ""));
		RequirementWriter.writeString(value!, output);
		(output..writeCharCode(10));
	}

	static void writeClasses(List<String>? classes, StringBuffer output) {
		if (classes == null) {
			return;
		}
		if (classes!.length == 0) {
			throw ArgumentError("ArgumentException: A class list needs a class.");
		}
		(output..write(":::" ?? ""));
		for (int i = 0; i < classes!.length; i++) {
			if (i > 0) {
				(output..writeCharCode(44));
			}
			RequirementWriter.writeString(classes![i], output);
		}
	}

	static void writeString(String text, StringBuffer output) {
		if (text == null) {
			throw ArgumentError("ArgumentNullException: text");
		}
		if (RequirementLexer.isUnquoted(chars(text), 0, text.length)) {
			RequirementWriter.checkText(text);
			(output..write(text ?? ""));
			return;
		}
		RequirementWriter.writeQuoted(text, output);
	}

	static void writeQuoted(String text, StringBuffer output) {
		if (((text.length == 0) || text.contains(String.fromCharCode(34))) || (text.codeUnitAt(text.length - 1) == 61)) {
			throw ArgumentError("ArgumentException");
		}
		RequirementWriter.checkText(text);
		((((output..writeCharCode(34))..write(text ?? "")))..writeCharCode(34));
	}

	static void writeStyleIds(List<String> ids, StringBuffer output) {
		if (ids.length == 0) {
			throw ArgumentError("ArgumentException: An id list needs an id.");
		}
		for (int i = 0; i < ids.length; i++) {
			if (i > 0) {
				(output..writeCharCode(44));
			}
			if (RequirementLexer.isAlpha(chars(ids[i]), 0, ids[i].length)) {
				(output..write(ids[i] ?? ""));
			} else {
				RequirementWriter.writeQuoted(ids[i], output);
			}
		}
	}

	static void writeStyles(List<String> styles, StringBuffer output) {
		if (styles.length == 0) {
			throw ArgumentError("ArgumentException: A style statement needs a style.");
		}
		for (int i = 0; i < styles.length; i++) {
			String style = styles[i];
			int hash = style.indexOf(String.fromCharCode(35));
			if (((style.length == 0) || (!RequirementWriter.styleChars(style))) || ((hash >= 0) && (style.indexOf(String.fromCharCode(59), hash) >= 0))) {
				throw ArgumentError("ArgumentException");
			}
			(((output..write(((i > 0) ? "," : "") ?? "")))..write(style ?? ""));
		}
	}

	static void checkText(String text) {
		if ((((text.contains(String.fromCharCode(13)) || text.contains("%%{")) || text.contains("\ufb02\u00b0")) || text.contains("\u00b6\u00df")) || RequirementWriter.startsCommentLine(text)) {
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

	static void checkDirections(String text, List<int> directions, int start) {
		for (int at = StringIgnoreCase.indexOfIgnoreCaseStringString(text, "direction"); at >= 0; at = StringIgnoreCase.indexOfIgnoreCaseStringStringInt(text, "direction", at + 1)) {
			if (directions.contains(start + at)) {
				continue;
			}
			int space = at + 9;
			while ((space < text.length) && PreambleParser.isSpace(text.codeUnitAt(space))) {
				space++;
			}
			Uint16List next_a = chars(text);
			int next_o = space;
			int next_n = text.length - space;
			if (((space > (at + 9)) && (next_n >= 2)) && (((CharSpan.startsWithIgnoreCase(next_a, next_o, next_n, chars("TB"), 0, 2) || CharSpan.startsWithIgnoreCase(next_a, next_o, next_n, chars("BT"), 0, 2)) || CharSpan.startsWithIgnoreCase(next_a, next_o, next_n, chars("RL"), 0, 2)) || CharSpan.startsWithIgnoreCase(next_a, next_o, next_n, chars("LR"), 0, 2))) {
				throw ArgumentError("ArgumentException");
			}
		}
	}

	static void checkSemicolons(String text) {
		Uint16List t14391_a = chars(text);
		int t14392_o = 0;
		int t14393_n = text.length;
		int t14394_c = 10;
		int t14395_s = 0;
		int t14396_e = CharSpan.splitEnd(t14391_a, t14392_o, t14393_n, t14395_s, t14394_c);
		for (; t14395_s <= t14393_n; t14395_s = t14396_e + 1, t14396_e = CharSpan.splitEnd(t14391_a, t14392_o, t14393_n, t14395_s, t14394_c)) {
			{
				Uint16List line_a = chars(text);
				int line_o = t14395_s;
				int line_n = t14396_e - t14395_s;
				if (RequirementWriter.dropsSemicolon(line_a, line_o, line_n, "style") || RequirementWriter.dropsSemicolon(line_a, line_o, line_n, "classDef")) {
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
		int t14397_p;
		for (int colon = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o, rest_n, 58); colon >= 0; colon = ((t14397_p = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o + (colon + 1), rest_n - (colon + 1), 58)) >= 0) ? ((colon + 1) + t14397_p) : (-1)) {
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

	static String keyword(int kind) {
		return (kind == 0) ? "requirement" : ((kind == 1) ? "functionalRequirement" : ((kind == 2) ? "interfaceRequirement" : ((kind == 3) ? "performanceRequirement" : ((kind == 4) ? "physicalRequirement" : ((kind == 5) ? "designConstraint" : (throw ArgumentError("ArgumentOutOfRangeException: kind")))))));
	}

	static String risk(int risk) {
		return (risk == 0) ? "low" : ((risk == 1) ? "medium" : ((risk == 2) ? "high" : (throw ArgumentError("ArgumentOutOfRangeException: risk"))));
	}

	static String verifyMethod(int method) {
		return (method == 0) ? "analysis" : ((method == 1) ? "demonstration" : ((method == 2) ? "inspection" : ((method == 3) ? "test" : (throw ArgumentError("ArgumentOutOfRangeException: method")))));
	}

	static String relationship(int type) {
		return (type == 0) ? "contains" : ((type == 1) ? "copies" : ((type == 2) ? "derives" : ((type == 3) ? "satisfies" : ((type == 4) ? "verifies" : ((type == 5) ? "refines" : ((type == 6) ? "traces" : (throw ArgumentError("ArgumentOutOfRangeException: type"))))))));
	}

	static bool styleChars(String style) {
		String t14398_l = style;
		int t14399_n = t14398_l.length;
		for (int t14400_i = 0; t14400_i < t14399_n; t14400_i++) {
			int c = t14398_l.codeUnitAt(t14400_i);
			{
				if ((!FlowchartText.isWordChar(c)) && (!((((c == 58) || (c == 45)) || (c == 35)) || (c == 59)))) {
					return false;
				}
			}
		}
		return true;
	}
}
