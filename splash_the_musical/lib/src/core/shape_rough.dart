// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ShapeRough {
	static final ShapeRough unfilled = ShapeRough.buildUnfilled();
	static const String NoFill = "\u0000undefined";
	bool nodeOverrides = true;
	double? roughness = null;
	String? fill = null;
	String? fillStyle = null;
	double? fillWeight = null;
	double? hachureGap = null;
	double? hachureAngle = null;
	String? stroke = null;
	double? strokeWidth = null;
	List<double>? strokeLineDash = null;
	String? fillVariable = null;
	List<String>? strokeVariables = null;

	ShapeRough();

	ShapeRough._copy(ShapeRough other) {
		this.nodeOverrides = other.nodeOverrides;
		this.roughness = other.roughness;
		this.fill = other.fill;
		this.fillStyle = other.fillStyle;
		this.fillWeight = other.fillWeight;
		this.hachureGap = other.hachureGap;
		this.hachureAngle = other.hachureAngle;
		this.stroke = other.stroke;
		this.strokeWidth = other.strokeWidth;
		this.strokeLineDash = other.strokeLineDash;
		this.fillVariable = other.fillVariable;
		this.strokeVariables = other.strokeVariables;
	}

	ShapeRough copy() {
		return ShapeRough._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ShapeRough && this.nodeOverrides == other.nodeOverrides && (this.roughness == other.roughness || ((this.roughness?.isNaN ?? false) && (other.roughness?.isNaN ?? false))) && this.fill == other.fill && this.fillStyle == other.fillStyle && (this.fillWeight == other.fillWeight || ((this.fillWeight?.isNaN ?? false) && (other.fillWeight?.isNaN ?? false))) && (this.hachureGap == other.hachureGap || ((this.hachureGap?.isNaN ?? false) && (other.hachureGap?.isNaN ?? false))) && (this.hachureAngle == other.hachureAngle || ((this.hachureAngle?.isNaN ?? false) && (other.hachureAngle?.isNaN ?? false))) && this.stroke == other.stroke && (this.strokeWidth == other.strokeWidth || ((this.strokeWidth?.isNaN ?? false) && (other.strokeWidth?.isNaN ?? false))) && this.strokeLineDash == other.strokeLineDash && this.fillVariable == other.fillVariable && this.strokeVariables == other.strokeVariables;
	}

	@override
	int get hashCode => Object.hash(this.nodeOverrides, this.roughness, this.fill, this.fillStyle, this.fillWeight, this.hachureGap, this.hachureAngle, this.stroke, this.strokeWidth, this.strokeLineDash, this.fillVariable, this.strokeVariables);

	static ShapeRough buildUnfilled() {
		ShapeRough t21173_new = ShapeRough();
		t21173_new.fill = "none";
		return t21173_new;
	}
}
