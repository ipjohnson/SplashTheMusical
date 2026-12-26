// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class PelePlaces {
	int oneSided = 0;
	double balancedWidth = 0.0;
	Float64List _gapLeft = Float64List.fromList([]);
	Float64List _gapRight = Float64List.fromList([]);
	Int32List _conflict = Int32List.fromList([]);
	Int32List _root = Int32List.fromList([]);
	Int32List _align = Int32List.fromList([]);
	Float64List _shift = Float64List.fromList([]);
	Int32List _edgeFrom = Int32List.fromList([]);
	Int32List _edgeTo = Int32List.fromList([]);
	Float64List _edgeWidth = Float64List.fromList([]);
	Int32List _inDegree = Int32List.fromList([]);
	Int32List _outStart = Int32List.fromList([]);
	Int32List _outEdges = Int32List.fromList([]);
	Int32List _fill = Int32List.fromList([]);
	Int32List _topo = Int32List.fromList([]);
	Float64List _x = Float64List.fromList([]);
	Float64List _first = Float64List.fromList([]);
	Float64List _second = Float64List.fromList([]);
	Float64List _third = Float64List.fromList([]);
	Float64List _fourth = Float64List.fromList([]);
	Float64List _places = Float64List.fromList([]);
	Float64List _lo = Float64List.fromList([]);
	Float64List _hi = Float64List.fromList([]);
	Int32List _part = Int32List.fromList([]);
	Int32List _link = Int32List.fromList([]);
	Int32List _partStamp = Int32List.fromList([]);
	Int32List _partSeen = Int32List.fromList([]);
	int _stamp = 0;
	int _packed = 0;
	int _largest = 0;
	Float64List _partLo = Float64List.fromList([]);
	Float64List _partHi = Float64List.fromList([]);
	Float64List _partShift = Float64List.fromList([]);
	Float64List _packShift = Float64List.fromList([]);
	Int32List _packSide = Int32List.fromList([]);
	Int32List _partTop = Int32List.fromList([]);
	Int32List _partBottom = Int32List.fromList([]);
	Int32List _partAt = Int32List.fromList([]);
	Float64List _outLeft = Float64List.fromList([]);
	Float64List _outRight = Float64List.fromList([]);
	Float64List _profLeft = Float64List.fromList([]);
	Float64List _profRight = Float64List.fromList([]);
	Int32List _spare = Int32List.fromList([]);
	final Float64List _widths = Float64List(4);
	final Float64List _mins = Float64List(4);
	final Float64List _maxs = Float64List(4);

	double oneSidedWidth(int side) {
		return this._widths[side - 1];
	}

	static double halfRoom(PeleGraph g, PeleOptions options, int item, int side) {
		double sep = (g.kind[item] == 0) ? options.nodeSep : options.edgeSep;
		return ((side < 0) ? g.left[item] : g.right[item]) + (sep / 2.0);
	}

	Float64List run(PeleGraph g, PeleOptions options) {
		int n = g.n;
		int segments = g.segments;
		int maxRank = g.maxRank;
		Int32List layerStart = g.layerStart;
		Int32List order = g.order;
		Int32List pos = g.pos;
		this._gapLeft = PeleScratch.doubles(this._gapLeft, n);
		this._gapRight = PeleScratch.doubles(this._gapRight, n);
		this._conflict = PeleScratch.bytes(this._conflict, segments);
		this._root = PeleScratch.ints(this._root, n);
		this._align = PeleScratch.ints(this._align, n);
		this._shift = PeleScratch.doubles(this._shift, n);
		this._edgeFrom = PeleScratch.ints(this._edgeFrom, n);
		this._edgeTo = PeleScratch.ints(this._edgeTo, n);
		this._edgeWidth = PeleScratch.doubles(this._edgeWidth, n);
		this._inDegree = PeleScratch.ints(this._inDegree, n);
		this._outStart = PeleScratch.ints(this._outStart, n + 1);
		this._outEdges = PeleScratch.ints(this._outEdges, n);
		this._fill = PeleScratch.ints(this._fill, n);
		this._topo = PeleScratch.ints(this._topo, n);
		this._x = PeleScratch.doubles(this._x, n);
		this._first = PeleScratch.doubles(this._first, n);
		this._second = PeleScratch.doubles(this._second, n);
		this._third = PeleScratch.doubles(this._third, n);
		this._fourth = PeleScratch.doubles(this._fourth, n);
		this._places = PeleScratch.doubles(this._places, n);
		for (int i = 0; i < n; i++) {
			this._gapLeft[i] = PelePlaces.halfRoom(g, options, i, -1);
			this._gapRight[i] = PelePlaces.halfRoom(g, options, i, 1);
		}
		this.conflicts(g);
		this._packed = 1;
		int parts = ((options.pack && (!options.keepOrder)) && (!g.hasGroups)) ? this.parts(g) : 1;
		for (int variant = 0; variant < 4; variant++) {
			Float64List result = (variant == 0) ? this._first : ((variant == 1) ? this._second : ((variant == 2) ? this._third : this._fourth));
			this.place(g, variant < 2, (variant & 1) == 1, result, parts);
		}
		if (parts > 1) {
			return this.packed(g, parts);
		}
		int narrowest = 0;
		double bestWidth = double.infinity;
		for (int k = 0; k < 4; k++) {
			Float64List placed = (k == 0) ? this._first : ((k == 1) ? this._second : ((k == 2) ? this._third : this._fourth));
			double lo = double.infinity;
			double hi = double.negativeInfinity;
			for (int i = 0; i < n; i++) {
				if ((placed[i] - g.left[i]) < lo) {
					lo = placed[i] - g.left[i];
				}
				if ((placed[i] + g.right[i]) > hi) {
					hi = placed[i] + g.right[i];
				}
			}
			this._mins[k] = lo;
			this._maxs[k] = hi;
			if ((hi - lo) < bestWidth) {
				bestWidth = hi - lo;
				narrowest = k;
			}
		}
		for (int k = 0; k < 4; k++) {
			double delta = ((k & 1) == 0) ? (this._mins[narrowest] - this._mins[k]) : (this._maxs[narrowest] - this._maxs[k]);
			if (delta != 0.0) {
				Float64List placed = (k == 0) ? this._first : ((k == 1) ? this._second : ((k == 2) ? this._third : this._fourth));
				for (int i = 0; i < n; i++) {
					placed[i] += delta;
				}
			}
		}
		for (int k = 0; k < 4; k++) {
			this._widths[k] = this._maxs[k] - this._mins[k];
		}
		if (this.oneSided > 0) {
			Float64List placed = (this.oneSided == 1) ? this._first : ((this.oneSided == 2) ? this._second : ((this.oneSided == 3) ? this._third : this._fourth));
			this._places.setRange(0, n, placed, 0);
			return this._places;
		}
		this.balance(n);
		double left = double.infinity;
		double right = double.negativeInfinity;
		for (int i = 0; i < n; i++) {
			left = math.min(left, this._places[i] - g.left[i]);
			right = math.max(right, this._places[i] + g.right[i]);
		}
		this.balancedWidth = (n > 0) ? (right - left) : 0.0;
		return this._places;
	}

	int parts(PeleGraph g) {
		int n = g.n;
		this._part = PeleScratch.ints(this._part, n);
		this._link = PeleScratch.ints(this._link, n);
		for (int i = 0; i < n; i++) {
			if ((g.kind[i] == 3) || (g.kind[i] == 4)) {
				return 1;
			}
			this._link[i] = i;
		}
		for (int e = 0; e < g.segments; e++) {
			int a = this.find(g.from[e]);
			int b = this.find(g.to[e]);
			if (a < b) {
				this._link[b] = a;
			} else if (b < a) {
				this._link[a] = b;
			}
		}
		for (int i = 0; i < n; i++) {
			this._part[i] = -1;
		}
		int count = 0;
		for (int at = 0; at < n; at++) {
			int first = this.find(g.order[at]);
			if (this._part[first] < 0) {
				this._part[first] = count++;
			}
		}
		for (int i = 0; i < n; i++) {
			this._part[i] = this._part[this.find(i)];
		}
		this._partStamp = PeleScratch.ints(this._partStamp, count);
		this._partSeen = PeleScratch.ints(this._partSeen, count);
		this._partStamp.fillRange(0, count, 0);
		this._stamp = 0;
		return count;
	}

	int find(int i) {
		while (this._link[i] != i) {
			this._link[i] = this._link[this._link[i]];
			i = this._link[i];
		}
		return i;
	}

	Float64List packed(PeleGraph g, int parts) {
		int n = g.n;
		this._partLo = PeleScratch.doubles(this._partLo, 4 * parts);
		this._partHi = PeleScratch.doubles(this._partHi, 4 * parts);
		this._partShift = PeleScratch.doubles(this._partShift, 4 * parts);
		for (int k = 0; k < (4 * parts); k++) {
			this._partLo[k] = double.infinity;
			this._partHi[k] = double.negativeInfinity;
		}
		for (int k = 0; k < 4; k++) {
			Float64List placed = (k == 0) ? this._first : ((k == 1) ? this._second : ((k == 2) ? this._third : this._fourth));
			for (int i = 0; i < n; i++) {
				int at = (4 * this._part[i]) + k;
				this._partLo[at] = math.min(this._partLo[at], placed[i] - g.left[i]);
				this._partHi[at] = math.max(this._partHi[at], placed[i] + g.right[i]);
			}
		}
		for (int part_ = 0; part_ < parts; part_++) {
			int narrowest = 0;
			for (int k = 1; k < 4; k++) {
				if ((this._partHi[(4 * part_) + k] - this._partLo[(4 * part_) + k]) < (this._partHi[(4 * part_) + narrowest] - this._partLo[(4 * part_) + narrowest])) {
					narrowest = k;
				}
			}
			for (int k = 0; k < 4; k++) {
				this._partShift[(4 * part_) + k] = ((k & 1) == 0) ? (this._partLo[(4 * part_) + narrowest] - this._partLo[(4 * part_) + k]) : (this._partHi[(4 * part_) + narrowest] - this._partHi[(4 * part_) + k]);
			}
		}
		for (int k = 0; k < 4; k++) {
			Float64List placed = (k == 0) ? this._first : ((k == 1) ? this._second : ((k == 2) ? this._third : this._fourth));
			for (int i = 0; i < n; i++) {
				placed[i] += this._partShift[(4 * this._part[i]) + k];
			}
			if (this.oneSided != (k + 1)) {
				this._places.setRange(0, n, placed, 0);
				this._widths[k] = this.pack(g, this._places, parts, false);
			}
		}
		if (this.oneSided > 0) {
			Float64List placed = (this.oneSided == 1) ? this._first : ((this.oneSided == 2) ? this._second : ((this.oneSided == 3) ? this._third : this._fourth));
			this._places.setRange(0, n, placed, 0);
			this._widths[this.oneSided - 1] = this.pack(g, this._places, parts, true);
			return this._places;
		}
		this.balance(n);
		this.balancedWidth = this.pack(g, this._places, parts, true);
		return this._places;
	}

	double pack(PeleGraph g, Float64List xs, int parts, bool apply) {
		this.outline(g, xs, parts);
		int largest = 0;
		double most = -1.0;
		for (int part_ = 0; part_ < parts; part_++) {
			double room = (this.partRight(part_) - this.partLeft(part_)) * (((this._partBottom[part_] - this._partTop[part_]) + 1).toDouble());
			if (room > most) {
				most = room;
				largest = part_;
			}
		}
		int ranks = g.maxRank + 1;
		this._packSide = PeleScratch.bytes(this._packSide, parts);
		this.clearOutline(ranks);
		double left = this.partLeft(largest);
		double right = this.partRight(largest);
		this.take(largest, 0.0);
		for (int step = 1; step < parts; step++) {
			int part_ = (step < (parts - largest)) ? (largest + step) : ((parts - 1) - step);
			double toRight = this.meet(part_, false, left);
			double toLeft = this.meet(part_, true, left);
			double widthRight = math.max(right, this.partRight(part_) + toRight) - math.min(left, this.partLeft(part_) + toRight);
			double widthLeft = math.max(right, this.partRight(part_) + toLeft) - math.min(left, this.partLeft(part_) + toLeft);
			double width = right - left;
			bool onLeft = (part_ > largest) ? ((widthRight > (width + 1.0)) && (widthLeft <= (width + 1.0))) : (!((widthLeft > (width + 1.0)) && (widthRight <= (width + 1.0))));
			double shift = onLeft ? toLeft : toRight;
			this._packSide[part_] = onLeft ? 1 : 0;
			left = math.min(left, this.partLeft(part_) + shift);
			right = math.max(right, this.partRight(part_) + shift);
			this.take(part_, shift);
		}
		double taken = this.set(g, parts, largest);
		if (apply) {
			this._packed = parts;
			this._largest = largest;
			this.move(g, xs);
		}
		return taken;
	}

	void repack(PeleGraph g, Float64List xs) {
		if (this._packed <= 1) {
			return;
		}
		this.outline(g, xs, this._packed);
		this.set(g, this._packed, this._largest);
		this.move(g, xs);
	}

	void outline(PeleGraph g, Float64List xs, int parts) {
		int n = g.n;
		int ranks = g.maxRank + 1;
		this._partTop = PeleScratch.ints(this._partTop, parts);
		this._partBottom = PeleScratch.ints(this._partBottom, parts);
		this._partAt = PeleScratch.ints(this._partAt, parts + 1);
		this._packShift = PeleScratch.doubles(this._packShift, parts);
		this._profLeft = PeleScratch.doubles(this._profLeft, ranks);
		this._profRight = PeleScratch.doubles(this._profRight, ranks);
		for (int part_ = 0; part_ < parts; part_++) {
			this._partTop[part_] = ranks;
			this._partBottom[part_] = -1;
		}
		for (int i = 0; i < n; i++) {
			this._partTop[this._part[i]] = math.min(this._partTop[this._part[i]], g.rank[i]);
			this._partBottom[this._part[i]] = math.max(this._partBottom[this._part[i]], g.rank[i]);
		}
		this._partAt[0] = 0;
		for (int part_ = 0; part_ < parts; part_++) {
			this._partAt[part_ + 1] = ((this._partAt[part_] + this._partBottom[part_]) - this._partTop[part_]) + 1;
		}
		int rows = this._partAt[parts];
		this._outLeft = PeleScratch.doubles(this._outLeft, rows);
		this._outRight = PeleScratch.doubles(this._outRight, rows);
		for (int row = 0; row < rows; row++) {
			this._outLeft[row] = double.infinity;
			this._outRight[row] = double.negativeInfinity;
		}
		for (int i = 0; i < n; i++) {
			int row = (this._partAt[this._part[i]] + g.rank[i]) - this._partTop[this._part[i]];
			this._outLeft[row] = math.min(this._outLeft[row], xs[i] - this._gapLeft[i]);
			this._outRight[row] = math.max(this._outRight[row], xs[i] + this._gapRight[i]);
		}
	}

	double set(PeleGraph g, int parts, int largest) {
		this.clearOutline(g.maxRank + 1);
		double left = this.partLeft(largest);
		double right = this.partRight(largest);
		this.take(largest, 0.0);
		this._packShift[largest] = 0.0;
		for (int step = 0; step < (2 * parts); step++) {
			bool onLeft = step >= parts;
			int part_ = onLeft ? (((2 * parts) - 1) - step) : step;
			if ((part_ == largest) || ((this._packSide[part_] == 1) != onLeft)) {
				continue;
			}
			double shift = this.meet(part_, onLeft, left);
			this._packShift[part_] = shift;
			left = math.min(left, this.partLeft(part_) + shift);
			right = math.max(right, this.partRight(part_) + shift);
			this.take(part_, shift);
		}
		return right - left;
	}

	void move(PeleGraph g, Float64List xs) {
		int n = g.n;
		for (int i = 0; i < n; i++) {
			xs[i] += this._packShift[this._part[i]];
		}
		this._spare = PeleScratch.ints(this._spare, n);
		for (int r = 0; r <= g.maxRank; r++) {
			PeleSort.stableByKey(g.order, g.layerStart[r], g.layerStart[r + 1], xs, this._spare);
		}
		PeleItems.setPositions(g);
	}

	double partLeft(int part_) {
		double least = double.infinity;
		for (int row = this._partAt[part_]; row < this._partAt[part_ + 1]; row++) {
			least = math.min(least, this._outLeft[row]);
		}
		return least;
	}

	double partRight(int part_) {
		double most = double.negativeInfinity;
		for (int row = this._partAt[part_]; row < this._partAt[part_ + 1]; row++) {
			most = math.max(most, this._outRight[row]);
		}
		return most;
	}

	void clearOutline(int ranks) {
		for (int r = 0; r < ranks; r++) {
			this._profLeft[r] = double.infinity;
			this._profRight[r] = double.negativeInfinity;
		}
	}

	double meet(int part_, bool onLeft, double levelLeft) {
		double shift = onLeft ? double.infinity : double.negativeInfinity;
		bool shares = false;
		for (int r = this._partTop[part_]; r <= this._partBottom[part_]; r++) {
			if (this._profRight[r] == double.negativeInfinity) {
				continue;
			}
			shares = true;
			int row = (this._partAt[part_] + r) - this._partTop[part_];
			shift = onLeft ? math.min(shift, this._profLeft[r] - this._outRight[row]) : math.max(shift, this._profRight[r] - this._outLeft[row]);
		}
		return shares ? shift : (levelLeft - this.partLeft(part_));
	}

	void take(int part_, double shift) {
		for (int r = this._partTop[part_]; r <= this._partBottom[part_]; r++) {
			int row = (this._partAt[part_] + r) - this._partTop[part_];
			this._profLeft[r] = math.min(this._profLeft[r], this._outLeft[row] + shift);
			this._profRight[r] = math.max(this._profRight[r], this._outRight[row] + shift);
		}
	}

	void balance(int n) {
		for (int i = 0; i < n; i++) {
			double a = this._first[i];
			double b = this._second[i];
			double c = this._third[i];
			double d = this._fourth[i];
			double t;
			if (a > b) {
				t = a;
				a = b;
				b = t;
			}
			if (c > d) {
				t = c;
				c = d;
				d = t;
			}
			if (a > c) {
				c = a;
			}
			if (b > d) {
				b = d;
			}
			if (b > c) {
				t = b;
				b = c;
				c = t;
			}
			this._places[i] = (b + c) / 2.0;
		}
	}

	bool centre(PeleGraph g, Float64List xs) {
		bool moved = false;
		Int32List layerStart = g.layerStart;
		Int32List order = g.order;
		int widest = 0;
		for (int r = 0; r <= g.maxRank; r++) {
			widest = math.max(widest, layerStart[r + 1] - layerStart[r]);
		}
		this._lo = PeleScratch.doubles(this._lo, widest);
		this._hi = PeleScratch.doubles(this._hi, widest);
		for (int r = g.maxRank - 1; r >= 0; r--) {
			int s = layerStart[r];
			int end = layerStart[r + 1];
			bool any = false;
			for (int i = s; i < end; i++) {
				int v = order[i];
				this._lo[i - s] = xs[v];
				if ((g.kind[v] != 0) || (g.succStart[v + 1] == g.succStart[v])) {
					continue;
				}
				double first = double.infinity;
				double last = double.negativeInfinity;
				bool own = true;
				for (int k = g.succStart[v]; (k < g.succStart[v + 1]) && own; k++) {
					int child = g.to[g.succEdges[k]];
					while (PelePlaces.passing(g.kind[child])) {
						child = g.to[g.succEdges[g.succStart[child]]];
					}
					own = ((g.kind[child] == 0) && (g.rank[child] == (g.rank[v] + g.step))) && ((g.predStart[child + 1] - g.predStart[child]) == 1);
					first = math.min(first, xs[child]);
					last = math.max(last, xs[child]);
				}
				if (!own) {
					continue;
				}
				this._lo[i - s] = (first + last) / 2.0;
				if ((this._lo[i - s] - xs[v]).abs() > 0.5) {
					any = true;
				}
			}
			if (!any) {
				continue;
			}
			moved = true;
			this._hi.setRange(0, end - s, this._lo, 0);
			for (int i = s + 1; i < end; i++) {
				this._lo[i - s] = math.max(this._lo[i - s], (this._lo[(i - s) - 1] + this._gapRight[order[i - 1]]) + this._gapLeft[order[i]]);
			}
			for (int i = end - 1; i > s; i--) {
				this._hi[(i - s) - 1] = math.min(this._hi[(i - s) - 1], (this._hi[i - s] - this._gapRight[order[i - 1]]) - this._gapLeft[order[i]]);
			}
			for (int i = s; i < end; i++) {
				xs[order[i]] = (this._lo[i - s] + this._hi[i - s]) / 2.0;
			}
		}
		return moved;
	}

	void conflicts(PeleGraph g) {
		Int32List layerStart = g.layerStart;
		Int32List order = g.order;
		Int32List pos = g.pos;
		this._conflict.fillRange(0, g.segments, 0);
		for (int r = 1; r <= g.maxRank; r++) {
			int prevLen = layerStart[r] - layerStart[r - 1];
			int s = layerStart[r];
			int end = layerStart[r + 1];
			int k0 = 0;
			int scan = s;
			for (int i = s; i < end; i++) {
				int v = order[i];
				int inner = -1;
				if (PelePlaces.passing(g.kind[v])) {
					int u = g.from[g.predEdges[g.predStart[v]]];
					if (PelePlaces.passing(g.kind[u])) {
						inner = u;
					}
				}
				int k1 = (inner >= 0) ? pos[inner] : prevLen;
				if ((inner >= 0) || (i == (end - 1))) {
					for (int j = scan; j <= i; j++) {
						int w = order[j];
						bool passing = PelePlaces.passing(g.kind[w]);
						for (int k = g.predStart[w]; k < g.predStart[w + 1]; k++) {
							int e = g.predEdges[k];
							int up = pos[g.from[e]];
							if (((up < k0) || (k1 < up)) && (!(passing && PelePlaces.passing(g.kind[g.from[e]])))) {
								this._conflict[e] = 1;
							}
						}
					}
					scan = i + 1;
					k0 = k1;
				}
			}
		}
	}

	static bool passing(int kind) {
		return (kind == 1) || (kind == 2);
	}

	void place(PeleGraph g, bool up, bool right, Float64List result, int parts) {
		int n = g.n;
		int maxRank = g.maxRank;
		Int32List layerStart = g.layerStart;
		Int32List order = g.order;
		Int32List pos = g.pos;
		Int32List start = up ? g.predStart : g.succStart;
		Int32List list = up ? g.predEdges : g.succEdges;
		Int32List other = up ? g.from : g.to;
		Float64List ownDx = up ? g.toOffset : g.fromOffset;
		Float64List otherDx = up ? g.fromOffset : g.toOffset;
		Int32List root = this._root;
		Int32List align = this._align;
		Float64List shift = this._shift;
		Float64List x = this._x;
		this._outStart[0] = 0;
		for (int i = 0; i < n; i++) {
			root[i] = i;
			align[i] = i;
			shift[i] = 0.0;
			this._inDegree[i] = 0;
			this._outStart[i + 1] = 0;
			x[i] = 0.0;
		}
		for (int step = 0; step <= maxRank; step++) {
			int r = up ? step : (maxRank - step);
			int s = layerStart[r];
			int end = layerStart[r + 1];
			int adjacent = up ? (r - 1) : (r + 1);
			int adjacentLast = ((adjacent >= 0) && (adjacent <= maxRank)) ? ((layerStart[adjacent + 1] - layerStart[adjacent]) - 1) : 0;
			int prevIdx = -1;
			this._stamp++;
			for (int i = right ? (end - 1) : s; right ? (i >= s) : (i < end); i += right ? (-1) : 1) {
				int v = order[i];
				int from = start[v];
				int d = start[v + 1] - from;
				if (d == 0) {
					continue;
				}
				if (parts > 1) {
					prevIdx = (this._partStamp[this._part[v]] == this._stamp) ? this._partSeen[this._part[v]] : (-1);
				}
				int lo = from + ((d - 1) >> 1);
				int hi = from + (d >> 1);
				for (int pass = 0; pass < 2; pass++) {
					if ((pass == 1) && (lo == hi)) {
						break;
					}
					int e = list[((pass == 0) != right) ? lo : hi];
					int w = other[e];
					int idx = right ? (adjacentLast - pos[w]) : pos[w];
					if (((align[v] == v) && (prevIdx < idx)) && (this._conflict[e] == 0)) {
						align[w] = v;
						root[v] = root[w];
						align[v] = root[v];
						shift[v] = (shift[w] + otherDx[e]) - ownDx[e];
						prevIdx = idx;
					}
				}
				if (parts > 1) {
					this._partStamp[this._part[v]] = this._stamp;
					this._partSeen[this._part[v]] = prevIdx;
				}
			}
		}
		int blockEdges = 0;
		for (int r = 0; r <= maxRank; r++) {
			int s = layerStart[r];
			int end = layerStart[r + 1];
			this._stamp++;
			for (int i = (parts > 1) ? s : (s + 1); i < end; i++) {
				int before = (i > s) ? order[i - 1] : (-1);
				if (parts > 1) {
					int part_ = this._part[order[i]];
					before = (this._partStamp[part_] == this._stamp) ? this._partSeen[part_] : (-1);
					this._partStamp[part_] = this._stamp;
					this._partSeen[part_] = order[i];
					if (before < 0) {
						continue;
					}
				}
				int a = right ? order[i] : before;
				int b = right ? before : order[i];
				double sep = this._gapRight[before] + this._gapLeft[order[i]];
				this._edgeFrom[blockEdges] = root[a];
				this._edgeTo[blockEdges] = root[b];
				this._edgeWidth[blockEdges] = right ? ((sep - shift[a]) + shift[b]) : ((sep + shift[a]) - shift[b]);
				this._inDegree[root[b]]++;
				this._outStart[root[a] + 1]++;
				blockEdges++;
			}
		}
		for (int i = 0; i < n; i++) {
			this._outStart[i + 1] += this._outStart[i];
		}
		for (int i = 0; i < n; i++) {
			this._fill[i] = this._outStart[i];
		}
		for (int e = 0; e < blockEdges; e++) {
			this._outEdges[this._fill[this._edgeFrom[e]]++] = e;
		}
		int count = 0;
		for (int i = 0; i < n; i++) {
			if ((root[i] == i) && (this._inDegree[i] == 0)) {
				this._topo[count++] = i;
			}
		}
		for (int q = 0; q < count; q++) {
			int v = this._topo[q];
			for (int k = this._outStart[v]; k < this._outStart[v + 1]; k++) {
				int e = this._outEdges[k];
				int w = this._edgeTo[e];
				if ((x[v] + this._edgeWidth[e]) > x[w]) {
					x[w] = x[v] + this._edgeWidth[e];
				}
				if ((--this._inDegree[w]) == 0) {
					this._topo[count++] = w;
				}
			}
		}
		for (int q = count - 1; q >= 0; q--) {
			int v = this._topo[q];
			double min = double.infinity;
			for (int k = this._outStart[v]; k < this._outStart[v + 1]; k++) {
				int e = this._outEdges[k];
				double cand = x[this._edgeTo[e]] - this._edgeWidth[e];
				if (cand < min) {
					min = cand;
				}
			}
			if ((!(min == double.infinity)) && (min > x[v])) {
				x[v] = min;
			}
		}
		for (int i = 0; i < n; i++) {
			result[i] = (right ? (-x[root[i]]) : x[root[i]]) + shift[i];
		}
	}

	int get size {
		return ((((((((((((((((((((((((((((((((((((((((this._gapLeft.length + this._gapRight.length) + this._conflict.length) + this._root.length) + this._align.length) + this._shift.length) + this._edgeFrom.length) + this._edgeTo.length) + this._edgeWidth.length) + this._inDegree.length) + this._outStart.length) + this._outEdges.length) + this._fill.length) + this._topo.length) + this._x.length) + this._first.length) + this._second.length) + this._third.length) + this._fourth.length) + this._places.length) + this._lo.length) + this._hi.length) + this._widths.length) + this._mins.length) + this._maxs.length) + this._part.length) + this._link.length) + this._partStamp.length) + this._partSeen.length) + this._partLo.length) + this._partHi.length) + this._partShift.length) + this._packShift.length) + this._packSide.length) + this._partTop.length) + this._partBottom.length) + this._partAt.length) + this._outLeft.length) + this._outRight.length) + this._profLeft.length) + this._profRight.length) + this._spare.length;
	}
}
