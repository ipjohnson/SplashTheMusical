// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class CynefinText {
	late String text;
	double x = 0.0;
	double y = 0.0;
	String? owner = null;

	CynefinText.ofStringDoubleDoubleString(String Text, double X, double Y, String? Owner) {
		this.text = Text;
		this.x = X;
		this.y = Y;
		this.owner = Owner;
	}

	CynefinText();

	CynefinText._copy(CynefinText other) {
		this.text = other.text;
		this.x = other.x;
		this.y = other.y;
		this.owner = other.owner;
	}

	CynefinText copy() {
		return CynefinText._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is CynefinText && this.text == other.text && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && this.owner == other.owner;
	}

	@override
	int get hashCode => Object.hash(this.text, this.x, this.y, this.owner);
}
