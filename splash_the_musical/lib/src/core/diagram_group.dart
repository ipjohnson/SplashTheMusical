// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class DiagramGroup {
	late String id;
	late String title;
	String? parent = null;
	int depth = 0;
	int nodes = 0;
	bool collapsed = false;

	DiagramGroup(String Id, String Title, String? Parent, int Depth, int Nodes, bool Collapsed) {
		this.id = Id;
		this.title = Title;
		this.parent = Parent;
		this.depth = Depth;
		this.nodes = Nodes;
		this.collapsed = Collapsed;
	}

	DiagramGroup._copy(DiagramGroup other) {
		this.id = other.id;
		this.title = other.title;
		this.parent = other.parent;
		this.depth = other.depth;
		this.nodes = other.nodes;
		this.collapsed = other.collapsed;
	}

	DiagramGroup copy() {
		return DiagramGroup._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is DiagramGroup && this.id == other.id && this.title == other.title && this.parent == other.parent && this.depth == other.depth && this.nodes == other.nodes && this.collapsed == other.collapsed;
	}

	@override
	int get hashCode => Object.hash(this.id, this.title, this.parent, this.depth, this.nodes, this.collapsed);
}
