// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class PathSampler {
	static const int Pieces = 256;
	final List<PathPoint> _points = <PathPoint>[];
	final List<double> _lengths = <double>[];
	final List<bool> _drawn = <bool>[];
	int _at = 0;

	PathSampler() {
	}

	double get totalLength {
		return (this._lengths.length == 0) ? 0.0 : this._lengths[this._lengths.length - 1];
	}

	static PathSampler? read(String data) {
		if (data == null) {
			throw ArgumentError("ArgumentNullException: data");
		}
		PathSampler sampler = PathSampler();
		return sampler.parse(data) ? sampler : null;
	}

	PathPoint? pointAtLength(double distance) {
		if (this._points.length == 0) {
			return null;
		}
		if (!(distance > 0.0)) {
			return this._points[0];
		}
		for (int i = 1; i < this._points.length; i++) {
			if ((!this._drawn[i]) || (this._lengths[i] < distance)) {
				continue;
			}
			double span = this._lengths[i] - this._lengths[i - 1];
			double t = (span > 0.0) ? ((distance - this._lengths[i - 1]) / span) : 1.0;
			PathPoint a = this._points[i - 1];
			PathPoint b = this._points[i];
			return PathPoint.ofDoubleDouble(a.x + ((b.x - a.x) * t), a.y + ((b.y - a.y) * t));
		}
		return this._points[this._points.length - 1];
	}

	PathBox? bounds() {
		if (this._points.length == 0) {
			return null;
		}
		double minX = double.infinity;
		double minY = double.infinity;
		double maxX = double.negativeInfinity;
		double maxY = double.negativeInfinity;
		List<PathPoint> t1243_l = this._points;
		int t1244_n = t1243_l.length;
		for (int t1245_i = 0; t1245_i < t1244_n; t1245_i++) {
			PathPoint point = t1243_l[t1245_i];
			{
				minX = math.min(minX, point.x);
				minY = math.min(minY, point.y);
				maxX = math.max(maxX, point.x);
				maxY = math.max(maxY, point.y);
			}
		}
		return PathBox.ofDoubleDoubleDoubleDouble(minX, minY, maxX, maxY);
	}

	void add(PathPoint point, bool drawn) {
		double length = (this._lengths.length == 0) ? 0.0 : this._lengths[this._lengths.length - 1];
		if (drawn && (this._points.length > 0)) {
			length += math.sqrt(((point.x - this._points[this._points.length - 1].x) * (point.x - this._points[this._points.length - 1].x)) + ((point.y - this._points[this._points.length - 1].y) * (point.y - this._points[this._points.length - 1].y)));
		}
		this._points.add(point);
		this._lengths.add(length);
		this._drawn.add(drawn && (this._points.length > 1));
	}

	bool parse(String data) {
		this._at = 0;
		int command = 0;
		PathPoint current = PathPoint.ofDoubleDouble(0.0, 0.0);
		PathPoint start = current;
		Uint16List span_a = chars(data);
		int span_o = 0;
		int span_n = span_a.length;
		while (true) {
			this.skipSeparators(span_a, span_o, span_n);
			if (this._at >= span_n) {
				return true;
			}
			if (CharIsAscii.isAsciiLetter(span_a[span_o + this._at])) {
				command = span_a[span_o + (this._at++)];
			} else {
				int t1246_p;
				if ((((t1246_p = command) == 0) || (t1246_p == 90)) || (t1246_p == 122)) {
					return false;
				}
			}
			int t1247_p = 0;
			if ((this._points.length == 0) && (!(((t1247_p = command) == 77) || (t1247_p == 109)))) {
				return false;
			}
			bool relative = CharIsAscii.isAsciiLetterLower(command);
			PathPoint origin = relative ? current : (PathPoint.ofDoubleDouble(0.0, 0.0));
			int t1248_s = InvariantCase.toUpperInvariantChar(command);
			if (t1248_s == 77) {
				List<PathPoint?> to = List<PathPoint?>.filled(1, null);
				if (!this.pair(span_a, span_o, span_n, origin, to)) {
					return false;
				}
				this.add(to[0]!, false);
				current = start = to[0]!;
				command = relative ? 108 : 76;
			} else if (t1248_s == 76) {
				List<PathPoint?> to = List<PathPoint?>.filled(1, null);
				if (!this.pair(span_a, span_o, span_n, origin, to)) {
					return false;
				}
				this.add(to[0]!, true);
				current = to[0]!;
			} else if (t1248_s == 72) {
				Float64List x = Float64List(1);
				if (!this.number(span_a, span_o, span_n, x)) {
					return false;
				}
				current = PathPoint.ofDoubleDouble(x[0] + origin.x, current.y);
				this.add(current, true);
			} else if (t1248_s == 86) {
				Float64List y = Float64List(1);
				if (!this.number(span_a, span_o, span_n, y)) {
					return false;
				}
				current = PathPoint.ofDoubleDouble(current.x, y[0] + origin.y);
				this.add(current, true);
			} else if (t1248_s == 67) {
				List<PathPoint?> c1 = List<PathPoint?>.filled(1, null);
				List<PathPoint?> c2 = List<PathPoint?>.filled(1, null);
				List<PathPoint?> to = List<PathPoint?>.filled(1, null);
				if (((!this.pair(span_a, span_o, span_n, origin, c1)) || (!this.pair(span_a, span_o, span_n, origin, c2))) || (!this.pair(span_a, span_o, span_n, origin, to))) {
					return false;
				}
				PathPoint from = current;
				for (int i = 1; i <= 256; i++) {
					double t = (i.toDouble()) / 256.0;
					double u = 1.0 - t;
					this.add(PathPoint.ofDoubleDouble((((((u * u) * u) * from.x) + ((((3.0 * u) * u) * t) * c1[0]!.x)) + ((((3.0 * u) * t) * t) * c2[0]!.x)) + (((t * t) * t) * to[0]!.x), (((((u * u) * u) * from.y) + ((((3.0 * u) * u) * t) * c1[0]!.y)) + ((((3.0 * u) * t) * t) * c2[0]!.y)) + (((t * t) * t) * to[0]!.y)), true);
				}
				current = to[0]!;
			} else if (t1248_s == 81) {
				List<PathPoint?> c = List<PathPoint?>.filled(1, null);
				List<PathPoint?> to = List<PathPoint?>.filled(1, null);
				if ((!this.pair(span_a, span_o, span_n, origin, c)) || (!this.pair(span_a, span_o, span_n, origin, to))) {
					return false;
				}
				PathPoint from = current;
				for (int i = 1; i <= 256; i++) {
					double t = (i.toDouble()) / 256.0;
					double u = 1.0 - t;
					this.add(PathPoint.ofDoubleDouble((((u * u) * from.x) + (((2.0 * u) * t) * c[0]!.x)) + ((t * t) * to[0]!.x), (((u * u) * from.y) + (((2.0 * u) * t) * c[0]!.y)) + ((t * t) * to[0]!.y)), true);
				}
				current = to[0]!;
			} else if (t1248_s == 65) {
				Float64List rx = Float64List(1);
				Float64List ry = Float64List(1);
				Float64List rotation = Float64List(1);
				List<bool> large = List<bool>.filled(1, false);
				List<bool> sweep = List<bool>.filled(1, false);
				List<PathPoint?> to = List<PathPoint?>.filled(1, null);
				if ((((((!this.number(span_a, span_o, span_n, rx)) || (!this.number(span_a, span_o, span_n, ry))) || (!this.number(span_a, span_o, span_n, rotation))) || (!this.flag(span_a, span_o, span_n, large))) || (!this.flag(span_a, span_o, span_n, sweep))) || (!this.pair(span_a, span_o, span_n, origin, to))) {
					return false;
				}
				this.arc(current, to[0]!, rx[0].abs(), ry[0].abs(), rotation[0], large[0], sweep[0]);
				current = to[0]!;
			} else if (t1248_s == 90) {
				this.add(start, true);
				current = start;
			} else {
				return false;
			}
		}
	}

	void arc(PathPoint from, PathPoint to, double rx, double ry, double rotation, bool large, bool sweep) {
		if (((rx == 0.0) || (ry == 0.0)) || ((from.x == to.x) && (from.y == to.y))) {
			this.add(to, true);
			return;
		}
		double phi = (rotation * 3.141592653589793) / 180.0;
		double cos = JsMath.cos(phi);
		double sin = JsMath.sin(phi);
		double dx = (from.x - to.x) / 2.0;
		double dy = (from.y - to.y) / 2.0;
		double x1 = (cos * dx) + (sin * dy);
		double y1 = ((-sin) * dx) + (cos * dy);
		double lambda = ((x1 * x1) / (rx * rx)) + ((y1 * y1) / (ry * ry));
		if (lambda > 1.0) {
			rx *= math.sqrt(lambda);
			ry *= math.sqrt(lambda);
		}
		double numerator = ((((rx * rx) * ry) * ry) - (((rx * rx) * y1) * y1)) - (((ry * ry) * x1) * x1);
		double denominator = (((rx * rx) * y1) * y1) + (((ry * ry) * x1) * x1);
		double factor = math.sqrt(math.max(0.0, numerator / denominator)) * (((large == sweep) ? (-1) : 1).toDouble());
		double cx1 = ((factor * rx) * y1) / ry;
		double cy1 = (((-factor) * ry) * x1) / rx;
		double cx = ((cos * cx1) - (sin * cy1)) + ((from.x + to.x) / 2.0);
		double cy = ((sin * cx1) + (cos * cy1)) + ((from.y + to.y) / 2.0);
		double theta = JsMath.atan2((y1 - cy1) / ry, (x1 - cx1) / rx);
		double end = JsMath.atan2(((-y1) - cy1) / ry, ((-x1) - cx1) / rx);
		double delta = end - theta;
		if (sweep && (delta < 0.0)) {
			delta += 6.283185307179586;
		} else if ((!sweep) && (delta > 0.0)) {
			delta -= 6.283185307179586;
		}
		int offsetCos_n = 16;
		int offsetCos_o = stack.allocF64(offsetCos_n);
		Float64List offsetCos_a = stack.f64;
		final offsetCos_ma = offsetCos_a;
		final offsetCos_mo = offsetCos_o;
		try {
			int offsetSin_n = 16;
			int offsetSin_o = stack.allocF64(offsetSin_n);
			Float64List offsetSin_a = stack.f64;
			final offsetSin_ma = offsetSin_a;
			final offsetSin_mo = offsetSin_o;
			try {
				for (int b = 0; b < 16; b++) {
					double offset = (delta * (b.toDouble())) / 256.0;
					offsetCos_a[offsetCos_o + b] = JsMath.cos(offset);
					offsetSin_a[offsetSin_o + b] = JsMath.sin(offset);
				}
				for (int a = 0; a < 16; a++) {
					double anchor = theta + ((delta * (a.toDouble())) / 16.0);
					double anchorCos = JsMath.cos(anchor);
					double anchorSin = JsMath.sin(anchor);
					for (int b = (a == 0) ? 1 : 0; b < 16; b++) {
						double ex = rx * ((anchorCos * offsetCos_a[offsetCos_o + b]) - (anchorSin * offsetSin_a[offsetSin_o + b]));
						double ey = ry * ((anchorSin * offsetCos_a[offsetCos_o + b]) + (anchorCos * offsetSin_a[offsetSin_o + b]));
						this.add(PathPoint.ofDoubleDouble(((cos * ex) - (sin * ey)) + cx, ((sin * ex) + (cos * ey)) + cy), true);
					}
				}
				this.add(to, true);
			} finally {
				stack.freeF64(offsetSin_ma, offsetSin_mo);
			}
		} finally {
			stack.freeF64(offsetCos_ma, offsetCos_mo);
		}
	}

	void skipSeparators(Uint16List span_a, int span_o, int span_n) {
		while ((this._at < span_n) && ((span_a[span_o + this._at] == 44) || CharIsWhiteSpace.isWhiteSpace(span_a[span_o + this._at]))) {
			this._at++;
		}
	}

	bool pair(Uint16List span_a, int span_o, int span_n, PathPoint origin, List<PathPoint?> point) {
		point[0] = PathPoint.ofDoubleDouble(0.0, 0.0);
		Float64List x = Float64List(1);
		Float64List y = Float64List(1);
		if ((!this.number(span_a, span_o, span_n, x)) || (!this.number(span_a, span_o, span_n, y))) {
			return false;
		}
		point[0] = PathPoint.ofDoubleDouble(x[0] + origin.x, y[0] + origin.y);
		return true;
	}

	bool flag(Uint16List span_a, int span_o, int span_n, List<bool> flag) {
		this.skipSeparators(span_a, span_o, span_n);
		flag[0] = false;
		int t1250_p = 0;
		if ((this._at >= span_n) || (!(((t1250_p = span_a[span_o + this._at]) == 48) || (t1250_p == 49)))) {
			return false;
		}
		flag[0] = span_a[span_o + (this._at++)] == 49;
		return true;
	}

	bool number(Uint16List span_a, int span_o, int span_n, Float64List value) {
		this.skipSeparators(span_a, span_o, span_n);
		int begin = this._at;
		int t1251_p = 0;
		if ((this._at < span_n) && (((t1251_p = span_a[span_o + this._at]) == 43) || (t1251_p == 45))) {
			this._at++;
		}
		bool dot = false;
		while ((this._at < span_n) && (CharIsAscii.isAsciiDigit(span_a[span_o + this._at]) || ((span_a[span_o + this._at] == 46) && (!dot)))) {
			dot |= span_a[span_o + this._at] == 46;
			this._at++;
		}
		int t1252_p = 0;
		int t1253_p = 0;
		if ((((this._at < span_n) && (((t1252_p = span_a[span_o + this._at]) == 101) || (t1252_p == 69))) && ((this._at + 1) < span_n)) && (CharIsAscii.isAsciiDigit(span_a[span_o + (this._at + 1)]) || (((((t1253_p = span_a[span_o + (this._at + 1)]) == 43) || (t1253_p == 45)) && ((this._at + 2) < span_n)) && CharIsAscii.isAsciiDigit(span_a[span_o + (this._at + 2)])))) {
			this._at += 2;
			while ((this._at < span_n) && CharIsAscii.isAsciiDigit(span_a[span_o + this._at])) {
				this._at++;
			}
		}
		return doubleTryParseSpan(span_a, span_o + begin, this._at - begin, 167, value);
	}
}
