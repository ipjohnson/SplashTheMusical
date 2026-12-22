// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class EventModelingLayoutStepPlaced {
	int index = 0;
	double x = 0.0;
	double r = 0.0;
	double width = 0.0;
	double height = 0.0;
	late EventModelingLayoutStepLane lane;
	late String html;

	EventModelingLayoutStepPlaced(int Index, double X, double R, double Width, double Height, EventModelingLayoutStepLane Lane, String Html) {
		this.index = Index;
		this.x = X;
		this.r = R;
		this.width = Width;
		this.height = Height;
		this.lane = Lane;
		this.html = Html;
	}

	EventModelingLayoutStepPlaced._copy(EventModelingLayoutStepPlaced other) {
		this.index = other.index;
		this.x = other.x;
		this.r = other.r;
		this.width = other.width;
		this.height = other.height;
		this.lane = other.lane;
		this.html = other.html;
	}

	EventModelingLayoutStepPlaced copy() {
		return EventModelingLayoutStepPlaced._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is EventModelingLayoutStepPlaced && this.index == other.index && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.r == other.r || (this.r.isNaN && other.r.isNaN)) && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.height == other.height || (this.height.isNaN && other.height.isNaN)) && this.lane == other.lane && this.html == other.html;
	}

	@override
	int get hashCode => Object.hash(this.index, this.x, this.r, this.width, this.height, this.lane, this.html);
}
