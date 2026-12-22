// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class XyChartLayoutStepLegend {
	late XyChartTextMeasure measure;
	late XyChartLayoutStepChart chart;
	String? textColor = null;
	XyChartBounds _rect = XyChartBounds();
	List<XyChartLayoutStepPlot> _visible = <XyChartLayoutStepPlot>[];

	XyChartLayoutStepLegend(XyChartTextMeasure measure, XyChartLayoutStepChart chart, String? textColor) {
		this.measure = measure;
		this.chart = chart;
		this.textColor = textColor;
	}

	double get markerSize {
		return this.chart.legendFontSize * 0.75;
	}

	double get markerSpacing {
		return this.chart.legendFontSize * 0.35;
	}

	double get itemSpacing {
		return this.chart.legendFontSize * 0.5;
	}

	void setBoundingBoxXY(double x, double y) {
		this._rect.X = x;
		this._rect.Y = y;
	}

	(double, double) calculateSpace(double width, double height) {
		this._visible = this.chart.showLegend ? this.chart.plots.where((XyChartLayoutStepPlot p) => p.data.title.length > 0).toList() : (<XyChartLayoutStepPlot>[]);
		if (this._visible.length == 0) {
			this._rect.Width = 0.0;
			this._rect.Height = 0.0;
			return (0.0, 0.0);
		}
		double fontSize = this.chart.legendFontSize;
		List<String?> titles = List<String?>.filled(this._visible.length, null);
		for (int i = 0; i < this._visible.length; i++) {
			titles[i] = this._visible[i].data.title;
		}
		(double, double) t17833_t = this.measure.max(titles.cast<String>(), fontSize);
		double text_1 = t17833_t.$1;
		double text_2 = t17833_t.$2;
		double widthRequired = (((this.chart.legendPadding * 2.0) + this.markerSize) + this.markerSpacing) + text_1;
		double heightRequired = ((this.chart.legendPadding * 2.0) + ((this._visible.length.toDouble()) * fontSize)) + (((this._visible.length - 1).toDouble()) * this.itemSpacing);
		if ((widthRequired <= width) && (heightRequired <= height)) {
			this._rect.Width = widthRequired;
			this._rect.Height = heightRequired;
		} else {
			this._visible = <XyChartLayoutStepPlot>[];
			this._rect.Width = 0.0;
			this._rect.Height = 0.0;
		}
		return (this._rect.Width, this._rect.Height);
	}

	List<XyChartShape> drawables() {
		if (this._visible.length == 0) {
			return <XyChartShape>[];
		}
		double fontSize = this.chart.legendFontSize;
		double markerSize = this.markerSize;
		double rowHeight = fontSize + this.itemSpacing;
		double startX = this._rect.X + this.chart.legendPadding;
		double startY = this._rect.Y + this.chart.legendPadding;
		List<XyChartRect> bars = <XyChartRect>[];
		List<XyChartPath> lines = <XyChartPath>[];
		List<XyChartText> texts = <XyChartText>[];
		for (int i = 0; i < this._visible.length; i++) {
			XyChartLayoutStepPlot plot = this._visible[i];
			if (plot.kind == 1) {
				bars.add(XyChartRect(startX, startY + ((i.toDouble()) * rowHeight), markerSize, markerSize, plot.color, plot.color, 0.0));
			} else {
				double markerY = (startY + ((i.toDouble()) * rowHeight)) + (markerSize / 2.0);
				lines.add(XyChartDrawnAxis.line(startX, markerY, startX + markerSize, markerY, "", plot.color, 2.0));
			}
			texts.add(XyChartText(plot.data.title, (startX + markerSize) + this.markerSpacing, (startY + ((i.toDouble()) * rowHeight)) + (markerSize / 2.0), this.textColor, fontSize, 0.0, "middle", "left"));
		}
		return <XyChartShape>[XyChartShape.ofRects(<String>["legend", "markers"], bars), XyChartShape.ofPaths(<String>["legend", "markers"], lines), XyChartShape.ofTexts(<String>["legend", "label"], texts)];
	}
}
