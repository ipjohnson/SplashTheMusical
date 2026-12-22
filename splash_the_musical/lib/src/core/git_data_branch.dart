// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GitDataBranch {
	late String name;
	double? order = null;

	GitDataBranch(String Name, double? Order) {
		this.name = Name;
		this.order = Order;
	}

	GitDataBranch._copy(GitDataBranch other) {
		this.name = other.name;
		this.order = other.order;
	}

	GitDataBranch copy() {
		return GitDataBranch._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is GitDataBranch && this.name == other.name && (this.order == other.order || ((this.order?.isNaN ?? false) && (other.order?.isNaN ?? false)));
	}

	@override
	int get hashCode => Object.hash(this.name, this.order);
}
