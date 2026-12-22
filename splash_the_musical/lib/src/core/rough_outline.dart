// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class RoughOutline {
	static const double DividerThickness = 0.02;

	static RoughPaint paint(FlowNode node) {
		String? style(String name) {
			String? value = FlowchartStyles.styleValue(node.cssCompiledStyles, node.cssStyles, name);
			return (value == null) ? null : StringTrim.trimString(StringReplace.replaceStringStringString(value!, "!important", ""));
		}
		String? color(String name) {
			String? value = null;
			return ((((value = style(name)) != null) && (value!.length > 0)) && SvgValues.isAllowedPaint(chars(value!), 0, value!.length)) ? value! : null;
		}
		if (node == null) {
			throw ArgumentError("ArgumentNullException: node");
		}
		String? strokeWidthStyle = style("stroke-width");
		String? width = (strokeWidthStyle == null) ? null : StringTrim.trimString(StringReplace.replaceStringStringString(strokeWidthStyle!, "px", ""));
		String strokeWidth = (((width != null) && (width!.length > 0)) && (doubleTryParse(width!, 167, Float64List(1)))) ? width! : "1.3";
		return RoughPaint(color("fill"), color("stroke"), strokeWidth, RoughOutline.dash(style("stroke-dasharray")));
	}

	static List<ShapePoint?> thick(double x1, double y1, double x2, double y2, double thickness) {
		double length = math.sqrt(((x2 - x1) * (x2 - x1)) + ((y2 - y1) * (y2 - y1)));
		double nx = ((-(y2 - y1)) / length) * (thickness / 2.0);
		double ny = ((x2 - x1) / length) * (thickness / 2.0);
		return <ShapePoint?>[ShapePoint.ofDoubleDouble(x1 + nx, y1 + ny), ShapePoint.ofDoubleDouble(x2 + nx, y2 + ny), ShapePoint.ofDoubleDouble(x2 - nx, y2 - ny), ShapePoint.ofDoubleDouble(x1 - nx, y1 - ny)];
	}

	static List<ShapeElement> paths(ShapeElement element, RoughPaint paint) {
		if (element == null) {
			throw ArgumentError("ArgumentNullException: element");
		}
		if (paint == null) {
			throw ArgumentError("ArgumentNullException: paint");
		}
		int t11573_s;
		List<ShapePoint> points = ((t11573_s = element.kind) == 0) ? (<ShapePoint>[ShapePoint.ofDoubleDouble(element.x, element.y), ShapePoint.ofDoubleDouble(element.x + element.width, element.y), ShapePoint.ofDoubleDouble(element.x + element.width, element.y + element.height), ShapePoint.ofDoubleDouble(element.x, element.y + element.height)]) : ((t11573_s == 5) ? (<ShapePoint>[ShapePoint.ofDoubleDouble(element.x, element.y), ShapePoint.ofDoubleDouble(element.width, element.height)]) : ((t11573_s == 1) ? element.points! : (throw ArgumentError("ArgumentException"))));
		bool line = element.kind == 5;
		List<ShapeElement> paths = <ShapeElement>[];
		if (paint.filled && (!line)) {
			List<(String, String)> fill = <(String, String)>[("stroke", "none"), ("stroke-width", "0")];
			String? color = null;
			if ((color = paint.fill) != null) {
				fill.add(("fill", color!));
			}
			if (element.kind == 1) {
				fill.add(("fill-rule", "evenodd"));
			}
			ShapeElement t11575_new = ShapeElement();
			t11575_new.kind = 2;
			t11575_new.pathData = RoughOutline.fillData(points);
			t11575_new.attributes = fill;
			paths.add(t11575_new);
		}
		List<(String, String)> stroke = <(String, String)>[];
		String? strokeColor = null;
		if ((strokeColor = paint.stroke) != null) {
			stroke.add(("stroke", strokeColor!));
		}
		stroke.add(("stroke-width", paint.strokeWidth));
		stroke.add(("fill", "none"));
		if (paint.dash != "0 0") {
			stroke.add(("stroke-dasharray", paint.dash));
		}
		ShapeElement t11577_new = ShapeElement();
		t11577_new.kind = 2;
		t11577_new.pathData = RoughOutline.strokeData(points, !line);
		t11577_new.attributes = stroke;
		paths.add(t11577_new);
		return paths;
	}

	static String dash(String? value) {
		if (CharIsWhiteSpace.isNullOrWhiteSpace(value)) {
			return "0 0";
		}
		List<String?> parts = StringSplit.splitStringCharArrayBoolBool(value!, Uint16List.fromList([32, 9, 10, 13, 12]), true, false);
		double first = RoughOutline.number(parts[0]!);
		double second = (parts.length == 1) ? first : RoughOutline.number(parts[1]!);
		return "${ShapePaths.n(first)} ${ShapePaths.n(second)}";
	}

	static double number(String text) {
		Float64List number = Float64List(1);
		return ((doubleTryParse(text, 167, number)) && number[0].isFinite) ? number[0] : 0.0;
	}

	static String fillData(List<ShapePoint> points) {
		StringBuffer data = StringBuffer();
		for (int i = 0; i < points.length; i++) {
			((((((data..write(((i == 0) ? "M" : " L") ?? "")))..write(ShapePaths.n(points[i].x) ?? "")))..writeCharCode(32))..write(ShapePaths.n(points[i].y) ?? ""));
		}
		return data.toString();
	}

	static String strokeData(List<ShapePoint> points, bool closed) {
		StringBuffer data = StringBuffer();
		int sides = closed ? points.length : (points.length - 1);
		for (int i = 0; i < sides; i++) {
			ShapePoint from = points[i];
			ShapePoint to = points[(i + 1).remainder(points.length)];
			(((((((((((((data..write(((i == 0) ? "M" : " M") ?? "")))..write(ShapePaths.n(from.x) ?? "")))..writeCharCode(32))..write(ShapePaths.n(from.y) ?? "")))..write(" L" ?? "")))..write(ShapePaths.n(to.x) ?? "")))..writeCharCode(32))..write(ShapePaths.n(to.y) ?? ""));
		}
		return data.toString();
	}
}
