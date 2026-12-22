// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class CurveWriter {

	static String toString_(int curve, List<PathPoint?> points_a, int points_o, int points_n) {
		StringBuffer text = StringBuffer();
		CurveWriter.write(curve, points_a, points_o, points_n, text);
		return text.toString();
	}

	static void write(int curve, List<PathPoint?> points_a, int points_o, int points_n, StringBuffer text) {
		if (curve == 12) {
			RoundedPath.write(points_a, points_o, points_n, 5.0, text);
			return;
		}
		PathWriter path = PathWriter.ofStringBuilderNullableInt(text, 3);
		if (curve == 0) {
			CurveWriter.run<CurveWriterBasis>(CurveWriterBasis(), points_a, points_o, points_n, path);
		} else if (curve == 1) {
			CurveWriter.run<CurveWriterBump>(CurveWriterBump.ofBool(true), points_a, points_o, points_n, path);
		} else if (curve == 2) {
			CurveWriter.run<CurveWriterBump>(CurveWriterBump.ofBool(false), points_a, points_o, points_n, path);
		} else if (curve == 3) {
			CurveWriter.run<CurveWriterCardinal>(CurveWriterCardinal(), points_a, points_o, points_n, path);
		} else if (curve == 4) {
			CurveWriter.run<CurveWriterCatmullRom>(CurveWriterCatmullRom(), points_a, points_o, points_n, path);
		} else if (curve == 5) {
			CurveWriter.run<CurveWriterLinear>(CurveWriterLinear(), points_a, points_o, points_n, path);
		} else if (curve == 6) {
			CurveWriter.run<CurveWriterMonotone>(CurveWriterMonotone.ofBool(false), points_a, points_o, points_n, path);
		} else if (curve == 7) {
			CurveWriter.run<CurveWriterMonotone>(CurveWriterMonotone.ofBool(true), points_a, points_o, points_n, path);
		} else if (curve == 8) {
			CurveWriter.natural(points_a, points_o, points_n, path);
		} else if (curve == 9) {
			CurveWriter.run<CurveWriterStep>(CurveWriterStep.ofDouble(0.5), points_a, points_o, points_n, path);
		} else if (curve == 10) {
			CurveWriter.run<CurveWriterStep>(CurveWriterStep.ofDouble(1.0), points_a, points_o, points_n, path);
		} else if (curve == 11) {
			CurveWriter.run<CurveWriterStep>(CurveWriterStep.ofDouble(0.0), points_a, points_o, points_n, path);
		} else {
			throw ArgumentError("ArgumentOutOfRangeException: curve");
		}
	}

	static void run<TCurve extends CurveWriterICurve>(TCurve curve, List<PathPoint?> points_a, int points_o, int points_n, PathWriter path) {
		if (points_n == 0) {
			return;
		}
		curve.lineStart();
		List<PathPoint?> t1184_a = points_a;
		int t1185_o = points_o;
		int t1186_n = points_n;
		for (int t1187_i = 0; t1187_i < t1186_n; t1187_i++) {
			PathPoint point = t1184_a[t1185_o + t1187_i]!;
			{
				curve.point(path, point.x, point.y);
			}
		}
		curve.lineEnd(path);
	}

	static bool truthy(double value) {
		return (value != 0.0) && (!value.isNaN);
	}

	static void natural(List<PathPoint?> points_a, int points_o, int points_n, PathWriter path) {
		int n = points_n;
		if (n == 0) {
			return;
		}
		path.moveTo(points_a[points_o]!.x, points_a[points_o]!.y);
		if (n == 2) {
			path.lineTo(points_a[points_o + 1]!.x, points_a[points_o + 1]!.y);
		} else if (n > 2) {
			Float64List x = Float64List(n);
			Float64List y = Float64List(n);
			for (int i = 0; i < n; i++) {
				x[i] = points_a[points_o + i]!.x;
				y[i] = points_a[points_o + i]!.y;
			}
			(Float64List, Float64List) t1188_t = CurveWriter.controlPoints(x);
			Float64List? ax = t1188_t.$1;
			Float64List? bx = t1188_t.$2;
			(Float64List, Float64List) t1189_t = CurveWriter.controlPoints(y);
			Float64List? ay = t1189_t.$1;
			Float64List? by = t1189_t.$2;
			for (int i0 = 0, i1 = 1; i1 < n; ++i0, ++i1) {
				path.bezierCurveTo(ax![i0], ay![i0], bx![i0], by![i0], x[i1], y[i1]);
			}
		}
		if (n == 1) {
			path.closePath();
		}
	}

	static (Float64List, Float64List) controlPoints(Float64List x) {
		int n = x.length - 1;
		Float64List a = Float64List(n);
		Float64List b = Float64List(n);
		Float64List r = Float64List(n);
		a[0] = 0.0;
		b[0] = 2.0;
		r[0] = x[0] + (2.0 * x[1]);
		for (int i = 1; i < (n - 1); ++i) {
			a[i] = 1.0;
			b[i] = 4.0;
			r[i] = (4.0 * x[i]) + (2.0 * x[i + 1]);
		}
		a[n - 1] = 2.0;
		b[n - 1] = 7.0;
		r[n - 1] = (8.0 * x[n - 1]) + x[n];
		for (int i = 1; i < n; ++i) {
			double m = a[i] / b[i - 1];
			b[i] -= m;
			r[i] -= m * r[i - 1];
		}
		a[n - 1] = r[n - 1] / b[n - 1];
		for (int i = n - 2; i >= 0; --i) {
			a[i] = (r[i] - a[i + 1]) / b[i];
		}
		b[n - 1] = (x[n] + a[n - 1]) / 2.0;
		for (int i = 0; i < (n - 1); ++i) {
			b[i] = (2.0 * x[i + 1]) - a[i + 1];
		}
		return (a, b);
	}
}
