// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class EventModelingLaneDrawing {
	int index = 0;
	late String label;
	double y = 0.0;
	double height = 0.0;

	EventModelingLaneDrawing(int Index, String Label, double Y, double Height) {
		this.index = Index;
		this.label = Label;
		this.y = Y;
		this.height = Height;
	}

	EventModelingLaneDrawing._copy(EventModelingLaneDrawing other) {
		this.index = other.index;
		this.label = other.label;
		this.y = other.y;
		this.height = other.height;
	}

	EventModelingLaneDrawing copy() {
		return EventModelingLaneDrawing._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is EventModelingLaneDrawing && this.index == other.index && this.label == other.label && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.height == other.height || (this.height.isNaN && other.height.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.index, this.label, this.y, this.height);
}
