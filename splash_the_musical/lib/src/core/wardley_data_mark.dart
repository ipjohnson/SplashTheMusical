// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class WardleyDataMark {
	late String text;
	double x = 0.0;
	double y = 0.0;

	WardleyDataMark(String Text, double X, double Y) {
		this.text = Text;
		this.x = X;
		this.y = Y;
	}

	WardleyDataMark._copy(WardleyDataMark other) {
		this.text = other.text;
		this.x = other.x;
		this.y = other.y;
	}

	WardleyDataMark copy() {
		return WardleyDataMark._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is WardleyDataMark && this.text == other.text && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.text, this.x, this.y);
}
