// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class VennLayoutOverlap {
	late String set;
	double size = 0.0;
	double weight = 0.0;

	VennLayoutOverlap.ofStringDoubleDouble(String Set, double Size, double Weight) {
		this.set = Set;
		this.size = Size;
		this.weight = Weight;
	}

	VennLayoutOverlap();

	VennLayoutOverlap._copy(VennLayoutOverlap other) {
		this.set = other.set;
		this.size = other.size;
		this.weight = other.weight;
	}

	VennLayoutOverlap copy() {
		return VennLayoutOverlap._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is VennLayoutOverlap && this.set == other.set && (this.size == other.size || (this.size.isNaN && other.size.isNaN)) && (this.weight == other.weight || (this.weight.isNaN && other.weight.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.set, this.size, this.weight);
}
