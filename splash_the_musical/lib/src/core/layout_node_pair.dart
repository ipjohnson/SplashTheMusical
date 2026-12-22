// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class LayoutNodePair {
	int first = 0;
	int second = 0;

	LayoutNodePair.ofIntInt(int First, int Second) {
		this.first = First;
		this.second = Second;
	}

	LayoutNodePair();

	LayoutNodePair._copy(LayoutNodePair other) {
		this.first = other.first;
		this.second = other.second;
	}

	LayoutNodePair copy() {
		return LayoutNodePair._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is LayoutNodePair && this.first == other.first && this.second == other.second;
	}

	@override
	int get hashCode => Object.hash(this.first, this.second);
}
