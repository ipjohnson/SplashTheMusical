// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class TreemapLayoutStepBounds {
	double minX = double.infinity;
	double minY = double.infinity;
	double maxX = double.negativeInfinity;
	double maxY = double.negativeInfinity;

	bool get isEmpty {
		return this.minX > this.maxX;
	}

	void addRect(double x, double y, double width, double height) {
		if ((width > 0.0) && (height > 0.0)) {
			this.add(x, y, x + width, y + height);
		}
	}

	void addText(ITextMeasurer measurer, String text, FontSpec font, double x, double y, int anchor, int baseline) {
		if (text.length == 0) {
			return;
		}
		TextMetrics metrics = TreemapLayoutStep.measure(measurer, text, font);
		double left = (anchor == 1) ? (x - (metrics.width / 2.0)) : ((anchor == 2) ? (x - metrics.width) : x);
		double line = y + TreemapLayoutStep.textShift(measurer, font, baseline);
		this.add(left, line - metrics.ascent, left + metrics.width, line + metrics.descent);
	}

	void add(double minX, double minY, double maxX, double maxY) {
		this.minX = math.min(this.minX, minX);
		this.minY = math.min(this.minY, minY);
		this.maxX = math.max(this.maxX, maxX);
		this.maxY = math.max(this.maxY, maxY);
	}
}
