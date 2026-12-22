// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class TreemapLayoutStepLeafSizes {
	double label = 0.0;
	double value = 0.0;
	double minLabel = 0.0;
	double minValue = 0.0;
	double padding = 0.0;
	double threshold = 0.0;
	double spacing = 0.0;
	static final TreemapLayoutStepLeafSizes Simple = TreemapLayoutStepLeafSizes(38.0, 28.0, 8.0, 6.0, 4.0, 10.0, 2.0);
	static final TreemapLayoutStepLeafSizes Complex = TreemapLayoutStepLeafSizes(16.0, 14.0, 4.0, 4.0, 2.0, 8.0, 1.0);

	TreemapLayoutStepLeafSizes(double Label, double Value, double MinLabel, double MinValue, double Padding, double Threshold, double Spacing) {
		this.label = Label;
		this.value = Value;
		this.minLabel = MinLabel;
		this.minValue = MinValue;
		this.padding = Padding;
		this.threshold = Threshold;
		this.spacing = Spacing;
	}

	TreemapLayoutStepLeafSizes._copy(TreemapLayoutStepLeafSizes other) {
		this.label = other.label;
		this.value = other.value;
		this.minLabel = other.minLabel;
		this.minValue = other.minValue;
		this.padding = other.padding;
		this.threshold = other.threshold;
		this.spacing = other.spacing;
	}

	TreemapLayoutStepLeafSizes copy() {
		return TreemapLayoutStepLeafSizes._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is TreemapLayoutStepLeafSizes && (this.label == other.label || (this.label.isNaN && other.label.isNaN)) && (this.value == other.value || (this.value.isNaN && other.value.isNaN)) && (this.minLabel == other.minLabel || (this.minLabel.isNaN && other.minLabel.isNaN)) && (this.minValue == other.minValue || (this.minValue.isNaN && other.minValue.isNaN)) && (this.padding == other.padding || (this.padding.isNaN && other.padding.isNaN)) && (this.threshold == other.threshold || (this.threshold.isNaN && other.threshold.isNaN)) && (this.spacing == other.spacing || (this.spacing.isNaN && other.spacing.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.label, this.value, this.minLabel, this.minValue, this.padding, this.threshold, this.spacing);
}
