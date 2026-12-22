// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class WardleyLine implements IWardleyShape {
	String? class_ = null;
	double x1 = 0.0;
	double y1 = 0.0;
	double x2 = 0.0;
	double y2 = 0.0;
	String? stroke = null;
	double strokeWidth = 0.0;
	String? _owner = null;
	String? dashArray = null;
	double? opacity = null;
	int markerStart = 0;
	int markerEnd = 0;

	WardleyLine(String? Class, double X1, double Y1, double X2, double Y2, String? Stroke, double StrokeWidth) {
		this.class_ = Class;
		this.x1 = X1;
		this.y1 = Y1;
		this.x2 = X2;
		this.y2 = Y2;
		this.stroke = Stroke;
		this.strokeWidth = StrokeWidth;
	}

	WardleyLine._copy(WardleyLine other) {
		this.class_ = other.class_;
		this.x1 = other.x1;
		this.y1 = other.y1;
		this.x2 = other.x2;
		this.y2 = other.y2;
		this.stroke = other.stroke;
		this.strokeWidth = other.strokeWidth;
		this._owner = other._owner;
		this.dashArray = other.dashArray;
		this.opacity = other.opacity;
		this.markerStart = other.markerStart;
		this.markerEnd = other.markerEnd;
	}

	WardleyLine copy() {
		return WardleyLine._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is WardleyLine && this.class_ == other.class_ && (this.x1 == other.x1 || (this.x1.isNaN && other.x1.isNaN)) && (this.y1 == other.y1 || (this.y1.isNaN && other.y1.isNaN)) && (this.x2 == other.x2 || (this.x2.isNaN && other.x2.isNaN)) && (this.y2 == other.y2 || (this.y2.isNaN && other.y2.isNaN)) && this.stroke == other.stroke && (this.strokeWidth == other.strokeWidth || (this.strokeWidth.isNaN && other.strokeWidth.isNaN)) && this._owner == other._owner && this.dashArray == other.dashArray && (this.opacity == other.opacity || ((this.opacity?.isNaN ?? false) && (other.opacity?.isNaN ?? false))) && this.markerStart == other.markerStart && this.markerEnd == other.markerEnd;
	}

	@override
	int get hashCode => Object.hash(this.class_, this.x1, this.y1, this.x2, this.y2, this.stroke, this.strokeWidth, this._owner, this.dashArray, this.opacity, this.markerStart, this.markerEnd);

	String? get owner {
		return this._owner;
	}

	set owner(String? value) {
		this._owner = value;
	}
}
