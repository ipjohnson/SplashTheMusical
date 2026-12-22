// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class TreemapLeafDrawing {
	TreemapNode? node = null;
	int index = 0;
	late String groupClass;
	late TreemapBox box;
	String? fill = null;
	String? rectClass = null;
	TreemapText? label = null;
	TreemapText? value = null;

	TreemapLeafDrawing(TreemapNode? Node, int Index, String GroupClass, TreemapBox Box, String? Fill, String? RectClass, TreemapText? Label, TreemapText? Value) {
		this.node = Node;
		this.index = Index;
		this.groupClass = GroupClass;
		this.box = Box;
		this.fill = Fill;
		this.rectClass = RectClass;
		this.label = Label;
		this.value = Value;
	}

	TreemapLeafDrawing._copy(TreemapLeafDrawing other) {
		this.node = other.node;
		this.index = other.index;
		this.groupClass = other.groupClass;
		this.box = other.box;
		this.fill = other.fill;
		this.rectClass = other.rectClass;
		this.label = other.label;
		this.value = other.value;
	}

	TreemapLeafDrawing copy() {
		return TreemapLeafDrawing._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is TreemapLeafDrawing && this.node == other.node && this.index == other.index && this.groupClass == other.groupClass && this.box == other.box && this.fill == other.fill && this.rectClass == other.rectClass && this.label == other.label && this.value == other.value;
	}

	@override
	int get hashCode => Object.hash(this.node, this.index, this.groupClass, this.box, this.fill, this.rectClass, this.label, this.value);
}
