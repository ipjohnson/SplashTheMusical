// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class StateWriter {

	static void write(StateDocument document, StringBuffer output) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (output == null) {
			throw ArgumentError("ArgumentNullException: output");
		}
		(((output..write(document.keyword ?? "")))..writeCharCode(10));
		PreambleWriter.writeAccessibility(output, document, "  ");
		StateWriter.writeStatements(document.statements, output, 1);
	}

	static void writeStatements(List<StateStatement> statements, StringBuffer output, int depth) {
		String? plainState = null;
		List<StateStatement> t15640_l = statements;
		int t15641_n = t15640_l.length;
		for (int t15642_i = 0; t15642_i < t15641_n; t15642_i++) {
			StateStatement statement = t15640_l[t15642_i];
			{
				int lineStart = output.length;
				StateWriter.indent(output, depth);
				StateDeclaration? declaration = null;
				StateTransition? transition = null;
				StateBlock? block = null;
				StateNote? note = null;
				StateFloatingNote? floating = null;
				StateClassDefinition? definition = null;
				StateStyle? style = null;
				StateClassAssignment? assignment = null;
				StateDirection? direction = null;
				StateScale? scale = null;
				StateClick? click = null;
				StateStatement t15643_s = statement;
				if ((declaration = t15643_s is StateDeclaration ? t15643_s as StateDeclaration : null) != null) {
					StateWriter.writeRef(declaration!.state, output);
					StateWriter.writeDescription(declaration!.description, output);
				} else if ((transition = t15643_s is StateTransition ? t15643_s as StateTransition : null) != null) {
					StateWriter.writeRef(transition!.from, output);
					(output..write(" --> " ?? ""));
					StateWriter.writeRef(transition!.to, output);
					StateWriter.writeDescription(transition!.label, output);
				} else if ((block = t15643_s is StateBlock ? t15643_s as StateBlock : null) != null) {
					StateWriter.writeBlock(block!, output, depth);
				} else if (t15643_s is StateDivider) {
					(output..write("--" ?? ""));
				} else if ((note = t15643_s is StateNote ? t15643_s as StateNote : null) != null) {
					StateWriter.writeNote(note!, output, depth);
				} else if ((floating = t15643_s is StateFloatingNote ? t15643_s as StateFloatingNote : null) != null) {
					(((((((output..write("note \"" ?? "")))..write(floating!.text ?? "")))..write("\" as " ?? "")))..write(floating!.id ?? ""));
				} else if ((definition = t15643_s is StateClassDefinition ? t15643_s as StateClassDefinition : null) != null) {
					((((((output..write("classDef " ?? "")))..write(definition!.name ?? "")))..writeCharCode(32))..write(definition!.styles ?? ""));
				} else if ((style = t15643_s is StateStyle ? t15643_s as StateStyle : null) != null) {
					((((((output..write("style " ?? "")))..write(style!.ids ?? "")))..writeCharCode(32))..write(style!.styles ?? ""));
				} else if ((assignment = t15643_s is StateClassAssignment ? t15643_s as StateClassAssignment : null) != null) {
					((((((output..write("class " ?? "")))..write(assignment!.ids ?? "")))..writeCharCode(32))..write(assignment!.className ?? ""));
				} else if ((direction = t15643_s is StateDirection ? t15643_s as StateDirection : null) != null) {
					(((output..write("direction " ?? "")))..write(direction!.direction ?? ""));
				} else if (t15643_s is StateHideEmptyDescription) {
					(output..write("hide empty description" ?? ""));
				} else if ((scale = t15643_s is StateScale ? t15643_s as StateScale : null) != null) {
					(((((output..write("scale " ?? "")))..write(scale!.width ?? "")))..write(" width" ?? ""));
				} else if ((click = t15643_s is StateClick ? t15643_s as StateClick : null) != null) {
					(output..write("click " ?? ""));
					StateWriter.writeRef(click!.state, output);
					String? tooltip = null;
					if ((tooltip = click!.tooltip) != null) {
						(((((((((output..write(" \"" ?? "")))..write(click!.url ?? "")))..write("\" \"" ?? "")))..write(tooltip! ?? "")))..writeCharCode(34));
					} else {
						(((((output..write(" href \"" ?? "")))..write(click!.url ?? "")))..writeCharCode(34));
					}
				} else {
					throw ArgumentError("ArgumentException");
				}
				if ((plainState != null) && StateWriter.readsAsStateName(output, lineStart)) {
					throw ArgumentError("ArgumentException");
				}
				StateBlock? plain = null;
				plainState = (((((plain = statement is StateBlock ? statement as StateBlock : null) != null) && (plain!.kind == 0)) && (plain!.description == null)) && (plain!.statements == null)) ? plain!.id : null;
				(output..writeCharCode(10));
			}
		}
	}

	static bool readsAsStateName(StringBuffer output, int lineStart) {
		int at = lineStart;
		while ((at < output.length) && (output.toString().codeUnitAt(at) == 32)) {
			at++;
		}
		if ((at == output.length) || (!StateLexer.isWordChar(output.toString().codeUnitAt(at)))) {
			return false;
		}
		for (; (at < output.length) && (output.toString().codeUnitAt(at) != 10); at++) {
			if (output.toString().codeUnitAt(at) == 123) {
				return true;
			}
		}
		return false;
	}

	static void writeBlock(StateBlock block, StringBuffer output, int depth) {
		(output..write("state " ?? ""));
		if (block.kind != 0) {
			int t15648_s;
			((((output..write(block.id ?? "")))..writeCharCode(32))..write((((t15648_s = block.kind) == 1) ? "<<fork>>" : ((t15648_s == 2) ? "<<join>>" : "<<choice>>")) ?? ""));
			return;
		}
		String? description = null;
		if ((description = block.description) != null) {
			((((output..writeCharCode(34))..write(description! ?? "")))..write("\" as " ?? ""));
		}
		(output..write(block.id ?? ""));
		List<StateStatement>? statements = null;
		if ((statements = block.statements) != null) {
			(output..write(" {\n" ?? ""));
			StateWriter.writeStatements(statements!, output, depth + 1);
			StateWriter.indent(output, depth);
			(output..writeCharCode(125));
		}
	}

	static void writeNote(StateNote note, StringBuffer output, int depth) {
		(((output..write(((note.position == 0) ? "note left of " : "note right of ") ?? "")))..write(note.id ?? ""));
		String text = note.text;
		if ((text.length > 0) && (CharSpan.indexOfAnyCharSpanCharCharChar(chars(text), 0, text.length, 58, 59, 10) < 0)) {
			(((output..write(" : " ?? "")))..write(text ?? ""));
			return;
		}
		((((output..writeCharCode(10))..write(text ?? "")))..writeCharCode(10));
		StateWriter.indent(output, depth);
		(output..write("end note" ?? ""));
	}

	static void writeRef(StateRef state, StringBuffer output) {
		(output..write(state.id ?? ""));
		String? className = null;
		if ((className = state.className) != null) {
			(((output..write(":::" ?? "")))..write(className! ?? ""));
		}
	}

	static void writeDescription(String? description, StringBuffer output) {
		if (description != null) {
			(((output..write(" : " ?? "")))..write(description! ?? ""));
		}
	}

	static void indent(StringBuffer output, int depth) {
		StringBuilderAppend.append(output, 32, depth * 2);
	}
}
