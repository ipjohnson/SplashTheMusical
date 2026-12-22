// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SwimlanePoint {
	double x = 0.0;
	double y = 0.0;

	SwimlanePoint(double x, double y) {
		this.x = x;
		this.y = y;
	}

	SwimlanePoint copy() {
		return SwimlanePoint(this.x, this.y);
	}

	bool equalsSwimlanePoint(SwimlanePoint? other) {
		return ((other != null) && DoubleTests.equals(this.x, other!.x)) && DoubleTests.equals(this.y, other!.y);
	}

	bool equals(Object? obj) {
		return this.equalsSwimlanePoint(obj is SwimlanePoint ? obj as SwimlanePoint : null);
	}

	@override
	bool operator ==(Object other) => equals(other);

	int getHashCode() {
		return HashCodeCombine.combineIntInt(HashCodeCombine.hashDouble(this.x), HashCodeCombine.hashDouble(this.y));
	}

	@override
	int get hashCode => getHashCode();

	String toString() {
		int text_n = 65;
		int text_o = stack.allocU16(text_n);
		Uint16List text_a = stack.u16;
		final text_ma = text_a;
		final text_mo = text_o;
		try {
			int length = JsNumber.format(this.x, text_a, text_o, text_n);
			text_a[text_o + (length++)] = 44;
			length += JsNumber.format(this.y, text_a, text_o + length, text_n - length);
			return String.fromCharCodes(text_a, text_o, text_o + length);
		} finally {
			stack.freeU16(text_ma, text_mo);
		}
	}
}
