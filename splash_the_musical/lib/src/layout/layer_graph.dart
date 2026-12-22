// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class LayerGraph extends Graph<LayerNode, LayerEdge> {
	Int32List _sources = Int32List.fromList([]);
	late String rootName;
	int rootNode = -1;
	int sourceHandleCount = 0;

	LayerGraph(String rootName, int capacity) : super(true, false, true, capacity) {
		this.rootName = rootName;
	}

	void resetString(String rootName) {
		this.resetBoolBoolBool(true, false, true);
		this.rootName = rootName;
		this.rootNode = -1;
	}

	int source(int v) {
		return this._sources[v];
	}

	static List<List<int>?> nodesByRank(LayoutGraph g, int maxRank) {
		List<List<int>?> result = List<List<int>?>.filled(maxRank + 1, null);
		for (int r = 0; r <= maxRank; r++) {
			result[r] = <int>[];
		}
		Int32List t542_a = g.nodes();
		int t543_o = 0;
		int t544_n = t542_a.length;
		for (int t545_i = 0; t545_i < t544_n; t545_i++) {
			int v = t542_a[t543_o + t545_i];
			{
				g.check.tick();
				LayoutNode node = g.node(v);
				double low = math.max(0.0, node.minRank.ceilToDouble());
				double high = math.min(maxRank.toDouble(), node.maxRank.floorToDouble());
				for (double r = low; r <= high; r++) {
					result[r.toInt()]!.add(v);
				}
				double rank = node.rank;
				if ((((rank >= 0.0) && (rank <= (maxRank.toDouble()))) && (rank == rank.floorToDouble())) && (!((rank >= low) && (rank <= high)))) {
					result[rank.toInt()]!.add(v);
				}
			}
		}
		return result;
	}

	static LayerGraph build(LayoutGraph g, List<int> nodes, double rank, bool inEdges) {
		String rootName;
		do {
			rootName = g.ids.next("_root");
		} while (g.hasNodeString(rootName));
		LayerGraph result = g.scratch.layerGraph(rootName, (2 * nodes.length) + 1, g.check);
		HandleMap handles = g.scratch.handles(g.nodeHandleCount);
		result.sourceHandleCount = g.nodeHandleCount;
		List<int> t546_l = nodes;
		int t547_n = t546_l.length;
		for (int t548_i = 0; t548_i < t547_n; t548_i++) {
			int v = t546_l[t548_i];
			{
				g.check.tick();
				LayoutNode node = g.node(v);
				int lv = result.ensureLayoutGraphHandleMapInt(g, handles, v);
				int parent = g.parent(v);
				result.setParent(lv, (parent == (-1)) ? result.ensureRoot() : result.ensureLayoutGraphHandleMapInt(g, handles, parent));
				KeyOrderWalker t549_e = (inEdges ? g.walkInEdges(v) : g.walkOutEdges(v)).getEnumerator();
				while (t549_e.moveNext()) {
					int e = t549_e.current;
					{
						g.check.tick();
						int u = (g.edgeV(e) == v) ? g.edgeW(e) : g.edgeV(e);
						int lu = result.ensureLayoutGraphHandleMapInt(g, handles, u);
						int existing = result.findEdge(lu, lv, null);
						double weight = (existing >= 0) ? result.edge(existing).weight : 0.0;
						result.setEdgeIntIntTEdgeString(lu, lv, LayerEdge(g.edge(e).weight + weight), null);
					}
				}
				if (!node.minRank.isNaN) {
					int index = (rank - node.minRank).toInt();
					LayerNode t550_new = LayerNode(null);
					t550_new.hasBorders = true;
					t550_new.borderLeft = node.borderLeft![index];
					t550_new.borderRight = node.borderRight![index];
					result.setLabel(lv, t550_new);
				}
			}
		}
		for (int lv = 0; lv < result.nodeHandleCount; lv++) {
			LayerNode? label = null;
			if (((label = result.nodeOrDefault(lv)) != null) && (label!.hasBorders == true)) {
				label!.borderLeft = handles.getItem(label!.borderLeft);
				label!.borderRight = handles.getItem(label!.borderRight);
			}
		}
		return result;
	}

	int ensureLayoutGraphHandleMapInt(LayoutGraph g, HandleMap handles, int source) {
		int v = handles.getItem(source);
		if (v >= 0) {
			return v;
		}
		v = this.addNode(g.name(source), g.arrayIndex(source), LayerNode(g.node(source)));
		handles.setItem(source, v);
		this.setSource(v, source);
		return v;
	}

	int ensureRoot() {
		if (this.rootNode < 0) {
			this.rootNode = this.addNode(this.rootName, JsKeys.arrayIndex(this.rootName), LayerNode(null));
			this.setSource(this.rootNode, -1);
		}
		return this.rootNode;
	}

	void setSource(int v, int source) {
		if (v >= this._sources.length) {
			int t553_b = math.max(v + 1, this._sources.length * 2);
			if (t553_b < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (this._sources.length != t553_b) {
				Int32List t554_resized = Int32List(t553_b);
				t554_resized.setRange(0, (t553_b < this._sources.length) ? t553_b : this._sources.length, this._sources, 0);
				this._sources = t554_resized;
			}
		}
		this._sources[v] = source;
	}
}
