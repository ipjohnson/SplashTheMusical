// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MarkerEnds {
	double startX = 0.0;
	double startY = 0.0;
	double startAngle = 0.0;
	double endX = 0.0;
	double endY = 0.0;
	double endAngle = 0.0;

	MarkerEnds.ofDoubleDoubleDoubleDoubleDoubleDouble(double StartX, double StartY, double StartAngle, double EndX, double EndY, double EndAngle) {
		this.startX = StartX;
		this.startY = StartY;
		this.startAngle = StartAngle;
		this.endX = EndX;
		this.endY = EndY;
		this.endAngle = EndAngle;
	}

	MarkerEnds();

	MarkerEnds._copy(MarkerEnds other) {
		this.startX = other.startX;
		this.startY = other.startY;
		this.startAngle = other.startAngle;
		this.endX = other.endX;
		this.endY = other.endY;
		this.endAngle = other.endAngle;
	}

	MarkerEnds copy() {
		return MarkerEnds._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is MarkerEnds && (this.startX == other.startX || (this.startX.isNaN && other.startX.isNaN)) && (this.startY == other.startY || (this.startY.isNaN && other.startY.isNaN)) && (this.startAngle == other.startAngle || (this.startAngle.isNaN && other.startAngle.isNaN)) && (this.endX == other.endX || (this.endX.isNaN && other.endX.isNaN)) && (this.endY == other.endY || (this.endY.isNaN && other.endY.isNaN)) && (this.endAngle == other.endAngle || (this.endAngle.isNaN && other.endAngle.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.startX, this.startY, this.startAngle, this.endX, this.endY, this.endAngle);

	static MarkerEnds? path(Uint16List data_a, int data_o, int data_n) {
		MarkerEndsReader reader = MarkerEndsReader.ofCharSpan(data_a, data_o, data_n);
		MarkerEndsBuilder ends = MarkerEndsBuilder();
		double x = 0.0;
		double y = 0.0;
		double startX = 0.0;
		double startY = 0.0;
		Uint16List command = Uint16List(1);
		command[0] = 0;
		bool closed = false;
		while (reader.next(command)) {
			bool relative = CharCategory.isLower(command[0]);
			double ox = relative ? x : 0.0;
			double oy = relative ? y : 0.0;
			int t21011_s = InvariantCase.toUpperInvariantChar(command[0]);
			if (t21011_s == 77) {
				double mx = reader.number() + ox;
				double my = reader.number() + oy;
				if (reader.failed) {
					return ends.result(x, y, false);
				}
				double t21012_d = mx;
				double t21013_d = my;
				double t21014_d = mx;
				double t21015_d = my;
				x = t21012_d;
				y = t21013_d;
				startX = t21014_d;
				startY = t21015_d;
				ends.move(x, y);
				command[0] = relative ? 108 : 76;
			} else if (((t21011_s == 76) || (t21011_s == 72)) || (t21011_s == 86)) {
				int upper = InvariantCase.toUpperInvariantChar(command[0]);
				double lx = (upper == 86) ? x : (reader.number() + ox);
				double ly = (upper == 72) ? y : (reader.number() + oy);
				if (reader.failed) {
					return ends.result(x, y, false);
				}
				ends.segment(lx - x, ly - y, lx - x, ly - y);
				double t21016_d = lx;
				double t21017_d = ly;
				x = t21016_d;
				y = t21017_d;
			} else if (t21011_s == 67) {
				double c1x = reader.number() + ox;
				double c1y = reader.number() + oy;
				double c2x = reader.number() + ox;
				double c2y = reader.number() + oy;
				double cx = reader.number() + ox;
				double cy = reader.number() + oy;
				if (reader.failed) {
					return ends.result(x, y, false);
				}
				(double, double) t21018_t = MarkerEnds.first(c1x - x, c1y - y, c2x - x, c2y - y, cx - x, cy - y);
				double sx = t21018_t.$1;
				double sy = t21018_t.$2;
				(double, double) t21019_t = MarkerEnds.first(cx - c2x, cy - c2y, cx - c1x, cy - c1y, cx - x, cy - y);
				double ex = t21019_t.$1;
				double ey = t21019_t.$2;
				ends.segment(sx, sy, ex, ey);
				double t21020_d = cx;
				double t21021_d = cy;
				x = t21020_d;
				y = t21021_d;
			} else if (t21011_s == 81) {
				double qx = reader.number() + ox;
				double qy = reader.number() + oy;
				double qEndX = reader.number() + ox;
				double qEndY = reader.number() + oy;
				if (reader.failed) {
					return ends.result(x, y, false);
				}
				(double, double) t21022_t = MarkerEnds.first(qx - x, qy - y, qEndX - x, qEndY - y, 0.0, 0.0);
				double sx = t21022_t.$1;
				double sy = t21022_t.$2;
				(double, double) t21023_t = MarkerEnds.first(qEndX - qx, qEndY - qy, qEndX - x, qEndY - y, 0.0, 0.0);
				double ex = t21023_t.$1;
				double ey = t21023_t.$2;
				ends.segment(sx, sy, ex, ey);
				double t21024_d = qEndX;
				double t21025_d = qEndY;
				x = t21024_d;
				y = t21025_d;
			} else if (t21011_s == 65) {
				double rx = reader.number();
				double ry = reader.number();
				double rotation = reader.number();
				bool large = reader.number() != 0.0;
				bool sweep = reader.number() != 0.0;
				double ax = reader.number() + ox;
				double ay = reader.number() + oy;
				if (reader.failed) {
					return ends.result(x, y, false);
				}
				(double, double, double, double) t21026_t = MarkerEnds.arcTangents(x, y, rx, ry, rotation, large, sweep, ax, ay);
				double sx = t21026_t.$1;
				double sy = t21026_t.$2;
				double ex = t21026_t.$3;
				double ey = t21026_t.$4;
				ends.segment(sx, sy, ex, ey);
				double t21027_d = ax;
				double t21028_d = ay;
				x = t21027_d;
				y = t21028_d;
			} else if (t21011_s == 90) {
				ends.segment(startX - x, startY - y, startX - x, startY - y);
				double t21029_d = startX;
				double t21030_d = startY;
				x = t21029_d;
				y = t21030_d;
				closed = true;
				continue;
			} else {
				throw FormatException("The attribute output does not place markers on the path command '${String.fromCharCode(command[0])}' in ${String.fromCharCodes(data_a, data_o, data_o + data_n)}");
			}
			closed = false;
		}
		return ends.result(x, y, closed);
	}

	static MarkerEnds line(double x1, double y1, double x2, double y2) {
		MarkerEndsBuilder ends = MarkerEndsBuilder();
		ends.move(x1, y1);
		ends.segment(x2 - x1, y2 - y1, x2 - x1, y2 - y1);
		return ends.result(x2, y2, false)!;
	}

	static MarkerEnds? polyline(Uint16List points_a, int points_o, int points_n) {
		MarkerEndsReader reader = MarkerEndsReader.ofCharSpan(points_a, points_o, points_n);
		MarkerEndsBuilder ends = MarkerEndsBuilder();
		double x = 0.0;
		double y = 0.0;
		bool first = true;
		while (reader.more()) {
			double px = reader.number();
			double py = reader.number();
			if (reader.failed) {
				break;
			}
			if (first) {
				ends.move(px, py);
				first = false;
			} else {
				ends.segment(px - x, py - y, px - x, py - y);
			}
			double t21031_d = px;
			double t21032_d = py;
			x = t21031_d;
			y = t21032_d;
		}
		return ends.result(x, y, false);
	}

	static (double, double) first(double ax, double ay, double bx, double by, double cx, double cy) {
		return ((ax != 0.0) || (ay != 0.0)) ? (ax, ay) : (((bx != 0.0) || (by != 0.0)) ? (bx, by) : (cx, cy));
	}

	static (double, double, double, double) arcTangents(double x1, double y1, double rx, double ry, double rotation, bool large, bool sweep, double x2, double y2) {
		rx = rx.abs();
		ry = ry.abs();
		if ((x1 == x2) && (y1 == y2)) {
			return (0.0, 0.0, 0.0, 0.0);
		}
		if ((rx == 0.0) || (ry == 0.0)) {
			return (x2 - x1, y2 - y1, x2 - x1, y2 - y1);
		}
		double phi = (rotation * 3.141592653589793) / 180.0;
		double cos = JsMath.cos(phi);
		double sin = JsMath.sin(phi);
		double dx = (x1 - x2) / 2.0;
		double dy = (y1 - y2) / 2.0;
		double x1p = (cos * dx) + (sin * dy);
		double y1p = ((-sin) * dx) + (cos * dy);
		double lambda = ((x1p * x1p) / (rx * rx)) + ((y1p * y1p) / (ry * ry));
		if (lambda > 1.0) {
			rx *= math.sqrt(lambda);
			ry *= math.sqrt(lambda);
		}
		double numerator = ((((rx * rx) * ry) * ry) - (((rx * rx) * y1p) * y1p)) - (((ry * ry) * x1p) * x1p);
		double denominator = (((rx * rx) * y1p) * y1p) + (((ry * ry) * x1p) * x1p);
		double coefficient = math.sqrt(math.max(0.0, numerator / denominator)) * (((large == sweep) ? (-1) : 1).toDouble());
		double cxp = ((coefficient * rx) * y1p) / ry;
		double cyp = (((-coefficient) * ry) * x1p) / rx;
		double start = JsMath.atan2((y1p - cyp) / ry, (x1p - cxp) / rx);
		double end = JsMath.atan2(((-y1p) - cyp) / ry, ((-x1p) - cxp) / rx);
		int direction = sweep ? 1 : (-1);
		(double, double) tangent(double angle) => ((direction.toDouble()) * ((((-rx) * cos) * JsMath.sin(angle)) - ((ry * sin) * JsMath.cos(angle))), (direction.toDouble()) * ((((-rx) * sin) * JsMath.sin(angle)) + ((ry * cos) * JsMath.cos(angle))));
		(double, double) t21036_t = tangent(start);
		double sx = t21036_t.$1;
		double sy = t21036_t.$2;
		(double, double) t21037_t = tangent(end);
		double ex = t21037_t.$1;
		double ey = t21037_t.$2;
		return (sx, sy, ex, ey);
	}

	static double degrees(double x, double y) {
		return ((x == 0.0) && (y == 0.0)) ? 0.0 : ((JsMath.atan2(y, x) * 180.0) / 3.141592653589793);
	}
}
