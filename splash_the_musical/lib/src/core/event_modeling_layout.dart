// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class EventModelingLayout extends DiagramLayout {
	List<EventModelingLaneDrawing> lanes = <EventModelingLaneDrawing>[];
	double laneWidth = 0.0;
	List<EventModelingBoxDrawing> boxes = <EventModelingBoxDrawing>[];
	List<EventModelingRelationDrawing> relations = <EventModelingRelationDrawing>[];
	String markerId = "";
	String? arrowheadFill = null;
	String? relationStroke = null;
	String? laneFill = null;
	String? laneStroke = null;

	EventModelingLayout(double width, double? height) : super(width, height) {
	}
}
