// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SvgTranslate implements ISvgValue {
	double x = 0.0;
	double y = 0.0;
	late String separator;

	SvgTranslate.ofDoubleDoubleString(double X, double Y, String Separator) {
		this.x = X;
		this.y = Y;
		this.separator = Separator;
	}

	SvgTranslate();

	SvgTranslate._copy(SvgTranslate other) {
		this.x = other.x;
		this.y = other.y;
		this.separator = other.separator;
	}

	SvgTranslate copy() {
		return SvgTranslate._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SvgTranslate && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && this.separator == other.separator;
	}

	@override
	int get hashCode => Object.hash(this.x, this.y, this.separator);

	bool tryFormat(Uint16List destination_a, int destination_o, int destination_n, Int32List written) {
		SvgText text = SvgText.ofCharSpan(destination_a, destination_o, destination_n);
		text.appendCharSpan(chars("translate("), 0, 10);
		text.appendDouble(this.x);
		text.appendCharSpan(chars(this.separator), 0, this.separator.length);
		text.appendDouble(this.y);
		text.appendCharSpan(chars(")"), 0, 1);
		written[0] = text.length;
		return !text.overflowed;
	}
}
