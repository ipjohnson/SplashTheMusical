// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class LookPaint {
	late String fill;
	late String stroke;

	LookPaint.ofStringString(String Fill, String Stroke) {
		this.fill = Fill;
		this.stroke = Stroke;
	}

	LookPaint();

	LookPaint._copy(LookPaint other) {
		this.fill = other.fill;
		this.stroke = other.stroke;
	}

	LookPaint copy() {
		return LookPaint._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is LookPaint && this.fill == other.fill && this.stroke == other.stroke;
	}

	@override
	int get hashCode => Object.hash(this.fill, this.stroke);
}
