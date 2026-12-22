// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../viewer.dart';

final class CollapsePart {
	late String id;
	bool isGroup = false;
	late ViewerRect bounds;
	ViewerPoint? title = null;

	CollapsePart(String Id, bool IsGroup, ViewerRect Bounds, ViewerPoint? Title) {
		this.id = Id;
		this.isGroup = IsGroup;
		this.bounds = Bounds;
		this.title = Title;
	}

	CollapsePart._copy(CollapsePart other) {
		this.id = other.id;
		this.isGroup = other.isGroup;
		this.bounds = other.bounds;
		this.title = other.title;
	}

	CollapsePart copy() {
		return CollapsePart._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is CollapsePart && this.id == other.id && this.isGroup == other.isGroup && this.bounds == other.bounds && this.title == other.title;
	}

	@override
	int get hashCode => Object.hash(this.id, this.isGroup, this.bounds, this.title);
}
