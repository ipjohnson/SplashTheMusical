// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SwimlaneRouterRoutedLine {
	int orient = 0;
	double coord = 0.0;
	double from = 0.0;
	double to = 0.0;

	SwimlaneRouterRoutedLine.ofSwimlaneRouterOrientationDoubleDoubleDouble(int Orient, double Coord, double From, double To) {
		this.orient = Orient;
		this.coord = Coord;
		this.from = From;
		this.to = To;
	}

	SwimlaneRouterRoutedLine();

	SwimlaneRouterRoutedLine._copy(SwimlaneRouterRoutedLine other) {
		this.orient = other.orient;
		this.coord = other.coord;
		this.from = other.from;
		this.to = other.to;
	}

	SwimlaneRouterRoutedLine copy() {
		return SwimlaneRouterRoutedLine._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SwimlaneRouterRoutedLine && this.orient == other.orient && (this.coord == other.coord || (this.coord.isNaN && other.coord.isNaN)) && (this.from == other.from || (this.from.isNaN && other.from.isNaN)) && (this.to == other.to || (this.to.isNaN && other.to.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.orient, this.coord, this.from, this.to);
}
