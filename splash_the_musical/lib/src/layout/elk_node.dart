// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class ElkNode {
	double _x = double.nan;
	double _y = double.nan;
	double _width = double.nan;
	double _height = double.nan;
	late String id;
	Map<String, String>? layoutOptions = null;
	List<ElkLabel>? labels = null;
	List<ElkNode>? children = null;
	List<ElkEdge>? edges = null;

	double? get x {
		return this._x.isNaN ? null : this._x;
	}

	set x(double? value) {
		this._x = value ?? double.nan;
	}

	double? get y {
		return this._y.isNaN ? null : this._y;
	}

	set y(double? value) {
		this._y = value ?? double.nan;
	}

	double? get width {
		return this._width.isNaN ? null : this._width;
	}

	set width(double? value) {
		this._width = value ?? double.nan;
	}

	double? get height {
		return this._height.isNaN ? null : this._height;
	}

	set height(double? value) {
		this._height = value ?? double.nan;
	}
}
