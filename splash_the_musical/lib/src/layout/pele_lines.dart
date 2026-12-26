// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class PeleLines {
	static const double InLine = 0.5;
	Int32List _empty = Int32List.fromList([]);
	Int32List _pulled = Int32List.fromList([]);
	Float64List _lo = Float64List.fromList([]);
	Float64List _hi = Float64List.fromList([]);
	Float64List _ends = Float64List.fromList([]);
	Int32List _done = Int32List.fromList([]);
	Int32List _chain = Int32List.fromList([]);
	int _chainCount = 0;
	Int32List _a = Int32List.fromList([]);
	Int32List _b = Int32List.fromList([]);
	Float64List _da = Float64List.fromList([]);
	Float64List _db = Float64List.fromList([]);
	int _edgeCount = 0;
	Int32List _block = Int32List.fromList([]);
	Int32List _blockHead = Int32List.fromList([]);
	Int32List _blockTail = Int32List.fromList([]);
	Int32List _blockSize = Int32List.fromList([]);
	Int32List _next = Int32List.fromList([]);
	Int32List _near = Int32List.fromList([]);
	Int32List _spare = Int32List.fromList([]);
	Float64List _off = Float64List.fromList([]);
	Float64List _to = Float64List.fromList([]);
	double _chainLo = 0.0;
	double _chainHi = 0.0;
	int _chainBottom = 0;
	bool hasEmpty = false;
	bool pulls = false;

	Int32List get empty {
		return this._empty;
	}

	void emptyRanks(PeleGraph g) {
		this._empty = PeleScratch.bytes(this._empty, g.maxRank + 1);
		this._empty.fillRange(0, g.maxRank + 1, 0);
		this.hasEmpty = false;
		for (int r = 1; r < g.maxRank; r++) {
			bool only = g.layerStart[r + 1] > g.layerStart[r];
			for (int i = g.layerStart[r]; only && (i < g.layerStart[r + 1]); i++) {
				if (g.kind[g.order[i]] != 1) {
					only = false;
				}
			}
			if (only) {
				this._empty[r] = 1;
				this.hasEmpty = true;
			}
		}
	}

	int follow(PeleGraph g, int e, int side) {
		if (!this.hasEmpty) {
			return e;
		}
		for (int hops = 0; hops < 100000; hops++) {
			int u = (side == 0) ? g.from[e] : g.to[e];
			if ((g.kind[u] != 1) || (this._empty[g.rank[u]] == 0)) {
				break;
			}
			e = (side == 0) ? g.predEdges[g.predStart[u]] : g.succEdges[g.succStart[u]];
		}
		return e;
	}

	void pullToHeld(PeleGraph g, PeleOptions options, Float64List xs) {
		bool any = false;
		for (int e = 0; (e < g.segments) && (!any); e++) {
			any = (g.fromHeld[e] == 1) || (g.toHeld[e] == 1);
		}
		this.pulls = any;
		if (!any) {
			return;
		}
		int widest = 0;
		int most = 0;
		for (int r = 0; r <= g.maxRank; r++) {
			widest = math.max(widest, g.layerStart[r + 1] - g.layerStart[r]);
		}
		for (int v = 0; v < g.n; v++) {
			most = math.max(most, math.max(g.succStart[v + 1] - g.succStart[v], g.predStart[v + 1] - g.predStart[v]));
		}
		this._pulled = PeleScratch.bytes(this._pulled, g.n);
		this._lo = PeleScratch.doubles(this._lo, widest);
		this._hi = PeleScratch.doubles(this._hi, widest);
		this._ends = PeleScratch.doubles(this._ends, most);
		this._pulled.fillRange(0, g.n, 0);
		this.pullSweep(g, options, xs, 1);
		this.pullSweep(g, options, xs, 2);
	}

	void alignLabels(PeleLevel level, PeleGraph g, PeleEnds ends, PeleOptions options, Float64List xs) {
		this._done = PeleScratch.bytes(this._done, g.n);
		this._chain = PeleScratch.ints(this._chain, g.maxRank + 1);
		this._done.fillRange(0, g.n, 0);
		for (int r = 1; r < g.maxRank; r++) {
			for (int i = g.layerStart[r]; i < g.layerStart[r + 1]; i++) {
				int v = g.order[i];
				if ((!this.inPlace(g, v)) || (this._done[v] == 1)) {
					continue;
				}
				this.alignEdge(level, g, ends, options, xs, v);
			}
		}
	}

	void snap(PeleGraph g, PeleOptions options, Float64List xs) {
		int n = g.n;
		PeleMetrics metrics = options.metrics;
		this._a = PeleScratch.ints(this._a, g.segments);
		this._b = PeleScratch.ints(this._b, g.segments);
		this._da = PeleScratch.doubles(this._da, g.segments);
		this._db = PeleScratch.doubles(this._db, g.segments);
		this._near = PeleScratch.ints(this._near, g.segments);
		this._spare = PeleScratch.ints(this._spare, g.segments);
		this._off = PeleScratch.doubles(this._off, g.segments);
		this._block = PeleScratch.ints(this._block, n);
		this._blockHead = PeleScratch.ints(this._blockHead, n);
		this._blockTail = PeleScratch.ints(this._blockTail, n);
		this._blockSize = PeleScratch.ints(this._blockSize, n);
		this._next = PeleScratch.ints(this._next, n);
		this._edgeCount = 0;
		for (int e = 0; e < g.segments; e++) {
			int from = g.from[e];
			if ((this.hasEmpty && (g.kind[from] == 1)) && (this._empty[g.rank[from]] == 1)) {
				continue;
			}
			int f = this.follow(g, e, 1);
			this._a[this._edgeCount] = from;
			this._b[this._edgeCount] = g.to[f];
			this._da[this._edgeCount] = g.fromOffset[e];
			this._db[this._edgeCount] = g.toOffset[f];
			this._edgeCount++;
		}
		for (int i = 0; i < n; i++) {
			this._block[i] = i;
			this._blockHead[i] = i;
			this._blockTail[i] = i;
			this._blockSize[i] = 1;
			this._next[i] = -1;
		}
		int nearCount = 0;
		for (int k = 0; k < this._edgeCount; k++) {
			double d = this.off(xs, k).abs();
			this._off[k] = d;
			if (d < 0.01) {
				this.join(this._a[k], this._b[k]);
			} else if (d <= metrics.bendSnap) {
				this._near[nearCount++] = k;
			}
		}
		PeleSort.stableByKey(this._near, 0, nearCount, this._off, this._spare);
		for (int i = 0; i < nearCount; i++) {
			this.snapOne(g, options, xs, this._near[i]);
		}
	}

	void alignPorts(PeleGraph g, Float64List xs) {
		this.alignPortRank(g, xs, 0, 3);
		this.alignPortRank(g, xs, g.maxRank, 4);
	}

	void alignPortRank(PeleGraph g, Float64List xs, int r, int kind) {
		int s = g.layerStart[r];
		int end = g.layerStart[r + 1];
		this._to = PeleScratch.doubles(this._to, end - s);
		int count = 0;
		bool start = kind == 3;
		for (int i = s; i < end; i++) {
			int v = g.order[i];
			if ((g.kind[v] != kind) || ((start ? (g.succStart[v + 1] - g.succStart[v]) : (g.predStart[v + 1] - g.predStart[v])) != 1)) {
				break;
			}
			int e = this.follow(g, start ? g.succEdges[g.succStart[v]] : g.predEdges[g.predStart[v]], start ? 1 : 0);
			double at = start ? (xs[g.to[e]] + g.toOffset[e]) : (xs[g.from[e]] + g.fromOffset[e]);
			if ((count > 0) && (at < (this._to[count - 1] + 1.0))) {
				break;
			}
			this._to[count++] = at;
		}
		if ((count == 0) || (count != (end - s))) {
			return;
		}
		for (int i = s; i < end; i++) {
			xs[g.order[i]] = this._to[i - s];
		}
	}

	void pullSweep(PeleGraph g, PeleOptions options, Float64List xs, int bit) {
		bool down = bit > 1;
		Int32List from = down ? g.predStart : g.succStart;
		Int32List list = down ? g.predEdges : g.succEdges;
		Int32List other = down ? g.from : g.to;
		Int32List held = down ? g.fromHeld : g.toHeld;
		Int32List away = down ? g.succStart : g.predStart;
		Int32List order = g.order;
		for (int step = 1; step <= g.maxRank; step++) {
			int s = g.layerStart[down ? step : (g.maxRank - step)];
			int end = g.layerStart[(down ? step : (g.maxRank - step)) + 1];
			bool any = false;
			for (int i = s; i < end; i++) {
				int v = order[i];
				this._lo[i - s] = xs[v];
				if (((this._pulled[v] != 0) || (g.kind[v] > 2)) || ((g.kind[v] == 0) && (away[v + 1] > away[v]))) {
					continue;
				}
				int count = 0;
				bool pull = false;
				for (int k = from[v]; k < from[v + 1]; k++) {
					int e = list[k];
					int w = other[e];
					if ((held[e] == 1) || (this._pulled[w] == bit)) {
						pull = true;
					}
					this._ends[count++] = xs[w] + (down ? (g.fromOffset[e] - g.toOffset[e]) : (g.toOffset[e] - g.fromOffset[e]));
				}
				if (!pull) {
					continue;
				}
				PeleLines.sortDoubles(this._ends, count);
				this._lo[i - s] = (this._ends[(count - 1) >> 1] + this._ends[count >> 1]) / 2.0;
				this._pulled[v] = bit;
				if ((this._lo[i - s] - xs[v]).abs() > 0.5) {
					any = true;
				}
			}
			if (!any) {
				continue;
			}
			this._hi.setRange(0, end - s, this._lo, 0);
			for (int i = s + 1; i < end; i++) {
				this._lo[i - s] = math.max(this._lo[i - s], this._lo[(i - s) - 1] + PeleLines.gap(g, options, i));
			}
			for (int i = end - 1; i > s; i--) {
				this._hi[(i - s) - 1] = math.min(this._hi[(i - s) - 1], this._hi[i - s] - PeleLines.gap(g, options, i));
			}
			for (int i = s; i < end; i++) {
				xs[order[i]] = (this._lo[i - s] + this._hi[i - s]) / 2.0;
			}
		}
	}

	static double gap(PeleGraph g, PeleOptions options, int i) {
		return PelePlaces.halfRoom(g, options, g.order[i - 1], 1) + PelePlaces.halfRoom(g, options, g.order[i], -1);
	}

	static void sortDoubles(Float64List values, int count) {
		for (int i = 1; i < count; i++) {
			double value = values[i];
			int j = i - 1;
			while ((j >= 0) && (values[j] > value)) {
				values[j + 1] = values[j];
				j--;
			}
			values[j + 1] = value;
		}
	}

	bool inPlace(PeleGraph g, int v) {
		return (g.kind[v] == 2) || ((g.kind[v] == 1) && (!(this.hasEmpty && (this._empty[g.rank[v]] == 1))));
	}

	static bool passing(int kind) {
		return (kind == 1) || (kind == 2);
	}

	static double endAt(PeleGraph g, Float64List xs, int e, int side) {
		int u = (side == 0) ? g.from[e] : g.to[e];
		return (side == 0) ? (xs[u] + g.fromOffset[e]) : (xs[u] + g.toOffset[e]);
	}

	static int endShare(PeleLevel level, PeleGraph g, PeleEnds ends, int e, int side) {
		int u = (side == 0) ? g.from[e] : g.to[e];
		return ((u < g.real) && (level.nodeKind[u] == 0)) ? ((side == 0) ? ends.freeLeaving[u] : ends.freeArriving[u]) : 0;
	}

	static double gapBetween(int other, int self, double nodeSep, double sep) {
		if (other == 0) {
			return (nodeSep / 2.0) + (sep / 2.0);
		}
		return (other == self) ? sep : (sep / 2.0);
	}

	static double least(PeleGraph g, PeleOptions options, Float64List xs, int v) {
		int s = g.layerStart[g.rank[v]];
		int i = s + g.pos[v];
		if (i <= s) {
			return double.negativeInfinity;
		}
		int left = g.order[i - 1];
		return xs[left] + ((g.right[left] + (g.w[v] / 2.0)) + PeleLines.gapBetween(g.kind[left], g.kind[v], options.nodeSep, options.edgeSep));
	}

	static double most(PeleGraph g, PeleOptions options, Float64List xs, int v) {
		int s = g.layerStart[g.rank[v]];
		int i = s + g.pos[v];
		if ((i + 1) >= g.layerStart[g.rank[v] + 1]) {
			return double.infinity;
		}
		int right = g.order[i + 1];
		return xs[right] - ((g.left[right] + (g.w[v] / 2.0)) + PeleLines.gapBetween(g.kind[right], g.kind[v], options.nodeSep, options.edgeSep));
	}

	static double choose(double x, double upAt, int upShare, double downAt, int downShare, double lo, double hi) {
		bool upFirst = (upShare != downShare) ? (upShare < downShare) : ((upAt - x).abs() <= (downAt - x).abs());
		double first = upFirst ? upAt : downAt;
		double second = upFirst ? downAt : upAt;
		if ((first >= lo) && (first <= hi)) {
			return first;
		}
		if ((second >= lo) && (second <= hi)) {
			return second;
		}
		return math.max(lo, math.min(hi, first));
	}

	void alignEdge(PeleLevel level, PeleGraph g, PeleEnds ends, PeleOptions options, Float64List xs, int v) {
		int top = v;
		while (PeleLines.passing(g.kind[g.from[g.predEdges[g.predStart[top]]]])) {
			top = g.from[g.predEdges[g.predStart[top]]];
		}
		this.chainFrom(g, options, xs, top);
		if (!(this._chainLo <= this._chainHi)) {
			this.alignEach(level, g, ends, options, xs);
			return;
		}
		int up = g.predEdges[g.predStart[top]];
		int down = g.succEdges[g.succStart[this._chainBottom]];
		double x = PeleLines.choose(xs[this._chain[0]], PeleLines.endAt(g, xs, up, 0), PeleLines.endShare(level, g, ends, up, 0), PeleLines.endAt(g, xs, down, 1), PeleLines.endShare(level, g, ends, down, 1), this._chainLo, this._chainHi);
		for (int i = 0; i < this._chainCount; i++) {
			xs[this._chain[i]] = x;
		}
	}

	void chainFrom(PeleGraph g, PeleOptions options, Float64List xs, int top) {
		this._chainBottom = top;
		this._chainLo = double.negativeInfinity;
		this._chainHi = double.infinity;
		this._chainCount = 0;
		for (int d = top; PeleLines.passing(g.kind[d]); d = g.to[g.succEdges[g.succStart[d]]]) {
			this._chainBottom = d;
			if (!this.inPlace(g, d)) {
				continue;
			}
			this._done[d] = 1;
			this._chain[this._chainCount++] = d;
			double least = PeleLines.least(g, options, xs, d);
			double most = PeleLines.most(g, options, xs, d);
			if (least > this._chainLo) {
				this._chainLo = least;
			}
			if (most < this._chainHi) {
				this._chainHi = most;
			}
		}
	}

	void alignEach(PeleLevel level, PeleGraph g, PeleEnds ends, PeleOptions options, Float64List xs) {
		for (int i = 0; i < this._chainCount; i++) {
			int d = this._chain[i];
			double least = PeleLines.least(g, options, xs, d);
			double most = PeleLines.most(g, options, xs, d);
			if (least > most) {
				continue;
			}
			int up = this.follow(g, g.predEdges[g.predStart[d]], 0);
			int down = this.follow(g, g.succEdges[g.succStart[d]], 1);
			xs[d] = PeleLines.choose(xs[d], PeleLines.endAt(g, xs, up, 0), PeleLines.endShare(level, g, ends, up, 0), PeleLines.endAt(g, xs, down, 1), PeleLines.endShare(level, g, ends, down, 1), least, most);
		}
	}

	double off(Float64List xs, int k) {
		return ((xs[this._b[k]] + this._db[k]) - xs[this._a[k]]) - this._da[k];
	}

	void join(int x, int y) {
		int keep = this._block[x];
		int drop = this._block[y];
		if (keep == drop) {
			return;
		}
		if (this._blockSize[keep] < this._blockSize[drop]) {
			int t = keep;
			keep = drop;
			drop = t;
		}
		for (int v = this._blockHead[drop]; v >= 0; v = this._next[v]) {
			this._block[v] = keep;
		}
		this._next[this._blockTail[keep]] = this._blockHead[drop];
		this._blockTail[keep] = this._blockTail[drop];
		this._blockSize[keep] += this._blockSize[drop];
		this._blockSize[drop] = 0;
		this._blockHead[drop] = -1;
	}

	void snapOne(PeleGraph g, PeleOptions options, Float64List xs, int k) {
		double d = this.off(xs, k);
		if (d.abs() < 0.01) {
			this.join(this._a[k], this._b[k]);
			return;
		}
		if ((d.abs() > options.metrics.bendSnap) || (this._block[this._a[k]] == this._block[this._b[k]])) {
			return;
		}
		int upper = this._block[this._a[k]];
		int lower = this._block[this._b[k]];
		int first = (this._blockSize[upper] <= this._blockSize[lower]) ? upper : lower;
		int second = (first == upper) ? lower : upper;
		if (this.shiftBlock(g, options, xs, first, (first == upper) ? d : (-d), d) || this.shiftBlock(g, options, xs, second, (second == upper) ? d : (-d), d)) {
			this.join(this._a[k], this._b[k]);
		}
	}

	bool shiftBlock(PeleGraph g, PeleOptions options, Float64List xs, int id, double shift, double d) {
		if (d.abs() > options.metrics.snap) {
			for (int v = this._blockHead[id]; v >= 0; v = this._next[v]) {
				if (g.kind[v] != 1) {
					return false;
				}
			}
		}
		for (int v = this._blockHead[id]; v >= 0; v = this._next[v]) {
			int start = g.layerStart[g.rank[v]];
			int end = g.layerStart[g.rank[v] + 1];
			int i = start + g.pos[v];
			if (!(((i == start) || this.roomTo(g, options, xs, id, v, g.order[i - 1], -1, shift)) && (((i + 1) == end) || this.roomTo(g, options, xs, id, v, g.order[i + 1], 1, shift)))) {
				return false;
			}
		}
		for (int v = this._blockHead[id]; v >= 0; v = this._next[v]) {
			xs[v] += shift;
		}
		return true;
	}

	bool roomTo(PeleGraph g, PeleOptions options, Float64List xs, int id, int v, int w, int side, double shift) {
		if (this._block[w] == id) {
			return true;
		}
		double gap = PelePlaces.halfRoom(g, options, v, side) + PelePlaces.halfRoom(g, options, w, -side);
		return !(((side.toDouble()) * ((xs[w] - xs[v]) - shift)) < (gap - 0.01));
	}

	int get size {
		return (((((((((((((((((((this._empty.length + this._pulled.length) + this._lo.length) + this._hi.length) + this._ends.length) + this._done.length) + this._chain.length) + this._a.length) + this._b.length) + this._da.length) + this._db.length) + this._block.length) + this._blockHead.length) + this._blockTail.length) + this._blockSize.length) + this._next.length) + this._near.length) + this._spare.length) + this._off.length) + this._to.length) + this.empty.length;
	}
}
