// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SankeyLinkDrawing {
	late String source;
	late String target;
	String? gradientId = null;
	double gradientX1 = 0.0;
	double gradientX2 = 0.0;
	String? startColor = null;
	String? endColor = null;
	late String path;
	String? stroke = null;
	double strokeWidth = 0.0;
	late SankeyBox box;

	SankeyLinkDrawing(String Source, String Target, String? GradientId, double GradientX1, double GradientX2, String? StartColor, String? EndColor, String Path, String? Stroke, double StrokeWidth, SankeyBox Box) {
		this.source = Source;
		this.target = Target;
		this.gradientId = GradientId;
		this.gradientX1 = GradientX1;
		this.gradientX2 = GradientX2;
		this.startColor = StartColor;
		this.endColor = EndColor;
		this.path = Path;
		this.stroke = Stroke;
		this.strokeWidth = StrokeWidth;
		this.box = Box;
	}

	SankeyLinkDrawing._copy(SankeyLinkDrawing other) {
		this.source = other.source;
		this.target = other.target;
		this.gradientId = other.gradientId;
		this.gradientX1 = other.gradientX1;
		this.gradientX2 = other.gradientX2;
		this.startColor = other.startColor;
		this.endColor = other.endColor;
		this.path = other.path;
		this.stroke = other.stroke;
		this.strokeWidth = other.strokeWidth;
		this.box = other.box;
	}

	SankeyLinkDrawing copy() {
		return SankeyLinkDrawing._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SankeyLinkDrawing && this.source == other.source && this.target == other.target && this.gradientId == other.gradientId && (this.gradientX1 == other.gradientX1 || (this.gradientX1.isNaN && other.gradientX1.isNaN)) && (this.gradientX2 == other.gradientX2 || (this.gradientX2.isNaN && other.gradientX2.isNaN)) && this.startColor == other.startColor && this.endColor == other.endColor && this.path == other.path && this.stroke == other.stroke && (this.strokeWidth == other.strokeWidth || (this.strokeWidth.isNaN && other.strokeWidth.isNaN)) && this.box == other.box;
	}

	@override
	int get hashCode => Object.hash(this.source, this.target, this.gradientId, this.gradientX1, this.gradientX2, this.startColor, this.endColor, this.path, this.stroke, this.strokeWidth, this.box);
}
