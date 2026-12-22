// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationReaderTargetShare {
	int index = 0;
	int count = 0;

	AnimationReaderTargetShare.ofIntInt(int Index, int Count) {
		this.index = Index;
		this.count = Count;
	}

	AnimationReaderTargetShare();

	AnimationReaderTargetShare._copy(AnimationReaderTargetShare other) {
		this.index = other.index;
		this.count = other.count;
	}

	AnimationReaderTargetShare copy() {
		return AnimationReaderTargetShare._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AnimationReaderTargetShare && this.index == other.index && this.count == other.count;
	}

	@override
	int get hashCode => Object.hash(this.index, this.count);
}
