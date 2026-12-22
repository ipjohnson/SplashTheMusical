// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RolePaint {
	late String color;
	late String on;

	RolePaint.ofStringString(String Color, String On) {
		this.color = Color;
		this.on = On;
	}

	RolePaint();

	RolePaint._copy(RolePaint other) {
		this.color = other.color;
		this.on = other.on;
	}

	RolePaint copy() {
		return RolePaint._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is RolePaint && this.color == other.color && this.on == other.on;
	}

	@override
	int get hashCode => Object.hash(this.color, this.on);
}
