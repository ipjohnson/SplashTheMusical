// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class EdgePath {

	static String toString_(List<PathPoint?> points_a, int points_o, int points_n, int curve, String? arrowTypeStart, String? arrowTypeEnd) {
		StringBuffer text = StringBuffer();
		EdgePath.write(points_a, points_o, points_n, curve, arrowTypeStart, arrowTypeEnd, text);
		return text.toString();
	}

	static List<PathPoint> lineData(List<PathPoint?> points_a, int points_o, int points_n, int curve) {
		List<PathPoint> lineData = <PathPoint>[];
		List<PathPoint?> t1200_a = points_a;
		int t1201_o = points_o;
		int t1202_n = points_n;
		for (int t1203_i = 0; t1203_i < t1202_n; t1203_i++) {
			PathPoint point = t1200_a[t1201_o + t1203_i]!;
			{
				if (!point.y.isNaN) {
					lineData.add(point);
				}
			}
		}
		return (curve == 12) ? lineData : EdgePath.fixCorners(lineData);
	}

	static void write(List<PathPoint?> points_a, int points_o, int points_n, int curve, String? arrowTypeStart, String? arrowTypeEnd, StringBuffer text) {
		List<PathPoint> lineData = <PathPoint>[];
		List<PathPoint?> t1204_a = points_a;
		int t1205_o = points_o;
		int t1206_n = points_n;
		for (int t1207_i = 0; t1207_i < t1206_n; t1207_i++) {
			PathPoint point = t1204_a[t1205_o + t1207_i]!;
			{
				if (!point.y.isNaN) {
					lineData.add(point);
				}
			}
		}
		if (curve == 12) {
			List<PathPoint?> t1208_a = EdgePath.applyMarkerOffsetsToPoints(lineData, arrowTypeStart, arrowTypeEnd);
			RoundedPath.write(t1208_a, 0, t1208_a.length, 5.0, text);
			return;
		}
		List<PathPoint> data = EdgePath.fixCorners(lineData);
		List<PathPoint?> shifted = List<PathPoint?>.filled(data.length, null);
		for (int i = 0; i < data.length; i++) {
			shifted[i] = PathPoint.ofDoubleDouble(EdgePath.offsetX(data, i, arrowTypeStart, arrowTypeEnd), EdgePath.offsetY(data, i, arrowTypeStart, arrowTypeEnd));
		}
		CurveWriter.write(curve, shifted, 0, shifted.length, text);
	}

	static double offsetX(List<PathPoint> data, int i, String? arrowTypeStart, String? arrowTypeEnd) {
		PathPoint d = data[i];
		PathPoint first = data[0];
		PathPoint last = data[data.length - 1];
		double offset = 0.0;
		bool right = !(first.x < last.x);
		double? startOffset = MarkerOffsets.lineOffset(arrowTypeStart);
		double? endOffset = MarkerOffsets.lineOffset(arrowTypeEnd);
		if ((i == 0) && (startOffset != null)) {
			(double, double, double) t1209_t = EdgePath.deltaAndAngle(data, 0, 1);
			double angle = t1209_t.$1;
			double deltaX = t1209_t.$2;
			offset = (startOffset! * JsMath.cos(angle)) * (((deltaX >= 0.0) ? 1 : (-1)).toDouble());
		} else if ((i == (data.length - 1)) && (endOffset != null)) {
			(double, double, double) t1210_t = EdgePath.deltaAndAngle(data, data.length - 1, data.length - 2);
			double angle = t1210_t.$1;
			double deltaX = t1210_t.$2;
			offset = (endOffset! * JsMath.cos(angle)) * (((deltaX >= 0.0) ? 1 : (-1)).toDouble());
		}
		double differenceToEnd = (d.x - last.x).abs();
		double differenceInYEnd = (d.y - last.y).abs();
		double differenceToStart = (d.x - first.x).abs();
		double differenceInYStart = (d.y - first.y).abs();
		if ((((endOffset != null) && (differenceToEnd < endOffset!)) && (differenceToEnd > 0.0)) && ((endOffset != null) && (differenceInYEnd < endOffset!))) {
			double adjustment = (endOffset! + 1.0) - differenceToEnd;
			offset -= right ? (-adjustment) : adjustment;
		}
		if ((((startOffset != null) && (differenceToStart < startOffset!)) && (differenceToStart > 0.0)) && ((startOffset != null) && (differenceInYStart < startOffset!))) {
			double adjustment = (startOffset! + 1.0) - differenceToStart;
			offset += right ? (-adjustment) : adjustment;
		}
		return d.x + offset;
	}

	static double offsetY(List<PathPoint> data, int i, String? arrowTypeStart, String? arrowTypeEnd) {
		PathPoint d = data[i];
		PathPoint first = data[0];
		PathPoint last = data[data.length - 1];
		double offset = 0.0;
		bool up = !(first.y < last.y);
		double? startOffset = MarkerOffsets.lineOffset(arrowTypeStart);
		double? endOffset = MarkerOffsets.lineOffset(arrowTypeEnd);
		if ((i == 0) && (startOffset != null)) {
			(double, double, double) t1211_t = EdgePath.deltaAndAngle(data, 0, 1);
			double angle = t1211_t.$1;
			double deltaY = t1211_t.$3;
			offset = (startOffset! * JsMath.sin(angle).abs()) * (((deltaY >= 0.0) ? 1 : (-1)).toDouble());
		} else if ((i == (data.length - 1)) && (endOffset != null)) {
			(double, double, double) t1212_t = EdgePath.deltaAndAngle(data, data.length - 1, data.length - 2);
			double angle = t1212_t.$1;
			double deltaY = t1212_t.$3;
			offset = (endOffset! * JsMath.sin(angle).abs()) * (((deltaY >= 0.0) ? 1 : (-1)).toDouble());
		}
		double differenceToEnd = (d.y - last.y).abs();
		double differenceInXEnd = (d.x - last.x).abs();
		double differenceToStart = (d.y - first.y).abs();
		double differenceInXStart = (d.x - first.x).abs();
		if ((((endOffset != null) && (differenceToEnd < endOffset!)) && (differenceToEnd > 0.0)) && ((endOffset != null) && (differenceInXEnd < endOffset!))) {
			double adjustment = (endOffset! + 1.0) - differenceToEnd;
			offset -= up ? (-adjustment) : adjustment;
		}
		if ((((startOffset != null) && (differenceToStart < startOffset!)) && (differenceToStart > 0.0)) && ((startOffset != null) && (differenceInXStart < startOffset!))) {
			double adjustment = (startOffset! + 1.0) - differenceToStart;
			offset += up ? (-adjustment) : adjustment;
		}
		return d.y + offset;
	}

	static (double, double, double) deltaAndAngle(List<PathPoint> data, int from, int to) {
		if ((((from < 0) || (to < 0)) || (from >= data.length)) || (to >= data.length)) {
			return (0.0, 0.0, 0.0);
		}
		double deltaX = data[to].x - data[from].x;
		double deltaY = data[to].y - data[from].y;
		return (JsMath.atan(deltaY / deltaX), deltaX, deltaY);
	}

	static List<PathPoint?> applyMarkerOffsetsToPoints(List<PathPoint> points, String? arrowTypeStart, String? arrowTypeEnd) {
		List<PathPoint?> result = List<PathPoint?>.of(points, growable: false);
		int n = points.length;
		double? t1213_p = null;
		if (((n >= 2) && ((t1213_p = MarkerOffsets.lineOffset(arrowTypeStart)) != null)) && (t1213_p! != 0.0)) {
			double angle = JsMath.atan2(points[1].y - points[0].y, points[1].x - points[0].x);
			result[0] = PathPoint.ofDoubleDouble(points[0].x + (t1213_p! * JsMath.cos(angle)), points[0].y + (t1213_p! * JsMath.sin(angle)));
		}
		double? t1214_p = null;
		if (((n >= 2) && ((t1214_p = MarkerOffsets.lineOffset(arrowTypeEnd)) != null)) && (t1214_p! != 0.0)) {
			double angle = JsMath.atan2(points[n - 1].y - points[n - 2].y, points[n - 1].x - points[n - 2].x);
			result[n - 1] = PathPoint.ofDoubleDouble(points[n - 1].x - (t1214_p! * JsMath.cos(angle)), points[n - 1].y - (t1214_p! * JsMath.sin(angle)));
		}
		return result;
	}

	static List<PathPoint> fixCorners(List<PathPoint> lineData) {
		List<PathPoint> result = <PathPoint>[];
		for (int i = 0; i < lineData.length; i++) {
			if (!EdgePath.isCorner(lineData, i)) {
				result.add(lineData[i]);
				continue;
			}
			PathPoint previous = lineData[i - 1];
			PathPoint next = lineData[i + 1];
			PathPoint corner = lineData[i];
			PathPoint newPrevious = EdgePath.adjacentPoint(previous, corner, 5.0);
			PathPoint newNext = EdgePath.adjacentPoint(next, corner, 5.0);
			double xDiff = newNext.x - newPrevious.x;
			double yDiff = newNext.y - newPrevious.y;
			result.add(newPrevious);
			double a = math.sqrt(2.0) * 2.0;
			PathPoint newCorner = corner;
			if (((next.x - previous.x).abs() > 10.0) && ((next.y - previous.y).abs() >= 10.0)) {
				double R = 5.0;
				newCorner = (corner.x == newPrevious.x) ? (PathPoint.ofDoubleDouble((xDiff < 0.0) ? ((newPrevious.x - 5.0) + a) : ((newPrevious.x + 5.0) - a), (yDiff < 0.0) ? (newPrevious.y - a) : (newPrevious.y + a))) : (PathPoint.ofDoubleDouble((xDiff < 0.0) ? (newPrevious.x - a) : (newPrevious.x + a), (yDiff < 0.0) ? ((newPrevious.y - 5.0) + a) : ((newPrevious.y + 5.0) - a)));
			}
			result.add(newCorner);
			result.add(newNext);
		}
		return result;
	}

	static bool isCorner(List<PathPoint> points, int i) {
		if ((i < 1) || (i >= (points.length - 1))) {
			return false;
		}
		PathPoint previous = points[i - 1];
		PathPoint current = points[i];
		PathPoint next = points[i + 1];
		return ((((previous.x == current.x) && (current.y == next.y)) && ((current.x - next.x).abs() > 5.0)) && ((current.y - previous.y).abs() > 5.0)) || ((((previous.y == current.y) && (current.x == next.x)) && ((current.x - previous.x).abs() > 5.0)) && ((current.y - next.y).abs() > 5.0));
	}

	static PathPoint adjacentPoint(PathPoint pointA, PathPoint pointB, double distance) {
		double xDiff = pointB.x - pointA.x;
		double yDiff = pointB.y - pointA.y;
		double length = math.sqrt((xDiff * xDiff) + (yDiff * yDiff));
		double ratio = distance / length;
		return PathPoint.ofDoubleDouble(pointB.x - (ratio * xDiff), pointB.y - (ratio * yDiff));
	}
}
