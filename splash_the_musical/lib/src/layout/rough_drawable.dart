// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class RoughDrawable {
	late String shape;
	late List<RoughOpSet> sets;
	late RoughOptions options;

	RoughDrawable(String Shape, List<RoughOpSet> Sets, RoughOptions Options) {
		this.shape = Shape;
		this.sets = Sets;
		this.options = Options;
	}

	RoughDrawable._copy(RoughDrawable other) {
		this.shape = other.shape;
		this.sets = other.sets;
		this.options = other.options;
	}

	RoughDrawable copy() {
		return RoughDrawable._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is RoughDrawable && this.shape == other.shape && this.sets == other.sets && this.options == other.options;
	}

	@override
	int get hashCode => Object.hash(this.shape, this.sets, this.options);
}
