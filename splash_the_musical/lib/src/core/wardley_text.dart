// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class WardleyText implements IWardleyShape {
	String? class_ = null;
	double x = 0.0;
	double y = 0.0;
	late String text;
	String? fill = null;
	double fontSize = 0.0;
	String? _owner = null;
	String? fontWeight = null;
	String? anchor = null;
	String? baseline = null;
	(double, double, double)? rotation = null;

	WardleyText(String? Class, double X, double Y, String Text, String? Fill, double FontSize) {
		this.class_ = Class;
		this.x = X;
		this.y = Y;
		this.text = Text;
		this.fill = Fill;
		this.fontSize = FontSize;
	}

	WardleyText._copy(WardleyText other) {
		this.class_ = other.class_;
		this.x = other.x;
		this.y = other.y;
		this.text = other.text;
		this.fill = other.fill;
		this.fontSize = other.fontSize;
		this._owner = other._owner;
		this.fontWeight = other.fontWeight;
		this.anchor = other.anchor;
		this.baseline = other.baseline;
		this.rotation = other.rotation;
	}

	WardleyText copy() {
		return WardleyText._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is WardleyText && this.class_ == other.class_ && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && this.text == other.text && this.fill == other.fill && (this.fontSize == other.fontSize || (this.fontSize.isNaN && other.fontSize.isNaN)) && this._owner == other._owner && this.fontWeight == other.fontWeight && this.anchor == other.anchor && this.baseline == other.baseline && (this.rotation == null ? other.rotation == null : other.rotation != null && ((this.rotation!.$1 == other.rotation!.$1 || (this.rotation!.$1.isNaN && other.rotation!.$1.isNaN)) && (this.rotation!.$2 == other.rotation!.$2 || (this.rotation!.$2.isNaN && other.rotation!.$2.isNaN)) && (this.rotation!.$3 == other.rotation!.$3 || (this.rotation!.$3.isNaN && other.rotation!.$3.isNaN))));
	}

	@override
	int get hashCode => Object.hash(this.class_, this.x, this.y, this.text, this.fill, this.fontSize, this._owner, this.fontWeight, this.anchor, this.baseline, this.rotation);

	String? get owner {
		return this._owner;
	}

	set owner(String? value) {
		this._owner = value;
	}
}
