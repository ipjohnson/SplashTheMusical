// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class PathBounds {

	static ShapeBounds measureRoughDrawable(RoughDrawable drawable) {
		ShapeBounds bounds = ShapeBounds.none;
		List<RoughOpSet> t22126_l = drawable.sets;
		int t22127_n = t22126_l.length;
		for (int t22128_i = 0; t22128_i < t22127_n; t22128_i++) {
			RoughOpSet set = t22126_l[t22128_i];
			{
				double x = 0.0;
				double y = 0.0;
				List<RoughOp> t22129_l = set.ops;
				int t22130_n = t22129_l.length;
				for (int t22131_i = 0; t22131_i < t22130_n; t22131_i++) {
					RoughOp op = t22129_l[t22131_i];
					{
						bounds = (op.kind == 1) ? PathBounds.cubic(bounds, x, y, op.x1, op.y1, op.x2, op.y2, op.x, op.y) : bounds.add(op.x, op.y);
						double t22132_d = op.x;
						double t22133_d = op.y;
						x = t22132_d;
						y = t22133_d;
					}
				}
			}
		}
		return bounds;
	}

	static ShapeBounds measureString(String data) {
		PathBoundsReader reader = PathBoundsReader.ofCharSpan(chars(data), 0, data.length);
		ShapeBounds bounds = ShapeBounds.none;
		double x = 0.0;
		double y = 0.0;
		double startX = 0.0;
		double startY = 0.0;
		Uint16List command = Uint16List(1);
		command[0] = 0;
		while (reader.next(command)) {
			ShapeBounds before = bounds;
			bool relative = CharCategory.isLower(command[0]);
			int t22134_s = InvariantCase.toUpperInvariantChar(command[0]);
			if (t22134_s == 77) {
				x = reader.number() + (relative ? x : 0.0);
				y = reader.number() + (relative ? y : 0.0);
				double t22135_d = x;
				double t22136_d = y;
				startX = t22135_d;
				startY = t22136_d;
				bounds = bounds.add(x, y);
				command[0] = relative ? 108 : 76;
			} else if (t22134_s == 76) {
				x = reader.number() + (relative ? x : 0.0);
				y = reader.number() + (relative ? y : 0.0);
				bounds = bounds.add(x, y);
			} else if (t22134_s == 72) {
				x = reader.number() + (relative ? x : 0.0);
				bounds = bounds.add(x, y);
			} else if (t22134_s == 86) {
				y = reader.number() + (relative ? y : 0.0);
				bounds = bounds.add(x, y);
			} else if (t22134_s == 65) {
				double rx = reader.number();
				double ry = reader.number();
				double rotation = reader.number();
				bool large = reader.number() != 0.0;
				bool sweep = reader.number() != 0.0;
				double endX = reader.number() + (relative ? x : 0.0);
				double endY = reader.number() + (relative ? y : 0.0);
				bounds = PathBounds.arc(bounds, x, y, rx, ry, rotation, large, sweep, endX, endY);
				double t22137_d = endX;
				double t22138_d = endY;
				x = t22137_d;
				y = t22138_d;
			} else if (t22134_s == 67) {
				double c1x = reader.number() + (relative ? x : 0.0);
				double c1y = reader.number() + (relative ? y : 0.0);
				double c2x = reader.number() + (relative ? x : 0.0);
				double c2y = reader.number() + (relative ? y : 0.0);
				double toX = reader.number() + (relative ? x : 0.0);
				double toY = reader.number() + (relative ? y : 0.0);
				bounds = PathBounds.cubic(bounds, x, y, c1x, c1y, c2x, c2y, toX, toY);
				double t22139_d = toX;
				double t22140_d = toY;
				x = t22139_d;
				y = t22140_d;
			} else if (t22134_s == 81) {
				double qx = reader.number() + (relative ? x : 0.0);
				double qy = reader.number() + (relative ? y : 0.0);
				double qToX = reader.number() + (relative ? x : 0.0);
				double qToY = reader.number() + (relative ? y : 0.0);
				bounds = PathBounds.cubic(bounds, x, y, x + (0.6666666666666666 * (qx - x)), y + (0.6666666666666666 * (qy - y)), qToX + (0.6666666666666666 * (qx - qToX)), qToY + (0.6666666666666666 * (qy - qToY)), qToX, qToY);
				double t22141_d = qToX;
				double t22142_d = qToY;
				x = t22141_d;
				y = t22142_d;
			} else if (t22134_s == 90) {
				double t22143_d = startX;
				double t22144_d = startY;
				x = t22143_d;
				y = t22144_d;
			} else {
				throw FormatException("Unsupported path command '${String.fromCharCode(command[0])}' in ${data}");
			}
			if (reader.failed) {
				return before;
			}
		}
		return bounds;
	}

	static ShapeBounds arc(ShapeBounds bounds, double x1, double y1, double rx, double ry, double rotation, bool large, bool sweep, double x2, double y2) {
		bounds = bounds.add(x1, y1).add(x2, y2);
		rx = rx.abs();
		ry = ry.abs();
		if (((rx == 0.0) || (ry == 0.0)) || ((x1 == x2) && (y1 == y2))) {
			return bounds;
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
		double cx = ((cos * cxp) - (sin * cyp)) + ((x1 + x2) / 2.0);
		double cy = ((sin * cxp) + (cos * cyp)) + ((y1 + y2) / 2.0);
		double start = JsMath.atan2((y1p - cyp) / ry, (x1p - cxp) / rx);
		double end = JsMath.atan2(((-y1p) - cyp) / ry, ((-x1p) - cxp) / rx);
		double delta = end - start;
		if (sweep && (delta < 0.0)) {
			delta += 6.283185307179586;
		} else if ((!sweep) && (delta > 0.0)) {
			delta -= 6.283185307179586;
		}
		Float64List extremes_a = Float64List.fromList([JsMath.atan2((-ry) * sin, rx * cos), JsMath.atan2(ry * cos, rx * sin)]);
		int extremes_o = 0;
		int extremes_n = 2;
		Float64List t22145_a = extremes_a;
		int t22146_o = extremes_o;
		int t22147_n = extremes_n;
		for (int t22148_i = 0; t22148_i < t22147_n; t22148_i++) {
			double extreme = t22145_a[t22146_o + t22148_i];
			{
				for (int half = 0; half < 2; half++) {
					double angle = extreme + ((half.toDouble()) * 3.141592653589793);
					double along = (delta >= 0.0) ? PathBounds.wrap(angle - start) : PathBounds.wrap(start - angle);
					if (along <= delta.abs()) {
						double px = (cx + ((rx * cos) * JsMath.cos(angle))) - ((ry * sin) * JsMath.sin(angle));
						double py = (cy + ((rx * sin) * JsMath.cos(angle))) + ((ry * cos) * JsMath.sin(angle));
						bounds = bounds.add(px, py);
					}
				}
			}
		}
		return bounds;
	}

	static ShapeBounds cubic(ShapeBounds bounds, double x0, double y0, double x1, double y1, double x2, double y2, double x3, double y3) {
		bounds = bounds.add(x0, y0).add(x3, y3);
		int turns_n = 4;
		int turns_o = stack.allocF64(turns_n);
		Float64List turns_a = stack.f64;
		final turns_ma = turns_a;
		final turns_mo = turns_o;
		try {
			int count = PathBounds.turns(x0, x1, x2, x3, turns_a, turns_o, turns_n);
			count += PathBounds.turns(y0, y1, y2, y3, turns_a, turns_o + count, turns_n - count);
			Float64List t22149_a = turns_a;
			int t22150_o = turns_o;
			int t22151_n = count;
			for (int t22152_i = 0; t22152_i < t22151_n; t22152_i++) {
				double t = t22149_a[t22150_o + t22152_i];
				{
					double u = 1.0 - t;
					double px = (((((u * u) * u) * x0) + ((((3.0 * u) * u) * t) * x1)) + ((((3.0 * u) * t) * t) * x2)) + (((t * t) * t) * x3);
					double py = (((((u * u) * u) * y0) + ((((3.0 * u) * u) * t) * y1)) + ((((3.0 * u) * t) * t) * y2)) + (((t * t) * t) * y3);
					bounds = bounds.add(px, py);
				}
			}
			return bounds;
		} finally {
			stack.freeF64(turns_ma, turns_mo);
		}
	}

	static int turns(double p0, double p1, double p2, double p3, Float64List turns_a, int turns_o, int turns_n) {
		double a = (((-p0) + (3.0 * p1)) - (3.0 * p2)) + p3;
		double b = 2.0 * ((p0 - (2.0 * p1)) + p2);
		double c = p1 - p0;
		int count = 0;
		if (a.abs() < 1E-12) {
			if (b.abs() > 1E-12) {
				count = PathBounds.keep((-c) / b, turns_a, turns_o, turns_n, count);
			}
			return count;
		}
		double discriminant = (b * b) - ((4.0 * a) * c);
		if (discriminant < 0.0) {
			return 0;
		}
		double root = math.sqrt(discriminant);
		count = PathBounds.keep(((-b) + root) / (2.0 * a), turns_a, turns_o, turns_n, count);
		return PathBounds.keep(((-b) - root) / (2.0 * a), turns_a, turns_o, turns_n, count);
	}

	static int keep(double t, Float64List turns_a, int turns_o, int turns_n, int count) {
		if ((t > 0.0) && (t < 1.0)) {
			turns_a[turns_o + (count++)] = t;
		}
		return count;
	}

	static double wrap(double angle) {
		double wrapped = angle.remainder(6.283185307179586);
		return (wrapped < 0.0) ? (wrapped + 6.283185307179586) : wrapped;
	}
}
