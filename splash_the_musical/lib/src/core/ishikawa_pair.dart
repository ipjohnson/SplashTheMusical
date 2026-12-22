// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class IshikawaPair {
	late List<IshikawaBranch> branches;

	IshikawaPair(List<IshikawaBranch> Branches) {
		this.branches = Branches;
	}

	IshikawaPair._copy(IshikawaPair other) {
		this.branches = other.branches;
	}

	IshikawaPair copy() {
		return IshikawaPair._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is IshikawaPair && this.branches == other.branches;
	}

	@override
	int get hashCode => this.branches.hashCode;
}
