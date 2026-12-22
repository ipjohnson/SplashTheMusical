// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SwimlaneMaterializedGeometryTerminalLane {
	late SwimlaneEdge edge;
	late String nodeId;
	bool atStart = false;
	bool vertical = false;
	double coord = 0.0;
	double min = 0.0;
	double max = 0.0;
	late SwimlanePoint boundary;
	late SwimlanePoint railEnd;
	late SwimlaneRect rect;

	SwimlaneMaterializedGeometryTerminalLane(SwimlaneEdge Edge, String NodeId, bool AtStart, bool Vertical, double Coord, double Min, double Max, SwimlanePoint Boundary, SwimlanePoint RailEnd, SwimlaneRect Rect) {
		this.edge = Edge;
		this.nodeId = NodeId;
		this.atStart = AtStart;
		this.vertical = Vertical;
		this.coord = Coord;
		this.min = Min;
		this.max = Max;
		this.boundary = Boundary;
		this.railEnd = RailEnd;
		this.rect = Rect;
	}

	SwimlaneMaterializedGeometryTerminalLane._copy(SwimlaneMaterializedGeometryTerminalLane other) {
		this.edge = other.edge;
		this.nodeId = other.nodeId;
		this.atStart = other.atStart;
		this.vertical = other.vertical;
		this.coord = other.coord;
		this.min = other.min;
		this.max = other.max;
		this.boundary = other.boundary;
		this.railEnd = other.railEnd;
		this.rect = other.rect;
	}

	SwimlaneMaterializedGeometryTerminalLane copy() {
		return SwimlaneMaterializedGeometryTerminalLane._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SwimlaneMaterializedGeometryTerminalLane && this.edge == other.edge && this.nodeId == other.nodeId && this.atStart == other.atStart && this.vertical == other.vertical && (this.coord == other.coord || (this.coord.isNaN && other.coord.isNaN)) && (this.min == other.min || (this.min.isNaN && other.min.isNaN)) && (this.max == other.max || (this.max.isNaN && other.max.isNaN)) && this.boundary == other.boundary && this.railEnd == other.railEnd && this.rect == other.rect;
	}

	@override
	int get hashCode => Object.hash(this.edge, this.nodeId, this.atStart, this.vertical, this.coord, this.min, this.max, this.boundary, this.railEnd, this.rect);
}
