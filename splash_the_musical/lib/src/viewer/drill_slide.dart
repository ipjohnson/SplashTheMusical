// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../viewer.dart';

final class DrillSlide {
	int band = 0;
	bool leaving = false;
	double fromX = 0.0;
	double toX = 0.0;
	double fromOpacity = 0.0;
	double toOpacity = 0.0;
	double begin = 0.0;
	double end = 0.0;

	DrillSlide(int Band, bool Leaving, double FromX, double ToX, double FromOpacity, double ToOpacity, double Begin, double End) {
		this.band = Band;
		this.leaving = Leaving;
		this.fromX = FromX;
		this.toX = ToX;
		this.fromOpacity = FromOpacity;
		this.toOpacity = ToOpacity;
		this.begin = Begin;
		this.end = End;
	}

	DrillSlide._copy(DrillSlide other) {
		this.band = other.band;
		this.leaving = other.leaving;
		this.fromX = other.fromX;
		this.toX = other.toX;
		this.fromOpacity = other.fromOpacity;
		this.toOpacity = other.toOpacity;
		this.begin = other.begin;
		this.end = other.end;
	}

	DrillSlide copy() {
		return DrillSlide._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is DrillSlide && this.band == other.band && this.leaving == other.leaving && (this.fromX == other.fromX || (this.fromX.isNaN && other.fromX.isNaN)) && (this.toX == other.toX || (this.toX.isNaN && other.toX.isNaN)) && (this.fromOpacity == other.fromOpacity || (this.fromOpacity.isNaN && other.fromOpacity.isNaN)) && (this.toOpacity == other.toOpacity || (this.toOpacity.isNaN && other.toOpacity.isNaN)) && (this.begin == other.begin || (this.begin.isNaN && other.begin.isNaN)) && (this.end == other.end || (this.end.isNaN && other.end.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.band, this.leaving, this.fromX, this.toX, this.fromOpacity, this.toOpacity, this.begin, this.end);
}
