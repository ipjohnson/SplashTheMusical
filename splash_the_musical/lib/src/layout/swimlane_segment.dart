// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SwimlaneSegment {
	int index = 0;
	late SwimlanePoint a;
	late SwimlanePoint b;
	bool horizontal = false;
	bool vertical = false;

	SwimlaneSegment.ofIntSwimlanePointSwimlanePointBoolBool(int Index, SwimlanePoint A, SwimlanePoint B, bool Horizontal, bool Vertical) {
		this.index = Index;
		this.a = A;
		this.b = B;
		this.horizontal = Horizontal;
		this.vertical = Vertical;
	}

	SwimlaneSegment();

	SwimlaneSegment._copy(SwimlaneSegment other) {
		this.index = other.index;
		this.a = other.a;
		this.b = other.b;
		this.horizontal = other.horizontal;
		this.vertical = other.vertical;
	}

	SwimlaneSegment copy() {
		return SwimlaneSegment._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SwimlaneSegment && this.index == other.index && this.a == other.a && this.b == other.b && this.horizontal == other.horizontal && this.vertical == other.vertical;
	}

	@override
	int get hashCode => Object.hash(this.index, this.a, this.b, this.horizontal, this.vertical);
}
