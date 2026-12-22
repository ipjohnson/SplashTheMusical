// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class EventModelingLane {
	int index = 0;
	late String label;

	EventModelingLane(int Index, String Label) {
		this.index = Index;
		this.label = Label;
	}

	EventModelingLane._copy(EventModelingLane other) {
		this.index = other.index;
		this.label = other.label;
	}

	EventModelingLane copy() {
		return EventModelingLane._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is EventModelingLane && this.index == other.index && this.label == other.label;
	}

	@override
	int get hashCode => Object.hash(this.index, this.label);
}
