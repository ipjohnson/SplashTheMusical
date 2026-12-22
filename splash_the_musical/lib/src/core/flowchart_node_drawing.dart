// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartNodeDrawing {
	late String id;
	late String domId;
	String classes = "node default";
	double x = 0.0;
	double y = 0.0;
	ShapeGeometry? geometry = null;
	FlowchartLabelBox? label = null;
	List<(FlowchartLabelBox, double, double)>? labels = null;
	List<FlowLabelGroup>? labelGroups = null;
	String nodeStyles = "";
	String labelStyles = "";
	String? colorId = null;
	bool linked = false;
	String? styleClass = null;
	String? icon = null;
	String? iconColor = null;
	String? image = null;
	bool isGroup = false;
	bool isDummy = false;
	bool isBackground = false;
	FlowchartDrawing? subgraph = null;
}
