// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class C4RelDrawing {
	late String from;
	late String to;
	ShapePoint start = ShapePoint();
	ShapePoint end = ShapePoint();
	bool isLine = false;
	late String stroke;
	bool arrowEnd = false;
	bool arrowStart = false;
	late List<C4TextLine> texts;

	String get pathData {
		double dx = this.end.x - this.start.x;
		double controlX = (this.start.x + (dx / 2.0)) - (dx / 4.0);
		double controlY = this.start.y + ((this.end.y - this.start.y) / 2.0);
		return "M${C4RelDrawing.n(this.start.x)},${C4RelDrawing.n(this.start.y)} Q${C4RelDrawing.n(controlX)},${C4RelDrawing.n(controlY)} ${C4RelDrawing.n(this.end.x)},${C4RelDrawing.n(this.end.y)} ";
	}

	static String n(double value) {
		return JsNumber.toString_(value);
	}
}
