// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class WardleyArrowPath implements IWardleyShape {
	late List<(double, double)> points;
	String? fill = null;
	String? stroke = null;
	String? _owner = null;

	WardleyArrowPath(List<(double, double)> Points, String? Fill, String? Stroke) {
		this.points = Points;
		this.fill = Fill;
		this.stroke = Stroke;
	}

	WardleyArrowPath._copy(WardleyArrowPath other) {
		this.points = other.points;
		this.fill = other.fill;
		this.stroke = other.stroke;
		this._owner = other._owner;
	}

	WardleyArrowPath copy() {
		return WardleyArrowPath._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is WardleyArrowPath && this.points == other.points && this.fill == other.fill && this.stroke == other.stroke && this._owner == other._owner;
	}

	@override
	int get hashCode => Object.hash(this.points, this.fill, this.stroke, this._owner);

	String? get owner {
		return this._owner;
	}

	set owner(String? value) {
		this._owner = value;
	}
}
