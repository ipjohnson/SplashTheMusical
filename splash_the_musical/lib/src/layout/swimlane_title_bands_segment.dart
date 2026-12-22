// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SwimlaneTitleBandsSegment {
	late SwimlanePoint a;
	late SwimlanePoint b;
	bool horizontal = false;
	bool vertical = false;

	SwimlaneTitleBandsSegment.ofSwimlanePointSwimlanePointBoolBool(SwimlanePoint A, SwimlanePoint B, bool Horizontal, bool Vertical) {
		this.a = A;
		this.b = B;
		this.horizontal = Horizontal;
		this.vertical = Vertical;
	}

	SwimlaneTitleBandsSegment();

	SwimlaneTitleBandsSegment._copy(SwimlaneTitleBandsSegment other) {
		this.a = other.a;
		this.b = other.b;
		this.horizontal = other.horizontal;
		this.vertical = other.vertical;
	}

	SwimlaneTitleBandsSegment copy() {
		return SwimlaneTitleBandsSegment._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SwimlaneTitleBandsSegment && this.a == other.a && this.b == other.b && this.horizontal == other.horizontal && this.vertical == other.vertical;
	}

	@override
	int get hashCode => Object.hash(this.a, this.b, this.horizontal, this.vertical);
}
