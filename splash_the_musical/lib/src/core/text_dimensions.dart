// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class TextDimensions {
	double width = 0.0;
	double height = 0.0;
	double lineHeight = 0.0;

	TextDimensions.ofDoubleDoubleDouble(double Width, double Height, double LineHeight) {
		this.width = Width;
		this.height = Height;
		this.lineHeight = LineHeight;
	}

	TextDimensions();

	TextDimensions._copy(TextDimensions other) {
		this.width = other.width;
		this.height = other.height;
		this.lineHeight = other.lineHeight;
	}

	TextDimensions copy() {
		return TextDimensions._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is TextDimensions && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.height == other.height || (this.height.isNaN && other.height.isNaN)) && (this.lineHeight == other.lineHeight || (this.lineHeight.isNaN && other.lineHeight.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.width, this.height, this.lineHeight);
}
