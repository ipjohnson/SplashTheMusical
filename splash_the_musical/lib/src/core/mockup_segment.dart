// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupSegment {
	int start = 0;
	int length = 0;
	late MockupStyle style;
	late FontSpec font;
	MockupNode? owner = null;
	double above = 0.0;
	double below = 0.0;

	MockupSegment(int Start, int Length, MockupStyle Style, FontSpec Font, MockupNode? Owner, double Above, double Below) {
		this.start = Start;
		this.length = Length;
		this.style = Style;
		this.font = Font;
		this.owner = Owner;
		this.above = Above;
		this.below = Below;
	}

	MockupSegment._copy(MockupSegment other) {
		this.start = other.start;
		this.length = other.length;
		this.style = other.style;
		this.font = other.font;
		this.owner = other.owner;
		this.above = other.above;
		this.below = other.below;
	}

	MockupSegment copy() {
		return MockupSegment._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is MockupSegment && this.start == other.start && this.length == other.length && this.style == other.style && this.font == other.font && this.owner == other.owner && (this.above == other.above || (this.above.isNaN && other.above.isNaN)) && (this.below == other.below || (this.below.isNaN && other.below.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.start, this.length, this.style, this.font, this.owner, this.above, this.below);

	int get end {
		return this.start + this.length;
	}
}
