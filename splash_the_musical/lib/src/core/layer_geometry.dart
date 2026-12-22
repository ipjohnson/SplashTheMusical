// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class LayerGeometry {
	late String name;
	late String outline;
	late Affine toRoot;
	String? ownTransform = null;
	late Paint fill;
	double fillOpacity = 0.0;
	late Paint stroke;
	double strokeOpacity = 0.0;
	double strokeWidth = 0.0;
	Float64List? dashes = null;
	double dashOffset = 0.0;
	int tagStart = 0;
	int tagEnd = 0;
	int end = 0;

	LayerGeometry(String Name, String Outline, Affine ToRoot, String? OwnTransform, Paint Fill, double FillOpacity, Paint Stroke, double StrokeOpacity, double StrokeWidth, Float64List? Dashes, double DashOffset) {
		this.name = Name;
		this.outline = Outline;
		this.toRoot = ToRoot;
		this.ownTransform = OwnTransform;
		this.fill = Fill;
		this.fillOpacity = FillOpacity;
		this.stroke = Stroke;
		this.strokeOpacity = StrokeOpacity;
		this.strokeWidth = StrokeWidth;
		this.dashes = Dashes;
		this.dashOffset = DashOffset;
	}

	LayerGeometry._copy(LayerGeometry other) {
		this.name = other.name;
		this.outline = other.outline;
		this.toRoot = other.toRoot;
		this.ownTransform = other.ownTransform;
		this.fill = other.fill;
		this.fillOpacity = other.fillOpacity;
		this.stroke = other.stroke;
		this.strokeOpacity = other.strokeOpacity;
		this.strokeWidth = other.strokeWidth;
		this.dashes = other.dashes;
		this.dashOffset = other.dashOffset;
		this.tagStart = other.tagStart;
		this.tagEnd = other.tagEnd;
		this.end = other.end;
	}

	LayerGeometry copy() {
		return LayerGeometry._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is LayerGeometry && this.name == other.name && this.outline == other.outline && this.toRoot == other.toRoot && this.ownTransform == other.ownTransform && this.fill == other.fill && (this.fillOpacity == other.fillOpacity || (this.fillOpacity.isNaN && other.fillOpacity.isNaN)) && this.stroke == other.stroke && (this.strokeOpacity == other.strokeOpacity || (this.strokeOpacity.isNaN && other.strokeOpacity.isNaN)) && (this.strokeWidth == other.strokeWidth || (this.strokeWidth.isNaN && other.strokeWidth.isNaN)) && this.dashes == other.dashes && (this.dashOffset == other.dashOffset || (this.dashOffset.isNaN && other.dashOffset.isNaN)) && this.tagStart == other.tagStart && this.tagEnd == other.tagEnd && this.end == other.end;
	}

	@override
	int get hashCode => Object.hash(this.name, this.outline, this.toRoot, this.ownTransform, this.fill, this.fillOpacity, this.stroke, this.strokeOpacity, this.strokeWidth, this.dashes, this.dashOffset, this.tagStart, this.tagEnd, this.end);
}
