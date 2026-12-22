// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MermaidAnimatedCapture {
	DiagramAnimation? source = null;
	List<MermaidDiagnostic>? diagnostics = null;
	DiagramAnimation? model = null;
	DiagramAnimation? animation = null;
	AnimationStates? states = null;
	AnimationMessages? messages = null;
	AttentionDrawing? attention = null;
	LayerRecording? recording = null;
	String? fontFamily = null;

	MermaidAnimatedCapture(DiagramAnimation? source, List<MermaidDiagnostic>? diagnostics) {
		this.source = source;
		this.diagnostics = diagnostics;
	}
}
