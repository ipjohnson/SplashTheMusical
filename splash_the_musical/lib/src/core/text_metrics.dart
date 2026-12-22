// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class TextMetrics {
	double width = 0.0;
	double ascent = 0.0;
	double descent = 0.0;
	double xHeight = 0.0;

	TextMetrics.ofDoubleDoubleDouble(double Width, double Ascent, double Descent) {
		this.width = Width;
		this.ascent = Ascent;
		this.descent = Descent;
	}

	TextMetrics();

	TextMetrics._copy(TextMetrics other) {
		this.width = other.width;
		this.ascent = other.ascent;
		this.descent = other.descent;
		this.xHeight = other.xHeight;
	}

	TextMetrics copy() {
		return TextMetrics._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is TextMetrics && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.ascent == other.ascent || (this.ascent.isNaN && other.ascent.isNaN)) && (this.descent == other.descent || (this.descent.isNaN && other.descent.isNaN)) && (this.xHeight == other.xHeight || (this.xHeight.isNaN && other.xHeight.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.width, this.ascent, this.descent, this.xHeight);

	double get height {
		return this.ascent + this.descent;
	}
}
