// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class LayeredDocumentLayer {
	late final String id;
	int kind = 0;
	int index = 0;
	LayerGeometry? geometry = null;
	(double, double)? center = null;
	(double, double, double, double)? box = null;
	final List<LayerSpan> spans = <LayerSpan>[];
	final List<AnimationTrack> tracks = <AnimationTrack>[];

	LayeredDocumentLayer(String id, int kind, int index, LayerGeometry? geometry, (double, double)? center) {
		this.id = id;
		this.kind = kind;
		this.index = index;
		this.geometry = geometry;
		this.center = center;
	}

	String get strokeColor {
		LayerGeometry? g = null;
		String? stroke = null;
		return (((g = this.geometry) != null) && ((stroke = LayeredDocument.color(g!.stroke, g!.strokeOpacity)) != null)) ? stroke! : "#000000";
	}

	String ownColor(int property) {
		LayerGeometry? g = null;
		String? color = null;
		return (((g = this.geometry) != null) && ((color = (property == 3) ? LayeredDocument.color(g!.fill, g!.fillOpacity) : LayeredDocument.color(g!.stroke, g!.strokeOpacity)) != null)) ? color! : "#00000000";
	}
}
