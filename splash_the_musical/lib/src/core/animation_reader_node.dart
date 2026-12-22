// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationReaderNode {
	late MermaidValue value;
	late YamlSpan span;
	late String path;
	late YamlSpan keySpan;

	AnimationReaderNode.ofMermaidValueYamlSpanStringYamlSpan(MermaidValue Value, YamlSpan Span, String Path, YamlSpan KeySpan) {
		this.value = Value;
		this.span = Span;
		this.path = Path;
		this.keySpan = KeySpan;
	}

	AnimationReaderNode();

	AnimationReaderNode._copy(AnimationReaderNode other) {
		this.value = other.value;
		this.span = other.span;
		this.path = other.path;
		this.keySpan = other.keySpan;
	}

	AnimationReaderNode copy() {
		return AnimationReaderNode._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AnimationReaderNode && this.value == other.value && this.span == other.span && this.path == other.path && this.keySpan == other.keySpan;
	}

	@override
	int get hashCode => Object.hash(this.value, this.span, this.path, this.keySpan);
}
