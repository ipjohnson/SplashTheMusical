// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class CynefinBoundaries {

	static double seededRandom(double seed) {
		int t = CynefinBoundaries.toInt32(seed + 1831565813.0);
		t = ((t ^ (((t.toUnsigned(32)) >> 15).toSigned(32))) * (t | 1)).toSigned(32);
		t ^= (t + (((t ^ (((t.toUnsigned(32)) >> 7).toSigned(32))) * (t | 61)).toSigned(32))).toSigned(32);
		return (((t ^ (((t.toUnsigned(32)) >> 14).toSigned(32))).toUnsigned(32)).toDouble()) / 4294967296.0;
	}

	static int hashString(String text) {
		int hash = 0;
		String t8409_l = text;
		int t8410_n = t8409_l.length;
		for (int t8411_i = 0; t8411_i < t8410_n; t8411_i++) {
			int c = t8409_l.codeUnitAt(t8411_i);
			{
				hash = (((((hash << 5).toSigned(32)) - hash).toSigned(32)) + c).toSigned(32);
			}
		}
		return hash;
	}

	static double resolveSeed(double? configured, String svgId) {
		return (((configured != null) && configured!.isFinite) && (configured! != 0.0)) ? configured! : (CynefinBoundaries.hashString(svgId).toDouble());
	}

	static CynefinCurve foldPath(double width, double height, double seed, double? amplitudeOverride) {
		double cx = width / 2.0;
		double amplitude = amplitudeOverride ?? (width * 0.015);
		double segHeight = height / 7.0;
		List<(double, double)?> t8412_a = List<(double, double)?>.filled(8, null);
		List<(double, double)?> points_a = t8412_a;
		int points_o = 0;
		int points_n = t8412_a.length;
		for (int i = 0; i <= 7; i++) {
			double jitter = ((CynefinBoundaries.seededRandom(seed + ((i * 17).toDouble())) * amplitude) * 2.0) - amplitude;
			points_a[points_o + i] = (cx + jitter, (i.toDouble()) * segHeight);
		}
		Float64List values = Float64List(44);
		values[0] = points_a[points_o]!.$1;
		values[1] = points_a[points_o]!.$2;
		for (int i = 0; i < 7; i++) {
			(double, double) t8413_t = points_a[points_o + i]!;
			double p0_1 = t8413_t.$1;
			double p0_2 = t8413_t.$2;
			(double, double) t8414_t = points_a[points_o + (i + 1)]!;
			double p1_1 = t8414_t.$1;
			double p1_2 = t8414_t.$2;
			double midY = (p0_2 + p1_2) / 2.0;
			int dir = ((i.remainder(2)) == 0) ? 1 : (-1);
			double offset = ((amplitude * 1.5) * (dir.toDouble())) * CynefinBoundaries.seededRandom((seed + ((i * 31).toDouble())) + 7.0);
			CynefinBoundaries.segment(values, i, p0_1 + offset, midY, p1_1 - offset, midY, p1_1, p1_2);
		}
		return CynefinCurve.ofDoubleArray(values);
	}

	static CynefinCurve horizontalBoundary(double width, double height, double seed, double? amplitudeOverride) {
		double cy = height / 2.0;
		double amplitude = amplitudeOverride ?? (height * 0.015);
		double segWidth = width / 7.0;
		List<(double, double)?> t8415_a = List<(double, double)?>.filled(8, null);
		List<(double, double)?> points_a = t8415_a;
		int points_o = 0;
		int points_n = t8415_a.length;
		for (int i = 0; i <= 7; i++) {
			double jitter = ((CynefinBoundaries.seededRandom(seed + ((i * 23).toDouble())) * amplitude) * 2.0) - amplitude;
			points_a[points_o + i] = ((i.toDouble()) * segWidth, cy + jitter);
		}
		Float64List values = Float64List(44);
		values[0] = points_a[points_o]!.$1;
		values[1] = points_a[points_o]!.$2;
		for (int i = 0; i < 7; i++) {
			(double, double) t8416_t = points_a[points_o + i]!;
			double p0_1 = t8416_t.$1;
			double p0_2 = t8416_t.$2;
			(double, double) t8417_t = points_a[points_o + (i + 1)]!;
			double p1_1 = t8417_t.$1;
			double p1_2 = t8417_t.$2;
			double midX = (p0_1 + p1_1) / 2.0;
			int dir = ((i.remainder(2)) == 0) ? 1 : (-1);
			double offset = ((amplitude * 1.5) * (dir.toDouble())) * CynefinBoundaries.seededRandom((seed + ((i * 37).toDouble())) + 11.0);
			CynefinBoundaries.segment(values, i, midX, p0_2 + offset, midX, p1_2 - offset, p1_1, p1_2);
		}
		return CynefinCurve.ofDoubleArray(values);
	}

	static CynefinCurve cliffPath(double width, double height) {
		double cx = width / 2.0;
		double topY = height * 0.5;
		double bottomY = height;
		double amplitude = width * 0.03;
		return CynefinCurve.ofDoubleArray(Float64List.fromList([cx, topY, cx + amplitude, topY + ((bottomY - topY) * 0.2), cx - (amplitude * 1.5), topY + ((bottomY - topY) * 0.55), cx + (amplitude * 0.5), topY + ((bottomY - topY) * 0.75), cx - amplitude, topY + ((bottomY - topY) * 0.85), cx + (amplitude * 0.3), topY + ((bottomY - topY) * 0.95), cx, bottomY]));
	}

	static void segment(Float64List values, int i, double cp1X, double cp1Y, double cp2X, double cp2Y, double x, double y) {
		int at = 2 + (i * 6);
		values[at] = cp1X;
		values[at + 1] = cp1Y;
		values[at + 2] = cp2X;
		values[at + 3] = cp2Y;
		values[at + 4] = x;
		values[at + 5] = y;
	}

	static int toInt32(double value) {
		if (!value.isFinite) {
			return 0;
		}
		double modulo = value.truncateToDouble().remainder(4294967296.0);
		if (modulo < 0.0) {
			modulo += 4294967296.0;
		}
		return (modulo.toInt()).toSigned(32);
	}
}
