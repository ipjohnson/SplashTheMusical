// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class EdgeLabelTag extends EdgeLabelBackground {
	late String fill;
	String? stroke = null;
	static const double PatchX = 16.0;
	static const double PatchY = 8.0;
	static const double Radius = 6.0;

	EdgeLabelTag(String Fill, String? Stroke, String Paint, bool Html) : super(Paint, Html, 1) {
		this.fill = Fill;
		this.stroke = Stroke;
	}

	EdgeLabelTag._copy(EdgeLabelTag other) : super._copy(other) {
		this.fill = other.fill;
		this.stroke = other.stroke;
	}

	EdgeLabelTag copy() {
		return EdgeLabelTag._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return super == other && other is EdgeLabelTag && this.fill == other.fill && this.stroke == other.stroke;
	}

	@override
	int get hashCode => Object.hash(super.hashCode, this.fill, this.stroke);
}
