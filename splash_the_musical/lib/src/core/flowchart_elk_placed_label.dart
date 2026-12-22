// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartElkPlacedLabel {
	late FlowEdge edge;
	late String key;
	late PathPoint center;
	double width = 0.0;
	double height = 0.0;
	bool atStart = false;
	int segment = 0;
	late PathPoint from;
	late PathPoint to;
	double length = 0.0;

	FlowchartElkPlacedLabel.ofFlowEdgeStringPathPointDoubleDoubleBoolIntPathPointPathPointDouble(FlowEdge Edge, String Key, PathPoint Center, double Width, double Height, bool AtStart, int Segment, PathPoint From, PathPoint To, double Length) {
		this.edge = Edge;
		this.key = Key;
		this.center = Center;
		this.width = Width;
		this.height = Height;
		this.atStart = AtStart;
		this.segment = Segment;
		this.from = From;
		this.to = To;
		this.length = Length;
	}

	FlowchartElkPlacedLabel();

	FlowchartElkPlacedLabel._copy(FlowchartElkPlacedLabel other) {
		this.edge = other.edge;
		this.key = other.key;
		this.center = other.center;
		this.width = other.width;
		this.height = other.height;
		this.atStart = other.atStart;
		this.segment = other.segment;
		this.from = other.from;
		this.to = other.to;
		this.length = other.length;
	}

	FlowchartElkPlacedLabel copy() {
		return FlowchartElkPlacedLabel._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is FlowchartElkPlacedLabel && this.edge == other.edge && this.key == other.key && this.center == other.center && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.height == other.height || (this.height.isNaN && other.height.isNaN)) && this.atStart == other.atStart && this.segment == other.segment && this.from == other.from && this.to == other.to && (this.length == other.length || (this.length.isNaN && other.length.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.edge, this.key, this.center, this.width, this.height, this.atStart, this.segment, this.from, this.to, this.length);
}
