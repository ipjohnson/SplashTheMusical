// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FocusChange {
	late TimeSpan at;
	late List<AnimationElement> lit;
	bool close = false;

	FocusChange(TimeSpan At, List<AnimationElement> Lit, bool Close) {
		this.at = At;
		this.lit = Lit;
		this.close = Close;
	}

	FocusChange._copy(FocusChange other) {
		this.at = other.at;
		this.lit = other.lit;
		this.close = other.close;
	}

	FocusChange copy() {
		return FocusChange._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is FocusChange && this.at == other.at && this.lit == other.lit && this.close == other.close;
	}

	@override
	int get hashCode => Object.hash(this.at, this.lit, this.close);
}
