// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class FcoseEdge {
	late String source;
	late String target;
	double idealLength = 0.0;
	double elasticity = 0.0;

	FcoseEdge.ofStringStringDoubleDouble(String Source, String Target, double IdealLength, double Elasticity) {
		this.source = Source;
		this.target = Target;
		this.idealLength = IdealLength;
		this.elasticity = Elasticity;
	}

	FcoseEdge();

	FcoseEdge._copy(FcoseEdge other) {
		this.source = other.source;
		this.target = other.target;
		this.idealLength = other.idealLength;
		this.elasticity = other.elasticity;
	}

	FcoseEdge copy() {
		return FcoseEdge._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is FcoseEdge && this.source == other.source && this.target == other.target && (this.idealLength == other.idealLength || (this.idealLength.isNaN && other.idealLength.isNaN)) && (this.elasticity == other.elasticity || (this.elasticity.isNaN && other.elasticity.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.source, this.target, this.idealLength, this.elasticity);
}
