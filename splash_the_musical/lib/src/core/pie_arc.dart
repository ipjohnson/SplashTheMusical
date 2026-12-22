// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class PieArc {
	static const double ArcEpsilon = 1E-12;
	static const double PathEpsilon = 1E-06;
	static const double HalfPi = 1.5707963267948966;
	static const double Tau = 6.283185307179586;

	static List<PieAngles?> pie(List<double> values) {
		double sum = 0.0;
		List<double> t13364_l = values;
		int t13365_n = t13364_l.length;
		for (int t13366_i = 0; t13366_i < t13365_n; t13366_i++) {
			double value = t13364_l[t13366_i];
			{
				if (value > 0.0) {
					sum += value;
				}
			}
		}
		double k = (sum != 0.0) ? (6.283185307179586 / sum) : 0.0;
		List<PieAngles?> arcs = List<PieAngles?>.filled(values.length, null);
		double a0 = 0.0;
		for (int i = 0; i < values.length; i++) {
			double v = values[i];
			double a1 = a0 + ((v > 0.0) ? (v * k) : 0.0);
			arcs[i] = PieAngles.ofDoubleDouble(a0, a1);
			a0 = a1;
		}
		return arcs;
	}

	static String path(double innerRadius, double outerRadius, PieAngles angles) {
		PieArcD3Path path = PieArcD3Path.ofStringBuilder(StringBuffer());
		double r0 = innerRadius;
		double r1 = outerRadius;
		double a0 = angles.startAngle - 1.5707963267948966;
		double a1 = angles.endAngle - 1.5707963267948966;
		double da = (a1 - a0).abs();
		bool cw = a1 > a0;
		if (r1 < r0) {
			double t13367_d = r1;
			double t13368_d = r0;
			r0 = t13367_d;
			r1 = t13368_d;
		}
		if (!(r1 > 1E-12)) {
			path.moveTo(0.0, 0.0);
		} else if (da > 6.283185307178586) {
			path.moveTo(r1 * JsMath.cos(a0), r1 * JsMath.sin(a0));
			path.arc(r1, a0, a1, !cw);
			if (r0 > 1E-12) {
				path.moveTo(r0 * JsMath.cos(a1), r0 * JsMath.sin(a1));
				path.arc(r0, a1, a0, cw);
			}
		} else {
			double x01 = r1 * JsMath.cos(a0);
			double y01 = r1 * JsMath.sin(a0);
			double x10 = r0 * JsMath.cos(a1);
			double y10 = r0 * JsMath.sin(a1);
			path.moveTo(x01, y01);
			if (da > 1E-12) {
				path.arc(r1, a0, a1, !cw);
			}
			if ((!(r0 > 1E-12)) || (!(da > 1E-12))) {
				path.lineTo(x10, y10);
			} else {
				path.arc(r0, a1, a0, cw);
			}
		}
		path.closePath();
		return path.text.toString();
	}

	static (double, double) centroid(double innerRadius, double outerRadius, PieAngles angles) {
		double r = (innerRadius + outerRadius) / 2.0;
		double a = ((angles.startAngle + angles.endAngle) / 2.0) - 1.5707963267948966;
		return (JsMath.cos(a) * r, JsMath.sin(a) * r);
	}

	static (double, double, double, double) bounds(double innerRadius, double outerRadius, PieAngles angles) {
		double r0 = math.min(innerRadius, outerRadius);
		double r1 = math.max(innerRadius, outerRadius);
		double start = math.min(angles.startAngle, angles.endAngle);
		double end = math.max(angles.startAngle, angles.endAngle);
		if ((end - start) > 6.283185307178586) {
			return (-r1, -r1, r1, r1);
		}
		double minX = double.infinity;
		double minY = double.infinity;
		double maxX = double.negativeInfinity;
		double maxY = double.negativeInfinity;
		void add(double x, double y) {
			minX = math.min(minX, x);
			minY = math.min(minY, y);
			maxX = math.max(maxX, x);
			maxY = math.max(maxY, y);
		}
		void addAt(double radius, double angle) => add(radius * JsMath.sin(angle), (-radius) * JsMath.cos(angle));
		addAt(r1, start);
		addAt(r1, end);
		if (r0 > 1E-12) {
			addAt(r0, start);
			addAt(r0, end);
		} else {
			add(0.0, 0.0);
		}
		for (double quarter = (start / 1.5707963267948966).ceilToDouble() * 1.5707963267948966; quarter < end; quarter += 1.5707963267948966) {
			addAt(r1, quarter);
		}
		return (minX, minY, maxX, maxY);
	}
}
