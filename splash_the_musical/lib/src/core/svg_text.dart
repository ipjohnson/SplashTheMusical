// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SvgText {
	late Uint16List destination_a;
	int _destination_o = 0;
	int _destination_n = 0;
	int length = 0;
	bool overflowed = false;

	SvgText.ofCharSpan(Uint16List destination_a, int destination_o, int destination_n) {
		int t21290_o = destination_o;
		int t21291_n = destination_n;
		this.destination_a = destination_a;
		this._destination_o = t21290_o;
		this._destination_n = t21291_n;
	}

	SvgText();

	SvgText._copy(SvgText other) {
		this.destination_a = other.destination_a;
		this._destination_o = other._destination_o;
		this._destination_n = other._destination_n;
		this.length = other.length;
		this.overflowed = other.overflowed;
	}

	SvgText copy() {
		return SvgText._copy(this);
	}

	void appendCharSpan(Uint16List text_a, int text_o, int text_n) {
		if (this.overflowed || (!SpanTryCopyTo.tryCopyToCharSpanCharSpan(text_a, text_o, text_n, this.destination_a, this._destination_o + this.length, this._destination_n - this.length))) {
			this.overflowed = true;
			return;
		}
		this.length += text_n;
	}

	void appendDouble(double value) {
		if (this.overflowed || ((this._destination_n - this.length) < 32)) {
			this.overflowed = true;
			return;
		}
		this.length += JsNumber.format(value, this.destination_a, this._destination_o + this.length, this._destination_n - this.length);
	}

	void trimEnd(int character) {
		while (((!this.overflowed) && (this.length > 0)) && (this.destination_a[this._destination_o + (this.length - 1)] == character)) {
			this.length--;
		}
	}

	static String format<T extends ISvgValue>(T value) {
		Uint16List buffer = Uint16List(256);
		Int32List written = Int32List(1);
		while (!value.tryFormat(buffer, 0, buffer.length, written)) {
			buffer = Uint16List(buffer.length * 2);
		}
		return String.fromCharCodes(buffer, 0, written[0]);
	}
}
