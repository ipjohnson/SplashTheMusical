// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class DreadInput {
	static const int CentreLabel = 0;
	static const int HeadLabel = 1;
	static const int TailLabel = 2;
	static const int LabelSlots = 3;
	int direction = 0;
	double nodeGap = 40.0;
	double rankGap = 50.0;
	double pitch = 12.0;
	double compaction = 0.0;
	int nodeCount = 0;
	int edgeCount = 0;
	int groupCount = 0;
	int sameRankCount = 0;
	int outlinePointCount = 0;
	late final Float64List nodeWidth;
	late final Float64List nodeHeight;
	late final Int32List nodeGroup;
	late final Int32List nodeDeclared;
	late final Int32List nodeOutline;
	late final Float64List outline;
	late final Int32List edgeSource;
	late final Int32List edgeTarget;
	late final Int32List edgeDeclared;
	late final Int32List edgeSourceGroup;
	late final Int32List edgeTargetGroup;
	late final Int32List edgeLine;
	late final Int32List edgeMinLength;
	late final List<bool> edgeInvisible;
	late final Float64List edgeSourceMarker;
	late final Float64List edgeTargetMarker;
	late final List<bool> labelShown;
	late final Float64List labelWidth;
	late final Float64List labelHeight;
	late final Int32List groupParent;
	late final Float64List groupPadding;
	late final Float64List groupTitleWidth;
	late final Float64List groupTitleHeight;
	late final Int32List groupDirection;
	late final Int32List sameRankFirst;
	late final Int32List sameRankSecond;

	DreadInput(int nodes, int edges, int groups, int sameRank, int outlinePoints) {
		if (((((nodes < 0) || (edges < 0)) || (groups < 0)) || (sameRank < 0)) || (outlinePoints < 0)) {
			throw ArgumentError("A count of a DeathRattleDazzle graph is negative.");
		}
		this.nodeCount = nodes;
		this.edgeCount = edges;
		this.groupCount = groups;
		this.sameRankCount = sameRank;
		this.outlinePointCount = outlinePoints;
		this.nodeWidth = Float64List(nodes);
		this.nodeHeight = Float64List(nodes);
		this.nodeGroup = Int32List(nodes);
		this.nodeDeclared = Int32List(nodes);
		this.nodeOutline = Int32List(nodes + 1);
		this.outline = Float64List(2 * outlinePoints);
		this.nodeGroup.fillRange(0, this.nodeGroup.length, -1);
		for (int v = 0; v < nodes; v++) {
			this.nodeDeclared[v] = v;
		}
		this.edgeSource = Int32List(edges);
		this.edgeTarget = Int32List(edges);
		this.edgeDeclared = Int32List(edges);
		this.edgeSourceGroup = Int32List(edges);
		this.edgeTargetGroup = Int32List(edges);
		this.edgeLine = Int32List(edges);
		this.edgeMinLength = Int32List(edges);
		this.edgeInvisible = List<bool>.filled(edges, false);
		this.edgeSourceMarker = Float64List(edges);
		this.edgeTargetMarker = Float64List(edges);
		this.labelShown = List<bool>.filled(edges * 3, false);
		this.labelWidth = Float64List(edges * 3);
		this.labelHeight = Float64List(edges * 3);
		this.edgeSource.fillRange(0, this.edgeSource.length, -1);
		this.edgeTarget.fillRange(0, this.edgeTarget.length, -1);
		this.edgeSourceGroup.fillRange(0, this.edgeSourceGroup.length, -1);
		this.edgeTargetGroup.fillRange(0, this.edgeTargetGroup.length, -1);
		this.edgeMinLength.fillRange(0, this.edgeMinLength.length, 1);
		for (int e = 0; e < edges; e++) {
			this.edgeDeclared[e] = e;
		}
		this.groupParent = Int32List(groups);
		this.groupPadding = Float64List(groups);
		this.groupTitleWidth = Float64List(groups);
		this.groupTitleHeight = Float64List(groups);
		this.groupDirection = Int32List(groups);
		this.groupParent.fillRange(0, this.groupParent.length, -1);
		this.groupDirection.fillRange(0, this.groupDirection.length, -1);
		this.sameRankFirst = Int32List(sameRank);
		this.sameRankSecond = Int32List(sameRank);
	}

	void validate() {
		if ((this.direction < 0) || (this.direction > 3)) {
			throw ArgumentError("The direction is not a DreadDirection.");
		}
		if (((!DreadInput.isSize(this.nodeGap)) || (!DreadInput.isSize(this.rankGap))) || (!DreadInput.isSize(this.pitch))) {
			throw ArgumentError("A gap or the pitch is negative or not finite.");
		}
		if (!((this.compaction >= 0.0) && (this.compaction <= 1.0))) {
			throw ArgumentError("The compaction is outside 0 to 1.");
		}
		for (int v = 0; v < this.nodeCount; v++) {
			if ((!DreadInput.isSize(this.nodeWidth[v])) || (!DreadInput.isSize(this.nodeHeight[v]))) {
				throw ArgumentError("Node ${v} has a size that is negative or not finite.");
			}
			if ((this.nodeGroup[v] < (-1)) || (this.nodeGroup[v] >= this.groupCount)) {
				throw ArgumentError("Node ${v} is in group ${this.nodeGroup[v]}, which is not a group.");
			}
			int from = this.nodeOutline[v];
			int to = this.nodeOutline[v + 1];
			if (((from < 0) || (to < from)) || (to > this.outlinePointCount)) {
				throw ArgumentError("Node ${v} has an outline outside the outline points.");
			}
			if ((to > from) && ((to - from) < 3)) {
				throw ArgumentError("Node ${v} has an outline of ${to - from} points, which is not a polygon.");
			}
		}
		if ((this.nodeOutline[0] != 0) || (this.nodeOutline[this.nodeCount] != this.outlinePointCount)) {
			throw ArgumentError("The node outlines do not cover the outline points from the first to the last.");
		}
		for (int i = 0; i < this.outline.length; i++) {
			if (!this.outline[i].isFinite) {
				throw ArgumentError("Outline point ${i ~/ 2} is not finite.");
			}
		}
		for (int e = 0; e < this.edgeCount; e++) {
			if (!this.isEnd(this.edgeSource[e], this.edgeSourceGroup[e])) {
				throw ArgumentError("Edge ${e} does not leave exactly one node or one group.");
			}
			if (!this.isEnd(this.edgeTarget[e], this.edgeTargetGroup[e])) {
				throw ArgumentError("Edge ${e} does not enter exactly one node or one group.");
			}
			if (this.edgeMinLength[e] < 0) {
				throw ArgumentError("Edge ${e} has a negative least length.");
			}
			if ((!DreadInput.isSize(this.edgeSourceMarker[e])) || (!DreadInput.isSize(this.edgeTargetMarker[e]))) {
				throw ArgumentError("Edge ${e} has a marker length that is negative or not finite.");
			}
			for (int slot = 0; slot < 3; slot++) {
				int label = (e * 3) + slot;
				if ((!DreadInput.isSize(this.labelWidth[label])) || (!DreadInput.isSize(this.labelHeight[label]))) {
					throw ArgumentError("Edge ${e} has a label of slot ${slot} with a size that is negative or not finite.");
				}
			}
		}
		for (int g = 0; g < this.groupCount; g++) {
			if ((this.groupParent[g] < (-1)) || (this.groupParent[g] >= g)) {
				throw ArgumentError("Group ${g} is held by group ${this.groupParent[g]}, which is not a group before it.");
			}
			if (((!DreadInput.isSize(this.groupPadding[g])) || (!DreadInput.isSize(this.groupTitleWidth[g]))) || (!DreadInput.isSize(this.groupTitleHeight[g]))) {
				throw ArgumentError("Group ${g} has a padding or a title size that is negative or not finite.");
			}
			if ((this.groupDirection[g] < (-1)) || (this.groupDirection[g] > 3)) {
				throw ArgumentError("Group ${g} has a direction that is not a DreadDirection.");
			}
		}
		for (int p = 0; p < this.sameRankCount; p++) {
			if ((!this.isNode(this.sameRankFirst[p])) || (!this.isNode(this.sameRankSecond[p]))) {
				throw ArgumentError("Same-rank pair ${p} names a node that is not a node.");
			}
		}
	}

	static bool isSize(double value) {
		return (value >= 0.0) && value.isFinite;
	}

	bool isNode(int v) {
		return (v >= 0) && (v < this.nodeCount);
	}

	bool isEnd(int node, int group) {
		return (node >= 0) ? ((group == (-1)) && (node < this.nodeCount)) : (((node == (-1)) && (group >= 0)) && (group < this.groupCount));
	}
}
