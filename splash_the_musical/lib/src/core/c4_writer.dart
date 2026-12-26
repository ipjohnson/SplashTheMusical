// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class C4Writer {

	static void write(C4Document document, StringBuffer output) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (output == null) {
			throw ArgumentError("ArgumentNullException: output");
		}
		if (document.accessibilityTitle != null) {
			throw ArgumentError("ArgumentException: A C4 diagram has no accessibility title. Its accTitle sets DiagramTitle.");
		}
		if (((document.statements.length == 0) && (document.diagramTitle == null)) && (document.accessibilityDescription == null)) {
			throw ArgumentError("ArgumentException: A C4 diagram needs a statement, a title or a description.");
		}
		int start = output.length;
		(((output..write(C4Writer.header(document.kind) ?? "")))..writeCharCode(10));
		String? title = null;
		if ((title = document.diagramTitle) != null) {
			C4Writer.writeTitle(title!, output);
		}
		String? description = null;
		if ((description = document.accessibilityDescription) != null) {
			C4Writer.writeDescription(description!, output);
		}
		C4Writer.writeStatements(document.statements, output, 1);
		String text = StringBuilderMembers.substring(output, start, output.length - start);
		C4Writer.checkPrepared(text);
		C4Writer.checkDirections(text);
	}

	static void writeTitle(String title, StringBuffer output) {
		if (C4Writer.isLineText(title)) {
			(((((output..write("  title " ?? "")))..write(title ?? "")))..writeCharCode(10));
		} else if (C4Writer.isTrimmedLine(title)) {
			(((((output..write("  accTitle: " ?? "")))..write(title ?? "")))..writeCharCode(10));
		} else {
			throw ArgumentError("ArgumentException");
		}
	}

	static void writeDescription(String description, StringBuffer output) {
		if (C4Writer.isLineText(description)) {
			(((((output..write("  accDescription " ?? "")))..write(description ?? "")))..writeCharCode(10));
		} else if (C4Writer.isTrimmedLine(description)) {
			(((((output..write("  accDescr: " ?? "")))..write(description ?? "")))..writeCharCode(10));
		} else {
			bool t7904_b = description.length > 0;
			if (t7904_b) {
				int t7903_p = StateLexer.trim(chars(description), 0, description.length);
				Uint16List t7900_a = chars(description);
				int t7901_o = t7903_p ~/ 67108864;
				int t7902_n = t7903_p % 67108864;
				t7904_b = t7902_n == description.length;
			}
			if (t7904_b && (!description.contains(String.fromCharCode(125)))) {
				(((((output..write("  accDescr {\n" ?? "")))..write(description ?? "")))..write("\n  }\n" ?? ""));
			} else {
				throw ArgumentError("ArgumentException");
			}
		}
	}

	static void writeStatements(List<C4Statement> statements, StringBuffer output, int depth) {
		List<C4Statement> t7905_l = statements;
		int t7906_n = t7905_l.length;
		for (int t7907_i = 0; t7907_i < t7906_n; t7907_i++) {
			C4Statement statement = t7905_l[t7907_i];
			{
				if (statement == null) {
					throw ArgumentError("ArgumentNullException: statement");
				}
				(StringBuilderAppend.append(output, 32, depth * 2)..write(C4Writer.macro(statement) ?? ""));
				C4Writer.writeArguments(statement.arguments_, output);
				C4Boundary? boundary = null;
				if ((boundary = statement is C4Boundary ? statement as C4Boundary : null) != null) {
					if (boundary!.statements.length == 0) {
						throw ArgumentError("ArgumentException: A boundary needs a statement inside its braces.");
					}
					(output..write(" {\n" ?? ""));
					C4Writer.writeStatements(boundary!.statements, output, depth + 1);
					(StringBuilderAppend.append(output, 32, depth * 2)..writeCharCode(125));
				}
				(output..writeCharCode(10));
			}
		}
	}

	static void writeArguments(List<C4Argument> arguments_, StringBuffer output) {
		if (arguments_.length == 0) {
			throw ArgumentError("ArgumentException: A macro call needs an argument.");
		}
		(output..writeCharCode(40));
		for (int i = 0; i < arguments_.length; i++) {
			C4Argument argument = arguments_[i];
			if (argument == null) {
				throw ArgumentError("ArgumentNullException: argument");
			}
			if (i > 0) {
				(output..write(", " ?? ""));
			}
			C4Writer.checkTrimmed(argument.value);
			String? name = null;
			if ((name = argument.name) != null) {
				C4Writer.checkTrimmed(name!);
				if (name!.contains(String.fromCharCode(61)) || argument.value.contains(String.fromCharCode(34))) {
					throw ArgumentError("ArgumentException");
				}
				((((((((output..writeCharCode(36))..write(name! ?? "")))..write("=\"" ?? "")))..write(((argument.value.length == 0) ? " " : argument.value) ?? "")))..writeCharCode(34));
			} else if (!argument.value.contains(String.fromCharCode(34))) {
				((((output..writeCharCode(34))..write(argument.value ?? "")))..writeCharCode(34));
			} else {
				int t7909_p = 0;
				if (((i < (arguments_.length - 1)) && (!argument.value.contains(String.fromCharCode(44)))) && (!((((t7909_p = argument.value.codeUnitAt(0)) == 34) || (t7909_p == 36)) || (t7909_p == 41)))) {
					(output..write(argument.value ?? ""));
				} else {
					throw ArgumentError("ArgumentException");
				}
			}
		}
		(output..writeCharCode(41));
	}

	static void checkTrimmed(String value) {
		int t7913_p = StateLexer.trim(chars(value), 0, value.length);
		Uint16List t7910_a = chars(value);
		int t7911_o = t7913_p ~/ 67108864;
		int t7912_n = t7913_p % 67108864;
		if (t7912_n != value.length) {
			throw ArgumentError("ArgumentException");
		}
	}

	static bool isLineText(String text) {
		if ((text.length == 0) || text.contains(String.fromCharCode(10))) {
			return false;
		}
		for (int at = 0; at < text.length; at++) {
			if (text.codeUnitAt(at) == 59) {
				return false;
			}
			if (text.codeUnitAt(at) == 35) {
				int end = at + 1;
				while ((end < text.length) && FlowchartText.isWordChar(text.codeUnitAt(end))) {
					end++;
				}
				if (((end == (at + 1)) || (end >= text.length)) || (text.codeUnitAt(end) != 59)) {
					return false;
				}
				at = end;
			}
		}
		return true;
	}

	static bool isTrimmedLine(String text) {
		bool t7918_b = (text.length > 0) && (!text.contains(String.fromCharCode(10)));
		if (t7918_b) {
			int t7917_p = StateLexer.trim(chars(text), 0, text.length);
			Uint16List t7914_a = chars(text);
			int t7915_o = t7917_p ~/ 67108864;
			int t7916_n = t7917_p % 67108864;
			t7918_b = t7916_n == text.length;
		}
		return t7918_b;
	}

	static void checkPrepared(String text) {
		PooledChars prepared = PooledChars.ofInt(text.length + 16);
		PooledChars restored = PooledChars.ofInt(text.length + 16);
		try {
			FlowchartText.prepare(chars(text), 0, text.length, prepared, false, false);
			int t7923_p = prepared.asSpan();
			Uint16List t7920_a = prepared._items ?? emptyU16;
			int t7921_o = t7923_p ~/ 67108864;
			int t7922_n = t7923_p % 67108864;
			FlowchartText.restore(t7920_a, t7921_o, t7922_n, restored);
			int same_p = restored.asSpan();
			Uint16List same_a = restored._items ?? emptyU16;
			int same_o = same_p ~/ 67108864;
			int same_n = same_p % 67108864;
			if (((same_n != (text.length + 1)) || (!CharSpan.sequenceEqual(same_a, same_o, text.length, chars(text), 0, text.length))) || (same_a[same_o + (same_n - 1)] != 10)) {
				throw ArgumentError("ArgumentException");
			}
		} finally {
			prepared.dispose();
			restored.dispose();
		}
	}

	static void checkDirections(String text) {
		for (int at = text.indexOf("direction"); at >= 0; at = text.indexOf("direction", at + 1)) {
			if (C4Lexer.lastDirection(chars(text), 0, text.length, at, Int32List(1)) >= 0) {
				throw ArgumentError("ArgumentException");
			}
		}
	}

	static String header(int kind) {
		return (kind == 0) ? "C4Context" : ((kind == 1) ? "C4Container" : ((kind == 2) ? "C4Component" : ((kind == 3) ? "C4Dynamic" : ((kind == 4) ? "C4Deployment" : (throw ArgumentError("ArgumentOutOfRangeException: kind"))))));
	}

	static String macro(C4Statement statement) {
		C4Element? element = null;
		C4Boundary? boundary = null;
		C4Relation? relation = null;
		C4Update? update = null;
		int t7924_s = 0;
		int t7925_s = 0;
		int t7926_s = 0;
		int t7927_s = 0;
		return ((element = statement is C4Element ? statement as C4Element : null) != null) ? (((t7924_s = element!.kind) == 0) ? "Person" : ((t7924_s == 1) ? "Person_Ext" : ((t7924_s == 2) ? "System" : ((t7924_s == 3) ? "SystemDb" : ((t7924_s == 4) ? "SystemQueue" : ((t7924_s == 5) ? "System_Ext" : ((t7924_s == 6) ? "SystemDb_Ext" : ((t7924_s == 7) ? "SystemQueue_Ext" : ((t7924_s == 8) ? "Container" : ((t7924_s == 9) ? "ContainerDb" : ((t7924_s == 10) ? "ContainerQueue" : ((t7924_s == 11) ? "Container_Ext" : ((t7924_s == 12) ? "ContainerDb_Ext" : ((t7924_s == 13) ? "ContainerQueue_Ext" : ((t7924_s == 14) ? "Component" : ((t7924_s == 15) ? "ComponentDb" : ((t7924_s == 16) ? "ComponentQueue" : ((t7924_s == 17) ? "Component_Ext" : ((t7924_s == 18) ? "ComponentDb_Ext" : ((t7924_s == 19) ? "ComponentQueue_Ext" : (throw ArgumentError("ArgumentOutOfRangeException: statement")))))))))))))))))))))) : (((boundary = statement is C4Boundary ? statement as C4Boundary : null) != null) ? (((t7925_s = boundary!.kind) == 0) ? "Boundary" : ((t7925_s == 1) ? "Enterprise_Boundary" : ((t7925_s == 2) ? "System_Boundary" : ((t7925_s == 3) ? "Container_Boundary" : ((t7925_s == 4) ? "Deployment_Node" : ((t7925_s == 5) ? "Node" : ((t7925_s == 6) ? "Node_L" : ((t7925_s == 7) ? "Node_R" : (throw ArgumentError("ArgumentOutOfRangeException: statement")))))))))) : (((relation = statement is C4Relation ? statement as C4Relation : null) != null) ? (((t7926_s = relation!.kind) == 0) ? "Rel" : ((t7926_s == 1) ? "BiRel" : ((t7926_s == 2) ? "Rel_Up" : ((t7926_s == 3) ? "Rel_U" : ((t7926_s == 4) ? "Rel_Down" : ((t7926_s == 5) ? "Rel_D" : ((t7926_s == 6) ? "Rel_Left" : ((t7926_s == 7) ? "Rel_L" : ((t7926_s == 8) ? "Rel_Right" : ((t7926_s == 9) ? "Rel_R" : ((t7926_s == 10) ? "Rel_Back" : ((t7926_s == 11) ? "RelIndex" : (throw ArgumentError("ArgumentOutOfRangeException: statement")))))))))))))) : (((update = statement is C4Update ? statement as C4Update : null) != null) ? (((t7927_s = update!.kind) == 0) ? "UpdateElementStyle" : ((t7927_s == 1) ? "UpdateRelStyle" : ((t7927_s == 2) ? "UpdateLayoutConfig" : (throw ArgumentError("ArgumentOutOfRangeException: statement"))))) : (throw ArgumentError("ArgumentException")))));
	}
}
