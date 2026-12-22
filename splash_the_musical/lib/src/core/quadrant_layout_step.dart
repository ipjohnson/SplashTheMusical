// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class QuadrantLayoutStep {

	static QuadrantLayout run(QuadrantDocument document, MermaidConfig config) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		QuadrantDb db = QuadrantDb.from(document);
		QuadrantChartConfig c = config.quadrantChart;
		QuadrantLayoutStepTheme theme = QuadrantLayoutStepTheme.ofMermaidConfig(config);
		double chartWidth = c.chartWidth ?? 500.0;
		double chartHeight = c.chartHeight ?? 500.0;
		double titlePadding = c.titlePadding ?? 10.0;
		double titleFontSize = c.titleFontSize ?? 20.0;
		double quadrantPadding = c.quadrantPadding ?? 5.0;
		double xAxisLabelPadding = c.xAxisLabelPadding ?? 5.0;
		double yAxisLabelPadding = c.yAxisLabelPadding ?? 5.0;
		double xAxisLabelFontSize = c.xAxisLabelFontSize ?? 16.0;
		double yAxisLabelFontSize = c.yAxisLabelFontSize ?? 16.0;
		double quadrantLabelFontSize = c.quadrantLabelFontSize ?? 16.0;
		double quadrantTextTopPadding = c.quadrantTextTopPadding ?? 5.0;
		double pointTextPadding = c.pointTextPadding ?? 5.0;
		double pointLabelFontSize = c.pointLabelFontSize ?? 12.0;
		double pointRadius = c.pointRadius ?? 5.0;
		String yAxisPosition = c.yAxisPosition ?? "left";
		double internalWidth = c.quadrantInternalBorderStrokeWidth ?? 1.0;
		double externalWidth = c.quadrantExternalBorderStrokeWidth ?? 2.0;
		String title = QuadrantLayoutStep.shown(db.title);
		String xLeft = QuadrantLayoutStep.shown(db.xAxisLeft);
		String xRight = QuadrantLayoutStep.shown(db.xAxisRight);
		String yBottom = QuadrantLayoutStep.shown(db.yAxisBottom);
		String yTop = QuadrantLayoutStep.shown(db.yAxisTop);
		bool showXAxis = (xLeft.length > 0) || (xRight.length > 0);
		bool showYAxis = (yTop.length > 0) || (yBottom.length > 0);
		bool showTitle = title.length > 0;
		String xAxisPosition = (db.points.length > 0) ? "bottom" : (c.xAxisPosition ?? "top");
		double xAxisSpace = (xAxisLabelPadding * 2.0) + xAxisLabelFontSize;
		double xAxisTop = ((xAxisPosition == "top") && showXAxis) ? xAxisSpace : 0.0;
		double xAxisBottom = ((xAxisPosition == "bottom") && showXAxis) ? xAxisSpace : 0.0;
		double yAxisSpace = (yAxisLabelPadding * 2.0) + yAxisLabelFontSize;
		double yAxisLeft = ((yAxisPosition == "left") && showYAxis) ? yAxisSpace : 0.0;
		double yAxisRight = ((yAxisPosition == "right") && showYAxis) ? yAxisSpace : 0.0;
		double titleTop = showTitle ? (titleFontSize + (titlePadding * 2.0)) : 0.0;
		double left = quadrantPadding + yAxisLeft;
		double top = (quadrantPadding + xAxisTop) + titleTop;
		double width = ((chartWidth - (quadrantPadding * 2.0)) - yAxisLeft) - yAxisRight;
		double height = (((chartHeight - (quadrantPadding * 2.0)) - xAxisTop) - xAxisBottom) - titleTop;
		double halfWidth = width / 2.0;
		double halfHeight = height / 2.0;
		List<QuadrantDot> points = <QuadrantDot>[];
		List<QuadrantDbPoint> t13539_l = db.points;
		int t13540_n = t13539_l.length;
		for (int t13541_i = 0; t13541_i < t13540_n; t13541_i++) {
			QuadrantDbPoint point = t13539_l[t13541_i];
			{
				QuadrantStyles styles = point.styles;
				QuadrantStyles? classStyles = db.classes[point.className];
				double x = QuadrantLayoutStep.scale(left, width + left, QuadrantLayoutStep.number(point.x));
				double y = QuadrantLayoutStep.scale(height + top, top, QuadrantLayoutStep.number(point.y));
				QuadrantText text = QuadrantText(QuadrantLayoutStep.shown(point.text), theme.get("quadrantPointTextFill"), x, y + pointTextPadding, pointLabelFontSize, false, true, 0.0);
				points.add(QuadrantDot(x, y, styles.radius ?? (((classStyles == null) ? null : classStyles!.radius) ?? pointRadius), styles.color ?? (((classStyles == null) ? null : classStyles!.color) ?? theme.get("quadrantPointFill")), styles.strokeColor ?? (((classStyles == null) ? null : classStyles!.strokeColor) ?? theme.get("quadrantPointFill")), styles.strokeWidth ?? (((classStyles == null) ? null : classStyles!.strokeWidth) ?? "0px"), text));
			}
		}
		List<QuadrantArea> quadrants = <QuadrantArea>[];
		List<(double, double)?> corners = <(double, double)?>[(left + halfWidth, top), (left, top), (left, top + halfHeight), (left + halfWidth, top + halfHeight)];
		for (int i = 0; i < 4; i++) {
			(double, double) t13542_t = corners[i]!;
			double x = t13542_t.$1;
			double y = t13542_t.$2;
			String number = (i + 1).toString();
			bool hanging = db.points.length > 0;
			QuadrantText text = QuadrantText(QuadrantLayoutStep.shown(db.quadrants[i]!), theme.get("quadrant${number}TextFill"), x + (halfWidth / 2.0), hanging ? (y + quadrantTextTopPadding) : (y + (halfHeight / 2.0)), quadrantLabelFontSize, false, hanging, 0.0);
			quadrants.add(QuadrantArea(x, y, halfWidth, halfHeight, theme.get("quadrant${number}Fill"), text));
		}
		List<QuadrantText> axisLabels = <QuadrantText>[];
		bool xInMiddle = xRight.length > 0;
		bool yInMiddle = yTop.length > 0;
		double xAxisY = (xAxisPosition == "top") ? (xAxisLabelPadding + titleTop) : (((xAxisLabelPadding + top) + height) + quadrantPadding);
		double yAxisX = (yAxisPosition == "left") ? yAxisLabelPadding : (((yAxisLabelPadding + left) + width) + quadrantPadding);
		String? xFill = theme.get("quadrantXAxisTextFill");
		String? yFill = theme.get("quadrantYAxisTextFill");
		if ((xLeft.length > 0) && showXAxis) {
			axisLabels.add(QuadrantText(xLeft, xFill, left + (xInMiddle ? (halfWidth / 2.0) : 0.0), xAxisY, xAxisLabelFontSize, !xInMiddle, true, 0.0));
		}
		if ((xRight.length > 0) && showXAxis) {
			axisLabels.add(QuadrantText(xRight, xFill, (left + halfWidth) + (xInMiddle ? (halfWidth / 2.0) : 0.0), xAxisY, xAxisLabelFontSize, !xInMiddle, true, 0.0));
		}
		if ((yBottom.length > 0) && showYAxis) {
			axisLabels.add(QuadrantText(yBottom, yFill, yAxisX, (top + height) - (yInMiddle ? (halfHeight / 2.0) : 0.0), yAxisLabelFontSize, !yInMiddle, true, -90.0));
		}
		if ((yTop.length > 0) && showYAxis) {
			axisLabels.add(QuadrantText(yTop, yFill, yAxisX, (top + halfHeight) - (yInMiddle ? (halfHeight / 2.0) : 0.0), yAxisLabelFontSize, !yInMiddle, true, -90.0));
		}
		double half = externalWidth / 2.0;
		String? external = theme.get("quadrantExternalBorderStrokeFill");
		String? inner = theme.get("quadrantInternalBorderStrokeFill");
		List<QuadrantLine?> borderLines = <QuadrantLine?>[QuadrantLine(left - half, top, (left + width) + half, top, external, externalWidth), QuadrantLine(left + width, top + half, left + width, (top + height) - half, external, externalWidth), QuadrantLine(left - half, top + height, (left + width) + half, top + height, external, externalWidth), QuadrantLine(left, top + half, left, (top + height) - half, external, externalWidth), QuadrantLine(left + halfWidth, top + half, left + halfWidth, (top + height) - half, inner, internalWidth), QuadrantLine(left + half, top + halfHeight, (left + width) - half, top + halfHeight, inner, internalWidth)];
		QuadrantText? titleText = showTitle ? (QuadrantText(title, theme.get("quadrantTitleFill"), chartWidth / 2.0, titlePadding, titleFontSize, false, true, 0.0)) : null;
		return QuadrantLayout(chartWidth, chartHeight, c.useMaxWidth ?? true, quadrants, borderLines.cast<QuadrantLine>(), axisLabels, points, titleText);
	}

	static String shown(String text) {
		String t13544_c;
		if (text.length == 0) {
			t13544_c = text;
		} else {
			Uint16List t13543_a = chars(FlowchartLabels.sanitizedString(text));
			t13544_c = EntityCodes.decodeCharSpan(t13543_a, 0, t13543_a.length);
		}
		return t13544_c;
	}

	static double scale(double from, double to, double t) {
		return (from * (1.0 - t)) + (to * t);
	}

	static double number(String text) {
		Float64List value = Float64List(1);
		return (doubleTryParse(text, 32, value)) ? value[0] : double.nan;
	}
}
