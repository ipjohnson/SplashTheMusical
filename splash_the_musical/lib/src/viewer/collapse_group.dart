// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../viewer.dart';

final class CollapseGroup {
	late String id;
	String? parent = null;

	CollapseGroup(String Id, String? Parent) {
		this.id = Id;
		this.parent = Parent;
	}

	CollapseGroup._copy(CollapseGroup other) {
		this.id = other.id;
		this.parent = other.parent;
	}

	CollapseGroup copy() {
		return CollapseGroup._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is CollapseGroup && this.id == other.id && this.parent == other.parent;
	}

	@override
	int get hashCode => Object.hash(this.id, this.parent);
}
