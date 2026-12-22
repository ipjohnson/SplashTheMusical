// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class CynefinCurve implements ISvgValue {
	late Float64List values;

	CynefinCurve.ofDoubleArray(Float64List Values) {
		this.values = Values;
	}

	CynefinCurve();

	CynefinCurve._copy(CynefinCurve other) {
		this.values = other.values;
	}

	CynefinCurve copy() {
		return CynefinCurve._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is CynefinCurve && this.values == other.values;
	}

	@override
	int get hashCode => this.values.hashCode;

	bool tryFormat(Uint16List destination_a, int destination_o, int destination_n, Int32List written) {
		SvgText text = SvgText.ofCharSpan(destination_a, destination_o, destination_n);
		text.appendCharSpan(chars("M"), 0, 1);
		text.appendDouble(this.values[0]);
		text.appendCharSpan(chars(","), 0, 1);
		text.appendDouble(this.values[1]);
		for (int at = 2; (at + 5) < this.values.length; at += 6) {
			text.appendCharSpan(chars(" C"), 0, 2);
			text.appendDouble(this.values[at]);
			text.appendCharSpan(chars(","), 0, 1);
			text.appendDouble(this.values[at + 1]);
			text.appendCharSpan(chars(" "), 0, 1);
			text.appendDouble(this.values[at + 2]);
			text.appendCharSpan(chars(","), 0, 1);
			text.appendDouble(this.values[at + 3]);
			text.appendCharSpan(chars(" "), 0, 1);
			text.appendDouble(this.values[at + 4]);
			text.appendCharSpan(chars(","), 0, 1);
			text.appendDouble(this.values[at + 5]);
		}
		written[0] = text.length;
		return !text.overflowed;
	}
}
