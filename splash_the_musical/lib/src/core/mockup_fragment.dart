// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupFragment {
	late MockupSegment segment;
	int start = 0;
	int length = 0;
	double x = 0.0;
	double width = 0.0;

	MockupFragment.ofMockupSegmentIntIntDoubleDouble(MockupSegment Segment, int Start, int Length, double X, double Width) {
		this.segment = Segment;
		this.start = Start;
		this.length = Length;
		this.x = X;
		this.width = Width;
	}

	MockupFragment();

	MockupFragment._copy(MockupFragment other) {
		this.segment = other.segment;
		this.start = other.start;
		this.length = other.length;
		this.x = other.x;
		this.width = other.width;
	}

	MockupFragment copy() {
		return MockupFragment._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is MockupFragment && this.segment == other.segment && this.start == other.start && this.length == other.length && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.width == other.width || (this.width.isNaN && other.width.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.segment, this.start, this.length, this.x, this.width);
}
