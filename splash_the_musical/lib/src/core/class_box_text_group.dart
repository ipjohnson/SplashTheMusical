// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ClassBoxTextGroup {
	final List<(FlowchartLabelBox, double)> texts = <(FlowchartLabelBox, double)>[];
	ShapeBounds bounds = ShapeBounds.none;

	double get width {
		return this.bounds.isEmpty ? 0.0 : this.bounds.width;
	}

	double get height {
		return this.bounds.isEmpty ? 0.0 : this.bounds.height;
	}

	double add(FlowchartLabelBox box, double yOffset) {
		int lines = math.max(1, box.lines.length);
		double y = ((-box.height) / ((2 * lines).toDouble())) + yOffset;
		this.texts.add((box, y));
		if ((box.width > 0.0) || (box.height > 0.0)) {
			double top = y + (box.html ? 0.0 : box.y);
			this.bounds = this.bounds.union(ShapeBounds.ofDoubleDoubleDoubleDouble(0.0, top, box.width, top + box.height));
		}
		return box.height;
	}
}
