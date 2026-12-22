// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class TreemapSectionDrawing {
	TreemapNode? node = null;
	int index = 0;
	late TreemapBox box;
	String? fill = null;
	String? stroke = null;
	String? rectClass = null;
	TreemapText? label = null;
	TreemapText? value = null;

	TreemapSectionDrawing(TreemapNode? Node, int Index, TreemapBox Box, String? Fill, String? Stroke, String? RectClass, TreemapText? Label, TreemapText? Value) {
		this.node = Node;
		this.index = Index;
		this.box = Box;
		this.fill = Fill;
		this.stroke = Stroke;
		this.rectClass = RectClass;
		this.label = Label;
		this.value = Value;
	}

	TreemapSectionDrawing._copy(TreemapSectionDrawing other) {
		this.node = other.node;
		this.index = other.index;
		this.box = other.box;
		this.fill = other.fill;
		this.stroke = other.stroke;
		this.rectClass = other.rectClass;
		this.label = other.label;
		this.value = other.value;
	}

	TreemapSectionDrawing copy() {
		return TreemapSectionDrawing._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is TreemapSectionDrawing && this.node == other.node && this.index == other.index && this.box == other.box && this.fill == other.fill && this.stroke == other.stroke && this.rectClass == other.rectClass && this.label == other.label && this.value == other.value;
	}

	@override
	int get hashCode => Object.hash(this.node, this.index, this.box, this.fill, this.stroke, this.rectClass, this.label, this.value);
}
