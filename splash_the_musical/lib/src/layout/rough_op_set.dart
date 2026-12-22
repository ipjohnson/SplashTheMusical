// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class RoughOpSet {
	int type = 0;
	late List<RoughOp> ops;

	RoughOpSet(int Type, List<RoughOp> Ops) {
		this.type = Type;
		this.ops = Ops;
	}

	RoughOpSet._copy(RoughOpSet other) {
		this.type = other.type;
		this.ops = other.ops;
	}

	RoughOpSet copy() {
		return RoughOpSet._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is RoughOpSet && this.type == other.type && this.ops == other.ops;
	}

	@override
	int get hashCode => Object.hash(this.type, this.ops);
}
