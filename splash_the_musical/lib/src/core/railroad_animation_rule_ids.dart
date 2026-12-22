// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RailroadAnimationRuleIds {
	late String id;
	late String name;
	late List<(String, String)> boxes;

	RailroadAnimationRuleIds(String Id, String Name, List<(String, String)> Boxes) {
		this.id = Id;
		this.name = Name;
		this.boxes = Boxes;
	}

	RailroadAnimationRuleIds._copy(RailroadAnimationRuleIds other) {
		this.id = other.id;
		this.name = other.name;
		this.boxes = other.boxes;
	}

	RailroadAnimationRuleIds copy() {
		return RailroadAnimationRuleIds._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is RailroadAnimationRuleIds && this.id == other.id && this.name == other.name && this.boxes == other.boxes;
	}

	@override
	int get hashCode => Object.hash(this.id, this.name, this.boxes);
}
