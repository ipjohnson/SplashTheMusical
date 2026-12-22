// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SwimlaneThreeSegmentRoute {
	bool hvh = false;
	late SwimlanePoint p0;
	late SwimlanePoint p1;
	late SwimlanePoint p2;
	late SwimlanePoint p3;

	SwimlaneThreeSegmentRoute(bool Hvh, SwimlanePoint P0, SwimlanePoint P1, SwimlanePoint P2, SwimlanePoint P3) {
		this.hvh = Hvh;
		this.p0 = P0;
		this.p1 = P1;
		this.p2 = P2;
		this.p3 = P3;
	}

	SwimlaneThreeSegmentRoute._copy(SwimlaneThreeSegmentRoute other) {
		this.hvh = other.hvh;
		this.p0 = other.p0;
		this.p1 = other.p1;
		this.p2 = other.p2;
		this.p3 = other.p3;
	}

	SwimlaneThreeSegmentRoute copy() {
		return SwimlaneThreeSegmentRoute._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SwimlaneThreeSegmentRoute && this.hvh == other.hvh && this.p0 == other.p0 && this.p1 == other.p1 && this.p2 == other.p2 && this.p3 == other.p3;
	}

	@override
	int get hashCode => Object.hash(this.hvh, this.p0, this.p1, this.p2, this.p3);
}
