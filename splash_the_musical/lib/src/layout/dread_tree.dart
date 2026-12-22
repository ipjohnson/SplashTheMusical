// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class DreadTree {
	Float64List _breadth = Float64List.fromList([]);
	Float64List _depth = Float64List.fromList([]);
	Float64List _labelBreadth = Float64List.fromList([]);
	Float64List _labelDepth = Float64List.fromList([]);
	Float64List _nearMarker = Float64List.fromList([]);
	Float64List _farMarker = Float64List.fromList([]);
	Float64List _effective = Float64List.fromList([]);
	Float64List _rel = Float64List.fromList([]);
	Float64List _offset = Float64List.fromList([]);
	Float64List _c = Float64List.fromList([]);
	Float64List _t = Float64List.fromList([]);
	Float64List _port = Float64List.fromList([]);
	Float64List _labelAt = Float64List.fromList([]);
	Float64List _points = Float64List.fromList([]);
	Int32List _pointCount = Int32List.fromList([]);
	List<bool> _labelled = List<bool>.of([], growable: false);
	Int32List _size = Int32List.fromList([]);
	Int32List _level = Int32List.fromList([]);
	Int32List _height = Int32List.fromList([]);
	Int32List _track = Int32List.fromList([]);
	Int32List _kids = Int32List.fromList([]);
	Int32List _key = Int32List.fromList([]);
	Int32List _first = Int32List.fromList([]);
	Int32List _roots = Int32List.fromList([]);
	Int32List _members = Int32List.fromList([]);
	Int32List _stack = Int32List.fromList([]);
	Int32List _next = Int32List.fromList([]);
	Int32List _base = Int32List.fromList([]);
	Int32List _merged = Int32List.fromList([]);
	Int32List _sort = Int32List.fromList([]);
	Float64List _levelDepth = Float64List.fromList([]);
	Int32List _tracks = Int32List.fromList([]);
	Float64List _labelZone = Float64List.fromList([]);
	Float64List _levelStart = Float64List.fromList([]);
	int _top = 0;
	Float64List _contour = Float64List.fromList([]);

	int get size {
		int size = (((this._breadth.length + this._depth.length) + this._labelBreadth.length) + this._labelDepth.length) + this._effective.length;
		size += this._nearMarker.length + this._farMarker.length;
		size += ((((this._rel.length + this._offset.length) + this._c.length) + this._t.length) + this._port.length) + this._labelAt.length;
		size += (((this._points.length + this._pointCount.length) + this._labelled.length) + this._size.length) + this._level.length;
		size += ((((this._height.length + this._track.length) + this._kids.length) + this._key.length) + this._first.length) + this._roots.length;
		size += ((((this._members.length + this._stack.length) + this._next.length) + this._base.length) + this._merged.length) + this._sort.length;
		size += (((this._levelDepth.length + this._tracks.length) + this._labelZone.length) + this._levelStart.length) + this._contour.length;
		return size;
	}

	static DreadResult run(DreadInput input, DreadScratch scratch) {
		input.validate();
		if (scratch.forest.classify(input) != 0) {
			throw ArgumentError("The graph is not a rooted forest, so the tree path does not take it.");
		}
		scratch.begin(null);
		DreadResult result = scratch.start(input);
		scratch.tree.layout(input, scratch.forest, result, scratch.check);
		return result;
	}

	void layout(DreadInput input, DreadForest forest, DreadResult result, DreadCheck check) {
		int n = input.nodeCount;
		this.room(n);
		bool horizontal = (input.direction == 2) || (input.direction == 3);
		bool reversed = (input.direction == 1) || (input.direction == 3);
		double nodeGap = input.nodeGap;
		double rankGap = input.rankGap;
		double pitch = input.pitch;
		for (int i = 0; i < n; i++) {
			check.tick();
			this._breadth[i] = horizontal ? input.nodeHeight[i] : input.nodeWidth[i];
			this._depth[i] = horizontal ? input.nodeWidth[i] : input.nodeHeight[i];
			this._labelBreadth[i] = 0.0;
			this._labelDepth[i] = 0.0;
			this._nearMarker[i] = 0.0;
			this._farMarker[i] = 0.0;
			int parentEdge = forest.parentEdge[i];
			if (parentEdge >= 0) {
				bool inward = input.edgeTarget[parentEdge] != i;
				this._nearMarker[i] = inward ? input.edgeSourceMarker[parentEdge] : input.edgeTargetMarker[parentEdge];
				this._farMarker[i] = inward ? input.edgeTargetMarker[parentEdge] : input.edgeSourceMarker[parentEdge];
			}
			if ((parentEdge >= 0) && input.labelShown[(parentEdge * 3) + 0]) {
				int label = (parentEdge * 3) + 0;
				this._labelBreadth[i] = horizontal ? input.labelHeight[label] : input.labelWidth[label];
				this._labelDepth[i] = horizontal ? input.labelWidth[label] : input.labelHeight[label];
			}
			this._effective[i] = math.max(this._breadth[i], this._labelBreadth[i]);
			this._key[i] = (input.nodeDeclared[i] < 0) ? 2147483647 : input.nodeDeclared[i];
			this._pointCount[i] = 0;
			this._labelled[i] = false;
		}
		int roots = forest.rootCount;
		for (int r = 0; r < roots; r++) {
			check.tick();
			int root = forest.roots[r];
			this._roots[r] = root;
			this._first[root] = this.firstDeclared(forest, root);
		}
		DreadTree.sortByKey(this._roots, 0, roots, this._first, this._sort);
		double offset = 0.0;
		double total = 0.0;
		for (int r = 0; r < roots; r++) {
			check.tick();
			int root = this._roots[r];
			this.measure(forest, root);
			this.place(forest, root, nodeGap);
			int count = this.walk(forest, root);
			int levels = this._height[root];
			double min = double.infinity;
			double max = double.negativeInfinity;
			for (int l = 0; l < levels; l++) {
				min = math.min(min, this._contour[2 * l]);
				max = math.max(max, this._contour[(2 * l) + 1]);
			}
			for (int l = 0; l < levels; l++) {
				this._levelDepth[l] = 0.0;
				this._tracks[l] = 0;
				this._labelZone[l] = 0.0;
				this._levelStart[l] = 0.0;
			}
			for (int i = 0; i < count; i++) {
				check.tick();
				int v = this._members[i];
				this._levelDepth[this._level[v]] = math.max(this._levelDepth[this._level[v]], this._depth[v]);
			}
			for (int i = 0; i < count; i++) {
				check.tick();
				int v = this._members[i];
				int start = forest.childStart[v];
				int m = forest.childStart[v + 1] - start;
				if (m == 0) {
					continue;
				}
				double spread = DreadTree.spread(this._breadth[v], m);
				int left = 0;
				int right = 0;
				for (int j = 0; j < m; j++) {
					this._port[this._kids[start + j]] = this._c[v] + (((j.toDouble()) - (((m - 1).toDouble()) / 2.0)) * spread);
					this._track[this._kids[start + j]] = -1;
				}
				for (int j = 0; j < m; j++) {
					int k = this._kids[start + j];
					if (this._c[k] < (this._port[k] - 0.5)) {
						this._track[k] = left;
						left++;
					}
				}
				for (int j = m - 1; j >= 0; j--) {
					int k = this._kids[start + j];
					if (this._c[k] > (this._port[k] + 0.5)) {
						this._track[k] = right;
						right++;
					}
				}
				int needed = math.max(left, right);
				this._tracks[this._level[v]] = math.max(this._tracks[this._level[v]], needed);
			}
			for (int i = 0; i < count; i++) {
				check.tick();
				int v = this._members[i];
				if (this._labelDepth[v] > 0.0) {
					int l = this._level[v] - 1;
					double gap = rankGap + ((math.max(this._tracks[l] - 1, 0).toDouble()) * pitch);
					double zone = (this._labelDepth[v] + this._nearMarker[v]) + math.max(8.0, (20.0 + this._farMarker[v]) - gap);
					this._labelZone[l] = math.max(this._labelZone[l], zone);
				}
			}
			for (int l = 1; l < levels; l++) {
				this._levelStart[l] = (((this._levelStart[l - 1] + this._levelDepth[l - 1]) + rankGap) + ((math.max(this._tracks[l - 1] - 1, 0).toDouble()) * pitch)) + this._labelZone[l - 1];
			}
			double componentDepth = this._levelStart[levels - 1] + this._levelDepth[levels - 1];
			for (int i = 0; i < count; i++) {
				check.tick();
				int v = this._members[i];
				this._c[v] += offset - min;
				this._t[v] = this._levelStart[this._level[v]] + (this._levelDepth[this._level[v]] / 2.0);
			}
			for (int i = 0; i < count; i++) {
				check.tick();
				int v = this._members[i];
				int p = forest.parent[v];
				if (p < 0) {
					continue;
				}
				this._port[v] += offset - min;
				double from = this._t[p] + (this._depth[p] / 2.0);
				double to = this._t[v] - (this._depth[v] / 2.0);
				if (this._track[v] < 0) {
					this.setPoints(v, 2, this._port[v], from, this._port[v], to, 0.0, 0.0, 0.0, 0.0);
				} else {
					double at = ((this._levelStart[this._level[p]] + this._levelDepth[this._level[p]]) + (rankGap / 2.0)) + ((this._track[v].toDouble()) * pitch);
					this.setPoints(v, 4, this._port[v], from, this._port[v], at, this._c[v], at, this._c[v], to);
				}
				if (this._labelDepth[v] > 0.0) {
					this._labelled[v] = true;
					this._labelAt[v] = ((this._levelStart[this._level[v]] - 10.0) - this._nearMarker[v]) - (this._labelDepth[v] / 2.0);
				}
			}
			if (forest.inward[root]) {
				for (int i = 0; i < count; i++) {
					check.tick();
					this.turnOver(this._members[i], componentDepth);
				}
			}
			offset += (max - min) + (nodeGap * 1.5);
			total = math.max(total, componentDepth);
		}
		double across = math.max(0.0, offset - (nodeGap * 1.5));
		result.width = horizontal ? total : across;
		result.height = horizontal ? across : total;
		for (int v = 0; v < n; v++) {
			check.tick();
			double along = reversed ? (total - this._t[v]) : this._t[v];
			result.nodeX[v] = horizontal ? along : this._c[v];
			result.nodeY[v] = horizontal ? this._c[v] : along;
			result.nodeWidth[v] = input.nodeWidth[v];
			result.nodeHeight[v] = input.nodeHeight[v];
			int edge = forest.parentEdge[v];
			if (this._pointCount[v] > 0) {
				result.routeOwner[edge] = forest.parent[v];
				for (int i = 0; i < this._pointCount[v]; i++) {
					double x = this._points[(8 * v) + (2 * i)];
					double y = reversed ? (total - this._points[((8 * v) + (2 * i)) + 1]) : this._points[((8 * v) + (2 * i)) + 1];
					result.addPoint(edge, horizontal ? y : x, horizontal ? x : y);
				}
			}
			if (this._labelled[v]) {
				int label = (edge * 3) + 0;
				double labelAlong = reversed ? (total - this._labelAt[v]) : this._labelAt[v];
				result.labelPlaced[label] = true;
				result.labelX[label] = horizontal ? labelAlong : this._c[v];
				result.labelY[label] = horizontal ? this._c[v] : labelAlong;
			}
		}
	}

	static double spread(double breadth, int children) {
		return (children == 1) ? 0.0 : math.min(20.0, math.max(0.0, (breadth - 20.0) / ((children - 1).toDouble())));
	}

	static void sortByKey(Int32List items, int start, int count, Int32List key, Int32List buffer) {
		for (int width = 1; width < count; width *= 2) {
			for (int low = 0; low < count; low += 2 * width) {
				int middle = math.min(low + width, count);
				int high = math.min(low + (2 * width), count);
				int i = low;
				int j = middle;
				int k = low;
				while ((i < middle) && (j < high)) {
					int a = items[start + i];
					int b = items[start + j];
					if ((key[b] < key[a]) || ((key[b] == key[a]) && (b < a))) {
						buffer[k] = b;
						j++;
					} else {
						buffer[k] = a;
						i++;
					}
					k++;
				}
				while (i < middle) {
					buffer[k] = items[start + i];
					i++;
					k++;
				}
				while (j < high) {
					buffer[k] = items[start + j];
					j++;
					k++;
				}
			}
			items.setRange(start, start + count, buffer, 0);
		}
	}

	int firstDeclared(DreadForest forest, int root) {
		int best = 2147483647;
		int top = 0;
		this._stack[top] = root;
		top++;
		while (top > 0) {
			top--;
			int v = this._stack[top];
			best = math.min(best, this._key[v]);
			for (int i = forest.childStart[v]; i < forest.childStart[v + 1]; i++) {
				this._stack[top] = forest.children[i];
				top++;
			}
		}
		return best;
	}

	void measure(DreadForest forest, int root) {
		int count = 0;
		this._level[root] = 0;
		this._members[count] = root;
		count++;
		for (int i = 0; i < count; i++) {
			int v = this._members[i];
			for (int j = forest.childStart[v]; j < forest.childStart[v + 1]; j++) {
				int k = forest.children[j];
				this._level[k] = this._level[v] + 1;
				this._members[count] = k;
				count++;
			}
		}
		for (int i = count - 1; i >= 0; i--) {
			int v = this._members[i];
			int start = forest.childStart[v];
			int m = forest.childStart[v + 1] - start;
			this._size[v] = 1;
			this._height[v] = 1;
			for (int j = 0; j < m; j++) {
				int k = forest.children[start + j];
				this._size[v] += this._size[k];
				this._height[v] = math.max(this._height[v], this._height[k] + 1);
				this._kids[start + j] = k;
			}
			this.order(start, m);
		}
	}

	void order(int start, int m) {
		DreadTree.sortByKey(this._kids, start, m, this._key, this._sort);
		int only = -1;
		for (int j = 0; j < m; j++) {
			if (this._size[this._kids[start + j]] > 1) {
				only = (only == (-1)) ? j : (-2);
			}
		}
		if (only < 0) {
			return;
		}
		int child = this._kids[start + only];
		int middle = (m - 1) ~/ 2;
		for (int j = only; j < middle; j++) {
			this._kids[start + j] = this._kids[(start + j) + 1];
		}
		for (int j = only; j > middle; j--) {
			this._kids[start + j] = this._kids[(start + j) - 1];
		}
		this._kids[start + middle] = child;
	}

	void place(DreadForest forest, int root, double nodeGap) {
		this._top = 0;
		this.enter(root, 0);
		while (this._top > 0) {
			int v = this._stack[this._top - 1];
			int start = forest.childStart[v];
			if (this._next[v] < (forest.childStart[v + 1] - start)) {
				int k = this._kids[start + this._next[v]];
				this._next[v]++;
				this.enter(k, this._base[v] + this._merged[v]);
				continue;
			}
			this.finish(forest, v);
			this._top--;
			if (this._top > 0) {
				this.merge(this._stack[this._top - 1], v, nodeGap);
			}
		}
	}

	void enter(int v, int at) {
		this._base[v] = at;
		this._merged[v] = 0;
		this._next[v] = 0;
		int need = 2 * (at + this._height[v]);
		if (this._contour.length < need) {
			Float64List more = Float64List(math.max(need, 2 * this._contour.length));
			more.setRange(0, this._contour.length, this._contour, 0);
			this._contour = more;
		}
		this._stack[this._top] = v;
		this._top++;
	}

	void merge(int parent, int k, double nodeGap) {
		int at = this._base[parent];
		int length = this._merged[parent];
		int from = this._base[k];
		int levels = this._height[k];
		double shift = 0.0;
		if (this._next[parent] > 1) {
			shift = double.negativeInfinity;
			int common = math.min(length, levels);
			for (int l = 0; l < common; l++) {
				shift = math.max(shift, (this._contour[(2 * (at + l)) + 1] - this._contour[2 * (from + l)]) + nodeGap);
			}
		}
		this._offset[k] = shift;
		for (int l = 0; l < levels; l++) {
			double low = this._contour[2 * (from + l)] + shift;
			double high = this._contour[(2 * (from + l)) + 1] + shift;
			if (l < length) {
				this._contour[2 * (at + l)] = math.min(this._contour[2 * (at + l)], low);
				this._contour[(2 * (at + l)) + 1] = math.max(this._contour[(2 * (at + l)) + 1], high);
			} else {
				this._contour[2 * (at + l)] = low;
				this._contour[(2 * (at + l)) + 1] = high;
			}
		}
		this._merged[parent] = math.max(length, levels);
	}

	void finish(DreadForest forest, int v) {
		int at = this._base[v];
		int start = forest.childStart[v];
		int m = forest.childStart[v + 1] - start;
		if (m > 0) {
			int continuing = -1;
			int continuingCount = 0;
			for (int i = 0; i < m; i++) {
				if (this._size[this._kids[start + i]] > 1) {
					continuing = i;
					continuingCount++;
				}
			}
			double centre = (this._offset[this._kids[start]] + this._offset[this._kids[(start + m) - 1]]) / 2.0;
			double p = (continuingCount == 1) ? (this._offset[this._kids[start + continuing]] - (((continuing.toDouble()) - (((m - 1).toDouble()) / 2.0)) * DreadTree.spread(this._breadth[v], m))) : centre;
			for (int i = 0; i < m; i++) {
				int k = this._kids[start + i];
				this._rel[k] = this._offset[k] - p;
			}
			for (int l = this._merged[v] - 1; l >= 0; l--) {
				this._contour[2 * ((at + l) + 1)] = this._contour[2 * (at + l)] - p;
				this._contour[(2 * ((at + l) + 1)) + 1] = this._contour[(2 * (at + l)) + 1] - p;
			}
		}
		this._contour[2 * at] = (-this._effective[v]) / 2.0;
		this._contour[(2 * at) + 1] = this._effective[v] / 2.0;
	}

	int walk(DreadForest forest, int root) {
		int count = 0;
		int top = 0;
		this._c[root] = 0.0;
		this._stack[top] = root;
		top++;
		while (top > 0) {
			top--;
			int v = this._stack[top];
			this._members[count] = v;
			count++;
			int start = forest.childStart[v];
			for (int j = forest.childStart[v + 1] - 1; j >= start; j--) {
				int k = this._kids[j];
				this._c[k] = this._c[v] + this._rel[k];
				this._stack[top] = k;
				top++;
			}
		}
		return count;
	}

	void setPoints(int v, int count, double x0, double y0, double x1, double y1, double x2, double y2, double x3, double y3) {
		int at = 8 * v;
		this._pointCount[v] = count;
		this._points[at] = x0;
		this._points[at + 1] = y0;
		this._points[at + 2] = x1;
		this._points[at + 3] = y1;
		this._points[at + 4] = x2;
		this._points[at + 5] = y2;
		this._points[at + 6] = x3;
		this._points[at + 7] = y3;
	}

	void turnOver(int v, double componentDepth) {
		this._t[v] = componentDepth - this._t[v];
		int at = 8 * v;
		int count = this._pointCount[v];
		for (int i = 0; i < count; i++) {
			this._points[(at + (2 * i)) + 1] = componentDepth - this._points[(at + (2 * i)) + 1];
		}
		for (int i = 0; i < (count ~/ 2); i++) {
			int j = (count - 1) - i;
			double x = this._points[at + (2 * i)];
			double y = this._points[(at + (2 * i)) + 1];
			this._points[at + (2 * i)] = this._points[at + (2 * j)];
			this._points[(at + (2 * i)) + 1] = this._points[(at + (2 * j)) + 1];
			this._points[at + (2 * j)] = x;
			this._points[(at + (2 * j)) + 1] = y;
		}
		if (this._labelled[v]) {
			this._labelAt[v] = componentDepth - this._labelAt[v];
		}
	}

	void room(int nodes) {
		if (this._breadth.length >= nodes) {
			return;
		}
		this._breadth = Float64List(nodes);
		this._depth = Float64List(nodes);
		this._labelBreadth = Float64List(nodes);
		this._labelDepth = Float64List(nodes);
		this._nearMarker = Float64List(nodes);
		this._farMarker = Float64List(nodes);
		this._effective = Float64List(nodes);
		this._rel = Float64List(nodes);
		this._offset = Float64List(nodes);
		this._c = Float64List(nodes);
		this._t = Float64List(nodes);
		this._port = Float64List(nodes);
		this._labelAt = Float64List(nodes);
		this._points = Float64List(8 * nodes);
		this._pointCount = Int32List(nodes);
		this._labelled = List<bool>.filled(nodes, false);
		this._size = Int32List(nodes);
		this._level = Int32List(nodes);
		this._height = Int32List(nodes);
		this._track = Int32List(nodes);
		this._kids = Int32List(nodes);
		this._key = Int32List(nodes);
		this._first = Int32List(nodes);
		this._roots = Int32List(nodes);
		this._members = Int32List(nodes);
		this._stack = Int32List(nodes);
		this._next = Int32List(nodes);
		this._base = Int32List(nodes);
		this._merged = Int32List(nodes);
		this._sort = Int32List(nodes);
		this._levelDepth = Float64List(nodes);
		this._tracks = Int32List(nodes);
		this._labelZone = Float64List(nodes);
		this._levelStart = Float64List(nodes);
	}
}
