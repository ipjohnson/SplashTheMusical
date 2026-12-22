// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationReaderTimeRef {
	late AnimationTime time;
	late AnimationReaderNode node;

	AnimationReaderTimeRef.ofAnimationTimeAnimationReaderNode(AnimationTime Time, AnimationReaderNode Node) {
		this.time = Time;
		this.node = Node;
	}

	AnimationReaderTimeRef();

	AnimationReaderTimeRef._copy(AnimationReaderTimeRef other) {
		this.time = other.time;
		this.node = other.node;
	}

	AnimationReaderTimeRef copy() {
		return AnimationReaderTimeRef._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AnimationReaderTimeRef && this.time == other.time && this.node == other.node;
	}

	@override
	int get hashCode => Object.hash(this.time, this.node);
}
