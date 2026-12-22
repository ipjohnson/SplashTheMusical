// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class KanbanDataNode {
	late String id;
	int level = 0;
	late String label;
	bool isGroup = false;
	String? parentId = null;
	String? icon = null;
	String? cssClasses = null;
	String? assigned = null;
	String? ticket = null;
	String? priority = null;

	KanbanDataNode(String Id, int Level, String Label) {
		this.id = Id;
		this.level = Level;
		this.label = Label;
	}

	KanbanDataNode._copy(KanbanDataNode other) {
		this.id = other.id;
		this.level = other.level;
		this.label = other.label;
		this.isGroup = other.isGroup;
		this.parentId = other.parentId;
		this.icon = other.icon;
		this.cssClasses = other.cssClasses;
		this.assigned = other.assigned;
		this.ticket = other.ticket;
		this.priority = other.priority;
	}

	KanbanDataNode copy() {
		return KanbanDataNode._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is KanbanDataNode && this.id == other.id && this.level == other.level && this.label == other.label && this.isGroup == other.isGroup && this.parentId == other.parentId && this.icon == other.icon && this.cssClasses == other.cssClasses && this.assigned == other.assigned && this.ticket == other.ticket && this.priority == other.priority;
	}

	@override
	int get hashCode => Object.hash(this.id, this.level, this.label, this.isGroup, this.parentId, this.icon, this.cssClasses, this.assigned, this.ticket, this.priority);
}
