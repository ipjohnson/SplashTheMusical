// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ZenUmlOccurrenceGeometry {
	double x = 0.0;
	double y = 0.0;
	double width = 0.0;
	double height = 0.0;
	late String participant;
	String? number = null;

	ZenUmlOccurrenceGeometry(double X, double Y, double Width, double Height, String Participant, String? Number) {
		this.x = X;
		this.y = Y;
		this.width = Width;
		this.height = Height;
		this.participant = Participant;
		this.number = Number;
	}

	ZenUmlOccurrenceGeometry._copy(ZenUmlOccurrenceGeometry other) {
		this.x = other.x;
		this.y = other.y;
		this.width = other.width;
		this.height = other.height;
		this.participant = other.participant;
		this.number = other.number;
	}

	ZenUmlOccurrenceGeometry copy() {
		return ZenUmlOccurrenceGeometry._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ZenUmlOccurrenceGeometry && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.height == other.height || (this.height.isNaN && other.height.isNaN)) && this.participant == other.participant && this.number == other.number;
	}

	@override
	int get hashCode => Object.hash(this.x, this.y, this.width, this.height, this.participant, this.number);
}
