// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../viewer.dart';

final class ViewerDrawing {
	late final RenderOptions options;
	RenderedSvg rendered = RenderedSvg();
	late final List<String> states;
	String? state = null;
	late final List<DiagramGroup> groups;
	DiagramLevel? level = null;

	ViewerDrawing(RenderedSvg rendered, List<String> states, String? state, List<DiagramGroup> groups, DiagramLevel? level, RenderOptions options) {
		this.rendered = rendered;
		this.states = states;
		this.state = state;
		this.groups = groups;
		this.level = level;
		this.options = options;
	}
}
