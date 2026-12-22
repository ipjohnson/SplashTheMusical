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
			bool t7852_b = description.length > 0;
			if (t7852_b) {
				int t7851_p = StateLexer.trim(chars(description), 0, description.length);
				Uint16List t7848_a = chars(description);
				int t7849_o = t7851_p ~/ 67108864;
				int t7850_n = t7851_p % 67108864;
				t7852_b = t7850_n == description.length;
			}
			if (t7852_b && (!description.contains(String.fromCharCode(125)))) {
				(((((output..write("  accDescr {\n" ?? "")))..write(description ?? "")))..write("\n  }\n" ?? ""));
			} else {
				throw ArgumentError("ArgumentException");
			}
		}
	}

	static void writeStatements(List<C4Statement> statements, StringBuffer output, int depth) {
		List<C4Statement> t7853_l = statements;
		int t7854_n = t7853_l.length;
		for (int t7855_i = 0; t7855_i < t7854_n; t7855_i++) {
			C4Statement statement = t7853_l[t7855_i];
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
				int t7857_p = 0;
				if (((i < (arguments_.length - 1)) && (!argument.value.contains(String.fromCharCode(44)))) && (!((((t7857_p = argument.value.codeUnitAt(0)) == 34) || (t7857_p == 36)) || (t7857_p == 41)))) {
					(output..write(argument.value ?? ""));
				} else {
					throw ArgumentError("ArgumentException");
				}
			}
		}
		(output..writeCharCode(41));
	}

	static void checkTrimmed(String value) {
		int t7861_p = StateLexer.trim(chars(value), 0, value.length);
		Uint16List t7858_a = chars(value);
		int t7859_o = t7861_p ~/ 67108864;
		int t7860_n = t7861_p % 67108864;
		if (t7860_n != value.length) {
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
		bool t7866_b = (text.length > 0) && (!text.contains(String.fromCharCode(10)));
		if (t7866_b) {
			int t7865_p = StateLexer.trim(chars(text), 0, text.length);
			Uint16List t7862_a = chars(text);
			int t7863_o = t7865_p ~/ 67108864;
			int t7864_n = t7865_p % 67108864;
			t7866_b = t7864_n == text.length;
		}
		return t7866_b;
	}

	static void checkPrepared(String text) {
		PooledChars prepared = PooledChars.ofInt(text.length + 16);
		PooledChars restored = PooledChars.ofInt(text.length + 16);
		try {
			FlowchartText.prepare(chars(text), 0, text.length, prepared, false, false);
			int t7871_p = prepared.asSpan();
			Uint16List t7868_a = prepared._items ?? emptyU16;
			int t7869_o = t7871_p ~/ 67108864;
			int t7870_n = t7871_p % 67108864;
			FlowchartText.restore(t7868_a, t7869_o, t7870_n, restored);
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
		int t7872_s = 0;
		int t7873_s = 0;
		int t7874_s = 0;
		int t7875_s = 0;
		return ((element = statement is C4Element ? statement as C4Element : null) != null) ? (((t7872_s = element!.kind) == 0) ? "Person" : ((t7872_s == 1) ? "Person_Ext" : ((t7872_s == 2) ? "System" : ((t7872_s == 3) ? "SystemDb" : ((t7872_s == 4) ? "SystemQueue" : ((t7872_s == 5) ? "System_Ext" : ((t7872_s == 6) ? "SystemDb_Ext" : ((t7872_s == 7) ? "SystemQueue_Ext" : ((t7872_s == 8) ? "Container" : ((t7872_s == 9) ? "ContainerDb" : ((t7872_s == 10) ? "ContainerQueue" : ((t7872_s == 11) ? "Container_Ext" : ((t7872_s == 12) ? "ContainerDb_Ext" : ((t7872_s == 13) ? "ContainerQueue_Ext" : ((t7872_s == 14) ? "Component" : ((t7872_s == 15) ? "ComponentDb" : ((t7872_s == 16) ? "ComponentQueue" : ((t7872_s == 17) ? "Component_Ext" : ((t7872_s == 18) ? "ComponentDb_Ext" : ((t7872_s == 19) ? "ComponentQueue_Ext" : (throw ArgumentError("ArgumentOutOfRangeException: statement")))))))))))))))))))))) : (((boundary = statement is C4Boundary ? statement as C4Boundary : null) != null) ? (((t7873_s = boundary!.kind) == 0) ? "Boundary" : ((t7873_s == 1) ? "Enterprise_Boundary" : ((t7873_s == 2) ? "System_Boundary" : ((t7873_s == 3) ? "Container_Boundary" : ((t7873_s == 4) ? "Deployment_Node" : ((t7873_s == 5) ? "Node" : ((t7873_s == 6) ? "Node_L" : ((t7873_s == 7) ? "Node_R" : (throw ArgumentError("ArgumentOutOfRangeException: statement")))))))))) : (((relation = statement is C4Relation ? statement as C4Relation : null) != null) ? (((t7874_s = relation!.kind) == 0) ? "Rel" : ((t7874_s == 1) ? "BiRel" : ((t7874_s == 2) ? "Rel_Up" : ((t7874_s == 3) ? "Rel_U" : ((t7874_s == 4) ? "Rel_Down" : ((t7874_s == 5) ? "Rel_D" : ((t7874_s == 6) ? "Rel_Left" : ((t7874_s == 7) ? "Rel_L" : ((t7874_s == 8) ? "Rel_Right" : ((t7874_s == 9) ? "Rel_R" : ((t7874_s == 10) ? "Rel_Back" : ((t7874_s == 11) ? "RelIndex" : (throw ArgumentError("ArgumentOutOfRangeException: statement")))))))))))))) : (((update = statement is C4Update ? statement as C4Update : null) != null) ? (((t7875_s = update!.kind) == 0) ? "UpdateElementStyle" : ((t7875_s == 1) ? "UpdateRelStyle" : ((t7875_s == 2) ? "UpdateLayoutConfig" : (throw ArgumentError("ArgumentOutOfRangeException: statement"))))) : (throw ArgumentError("ArgumentException")))));
	}
}
