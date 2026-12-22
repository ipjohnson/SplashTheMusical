// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SankeyNodeDrawing {
	late String id;
	late String elementId;
	double x0 = 0.0;
	double y0 = 0.0;
	double x1 = 0.0;
	double y1 = 0.0;
	String? fill = null;

	SankeyNodeDrawing(String Id, String ElementId, double X0, double Y0, double X1, double Y1, String? Fill) {
		this.id = Id;
		this.elementId = ElementId;
		this.x0 = X0;
		this.y0 = Y0;
		this.x1 = X1;
		this.y1 = Y1;
		this.fill = Fill;
	}

	SankeyNodeDrawing._copy(SankeyNodeDrawing other) {
		this.id = other.id;
		this.elementId = other.elementId;
		this.x0 = other.x0;
		this.y0 = other.y0;
		this.x1 = other.x1;
		this.y1 = other.y1;
		this.fill = other.fill;
	}

	SankeyNodeDrawing copy() {
		return SankeyNodeDrawing._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SankeyNodeDrawing && this.id == other.id && this.elementId == other.elementId && (this.x0 == other.x0 || (this.x0.isNaN && other.x0.isNaN)) && (this.y0 == other.y0 || (this.y0.isNaN && other.y0.isNaN)) && (this.x1 == other.x1 || (this.x1.isNaN && other.x1.isNaN)) && (this.y1 == other.y1 || (this.y1.isNaN && other.y1.isNaN)) && this.fill == other.fill;
	}

	@override
	int get hashCode => Object.hash(this.id, this.elementId, this.x0, this.y0, this.x1, this.y1, this.fill);
}
