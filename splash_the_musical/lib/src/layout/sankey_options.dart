// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SankeyOptions {
	double x0 = 0.0;
	double y0 = 0.0;
	double x1 = 1.0;
	double y1 = 1.0;
	double nodeWidth = 24.0;
	double nodePadding = 8.0;
	int align = 0;
	int iterations = 6;

	SankeyOptions();

	SankeyOptions._copy(SankeyOptions other) {
		this.x0 = other.x0;
		this.y0 = other.y0;
		this.x1 = other.x1;
		this.y1 = other.y1;
		this.nodeWidth = other.nodeWidth;
		this.nodePadding = other.nodePadding;
		this.align = other.align;
		this.iterations = other.iterations;
	}

	SankeyOptions copy() {
		return SankeyOptions._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SankeyOptions && (this.x0 == other.x0 || (this.x0.isNaN && other.x0.isNaN)) && (this.y0 == other.y0 || (this.y0.isNaN && other.y0.isNaN)) && (this.x1 == other.x1 || (this.x1.isNaN && other.x1.isNaN)) && (this.y1 == other.y1 || (this.y1.isNaN && other.y1.isNaN)) && (this.nodeWidth == other.nodeWidth || (this.nodeWidth.isNaN && other.nodeWidth.isNaN)) && (this.nodePadding == other.nodePadding || (this.nodePadding.isNaN && other.nodePadding.isNaN)) && this.align == other.align && this.iterations == other.iterations;
	}

	@override
	int get hashCode => Object.hash(this.x0, this.y0, this.x1, this.y1, this.nodeWidth, this.nodePadding, this.align, this.iterations);
}
