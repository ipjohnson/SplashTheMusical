// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class XyChartLayoutStepPlotArea {
	late XyChartLayoutStepChart chart;
	XyChartBounds _rect = XyChartBounds();
	final Map<String, BarGeometry> bars = <String, BarGeometry>{};

	XyChartLayoutStepPlotArea(XyChartLayoutStepChart chart) {
		this.chart = chart;
	}

	(double, double) calculateSpace(double width, double height) {
		this._rect.Width = width;
		this._rect.Height = height;
		return (width, height);
	}

	void setBoundingBoxXY(double x, double y) {
		this._rect.X = x;
		this._rect.Y = y;
	}

	List<XyChartShape> drawables(XyChartDrawnAxis xAxis, XyChartDrawnAxis yAxis) {
		List<XyChartShape> drawn = <XyChartShape>[];
		int bars = 0;
		int lines = 0;
		for (int i = 0; i < this.chart.plots.length; i++) {
			XyChartLayoutStepPlot plot = this.chart.plots[i];
			List<(double, double)> finalData = plot.data.data.map(((String, double?) d) => (xAxis.scaleCategory(d.$1), yAxis.scaleNumber(d.$2))).toList();
			if (plot.kind == 0) {
				String owner = XyChartAnimation.lineId(lines++);
				List<XyChartShape> t17834_l = this.line(plot, finalData, i);
				int t17835_n = t17834_l.length;
				for (int t17836_i = 0; t17836_i < t17835_n; t17836_i++) {
					XyChartShape shape = t17834_l[t17836_i];
					{
						XyChartShape owned = shape.copy();
						owned.owners = <String>[owner];
						drawn.add(owned);
					}
				}
			} else {
				XyChartShape shape = this.bar(plot, finalData, xAxis, i);
				List<String> owners = <String>[];
				for (int k = 0; k < shape.rects.length; k++) {
					String id = XyChartAnimation.barId(bars++);
					owners.add(id);
					XyChartRect rect = shape.rects[k];
					double? t17837_p;
					if ((t17837_p = plot.data.data[k].$2) != null) {
						this.bars[id] = this.chart.horizontal ? (BarGeometry(rect.y + (rect.height / 2.0), rect.height, true, this._rect.X, this._rect.X + this._rect.Width, (double v) => yAxis.scaleNumber(v), plot.color, t17837_p!)) : (BarGeometry(rect.x + (rect.width / 2.0), rect.width, false, this._rect.Y + this._rect.Height, this._rect.Y, (double v) => yAxis.scaleNumber(v), plot.color, t17837_p!));
					}
				}
				XyChartShape barShape = shape.copy();
				barShape.owners = owners;
				drawn.add(barShape);
			}
		}
		return drawn;
	}

	List<XyChartShape> line(XyChartLayoutStepPlot plot, List<(double, double)> finalData, int index) {
		List<XyChartShape> shapes = <XyChartShape>[];
		if (finalData.length == 0) {
			return shapes;
		}
		List<PathPoint> points = <PathPoint>[];
		List<(double, double)> t17838_l = finalData;
		int t17839_n = t17838_l.length;
		for (int t17840_i = 0; t17840_i < t17839_n; t17840_i++) {
			(double, double) t17841_e = t17838_l[t17840_i];
			double px = t17841_e.$1;
			double py = t17841_e.$2;
			{
				PathPoint point = this.chart.horizontal ? (PathPoint.ofDoubleDouble(py, px)) : (PathPoint.ofDoubleDouble(px, py));
				if (point.x.isNaN || point.y.isNaN) {
					break;
				}
				points.add(point);
			}
		}
		List<PathPoint?> t17842_a = List<PathPoint?>.of(<PathPoint?>[...points], growable: false);
		String d = CurveWriter.toString_(5, t17842_a, 0, t17842_a.length);
		shapes.add(XyChartShape.ofPaths(<String>["plot", "line-plot-${index}"], <XyChartPath>[XyChartPath(d, null, plot.color, 2.0, points)]));
		List<String>? pointLabels = null;
		if (((pointLabels = plot.data.pointLabels) != null) && (pointLabels!.length > 0)) {
			List<XyChartText> texts = <XyChartText>[];
			for (int i = 0; i < finalData.length; i++) {
				String label = (i < pointLabels!.length) ? pointLabels![i] : "";
				if (label.length == 0) {
					continue;
				}
				(double, double) t17845_t = finalData[i];
				double px = t17845_t.$1;
				double py = t17845_t.$2;
				texts.add(this.chart.horizontal ? (XyChartText(label, py + 10.0, px, plot.color, 12.0, 0.0, "middle", "left")) : (XyChartText(label, px, py - 10.0, plot.color, 12.0, 0.0, "middle", "center")));
			}
			if (texts.length > 0) {
				shapes.add(XyChartShape.ofTexts(<String>["plot", "line-plot-${index}", "labels"], texts));
			}
		}
		return shapes;
	}

	XyChartShape bar(XyChartLayoutStepPlot plot, List<(double, double)> finalData, XyChartDrawnAxis xAxis, int index) {
		double barWidth = math.min(xAxis.outerPadding * 2.0, xAxis.tickDistance()) * 0.95;
		double half = barWidth / 2.0;
		List<XyChartRect> rects = finalData.map(((double, double) data) => this.chart.horizontal ? (XyChartRect(this._rect.X, data.$1 - half, data.$2 - this._rect.X, barWidth, plot.color, plot.color, 0.0)) : (XyChartRect(data.$1 - half, data.$2, barWidth, (this._rect.Y + this._rect.Height) - data.$2, plot.color, plot.color, 0.0))).toList();
		return XyChartShape.ofRects(<String>["plot", "bar-plot-${index}"], rects);
	}
}
