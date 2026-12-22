// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationElement {
	late String id;
	int kind = 0;

	AnimationElement.ofStringAnimationElementKind(String Id, int Kind) {
		this.id = Id;
		this.kind = Kind;
	}

	AnimationElement();

	AnimationElement._copy(AnimationElement other) {
		this.id = other.id;
		this.kind = other.kind;
	}

	AnimationElement copy() {
		return AnimationElement._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AnimationElement && this.id == other.id && this.kind == other.kind;
	}

	@override
	int get hashCode => Object.hash(this.id, this.kind);
}
