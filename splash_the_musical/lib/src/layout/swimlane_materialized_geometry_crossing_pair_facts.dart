// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SwimlaneMaterializedGeometryCrossingPairFacts {
	bool hitsNode = false;
	late List<SwimlanePoint> path;
	String key = "";
	List<SwimlaneSegment> segments = <SwimlaneSegment>[];
	List<SwimlaneMaterializedGeometryCrossingSegment?> crossingSegments = <SwimlaneMaterializedGeometryCrossingSegment?>[];
	List<SwimlaneMaterializedGeometryCrossingSegment?> horizontal = <SwimlaneMaterializedGeometryCrossingSegment?>[];
	List<SwimlaneMaterializedGeometryCrossingSegment?> vertical = <SwimlaneMaterializedGeometryCrossingSegment?>[];
	int bends = 0;
	int totalBends = 0;
	double length = 0.0;
	SwimlaneRouteShape? shape = null;
	SwimlaneEdge? firstConflict = null;
	SwimlaneEdge? secondConflict = null;
}
