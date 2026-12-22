// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationDash extends AnimationValue {
	late List<double> pattern;
	double offset = 0.0;

	AnimationDash(List<double> Pattern, double Offset) {
		this.pattern = Pattern;
		this.offset = Offset;
	}

	AnimationDash._copy(AnimationDash other) : super._copy(other) {
		this.pattern = other.pattern;
		this.offset = other.offset;
	}

	AnimationDash copy() {
		return AnimationDash._copy(this);
	}

	bool equals(AnimationDash? other) {
		return ((other != null) && DoubleTests.equals(this.offset, other!.offset)) && AnimationDash.samePattern(this.pattern, other!.pattern);
	}

	@override
	bool operator ==(Object other) => other is AnimationDash && equals(other);

	int getHashCode() {
		return HashCodeCombine.combineIntInt(HashCodeCombine.hashDouble(this.offset), this.pattern.length);
	}

	@override
	int get hashCode => getHashCode();

	static bool samePattern(List<double> a, List<double> b) {
		if (a.length != b.length) {
			return false;
		}
		for (int i = 0; i < a.length; i++) {
			if (!DoubleTests.equals(a[i], b[i])) {
				return false;
			}
		}
		return true;
	}
}
