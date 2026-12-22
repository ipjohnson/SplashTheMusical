// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class CoseEdge {
	late CoseNode source;
	late CoseNode target;
	bool isInterGraph = false;
	double idealLength = 0.0;
	double edgeElasticity = 0.45;
	double length = 0.0;
	double lengthX = 0.0;
	double lengthY = 0.0;
	bool isOverlappingSourceAndTarget = false;
	CoseGraph? lca = null;
	CoseNode? sourceInLca = null;
	CoseNode? targetInLca = null;

	CoseEdge(CoseNode source, CoseNode target) {
		this.source = source;
		this.target = target;
	}

	CoseNode otherEnd(CoseNode node) {
		return (this.source == node) ? this.target : ((this.target == node) ? this.source : (throw StateError("The node is not an end of the edge.")));
	}

	CoseNode? otherEndInGraph(CoseNode node, CoseGraph graph) {
		CoseNode otherEnd = this.otherEnd(node);
		CoseGraph root = graph.manager.root;
		while (true) {
			if (otherEnd.owner == graph) {
				return otherEnd;
			}
			if (otherEnd.owner == root) {
				return null;
			}
			otherEnd = otherEnd.owner!.parent!;
		}
	}

	void updateLength(Float64List clip_a, int clip_o, int clip_n) {
		this.isOverlappingSourceAndTarget = CoseGeometry.intersectionCoseNodeCoseNodeDoubleSpan(this.target, this.source, clip_a, clip_o, clip_n);
		if (this.isOverlappingSourceAndTarget) {
			return;
		}
		this.lengthX = clip_a[clip_o] - clip_a[clip_o + 2];
		this.lengthY = clip_a[clip_o + 1] - clip_a[clip_o + 3];
		if (this.lengthX.abs() < 1.0) {
			this.lengthX = CoseGeometry.sign(this.lengthX);
		}
		if (this.lengthY.abs() < 1.0) {
			this.lengthY = CoseGeometry.sign(this.lengthY);
		}
		this.length = math.sqrt((this.lengthX * this.lengthX) + (this.lengthY * this.lengthY));
	}
}
