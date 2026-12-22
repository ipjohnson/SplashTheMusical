// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupLine {
	int start = 0;
	int length = 0;
	double width = 0.0;
	double top = 0.0;
	double height = 0.0;
	double baseline = 0.0;

	MockupLine.ofIntIntDoubleDoubleDoubleDouble(int Start, int Length, double Width, double Top, double Height, double Baseline) {
		this.start = Start;
		this.length = Length;
		this.width = Width;
		this.top = Top;
		this.height = Height;
		this.baseline = Baseline;
	}

	MockupLine();

	MockupLine._copy(MockupLine other) {
		this.start = other.start;
		this.length = other.length;
		this.width = other.width;
		this.top = other.top;
		this.height = other.height;
		this.baseline = other.baseline;
	}

	MockupLine copy() {
		return MockupLine._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is MockupLine && this.start == other.start && this.length == other.length && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.top == other.top || (this.top.isNaN && other.top.isNaN)) && (this.height == other.height || (this.height.isNaN && other.height.isNaN)) && (this.baseline == other.baseline || (this.baseline.isNaN && other.baseline.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.start, this.length, this.width, this.top, this.height, this.baseline);
}
