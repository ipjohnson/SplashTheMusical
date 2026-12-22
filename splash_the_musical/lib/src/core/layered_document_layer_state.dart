// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class LayeredDocumentLayerState {
	double opacity = 1.0;
	(double, double) translate = (0.0, 0.0);
	double scale = 1.0;
	String stroke = "#000000";
	final List<(String, String)> paint = <(String, String)>[];
	String? fill = null;
	double width = 0.0;
	Float64List? dashes = null;
	double dashOffset = 0.0;
	final List<(AnimationTravel, bool, bool, double, bool)> marks = <(AnimationTravel, bool, bool, double, bool)>[];

	bool get wraps {
		return ((this.opacity < 1.0) || (!((this.translate.$1 == (0.0, 0.0).$1) && (this.translate.$2 == (0.0, 0.0).$2)))) || (this.scale != 1.0);
	}

	Affine? transform(LayeredDocumentLayer layer) {
		if (((this.translate.$1 == (0.0, 0.0).$1) && (this.translate.$2 == (0.0, 0.0).$2)) && (this.scale == 1.0)) {
			return null;
		}
		(double, double) t5683_t = layer.center ?? (0.0, 0.0);
		double cx = t5683_t.$1;
		double cy = t5683_t.$2;
		return Affine.translate(this.translate.$1, this.translate.$2).then(Affine.translate(cx, cy)).then(Affine.scale(this.scale, this.scale)).then(Affine.translate(-cx, -cy));
	}
}
