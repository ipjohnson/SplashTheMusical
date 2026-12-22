// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartEdgeDrawing {
	late String id;
	int index = 0;
	late String start;
	late String end;
	late String pathData;
	ShapeBounds pathBounds = ShapeBounds();
	late String classes;
	String? markerStart = null;
	String? markerEnd = null;
	List<ColoredMarker> coloredMarkers = <ColoredMarker>[];
	String pathStyle = "";
	String labelStyles = "";
	String? styleClass = null;
	String? labelStyleClass = null;
	bool invisible = false;
	bool thick = false;
	FlowchartLabelBox? label = null;
	double labelX = 0.0;
	double labelY = 0.0;
	List<FlowchartTerminalLabel> terminals = <FlowchartTerminalLabel>[];
	List<PathPoint> dataPoints = <PathPoint>[];
	List<PathPoint> linePoints = <PathPoint>[];
	FlowchartEdgeStep? step = null;
	String? strokePaint = null;
	FlowchartStepBadge? badge = null;
}
