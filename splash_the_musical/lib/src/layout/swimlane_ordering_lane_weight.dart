// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SwimlaneOrderingLaneWeight {
	late String a;
	late String b;
	int weight = 1;

	SwimlaneOrderingLaneWeight(String A, String B) {
		this.a = A;
		this.b = B;
	}

	SwimlaneOrderingLaneWeight._copy(SwimlaneOrderingLaneWeight other) {
		this.a = other.a;
		this.b = other.b;
		this.weight = other.weight;
	}

	SwimlaneOrderingLaneWeight copy() {
		return SwimlaneOrderingLaneWeight._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SwimlaneOrderingLaneWeight && this.a == other.a && this.b == other.b && this.weight == other.weight;
	}

	@override
	int get hashCode => Object.hash(this.a, this.b, this.weight);
}
