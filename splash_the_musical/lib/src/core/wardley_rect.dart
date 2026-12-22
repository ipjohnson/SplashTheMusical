// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class WardleyRect implements IWardleyShape {
	String? class_ = null;
	double? x = null;
	double? y = null;
	double width = 0.0;
	double height = 0.0;
	String? fill = null;
	String? _owner = null;
	String? stroke = null;
	double? strokeWidth = null;
	double? radius = null;

	WardleyRect(String? Class, double? X, double? Y, double Width, double Height, String? Fill) {
		this.class_ = Class;
		this.x = X;
		this.y = Y;
		this.width = Width;
		this.height = Height;
		this.fill = Fill;
	}

	WardleyRect._copy(WardleyRect other) {
		this.class_ = other.class_;
		this.x = other.x;
		this.y = other.y;
		this.width = other.width;
		this.height = other.height;
		this.fill = other.fill;
		this._owner = other._owner;
		this.stroke = other.stroke;
		this.strokeWidth = other.strokeWidth;
		this.radius = other.radius;
	}

	WardleyRect copy() {
		return WardleyRect._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is WardleyRect && this.class_ == other.class_ && (this.x == other.x || ((this.x?.isNaN ?? false) && (other.x?.isNaN ?? false))) && (this.y == other.y || ((this.y?.isNaN ?? false) && (other.y?.isNaN ?? false))) && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.height == other.height || (this.height.isNaN && other.height.isNaN)) && this.fill == other.fill && this._owner == other._owner && this.stroke == other.stroke && (this.strokeWidth == other.strokeWidth || ((this.strokeWidth?.isNaN ?? false) && (other.strokeWidth?.isNaN ?? false))) && (this.radius == other.radius || ((this.radius?.isNaN ?? false) && (other.radius?.isNaN ?? false)));
	}

	@override
	int get hashCode => Object.hash(this.class_, this.x, this.y, this.width, this.height, this.fill, this._owner, this.stroke, this.strokeWidth, this.radius);

	String? get owner {
		return this._owner;
	}

	set owner(String? value) {
		this._owner = value;
	}
}
