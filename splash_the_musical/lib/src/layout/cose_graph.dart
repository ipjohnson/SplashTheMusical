// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class CoseGraph {
	static const double DefaultMargin = 15.0;
	late final CoseGraphManager manager;
	CoseNode? parent = null;
	final List<CoseNode> nodes = <CoseNode>[];
	final List<CoseEdge> edges = <CoseEdge>[];
	double left = 0.0;
	double right = 0.0;
	double top = 0.0;
	double bottom = 0.0;
	double estimatedSize = -2147483648.0;
	bool isConnected = false;

	CoseGraph(CoseGraphManager manager, CoseNode? parent) {
		this.manager = manager;
		this.parent = parent;
	}

	CoseNode addCoseNode(CoseNode node) {
		if (this.nodes.contains(node)) {
			throw StateError("The node is already in the graph.");
		}
		node.owner = this;
		this.nodes.add(node);
		return node;
	}

	CoseEdge addCoseEdgeCoseNodeCoseNode(CoseEdge edge, CoseNode source, CoseNode target) {
		if ((source.owner != this) || (target.owner != this)) {
			throw StateError("Both ends must be nodes of the graph.");
		}
		edge.source = source;
		edge.target = target;
		edge.isInterGraph = false;
		this.edges.add(edge);
		source.edges.add(edge);
		if (target != source) {
			target.edges.add(edge);
		}
		return edge;
	}

	void removeCoseNode(CoseNode node) {
		if (node.owner != this) {
			throw StateError("The graph does not own the node.");
		}
		List<CoseEdge?> t22_a = List<CoseEdge?>.of(node.edges, growable: false);
		int t23_o = 0;
		int t24_n = t22_a.length;
		for (int t25_i = 0; t25_i < t24_n; t25_i++) {
			CoseEdge edge = t22_a[t23_o + t25_i]!;
			{
				if (edge.isInterGraph) {
					this.manager.remove(edge);
				} else {
					edge.source.owner!.removeCoseEdge(edge);
				}
			}
		}
		if (!this.nodes.remove(node)) {
			throw StateError("The node is not in its owner's list.");
		}
	}

	void removeCoseEdge(CoseEdge edge) {
		if ((edge.source.owner != this) || (edge.target.owner != this)) {
			throw StateError("The graph does not own both ends of the edge.");
		}
		int sourceIndex = edge.source.edges.indexOf(edge);
		int targetIndex = edge.target.edges.indexOf(edge);
		if ((sourceIndex < 0) || (targetIndex < 0)) {
			throw StateError("An end of the edge does not hold it.");
		}
		edge.source.edges.removeAt(sourceIndex);
		if (edge.target != edge.source) {
			edge.target.edges.removeAt(targetIndex);
		}
		if (!edge.source.owner!.edges.remove(edge)) {
			throw StateError("The edge is not in its owner's list.");
		}
	}

	double margin() {
		return ((this.nodes[0].parent == null) ? null : this.nodes[0].parent!.paddingLeft) ?? 15.0;
	}

	bool updateLeftTop(Float64List left, Float64List top) {
		top[0] = 2147483647.0;
		left[0] = 2147483647.0;
		List<CoseNode> t26_l = this.nodes;
		int t27_n = t26_l.length;
		for (int t28_i = 0; t28_i < t27_n; t28_i++) {
			CoseNode node = t26_l[t28_i];
			{
				if (top[0] > node.Y) {
					top[0] = node.Y;
				}
				if (left[0] > node.X) {
					left[0] = node.X;
				}
			}
		}
		if (top[0] == 2147483647.0) {
			return false;
		}
		double margin = this.margin();
		this.left = left[0] - margin;
		this.top = top[0] - margin;
		left[0] = this.left;
		top[0] = this.top;
		return true;
	}

	void updateBounds(bool recursive) {
		double left = 2147483647.0;
		double right = -2147483647.0;
		double top = 2147483647.0;
		double bottom = -2147483647.0;
		List<CoseNode> t29_l = this.nodes;
		int t30_n = t29_l.length;
		for (int t31_i = 0; t31_i < t30_n; t31_i++) {
			CoseNode node = t29_l[t31_i];
			{
				if (recursive && (node.child != null)) {
					node.updateBounds();
				}
				if (left > node.X) {
					left = node.X;
				}
				if (right < node.right) {
					right = node.right;
				}
				if (top > node.Y) {
					top = node.Y;
				}
				if (bottom < node.bottom) {
					bottom = node.bottom;
				}
			}
		}
		double width = right - left;
		double height = bottom - top;
		double margin = this.margin();
		this.left = left - margin;
		this.right = (left + width) + margin;
		this.top = top - margin;
		this.bottom = (top + height) + margin;
	}

	int inclusionTreeDepth() {
		return (this == this.manager.root) ? 1 : this.parent!.inclusionTreeDepth;
	}

	double calcEstimatedSize() {
		double size = 0.0;
		List<CoseNode> t32_l = this.nodes;
		int t33_n = t32_l.length;
		for (int t34_i = 0; t34_i < t33_n; t34_i++) {
			CoseNode node = t32_l[t34_i];
			{
				size += node.calcEstimatedSize();
			}
		}
		this.estimatedSize = (size == 0.0) ? 40.0 : (size / math.sqrt(this.nodes.length.toDouble()));
		return this.estimatedSize;
	}

	void updateConnected() {
		if (this.nodes.length == 0) {
			this.isConnected = true;
			return;
		}
		List<CoseNode> queue = <CoseNode>[];
		Set<CoseNode> visited = <CoseNode>{};
		this.nodes[0].addWithChildren(queue, visited);
		for (int head = 0; head < queue.length; head++) {
			List<CoseEdge> t35_l = queue[head].edges;
			int t36_n = t35_l.length;
			for (int t37_i = 0; t37_i < t36_n; t37_i++) {
				CoseEdge edge = t35_l[t37_i];
				{
					CoseNode? neighbor = edge.otherEndInGraph(queue[head], this);
					if ((neighbor != null) && (!visited.contains(neighbor!))) {
						neighbor!.addWithChildren(queue, visited);
					}
				}
			}
		}
		this.isConnected = false;
		if (visited.length >= this.nodes.length) {
			int inThisGraph = 0;
			for (final CoseNode node in visited) {
				{
					if (node.owner == this) {
						inThisGraph++;
					}
				}
			}
			this.isConnected = inThisGraph == this.nodes.length;
		}
	}
}
