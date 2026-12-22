// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ZenUmlSelfCallGeometry {
	double x = 0.0;
	double y = 0.0;
	double width = 0.0;
	double height = 0.0;
	late String label;
	bool open = false;
	String? number = null;
	late String participant;

	ZenUmlSelfCallGeometry(double X, double Y, double Width, double Height, String Label, bool Open, String? Number, String Participant) {
		this.x = X;
		this.y = Y;
		this.width = Width;
		this.height = Height;
		this.label = Label;
		this.open = Open;
		this.number = Number;
		this.participant = Participant;
	}

	ZenUmlSelfCallGeometry._copy(ZenUmlSelfCallGeometry other) {
		this.x = other.x;
		this.y = other.y;
		this.width = other.width;
		this.height = other.height;
		this.label = other.label;
		this.open = other.open;
		this.number = other.number;
		this.participant = other.participant;
	}

	ZenUmlSelfCallGeometry copy() {
		return ZenUmlSelfCallGeometry._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ZenUmlSelfCallGeometry && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.height == other.height || (this.height.isNaN && other.height.isNaN)) && this.label == other.label && this.open == other.open && this.number == other.number && this.participant == other.participant;
	}

	@override
	int get hashCode => Object.hash(this.x, this.y, this.width, this.height, this.label, this.open, this.number, this.participant);
}
