// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

base class Graph<TNode, TEdge> {
	static const int Root = -1;
	late final Map<String, int> _nodeHandles;
	late final Map<(int, int, String?), int> _edgeHandles;
	final KeyOrder _nodes = KeyOrder();
	final KeyOrder _edges = KeyOrder();
	KeyOrder? _rootChildren = null;
	late List<String?> _names;
	late List<int> _arrayIndexes;
	late List<bool> _present;
	late List<TNode?> _nodeLabels;
	late Int32List _parents;
	late List<KeyOrder?> _children;
	late List<KeyOrder?> _in;
	late List<KeyOrder?> _out;
	late List<KeyOrder?> _preds;
	late List<KeyOrder?> _sucs;
	int _nodeHandleCount = 0;
	int _namedThrough = 0;
	late Int32List _edgeV;
	late Int32List _edgeW;
	late List<String?> _edgeNames;
	late List<TEdge?> _edgeLabels;
	int _edgeHandleCount = 0;
	LayoutCheck check = LayoutCheck.none;
	bool isDirected = false;
	bool isMultigraph = false;
	bool isCompound = false;

	Graph(bool directed, bool multigraph, bool compound, int capacity) {
		capacity = math.max(1, capacity);
		this._nodeHandles = <String, int>{};
		this._edgeHandles = <(int, int, String?), int>{};
		this._names = List<String?>.filled(capacity, null);
		this._arrayIndexes = List<int>.filled(capacity, 0);
		this._present = List<bool>.filled(capacity, false);
		this._nodeLabels = List<TNode?>.filled(capacity, null);
		this._parents = Int32List(capacity);
		this._children = List<KeyOrder?>.filled(capacity, null);
		this._in = List<KeyOrder?>.filled(capacity, null);
		this._out = List<KeyOrder?>.filled(capacity, null);
		this._preds = List<KeyOrder?>.filled(capacity, null);
		this._sucs = List<KeyOrder?>.filled(capacity, null);
		this._edgeV = Int32List(capacity);
		this._edgeW = Int32List(capacity);
		this._edgeNames = List<String?>.filled(capacity, null);
		this._edgeLabels = List<TEdge?>.filled(capacity, null);
		this.isDirected = directed;
		this.isMultigraph = multigraph;
		this.isCompound = compound;
		if (compound) {
			this._rootChildren = KeyOrder();
		}
	}

	int get capacity {
		return this._names.length + this._edgeV.length;
	}

	void resetBoolBoolBool(bool directed, bool multigraph, bool compound) {
		this._nodeHandles.clear();
		this._edgeHandles.clear();
		this._nodes.clear();
		this._edges.clear();
		this._names.fillRange(0, this._nodeHandleCount, null);
		this._nodeLabels.fillRange(0, this._nodeHandleCount, null);
		this._edgeNames.fillRange(0, this._edgeHandleCount, null);
		this._edgeLabels.fillRange(0, this._edgeHandleCount, null);
		for (int v = 0; v < this._nodeHandleCount; v++) {
			this._present[v] = false;
			this._in[v]!.clear();
			this._out[v]!.clear();
			this._preds[v]!.clear();
			this._sucs[v]!.clear();
			if (this._children[v] != null) {
				this._children[v]!.clear();
			}
		}
		this._nodeHandleCount = 0;
		this._namedThrough = 0;
		this._edgeHandleCount = 0;
		this.isDirected = directed;
		this.isMultigraph = multigraph;
		this.isCompound = compound;
		if (compound) {
			this._rootChildren = this._rootChildren ?? (KeyOrder());
			this._rootChildren!.clear();
		}
		this.check = LayoutCheck.none;
	}

	int get nodeCount {
		return this._nodes.count;
	}

	int get edgeCount {
		return this._edges.count;
	}

	int get nodeHandleCount {
		return this._nodeHandleCount;
	}

	Int32List nodes() {
		return this._nodes.toArray();
	}

	void copyNodesTo(Int32List destination_a, int destination_o, int destination_n) {
		this._nodes.copyTo(destination_a, destination_o, destination_n);
	}

	int firstNode() {
		return this._nodes.first();
	}

	Int32List sources() {
		Int32List nodes = this.nodes();
		int count = 0;
		Int32List t453_a = nodes;
		int t454_o = 0;
		int t455_n = nodes.length;
		for (int t456_i = 0; t456_i < t455_n; t456_i++) {
			int v = t453_a[t454_o + t456_i];
			{
				if (this._in[v]!.count == 0) {
					count++;
				}
			}
		}
		Int32List result = Int32List(count);
		count = 0;
		Int32List t457_a = nodes;
		int t458_o = 0;
		int t459_n = nodes.length;
		for (int t460_i = 0; t460_i < t459_n; t460_i++) {
			int v = t457_a[t458_o + t460_i];
			{
				if (this._in[v]!.count == 0) {
					result[count++] = v;
				}
			}
		}
		return result;
	}

	int setNode(String name, TNode label) {
		int v = this.ensureNode(name);
		this._nodeLabels[v] = label;
		return v;
	}

	int ensureNode(String name) {
		this.indexNames();
		Int32List existing = Int32List(1);
		if (dictionaryTryGetValue<String, int>(this._nodeHandles, name, existing, 0)) {
			return existing[0];
		}
		int v = this.append(name, JsKeys.arrayIndex(name));
		dictionaryAdd(this._nodeHandles, name, v);
		this._namedThrough = this._nodeHandleCount;
		return v;
	}

	int addNode(String name, int arrayIndex, TNode label) {
		int v = this.append(name, arrayIndex);
		this._nodeLabels[v] = label;
		return v;
	}

	int arrayIndex(int v) {
		return this._arrayIndexes[v];
	}

	void setLabel(int v, TNode label) {
		this._nodeLabels[v] = label;
	}

	void indexNames() {
		for (int v = this._namedThrough; v < this._nodeHandleCount; v++) {
			if (this._present[v]) {
				dictionaryAdd(this._nodeHandles, this._names[v]!, v);
			}
		}
		this._namedThrough = this._nodeHandleCount;
	}

	int append(String name, int arrayIndex) {
		int v = this._nodeHandleCount++;
		if (v == this._names.length) {
			int size = v * 2;
			if (size < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (this._names.length != size) {
				List<String?> t461_resized = List<String?>.filled(size, null);
				t461_resized.setRange(0, (size < this._names.length) ? size : this._names.length, this._names, 0);
				this._names = t461_resized;
			}
			if (size < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (this._arrayIndexes.length != size) {
				List<int> t462_resized = List<int>.filled(size, 0);
				t462_resized.setRange(0, (size < this._arrayIndexes.length) ? size : this._arrayIndexes.length, this._arrayIndexes, 0);
				this._arrayIndexes = t462_resized;
			}
			if (size < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (this._present.length != size) {
				List<bool> t463_resized = List<bool>.filled(size, false);
				t463_resized.setRange(0, (size < this._present.length) ? size : this._present.length, this._present, 0);
				this._present = t463_resized;
			}
			if (size < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (this._nodeLabels.length != size) {
				List<TNode?> t464_resized = List<TNode?>.filled(size, null);
				t464_resized.setRange(0, (size < this._nodeLabels.length) ? size : this._nodeLabels.length, this._nodeLabels, 0);
				this._nodeLabels = t464_resized;
			}
			if (size < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (this._parents.length != size) {
				Int32List t465_resized = Int32List(size);
				t465_resized.setRange(0, (size < this._parents.length) ? size : this._parents.length, this._parents, 0);
				this._parents = t465_resized;
			}
			if (size < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (this._children.length != size) {
				List<KeyOrder?> t466_resized = List<KeyOrder?>.filled(size, null);
				t466_resized.setRange(0, (size < this._children.length) ? size : this._children.length, this._children, 0);
				this._children = t466_resized;
			}
			if (size < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (this._in.length != size) {
				List<KeyOrder?> t467_resized = List<KeyOrder?>.filled(size, null);
				t467_resized.setRange(0, (size < this._in.length) ? size : this._in.length, this._in, 0);
				this._in = t467_resized;
			}
			if (size < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (this._out.length != size) {
				List<KeyOrder?> t468_resized = List<KeyOrder?>.filled(size, null);
				t468_resized.setRange(0, (size < this._out.length) ? size : this._out.length, this._out, 0);
				this._out = t468_resized;
			}
			if (size < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (this._preds.length != size) {
				List<KeyOrder?> t469_resized = List<KeyOrder?>.filled(size, null);
				t469_resized.setRange(0, (size < this._preds.length) ? size : this._preds.length, this._preds, 0);
				this._preds = t469_resized;
			}
			if (size < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (this._sucs.length != size) {
				List<KeyOrder?> t470_resized = List<KeyOrder?>.filled(size, null);
				t470_resized.setRange(0, (size < this._sucs.length) ? size : this._sucs.length, this._sucs, 0);
				this._sucs = t470_resized;
			}
		}
		this._names[v] = name;
		this._arrayIndexes[v] = arrayIndex;
		this._nodeLabels[v] = null;
		this._parents[v] = -1;
		this._present[v] = true;
		this._in[v] = this._in[v] ?? (KeyOrder());
		this._out[v] = this._out[v] ?? (KeyOrder());
		this._preds[v] = this._preds[v] ?? (KeyOrder());
		this._sucs[v] = this._sucs[v] ?? (KeyOrder());
		if (this.isCompound) {
			this._children[v] = this._children[v] ?? (KeyOrder());
			this._rootChildren!.add(v, arrayIndex);
		}
		this._nodes.add(v, arrayIndex);
		return v;
	}

	bool hasNodeString(String name) {
		return this.nodeHandle(name) >= 0;
	}

	bool hasNodeInt(int v) {
		return ((v >= 0) && (v < this._nodeHandleCount)) && this._present[v];
	}

	int nodeHandle(String name) {
		this.indexNames();
		Int32List v = Int32List(1);
		return (dictionaryTryGetValue<String, int>(this._nodeHandles, name, v, 0)) ? v[0] : (-1);
	}

	String name(int v) {
		return this._names[v]!;
	}

	TNode node(int v) {
		return this._nodeLabels[v] ?? (throw StateError("Node '${this._names[v]!}' has no label."));
	}

	TNode? nodeOrDefault(int v) {
		return this.hasNodeInt(v) ? this._nodeLabels[v] : null;
	}

	void removeNode(int v) {
		if (!this.hasNodeInt(v)) {
			return;
		}
		dictionaryRemove(this._nodeHandles, this._names[v]!);
		this._nodes.remove(v);
		if (this.isCompound) {
			this.childrenOf(this._parents[v]).remove(v);
			this._parents[v] = -1;
			Int32List t471_a = this._children[v]!.toArray();
			int t472_o = 0;
			int t473_n = t471_a.length;
			for (int t474_i = 0; t474_i < t473_n; t474_i++) {
				int child = t471_a[t472_o + t474_i];
				{
					this.setParent(child, -1);
				}
			}
			this._children[v]!.clear();
		}
		Int32List t475_a = this._in[v]!.toArray();
		int t476_o = 0;
		int t477_n = t475_a.length;
		for (int t478_i = 0; t478_i < t477_n; t478_i++) {
			int e = t475_a[t476_o + t478_i];
			{
				this.removeEdge(e);
			}
		}
		Int32List t479_a = this._out[v]!.toArray();
		int t480_o = 0;
		int t481_n = t479_a.length;
		for (int t482_i = 0; t482_i < t481_n; t482_i++) {
			int e = t479_a[t480_o + t482_i];
			{
				this.removeEdge(e);
			}
		}
		this._present[v] = false;
		this._in[v]!.clear();
		this._out[v]!.clear();
		this._preds[v]!.clear();
		this._sucs[v]!.clear();
		this._nodeLabels[v] = null;
	}

	void setParent(int v, int parent) {
		if (!this.isCompound) {
			throw StateError("Cannot set parent in a non-compound graph");
		}
		for (int ancestor = parent; ancestor != (-1); ancestor = this._parents[ancestor]) {
			if (ancestor == v) {
				throw DagreException("Setting ${this._names[parent]!} as parent of ${this._names[v]!} would create a cycle");
			}
		}
		this.childrenOf(this._parents[v]).remove(v);
		this._parents[v] = parent;
		this.childrenOf(parent).add(v, this._arrayIndexes[v]);
	}

	int parent(int v) {
		return this.isCompound ? this._parents[v] : (-1);
	}

	Int32List children(int v) {
		if (this.isCompound) {
			return this.childrenOf(v).toArray();
		}
		return (v == (-1)) ? this.nodes() : (Int32List.fromList([]));
	}

	bool hasChildren(int v) {
		return this.isCompound && (this._children[v]!.count > 0);
	}

	Int32List predecessors(int v) {
		return this._preds[v]!.toArray();
	}

	Int32List successors(int v) {
		return this._sucs[v]!.toArray();
	}

	KeyOrderPairWalker neighbors(int v) {
		KeyOrder preds = this._preds[v]!;
		return KeyOrderPairWalker.ofKeyOrderWalkerKeyOrderWalkerKeyOrder(preds.walk(), this._sucs[v]!.walk(), preds);
	}

	Int32List edges() {
		return this._edges.toArray();
	}

	KeyOrderWalker walkEdges() {
		return this._edges.walk();
	}

	int setEdgeIntIntTEdgeString(int v, int w, TEdge label, String? name) {
		if ((name != null) && (!this.isMultigraph)) {
			throw StateError("Cannot set a named edge when isMultigraph = false");
		}
		if ((!this.isDirected) && (StringCompareOrdinal.compareOrdinalStringString(this._names[v]!, this._names[w]!) > 0)) {
			int t483_d = w;
			int t484_d = v;
			v = t483_d;
			w = t484_d;
		}
		Int32List existing = Int32List(1);
		if (dictionaryTryGetValue<(int, int, String?), int>(this._edgeHandles, (v, w, name), existing, 0)) {
			this._edgeLabels[existing[0]] = label;
			return existing[0];
		}
		int e = this._edgeHandleCount++;
		if (e == this._edgeV.length) {
			int size = e * 2;
			if (size < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (this._edgeV.length != size) {
				Int32List t485_resized = Int32List(size);
				t485_resized.setRange(0, (size < this._edgeV.length) ? size : this._edgeV.length, this._edgeV, 0);
				this._edgeV = t485_resized;
			}
			if (size < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (this._edgeW.length != size) {
				Int32List t486_resized = Int32List(size);
				t486_resized.setRange(0, (size < this._edgeW.length) ? size : this._edgeW.length, this._edgeW, 0);
				this._edgeW = t486_resized;
			}
			if (size < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (this._edgeNames.length != size) {
				List<String?> t487_resized = List<String?>.filled(size, null);
				t487_resized.setRange(0, (size < this._edgeNames.length) ? size : this._edgeNames.length, this._edgeNames, 0);
				this._edgeNames = t487_resized;
			}
			if (size < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (this._edgeLabels.length != size) {
				List<TEdge?> t488_resized = List<TEdge?>.filled(size, null);
				t488_resized.setRange(0, (size < this._edgeLabels.length) ? size : this._edgeLabels.length, this._edgeLabels, 0);
				this._edgeLabels = t488_resized;
			}
		}
		this._edgeV[e] = v;
		this._edgeW[e] = w;
		this._edgeNames[e] = name;
		this._edgeLabels[e] = label;
		dictionaryAdd(this._edgeHandles, (v, w, name), e);
		this._edges.add(e, -1);
		this._preds[w]!.increment(v, this._arrayIndexes[v]);
		this._sucs[v]!.increment(w, this._arrayIndexes[w]);
		this._in[w]!.add(e, -1);
		this._out[v]!.add(e, -1);
		return e;
	}

	int findEdge(int v, int w, String? name) {
		if ((!this.isDirected) && (StringCompareOrdinal.compareOrdinalStringString(this._names[v]!, this._names[w]!) > 0)) {
			int t489_d = w;
			int t490_d = v;
			v = t489_d;
			w = t490_d;
		}
		Int32List e = Int32List(1);
		return (dictionaryTryGetValue<(int, int, String?), int>(this._edgeHandles, (v, w, name), e, 0)) ? e[0] : (-1);
	}

	bool hasEdge(int v, int w, String? name) {
		return this.findEdge(v, w, name) >= 0;
	}

	int edgeV(int e) {
		return this._edgeV[e];
	}

	int edgeW(int e) {
		return this._edgeW[e];
	}

	String? edgeName(int e) {
		return this._edgeNames[e];
	}

	TEdge edge(int e) {
		return (this._edgeLabels[e] as TEdge);
	}

	void removeEdge(int e) {
		int v = this._edgeV[e];
		int w = this._edgeW[e];
		if (!this._edges.remove(e)) {
			return;
		}
		dictionaryRemove(this._edgeHandles, (v, w, this._edgeNames[e]));
		this._preds[w]!.decrement(v);
		this._sucs[v]!.decrement(w);
		this._in[w]!.remove(e);
		this._out[v]!.remove(e);
	}

	Int32List inEdgesInt(int v) {
		return this._in[v]!.toArray();
	}

	Int32List outEdgesInt(int v) {
		return this._out[v]!.toArray();
	}

	Int32List inEdgesIntInt(int v, int u) {
		return this.filter(this.inEdgesInt(v), this._edgeV, u);
	}

	Int32List outEdgesIntInt(int v, int w) {
		return this.filter(this.outEdgesInt(v), this._edgeW, w);
	}

	KeyOrderPairWalker nodeEdges(int v) {
		return KeyOrderPairWalker.ofKeyOrderWalkerKeyOrderWalkerKeyOrder(this._in[v]!.walk(), this._out[v]!.walk(), null);
	}

	KeyOrderWalker walkInEdges(int v) {
		return this._in[v]!.walk();
	}

	KeyOrderWalker walkOutEdges(int v) {
		return this._out[v]!.walk();
	}

	KeyOrderWalker walkNodes() {
		return this._nodes.walk();
	}

	bool hasInEdges(int v) {
		return this._in[v]!.count > 0;
	}

	KeyOrder childrenOf(int v) {
		return (v == (-1)) ? this._rootChildren! : this._children[v]!;
	}

	Int32List filter(Int32List edges, Int32List ends, int end) {
		int count = 0;
		Int32List t491_a = edges;
		int t492_o = 0;
		int t493_n = edges.length;
		for (int t494_i = 0; t494_i < t493_n; t494_i++) {
			int e = t491_a[t492_o + t494_i];
			{
				if (ends[e] == end) {
					count++;
				}
			}
		}
		Int32List result = Int32List(count);
		count = 0;
		Int32List t495_a = edges;
		int t496_o = 0;
		int t497_n = edges.length;
		for (int t498_i = 0; t498_i < t497_n; t498_i++) {
			int e = t495_a[t496_o + t498_i];
			{
				if (ends[e] == end) {
					result[count++] = e;
				}
			}
		}
		return result;
	}
}
