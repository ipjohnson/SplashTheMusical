// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class RoughGenerator {

	static RoughDrawable line(double x1, double y1, double x2, double y2, RoughOptions o) {
		return RoughDrawable("line", <RoughOpSet>[RoughRenderer.line(x1, y1, x2, y2, o)], o);
	}

	static RoughDrawable rectangle(double x, double y, double width, double height, RoughOptions o) {
		List<RoughOpSet> paths = <RoughOpSet>[];
		RoughOpSet outline = RoughRenderer.rectangle(x, y, width, height, o);
		if (RoughGenerator.filled(o)) {
			List<RoughPoint?> points = <RoughPoint?>[RoughPoint.ofDoubleDouble(x, y), RoughPoint.ofDoubleDouble(x + width, y), RoughPoint.ofDoubleDouble(x + width, y + height), RoughPoint.ofDoubleDouble(x, y + height)];
			paths.add(RoughGenerator.solid(o) ? RoughRenderer.solidFillPolygon(<List<RoughPoint>>[points.cast<RoughPoint>()], o) : RoughRenderer.patternFillPolygons(<List<RoughPoint>>[points.cast<RoughPoint>()], o));
		}
		return RoughGenerator.outlined("rectangle", paths, outline, o);
	}

	static RoughDrawable ellipse(double x, double y, double width, double height, RoughOptions o) {
		List<RoughOpSet> paths = <RoughOpSet>[];
		RoughEllipseParams ellipseParams = RoughRenderer.generateEllipseParams(width, height, o);
		List<List<RoughPoint>?> estimatedPoints = List<List<RoughPoint>?>.filled(1, null);
		RoughOpSet outline = RoughRenderer.ellipseWithParamsDoubleDoubleRoughOptionsRoughEllipseParamsOutList(x, y, o, ellipseParams, estimatedPoints);
		if (RoughGenerator.filled(o)) {
			if (RoughGenerator.solid(o)) {
				RoughOpSet solid = RoughRenderer.ellipseWithParamsDoubleDoubleRoughOptionsRoughEllipseParams(x, y, o, ellipseParams).copy();
				solid.type = 1;
				paths.add(solid);
			} else {
				paths.add(RoughRenderer.patternFillPolygons(<List<RoughPoint>>[estimatedPoints[0]!], o));
			}
		}
		return RoughGenerator.outlined("ellipse", paths, outline, o);
	}

	static RoughDrawable circle(double x, double y, double diameter, RoughOptions o) {
		RoughDrawable t1340_new = RoughGenerator.ellipse(x, y, diameter, diameter, o).copy();
		t1340_new.shape = "circle";
		return t1340_new;
	}

	static RoughDrawable linearPath(List<RoughPoint> points, RoughOptions o) {
		return RoughDrawable("linearPath", <RoughOpSet>[RoughRenderer.linearPath(points, false, o)], o);
	}

	static RoughDrawable polygon(List<RoughPoint> points, RoughOptions o) {
		List<RoughOpSet> paths = <RoughOpSet>[];
		RoughOpSet outline = RoughRenderer.linearPath(points, true, o);
		if (RoughGenerator.filled(o)) {
			paths.add(RoughGenerator.solid(o) ? RoughRenderer.solidFillPolygon(<List<RoughPoint>>[points], o) : RoughRenderer.patternFillPolygons(<List<RoughPoint>>[points], o));
		}
		return RoughGenerator.outlined("polygon", paths, outline, o);
	}

	static RoughDrawable arc(double x, double y, double width, double height, double start, double stop, bool closed, RoughOptions o) {
		List<RoughOpSet> paths = <RoughOpSet>[];
		RoughOpSet outline = RoughRenderer.arc(x, y, width, height, start, stop, closed, true, o);
		if (closed && RoughGenerator.filled(o)) {
			if (RoughGenerator.solid(o)) {
				RoughOptions fillOptions = o.copy();
				fillOptions.disableMultiStroke = true;
				RoughOpSet t1341_new = RoughRenderer.arc(x, y, width, height, start, stop, true, false, fillOptions).copy();
				t1341_new.type = 1;
				paths.add(t1341_new);
			} else {
				paths.add(RoughRenderer.patternFillArc(x, y, width, height, start, stop, o));
			}
		}
		return RoughGenerator.outlined("arc", paths, outline, o);
	}

	static RoughDrawable curve(List<RoughPoint> points, RoughOptions o) {
		return (points.length == 0) ? RoughGenerator.curves((List<List<RoughPoint>?>.filled(0, null)).cast<List<RoughPoint>>(), o) : RoughGenerator.curves(<List<RoughPoint>>[points], o);
	}

	static RoughDrawable curves(List<List<RoughPoint>> pointsList, RoughOptions o) {
		List<RoughOpSet> paths = <RoughOpSet>[];
		RoughOpSet outline = RoughRenderer.curves(pointsList, o);
		if (RoughGenerator.filled(o) && (o.fill != "none")) {
			if (!RoughGenerator.solid(o)) {
				throw Exception("NotSupportedException");
			}
			RoughOptions t1342_new = o.copy();
			t1342_new.disableMultiStroke = true;
			t1342_new.roughness = (o.roughness != 0.0) ? (o.roughness + o.fillShapeRoughnessGain) : 0.0;
			RoughOpSet fillShape = RoughRenderer.curves(pointsList, t1342_new);
			paths.add(RoughOpSet(1, RoughGenerator.mergedShape(fillShape.ops)));
		}
		return RoughGenerator.outlined("curve", paths, outline, o);
	}

	static RoughDrawable path(String? d, RoughOptions o) {
		List<RoughOpSet> paths = <RoughOpSet>[];
		if ((d ?? "").isEmpty) {
			return RoughDrawable("path", paths, o);
		}
		List<PathSegment> normalized = PathData.normalize(PathData.absolutize(PathData.parse(RoughGenerator.cleanPath(d!))), o.nodeMath);
		bool hasFill = (RoughGenerator.filled(o) && (o.fill != "transparent")) && (o.fill != "none");
		bool hasStroke = o.stroke != "none";
		bool simplified = (o.simplification != 0.0) && (o.simplification < 1.0);
		double distance = simplified ? (4.0 - (4.0 * o.simplification)) : ((1.0 + o.roughness) / 2.0);
		List<List<RoughPoint>> sets = PointsOnPath.runListDoubleDouble(normalized, 1.0, distance);
		RoughOpSet shape = RoughRenderer.svgPathListRoughOptions(normalized, o);
		if (hasFill) {
			if (!RoughGenerator.solid(o)) {
				paths.add(RoughRenderer.patternFillPolygons(<List<RoughPoint>>[...sets], o));
			} else if (sets.length == 1) {
				RoughOptions t1343_new = o.copy();
				t1343_new.disableMultiStroke = true;
				t1343_new.roughness = ((o.roughness != 0.0) && (!o.roughness.isNaN)) ? (o.roughness + o.fillShapeRoughnessGain) : 0.0;
				RoughOpSet fillShape = RoughRenderer.svgPathListRoughOptions(normalized, t1343_new);
				paths.add(RoughOpSet(1, RoughGenerator.mergedShape(fillShape.ops)));
			} else {
				paths.add(RoughRenderer.solidFillPolygon(<List<RoughPoint>>[...sets], o));
			}
		}
		if (hasStroke) {
			if (simplified) {
				List<List<RoughPoint>> t1344_l = sets;
				int t1345_n = t1344_l.length;
				for (int t1346_i = 0; t1346_i < t1345_n; t1346_i++) {
					List<RoughPoint> set = t1344_l[t1346_i];
					{
						paths.add(RoughRenderer.linearPath(set, false, o));
					}
				}
			} else {
				paths.add(shape);
			}
		}
		return RoughDrawable("path", paths, o);
	}

	static String cleanPath(String d) {
		int t1347_b = d.length;
		StringBuffer text = StringBuffer();
		for (int i = 0; i < d.length; i++) {
			int c = (d.codeUnitAt(i) == 10) ? 32 : d.codeUnitAt(i);
			(text..writeCharCode(c));
			if (((c == 45) && ((i + 1) < d.length)) && RoughGenerator.isJsWhiteSpace(d.codeUnitAt(i + 1))) {
				i++;
			}
		}
		String cleaned = text.toString();
		String Literal = "/(ss)/g";
		int at = cleaned.indexOf("/(ss)/g");
		return (at < 0) ? cleaned : "${cleaned.substring(0, 0 + at)} ${cleaned.substring(at + "/(ss)/g".length)}";
	}

	static bool isJsWhiteSpace(int c) {
		int t1348_p;
		return ((((((((((((t1348_p = c) >= 9) && (t1348_p <= 13)) || (t1348_p == 32)) || (t1348_p == 160)) || (t1348_p == 5760)) || ((t1348_p >= 8192) && (t1348_p <= 8202))) || (t1348_p == 8232)) || (t1348_p == 8233)) || (t1348_p == 8239)) || (t1348_p == 8287)) || (t1348_p == 12288)) || (t1348_p == 65279);
	}

	static RoughDrawable outlined(String shape, List<RoughOpSet> paths, RoughOpSet outline, RoughOptions o) {
		if (o.stroke != "none") {
			paths.add(outline);
		}
		return RoughDrawable(shape, paths, o);
	}

	static bool filled(RoughOptions o) {
		return !((o.fill ?? "").isEmpty);
	}

	static bool solid(RoughOptions o) {
		return o.fillStyle == "solid";
	}

	static List<RoughOp> mergedShape(List<RoughOp> input) {
		List<RoughOp> merged = <RoughOp>[];
		for (int i = 0; i < input.length; i++) {
			if ((i == 0) || (input[i].kind != 0)) {
				merged.add(input[i]);
			}
		}
		return merged;
	}
}
