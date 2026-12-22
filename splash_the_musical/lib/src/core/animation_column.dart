// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationColumn extends AnimationValue {
	late String column;

	AnimationColumn(String Column) {
		this.column = Column;
	}

	AnimationColumn._copy(AnimationColumn other) : super._copy(other) {
		this.column = other.column;
	}

	AnimationColumn copy() {
		return AnimationColumn._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return super == other && other is AnimationColumn && this.column == other.column;
	}

	@override
	int get hashCode => Object.hash(super.hashCode, this.column);
}
