// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationColor extends AnimationValue {
	late String value;
	static const String InheritValue = "inherit";
	static final AnimationColor inherit = AnimationColor("inherit");

	AnimationColor(String Value) {
		this.value = Value;
	}

	AnimationColor._copy(AnimationColor other) : super._copy(other) {
		this.value = other.value;
	}

	AnimationColor copy() {
		return AnimationColor._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return super == other && other is AnimationColor && this.value == other.value;
	}

	@override
	int get hashCode => Object.hash(super.hashCode, this.value);

	bool get isInherit {
		return this.value == "inherit";
	}
}
