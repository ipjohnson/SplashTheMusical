// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class UsecaseModelBuilderAssignment {
	int target = 0;
	late List<UsecaseProperty> properties;

	UsecaseModelBuilderAssignment.ofIntList(int Target, List<UsecaseProperty> Properties) {
		this.target = Target;
		this.properties = Properties;
	}

	UsecaseModelBuilderAssignment();

	UsecaseModelBuilderAssignment._copy(UsecaseModelBuilderAssignment other) {
		this.target = other.target;
		this.properties = other.properties;
	}

	UsecaseModelBuilderAssignment copy() {
		return UsecaseModelBuilderAssignment._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is UsecaseModelBuilderAssignment && this.target == other.target && this.properties == other.properties;
	}

	@override
	int get hashCode => Object.hash(this.target, this.properties);
}
