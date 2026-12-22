// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class WardleyCircle implements IWardleyShape {
	String? class_ = null;
	double cx = 0.0;
	double cy = 0.0;
	double r = 0.0;
	String? fill = null;
	String? stroke = null;
	double strokeWidth = 0.0;
	String? _owner = null;

	WardleyCircle(String? Class, double Cx, double Cy, double R, String? Fill, String? Stroke, double StrokeWidth) {
		this.class_ = Class;
		this.cx = Cx;
		this.cy = Cy;
		this.r = R;
		this.fill = Fill;
		this.stroke = Stroke;
		this.strokeWidth = StrokeWidth;
	}

	WardleyCircle._copy(WardleyCircle other) {
		this.class_ = other.class_;
		this.cx = other.cx;
		this.cy = other.cy;
		this.r = other.r;
		this.fill = other.fill;
		this.stroke = other.stroke;
		this.strokeWidth = other.strokeWidth;
		this._owner = other._owner;
	}

	WardleyCircle copy() {
		return WardleyCircle._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is WardleyCircle && this.class_ == other.class_ && (this.cx == other.cx || (this.cx.isNaN && other.cx.isNaN)) && (this.cy == other.cy || (this.cy.isNaN && other.cy.isNaN)) && (this.r == other.r || (this.r.isNaN && other.r.isNaN)) && this.fill == other.fill && this.stroke == other.stroke && (this.strokeWidth == other.strokeWidth || (this.strokeWidth.isNaN && other.strokeWidth.isNaN)) && this._owner == other._owner;
	}

	@override
	int get hashCode => Object.hash(this.class_, this.cx, this.cy, this.r, this.fill, this.stroke, this.strokeWidth, this._owner);

	String? get owner {
		return this._owner;
	}

	set owner(String? value) {
		this._owner = value;
	}
}
