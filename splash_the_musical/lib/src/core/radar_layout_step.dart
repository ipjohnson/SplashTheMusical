// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class RadarLayoutStep {

	static RadarLayout run(RadarDocument document, DiagramRenderContext context) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		RadarDiagramConfig config = context.config.radar;
		double width = config.width ?? 600.0;
		double height = config.height ?? 600.0;
		double marginTop = config.marginTop ?? 50.0;
		double marginRight = config.marginRight ?? 50.0;
		double marginBottom = config.marginBottom ?? 50.0;
		double marginLeft = config.marginLeft ?? 50.0;
		double axisScaleFactor = config.axisScaleFactor ?? 1.0;
		double axisLabelFactor = config.axisLabelFactor ?? 1.05;
		double totalWidth = (width + marginLeft) + marginRight;
		double totalHeight = (height + marginTop) + marginBottom;
		ShapePoint center = ShapePoint.ofDoubleDouble(marginLeft + (width / 2.0), marginTop + (height / 2.0));
		double radius = math.min(width, height) / 2.0;
		double ticks = document.ticks ?? 5.0;
		if (ticks > 32.0) {
			ticks = 32.0;
		}
		Float64List rings = Float64List((ticks > 0.0) ? (ticks.ceilToDouble().toInt()) : 0);
		for (int i = 0; i < rings.length; i++) {
			rings[i] = (radius * ((i + 1).toDouble())) / ticks;
		}
		int numAxes = document.axes.length;
		List<ShapePoint?> directions = List<ShapePoint?>.filled(numAxes, null);
		List<RadarAxisDrawing?> axes = List<RadarAxisDrawing?>.filled(numAxes, null);
		for (int i = 0; i < numAxes; i++) {
			double angle = ((((2 * i).toDouble()) * 3.141592653589793) / (numAxes.toDouble())) - 1.5707963267948966;
			double cos = JsMath.cos(angle);
			double sin = JsMath.sin(angle);
			directions[i] = ShapePoint.ofDoubleDouble(cos, sin);
			String anchor = (cos > 0.01) ? "start" : ((cos < (-0.01)) ? "end" : "middle");
			String baseline = (sin > 0.01) ? "hanging" : ((sin < (-0.01)) ? "auto" : "central");
			RadarAxis axis = document.axes[i];
			axes[i] = RadarAxisDrawing.ofStringShapePointShapePointStringString(RadarDb.label(axis.name, axis.label), ShapePoint.ofDoubleDouble((radius * axisScaleFactor) * cos, (radius * axisScaleFactor) * sin), ShapePoint.ofDoubleDouble(((radius * axisLabelFactor) * cos) + (4.0 * cos), ((radius * axisLabelFactor) * sin) + (4.0 * sin)), anchor, baseline);
		}
		List<Float64List?> values = List<Float64List?>.filled(document.curves.length, null);
		for (int i = 0; i < values.length; i++) {
			values[i] = RadarDb.values(document, document.curves[i]);
		}
		double maxValue = document.max ?? RadarLayoutStep.curvesMax(values);
		double minValue = document.min ?? 0.0;
		List<RadarCurveDrawing> curves = <RadarCurveDrawing>[];
		for (int index = 0; index < values.length; index++) {
			Float64List? entries = values[index];
			if ((entries!.length != numAxes) || (numAxes == 0)) {
				continue;
			}
			List<ShapePoint?> points = List<ShapePoint?>.filled(numAxes, null);
			for (int i = 0; i < numAxes; i++) {
				double angle = ((6.283185307179586 * (i.toDouble())) / (numAxes.toDouble())) - 1.5707963267948966;
				double r = RadarLayoutStep.relativeRadius(entries![i], minValue, maxValue, radius);
				points[i] = ShapePoint.ofDoubleDouble(r * JsMath.cos(angle), r * JsMath.sin(angle));
			}
			RadarCurve curve = document.curves[index];
			curves.add(RadarCurveDrawing.ofIntStringShapePointArray(index, RadarDb.label(curve.name, curve.label), points));
		}
		List<RadarLegendDrawing?> legend = List<RadarLegendDrawing?>.filled(0, null);
		if (document.showLegend ?? true) {
			double legendX = (((width / 2.0) + marginRight) * 3.0) / 4.0;
			double legendY = ((-((height / 2.0) + marginTop)) * 3.0) / 4.0;
			legend = List<RadarLegendDrawing?>.filled(document.curves.length, null);
			for (int i = 0; i < legend.length; i++) {
				RadarCurve curve = document.curves[i];
				legend[i] = RadarLegendDrawing.ofIntStringShapePoint(i, RadarDb.label(curve.name, curve.label), ShapePoint.ofDoubleDouble(legendX, legendY + ((i.toDouble()) * 20.0)));
			}
		}
		RadarLayout t13760_new = RadarLayout(totalWidth, (!(config.useMaxWidth ?? true)) ? totalHeight : null, SvgViewBox.ofDoubleDoubleDoubleDouble(0.0, 0.0, totalWidth, totalHeight));
		t13760_new.center = center;
		t13760_new.graticule = document.graticule ?? 0;
		t13760_new.rings = rings;
		t13760_new.ringDirections = directions;
		t13760_new.axes = axes;
		t13760_new.curves = List<RadarCurveDrawing?>.of(<RadarCurveDrawing?>[...curves], growable: false);
		t13760_new.legend = legend;
		t13760_new.title = ((!((document.diagramTitle ?? "").isEmpty)) ? document.diagramTitle! : document.title) ?? "";
		t13760_new.titleY = ((-height) / 2.0) - marginTop;
		t13760_new.curveTension = config.curveTension ?? 0.17;
		return t13760_new;
	}

	static double curvesMax(List<Float64List?> values) {
		double max = double.negativeInfinity;
		List<Float64List?> t13761_a = values;
		int t13762_o = 0;
		int t13763_n = values.length;
		for (int t13764_i = 0; t13764_i < t13763_n; t13764_i++) {
			Float64List entries = t13761_a[t13762_o + t13764_i]!;
			{
				double curveMax = double.negativeInfinity;
				Float64List t13765_a = entries;
				int t13766_o = 0;
				int t13767_n = entries.length;
				for (int t13768_i = 0; t13768_i < t13767_n; t13768_i++) {
					double value = t13765_a[t13766_o + t13768_i];
					{
						curveMax = math.max(curveMax, value);
					}
				}
				max = math.max(max, curveMax);
			}
		}
		return max;
	}

	static double relativeRadius(double value, double minValue, double maxValue, double radius) {
		double clipped = math.min(math.max(value, minValue), maxValue);
		return (radius * (clipped - minValue)) / (maxValue - minValue);
	}
}
