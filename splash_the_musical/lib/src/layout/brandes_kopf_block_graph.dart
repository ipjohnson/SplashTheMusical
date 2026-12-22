// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class BrandesKopfBlockGraph {
	final List<int> _nodes = <int>[];
	final Map<(int, int), int> _edgeIndex = <(int, int), int>{};
	final List<(int, int, double)> _edges = <(int, int, double)>[];
	final List<int> _stack = <int>[];
	List<bool> _present = List<bool>.of([], growable: false);
	List<bool> _visited = List<bool>.of([], growable: false);
	List<List<int>?> _in = <List<int>?>[];
	List<List<int>?> _out = <List<int>?>[];
	int _size = 0;
	int _mostEdges = 0;

	int get size {
		return (((this._present.length + this._visited.length) + this._in.length) + this._out.length) + this._mostEdges;
	}

	void start(int size) {
		List<int> t268_l = this._nodes;
		int t269_n = t268_l.length;
		for (int t270_i = 0; t270_i < t269_n; t270_i++) {
			int v = t268_l[t270_i];
			{
				this._present[v] = false;
				if (this._in[v] != null) {
					this._in[v]!.clear();
				}
				if (this._out[v] != null) {
					this._out[v]!.clear();
				}
			}
		}
		this._nodes.clear();
		this._edgeIndex.clear();
		this._edges.clear();
		if (this._present.length < size) {
			int length = math.max(size, this._present.length * 2);
			this._present = List<bool>.filled(length, false);
			this._visited = List<bool>.filled(length, false);
			if (length < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (this._in.length != length) {
				List<List<int>?> t271_resized = List<List<int>?>.filled(length, null);
				t271_resized.setRange(0, (length < this._in.length) ? length : this._in.length, this._in, 0);
				this._in = t271_resized;
			}
			if (length < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (this._out.length != length) {
				List<List<int>?> t272_resized = List<List<int>?>.filled(length, null);
				t272_resized.setRange(0, (length < this._out.length) ? length : this._out.length, this._out, 0);
				this._out = t272_resized;
			}
		}
		this._size = size;
	}

	void setNode(int v) {
		if (!this._present[v]) {
			this._present[v] = true;
			this._nodes.add(v);
		}
	}

	void setEdgeMax(int from, int to, double separation) {
		this.setNode(from);
		this.setNode(to);
		Int32List e = Int32List(1);
		if (dictionaryTryGetValue<(int, int), int>(this._edgeIndex, (from, to), e, 0)) {
			this._edges[e[0]] = (from, to, math.max(separation, this._edges[e[0]].$3));
			return;
		}
		dictionaryAdd(this._edgeIndex, (from, to), this._edges.length);
		(this._in[to] = this._in[to] ?? (<int>[])).add(this._edges.length);
		(this._out[from] = this._out[from] ?? (<int>[])).add(this._edges.length);
		this._edges.add((from, to, math.max(separation, 0.0)));
		this._mostEdges = math.max(this._mostEdges, this._edges.length);
	}

	void iterate(bool forward, Float64List xs, LayoutGraph g, String? borderType) {
		this._stack.clear();
		listAddRange(this._stack, this._nodes);
		this._visited.fillRange(0, this._size, false);
		while (this._stack.length > 0) {
			int elem = this._stack[this._stack.length - 1];
			this._stack.removeAt(this._stack.length - 1);
			if (this._visited[elem]) {
				if (forward) {
					this.push(elem, xs, g, borderType);
				} else {
					this.pull(elem, xs, g);
				}
				continue;
			}
			this._visited[elem] = true;
			this._stack.add(elem);
			List<int>? edges = null;
			if ((edges = forward ? this._out[elem] : this._in[elem]) != null) {
				List<int> t274_l = edges!;
				int t275_n = t274_l.length;
				for (int t276_i = 0; t276_i < t275_n; t276_i++) {
					int e = t274_l[t276_i];
					{
						this._stack.add(forward ? this._edges[e].$2 : this._edges[e].$1);
					}
				}
			}
		}
	}

	void pull(int elem, Float64List xs, LayoutGraph g) {
		g.check.tick();
		double acc = 0.0;
		List<int>? edges = null;
		if ((edges = this._in[elem]) != null) {
			List<int> t278_l = edges!;
			int t279_n = t278_l.length;
			for (int t280_i = 0; t280_i < t279_n; t280_i++) {
				int e = t278_l[t280_i];
				{
					(int, int, double) t281_t = this._edges[e];
					int from = t281_t.$1;
					double weight = t281_t.$3;
					acc = math.max(acc, xs[from] + weight);
				}
			}
		}
		xs[elem] = acc;
	}

	void push(int elem, Float64List xs, LayoutGraph g, String? borderType) {
		g.check.tick();
		double min = double.infinity;
		List<int>? edges = null;
		if ((edges = this._out[elem]) != null) {
			List<int> t283_l = edges!;
			int t284_n = t283_l.length;
			for (int t285_i = 0; t285_i < t284_n; t285_i++) {
				int e = t283_l[t285_i];
				{
					(int, int, double) t286_t = this._edges[e];
					int to = t286_t.$2;
					double weight = t286_t.$3;
					min = math.min(min, xs[to] - weight);
				}
			}
		}
		if ((min != double.infinity) && (g.node(elem).borderType != borderType)) {
			xs[elem] = math.max(xs[elem], min);
		}
	}
}
