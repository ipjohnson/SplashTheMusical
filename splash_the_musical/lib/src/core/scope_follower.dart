// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ScopeFollower {
	late AnimationElement element;
	late ScopeElement leader;

	ScopeFollower(AnimationElement Element, ScopeElement Leader) {
		this.element = Element;
		this.leader = Leader;
	}

	ScopeFollower._copy(ScopeFollower other) {
		this.element = other.element;
		this.leader = other.leader;
	}

	ScopeFollower copy() {
		return ScopeFollower._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ScopeFollower && this.element == other.element && this.leader == other.leader;
	}

	@override
	int get hashCode => Object.hash(this.element, this.leader);
}
