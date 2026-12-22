// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupPolygon implements ISvgValue {
	late Float64List points;
	int count = 0;

	MockupPolygon.ofDoubleArrayInt(Float64List Points, int Count) {
		this.points = Points;
		this.count = Count;
	}

	MockupPolygon();

	MockupPolygon._copy(MockupPolygon other) {
		this.points = other.points;
		this.count = other.count;
	}

	MockupPolygon copy() {
		return MockupPolygon._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is MockupPolygon && this.points == other.points && this.count == other.count;
	}

	@override
	int get hashCode => Object.hash(this.points, this.count);

	bool tryFormat(Uint16List destination_a, int destination_o, int destination_n, Int32List written) {
		SvgText text = SvgText.ofCharSpan(destination_a, destination_o, destination_n);
		for (int i = 0; (i + 1) < this.count; i += 2) {
			Uint16List t20049_a = chars((i == 0) ? "M" : " L");
			text.appendCharSpan(t20049_a, 0, t20049_a.length);
			text.appendDouble(this.points[i]);
			text.appendCharSpan(chars(" "), 0, 1);
			text.appendDouble(this.points[i + 1]);
		}
		text.appendCharSpan(chars(" Z"), 0, 2);
		written[0] = text.length;
		return !text.overflowed;
	}
}
