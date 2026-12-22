// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowEdge {
	late String id;
	int index = 0;
	late String start;
	late String end;
	String label = "";
	int labelType = 0;
	double minLen = 1.0;
	String labelPos = "c";
	String arrowTypeStart = "none";
	String arrowTypeEnd = "arrow_point";
	int stroke = 0;
	String? curve = null;
	String classes = "";
	List<String> styles = <String>[];
	List<String> cssCompiledStyles = <String>[];
	bool animated = false;
	String? animationClass = null;
	FlowEdgeStep? step = null;
	bool keepsPoints = false;
	String? pattern = null;
	String? startLabelLeft = null;
	String? startLabelRight = null;
	String? endLabelLeft = null;
	String? endLabelRight = null;
	List<(String, double, double)> terminalLabelSizes = <(String, double, double)>[];
	Map<String, PathPoint>? terminalLabelCenters = null;
	double width = 0.0;
	double height = 0.0;
	FlowchartLabelBox? labelBox = null;
	List<PathPoint>? points = null;
	double x = 0.0;
	double y = 0.0;
	bool hasPosition = false;
	String? fromCluster = null;
	String? toCluster = null;
	String? selfLoopId = null;
	int selfLoopOrder = -1;
	FlowEdge? originalEdge = null;

	FlowEdge();

	FlowEdge._copy(FlowEdge other) {
		this.id = other.id;
		this.index = other.index;
		this.start = other.start;
		this.end = other.end;
		this.label = other.label;
		this.labelType = other.labelType;
		this.minLen = other.minLen;
		this.labelPos = other.labelPos;
		this.arrowTypeStart = other.arrowTypeStart;
		this.arrowTypeEnd = other.arrowTypeEnd;
		this.stroke = other.stroke;
		this.curve = other.curve;
		this.classes = other.classes;
		this.styles = other.styles;
		this.cssCompiledStyles = other.cssCompiledStyles;
		this.animated = other.animated;
		this.animationClass = other.animationClass;
		this.step = other.step;
		this.keepsPoints = other.keepsPoints;
		this.pattern = other.pattern;
		this.startLabelLeft = other.startLabelLeft;
		this.startLabelRight = other.startLabelRight;
		this.endLabelLeft = other.endLabelLeft;
		this.endLabelRight = other.endLabelRight;
		this.terminalLabelSizes = other.terminalLabelSizes;
		this.terminalLabelCenters = other.terminalLabelCenters;
		this.width = other.width;
		this.height = other.height;
		this.labelBox = other.labelBox;
		this.points = other.points;
		this.x = other.x;
		this.y = other.y;
		this.hasPosition = other.hasPosition;
		this.fromCluster = other.fromCluster;
		this.toCluster = other.toCluster;
		this.selfLoopId = other.selfLoopId;
		this.selfLoopOrder = other.selfLoopOrder;
		this.originalEdge = other.originalEdge;
	}

	FlowEdge copy() {
		return FlowEdge._copy(this);
	}

	FlowEdge clone() {
		return this.copy();
	}
}
