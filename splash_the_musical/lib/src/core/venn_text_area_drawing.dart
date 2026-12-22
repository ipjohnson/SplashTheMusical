// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class VennTextAreaDrawing {
	late String fontSize;
	VennDebugCircle? debug = null;
	late List<VennTextNodeDrawing> nodes;
	List<String> sets = <String>[];

	VennTextAreaDrawing(String FontSize, VennDebugCircle? Debug, List<VennTextNodeDrawing> Nodes) {
		this.fontSize = FontSize;
		this.debug = Debug;
		this.nodes = Nodes;
	}

	VennTextAreaDrawing._copy(VennTextAreaDrawing other) {
		this.fontSize = other.fontSize;
		this.debug = other.debug;
		this.nodes = other.nodes;
		this.sets = other.sets;
	}

	VennTextAreaDrawing copy() {
		return VennTextAreaDrawing._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is VennTextAreaDrawing && this.fontSize == other.fontSize && this.debug == other.debug && this.nodes == other.nodes && this.sets == other.sets;
	}

	@override
	int get hashCode => Object.hash(this.fontSize, this.debug, this.nodes, this.sets);
}
