// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartElkObstacles {
	late final List<FlowEdge> _edges;
	final List<FlowchartElkBox> _nodeBoxes = <FlowchartElkBox>[];
	final List<FlowchartElkFrameSegment> _frameSegments = <FlowchartElkFrameSegment>[];
	final List<FlowchartElkBox> _centreLabelBoxes = <FlowchartElkBox>[];

	FlowchartElkObstacles(List<FlowEdge> edges, List<FlowNode> nodes) {
		this._edges = edges;
		List<FlowNode> t10140_l = nodes;
		int t10141_n = t10140_l.length;
		for (int t10142_i = 0; t10142_i < t10141_n; t10142_i++) {
			FlowNode node = t10140_l[t10142_i];
			{
				FlowchartElkBox box = FlowchartElk.labelBox(PathPoint.ofDoubleDouble(node.x, node.y), node.width, node.height);
				if (!node.isGroup) {
					this._nodeBoxes.add(box);
					continue;
				}
				PathPoint topLeft = PathPoint.ofDoubleDouble(box.x1, box.y1);
				PathPoint topRight = PathPoint.ofDoubleDouble(box.x2, box.y1);
				PathPoint bottomRight = PathPoint.ofDoubleDouble(box.x2, box.y2);
				PathPoint bottomLeft = PathPoint.ofDoubleDouble(box.x1, box.y2);
				this._frameSegments.add(FlowchartElkFrameSegment.ofPathPointPathPoint(topLeft, topRight));
				this._frameSegments.add(FlowchartElkFrameSegment.ofPathPointPathPoint(topRight, bottomRight));
				this._frameSegments.add(FlowchartElkFrameSegment.ofPathPointPathPoint(bottomRight, bottomLeft));
				this._frameSegments.add(FlowchartElkFrameSegment.ofPathPointPathPoint(bottomLeft, topLeft));
			}
		}
		List<FlowEdge> t10143_l = edges;
		int t10144_n = t10143_l.length;
		for (int t10145_i = 0; t10145_i < t10144_n; t10145_i++) {
			FlowEdge edge = t10143_l[t10145_i];
			{
				if ((((edge.label.length > 0) && FlowchartElk.truthy(edge.width)) && FlowchartElk.truthy(edge.height)) && edge.hasPosition) {
					this._centreLabelBoxes.add(FlowchartElk.labelBox(PathPoint.ofDoubleDouble(edge.x, edge.y), edge.width, edge.height));
				}
			}
		}
	}

	static bool overlap(FlowchartElkBox a, FlowchartElkBox b) {
		return (((a.x1 < b.x2) && (b.x1 < a.x2)) && (a.y1 < b.y2)) && (b.y1 < a.y2);
	}

	bool hitsFrame(FlowchartElkBox box, double clearance) {
		FlowchartElkBox padded = FlowchartElkBox.ofDoubleDoubleDoubleDouble(box.x1 - clearance, box.y1 - clearance, box.x2 + clearance, box.y2 + clearance);
		return this._frameSegments.any((FlowchartElkFrameSegment segment) => FlowchartElk.segmentHitsBox(segment.a, segment.b, padded));
	}

	bool blocked(FlowchartElkBox box, FlowEdge edge, String key, int segment, double clearance) {
		if ((this._nodeBoxes.any((FlowchartElkBox node) => FlowchartElkObstacles.overlap(box, node)) || this._centreLabelBoxes.any((FlowchartElkBox label) => FlowchartElkObstacles.overlap(box, label))) || this.hitsFrame(box, clearance)) {
			return true;
		}
		List<FlowEdge> t10146_l = this._edges;
		int t10147_n = t10146_l.length;
		for (int t10148_i = 0; t10148_i < t10147_n; t10148_i++) {
			FlowEdge other = t10146_l[t10148_i];
			{
				List<PathPoint> points = other.points ?? (<PathPoint>[]);
				for (int i = 0; i < (points.length - 1); i++) {
					if ((!((identical(other, edge)) && (i == segment))) && FlowchartElk.segmentHitsBox(points[i], points[i + 1], box)) {
						return true;
					}
				}
			}
		}
		List<FlowEdge> t10149_l = this._edges;
		int t10150_n = t10149_l.length;
		for (int t10151_i = 0; t10151_i < t10150_n; t10151_i++) {
			FlowEdge other = t10149_l[t10151_i];
			{
				for (final MapEntry(key: otherKey, value: otherCenter) in (other.terminalLabelCenters ?? (<String, PathPoint>{})).entries) {
					{
						(double, double)? t10152_p = null;
						if (((!((identical(other, edge)) && (otherKey == key))) && ((t10152_p = FlowchartElk.terminalSizeFlowEdgeString(other, otherKey)) != null)) && FlowchartElkObstacles.overlap(box, FlowchartElk.labelBox(otherCenter, t10152_p!.$1, t10152_p!.$2))) {
							return true;
						}
					}
				}
			}
		}
		return false;
	}
}
