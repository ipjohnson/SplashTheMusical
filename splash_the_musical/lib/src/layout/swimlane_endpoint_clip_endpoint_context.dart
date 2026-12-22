// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SwimlaneEndpointClipEndpointContext {
	late SwimlaneEdge edge;
	late List<SwimlanePoint> points;
	SwimlaneRect? srcRect = null;
	SwimlaneRect? dstRect = null;

	SwimlaneEndpointClipEndpointContext(SwimlaneEdge Edge, List<SwimlanePoint> Points, SwimlaneRect? SrcRect, SwimlaneRect? DstRect) {
		this.edge = Edge;
		this.points = Points;
		this.srcRect = SrcRect;
		this.dstRect = DstRect;
	}

	SwimlaneEndpointClipEndpointContext._copy(SwimlaneEndpointClipEndpointContext other) {
		this.edge = other.edge;
		this.points = other.points;
		this.srcRect = other.srcRect;
		this.dstRect = other.dstRect;
	}

	SwimlaneEndpointClipEndpointContext copy() {
		return SwimlaneEndpointClipEndpointContext._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SwimlaneEndpointClipEndpointContext && this.edge == other.edge && this.points == other.points && this.srcRect == other.srcRect && this.dstRect == other.dstRect;
	}

	@override
	int get hashCode => Object.hash(this.edge, this.points, this.srcRect, this.dstRect);
}
