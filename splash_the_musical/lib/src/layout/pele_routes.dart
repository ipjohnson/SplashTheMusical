// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class PeleRoutes {
	Int32List _onLine = Int32List.fromList([]);
	Float64List _want = Float64List.fromList([]);
	Float64List _from = Float64List.fromList([]);
	Float64List _to = Float64List.fromList([]);
	Int32List _row = Int32List.fromList([]);
	Int32List _spare = Int32List.fromList([]);
	Float64List _keys = Float64List.fromList([]);
	Float64List _posKeys = Float64List.fromList([]);
	Int32List _labelled = Int32List.fromList([]);
	Int32List _pieceStart = Int32List.fromList([]);
	Int32List _trackCount = Int32List.fromList([]);
	Float64List _run = Float64List.fromList([]);
	Float64List _bandTop = Float64List.fromList([]);
	Float64List _bandBottom = Float64List.fromList([]);
	Float64List _gapUnder = Float64List.fromList([]);
	Int32List _between = Int32List.fromList([]);
	Int32List _below = Int32List.fromList([]);
	Int32List _marked = Int32List.fromList([]);
	Float64List _room = Float64List.fromList([]);
	Float64List _tall = Float64List.fromList([]);
	Int32List _arrives = Int32List.fromList([]);
	Int32List _leaves = Int32List.fromList([]);
	Float64List _endBelow = Float64List.fromList([]);
	Float64List _endAbove = Float64List.fromList([]);
	int _pointCount = 0;

	static double ease(double across, double along) {
		double wide = across.abs();
		return math.max(0.25, math.min(0.5, (4.0 * along.abs()) / ((wide != 0.0) ? wide : 1.0)));
	}

	void run(PeleLevel level, PeleOptions options, PeleScratch scratch, Float64List xs) {
		PeleGraph g = scratch.graph;
		PeleLines lines = scratch.lines;
		PeleTracks tracks = scratch.tracks;
		PeleMetrics metrics = options.metrics;
		int n = g.n;
		int real = g.real;
		int m = level.edgeCount;
		int maxRank = g.maxRank;
		int step = g.step;
		Int32List layerStart = g.layerStart;
		Int32List order = g.order;
		Int32List rank = g.rank;
		bool hasEmpty = lines.hasEmpty;
		Int32List empty = lines.empty;
		this._onLine = PeleScratch.bytes(this._onLine, n);
		this._onLine.fillRange(0, n, 0);
		if (hasEmpty && (!options.tracks)) {
			this.straighten(g, lines, xs, options.apart ? 0.0 : options.edgeSep);
		}
		if (!options.tracks) {
			this.pastLabels(g, xs, options.edgeSep);
		}
		this._pieceStart = PeleScratch.ints(this._pieceStart, m + 1);
		this._trackCount = PeleScratch.ints(this._trackCount, maxRank + 1);
		this._trackCount.fillRange(0, maxRank + 1, 0);
		this._pieceStart.fillRange(0, m + 1, 0);
		bool pieces = options.tracks || (g.hasEnds && (!options.straight));
		tracks.clear();
		if (pieces) {
			for (int ei = 0; ei < m; ei++) {
				this._pieceStart[ei] = tracks.count;
				if (g.direct[ei] == 1) {
					continue;
				}
				int d0 = g.firstBend[ei];
				int end = (d0 < 0) ? d0 : ((d0 + g.span[ei]) - 1);
				bool twin = false;
				for (int d = d0; d < end; d++) {
					bool bare = hasEmpty && (empty[rank[d]] == 1);
					if ((!options.tracks) && (bare != (this._onLine[d] == 1))) {
						twin = true;
					}
				}
				if (twin) {
					continue;
				}
				int first = g.firstSegment[ei];
				int last = g.lastSegment[ei];
				double x = xs[g.from[first]] + g.fromOffset[first];
				int r = rank[g.from[first]];
				int shared = (g.fromShared[first] == 1) ? 1 : 0;
				for (int d = d0; d < end; d++) {
					if (hasEmpty && (empty[rank[d]] == 1)) {
						continue;
					}
					tracks.add(x, xs[d], r, d, level.edgePort[ei], shared);
					shared = 0;
					x = xs[d];
					r = rank[d];
				}
				shared = (shared | ((g.toShared[last] == 1) ? 2 : 0)) & 0xFF;
				tracks.add(x, xs[g.to[last]] + g.toOffset[last], r, -1, level.edgePort[ei], shared);
			}
			this._pieceStart[m] = tracks.count;
		}
		int startRanks = PeleRoutes.portOnly(g, 0, 3) ? step : 0;
		int endRanks = PeleRoutes.portOnly(g, maxRank, 4) ? step : 0;
		this._run = PeleScratch.doubles(this._run, maxRank + 1);
		this._bandTop = PeleScratch.doubles(this._bandTop, maxRank + 1);
		this._bandBottom = PeleScratch.doubles(this._bandBottom, maxRank + 1);
		this._gapUnder = PeleScratch.doubles(this._gapUnder, maxRank + 1);
		this._between = PeleScratch.bytes(this._between, maxRank + 1);
		this._below = PeleScratch.ints(this._below, maxRank + 1);
		this._marked = PeleScratch.bytes(this._marked, maxRank + 1);
		this._room = PeleScratch.doubles(this._room, maxRank + 1);
		this._tall = PeleScratch.doubles(this._tall, maxRank + 1);
		this._arrives = PeleScratch.bytes(this._arrives, maxRank + 1);
		this._leaves = PeleScratch.bytes(this._leaves, maxRank + 1);
		this._run.fillRange(0, maxRank + 1, 0.0);
		this._gapUnder.fillRange(0, maxRank + 1, 0.0);
		this._below.fillRange(0, maxRank + 1, 0);
		this._marked.fillRange(0, maxRank + 1, 0);
		this._room.fillRange(0, maxRank + 1, 0.0);
		this._tall.fillRange(0, maxRank + 1, 0.0);
		this._arrives.fillRange(0, maxRank + 1, 0);
		this._leaves.fillRange(0, maxRank + 1, 0);
		for (int e = 0; e < g.segments; e++) {
			double across = (((xs[g.from[e]] + g.fromOffset[e]) - xs[g.to[e]]) - g.toOffset[e]).abs();
			if (across > this._run[rank[g.from[e]]]) {
				this._run[rank[g.from[e]]] = across;
			}
		}
		for (int r = 0; r < maxRank; r++) {
			double usual = (((r < startRanks) || (r >= (maxRank - endRanks))) ? options.portSep : options.rankSep) / (step.toDouble());
			this._gapUnder[r] = pieces ? usual : math.max(usual, math.min((3.0 * options.rankSep) / (step.toDouble()), this._run[r] * 0.125));
		}
		for (int r = 0; r <= maxRank; r++) {
			this._between[r] = 1;
		}
		for (int i = 0; i < real; i++) {
			this._between[rank[i]] = 0;
		}
		for (int r = 1; r < maxRank; r++) {
			if ((this._between[r] == 0) || ((g.heads[r] != 1) && (g.heads[r] != 2))) {
				continue;
			}
			double shift = math.min(options.headRoom / 2.0, this._gapUnder[(g.heads[r] == 1) ? (r - 1) : r] / 2.0);
			this._gapUnder[r - 1] += (g.heads[r] == 1) ? (-shift) : shift;
			this._gapUnder[r] += (g.heads[r] == 1) ? shift : (-shift);
		}
		double margin = options.tracks ? metrics.trackMargin : metrics.levelMargin;
		double leastPitch = options.tracks ? metrics.trackPitch : metrics.levelPitch;
		double mostPitch = options.tracks ? metrics.trackSpread : metrics.levelPitch;
		bool marks = options.tracks && (options.headRoom != 0.0);
		double headRoom = options.headRoom;
		if (pieces) {
			for (int r = 0; r < maxRank; r++) {
				if (hasEmpty && (empty[r] == 1)) {
					continue;
				}
				int next = r + 1;
				this._room[r] = this._gapUnder[r];
				while (((next < maxRank) && hasEmpty) && (empty[next] == 1)) {
					this._room[r] += this._gapUnder[next++];
				}
				this._below[r] = next;
			}
			tracks.markWide(this._room, 2.0);
			tracks.assign(this._trackCount, !options.tracks, this._room, this._tall, metrics, maxRank);
			if (marks) {
				this.markOuterHeads(level, tracks);
			}
			for (int r = 0; r < maxRank; r++) {
				if (this._trackCount[r] > 0) {
					int ends = marks ? this._marked[r] : 0;
					double extra = (((ends & 1) + (ends >> 1)).toDouble()) * headRoom;
					this._gapUnder[r] += math.max(0.0, (((2.0 * margin) + extra) + (((this._trackCount[r] - 1).toDouble()) * leastPitch)) - this._room[r]);
				} else if (this._tall[r] > 0.0) {
					this._gapUnder[r] += math.max(0.0, math.min(3.0 * options.rankSep, this._tall[r]) - this._room[r]);
				}
			}
		}
		this.roomForEnds(level, g, lines);
		double y = 0.0;
		for (int r = 0; r <= maxRank; r++) {
			double h = 0.0;
			for (int i = layerStart[r]; i < layerStart[r + 1]; i++) {
				if (g.h[order[i]] > h) {
					h = g.h[order[i]];
				}
			}
			this._bandTop[r] = y;
			this._bandBottom[r] = y + h;
			y += h + this._gapUnder[r];
		}
		double height = y;
		double minX = double.infinity;
		double maxX = double.negativeInfinity;
		for (int i = 0; i < n; i++) {
			if ((xs[i] - g.left[i]) < minX) {
				minX = xs[i] - g.left[i];
			}
			if ((xs[i] + g.right[i]) > maxX) {
				maxX = xs[i] + g.right[i];
			}
		}
		for (int i = 0; i < real; i++) {
			if ((g.kind[i] != 0) || (!g.hasEnds)) {
				continue;
			}
			if (g.predStart[i + 1] > g.predStart[i]) {
				this._arrives[rank[i]] = 1;
			}
			if (g.succStart[i + 1] > g.succStart[i]) {
				this._leaves[rank[i]] = 1;
			}
		}
		for (int i = 0; i < real; i++) {
			int r = level.nodeRank[i];
			level.nodeX[i] = xs[i] - minX;
			if (((g.kind[i] == 0) && (this._leaves[r] == 1)) && (this._arrives[r] == 0)) {
				level.nodeY[i] = this._bandBottom[r] - (level.nodeHeight[i] / 2.0);
			} else if (((g.kind[i] == 0) && (this._arrives[r] == 1)) && (this._leaves[r] == 0)) {
				level.nodeY[i] = this._bandTop[r] + (level.nodeHeight[i] / 2.0);
			} else {
				level.nodeY[i] = (this._bandTop[r] + this._bandBottom[r]) / 2.0;
			}
		}
		this._pointCount = 0;
		for (int ei = 0; ei < m; ei++) {
			level.edgePointStart[ei] = this._pointCount;
			bool turned = level.edgeTurned[ei];
			int firstNode = turned ? level.edgeHead[ei] : level.edgeTail[ei];
			int lastNode = turned ? level.edgeTail[ei] : level.edgeHead[ei];
			this.point(level, level.nodeX[firstNode] + (turned ? level.edgeHeadOffset[ei] : level.edgeTailOffset[ei]), level.nodeY[firstNode] + (level.nodeHeight[firstNode] / 2.0));
			int d0 = g.firstBend[ei];
			if (pieces && (this._pieceStart[ei + 1] > this._pieceStart[ei])) {
				for (int k = this._pieceStart[ei]; k < this._pieceStart[ei + 1]; k++) {
					if ((tracks.track[k] >= 0) && (options.tracks || (tracks.wide[k] == 1))) {
						double across = this.trackY(options, tracks, k, tracks.track[k], marks, margin, mostPitch, headRoom);
						this.point(level, tracks.from[k] - minX, across);
						this.point(level, tracks.to[k] - minX, across);
					} else if (tracks.track[k] > 0) {
						this.point(level, tracks.from[k] - minX, this.trackY(options, tracks, k, tracks.track[k] - 1, marks, margin, mostPitch, headRoom));
					}
					int d = tracks.lower[k];
					if (d < 0) {
						continue;
					}
					this.point(level, xs[d] - minX, this._bandTop[rank[d]] + this.inset(g, options, d));
					if (this._bandBottom[rank[d]] > this._bandTop[rank[d]]) {
						this.point(level, xs[d] - minX, this._bandBottom[rank[d]] - this.inset(g, options, d));
					}
				}
			} else if (d0 >= 0) {
				for (int d = d0; d < ((d0 + g.span[ei]) - 1); d++) {
					if (this._onLine[d] == 1) {
						continue;
					}
					double x = xs[d] - minX;
					double top = this._bandTop[rank[d]];
					double bottom = this._bandBottom[rank[d]];
					this.point(level, x, top + this.inset(g, options, d));
					if (bottom > top) {
						this.point(level, x, bottom - this.inset(g, options, d));
					}
				}
			}
			this.point(level, level.nodeX[lastNode] + (turned ? level.edgeTailOffset[ei] : level.edgeHeadOffset[ei]), level.nodeY[lastNode] - (level.nodeHeight[lastNode] / 2.0));
			Float64List points = level.points;
			int start = level.edgePointStart[ei];
			if (turned) {
				for (int i = start, j = this._pointCount - 2; i < j; i += 2, j -= 2) {
					double tx = points[i];
					double ty = points[i + 1];
					points[i] = points[j];
					points[i + 1] = points[j + 1];
					points[j] = tx;
					points[j + 1] = ty;
				}
			}
			int label = g.labelItem[ei];
			if (label >= 0) {
				level.edgeLabelX[ei] = xs[label] - minX;
				level.edgeLabelY[ei] = (this._bandTop[rank[label]] + this._bandBottom[rank[label]]) / 2.0;
			} else if (level.edgeLabelWidth[ei] > 0.0) {
				level.edgeLabelX[ei] = (points[start] + points[this._pointCount - 2]) / 2.0;
				level.edgeLabelY[ei] = (points[start + 1] + points[this._pointCount - 1]) / 2.0;
			}
		}
		level.edgePointStart[m] = this._pointCount;
		level.width = maxX - minX;
		level.height = height;
	}

	void point(PeleLevel level, double x, double y) {
		if ((this._pointCount + 2) > level.points.length) {
			Float64List grown = Float64List(math.max(64, level.points.length * 2));
			grown.setRange(0, this._pointCount, level.points, 0);
			level.points = grown;
		}
		level.points[this._pointCount++] = x;
		level.points[this._pointCount++] = y;
	}

	double inset(PeleGraph g, PeleOptions options, int d) {
		return (((g.kind[d] == 1) && (this._between[g.rank[d]] == 1)) && (!options.tracks)) ? ((this._bandBottom[g.rank[d]] - this._bandTop[g.rank[d]]) / 4.0) : 0.0;
	}

	double trackY(PeleOptions options, PeleTracks tracks, int piece, int onTrack, bool marks, double margin, double mostPitch, double headRoom) {
		int r = tracks.rank[piece];
		int count = options.tracks ? this._trackCount[r] : tracks.levels[piece];
		double top = this._bandBottom[r];
		double bottom = this._bandTop[this._below[r]];
		int ends = marks ? this._marked[r] : 0;
		double min = (top + margin) + (((ends & 1).toDouble()) * headRoom);
		double max = (bottom - margin) - (((ends >> 1).toDouble()) * headRoom);
		double pitch = (count > 1) ? math.min(mostPitch, math.max(0.0, max - min) / ((count - 1).toDouble())) : 0.0;
		double trackWidth = ((count - 1).toDouble()) * pitch;
		double first = math.max(min, math.min(max - trackWidth, ((top + bottom) - trackWidth) / 2.0));
		return (ends != 0) ? (first + ((onTrack.toDouble()) * pitch)) : (((top + bottom) / 2.0) + (((onTrack.toDouble()) - (((count - 1).toDouble()) / 2.0)) * pitch));
	}

	static bool portOnly(PeleGraph g, int r, int kind) {
		bool found = false;
		for (int i = g.layerStart[r]; i < g.layerStart[r + 1]; i++) {
			int k = g.kind[g.order[i]];
			if (k == kind) {
				found = true;
			} else if (k != 1) {
				return false;
			}
		}
		return found;
	}

	void markOuterHeads(PeleLevel level, PeleTracks tracks) {
		for (int i = 0; i < level.edgeCount; i++) {
			int first = this._pieceStart[i];
			int last = this._pieceStart[i + 1] - 1;
			if (first > last) {
				continue;
			}
			int top = tracks.rank[first];
			int bottom = tracks.rank[last];
			int heads = level.edgeHeads[i];
			bool turned = level.edgeTurned[i];
			if (((this._trackCount[top] > 1) && (tracks.track[first] == 0)) && ((heads & (turned ? 1 : 2)) != 0)) {
				this._marked[top] = (this._marked[top] | 1) & 0xFF;
			}
			if (((this._trackCount[bottom] > 1) && (tracks.track[last] == (this._trackCount[bottom] - 1))) && ((heads & (turned ? 2 : 1)) != 0)) {
				this._marked[bottom] = (this._marked[bottom] | 2) & 0xFF;
			}
		}
	}

	void roomForEnds(PeleLevel level, PeleGraph g, PeleLines lines) {
		int m = level.edgeCount;
		bool any = false;
		for (int ei = 0; (ei < m) && (!any); ei++) {
			any = (level.edgeTailEnd[ei] > 0.0) || (level.edgeHeadEnd[ei] > 0.0);
		}
		if (!any) {
			return;
		}
		this._endBelow = PeleScratch.doubles(this._endBelow, g.real);
		this._endAbove = PeleScratch.doubles(this._endAbove, g.real);
		this._endBelow.fillRange(0, g.real, 0.0);
		this._endAbove.fillRange(0, g.real, 0.0);
		for (int ei = 0; ei < m; ei++) {
			if (g.direct[ei] == 1) {
				continue;
			}
			bool turned = level.edgeTurned[ei];
			double below = turned ? level.edgeHeadEnd[ei] : level.edgeTailEnd[ei];
			double above = turned ? level.edgeTailEnd[ei] : level.edgeHeadEnd[ei];
			if (below > 0.0) {
				this._endBelow[turned ? level.edgeHead[ei] : level.edgeTail[ei]] += below;
			}
			if (above > 0.0) {
				this._endAbove[turned ? level.edgeTail[ei] : level.edgeHead[ei]] += above;
			}
		}
		for (int ei = 0; ei < m; ei++) {
			if ((g.direct[ei] == 1) || ((level.edgeTailEnd[ei] <= 0.0) && (level.edgeHeadEnd[ei] <= 0.0))) {
				continue;
			}
			bool turned = level.edgeTurned[ei];
			int a = turned ? level.edgeHead[ei] : level.edgeTail[ei];
			int b = turned ? level.edgeTail[ei] : level.edgeHead[ei];
			int ra = g.rank[a];
			int rb = g.rank[b];
			if (rb <= ra) {
				continue;
			}
			double upper = this._endBelow[a];
			double lower = this._endAbove[b];
			int next = ra + 1;
			while (((next < rb) && lines.hasEmpty) && (lines.empty[next] == 1)) {
				next++;
			}
			int prev = rb - 1;
			while (((prev > ra) && lines.hasEmpty) && (lines.empty[prev] == 1)) {
				prev--;
			}
			if (next == rb) {
				this.grow(ra, rb, upper + lower, ra);
			} else {
				this.grow(ra, next, upper, ra);
				this.grow(prev, rb, lower, rb - 1);
			}
		}
	}

	void grow(int lo, int hi, double need, int at) {
		double sum = 0.0;
		for (int r = lo; r < hi; r++) {
			sum += this._gapUnder[r];
		}
		double shortBy = need - sum;
		if (shortBy > 0.0) {
			this._gapUnder[at] += shortBy;
		}
	}

	void straighten(PeleGraph g, PeleLines lines, Float64List xs, double sep) {
		int n = g.n;
		Int32List empty = lines.empty;
		this._want = PeleScratch.doubles(this._want, n);
		this._from = PeleScratch.doubles(this._from, n);
		this._to = PeleScratch.doubles(this._to, n);
		this._keys = PeleScratch.doubles(this._keys, n);
		this._posKeys = PeleScratch.doubles(this._posKeys, n);
		for (int i = 0; i < n; i++) {
			this._keys[i] = i.toDouble();
			this._posKeys[i] = g.pos[i].toDouble();
		}
		this._want.fillRange(0, n, 0.0);
		this._from.fillRange(0, n, 0.0);
		this._to.fillRange(0, n, 0.0);
		for (int ei = 0; ei < g.edgeCount; ei++) {
			int d0 = g.firstBend[ei];
			if (d0 < 0) {
				continue;
			}
			int end = (d0 + g.span[ei]) - 1;
			int first = g.rank[d0];
			for (int d = d0; d < end; d++) {
				if (empty[(first + d) - d0] == 0) {
					continue;
				}
				int last = d;
				while (((last + 1) < end) && (empty[((first + last) + 1) - d0] == 1)) {
					last++;
				}
				int above = g.predEdges[g.predStart[d]];
				int below = g.succEdges[g.succStart[last]];
				double x0 = xs[g.from[above]] + g.fromOffset[above];
				double x1 = xs[g.to[below]] + g.toOffset[below];
				int steps = (last - d) + 2;
				for (int k = d; k <= last; k++) {
					this._want[k] = x0 + (((x1 - x0) * (((k - d) + 1).toDouble())) / (steps.toDouble()));
					this._from[k] = x0;
					this._to[k] = x1;
				}
				d = last;
			}
		}
		for (int r = 1; r < g.maxRank; r++) {
			if (empty[r] == 0) {
				continue;
			}
			int s = g.layerStart[r];
			int count = g.layerStart[r + 1] - s;
			this._row = PeleScratch.ints(this._row, count);
			this._spare = PeleScratch.ints(this._spare, count);
			for (int i = 0; i < count; i++) {
				this._row[i] = g.order[s + i];
			}
			PeleSort.stableByKey(this._row, 0, count, this._keys, this._spare);
			PeleSort.stableByKey(this._row, 0, count, this._to, this._spare);
			PeleSort.stableByKey(this._row, 0, count, this._from, this._spare);
			for (int i = 0; i < count; ) {
				int j = i;
				while (((j < count) && ((this._from[this._row[j]] - this._from[this._row[i]]).abs() < 1.0)) && ((this._to[this._row[j]] - this._to[this._row[i]]).abs() < 1.0)) {
					j++;
				}
				PeleSort.stableByKey(this._row, i, j, this._posKeys, this._spare);
				int twins = j - i;
				for (int k = 0; k < twins; k++) {
					int d = this._row[i + k];
					xs[d] = this._want[d] + (((k.toDouble()) - (((twins - 1).toDouble()) / 2.0)) * sep);
					if ((twins == 1) || (sep == 0.0)) {
						this._onLine[d] = 1;
					}
				}
				i = j;
			}
		}
	}

	void pastLabels(PeleGraph g, Float64List xs, double clear) {
		int maxRank = g.maxRank;
		this._labelled = PeleScratch.bytes(this._labelled, maxRank + 1);
		this._labelled.fillRange(0, maxRank + 1, 0);
		bool any = false;
		for (int r = 1; r < maxRank; r++) {
			bool labels = false;
			bool others = false;
			for (int i = g.layerStart[r]; i < g.layerStart[r + 1]; i++) {
				int kind = g.kind[g.order[i]];
				if (kind == 2) {
					labels = true;
				} else if (kind != 1) {
					others = true;
				}
			}
			if (labels && (!others)) {
				this._labelled[r] = 1;
				any = true;
			}
		}
		if (!any) {
			return;
		}
		for (int ei = 0; ei < g.edgeCount; ei++) {
			int d0 = g.firstBend[ei];
			if (d0 < 0) {
				continue;
			}
			int end = (d0 + g.span[ei]) - 1;
			for (int d = d0; d < end; d++) {
				if ((g.kind[d] != 1) || (this._labelled[g.rank[d]] == 0)) {
					continue;
				}
				int first = d;
				int last = d;
				while ((first > d0) && (this._onLine[first - 1] == 1)) {
					first--;
				}
				while (((last + 1) < end) && (this._onLine[last + 1] == 1)) {
					last++;
				}
				int above = g.predEdges[g.predStart[first]];
				int below = g.succEdges[g.succStart[last]];
				double from = xs[g.from[above]] + g.fromOffset[above];
				double to = xs[g.to[below]] + g.toOffset[below];
				double lo = math.min(from, to) - clear;
				double hi = math.max(from, to) + clear;
				bool free = true;
				int r = g.rank[d];
				for (int i = g.layerStart[r]; free && (i < g.layerStart[r + 1]); i++) {
					int label = g.order[i];
					if (((g.kind[label] == 2) && ((xs[label] + (g.w[label] / 2.0)) > lo)) && ((xs[label] - (g.w[label] / 2.0)) < hi)) {
						free = false;
					}
				}
				if (!free) {
					continue;
				}
				this._onLine[d] = 1;
				int steps = (last - first) + 2;
				for (int k = first; k <= last; k++) {
					xs[k] = from + (((to - from) * (((k - first) + 1).toDouble())) / (steps.toDouble()));
				}
			}
		}
	}

	int get size {
		return ((((((((((((((((((((((this._onLine.length + this._want.length) + this._from.length) + this._to.length) + this._row.length) + this._spare.length) + this._keys.length) + this._posKeys.length) + this._labelled.length) + this._pieceStart.length) + this._trackCount.length) + this._run.length) + this._bandTop.length) + this._bandBottom.length) + this._gapUnder.length) + this._between.length) + this._below.length) + this._marked.length) + this._room.length) + this._tall.length) + this._arrives.length) + this._leaves.length) + this._endBelow.length) + this._endAbove.length;
	}
}
