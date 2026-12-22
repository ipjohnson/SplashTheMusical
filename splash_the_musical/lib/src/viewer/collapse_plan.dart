// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../viewer.dart';

final class CollapsePlan {
	late List<CollapseMotion> motions;
	late ViewerPoint heldFrom;
	late ViewerPoint heldTo;
	ViewerRect? opened = null;

	CollapsePlan(List<CollapseMotion> Motions, ViewerPoint HeldFrom, ViewerPoint HeldTo, ViewerRect? Opened) {
		this.motions = Motions;
		this.heldFrom = HeldFrom;
		this.heldTo = HeldTo;
		this.opened = Opened;
	}

	CollapsePlan._copy(CollapsePlan other) {
		this.motions = other.motions;
		this.heldFrom = other.heldFrom;
		this.heldTo = other.heldTo;
		this.opened = other.opened;
	}

	CollapsePlan copy() {
		return CollapsePlan._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is CollapsePlan && this.motions == other.motions && this.heldFrom == other.heldFrom && this.heldTo == other.heldTo && this.opened == other.opened;
	}

	@override
	int get hashCode => Object.hash(this.motions, this.heldFrom, this.heldTo, this.opened);
}
