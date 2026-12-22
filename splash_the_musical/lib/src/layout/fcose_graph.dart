// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class FcoseGraph {
	late final List<Int32List?> _children;
	late final List<Int32List?> _edges;
	late final List<Int32List?> _neighbors;
	late final List<FcoseNode> nodes;
	late final List<FcoseEdge> edges;
	late final Int32List parents;
	late final Int32List sources;
	late final Int32List targets;
	late final Map<String, int> indexOf;

	FcoseGraph(List<FcoseNode> nodes, List<FcoseEdge> edges) {
		this.nodes = nodes;
		this.edges = edges;
		Map<String, int> byId = <String, int>{};
		for (int i = 0; i < nodes.length; i++) {
			if (!dictionaryTryAdd(byId, nodes[i].id, i)) {
				throw ArgumentError("ArgumentException");
			}
		}
		this.parents = Int32List(nodes.length);
		List<List<int>?> children = List<List<int>?>.filled(nodes.length, null);
		List<List<int>?> nodeEdges = List<List<int>?>.filled(nodes.length, null);
		for (int i = 0; i < nodes.length; i++) {
			children[i] = <int>[];
			nodeEdges[i] = <int>[];
			this.parents[i] = -1;
			String? parent = null;
			if ((parent = nodes[i].parent) != null) {
				Int32List p = Int32List(1);
				if ((!(dictionaryTryGetValue<String, int>(byId, parent!, p, 0))) || (p[0] >= i)) {
					throw ArgumentError("ArgumentException");
				}
				this.parents[i] = p[0];
				children[p[0]]!.add(i);
			}
		}
		this.sources = Int32List(edges.length);
		this.targets = Int32List(edges.length);
		for (int e = 0; e < edges.length; e++) {
			Int32List s = Int32List(1);
			Int32List t = Int32List(1);
			if ((!(dictionaryTryGetValue<String, int>(byId, edges[e].source, s, 0))) || (!(dictionaryTryGetValue<String, int>(byId, edges[e].target, t, 0)))) {
				throw ArgumentError("ArgumentException");
			}
			this.sources[e] = s[0];
			this.targets[e] = t[0];
			nodeEdges[s[0]]!.add(e);
			if (t[0] != s[0]) {
				nodeEdges[t[0]]!.add(e);
			}
		}
		this._children = List<Int32List?>.filled(children.length, null);
		for (int i = 0; i < children.length; i++) {
			this._children[i] = Int32List.fromList(children[i]!);
		}
		this._edges = List<Int32List?>.filled(nodeEdges.length, null);
		for (int i = 0; i < nodeEdges.length; i++) {
			this._edges[i] = Int32List.fromList(nodeEdges[i]!);
		}
		this._neighbors = List<Int32List?>.filled(nodes.length, null);
		for (int i = 0; i < nodes.length; i++) {
			List<int> seen = <int>[];
			Int32List t1102_a = this._edges[i]!;
			int t1103_o = 0;
			int t1104_n = this._edges[i]!.length;
			for (int t1105_i = 0; t1105_i < t1104_n; t1105_i++) {
				int e = t1102_a[t1103_o + t1105_i];
				{
					int other = (this.sources[e] == i) ? this.targets[e] : this.sources[e];
					if (!seen.contains(other)) {
						seen.add(other);
					}
				}
			}
			this._neighbors[i] = Int32List.fromList(<int>[...seen]);
		}
		this.indexOf = byId;
	}

	int get count {
		return this.nodes.length;
	}

	Int32List children(int node) {
		return this._children[node]!;
	}

	bool isParent(int node) {
		return this._children[node]!.length > 0;
	}

	int degree(int node) {
		return this._edges[node]!.length;
	}

	Int32List neighbors(int node) {
		return this._neighbors[node]!;
	}

	List<int> descendants(int node) {
		List<int> list = <int>[];
		void add(int parent) {
			Int32List t1106_a = this._children[parent]!;
			int t1107_o = 0;
			int t1108_n = this._children[parent]!.length;
			for (int t1109_i = 0; t1109_i < t1108_n; t1109_i++) {
				int child = t1106_a[t1107_o + t1109_i];
				{
					list.add(child);
					add(child);
				}
			}
		}
		add(node);
		return list;
	}
}
