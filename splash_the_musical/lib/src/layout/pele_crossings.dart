// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class PeleCrossings {
	static const double InLine = 0.5;
	static const int Curved = 0;
	static const int Stepped = 1;
	static const int Linear = 2;
	Float64List _ax = Float64List.fromList([]);
	Float64List _ay = Float64List.fromList([]);
	Float64List _bx = Float64List.fromList([]);
	Float64List _by = Float64List.fromList([]);
	Float64List _low = Float64List.fromList([]);
	Float64List _high = Float64List.fromList([]);
	Int32List _owner = Int32List.fromList([]);
	Int32List _ends = Int32List.fromList([]);
	int _count = 0;
	double _top = 0.0;
	double _bottom = 0.0;
	double _fromX = 0.0;
	double _fromY = 0.0;
	double _toX = 0.0;
	double _toY = 0.0;
	int _edge = 0;
	double _atX = 0.0;
	double _atY = 0.0;
	Int32List _first = Int32List.fromList([]);
	Int32List _bandStart = Int32List.fromList([]);
	Int32List _inBand = Int32List.fromList([]);
	Int32List _fill = Int32List.fromList([]);
	Int32List _spare = Int32List.fromList([]);
	Float64List _runs = Float64List.fromList([]);

	static int styleOf(PeleOptions options) {
		return options.tracks ? 1 : (options.straight ? 2 : 0);
	}

	int count(PeleCompound g, int style, double fan) {
		int size = 0;
		for (int e = 0; e < g.edgeCount; e++) {
			if ((g.source[e] != g.target[e]) && (g.route[e]!.count > 3)) {
				size += ((g.route[e]!.count ~/ 3) - 1) * 3;
			}
		}
		this._ax = PeleScratch.doubles(this._ax, size);
		this._ay = PeleScratch.doubles(this._ay, size);
		this._bx = PeleScratch.doubles(this._bx, size);
		this._by = PeleScratch.doubles(this._by, size);
		this._low = PeleScratch.doubles(this._low, size);
		this._high = PeleScratch.doubles(this._high, size);
		this._owner = PeleScratch.ints(this._owner, size);
		this._ends = PeleScratch.bytes(this._ends, size);
		this._count = 0;
		this._top = double.infinity;
		this._bottom = double.negativeInfinity;
		this._fromX = double.nan;
		this._fromY = double.nan;
		this._toX = double.nan;
		this._toY = double.nan;
		for (int e = 0; e < g.edgeCount; e++) {
			if (g.source[e] == g.target[e]) {
				continue;
			}
			PeleRoute? route = g.route[e];
			if (route!.count < 3) {
				continue;
			}
			this._edge = e;
			this._atX = route!.values[0];
			this._atY = route!.values[1];
			for (int k = 3; k < route!.count; k += 3) {
				this.cutLeg(route!.values, route!.count, k, style);
			}
		}
		int bands = this.bands();
		this.endRuns(g);
		int total = 0;
		for (int band = 0; band < bands; band++) {
			total += this.countBand(g, band, fan);
		}
		return total;
	}

	static bool aligned(Float64List r, int k) {
		return ((r[k] - r[k - 3]).abs() < 0.01) || ((r[k + 1] - r[k - 2]).abs() < 0.01);
	}

	static double legLength(Float64List r, int k) {
		return (r[k] - r[k - 3]).abs() + (r[k + 1] - r[k - 2]).abs();
	}

	static bool turns(Float64List r, int length, int k, int style) {
		return (((((((style == 0) && (k > 0)) && (k < (length - 3))) && PeleCrossings.aligned(r, k)) && PeleCrossings.aligned(r, k + 3)) && (PeleCrossings.legLength(r, k) >= 0.01)) && (PeleCrossings.legLength(r, k + 3) >= 0.01)) && (((r[k] - r[k - 3]).abs() < 0.01) != ((r[k + 3] - r[k]).abs() < 0.01));
	}

	static bool inOneLine(Float64List r, int a, int b, int c) {
		return (((r[a] - r[b]).abs() < 0.5) && ((r[a] - r[c]).abs() < 0.5)) || (((r[a + 1] - r[b + 1]).abs() < 0.5) && ((r[a + 1] - r[c + 1]).abs() < 0.5));
	}

	void addSeg(int part_, double x0, double y0, double x1, double y1) {
		int p = this._count - 1;
		bool on = ((x0 == this._toX) && (y0 == this._toY)) && (((y1 == y0) && (this._fromY == y0)) || ((x1 == x0) && (this._fromX == x0)));
		double startX = x0;
		double startY = y0;
		if ((((on && (p >= 0)) && (this._owner[p] == this._edge)) && (this._ends[p] == part_)) && ((((x0 - this._fromX) * (x1 - x0)) + ((y0 - this._fromY) * (y1 - y0))) > 0.0)) {
			this._count--;
			startX = this._fromX;
			startY = this._fromY;
		}
		int c = this._count;
		this._fromX = startX;
		this._fromY = startY;
		this._toX = x1;
		this._toY = y1;
		this._ends[c] = part_ & 0xFF;
		this._ax[c] = math.min(startX, x1);
		this._bx[c] = math.max(startX, x1);
		this._ay[c] = (startX <= x1) ? startY : y1;
		this._by[c] = (startX <= x1) ? y1 : startY;
		this._low[c] = math.min(startY, y1);
		this._high[c] = math.max(startY, y1);
		if (this._low[c] < this._top) {
			this._top = this._low[c];
		}
		if (this._high[c] > this._bottom) {
			this._bottom = this._high[c];
		}
		this._owner[c] = this._edge;
		this._count = c + 1;
	}

	void cornerPiecesAt(Float64List r, int length, int k, int part_, int style) {
		double x0 = this._atX;
		double y0 = this._atY;
		double x1 = r[k];
		double y1 = r[k + 1];
		double before = PeleCrossings.turns(r, length, k - 3, style) ? (PeleCrossings.legLength(r, k) / 2.0) : PeleCrossings.legLength(r, k);
		double after = PeleCrossings.turns(r, length, k + 3, style) ? (PeleCrossings.legLength(r, k + 3) / 2.0) : PeleCrossings.legLength(r, k + 3);
		double ux = (x1 - r[k - 3]) / PeleCrossings.legLength(r, k);
		double uy = (y1 - r[k - 2]) / PeleCrossings.legLength(r, k);
		double vx = (r[k + 3] - x1) / PeleCrossings.legLength(r, k + 3);
		double vy = (r[k + 4] - y1) / PeleCrossings.legLength(r, k + 3);
		double sx = x1 - (ux * before);
		double sy = y1 - (uy * before);
		this.addSeg(part_, x0, y0, sx, sy);
		double c1x = x1 - ((ux * before) * 0.38);
		double c1y = y1 - ((uy * before) * 0.38);
		double c2x = x1 + ((vx * after) * 0.38);
		double c2y = y1 + ((vy * after) * 0.38);
		double endX = x1 + (vx * after);
		double endY = y1 + (vy * after);
		int turn = part_ | (((k + 3) == (length - 3)) ? 2 : 0);
		double px = sx;
		double py = sy;
		for (int i = 1; i <= 2; i++) {
			double t = (i.toDouble()) / 2.0;
			double u = 1.0 - t;
			double x = (((((u * u) * u) * sx) + ((((3.0 * u) * u) * t) * c1x)) + ((((3.0 * u) * t) * t) * c2x)) + (((t * t) * t) * endX);
			double y = (((((u * u) * u) * sy) + ((((3.0 * u) * u) * t) * c1y)) + ((((3.0 * u) * t) * t) * c2y)) + (((t * t) * t) * endY);
			this.addSeg(turn, px, py, x, y);
			px = x;
			py = y;
		}
		this._atX = endX;
		this._atY = endY;
	}

	void cutLeg(Float64List r, int length, int k, int style) {
		int part_ = ((k == 3) ? 1 : 0) | ((k == (length - 3)) ? 2 : 0);
		double x0 = this._atX;
		double y0 = this._atY;
		double x1 = r[k];
		double y1 = r[k + 1];
		bool plain = PeleCrossings.aligned(r, k) || (style == 2);
		if (plain && PeleCrossings.turns(r, length, k, style)) {
			this.cornerPiecesAt(r, length, k, part_, style);
			return;
		}
		this._atX = x1;
		this._atY = y1;
		if (plain) {
			this.addSeg(part_, x0, y0, x1, y1);
			return;
		}
		bool down = r[k + 2] == 0.0;
		if (style == 1) {
			double mx = down ? x0 : ((x0 + x1) / 2.0);
			double my = down ? ((y0 + y1) / 2.0) : y0;
			this.addSeg(part_, x0, y0, mx, my);
			this.addSeg(part_, mx, my, down ? x1 : mx, down ? my : y1);
			this.addSeg(part_, down ? x1 : mx, down ? my : y1, x1, y1);
			return;
		}
		double c = down ? PeleRoutes.ease(x1 - x0, y1 - y0) : PeleRoutes.ease(y1 - y0, x1 - x0);
		double px = x0;
		double py = y0;
		for (int i = 1; i <= 3; i++) {
			double t = (i.toDouble()) / 3.0;
			double u = 1.0 - t;
			double across = (t * t) * (3.0 - (2.0 * t));
			double along = (((((3.0 * c) * t) * u) * u) + ((((3.0 * (1.0 - c)) * t) * t) * u)) + ((t * t) * t);
			double x = x0 + ((x1 - x0) * (down ? across : along));
			double y = y0 + ((y1 - y0) * (down ? along : across));
			this.addSeg(part_, px, py, x, y);
			px = x;
			py = y;
		}
	}

	int bandOf(double y, int bands, double scale) {
		return math.min(bands - 1, ((y - this._top) * scale).floorToDouble().toInt());
	}

	int bands() {
		int count = this._count;
		int bands = (this._bottom > this._top) ? ((math.sqrt(count.toDouble()) + 0.5).floorToDouble().toInt()) : 1;
		double scale = (this._bottom > this._top) ? ((bands.toDouble()) / (this._bottom - this._top)) : 0.0;
		this._first = PeleScratch.ints(this._first, count);
		this._bandStart = PeleScratch.ints(this._bandStart, bands + 1);
		this._fill = PeleScratch.ints(this._fill, bands);
		this._bandStart.fillRange(0, bands + 1, 0);
		for (int p = 0; p < count; p++) {
			this._first[p] = this.bandOf(this._low[p], bands, scale);
			int last = this.bandOf(this._high[p], bands, scale);
			for (int b = this._first[p]; b <= last; b++) {
				this._bandStart[b + 1]++;
			}
		}
		for (int b = 0; b < bands; b++) {
			this._bandStart[b + 1] += this._bandStart[b];
		}
		this._fill.setRange(0, bands, this._bandStart, 0);
		this._inBand = PeleScratch.ints(this._inBand, this._bandStart[bands]);
		this._spare = PeleScratch.ints(this._spare, this._bandStart[bands]);
		for (int p = 0; p < count; p++) {
			int last = this.bandOf(this._high[p], bands, scale);
			for (int b = this._first[p]; b <= last; b++) {
				this._inBand[this._fill[b]++] = p;
			}
		}
		return bands;
	}

	void endRuns(PeleCompound g) {
		this._runs = PeleScratch.doubles(this._runs, g.edgeCount * 8);
		this._runs.fillRange(0, g.edgeCount * 8, 0.0);
		for (int e = 0; e < g.edgeCount; e++) {
			Float64List r = g.route[e]!.values;
			int length = g.route[e]!.count;
			if (length < 6) {
				continue;
			}
			int k = 3;
			while (((k + 3) < length) && PeleCrossings.inOneLine(r, 0, k, k + 3)) {
				k += 3;
			}
			int last = length - 3;
			int j = last - 3;
			while ((j >= 3) && PeleCrossings.inOneLine(r, last, j, j - 3)) {
				j -= 3;
			}
			int o = e * 8;
			this._runs[o] = r[0];
			this._runs[o + 1] = r[1];
			this._runs[o + 2] = r[k];
			this._runs[o + 3] = r[k + 1];
			this._runs[o + 4] = r[j];
			this._runs[o + 5] = r[j + 1];
			this._runs[o + 6] = r[last];
			this._runs[o + 7] = r[last + 1];
		}
	}

	bool onRun(int edge, int end, double x, double y) {
		int o = (edge * 8) + ((end == 1) ? 0 : 4);
		double x0 = this._runs[o];
		double y0 = this._runs[o + 1];
		double dx = this._runs[o + 2] - x0;
		double dy = this._runs[o + 3] - y0;
		double length = (dx * dx) + (dy * dy);
		double t = (length > 0.0) ? math.max(0.0, math.min(1.0, (((x - x0) * dx) + ((y - y0) * dy)) / length)) : 0.0;
		return JsMath.hypot((x - x0) - (t * dx), (y - y0) - (t * dy)) < 0.5;
	}

	double crossAt(int p, int q) {
		double dx = this._bx[p] - this._ax[p];
		double dy = this._by[p] - this._ay[p];
		double d1 = (dx * (this._ay[q] - this._ay[p])) - (dy * (this._ax[q] - this._ax[p]));
		double d2 = (dx * (this._by[q] - this._ay[p])) - (dy * (this._bx[q] - this._ax[p]));
		if ((d1 > 0.0) == (d2 > 0.0)) {
			return double.nan;
		}
		double ex = this._bx[q] - this._ax[q];
		double ey = this._by[q] - this._ay[q];
		double d3 = (ex * (this._ay[p] - this._ay[q])) - (ey * (this._ax[p] - this._ax[q]));
		double d4 = (ex * (this._by[p] - this._ay[q])) - (ey * (this._bx[p] - this._ax[q]));
		if ((d3 > 0.0) == (d4 > 0.0)) {
			return double.nan;
		}
		return d3 / (d3 - d4);
	}

	bool fanned(PeleCompound g, double fan, int p, int q, int v, int pe, int qe, double x, double y) {
		return ((((this._ends[p] & pe) != 0) && ((this._ends[q] & qe) != 0)) || (((x - g.x[v]).abs() < ((g.width[v] / 2.0) + fan)) && ((y - g.y[v]).abs() < ((g.height[v] / 2.0) + fan)))) || (this.onRun(this._owner[p], pe, x, y) && this.onRun(this._owner[q], qe, x, y));
	}

	bool fannedAt(PeleCompound g, double fan, int p, int q, double x, double y) {
		int ep = this._owner[p];
		int eq = this._owner[q];
		if ((g.source[ep] == g.source[eq]) && this.fanned(g, fan, p, q, g.source[ep], 1, 1, x, y)) {
			return true;
		}
		if ((g.source[ep] == g.target[eq]) && this.fanned(g, fan, p, q, g.source[ep], 1, 2, x, y)) {
			return true;
		}
		if ((g.target[ep] == g.source[eq]) && this.fanned(g, fan, p, q, g.target[ep], 2, 1, x, y)) {
			return true;
		}
		return (g.target[ep] == g.target[eq]) && this.fanned(g, fan, p, q, g.target[ep], 2, 2, x, y);
	}

	int countBand(PeleCompound g, int band, double fan) {
		int from = this._bandStart[band];
		int to = this._bandStart[band + 1];
		PeleSort.stableByKey(this._inBand, from, to, this._ax, this._spare);
		int total = 0;
		for (int i = from; i < to; i++) {
			int p = this._inBand[i];
			bool here = this._first[p] == band;
			for (int t = i + 1; t < to; t++) {
				int q = this._inBand[t];
				if (this._ax[q] > this._bx[p]) {
					break;
				}
				if ((((this._high[q] < this._low[p]) || (this._low[q] > this._high[p])) || (this._owner[p] == this._owner[q])) || ((!here) && (this._first[q] != band))) {
					continue;
				}
				double at = this.crossAt(p, q);
				if (at.isNaN) {
					continue;
				}
				double x = this._ax[p] + (at * (this._bx[p] - this._ax[p]));
				double y = this._ay[p] + (at * (this._by[p] - this._ay[p]));
				if (!this.fannedAt(g, fan, p, q, x, y)) {
					total++;
				}
			}
		}
		return total;
	}

	int get size {
		return ((((((((((((this._ax.length + this._ay.length) + this._bx.length) + this._by.length) + this._low.length) + this._high.length) + this._owner.length) + this._ends.length) + this._first.length) + this._bandStart.length) + this._inBand.length) + this._fill.length) + this._spare.length) + this._runs.length;
	}
}
