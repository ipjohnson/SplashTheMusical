// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class LookShadow {
	double _offsetX = 0.0;
	double _offsetY = 0.0;
	double _blur = 0.0;
	late String _color;
	double _opacity = 0.0;
	String? _activeColor = null;
	double _activeOpacity = 0.5;
	double _activeBlur = 10.0;

	LookShadow(double offsetX, double offsetY, double blur, String color, double opacity) {
		this.offsetX = offsetX;
		this.offsetY = offsetY;
		this.blur = blur;
		this.color = color;
		this.opacity = opacity;
	}

	LookShadow._copy(LookShadow other) {
		this._offsetX = other._offsetX;
		this._offsetY = other._offsetY;
		this._blur = other._blur;
		this._color = other._color;
		this._opacity = other._opacity;
		this._activeColor = other._activeColor;
		this._activeOpacity = other._activeOpacity;
		this._activeBlur = other._activeBlur;
	}

	LookShadow copy() {
		return LookShadow._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is LookShadow && (this._offsetX == other._offsetX || (this._offsetX.isNaN && other._offsetX.isNaN)) && (this._offsetY == other._offsetY || (this._offsetY.isNaN && other._offsetY.isNaN)) && (this._blur == other._blur || (this._blur.isNaN && other._blur.isNaN)) && this._color == other._color && (this._opacity == other._opacity || (this._opacity.isNaN && other._opacity.isNaN)) && this._activeColor == other._activeColor && (this._activeOpacity == other._activeOpacity || (this._activeOpacity.isNaN && other._activeOpacity.isNaN)) && (this._activeBlur == other._activeBlur || (this._activeBlur.isNaN && other._activeBlur.isNaN));
	}

	@override
	int get hashCode => Object.hash(this._offsetX, this._offsetY, this._blur, this._color, this._opacity, this._activeColor, this._activeOpacity, this._activeBlur);

	double get offsetX {
		return this._offsetX;
	}

	set offsetX(double value) {
		this._offsetX = LookChecks.offset(value, "OffsetX");
	}

	double get offsetY {
		return this._offsetY;
	}

	set offsetY(double value) {
		this._offsetY = LookChecks.offset(value, "OffsetY");
	}

	double get blur {
		return this._blur;
	}

	set blur(double value) {
		this._blur = LookChecks.length(value, "Blur");
	}

	String get color {
		return this._color;
	}

	set color(String value) {
		this._color = LookChecks.color(value, "Color");
	}

	double get opacity {
		return this._opacity;
	}

	set opacity(double value) {
		this._opacity = LookChecks.opacity(value, "Opacity");
	}

	String? get activeColor {
		return this._activeColor;
	}

	set activeColor(String? value) {
		this._activeColor = (value == null) ? null : LookChecks.color(value!, "ActiveColor");
	}

	double get activeOpacity {
		return this._activeOpacity;
	}

	set activeOpacity(double value) {
		this._activeOpacity = LookChecks.opacity(value, "ActiveOpacity");
	}

	double get activeBlur {
		return this._activeBlur;
	}

	set activeBlur(double value) {
		this._activeBlur = LookChecks.length(value, "ActiveBlur");
	}
}
