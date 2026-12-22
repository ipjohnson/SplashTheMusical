// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SwimlaneMaterializedGeometryCrossingCandidate {
	int _bends = -1;
	late final List<SwimlanePoint> points;
	List<SwimlaneMaterializedGeometryCrossingSegment?>? segments = null;
	SwimlaneMaterializedGeometryCrossingPairFacts? paired = null;
	List<SwimlaneSegment>? _pathSegments = null;
	SwimlaneRouteShape? _shape = null;
	bool? hitsNode = null;
	SwimlaneEdge? lastConflict = null;

	SwimlaneMaterializedGeometryCrossingCandidate(List<SwimlanePoint> points) {
		this.points = points;
	}

	int get bends {
		return (this._bends >= 0) ? this._bends : (this._bends = SwimlaneGeometry.countOrthogonalBends(this.points, 0.001));
	}

	List<SwimlaneSegment> get pathSegments {
		return this._pathSegments = this._pathSegments ?? SwimlaneMaterializedGeometry.segmentsFor(this.points);
	}

	SwimlaneRouteShape get shape {
		return this._shape = this._shape ?? SwimlaneGeometry.routeShape(this.points);
	}
}
