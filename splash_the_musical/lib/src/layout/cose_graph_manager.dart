// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class CoseGraphManager {
	List<CoseNode>? _allNodes = null;
	List<CoseEdge>? _allEdges = null;
	late final CoseGraph root;
	final List<CoseGraph> graphs = <CoseGraph>[];
	final List<CoseEdge> interGraphEdges = <CoseEdge>[];
	List<CoseNode>? allNodesToApplyGravitation = null;

	CoseGraphManager() {
		CoseNode rootNode = CoseNode(-1, null);
		this.root = CoseGraph(this, rootNode);
		rootNode.child = this.root;
		this.graphs.add(this.root);
	}

	List<CoseNode> allNodes() {
		if (this._allNodes == null) {
			this._allNodes = <CoseNode>[];
			List<CoseGraph> t38_l = this.graphs;
			int t39_n = t38_l.length;
			for (int t40_i = 0; t40_i < t39_n; t40_i++) {
				CoseGraph graph = t38_l[t40_i];
				{
					listAddRange(this._allNodes!, graph.nodes);
				}
			}
		}
		return this._allNodes!;
	}

	List<CoseEdge> allEdges() {
		if (this._allEdges == null) {
			this._allEdges = <CoseEdge>[];
			List<CoseGraph> t41_l = this.graphs;
			int t42_n = t41_l.length;
			for (int t43_i = 0; t43_i < t42_n; t43_i++) {
				CoseGraph graph = t41_l[t43_i];
				{
					listAddRange(this._allEdges!, graph.edges);
				}
			}
			listAddRange(this._allEdges!, this.interGraphEdges);
		}
		return this._allEdges!;
	}

	void resetAllNodes() {
		this._allNodes = null;
	}

	void resetAllEdges() {
		this._allEdges = null;
	}

	void resetAllNodesToApplyGravitation() {
		this.allNodesToApplyGravitation = null;
	}

	void setAllNodesToApplyGravitation(List<CoseNode> nodes) {
		if (this.allNodesToApplyGravitation != null) {
			throw StateError("The nodes to apply gravitation to are already set.");
		}
		this.allNodesToApplyGravitation = nodes;
	}

	CoseGraph addGraph(CoseNode parent) {
		if (parent.child != null) {
			throw StateError("The node already has a child graph.");
		}
		CoseGraph graph = CoseGraph(this, parent);
		this.graphs.add(graph);
		parent.child = graph;
		return graph;
	}

	void removeGraph(CoseGraph graph) {
		List<CoseEdge?> t44_a = List<CoseEdge?>.of(graph.edges, growable: false);
		int t45_o = 0;
		int t46_n = t44_a.length;
		for (int t47_i = 0; t47_i < t46_n; t47_i++) {
			CoseEdge edge = t44_a[t45_o + t47_i]!;
			{
				graph.removeCoseEdge(edge);
			}
		}
		List<CoseNode?> t48_a = List<CoseNode?>.of(graph.nodes, growable: false);
		int t49_o = 0;
		int t50_n = t48_a.length;
		for (int t51_i = 0; t51_i < t50_n; t51_i++) {
			CoseNode node = t48_a[t49_o + t51_i]!;
			{
				graph.removeCoseNode(node);
			}
		}
		this.graphs.remove(graph);
		graph.parent = null;
	}

	CoseEdge add(CoseEdge edge, CoseNode source, CoseNode target) {
		CoseGraph sourceGraph = source.owner ?? (throw StateError("The source is in no graph."));
		CoseGraph targetGraph = target.owner ?? (throw StateError("The target is in no graph."));
		if (sourceGraph == targetGraph) {
			edge.isInterGraph = false;
			return sourceGraph.addCoseEdgeCoseNodeCoseNode(edge, source, target);
		}
		edge.isInterGraph = true;
		edge.source = source;
		edge.target = target;
		this.interGraphEdges.add(edge);
		source.edges.add(edge);
		target.edges.add(edge);
		return edge;
	}

	void remove(CoseEdge edge) {
		if (!edge.isInterGraph) {
			throw StateError("The edge is not an inter-graph edge.");
		}
		edge.source.edges.remove(edge);
		edge.target.edges.remove(edge);
		this.interGraphEdges.remove(edge);
	}

	void updateBounds() {
		this.root.updateBounds(true);
	}

	void calcLowestCommonAncestors() {
		List<CoseEdge> t52_l = this.allEdges();
		int t53_n = t52_l.length;
		for (int t54_i = 0; t54_i < t53_n; t54_i++) {
			CoseEdge edge = t52_l[t54_i];
			{
				CoseNode sourceNode = edge.source;
				CoseNode targetNode = edge.target;
				edge.lca = null;
				edge.sourceInLca = sourceNode;
				edge.targetInLca = targetNode;
				if (sourceNode == targetNode) {
					edge.lca = sourceNode.owner;
					continue;
				}
				CoseGraph sourceAncestorGraph = sourceNode.owner!;
				while (edge.lca == null) {
					edge.targetInLca = targetNode;
					CoseGraph targetAncestorGraph = targetNode.owner!;
					while (edge.lca == null) {
						if (targetAncestorGraph == sourceAncestorGraph) {
							edge.lca = targetAncestorGraph;
							break;
						}
						if (targetAncestorGraph == this.root) {
							break;
						}
						edge.targetInLca = targetAncestorGraph.parent!;
						targetAncestorGraph = edge.targetInLca!.owner!;
					}
					if (sourceAncestorGraph == this.root) {
						break;
					}
					if (edge.lca == null) {
						edge.sourceInLca = sourceAncestorGraph.parent!;
						sourceAncestorGraph = edge.sourceInLca!.owner!;
					}
				}
				if (edge.lca == null) {
					throw StateError("An edge has no common ancestor graph.");
				}
			}
		}
	}

	void calcInclusionTreeDepths(CoseGraph graph, int depth) {
		List<CoseNode> t55_l = graph.nodes;
		int t56_n = t55_l.length;
		for (int t57_i = 0; t57_i < t56_n; t57_i++) {
			CoseNode node = t55_l[t57_i];
			{
				node.inclusionTreeDepth = depth;
				if (node.child != null) {
					this.calcInclusionTreeDepths(node.child!, depth + 1);
				}
			}
		}
	}

	bool includesInvalidEdge() {
		List<CoseEdge> t58_l = this.interGraphEdges;
		int t59_n = t58_l.length;
		for (int t60_i = 0; t60_i < t59_n; t60_i++) {
			CoseEdge edge = t58_l[t60_i];
			{
				if (CoseGraphManager.isOneAncestorOfOther(edge.source, edge.target)) {
					return true;
				}
			}
		}
		return false;
	}

	void removeInvalidEdges() {
		List<CoseEdge?> t61_a = List<CoseEdge?>.of(this.interGraphEdges, growable: false);
		int t62_o = 0;
		int t63_n = t61_a.length;
		for (int t64_i = 0; t64_i < t63_n; t64_i++) {
			CoseEdge edge = t61_a[t62_o + t64_i]!;
			{
				if (CoseGraphManager.isOneAncestorOfOther(edge.source, edge.target)) {
					this.remove(edge);
				}
			}
		}
		this.resetAllEdges();
	}

	static bool isOneAncestorOfOther(CoseNode first, CoseNode second) {
		if (first == second) {
			return true;
		}
		return CoseGraphManager.isAncestor(second, first) || CoseGraphManager.isAncestor(first, second);
	}

	static bool isAncestor(CoseNode ancestor, CoseNode node) {
		CoseNode? parent = null;
		for (CoseGraph? graph = node.owner; (parent = (graph == null) ? null : graph!.parent) != null; graph = parent!.owner) {
			if (parent! == ancestor) {
				return true;
			}
		}
		return false;
	}
}
