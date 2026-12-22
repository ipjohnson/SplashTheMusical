// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ZenUmlDividerGeometry {
	double y = 0.0;
	double width = 0.0;
	late String label;
	double labelWidth = 0.0;

	ZenUmlDividerGeometry(double Y, double Width, String Label, double LabelWidth) {
		this.y = Y;
		this.width = Width;
		this.label = Label;
		this.labelWidth = LabelWidth;
	}

	ZenUmlDividerGeometry._copy(ZenUmlDividerGeometry other) {
		this.y = other.y;
		this.width = other.width;
		this.label = other.label;
		this.labelWidth = other.labelWidth;
	}

	ZenUmlDividerGeometry copy() {
		return ZenUmlDividerGeometry._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ZenUmlDividerGeometry && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && this.label == other.label && (this.labelWidth == other.labelWidth || (this.labelWidth.isNaN && other.labelWidth.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.y, this.width, this.label, this.labelWidth);
}
