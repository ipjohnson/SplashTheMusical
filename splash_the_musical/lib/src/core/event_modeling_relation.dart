// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class EventModelingRelation {
	int source = 0;
	int target = 0;

	EventModelingRelation.ofIntInt(int Source, int Target) {
		this.source = Source;
		this.target = Target;
	}

	EventModelingRelation();

	EventModelingRelation._copy(EventModelingRelation other) {
		this.source = other.source;
		this.target = other.target;
	}

	EventModelingRelation copy() {
		return EventModelingRelation._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is EventModelingRelation && this.source == other.source && this.target == other.target;
	}

	@override
	int get hashCode => Object.hash(this.source, this.target);
}
