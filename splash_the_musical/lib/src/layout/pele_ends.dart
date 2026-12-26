// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class PeleEnds {
	Float64List _sum = Float64List.fromList([]);
	Int32List _count = Int32List.fromList([]);
	Float64List _value = Float64List.fromList([]);
	Int32List _line = Int32List.fromList([]);
	bool _wantedInLine = false;
	bool inLineFirst = false;
	bool inLineMoved = false;
	int sideCount = 0;
	Int32List sideNode = Int32List.fromList([]);
	Int32List sideSide = Int32List.fromList([]);
	Float64List sideSpan = Float64List.fromList([]);
	Int32List sideStart = Int32List.fromList([]);
	Int32List ids = Int32List.fromList([]);
	Float64List room = Float64List.fromList([]);
	Int32List freeArriving = Int32List.fromList([]);
	Int32List freeLeaving = Int32List.fromList([]);

	void spread(PeleLevel level, PeleGraph g, PeleMetrics metrics) {
		int real = g.real;
		this.sideNode = PeleScratch.ints(this.sideNode, 2 * real);
		this.sideSide = PeleScratch.ints(this.sideSide, 2 * real);
		this.sideSpan = PeleScratch.doubles(this.sideSpan, 2 * real);
		this.sideStart = PeleScratch.ints(this.sideStart, (2 * real) + 1);
		this.ids = PeleScratch.ints(this.ids, 2 * g.segments);
		this.room = PeleScratch.doubles(this.room, 2 * g.segments);
		this.sideCount = 0;
		this.sideStart[0] = 0;
		int used = 0;
		for (int v = 0; v < real; v++) {
			double span = math.min(level.nodeSpan[v], g.w[v]);
			if ((span <= 0.0) || (level.nodeKind[v] != 0)) {
				continue;
			}
			for (int side = 0; side < 2; side++) {
				Float64List total = Float64List(1);
				int count = this.sideEnds(g, metrics, v, side, span, used, total);
				if (count == 0) {
					continue;
				}
				if (total[0] != 0.0) {
					Float64List dx = (side == 0) ? g.toOffset : g.fromOffset;
					double at = (-total[0]) / 2.0;
					for (int k = 0; k < count; k++) {
						at += this.room[used + k];
						dx[this.ids[used + k]] = at;
					}
				}
				if (count == 1) {
					this.room[used] = 0.0;
				}
				this.sideNode[this.sideCount] = v;
				this.sideSide[this.sideCount] = side;
				this.sideSpan[this.sideCount] = span;
				used += count;
				this.sideCount++;
				this.sideStart[this.sideCount] = used;
			}
		}
	}

	void countFree(PeleGraph g) {
		this.freeArriving = PeleScratch.ints(this.freeArriving, g.n);
		this.freeLeaving = PeleScratch.ints(this.freeLeaving, g.n);
		this.freeArriving.fillRange(0, g.n, 0);
		this.freeLeaving.fillRange(0, g.n, 0);
		for (int e = 0; e < g.segments; e++) {
			if (g.toEnd[e] != 0) {
				this.freeArriving[g.to[e]]++;
			}
			if (g.fromEnd[e] != 0) {
				this.freeLeaving[g.from[e]]++;
			}
		}
	}

	void settle(PeleLevel level, PeleGraph g, PeleLines lines, PeleMetrics metrics, Float64List xs) {
		this._sum = PeleScratch.doubles(this._sum, g.segments + 1);
		this._count = PeleScratch.ints(this._count, g.segments + 1);
		this._value = PeleScratch.doubles(this._value, g.segments + 1);
		this._line = PeleScratch.bytes(this._line, g.segments + 1);
		bool moved = true;
		for (int pass = 0; moved && (pass < 6); pass++) {
			moved = false;
			for (int index = 0; index < this.sideCount; index++) {
				int v = this.sideNode[index];
				int side = this.sideSide[index];
				double span = this.sideSpan[index];
				Int32List kinds = (side == 0) ? g.toEnd : g.fromEnd;
				Float64List dx = (side == 0) ? g.toOffset : g.fromOffset;
				Int32List start = (side == 0) ? g.predStart : g.succStart;
				Int32List all = (side == 0) ? g.predEdges : g.succEdges;
				int allCount = start[v + 1] - start[v];
				int k = this.sideStart[index];
				double lo = (-span) / 2.0;
				for (int i = 0; i <= allCount; i++) {
					bool held = (i < allCount) && (kinds[all[start[v] + i]] == 0);
					if ((i < allCount) && (!held)) {
						continue;
					}
					int size = 0;
					for (int j = i - 1; (j >= 0) && (kinds[all[start[v] + j]] != 0); j--) {
						size++;
					}
					double hi = held ? (dx[all[start[v] + i]] - metrics.portPitch) : (span / 2.0);
					if (size > 0) {
						int pools = 0;
						double before = 0.0;
						for (int j = 0; j < size; j++) {
							if (j > 0) {
								before += this.room[k + j];
							}
							this._sum[pools] = this.wanted(level, g, lines, metrics, xs, this.ids[k + j], side, v, span, pass > 0) - before;
							this._value[j] = this._sum[pools];
							this._line[j] = (this._wantedInLine ? 1 : 0) & 0xFF;
							this._count[pools] = 1;
							pools++;
							bool together = (j > 0) && (this.room[k + j] == 0.0);
							while ((pools > 1) && (together || ((this._sum[pools - 2] / (this._count[pools - 2].toDouble())) > (this._sum[pools - 1] / (this._count[pools - 1].toDouble()))))) {
								together = false;
								this._sum[pools - 2] += this._sum[pools - 1];
								this._count[pools - 2] += this._count[pools - 1];
								pools--;
							}
						}
						double total = before;
						int at = 0;
						double last = lo;
						before = 0.0;
						for (int b = 0; b < pools; b++) {
							double place = ((hi - total) < lo) ? (((lo + hi) - total) / 2.0) : math.max(lo, math.min(hi - total, this._sum[b] / (this._count[b].toDouble())));
							if ((this.inLineFirst && (this._count[b] > 1)) && ((hi - total) >= lo)) {
								double least = (b > 0) ? math.max(lo, last) : lo;
								double most = ((b + 1) < pools) ? math.min(hi - total, this._sum[b + 1] / (this._count[b + 1].toDouble())) : (hi - total);
								double inLine = this.inLinePlace(at, this._count[b], place, least, most);
								if ((inLine - place).abs() > 0.01) {
									this.inLineMoved = true;
								}
								place = inLine;
							}
							last = place;
							for (int c = 0; c < this._count[b]; c++, at++) {
								if (at > 0) {
									before += this.room[k + at];
								}
								if (((dx[this.ids[k + at]] - place) - before).abs() > 0.01) {
									moved = true;
								}
								dx[this.ids[k + at]] = place + before;
							}
						}
						k += size;
					}
					if (held) {
						lo = dx[all[start[v] + i]] + metrics.portPitch;
					}
				}
			}
		}
	}

	static void writeBack(PeleLevel level, PeleGraph g) {
		for (int ei = 0; ei < level.edgeCount; ei++) {
			if (g.direct[ei] == 1) {
				continue;
			}
			double a = g.fromOffset[g.firstSegment[ei]];
			double b = g.toOffset[g.lastSegment[ei]];
			level.edgeTailOffset[ei] = level.edgeTurned[ei] ? b : a;
			level.edgeHeadOffset[ei] = level.edgeTurned[ei] ? a : b;
		}
	}

	double inLinePlace(int from, int count, double place, double least, double most) {
		double best = place;
		int bestCount = this.inLineAt(from, count, place);
		for (int j = from; j < (from + count); j++) {
			double asked = this._value[j];
			if (((this._line[j] == 0) || (asked < (least - 0.01))) || (asked > (most + 0.01))) {
				continue;
			}
			int inLine = this.inLineAt(from, count, asked);
			if ((inLine > bestCount) || ((inLine == bestCount) && ((asked - place).abs() < (best - place).abs()))) {
				best = asked;
				bestCount = inLine;
			}
		}
		return best;
	}

	int inLineAt(int from, int count, double place) {
		int inLine = 0;
		for (int j = from; j < (from + count); j++) {
			if ((this._line[j] == 1) && ((this._value[j] - place).abs() < 0.01)) {
				inLine++;
			}
		}
		return inLine;
	}

	double wanted(PeleLevel level, PeleGraph g, PeleLines lines, PeleMetrics metrics, Float64List xs, int e, int side, int v, double span, bool again) {
		this._wantedInLine = false;
		if (((side == 0) ? this.freeArriving[v] : this.freeLeaving[v]) < 2) {
			return 0.0;
		}
		e = lines.follow(g, e, side);
		int u = (side == 0) ? g.from[e] : g.to[e];
		double point = (side == 0) ? (xs[u] + g.fromOffset[e]) : (xs[u] + g.toOffset[e]);
		if (again && ((point - xs[v]).abs() <= ((span / 2.0) + 0.5))) {
			this._wantedInLine = true;
			return math.max((-span) / 2.0, math.min(span / 2.0, point - xs[v]));
		}
		double middle = point;
		double width = 0.0;
		if ((((u < g.real) && (level.nodeKind[u] == 0)) && (((side == 0) ? g.fromEnd : g.toEnd)[e] != 0)) && (((side == 0) ? this.freeLeaving[u] : this.freeArriving[u]) >= 2)) {
			width = math.max(0.0, math.min(level.nodeSpan[u], g.w[u]));
			if (width > 0.0) {
				middle = xs[u];
			}
		}
		double lo = math.max(xs[v] - (span / 2.0), middle - (width / 2.0));
		double hi = math.min(xs[v] + (span / 2.0), middle + (width / 2.0));
		if (lo > (hi + 0.5)) {
			double lean = math.max(0.0, (span / 2.0) - metrics.leanClear);
			return math.max(-lean, math.min(lean, point - xs[v]));
		}
		double place = ((xs[v] * width) + (middle * span)) / (width + span);
		this._wantedInLine = true;
		return math.max(lo, math.min(hi, place)) - xs[v];
	}

	int sideEnds(PeleGraph g, PeleMetrics metrics, int v, int side, double span, int at, Float64List total) {
		Int32List start = (side == 0) ? g.predStart : g.succStart;
		Int32List list = (side == 0) ? g.predEdges : g.succEdges;
		Int32List kinds = (side == 0) ? g.toEnd : g.fromEnd;
		Int32List shared = (side == 0) ? g.toShared : g.fromShared;
		int count = 0;
		total[0] = 0.0;
		for (int k = start[v]; k < start[v + 1]; k++) {
			if (kinds[list[k]] != 0) {
				this.ids[at + (count++)] = list[k];
			}
		}
		if (count < 2) {
			return count;
		}
		total[0] = this.fill(kinds, shared, at, count, 0);
		if ((span / total[0]) < metrics.minPitch) {
			total[0] = this.fill(kinds, shared, at, count, 1);
		}
		if ((span / total[0]) < metrics.minPitch) {
			total[0] = this.fill(kinds, shared, at, count, 2);
		}
		if (total[0] == 0.0) {
			return count;
		}
		double pitch = math.min(metrics.portPitch, span / total[0]);
		for (int k = 1; k < count; k++) {
			this.room[at + k] *= pitch;
		}
		total[0] *= pitch;
		return count;
	}

	double fill(Int32List kinds, Int32List shared, int at, int count, int squeeze) {
		double total = 0.0;
		this.room[at] = 0.0;
		for (int k = 1; k < count; k++) {
			bool same = kinds[this.ids[at + k]] == kinds[this.ids[(at + k) - 1]];
			bool leaves = same && (kinds[this.ids[at + k]] == 1);
			this.room[at + k] = (squeeze == 0) ? 1.0 : ((squeeze == 1) ? (leaves ? 0.5 : 1.0) : ((same ? 0 : 1).toDouble()));
			if ((shared[this.ids[at + k]] == 1) && (shared[this.ids[(at + k) - 1]] == 1)) {
				this.room[at + k] = 0.0;
			}
			total += this.room[at + k];
		}
		return total;
	}

	int get size {
		return ((((((((((this._sum.length + this._count.length) + this._value.length) + this._line.length) + this.sideNode.length) + this.sideSide.length) + this.sideSpan.length) + this.sideStart.length) + this.ids.length) + this.room.length) + this.freeArriving.length) + this.freeLeaving.length;
	}
}
