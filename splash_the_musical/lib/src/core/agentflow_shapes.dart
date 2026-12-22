// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class AgentflowShapes {

	static String resolve(String shape) {
		return (shape == "task") ? "roundedRect" : ((shape == "tool") ? "subroutine" : (((shape == "input") || (shape == "lean_right")) ? "lean-right" : ((shape == "decision") ? "diamond" : ((shape == "refdoc") ? "lin-doc" : ((shape == "action") ? "hexagon" : ((shape == "round") ? "rect" : shape))))));
	}

	static String vertexKind(String? type) {
		if (((((type == "subroutine") || (type == "subprocess")) || (type == "subproc")) || (type == "framed-rectangle")) || (type == "tool")) {
			return "tool";
		}
		String? resolved = (type == null) ? null : AgentflowShapes.resolve(type!);
		return ((resolved == "hexagon") || (resolved == "hex")) ? "action" : (((resolved == "lean-right") || (resolved == "lean_right")) ? "input" : (((resolved == "lin-doc") || (resolved == "lined-document")) ? "refdoc" : ((resolved == "diamond") ? "decision" : "task")));
	}
}
