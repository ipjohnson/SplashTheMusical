// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class PeleOrder {
	PeleGraph _g = PeleGraph();
	Int32List _keyed = Int32List.fromList([]);
	Int32List _keySpare = Int32List.fromList([]);
	Float64List? keys = null;
	Int32List _pin = Int32List.fromList([]);
	bool _places = false;
	Int32List _place = Int32List.fromList([]);
	Int32List _placeIn = Int32List.fromList([]);
	Int32List _placeCount = Int32List.fromList([]);
	Int32List _leaving = Int32List.fromList([]);
	Int32List _arriving = Int32List.fromList([]);
	Int32List _mixed = Int32List.fromList([]);
	Int32List _tree = Int32List.fromList([]);
	Int32List _targets = Int32List.fromList([]);
	Float64List _bary = Float64List.fromList([]);
	Float64List _at = Float64List.fromList([]);
	Int32List _moving = Int32List.fromList([]);
	Int32List _spare = Int32List.fromList([]);
	Int32List _best = Int32List.fromList([]);
	Int32List _initial = Int32List.fromList([]);
	Int32List _found = Int32List.fromList([]);
	Int32List _chosen = Int32List.fromList([]);
	Int32List _row = Int32List.fromList([]);
	Int32List _depth = Int32List.fromList([]);
	Float64List _groupSum = Float64List.fromList([]);
	Int32List _groupCount = Int32List.fromList([]);
	Int32List _groupFirst = Int32List.fromList([]);
	Float64List _key = Float64List.fromList([]);
	int _rowStart = 0;
	PeleCheck? check = null;

	void run(PeleLevel level, PeleGraph g) {
		this._g = g;
		this._pin = level.nodePin;
		g.crossings = 0;
		g.declared = 0;
		int n = g.n;
		int segments = g.segments;
		int maxRank = g.maxRank;
		Int32List layerStart = g.layerStart;
		Int32List order = g.order;
		int widest = 0;
		for (int r = 0; r <= maxRank; r++) {
			widest = math.max(widest, layerStart[r + 1] - layerStart[r]);
		}
		if (widest < 2) {
			return;
		}
		this._places = g.offsets;
		this._leaving = g.succEdges;
		if (this._places) {
			this.places();
		}
		int size = 1;
		while (size < (this._places ? (widest + segments) : widest)) {
			size <<= 1;
		}
		this._tree = PeleScratch.ints(this._tree, 2 * size);
		this._targets = PeleScratch.ints(this._targets, segments);
		this._bary = PeleScratch.doubles(this._bary, n);
		this._moving = PeleScratch.ints(this._moving, widest);
		this._spare = PeleScratch.ints(this._spare, widest);
		this._row = PeleScratch.ints(this._row, widest);
		this._best = PeleScratch.ints(this._best, n);
		this._initial = PeleScratch.ints(this._initial, n);
		this._found = PeleScratch.ints(this._found, n);
		this._chosen = PeleScratch.ints(this._chosen, n);
		if (this.keys != null) {
			for (int r = 0; r <= maxRank; r++) {
				this.keepKeys(r);
			}
		}
		int declared = this.count();
		g.declared = declared;
		if (g.hasGroups) {
			this.arranger();
			this._at = PeleScratch.doubles(this._at, n);
			for (int r = 0; r <= maxRank; r++) {
				for (int i = layerStart[r]; i < layerStart[r + 1]; i++) {
					this._at[order[i]] = (i - layerStart[r]).toDouble();
				}
				this.arrange(r, this._at);
			}
		}
		int best = g.hasGroups ? this.count() : declared;
		if (best == 0) {
			return;
		}
		this._best.setRange(0, n, order, 0);
		int start = math.min(best, declared);
		this._initial.setRange(0, n, order, 0);
		bool small = n <= 600;
		bool chosenIsBest = true;
		int chosenOut = 2147483647;
		for (int attempt = 0; attempt < (small ? 2 : 1); attempt++) {
			if (attempt > 0) {
				order.setRange(0, n, this._initial, 0);
				PeleItems.setPositions(g);
			}
			int found = start;
			this._found.setRange(0, n, this._initial, 0);
			int stale = 0;
			for (int i = 0; (stale < 4) && (i < 24); i++, stale++) {
				this.sweep(((i + attempt).remainder(2)) == 0, (i.remainder(4)) >= 2);
				int c = this.count();
				if (c < found) {
					found = c;
					this._found.setRange(0, n, order, 0);
					stale = 0;
					if (c == 0) {
						break;
					}
				}
			}
			order.setRange(0, n, this._found, 0);
			if (small && (found > 0)) {
				PeleItems.setPositions(g);
				this.transpose();
				int c = this.count();
				if (c < found) {
					found = c;
					this._found.setRange(0, n, order, 0);
				}
			}
			int outOf = small ? this.outOfOrder() : 0;
			if (((attempt == 0) || (found < best)) || ((found == best) && (outOf < chosenOut))) {
				best = found;
				this._chosen.setRange(0, n, this._found, 0);
				chosenIsBest = false;
				chosenOut = outOf;
			}
		}
		if (!chosenIsBest) {
			order.setRange(0, n, this._chosen, 0);
			this._best.setRange(0, n, this._chosen, 0);
		} else {
			order.setRange(0, n, this._best, 0);
		}
		PeleItems.setPositions(g);
		if (g.hasGroups) {
			best = this.count();
		}
		g.crossings = best;
		if (!small) {
			return;
		}
		for (int i = 0; i < g.real; i++) {
			if (this._pin[i] != 0) {
				return;
			}
		}
		if ((((chosenOut == 0) || (g.fixed_[0] == 1)) || (g.fixed_[maxRank] == 1)) || (this.keys != null)) {
			return;
		}
		for (int r = 0; r <= maxRank; r++) {
			ListMembers.reverse<int>(order, layerStart[r], layerStart[r + 1] - layerStart[r]);
		}
		PeleItems.setPositions(g);
		if ((this.count() > best) || (this.outOfOrder() >= chosenOut)) {
			order.setRange(0, n, this._best, 0);
		}
	}

	static int crossed(Int32List targets, int t, int places, Int32List tree) {
		int total = 0;
		if (t <= 16) {
			for (int a = 1; a < t; a++) {
				int x = targets[a];
				for (int b = 0; b < a; b++) {
					if (targets[b] > x) {
						total++;
					}
				}
			}
			return total;
		}
		int leaves = 1;
		while (leaves < places) {
			leaves <<= 1;
		}
		tree.fillRange(0, 2 * leaves, 0);
		for (int k = 0; k < t; k++) {
			int i = targets[k] + leaves;
			tree[i]++;
			while (i > 1) {
				if ((i & 1) == 0) {
					total += tree[i + 1];
				}
				i >>= 1;
				tree[i]++;
			}
		}
		return total;
	}

	void places() {
		PeleGraph g = this._g;
		int n = g.n;
		int segments = g.segments;
		this._place = PeleScratch.ints(this._place, segments);
		this._placeIn = PeleScratch.ints(this._placeIn, segments);
		this._placeCount = PeleScratch.ints(this._placeCount, n);
		this._leaving = PeleScratch.ints((this._leaving == g.succEdges) ? (Int32List.fromList([])) : this._leaving, segments);
		this._arriving = PeleScratch.ints(this._arriving, segments);
		this._mixed = PeleScratch.bytes(this._mixed, n);
		this._spare = PeleScratch.ints(this._spare, segments);
		this._placeIn.fillRange(0, segments, 0);
		this._mixed.fillRange(0, n, 0);
		this._leaving.setRange(0, segments, g.succEdges, 0);
		this._arriving.setRange(0, segments, g.predEdges, 0);
		for (int v = 0; v < n; v++) {
			this._placeCount[v] = 1;
			if (this.byOffset(this._arriving, g.predStart[v], g.predStart[v + 1], g.toOffset)) {
				for (int k = g.predStart[v] + 1; k < g.predStart[v + 1]; k++) {
					if (g.toOffset[this._arriving[k]] != g.toOffset[this._arriving[k - 1]]) {
						this._placeCount[v]++;
					}
					this._placeIn[this._arriving[k]] = this._placeCount[v] - 1;
				}
			}
			if (this.byOffset(this._leaving, g.succStart[v], g.succStart[v + 1], g.fromOffset)) {
				this._mixed[v] = 1;
			}
		}
	}

	bool byOffset(Int32List list, int from, int to, Float64List offset) {
		for (int k = from + 1; k < to; k++) {
			if (offset[list[k]] == offset[list[from]]) {
				continue;
			}
			PeleSort.stableByKey(list, from, to, offset, this._spare);
			return true;
		}
		return false;
	}

	int count() {
		PeleGraph g = this._g;
		Int32List layerStart = g.layerStart;
		Int32List order = g.order;
		Int32List targets = this._targets;
		int total = 0;
		for (int r = 0; r < g.maxRank; r++) {
			int southLen = layerStart[r + 2] - layerStart[r + 1];
			if (this._places) {
				int next = 0;
				for (int i = layerStart[r + 1]; i < layerStart[r + 2]; i++) {
					int v = order[i];
					for (int k = g.predStart[v]; k < g.predStart[v + 1]; k++) {
						this._place[g.predEdges[k]] = next + this._placeIn[g.predEdges[k]];
					}
					next += this._placeCount[v];
				}
				southLen = next;
			}
			if (southLen < 2) {
				continue;
			}
			int t = 0;
			for (int i = layerStart[r]; i < layerStart[r + 1]; i++) {
				int v = order[i];
				int from = g.succStart[v];
				int to = g.succStart[v + 1];
				int t0 = t;
				for (int k = from; k < to; k++) {
					targets[t++] = this._places ? this._place[this._leaving[k]] : g.pos[g.to[g.succEdges[k]]];
				}
				int d = t - t0;
				if (d < 2) {
					continue;
				}
				if (this._places && (this._mixed[v] == 1)) {
					for (int a = t0 + 1; a < t; a++) {
						int item = targets[a];
						double dx = g.fromOffset[this._leaving[(from + a) - t0]];
						int b = a - 1;
						while (((b >= t0) && (g.fromOffset[this._leaving[(from + b) - t0]] == dx)) && (targets[b] > item)) {
							targets[b + 1] = targets[b];
							b--;
						}
						targets[b + 1] = item;
					}
				} else if (d <= 12) {
					for (int a = t0 + 1; a < t; a++) {
						int item = targets[a];
						int b = a - 1;
						while ((b >= t0) && (targets[b] > item)) {
							targets[b + 1] = targets[b];
							b--;
						}
						targets[b + 1] = item;
					}
				} else {
					PeleSort.ints(targets, t0, t);
				}
			}
			total += PeleOrder.crossed(targets, t, southLen, this._tree);
		}
		return total;
	}

	void sweep(bool down, bool biasRight) {
		PeleGraph g = this._g;
		Int32List start = down ? g.predStart : g.succStart;
		Int32List list = down ? g.predEdges : g.succEdges;
		Int32List other = down ? g.from : g.to;
		Float64List otherDx = down ? g.fromOffset : g.toOffset;
		Int32List layerStart = g.layerStart;
		Int32List order = g.order;
		Int32List pos = g.pos;
		Float64List bary = this._bary;
		for (int step = 1; step <= g.maxRank; step++) {
			if (this.check != null) {
				this.check!.tick();
			}
			int r = down ? step : (g.maxRank - step);
			if (g.fixed_[r] == 1) {
				continue;
			}
			int s = layerStart[r];
			int e = layerStart[r + 1];
			int movable = 0;
			for (int i = s; i < e; i++) {
				int v = order[i];
				int pin = (v < g.real) ? this._pin[v] : 0;
				if (pin != 0) {
					bary[v] = (pin.toDouble()) * 1000000000.0;
					this._moving[movable++] = v;
					continue;
				}
				int from = start[v];
				int to = start[v + 1];
				if (from == to) {
					if (g.hasGroups) {
						int across = down ? (layerStart[r] - layerStart[r - 1]) : (layerStart[r + 2] - layerStart[r + 1]);
						bary[v] = (((i - s) * across).toDouble()) / ((e - s).toDouble());
						continue;
					}
					bary[v] = -1.0;
					continue;
				}
				double sum = 0.0;
				for (int k = from; k < to; k++) {
					int u = other[list[k]];
					sum += pos[u].toDouble();
					if (g.offsets && (g.w[u] > 0.0)) {
						sum += otherDx[list[k]] / g.w[u];
					}
				}
				bary[v] = sum / ((to - from).toDouble());
				this._moving[movable++] = v;
			}
			if (g.hasGroups) {
				this.arrange(r, bary);
				continue;
			}
			if (movable < 2) {
				continue;
			}
			PeleOrder.sortByBary(this._moving, movable, bary, pos, biasRight, this._spare);
			int next = 0;
			for (int i = s; i < e; i++) {
				if (bary[order[i]] != (-1.0)) {
					order[i] = this._moving[next++];
				}
			}
			if (this.keys != null) {
				this.keepKeys(r);
			}
			for (int i = s; i < e; i++) {
				pos[order[i]] = i - s;
			}
		}
	}

	void keepKeys(int r) {
		PeleGraph g = this._g;
		Float64List keys = this.keys!;
		int s = g.layerStart[r];
		int e = g.layerStart[r + 1];
		this._keyed = PeleScratch.ints(this._keyed, e - s);
		this._keySpare = PeleScratch.ints(this._keySpare, g.n);
		int count = 0;
		for (int i = s; i < e; i++) {
			int v = g.order[i];
			if ((v < g.real) && (g.kind[v] == 0)) {
				if (keys[v].isNaN) {
					return;
				}
				this._keyed[count++] = v;
			}
		}
		if (count < 2) {
			return;
		}
		PeleSort.stableByKey(this._keyed, 0, count, keys, this._keySpare);
		int next = 0;
		for (int i = s; i < e; i++) {
			int v = g.order[i];
			if ((v < g.real) && (g.kind[v] == 0)) {
				g.order[i] = this._keyed[next++];
			}
		}
		for (int i = s; i < e; i++) {
			g.pos[g.order[i]] = i - s;
		}
	}

	static bool before(int a, int b, Float64List bary, Int32List pos, bool right) {
		return (bary[a] < bary[b]) || ((bary[a] == bary[b]) && (right ? (pos[a] > pos[b]) : (pos[a] < pos[b])));
	}

	static void sortByBary(Int32List list, int count, Float64List bary, Int32List pos, bool right, Int32List spare) {
		int Run = 8;
		for (int s = 0; s < count; s += 8) {
			int end = math.min(count, s + 8);
			for (int i = s + 1; i < end; i++) {
				int item = list[i];
				int j = i - 1;
				while ((j >= s) && PeleOrder.before(item, list[j], bary, pos, right)) {
					list[j + 1] = list[j];
					j--;
				}
				list[j + 1] = item;
			}
		}
		Int32List from = list;
		Int32List to = spare;
		for (int width = 8; width < count; width *= 2) {
			for (int s = 0; s < count; s += 2 * width) {
				int mid = math.min(count, s + width);
				int end = math.min(count, s + (2 * width));
				int i = s;
				int j = mid;
				int k = s;
				while ((i < mid) && (j < end)) {
					to[k++] = PeleOrder.before(from[j], from[i], bary, pos, right) ? from[j++] : from[i++];
				}
				while (i < mid) {
					to[k++] = from[i++];
				}
				while (j < end) {
					to[k++] = from[j++];
				}
			}
			Int32List t = from;
			from = to;
			to = t;
		}
		if (from != list) {
			list.setRange(0, count, from, 0);
		}
	}

	int outOfOrder() {
		PeleGraph g = this._g;
		int total = 0;
		for (int r = 0; r <= g.maxRank; r++) {
			for (int i = g.layerStart[r]; i < g.layerStart[r + 1]; i++) {
				if (g.order[i] >= g.real) {
					continue;
				}
				for (int j = i + 1; j < g.layerStart[r + 1]; j++) {
					if (g.order[j] < g.order[i]) {
						total++;
					}
				}
			}
		}
		return total;
	}

	double at(int e, bool up) {
		PeleGraph g = this._g;
		int u = up ? g.from[e] : g.to[e];
		return (g.offsets && (g.w[u] > 0.0)) ? ((g.pos[u].toDouble()) + ((up ? g.fromOffset[e] : g.toOffset[e]) / g.w[u])) : (g.pos[u].toDouble());
	}

	int saved(int a, int b) {
		PeleGraph g = this._g;
		int c = 0;
		for (int k = g.predStart[a]; k < g.predStart[a + 1]; k++) {
			double x = this.at(g.predEdges[k], true);
			for (int j = g.predStart[b]; j < g.predStart[b + 1]; j++) {
				double y = this.at(g.predEdges[j], true);
				if (x > y) {
					c++;
				} else if (y > x) {
					c--;
				}
			}
		}
		for (int k = g.succStart[a]; k < g.succStart[a + 1]; k++) {
			double x = this.at(g.succEdges[k], false);
			for (int j = g.succStart[b]; j < g.succStart[b + 1]; j++) {
				double y = this.at(g.succEdges[j], false);
				if (x > y) {
					c++;
				} else if (y > x) {
					c--;
				}
			}
		}
		return c;
	}

	void transpose() {
		PeleGraph g = this._g;
		for (int pass = 0; pass < 8; pass++) {
			bool improved = false;
			for (int r = 0; r <= g.maxRank; r++) {
				if (g.fixed_[r] == 1) {
					continue;
				}
				int s = g.layerStart[r];
				for (int i = s; (i + 1) < g.layerStart[r + 1]; i++) {
					int a = g.order[i];
					int b = g.order[i + 1];
					int pinA = (a < g.real) ? this._pin[a] : 0;
					int pinB = (b < g.real) ? this._pin[b] : 0;
					if ((pinA != pinB) || (g.hasGroups && (g.group[a] != g.group[b]))) {
						continue;
					}
					if (((((this.keys != null) && (a < g.real)) && (b < g.real)) && (g.kind[a] == 0)) && (g.kind[b] == 0)) {
						continue;
					}
					if (this.saved(a, b) <= 0) {
						continue;
					}
					g.order[i] = b;
					g.order[i + 1] = a;
					g.pos[b] = i - s;
					g.pos[a] = (i + 1) - s;
					improved = true;
				}
			}
			if (!improved) {
				break;
			}
		}
	}

	void arranger() {
		PeleGraph g = this._g;
		int groups = g.groupCount;
		this._depth = PeleScratch.ints(this._depth, groups);
		this._groupSum = PeleScratch.doubles(this._groupSum, groups);
		this._groupCount = PeleScratch.ints(this._groupCount, groups);
		this._groupFirst = PeleScratch.ints(this._groupFirst, groups);
		this._depth.fillRange(0, groups, 0);
		for (int group = 0; group < groups; group++) {
			for (int p = group; p >= 0; p = g.groupParent[p]) {
				this._depth[group]++;
			}
		}
	}

	void arrange(int r, Float64List key) {
		PeleGraph g = this._g;
		Int32List order = g.order;
		int s = g.layerStart[r];
		int e = g.layerStart[r + 1];
		bool odd = false;
		for (int i = s; i < e; i++) {
			for (int group = g.group[order[i]]; group >= 0; group = g.groupParent[group]) {
				this._groupSum[group] = 0.0;
				this._groupCount[group] = 0;
			}
		}
		for (int i = s; i < e; i++) {
			int v = order[i];
			if ((key[v] - key[v]) != 0.0) {
				odd = true;
			}
			for (int group = g.group[v]; group >= 0; group = g.groupParent[group]) {
				if (this._groupCount[group] == 0) {
					this._groupFirst[group] = i;
				}
				this._groupSum[group] += key[v];
				this._groupCount[group]++;
			}
		}
		this._key = key;
		this._rowStart = s;
		int k = s + 1;
		while ((k < e) && (this.compare(order[k - 1], order[k]) < 0.0)) {
			k++;
		}
		if ((k < e) || odd) {
			this.sortRow(s, e);
		}
		for (int i = s; i < e; i++) {
			g.pos[order[i]] = i - s;
		}
	}

	double compare(int a, int b) {
		PeleGraph g = this._g;
		int n = g.n;
		int ia = a;
		int ib = b;
		int ca = g.group[a];
		int cb = g.group[b];
		int da = (ca < 0) ? 0 : this._depth[ca];
		int db = (cb < 0) ? 0 : this._depth[cb];
		for (; da > db; da--) {
			ia = n + ca;
			ca = g.groupParent[ca];
		}
		for (; db > da; db--) {
			ib = n + cb;
			cb = g.groupParent[cb];
		}
		while (ca != cb) {
			ia = n + ca;
			ca = g.groupParent[ca];
			ib = n + cb;
			cb = g.groupParent[cb];
		}
		double byKey = ((ia >= n) ? (this._groupSum[ia - n] / (this._groupCount[ia - n].toDouble())) : this._key[ia]) - ((ib >= n) ? (this._groupSum[ib - n] / (this._groupCount[ib - n].toDouble())) : this._key[ib]);
		if ((byKey != 0.0) && (!byKey.isNaN)) {
			return byKey;
		}
		return (((ia >= n) ? this._groupFirst[ia - n] : (this._rowStart + g.pos[ia])) - ((ib >= n) ? this._groupFirst[ib - n] : (this._rowStart + g.pos[ib]))).toDouble();
	}

	void sortRow(int s, int e) {
		Int32List order = this._g.order;
		int count = e - s;
		Int32List row = this._row;
		for (int width = 1; width < count; width *= 2) {
			for (int lo = 0; lo < count; lo += 2 * width) {
				int mid = math.min(count, lo + width);
				int end = math.min(count, lo + (2 * width));
				int i = lo;
				int j = mid;
				int k = lo;
				while ((i < mid) && (j < end)) {
					row[k++] = (this.compare(order[s + j], order[s + i]) < 0.0) ? order[s + (j++)] : order[s + (i++)];
				}
				while (i < mid) {
					row[k++] = order[s + (i++)];
				}
				while (j < end) {
					row[k++] = order[s + (j++)];
				}
			}
			order.setRange(s, s + count, row, 0);
		}
	}

	int get size {
		return (((((((((((((((((((((this._pin.length + this._place.length) + this._placeIn.length) + this._placeCount.length) + this._leaving.length) + this._arriving.length) + this._mixed.length) + this._tree.length) + this._targets.length) + this._bary.length) + this._at.length) + this._moving.length) + this._spare.length) + this._best.length) + this._initial.length) + this._found.length) + this._chosen.length) + this._row.length) + this._depth.length) + this._groupSum.length) + this._groupCount.length) + this._groupFirst.length) + this._key.length;
	}
}
