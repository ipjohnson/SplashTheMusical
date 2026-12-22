// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class DreadForest {
	Int32List _set = Int32List.fromList([]);
	Int32List _indegree = Int32List.fromList([]);
	Int32List _outdegree = Int32List.fromList([]);
	List<bool> _outwardOk = List<bool>.of([], growable: false);
	List<bool> _inwardOk = List<bool>.of([], growable: false);
	Int32List _bucketStart = Int32List.fromList([]);
	Int32List _bucket = Int32List.fromList([]);
	Int32List _seen = Int32List.fromList([]);
	List<bool> _repeats = List<bool>.of([], growable: false);
	int nodeCount = 0;
	Int32List parent = Int32List.fromList([]);
	Int32List parentEdge = Int32List.fromList([]);
	Int32List childStart = Int32List.fromList([]);
	Int32List children = Int32List.fromList([]);
	Int32List roots = Int32List.fromList([]);
	int rootCount = 0;
	List<bool> inward = List<bool>.of([], growable: false);

	int get size {
		return ((((((((((((((this._set.length) + (this._indegree.length)) + (this._outdegree.length)) + (this._outwardOk.length)) + (this._inwardOk.length)) + (this._bucketStart.length)) + (this._bucket.length)) + (this._seen.length)) + (this._repeats.length)) + (this.parent.length)) + (this.parentEdge.length)) + (this.childStart.length)) + (this.children.length)) + (this.roots.length)) + (this.inward.length);
	}

	int classify(DreadInput input) {
		int n = input.nodeCount;
		int m = input.edgeCount;
		this.nodeCount = n;
		this.rootCount = 0;
		if (input.groupCount > 0) {
			return 1;
		}
		if (input.sameRankCount > 0) {
			return 2;
		}
		for (int e = 0; e < m; e++) {
			if (input.edgeMinLength[e] > 1) {
				return 3;
			}
		}
		for (int e = 0; e < m; e++) {
			if (input.labelShown[(e * 3) + 1] || input.labelShown[(e * 3) + 2]) {
				return 4;
			}
		}
		this.room(n, m);
		this.findRepeats(input);
		for (int i = 0; i < n; i++) {
			this._set[i] = i;
			this._indegree[i] = 0;
			this._outdegree[i] = 0;
		}
		bool cycle = false;
		for (int e = 0; e < m; e++) {
			int from = input.edgeSource[e];
			int to = input.edgeTarget[e];
			if (from == to) {
				return 5;
			}
			if (this._repeats[e]) {
				return 6;
			}
			int a = this.find(from);
			int b = this.find(to);
			if (a == b) {
				cycle = true;
			} else {
				this._set[a] = b;
			}
			this._outdegree[from]++;
			this._indegree[to]++;
		}
		if (cycle) {
			return 7;
		}
		for (int i = 0; i < n; i++) {
			this._outwardOk[i] = true;
			this._inwardOk[i] = true;
		}
		for (int i = 0; i < n; i++) {
			int c = this.find(i);
			this._outwardOk[c] = this._outwardOk[c] && (this._indegree[i] <= 1);
			this._inwardOk[c] = this._inwardOk[c] && (this._outdegree[i] <= 1);
		}
		for (int i = 0; i < n; i++) {
			this.parent[i] = -1;
			this.parentEdge[i] = -1;
			this.childStart[i] = 0;
			int c = this.find(i);
			if ((!this._outwardOk[c]) && (!this._inwardOk[c])) {
				return 8;
			}
			this.inward[i] = !this._outwardOk[c];
		}
		this.childStart[n] = 0;
		for (int e = 0; e < m; e++) {
			int from = input.edgeSource[e];
			int to = input.edgeTarget[e];
			int parent = this.inward[from] ? to : from;
			int child = this.inward[from] ? from : to;
			this.parent[child] = parent;
			this.parentEdge[child] = e;
			this.childStart[parent + 1]++;
		}
		for (int i = 0; i < n; i++) {
			this.childStart[i + 1] += this.childStart[i];
		}
		for (int i = 0; i < n; i++) {
			this._seen[i] = this.childStart[i];
		}
		for (int e = 0; e < m; e++) {
			int from = input.edgeSource[e];
			int to = input.edgeTarget[e];
			int parent = this.inward[from] ? to : from;
			int child = this.inward[from] ? from : to;
			this.children[this._seen[parent]] = child;
			this._seen[parent]++;
		}
		for (int i = 0; i < n; i++) {
			if (this.parent[i] < 0) {
				this.roots[this.rootCount] = i;
				this.rootCount++;
			}
		}
		return 0;
	}

	int find(int x) {
		while (this._set[x] != x) {
			this._set[x] = this._set[this._set[x]];
			x = this._set[x];
		}
		return x;
	}

	void findRepeats(DreadInput input) {
		int n = input.nodeCount;
		int m = input.edgeCount;
		for (int i = 0; i <= n; i++) {
			this._bucketStart[i] = 0;
		}
		for (int e = 0; e < m; e++) {
			this._bucketStart[math.min(input.edgeSource[e], input.edgeTarget[e]) + 1]++;
		}
		for (int i = 0; i < n; i++) {
			this._bucketStart[i + 1] += this._bucketStart[i];
			this._seen[i] = this._bucketStart[i];
		}
		for (int e = 0; e < m; e++) {
			int low = math.min(input.edgeSource[e], input.edgeTarget[e]);
			this._bucket[this._seen[low]] = e;
			this._seen[low]++;
		}
		for (int i = 0; i < n; i++) {
			this._seen[i] = -1;
		}
		for (int low = 0; low < n; low++) {
			for (int k = this._bucketStart[low]; k < this._bucketStart[low + 1]; k++) {
				int e = this._bucket[k];
				int high = math.max(input.edgeSource[e], input.edgeTarget[e]);
				this._repeats[e] = this._seen[high] == low;
				this._seen[high] = low;
			}
		}
	}

	void room(int nodes, int edges) {
		if (this._set.length < nodes) {
			this._set = Int32List(nodes);
			this._indegree = Int32List(nodes);
			this._outdegree = Int32List(nodes);
			this._outwardOk = List<bool>.filled(nodes, false);
			this._inwardOk = List<bool>.filled(nodes, false);
			this._seen = Int32List(nodes);
			this.parent = Int32List(nodes);
			this.parentEdge = Int32List(nodes);
			this.roots = Int32List(nodes);
			this.inward = List<bool>.filled(nodes, false);
		}
		if (this._bucketStart.length < (nodes + 1)) {
			this._bucketStart = Int32List(nodes + 1);
			this.childStart = Int32List(nodes + 1);
		}
		if (this._bucket.length < edges) {
			this._bucket = Int32List(edges);
			this._repeats = List<bool>.filled(edges, false);
		}
		if (this.children.length < nodes) {
			this.children = Int32List(nodes);
		}
	}
}
