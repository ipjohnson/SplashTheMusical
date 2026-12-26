// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class PeleLevel {
	int nodeCount = 0;
	int edgeCount = 0;
	late final Float64List nodeWidth;
	late final Float64List nodeHeight;
	late final Int32List nodeKind;
	late final Int32List nodePin;
	late final Float64List nodeHint;
	late final Float64List nodeKey;
	late final Float64List nodeSpan;
	late final Float64List nodeBias;
	late final Float64List nodeX;
	late final Float64List nodeY;
	late final Int32List nodeRank;
	late final Int32List edgeTail;
	late final Int32List edgeHead;
	late final Float64List edgeMinLen;
	late final Float64List edgeLabelWidth;
	late final Float64List edgeLabelHeight;
	late final Float64List edgeTailOffset;
	late final Float64List edgeHeadOffset;
	late final List<bool> edgeTailHeld;
	late final List<bool> edgeHeadHeld;
	late final List<bool> edgeTailShared;
	late final List<bool> edgeHeadShared;
	late final Float64List edgeTailEnd;
	late final Float64List edgeHeadEnd;
	late final Int32List edgeHeads;
	late final List<bool> edgePort;
	late final List<bool> edgeTurned;
	late final Float64List edgeLabelX;
	late final Float64List edgeLabelY;
	late final Int32List edgePointStart;
	Float64List points = Float64List.fromList([]);
	double width = 0.0;
	double height = 0.0;

	PeleLevel(int nodes, int edges) {
		this.nodeCount = nodes;
		this.edgeCount = edges;
		this.nodeWidth = Float64List(nodes);
		this.nodeHeight = Float64List(nodes);
		this.nodeKind = Int32List(nodes);
		this.nodePin = Int32List(nodes);
		this.nodeHint = Float64List(nodes);
		this.nodeKey = Float64List(nodes);
		this.nodeSpan = Float64List(nodes);
		this.nodeBias = Float64List(nodes);
		this.nodeX = Float64List(nodes);
		this.nodeY = Float64List(nodes);
		this.nodeRank = Int32List(nodes);
		for (int i = 0; i < nodes; i++) {
			this.nodeHint[i] = double.nan;
			this.nodeKey[i] = double.nan;
		}
		this.edgeTail = Int32List(edges);
		this.edgeHead = Int32List(edges);
		this.edgeMinLen = Float64List(edges);
		this.edgeLabelWidth = Float64List(edges);
		this.edgeLabelHeight = Float64List(edges);
		this.edgeTailOffset = Float64List(edges);
		this.edgeHeadOffset = Float64List(edges);
		this.edgeTailHeld = List<bool>.filled(edges, false);
		this.edgeHeadHeld = List<bool>.filled(edges, false);
		this.edgeTailShared = List<bool>.filled(edges, false);
		this.edgeHeadShared = List<bool>.filled(edges, false);
		this.edgeTailEnd = Float64List(edges);
		this.edgeHeadEnd = Float64List(edges);
		this.edgeHeads = Int32List(edges);
		this.edgePort = List<bool>.filled(edges, false);
		this.edgeTurned = List<bool>.filled(edges, false);
		this.edgeLabelX = Float64List(edges);
		this.edgeLabelY = Float64List(edges);
		this.edgePointStart = Int32List(edges + 1);
		for (int i = 0; i < edges; i++) {
			this.edgeMinLen[i] = 1.0;
			this.edgeHeads[i] = 1;
		}
	}

	void reset() {
		int n = this.nodeCount;
		int m = this.edgeCount;
		this.nodeWidth.fillRange(0, n, 0.0);
		this.nodeHeight.fillRange(0, n, 0.0);
		this.nodeKind.fillRange(0, n, 0);
		this.nodePin.fillRange(0, n, 0);
		this.nodeSpan.fillRange(0, n, 0.0);
		this.nodeBias.fillRange(0, n, 0.0);
		this.nodeX.fillRange(0, n, 0.0);
		this.nodeY.fillRange(0, n, 0.0);
		this.nodeRank.fillRange(0, n, 0);
		for (int i = 0; i < n; i++) {
			this.nodeHint[i] = double.nan;
			this.nodeKey[i] = double.nan;
		}
		this.edgeTail.fillRange(0, m, 0);
		this.edgeHead.fillRange(0, m, 0);
		this.edgeLabelWidth.fillRange(0, m, 0.0);
		this.edgeLabelHeight.fillRange(0, m, 0.0);
		this.edgeTailOffset.fillRange(0, m, 0.0);
		this.edgeHeadOffset.fillRange(0, m, 0.0);
		this.edgeTailHeld.fillRange(0, m, false);
		this.edgeHeadHeld.fillRange(0, m, false);
		this.edgeTailShared.fillRange(0, m, false);
		this.edgeHeadShared.fillRange(0, m, false);
		this.edgeTailEnd.fillRange(0, m, 0.0);
		this.edgeHeadEnd.fillRange(0, m, 0.0);
		this.edgePort.fillRange(0, m, false);
		this.edgeTurned.fillRange(0, m, false);
		this.edgeLabelX.fillRange(0, m, 0.0);
		this.edgeLabelY.fillRange(0, m, 0.0);
		this.edgePointStart.fillRange(0, m + 1, 0);
		for (int i = 0; i < m; i++) {
			this.edgeMinLen[i] = 1.0;
			this.edgeHeads[i] = 1;
		}
		this.width = 0.0;
		this.height = 0.0;
	}

	int get size {
		return (((11 * (this.nodeCount)) + (19 * (this.edgeCount))) + 1) + (this.points.length);
	}
}
