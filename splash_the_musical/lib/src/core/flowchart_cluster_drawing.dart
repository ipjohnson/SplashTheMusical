// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartClusterDrawing {
	late String id;
	late String domId;
	String shape = "rect";
	(double, double)? inner = null;
	List<ShapeElement>? rough = null;
	SwimlaneBand? laneTitle = null;
	SwimlaneBand? laneBody = null;
	SwimlaneBand? boundaryBody = null;
	SwimlaneBand? boundaryTab = null;
	bool labelTurned = false;
	late String classes;
	double x = 0.0;
	double y = 0.0;
	double width = 0.0;
	double height = 0.0;
	late FlowchartLabelBox label;
	String nodeStyles = "";
	String labelStyles = "";
	String? colorId = null;
	String? styleClass = null;
	double labelX = 0.0;
	double labelY = 0.0;
}
