// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class PointsOnPath {

	static List<List<RoughPoint>> runStringDoubleDoubleBool(String path, double tolerance, double distance, bool nodeMath) {
		return PointsOnPath.runListDoubleDouble(PathData.normalize(PathData.absolutize(PathData.parse(path)), nodeMath), tolerance, distance);
	}

	static List<List<RoughPoint>> runListDoubleDouble(List<PathSegment> normalized, double tolerance, double distance) {
		List<List<RoughPoint>> sets = <List<RoughPoint>>[];
		List<RoughPoint> currentPoints = <RoughPoint>[];
		RoughPoint start = RoughPoint.ofDoubleDouble(0.0, 0.0);
		List<RoughPoint> pendingCurve = <RoughPoint>[];
		List<PathSegment> t1334_l = normalized;
		int t1335_n = t1334_l.length;
		for (int t1336_i = 0; t1336_i < t1335_n; t1336_i++) {
			PathSegment t1337_e = t1334_l[t1336_i];
			int key = t1337_e.key;
			Float64List? data = t1337_e.data;
			{
				if (key == 77) {
					currentPoints = PointsOnPath.appendPendingPoints(sets, currentPoints, pendingCurve, tolerance);
					start = RoughPoint.ofDoubleDouble(data![0], data![1]);
					currentPoints.add(start);
				} else if (key == 76) {
					PointsOnPath.appendPendingCurve(currentPoints, pendingCurve, tolerance);
					currentPoints.add(RoughPoint.ofDoubleDouble(data![0], data![1]));
				} else if (key == 67) {
					if (pendingCurve.length == 0) {
						pendingCurve.add((currentPoints.length > 0) ? currentPoints[currentPoints.length - 1] : start);
					}
					pendingCurve.add(RoughPoint.ofDoubleDouble(data![0], data![1]));
					pendingCurve.add(RoughPoint.ofDoubleDouble(data![2], data![3]));
					pendingCurve.add(RoughPoint.ofDoubleDouble(data![4], data![5]));
				} else if (key == 90) {
					PointsOnPath.appendPendingCurve(currentPoints, pendingCurve, tolerance);
					currentPoints.add(start);
				}
			}
		}
		PointsOnPath.appendPendingPoints(sets, currentPoints, pendingCurve, tolerance);
		if ((distance == 0.0) || distance.isNaN) {
			return sets;
		}
		List<List<RoughPoint>> output = <List<RoughPoint>>[];
		List<List<RoughPoint>> t1338_l = sets;
		int t1339_n = t1338_l.length;
		for (int t1340_i = 0; t1340_i < t1339_n; t1340_i++) {
			List<RoughPoint> set = t1338_l[t1340_i];
			{
				List<RoughPoint> simplifiedSet = PointsOnCurve.simplify(set, distance);
				if (simplifiedSet.length > 0) {
					output.add(simplifiedSet);
				}
			}
		}
		return output;
	}

	static void appendPendingCurve(List<RoughPoint> currentPoints, List<RoughPoint> pendingCurve, double tolerance) {
		if (pendingCurve.length >= 4) {
			listAddRange(currentPoints, PointsOnCurve.pointsOnBezierCurves(pendingCurve, tolerance));
		}
		pendingCurve.clear();
	}

	static List<RoughPoint> appendPendingPoints(List<List<RoughPoint>> sets, List<RoughPoint> currentPoints, List<RoughPoint> pendingCurve, double tolerance) {
		PointsOnPath.appendPendingCurve(currentPoints, pendingCurve, tolerance);
		if (currentPoints.length == 0) {
			return currentPoints;
		}
		sets.add(currentPoints);
		return <RoughPoint>[];
	}
}
