// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ShapeColors {
	String? lineColor = null;
	String? mainBackground = null;
	String? nodeBorder = null;
	String? stateBorder = null;

	ShapeColors.ofStringStringStringString(String? LineColor, String? MainBackground, String? NodeBorder, String? StateBorder) {
		this.lineColor = LineColor;
		this.mainBackground = MainBackground;
		this.nodeBorder = NodeBorder;
		this.stateBorder = StateBorder;
	}

	ShapeColors();

	ShapeColors._copy(ShapeColors other) {
		this.lineColor = other.lineColor;
		this.mainBackground = other.mainBackground;
		this.nodeBorder = other.nodeBorder;
		this.stateBorder = other.stateBorder;
	}

	ShapeColors copy() {
		return ShapeColors._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ShapeColors && this.lineColor == other.lineColor && this.mainBackground == other.mainBackground && this.nodeBorder == other.nodeBorder && this.stateBorder == other.stateBorder;
	}

	@override
	int get hashCode => Object.hash(this.lineColor, this.mainBackground, this.nodeBorder, this.stateBorder);
}
