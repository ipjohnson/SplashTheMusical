// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartStyle {
	late String diagramType;
	late String look;
	String? nodeFill = null;
	String? nodeStroke = null;
	String? clusterFill = null;
	String? clusterStroke = null;
	String? lineColor = null;
	String? textColor = null;
	double fontSize = 0.0;
	String? theme = null;
	(String?, String?)? gradient = null;
	String? markerStrokeWidth = null;
	int markers = 0;
	EdgeLabelBackground? edgeLabelBackground = null;
	PictureLabelBackground? pictureLabelBackground = null;
	double? edgeLabelFontSize = null;
	double? cornerRadius = null;
	StateCorners? stateCorners = null;
	LookShadow? shadow = null;
	LookSheen? sheen = null;

	FlowchartStyle(String DiagramType, String Look, String? NodeFill, String? NodeStroke, String? ClusterFill, String? ClusterStroke, String? LineColor, String? TextColor, double FontSize) {
		this.diagramType = DiagramType;
		this.look = Look;
		this.nodeFill = NodeFill;
		this.nodeStroke = NodeStroke;
		this.clusterFill = ClusterFill;
		this.clusterStroke = ClusterStroke;
		this.lineColor = LineColor;
		this.textColor = TextColor;
		this.fontSize = FontSize;
	}

	FlowchartStyle._copy(FlowchartStyle other) {
		this.diagramType = other.diagramType;
		this.look = other.look;
		this.nodeFill = other.nodeFill;
		this.nodeStroke = other.nodeStroke;
		this.clusterFill = other.clusterFill;
		this.clusterStroke = other.clusterStroke;
		this.lineColor = other.lineColor;
		this.textColor = other.textColor;
		this.fontSize = other.fontSize;
		this.theme = other.theme;
		this.gradient = other.gradient;
		this.markerStrokeWidth = other.markerStrokeWidth;
		this.markers = other.markers;
		this.edgeLabelBackground = other.edgeLabelBackground;
		this.pictureLabelBackground = other.pictureLabelBackground;
		this.edgeLabelFontSize = other.edgeLabelFontSize;
		this.cornerRadius = other.cornerRadius;
		this.stateCorners = other.stateCorners;
		this.shadow = other.shadow;
		this.sheen = other.sheen;
	}

	FlowchartStyle copy() {
		return FlowchartStyle._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is FlowchartStyle && this.diagramType == other.diagramType && this.look == other.look && this.nodeFill == other.nodeFill && this.nodeStroke == other.nodeStroke && this.clusterFill == other.clusterFill && this.clusterStroke == other.clusterStroke && this.lineColor == other.lineColor && this.textColor == other.textColor && (this.fontSize == other.fontSize || (this.fontSize.isNaN && other.fontSize.isNaN)) && this.theme == other.theme && (this.gradient == null ? other.gradient == null : other.gradient != null && (this.gradient!.$1 == other.gradient!.$1 && this.gradient!.$2 == other.gradient!.$2)) && this.markerStrokeWidth == other.markerStrokeWidth && this.markers == other.markers && this.edgeLabelBackground == other.edgeLabelBackground && this.pictureLabelBackground == other.pictureLabelBackground && (this.edgeLabelFontSize == other.edgeLabelFontSize || ((this.edgeLabelFontSize?.isNaN ?? false) && (other.edgeLabelFontSize?.isNaN ?? false))) && (this.cornerRadius == other.cornerRadius || ((this.cornerRadius?.isNaN ?? false) && (other.cornerRadius?.isNaN ?? false))) && this.stateCorners == other.stateCorners && this.shadow == other.shadow && this.sheen == other.sheen;
	}

	@override
	int get hashCode => Object.hash(this.diagramType, this.look, this.nodeFill, this.nodeStroke, this.clusterFill, this.clusterStroke, this.lineColor, this.textColor, this.fontSize, this.theme, this.gradient, this.markerStrokeWidth, this.markers, this.edgeLabelBackground, this.pictureLabelBackground, this.edgeLabelFontSize, this.cornerRadius, this.stateCorners, this.shadow, this.sheen);
}
