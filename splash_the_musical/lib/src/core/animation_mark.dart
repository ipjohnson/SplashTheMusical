// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationMark {
	AnimationHighlightStroke? highlight = null;
	AnimationDotFill? dot = null;

	AnimationMark(AnimationHighlightStroke? Highlight, AnimationDotFill? Dot) {
		this.highlight = Highlight;
		this.dot = Dot;
	}

	AnimationMark._copy(AnimationMark other) {
		this.highlight = other.highlight;
		this.dot = other.dot;
	}

	AnimationMark copy() {
		return AnimationMark._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AnimationMark && this.highlight == other.highlight && this.dot == other.dot;
	}

	@override
	int get hashCode => Object.hash(this.highlight, this.dot);
}
