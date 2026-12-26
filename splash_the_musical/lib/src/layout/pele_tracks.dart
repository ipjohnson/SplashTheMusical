// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class PeleTracks {
	final Float64List _lineA = Float64List(34);
	final Float64List _lineB = Float64List(34);
	Float64List _lo = Float64List.fromList([]);
	Float64List _hi = Float64List.fromList([]);
	Int32List _rankHead = Int32List.fromList([]);
	Int32List _rankNext = Int32List.fromList([]);
	Int32List _all = Int32List.fromList([]);
	Int32List _far = Int32List.fromList([]);
	Int32List _members = Int32List.fromList([]);
	Int32List _sorted = Int32List.fromList([]);
	Int32List _group = Int32List.fromList([]);
	Int32List _byLo = Int32List.fromList([]);
	Float64List _loKey = Float64List.fromList([]);
	Int32List _spare = Int32List.fromList([]);
	Int32List _pairs = Int32List.fromList([]);
	Int32List _allPairs = Int32List.fromList([]);
	int _pairCount = 0;
	Int32List _clashStart = Int32List.fromList([]);
	Int32List _clashes = Int32List.fromList([]);
	Int32List _aboveStart = Int32List.fromList([]);
	Int32List _above = Int32List.fromList([]);
	Int32List _afterStart = Int32List.fromList([]);
	Int32List _after = Int32List.fromList([]);
	Int32List _fill = Int32List.fromList([]);
	Int32List _waiting = Int32List.fromList([]);
	Int32List _placed = Int32List.fromList([]);
	Int32List _sequence = Int32List.fromList([]);
	Int32List _taken = Int32List.fromList([]);
	Int32List _trackHead = Int32List.fromList([]);
	Int32List _trackNext = Int32List.fromList([]);
	Int32List _first = Int32List.fromList([]);
	Int32List _last = Int32List.fromList([]);
	Int32List _level = Int32List.fromList([]);
	Int32List _beside = Int32List.fromList([]);
	double _half = 0.0;
	bool _curved = false;
	int count = 0;
	Float64List from = Float64List.fromList([]);
	Float64List to = Float64List.fromList([]);
	Int32List rank = Int32List.fromList([]);
	Int32List lower = Int32List.fromList([]);
	Int32List track = Int32List.fromList([]);
	Int32List levels = Int32List.fromList([]);
	Int32List wide = Int32List.fromList([]);
	Int32List port = Int32List.fromList([]);
	Int32List shared = Int32List.fromList([]);
	static const int SharedFrom = 1;
	static const int SharedTo = 2;

	void clear() {
		this.count = 0;
	}

	void add(double from, double to, int rank, int lower, bool port, int shared) {
		if (this.count == this.from.length) {
			int size = math.max(16, this.count * 2);
			this.from = PeleTracks.grownDoubles(this.from, size);
			this.to = PeleTracks.grownDoubles(this.to, size);
			this.rank = PeleTracks.grownInts(this.rank, size);
			this.lower = PeleTracks.grownInts(this.lower, size);
			this.port = PeleTracks.grownBytes(this.port, size);
			this.shared = PeleTracks.grownBytes(this.shared, size);
		}
		this.from[this.count] = from;
		this.to[this.count] = to;
		this.rank[this.count] = rank;
		this.lower[this.count] = lower;
		this.port[this.count] = port ? 1 : 0;
		this.shared[this.count] = shared;
		this.count++;
	}

	void markWide(Float64List room, double times) {
		this.wide = PeleScratch.bytes(this.wide, this.count);
		for (int k = 0; k < this.count; k++) {
			this.wide[k] = ((this.from[k] - this.to[k]).abs() > (times * room[this.rank[k]])) ? 1 : 0;
		}
	}

	void assign(Int32List trackCount, bool curved, Float64List room, Float64List tall, PeleMetrics metrics, int maxRank) {
		int total = this.count;
		this._curved = curved;
		this._half = metrics.trackPitch / 2.0;
		this.track = PeleScratch.ints(this.track, total);
		this.levels = PeleScratch.ints(this.levels, total);
		this._lo = PeleScratch.doubles(this._lo, total);
		this._hi = PeleScratch.doubles(this._hi, total);
		this._rankHead = PeleScratch.ints(this._rankHead, maxRank + 1);
		this._rankNext = PeleScratch.ints(this._rankNext, total);
		this._all = PeleScratch.ints(this._all, total);
		this._far = PeleScratch.ints(this._far, total);
		this._members = PeleScratch.ints(this._members, total);
		this._sorted = PeleScratch.ints(this._sorted, total);
		this._group = PeleScratch.ints(this._group, total);
		this._byLo = PeleScratch.ints(this._byLo, total);
		this._loKey = PeleScratch.doubles(this._loKey, total);
		this._spare = PeleScratch.ints(this._spare, total);
		this._waiting = PeleScratch.ints(this._waiting, total);
		this._placed = PeleScratch.bytes(this._placed, total);
		this._sequence = PeleScratch.ints(this._sequence, total);
		this._taken = PeleScratch.ints(this._taken, total + 1);
		this._trackHead = PeleScratch.ints(this._trackHead, total + 1);
		this._trackNext = PeleScratch.ints(this._trackNext, total);
		this._first = PeleScratch.ints(this._first, total);
		this._last = PeleScratch.ints(this._last, total);
		this._level = PeleScratch.bytes(this._level, total);
		this._beside = PeleScratch.bytes(this._beside, total);
		this._clashStart = PeleScratch.ints(this._clashStart, total + 1);
		this._aboveStart = PeleScratch.ints(this._aboveStart, total + 1);
		this._afterStart = PeleScratch.ints(this._afterStart, total + 1);
		this._fill = PeleScratch.ints(this._fill, total + 1);
		for (int r = 0; r <= maxRank; r++) {
			this._rankHead[r] = -1;
		}
		bool any = false;
		for (int k = total - 1; k >= 0; k--) {
			this.track[k] = -1;
			this.levels[k] = 0;
			if ((this.from[k] - this.to[k]).abs() < ((this.port[k] == 1) ? 1E-09 : 0.5)) {
				continue;
			}
			this._rankNext[k] = this._rankHead[this.rank[k]];
			this._rankHead[this.rank[k]] = k;
			any = true;
		}
		if (!any) {
			return;
		}
		for (int k = 0; k < total; k++) {
			this._lo[k] = math.min(this.from[k], this.to[k]);
			this._hi[k] = math.max(this.from[k], this.to[k]);
		}
		for (int r = 0; r <= maxRank; r++) {
			if (this._rankHead[r] < 0) {
				continue;
			}
			int count = 0;
			for (int k = this._rankHead[r]; k >= 0; k = this._rankNext[k]) {
				this._all[count++] = k;
			}
			if (!curved) {
				trackCount[r] = this.lay(this._all, count);
				continue;
			}
			if (count > 400) {
				continue;
			}
			this.curved(r, count, trackCount, room, tall, metrics);
		}
	}

	void curved(int r, int count, Int32List trackCount, Float64List room, Float64List tall, PeleMetrics metrics) {
		Int32List all = this._all;
		int farCount = 0;
		for (int i = 0; i < count; i++) {
			this._level[all[i]] = 0;
			this._beside[all[i]] = 0;
			if (this.wide[all[i]] == 1) {
				this._far[farCount++] = all[i];
			}
		}
		this.lay(this._far, farCount);
		int levels = 0;
		for (int i = 0; i < farCount; i++) {
			if (this.levels[this._far[i]] > 1) {
				this._level[this._far[i]] = 1;
				levels++;
			}
		}
		this.nearPairs(all, count);
		this._allPairs = PeleScratch.ints(this._allPairs, this._pairCount);
		this._allPairs.setRange(0, this._pairCount, this._pairs, 0);
		int pairCount = this._pairCount;
		for (int p = 0; p < pairCount; p += 2) {
			int a = all[this._allPairs[p]];
			int b = all[this._allPairs[p + 1]];
			if ((((this._level[a] == 1) && (this._level[b] == 1)) || (!this.clash(a, b))) || ((this.from[a] < this.to[a]) != (this.from[b] < this.to[b]))) {
				continue;
			}
			if (this.near(a, b, room[r], ((this.wide[a] == 1) || (this.wide[b] == 1)) ? metrics.levelClear : metrics.levelTouch, metrics)) {
				levels += (this._level[a] == 0) ? 1 : 0;
				this._level[a] = 1;
				levels += (this._level[b] == 0) ? 1 : 0;
				this._level[b] = 1;
			}
		}
		for (int i = 0; i < farCount; i++) {
			this.track[this._far[i]] = -1;
			this.levels[this._far[i]] = 0;
		}
		if (levels == 0) {
			return;
		}
		int crossing = 0;
		int alongside = 0;
		for (int p = 0; p < pairCount; p += 2) {
			int a = all[this._allPairs[p]];
			int b = all[this._allPairs[p + 1]];
			if ((this._level[a] == 1) && (this._level[b] == 1)) {
				if (!this.overlap(a, b)) {
					continue;
				}
				if ((this.from[a] < this.to[a]) != (this.from[b] < this.to[b])) {
					crossing++;
				} else if (!this.mates(a, b)) {
					alongside++;
				}
			} else if (((this._level[a] == 1) || (this._level[b] == 1)) && this.meet(a, b)) {
				this._beside[a] = 1;
				this._beside[b] = 1;
			}
		}
		if (crossing > alongside) {
			for (int i = 0; i < count; i++) {
				int k = all[i];
				if (((this._hi[k] - this._lo[k]) * 0.5) > tall[r]) {
					tall[r] = (this._hi[k] - this._lo[k]) * 0.5;
				}
			}
			return;
		}
		int memberCount = 0;
		for (int i = 0; i < count; i++) {
			int k = all[i];
			if ((this._level[k] == 1) || ((this.wide[k] != 1) && (this._beside[k] == 1))) {
				this._members[memberCount++] = k;
			}
		}
		this.lay(this._members, memberCount);
		int most = 0;
		for (int i = 0; i < memberCount; i++) {
			if (this.levels[this._members[i]] > most) {
				most = this.levels[this._members[i]];
			}
		}
		trackCount[r] = most;
	}

	int within(double x, int k, int o) {
		double d = ((this.port[k] == 1) || (this.port[o] == 1)) ? this._half : 0.5;
		return ((x >= (this._lo[k] - d)) && (x <= (this._hi[k] + d))) ? 1 : 0;
	}

	bool mates(int a, int b) {
		return ((this.from[a] - this.from[b]).abs() < 0.5) || ((this.to[a] - this.to[b]).abs() < 0.5);
	}

	bool oneLine(int a, int b) {
		return ((((this.shared[a] & this.shared[b]) & 1) != 0) && ((this.from[a] - this.from[b]).abs() < 0.5)) || ((((this.shared[a] & this.shared[b]) & 2) != 0) && ((this.to[a] - this.to[b]).abs() < 0.5));
	}

	bool overlap(int a, int b) {
		double d = ((this.port[a] == 1) || (this.port[b] == 1)) ? this._half : (-0.5);
		return (this._lo[a] < (this._hi[b] + d)) && (this._lo[b] < (this._hi[a] + d));
	}

	bool clash(int a, int b) {
		return this.overlap(a, b) && (!this.mates(a, b));
	}

	bool meet(int a, int b) {
		return this.overlap(a, b) || ((((this.within(this.to[a], b, a) + this.within(this.from[b], a, b)) + this.within(this.to[b], a, b)) + this.within(this.from[a], b, a)) > 0);
	}

	int crossings(int a, int b) {
		return this.within(this.to[a], b, a) + this.within(this.from[b], a, b);
	}

	void nearPairs(Int32List list, int count) {
		for (int i = 0; i < count; i++) {
			this._byLo[i] = i;
			this._loKey[i] = this._lo[list[i]];
		}
		PeleSort.stableByKey(this._byLo, 0, count, this._loKey, this._spare);
		this._pairCount = 0;
		for (int x = 0; x < count; x++) {
			int i = this._byLo[x];
			double reach = this._hi[list[i]] + math.max(2.0, this._half);
			for (int y = x + 1; (y < count) && (this._lo[list[this._byLo[y]]] <= reach); y++) {
				int j = this._byLo[y];
				if ((this._pairCount + 2) > this._pairs.length) {
					this._pairs = PeleTracks.grownInts(this._pairs, math.max(64, this._pairs.length * 2));
				}
				this._pairs[this._pairCount++] = math.min(i, j);
				this._pairs[this._pairCount++] = math.max(i, j);
			}
		}
	}

	bool before(int a, int b) {
		double byReach = (this._hi[b] - this._lo[b]) - (this._hi[a] - this._lo[a]);
		if (byReach != 0.0) {
			return byReach < 0.0;
		}
		double byLo = this._lo[a] - this._lo[b];
		if (byLo != 0.0) {
			return byLo < 0.0;
		}
		return a < b;
	}

	void sortPlain(Int32List list, int count) {
		for (int width = 1; width < count; width *= 2) {
			for (int s = 0; s < count; s += 2 * width) {
				int mid = math.min(count, s + width);
				int end = math.min(count, s + (2 * width));
				int i = s;
				int j = mid;
				int k = s;
				while ((i < mid) && (j < end)) {
					this._sorted[k++] = this.before(list[j], list[i]) ? list[j++] : list[i++];
				}
				while (i < mid) {
					this._sorted[k++] = list[i++];
				}
				while (j < end) {
					this._sorted[k++] = list[j++];
				}
			}
			list.setRange(0, count, this._sorted, 0);
		}
	}

	int find(int i) {
		while (this._group[i] != i) {
			this._group[i] = this._group[this._group[i]];
			i = this._group[i];
		}
		return i;
	}

	int lay(Int32List list, int count) {
		this.sortPlain(list, count);
		bool weighed = count <= 400;
		for (int i = 0; i < count; i++) {
			this._group[i] = i;
			this._sequence[i] = i;
			this._clashStart[i + 1] = 0;
			this._aboveStart[i + 1] = 0;
			this._afterStart[i + 1] = 0;
		}
		this._clashStart[0] = 0;
		this._aboveStart[0] = 0;
		this._afterStart[0] = 0;
		if (weighed) {
			this.nearPairs(list, count);
			this.weigh(list, count);
		} else {
			this._pairCount = 0;
			for (int t = 0; t <= count; t++) {
				this._trackHead[t] = -1;
			}
		}
		int rows = 0;
		for (int s = 0; s < count; s++) {
			int at = this._sequence[s];
			int k = list[at];
			int t = 0;
			for (int p = this._aboveStart[at]; p < this._aboveStart[at + 1]; p++) {
				if (this.track[list[this._above[p]]] >= t) {
					t = this.track[list[this._above[p]]] + 1;
				}
			}
			if (weighed) {
				for (int p = this._clashStart[at]; p < this._clashStart[at + 1]; p++) {
					int other = this.track[list[this._clashes[p]]];
					if (other >= 0) {
						this._taken[other] = s + 1;
					}
				}
				while (this._taken[t] == (s + 1)) {
					t++;
				}
			} else {
				while (this.clashOnTrack(k, t)) {
					t++;
				}
				this._trackNext[k] = this._trackHead[t];
				this._trackHead[t] = k;
			}
			this.track[k] = t;
			if (t >= rows) {
				rows = t + 1;
			}
		}
		for (int i = 0; i < count; i++) {
			this._first[i] = rows;
			this._last[i] = -1;
		}
		for (int i = 0; i < count; i++) {
			int root = this.find(i);
			this._first[root] = math.min(this._first[root], this.track[list[i]]);
			this._last[root] = math.max(this._last[root], this.track[list[i]]);
		}
		for (int i = 0; i < count; i++) {
			int root = this.find(i);
			this.levels[list[i]] = (this._last[root] - this._first[root]) + 1;
			if (this._curved) {
				this.track[list[i]] -= this._first[root];
			}
		}
		return rows;
	}

	bool clashOnTrack(int k, int t) {
		for (int other = this._trackHead[t]; other >= 0; other = this._trackNext[other]) {
			if (this.clash(k, other)) {
				return true;
			}
		}
		return false;
	}

	void weigh(Int32List list, int count) {
		Int32List pairs = this._pairs;
		int pairCount = this._pairCount;
		this._clashes = PeleScratch.ints(this._clashes, pairCount);
		this._above = PeleScratch.ints(this._above, pairCount ~/ 2);
		this._after = PeleScratch.ints(this._after, pairCount ~/ 2);
		for (int i = 0; i < count; i++) {
			this._waiting[i] = 0;
			this._placed[i] = 0;
			this._taken[i] = 0;
		}
		this._taken[count] = 0;
		for (int pass = 0; pass < 2; pass++) {
			if (pass == 1) {
				for (int i = 0; i < count; i++) {
					this._clashStart[i + 1] += this._clashStart[i];
					this._aboveStart[i + 1] += this._aboveStart[i];
					this._afterStart[i + 1] += this._afterStart[i];
				}
			}
			for (int p = 0; p < pairCount; p += 2) {
				int i = pairs[p];
				int j = pairs[p + 1];
				if (this.clash(list[i], list[j])) {
					if (pass == 0) {
						this._clashStart[i + 1]++;
						this._clashStart[j + 1]++;
					}
				}
			}
			if (pass == 0) {
				for (int p = 0; p < pairCount; p += 2) {
					int i = pairs[p];
					int j = pairs[p + 1];
					int a = list[i];
					int b = list[j];
					if (!this.meet(a, b)) {
						continue;
					}
					this._group[this.find(i)] = this.find(j);
					int ab = this.crossings(a, b);
					int ba = this.crossings(b, a);
					if ((ab == ba) || this.oneLine(a, b)) {
						continue;
					}
					int first = (ab < ba) ? i : j;
					int second = (ab < ba) ? j : i;
					this._aboveStart[second + 1]++;
					this._afterStart[first + 1]++;
					this._waiting[second]++;
				}
			}
		}
		this._fill.setRange(0, count, this._clashStart, 0);
		for (int p = 0; p < pairCount; p += 2) {
			int i = pairs[p];
			int j = pairs[p + 1];
			if (this.clash(list[i], list[j])) {
				this._clashes[this._fill[i]++] = j;
				this._clashes[this._fill[j]++] = i;
			}
		}
		this._fill.setRange(0, count, this._aboveStart, 0);
		this._first.setRange(0, count, this._afterStart, 0);
		for (int p = 0; p < pairCount; p += 2) {
			int i = pairs[p];
			int j = pairs[p + 1];
			int a = list[i];
			int b = list[j];
			if (!this.meet(a, b)) {
				continue;
			}
			int ab = this.crossings(a, b);
			int ba = this.crossings(b, a);
			if ((ab == ba) || this.oneLine(a, b)) {
				continue;
			}
			int first = (ab < ba) ? i : j;
			int second = (ab < ba) ? j : i;
			this._above[this._fill[second]++] = first;
			this._after[this._first[first]++] = second;
		}
		for (int done = 0; done < count; done++) {
			int pick = -1;
			for (int i = 0; i < count; i++) {
				if (this._placed[i] == 1) {
					continue;
				}
				if ((pick < 0) || (this._waiting[i] < this._waiting[pick])) {
					pick = i;
				}
				if (this._waiting[i] == 0) {
					break;
				}
			}
			this._placed[pick] = 1;
			this._sequence[done] = pick;
			for (int p = this._afterStart[pick]; p < this._afterStart[pick + 1]; p++) {
				this._waiting[this._after[p]]--;
			}
		}
	}

	void sample(int k, double h, Float64List line) {
		double c = PeleRoutes.ease(this.to[k] - this.from[k], h);
		for (int i = 0; i <= 16; i++) {
			double t = (i.toDouble()) / 16.0;
			double u = 1.0 - t;
			line[2 * i] = this.from[k] + ((((this.to[k] - this.from[k]) * t) * t) * (3.0 - (2.0 * t)));
			line[(2 * i) + 1] = h * ((((((3.0 * c) * t) * u) * u) + ((((3.0 * (1.0 - c)) * t) * t) * u)) + ((t * t) * t));
		}
	}

	static bool reaches(Float64List points, Float64List line, double limit) {
		double bound = (limit * limit) * 1.000000001;
		for (int i = 0; i <= 16; i++) {
			double px = points[2 * i];
			double py = points[(2 * i) + 1];
			for (int j = 0; j < 16; j++) {
				double dx = line[(2 * j) + 2] - line[2 * j];
				double dy = line[(2 * j) + 3] - line[(2 * j) + 1];
				double length = (dx * dx) + (dy * dy);
				double t = math.max(0.0, math.min(1.0, (((px - line[2 * j]) * dx) + ((py - line[(2 * j) + 1]) * dy)) / ((length != 0.0) ? length : 1.0)));
				double ex = (px - line[2 * j]) - (t * dx);
				double ey = (py - line[(2 * j) + 1]) - (t * dy);
				if ((((ex * ex) + (ey * ey)) < bound) && (JsMath.hypot(ex, ey) < limit)) {
					return true;
				}
			}
		}
		return false;
	}

	bool near(int a, int b, double height, double limit, PeleMetrics metrics) {
		double h = math.max(height / 2.0, height - (2.0 * metrics.levelLead));
		this.sample(a, h, this._lineA);
		this.sample(b, h, this._lineB);
		return PeleTracks.reaches(this._lineA, this._lineB, limit) || PeleTracks.reaches(this._lineB, this._lineA, limit);
	}

	static Float64List grownDoubles(Float64List buffer, int size) {
		Float64List grown = Float64List(size);
		grown.setRange(0, buffer.length, buffer, 0);
		return grown;
	}

	static Int32List grownInts(Int32List buffer, int size) {
		Int32List grown = Int32List(size);
		grown.setRange(0, buffer.length, buffer, 0);
		return grown;
	}

	static Int32List grownBytes(Int32List buffer, int size) {
		Int32List grown = Int32List(size);
		grown.setRange(0, buffer.length, buffer, 0);
		return grown;
	}

	int get size {
		return ((((((((((((((((((((((((((((((((((((((((this._lineA.length + this._lineB.length) + this._lo.length) + this._hi.length) + this._rankHead.length) + this._rankNext.length) + this._all.length) + this._far.length) + this._members.length) + this._sorted.length) + this._group.length) + this._byLo.length) + this._loKey.length) + this._spare.length) + this._pairs.length) + this._allPairs.length) + this._clashStart.length) + this._clashes.length) + this._aboveStart.length) + this._above.length) + this._afterStart.length) + this._after.length) + this._fill.length) + this._waiting.length) + this._placed.length) + this._sequence.length) + this._taken.length) + this._trackHead.length) + this._trackNext.length) + this._first.length) + this._last.length) + this._level.length) + this._beside.length) + this.from.length) + this.to.length) + this.rank.length) + this.lower.length) + this.track.length) + this.levels.length) + this.wide.length) + this.port.length) + this.shared.length;
	}
}
