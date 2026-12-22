// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SpanningTree {
	LayoutGraph? _g = null;
	Int32List _byGraph = Int32List.fromList([]);
	int _graphHandles = 0;
	Int32List _values = Int32List.fromList([]);
	int _size = 0;
	Float64List _cutValues = Float64List.fromList([]);
	Int32List _nodes = Int32List.fromList([]);
	int _count = 0;
	late Graph<TreeLabel, TreeLabel> graph;

	int get count {
		return this._count;
	}

	int get open {
		return this._graphHandles * 67108864 + this._graphHandles;
	}

	int get low {
		return this._size * 67108864 + this._size;
	}

	int get lim {
		return (2 * this._size) * 67108864 + this._size;
	}

	int get parent {
		return (3 * this._size) * 67108864 + this._size;
	}

	int get order {
		return (4 * this._size) * 67108864 + this._size;
	}

	int get visited {
		return (5 * this._size) * 67108864 + this._size;
	}

	int get byLim {
		return (6 * this._size) * 67108864 + (this._size + 1);
	}

	int get capacity {
		return (((this.graph.capacity + this._byGraph.length) + this._values.length) + this._cutValues.length) + this._nodes.length;
	}

	void reset(LayoutGraph g, Graph<TreeLabel, TreeLabel> tree) {
		this._g = g;
		this.graph = tree;
		this._count = 0;
		this._graphHandles = g.nodeHandleCount;
		if (this._byGraph.length < (2 * this._graphHandles)) {
			this._byGraph = Int32List(2 * this._graphHandles);
		}
		this._byGraph.fillRange(0, this._graphHandles, -1);
		this._byGraph.fillRange(this._graphHandles, this._graphHandles + this._graphHandles, 0);
		this._size = g.nodeCount;
		if (this._values.length < ((7 * this._size) + 1)) {
			this._values = Int32List((7 * this._size) + 1);
		}
		if (this._cutValues.length < this._size) {
			this._cutValues = Float64List(this._size);
		}
	}

	void release() {
		this._g = null;
	}

	bool contains(int gv) {
		return this._byGraph[gv] >= 0;
	}

	int of(int gv) {
		return this._byGraph[gv];
	}

	int g(int v) {
		return this._values[v];
	}

	void add(int gv) {
		if (this._byGraph[gv] >= 0) {
			throw ArgumentError("ArgumentException");
		}
		int v = this.graph.addNode(this._g!.name(gv), this._g!.arrayIndex(gv), TreeLabel.Instance);
		this._byGraph[gv] = v;
		this._values[v] = gv;
		int t442_p = this.low;
		Int32List t439_a = this._values;
		int t440_o = t442_p ~/ 67108864;
		int t441_n = t442_p % 67108864;
		t439_a[t440_o + v] = 0;
		int t446_p = this.lim;
		Int32List t443_a = this._values;
		int t444_o = t446_p ~/ 67108864;
		int t445_n = t446_p % 67108864;
		t443_a[t444_o + v] = 0;
		int t450_p = this.parent;
		Int32List t447_a = this._values;
		int t448_o = t450_p ~/ 67108864;
		int t449_n = t450_p % 67108864;
		t447_a[t448_o + v] = -1;
		this._count++;
	}

	void addEdge(int v, int w) {
		int e = this.graph.setEdgeIntIntTEdgeString(v, w, TreeLabel.Instance, null);
		if (e >= this._cutValues.length) {
			int t451_b = math.max(e + 1, this._cutValues.length * 2);
			if (t451_b < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (this._cutValues.length != t451_b) {
				Float64List t452_resized = Float64List(t451_b);
				t452_resized.setRange(0, (t451_b < this._cutValues.length) ? t451_b : this._cutValues.length, this._cutValues, 0);
				this._cutValues = t452_resized;
			}
		}
		this._cutValues[e] = double.nan;
	}

	double cutValue(int e) {
		return this._cutValues[e];
	}

	void setCutValue(int e, double value) {
		this._cutValues[e] = value;
	}

	int nodes() {
		if (this._nodes.length < this._count) {
			this._nodes = Int32List(math.max(this._count, this._nodes.length * 2));
		}
		Int32List nodes_a = this._nodes;
		int nodes_o = 0;
		int nodes_n = this.graph.nodeCount;
		this.graph.copyNodesTo(nodes_a, nodes_o, nodes_n);
		return nodes_o * 67108864 + nodes_n;
	}
}
