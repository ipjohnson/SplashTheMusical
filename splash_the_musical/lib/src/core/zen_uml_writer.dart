// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class ZenUmlWriter {

	static void write(ZenUmlDocument document, StringBuffer output) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (output == null) {
			throw ArgumentError("ArgumentNullException: output");
		}
		if ((document.accessibilityTitle != null) || (document.accessibilityDescription != null)) {
			throw ArgumentError("ArgumentException: ZenUML has no accTitle or accDescr.");
		}
		(output..write("zenuml\n" ?? ""));
		String? title = null;
		if ((title = document.diagramTitle) != null) {
			ZenUmlWriter.line(title!, "document");
			int t18767_p = 0;
			if ((title!.length > 0) && (((((t18767_p = title!.codeUnitAt(0)) == 46) || (t18767_p == 61)) || (t18767_p == 40)) || (StringTrim.trimString(title!).length != title!.length))) {
				throw ArgumentError("ArgumentException");
			}
			(output..write("  title" ?? ""));
			if (title!.length > 0) {
				((output..writeCharCode(32))..write(title! ?? ""));
			}
			(output..writeCharCode(10));
		}
		List<ZenUmlDeclaration> t18768_l = document.declarations;
		int t18769_n = t18768_l.length;
		for (int t18770_i = 0; t18770_i < t18769_n; t18770_i++) {
			ZenUmlDeclaration declaration = t18768_l[t18770_i];
			{
				(output..write("  " ?? ""));
				ZenUmlGroup? group = null;
				if ((group = declaration is ZenUmlGroup ? declaration as ZenUmlGroup : null) != null) {
					ZenUmlWriter.writeGroup(group!, output);
				} else {
					ZenUmlWriter.writeParticipant(declaration as ZenUmlParticipant, output);
				}
				(output..writeCharCode(10));
			}
		}
		ZenUmlStarter? starter = null;
		if ((starter = document.starter) != null) {
			(output..write("  @Starter" ?? ""));
			String? name = null;
			if ((name = starter!.name) != null) {
				(output..writeCharCode(40));
				ZenUmlWriter.name(name!, output);
				(output..writeCharCode(41));
			}
			(output..writeCharCode(10));
		}
		ZenUmlWriter.writeStatements(document.statements, output, 1);
	}

	static void writeGroup(ZenUmlGroup group, StringBuffer output) {
		(output..write("group" ?? ""));
		String? name = null;
		if ((name = group.name) != null) {
			(output..writeCharCode(32));
			ZenUmlWriter.name(name!, output);
		}
		List<ZenUmlParticipant>? participants = null;
		if ((participants = group.participants) != null) {
			(output..write(" {" ?? ""));
			List<ZenUmlParticipant> t18775_l = participants!;
			int t18776_n = t18775_l.length;
			for (int t18777_i = 0; t18777_i < t18776_n; t18777_i++) {
				ZenUmlParticipant participant = t18775_l[t18777_i];
				{
					(output..writeCharCode(32));
					ZenUmlWriter.writeParticipant(participant, output);
				}
			}
			(output..write(" }" ?? ""));
		}
	}

	static void writeParticipant(ZenUmlParticipant participant, StringBuffer output) {
		int parts = 0;
		void space() {
			if ((parts++) > 0) {
				(output..writeCharCode(32));
			}
		}
		String? type = null;
		if ((type = participant.type) != null) {
			space();
			((output..writeCharCode(64))..write(type! ?? ""));
		}
		String? stereotype = null;
		if ((stereotype = participant.stereotype) != null) {
			space();
			(output..write("<<" ?? ""));
			if (stereotype!.length > 0) {
				ZenUmlWriter.name(stereotype!, output);
			}
			(output..write(">>" ?? ""));
		}
		String? name = null;
		if ((name = participant.name) == null) {
			return;
		}
		space();
		String? emoji = null;
		if ((emoji = participant.emoji) != null) {
			(output..writeCharCode(91));
			ZenUmlWriter.name(emoji!, output);
			(output..writeCharCode(93));
		}
		ZenUmlWriter.name(name!, output);
		String? width = null;
		if ((width = participant.width) != null) {
			((output..writeCharCode(32))..write(width! ?? ""));
		}
		String? label = null;
		if ((label = participant.label) != null) {
			(output..write(" as " ?? ""));
			ZenUmlWriter.name(label!, output);
		}
		String? color = null;
		if ((color = participant.color) != null) {
			((output..writeCharCode(32))..write(color! ?? ""));
		}
	}

	static void writeStatements(List<ZenUmlStatement> statements, StringBuffer output, int depth) {
		List<ZenUmlStatement> t18785_l = statements;
		int t18786_n = t18785_l.length;
		for (int t18787_i = 0; t18787_i < t18786_n; t18787_i++) {
			ZenUmlStatement statement = t18785_l[t18787_i];
			{
				String? comment = null;
				if ((comment = statement.comment) != null) {
					List<String?> t18789_a = comment!.split(String.fromCharCode(10));
					int t18790_o = 0;
					int t18791_n = t18789_a.length;
					for (int t18792_i = 0; t18792_i < t18791_n; t18792_i++) {
						String line = t18789_a[t18790_o + t18792_i]!;
						{
							ZenUmlWriter.line(line, "statements");
							(((((StringBuilderAppend.append(output, 32, depth * 2)..write("//" ?? "")))..write(line ?? "")))..writeCharCode(10));
						}
					}
				}
				StringBuilderAppend.append(output, 32, depth * 2);
				ZenUmlWriter.writeStatement(statement, output, depth);
				(output..writeCharCode(10));
			}
		}
	}

	static void writeStatement(ZenUmlStatement statement, StringBuffer output, int depth) {
		ZenUmlMessage? message = null;
		ZenUmlAsyncMessage? async_ = null;
		ZenUmlReturnMessage? reply = null;
		ZenUmlReturn? return_ = null;
		ZenUmlCreation? creation = null;
		ZenUmlDivider? divider = null;
		ZenUmlFragment? fragment = null;
		ZenUmlAlt? alt = null;
		ZenUmlTry? try_ = null;
		ZenUmlRef? ref_ = null;
		ZenUmlStatement t18793_s = statement;
		if (((((t18793_s is ZenUmlMessage) && ((t18793_s as ZenUmlMessage).assignment == null)) && ((t18793_s as ZenUmlMessage).to == null)) && ((t18793_s as ZenUmlMessage).signature == null)) && ((t18793_s as ZenUmlMessage).statements == null)) {
			(output..write("\"\"" ?? ""));
		} else if ((message = t18793_s is ZenUmlMessage ? t18793_s as ZenUmlMessage : null) != null) {
			ZenUmlWriter.assignment(message!.assignment, output);
			String? to = null;
			if ((to = message!.to) != null) {
				String? from = null;
				if ((from = message!.from) != null) {
					ZenUmlWriter.endpoint(from!, message!.fromEmoji, output);
					(output..write("->" ?? ""));
				}
				ZenUmlWriter.endpoint(to!, message!.toEmoji, output);
				(output..writeCharCode(46));
			}
			String? signature = null;
			if ((signature = message!.signature) != null) {
				(output..write(signature! ?? ""));
			}
			ZenUmlWriter.body(message!.statements, message!.signature == null, output, depth);
		} else if ((async_ = t18793_s is ZenUmlAsyncMessage ? t18793_s as ZenUmlAsyncMessage : null) != null) {
			if (async_!.reply) {
				(output..write("@return " ?? ""));
			}
			ZenUmlWriter.writeAsync(async_!.from, async_!.fromEmoji, "->", async_!.to, async_!.toEmoji, async_!.content, output);
		} else if ((reply = t18793_s is ZenUmlReturnMessage ? t18793_s as ZenUmlReturnMessage : null) != null) {
			ZenUmlWriter.writeAsync(reply!.from, reply!.fromEmoji, " --> ", reply!.to, reply!.toEmoji, reply!.content, output);
		} else if ((return_ = t18793_s is ZenUmlReturn ? t18793_s as ZenUmlReturn : null) != null) {
			(output..write("return" ?? ""));
			String? expression = null;
			if ((expression = return_!.expression) != null) {
				((output..writeCharCode(32))..write(expression! ?? ""));
			} else {
				(output..writeCharCode(59));
			}
		} else if ((creation = t18793_s is ZenUmlCreation ? t18793_s as ZenUmlCreation : null) != null) {
			ZenUmlWriter.assignment(creation!.assignment, output);
			(output..write("new" ?? ""));
			String? constructor_ = null;
			if ((constructor_ = creation!.constructor_) != null) {
				(output..writeCharCode(32));
				ZenUmlWriter.name(constructor_!, output);
				String? parameters = null;
				if ((parameters = creation!.parameters) != null) {
					((((output..writeCharCode(40))..write(parameters! ?? "")))..writeCharCode(41));
				}
			}
			ZenUmlWriter.body(creation!.statements, creation!.constructor_ == null, output, depth);
		} else if ((divider = t18793_s is ZenUmlDivider ? t18793_s as ZenUmlDivider : null) != null) {
			(output..write(divider!.text ?? ""));
		} else if ((fragment = t18793_s is ZenUmlFragment ? t18793_s as ZenUmlFragment : null) != null) {
			int t18804_s;
			(output..write((((t18804_s = fragment!.kind) == 0) ? "while" : ((t18804_s == 1) ? "opt" : ((t18804_s == 2) ? "par" : ((t18804_s == 3) ? "critical" : "section")))) ?? ""));
			String? condition = null;
			if ((condition = fragment!.condition) != null) {
				((((output..writeCharCode(40))..write(condition! ?? "")))..writeCharCode(41));
			}
			ZenUmlWriter.body(fragment!.statements, false, output, depth);
		} else if ((alt = t18793_s is ZenUmlAlt ? t18793_s as ZenUmlAlt : null) != null) {
			(((((output..write("if(" ?? "")))..write(alt!.condition ?? "")))..writeCharCode(41));
			ZenUmlWriter.body(alt!.statements, false, output, depth);
			List<ZenUmlBranch> t18806_l = alt!.elseIfs;
			int t18807_n = t18806_l.length;
			for (int t18808_i = 0; t18808_i < t18807_n; t18808_i++) {
				ZenUmlBranch branch = t18806_l[t18808_i];
				{
					ZenUmlWriter.continue_(alt!.statements != null, output, depth);
					(((((output..write("else if(" ?? "")))..write(branch.condition ?? "")))..writeCharCode(41));
					ZenUmlWriter.body(branch.statements, false, output, depth);
				}
			}
			ZenUmlBranch? otherwise = null;
			if ((otherwise = alt!.else_) != null) {
				ZenUmlWriter.continue_(((alt!.elseIfs.length > 0) ? alt!.elseIfs[alt!.elseIfs.length - 1].statements : alt!.statements) != null, output, depth);
				(output..write("else" ?? ""));
				ZenUmlWriter.body(otherwise!.statements, false, output, depth);
			}
		} else if ((try_ = t18793_s is ZenUmlTry ? t18793_s as ZenUmlTry : null) != null) {
			(output..write("try" ?? ""));
			ZenUmlWriter.body(try_!.statements, false, output, depth);
			List<ZenUmlBranch> t18810_l = try_!.catches;
			int t18811_n = t18810_l.length;
			for (int t18812_i = 0; t18812_i < t18811_n; t18812_i++) {
				ZenUmlBranch catch_ = t18810_l[t18812_i];
				{
					(output..write(" catch" ?? ""));
					String? parameters = null;
					if ((parameters = catch_.condition) != null) {
						((((output..writeCharCode(40))..write(parameters! ?? "")))..writeCharCode(41));
					}
					ZenUmlWriter.body(catch_.statements ?? (<ZenUmlStatement>[]), false, output, depth);
				}
			}
			List<ZenUmlStatement>? finally_ = null;
			if ((finally_ = try_!.finally_) != null) {
				(output..write(" finally" ?? ""));
				ZenUmlWriter.body(finally_!, false, output, depth);
			}
		} else if ((ref_ = t18793_s is ZenUmlRef ? t18793_s as ZenUmlRef : null) != null) {
			(((((output..write("ref(" ?? "")))..write(ref_!.text ?? "")))..writeCharCode(41));
		} else {
			throw ArgumentError("ArgumentException");
		}
	}

	static void continue_(bool afterBlock, StringBuffer output, int depth) {
		if (afterBlock) {
			(output..writeCharCode(32));
		} else {
			StringBuilderAppend.append((output..writeCharCode(10)), 32, depth * 2);
		}
	}

	static void body(List<ZenUmlStatement>? statements, bool open, StringBuffer output, int depth) {
		if (statements == null) {
			if (open) {
				(output..writeCharCode(59));
			}
			return;
		}
		(output..write(" {" ?? ""));
		if (statements!.length > 0) {
			(output..writeCharCode(10));
			ZenUmlWriter.writeStatements(statements!, output, depth + 1);
			StringBuilderAppend.append(output, 32, depth * 2);
		}
		(output..writeCharCode(125));
	}

	static void writeAsync(String? from, String? fromEmoji, String arrow, String? to, String? toEmoji, String? content, StringBuffer output) {
		if (from != null) {
			ZenUmlWriter.endpoint(from!, fromEmoji, output);
			(output..write((((to == null) && (arrow == "->")) ? " -" : arrow) ?? ""));
		}
		if (to != null) {
			ZenUmlWriter.endpoint(to!, toEmoji, output);
		}
		if (content != null) {
			ZenUmlWriter.line(content!, "content");
			((output..writeCharCode(58))..write(content! ?? ""));
		}
	}

	static void assignment(ZenUmlAssignment? assignment, StringBuffer output) {
		if (assignment == null) {
			return;
		}
		String? type = null;
		if ((type = assignment!.type) != null) {
			(((output..write(type! ?? "")))..writeCharCode(32));
		}
		(((output..write(assignment!.assignee ?? "")))..write(" = " ?? ""));
	}

	static void endpoint(String name, String? emoji, StringBuffer output) {
		if (emoji != null) {
			(output..writeCharCode(91));
			ZenUmlWriter.name(emoji!, output);
			(output..writeCharCode(93));
		}
		ZenUmlWriter.name(name, output);
	}

	static void name(String name, StringBuffer output) {
		if (ZenUmlLexer.isBareName(chars(name), 0, name.length)) {
			(output..write(name ?? ""));
			return;
		}
		if (CharSpan.containsAnyCharSpanCharChar(chars(name), 0, name.length, 13, 10) || StringReplace.replaceStringStringString(name, "\"\"", "").contains(String.fromCharCode(34))) {
			throw ArgumentError("ArgumentException");
		}
		((((output..writeCharCode(34))..write(name ?? "")))..writeCharCode(34));
	}

	static void line(String text, String parameter) {
		if (CharSpan.containsAnyCharSpanCharChar(chars(text), 0, text.length, 13, 10)) {
			throw ArgumentError("ArgumentException");
		}
	}
}
