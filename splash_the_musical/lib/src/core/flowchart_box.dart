// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartBox {
	late String kind;
	late String name;
	double x = 0.0;
	double y = 0.0;
	double width = 0.0;
	double height = 0.0;

	FlowchartBox.ofStringStringDoubleDoubleDoubleDouble(String Kind, String Name, double X, double Y, double Width, double Height) {
		this.kind = Kind;
		this.name = Name;
		this.x = X;
		this.y = Y;
		this.width = Width;
		this.height = Height;
	}

	FlowchartBox();

	FlowchartBox._copy(FlowchartBox other) {
		this.kind = other.kind;
		this.name = other.name;
		this.x = other.x;
		this.y = other.y;
		this.width = other.width;
		this.height = other.height;
	}

	FlowchartBox copy() {
		return FlowchartBox._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is FlowchartBox && this.kind == other.kind && this.name == other.name && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.height == other.height || (this.height.isNaN && other.height.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.kind, this.name, this.x, this.y, this.width, this.height);
}
