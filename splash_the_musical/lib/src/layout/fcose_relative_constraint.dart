// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class FcoseRelativeConstraint {
	bool horizontal = false;
	late String first;
	late String second;
	double gap = 0.0;

	FcoseRelativeConstraint.ofBoolStringStringDouble(bool Horizontal, String First, String Second, double Gap) {
		this.horizontal = Horizontal;
		this.first = First;
		this.second = Second;
		this.gap = Gap;
	}

	FcoseRelativeConstraint();

	FcoseRelativeConstraint._copy(FcoseRelativeConstraint other) {
		this.horizontal = other.horizontal;
		this.first = other.first;
		this.second = other.second;
		this.gap = other.gap;
	}

	FcoseRelativeConstraint copy() {
		return FcoseRelativeConstraint._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is FcoseRelativeConstraint && this.horizontal == other.horizontal && this.first == other.first && this.second == other.second && (this.gap == other.gap || (this.gap.isNaN && other.gap.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.horizontal, this.first, this.second, this.gap);
}
