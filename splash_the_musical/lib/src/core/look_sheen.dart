// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class LookSheen {
	double _topOpacity = 0.0;
	double _bottomOpacity = 0.0;
	String _color = "#ffffff";
	String? _bottomColor = null;

	LookSheen(double topOpacity, double bottomOpacity) {
		this.topOpacity = topOpacity;
		this.bottomOpacity = bottomOpacity;
	}

	LookSheen._copy(LookSheen other) {
		this._topOpacity = other._topOpacity;
		this._bottomOpacity = other._bottomOpacity;
		this._color = other._color;
		this._bottomColor = other._bottomColor;
	}

	LookSheen copy() {
		return LookSheen._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is LookSheen && (this._topOpacity == other._topOpacity || (this._topOpacity.isNaN && other._topOpacity.isNaN)) && (this._bottomOpacity == other._bottomOpacity || (this._bottomOpacity.isNaN && other._bottomOpacity.isNaN)) && this._color == other._color && this._bottomColor == other._bottomColor;
	}

	@override
	int get hashCode => Object.hash(this._topOpacity, this._bottomOpacity, this._color, this._bottomColor);

	double get topOpacity {
		return this._topOpacity;
	}

	set topOpacity(double value) {
		this._topOpacity = LookChecks.opacity(value, "TopOpacity");
	}

	double get bottomOpacity {
		return this._bottomOpacity;
	}

	set bottomOpacity(double value) {
		this._bottomOpacity = LookChecks.opacity(value, "BottomOpacity");
	}

	String get color {
		return this._color;
	}

	set color(String value) {
		this._color = LookChecks.color(value, "Color");
	}

	String? get bottomColor {
		return this._bottomColor;
	}

	set bottomColor(String? value) {
		this._bottomColor = (value == null) ? null : LookChecks.color(value!, "BottomColor");
	}
}
