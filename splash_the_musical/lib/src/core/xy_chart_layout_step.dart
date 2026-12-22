// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class XyChartLayoutStep {
	static const String MissingLabelMessage = "Cannot read properties of undefined (reading 'toString')";

	static MermaidValue? get defaultTheme {
		return (MermaidValue.defaultThemeVariables == null) ? null : MermaidValue.defaultThemeVariables!.getItem("xyChart");
	}

	static XyChartLayout run(XyChartDocument document, MermaidConfig config, ITextMeasurer measurer) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		if (measurer == null) {
			throw ArgumentError("ArgumentNullException: measurer");
		}
		XyChartDb db = XyChartDb.from(document, config.xyChart.chartOrientation);
		XYChartConfig c = config.xyChart;
		MermaidValue? f = null;
		String family = (((f = (config.themeVariables == null) ? null : config.themeVariables!.getItem("fontFamily")) != null) && (f!.kind == 3)) ? f!.string : StringTrim.trimEndStringChar(config.fontFamily ?? "", 59);
		XyChartTextMeasure measure = XyChartTextMeasure(measurer, family);
		XyChartLayoutStepTheme theme = XyChartLayoutStepTheme.ofMermaidValue((config.themeVariables == null) ? null : config.themeVariables!.getItem("xyChart"));
		List<String?> palette = (theme.get("plotColorPalette") ?? "").split(String.fromCharCode(44));
		for (int i = 0; i < palette.length; i++) {
			palette[i] = StringTrim.trimString(palette[i]!);
		}
		XyChartLayoutStepChart chart = XyChartLayoutStepChart();
		chart.width = c.width ?? 700.0;
		chart.height = c.height ?? 500.0;
		chart.titleFontSize = c.titleFontSize ?? 20.0;
		chart.titlePadding = c.titlePadding ?? 10.0;
		chart.showTitle = c.showTitle ?? true;
		chart.showLegend = c.showLegend ?? true;
		chart.legendFontSize = c.legendFontSize ?? 14.0;
		chart.legendPadding = c.legendPadding ?? 10.0;
		chart.plotReservedSpacePercent = c.plotReservedSpacePercent ?? 50.0;
		chart.horizontal = db.horizontal;
		chart.title = db.title;
		for (int i = 0; i < db.plots.length; i++) {
			String? color = palette[(i == 0) ? 0 : (i.remainder(palette.length))];
			chart.plots.add(XyChartLayoutStepPlot(db.plots[i], color!));
		}
		XyChartDrawnAxis xAxis = XyChartLayoutStep.axis(db.xAxis, XyChartAxisSettings.from(c.xAxis), XyChartAxisTheme(theme.get("xAxisTitleColor"), theme.get("xAxisLabelColor"), theme.get("xAxisTickColor"), theme.get("xAxisLineColor")), measure);
		XyChartDrawnAxis yAxis = XyChartLayoutStep.axis(db.yAxis, XyChartAxisSettings.from(c.yAxis), XyChartAxisTheme(theme.get("yAxisTitleColor"), theme.get("yAxisLabelColor"), theme.get("yAxisTickColor"), theme.get("yAxisLineColor")), measure);
		XyChartLayoutStepChartTitle title = XyChartLayoutStepChartTitle(measure, chart, theme.get("titleColor"));
		XyChartLayoutStepPlotArea plot = XyChartLayoutStepPlotArea(chart);
		XyChartLayoutStepLegend legend = XyChartLayoutStepLegend(measure, chart, theme.get("legendTextColor"));
		if (chart.horizontal) {
			XyChartLayoutStep.calculateHorizontalSpace(chart, title, plot, legend, xAxis, yAxis);
		} else {
			XyChartLayoutStep.calculateVerticalSpace(chart, title, plot, legend, xAxis, yAxis);
		}
		List<XyChartShape> shapes = <XyChartShape>[];
		listAddRange(shapes, title.drawables());
		listAddRange(shapes, plot.drawables(xAxis, yAxis));
		listAddRange(shapes, legend.drawables());
		listAddRange(shapes, xAxis.drawables());
		listAddRange(shapes, yAxis.drawables());
		if (c.showDataLabel ?? false) {
			List<double?> labelData = db.plots[0].data.map(((String, double?) d) => d.$2).toList();
			for (int i = 0; i < shapes.length; i++) {
				if (shapes[i].rects.length > 0) {
					XyChartShape labelled = shapes[i].copy();
					labelled.dataLabels = XyChartLayoutStep.dataLabels(shapes[i].rects, labelData, chart.horizontal, c.showDataLabelOutsideBar ?? false, theme.get("dataLabelColor"));
					shapes[i] = labelled;
				}
			}
		}
		XyChartLayout t17803_new = XyChartLayout(chart.width, chart.height, theme.get("backgroundColor"), shapes);
		t17803_new.bars = plot.bars;
		return t17803_new;
	}

	static XyChartDrawnAxis axis(XyChartDbAxis data, XyChartAxisSettings settings, XyChartAxisTheme theme, XyChartTextMeasure measure) {
		List<String>? categories = null;
		return ((categories = data.categories) != null) ? (XyChartBandAxis(settings, theme, categories!, data.title, measure)) : (XyChartLinearAxis(settings, theme, data.min, data.max, data.title, measure));
	}

	static void calculateVerticalSpace(XyChartLayoutStepChart chart, XyChartLayoutStepChartTitle title, XyChartLayoutStepPlotArea plot, XyChartLayoutStepLegend legend, XyChartDrawnAxis xAxis, XyChartDrawnAxis yAxis) {
		double availableWidth = chart.width;
		double availableHeight = chart.height;
		double chartWidth = ((availableWidth * chart.plotReservedSpacePercent) / 100.0).floorToDouble();
		double chartHeight = ((availableHeight * chart.plotReservedSpacePercent) / 100.0).floorToDouble();
		(double, double) t17805_t = plot.calculateSpace(chartWidth, chartHeight);
		double spaceUsed_1 = t17805_t.$1;
		double spaceUsed_2 = t17805_t.$2;
		availableWidth -= spaceUsed_1;
		availableHeight -= spaceUsed_2;
		(double, double) t17806_t = title.calculateSpace(chart.width, availableHeight);
		spaceUsed_1 = t17806_t.$1;
		spaceUsed_2 = t17806_t.$2;
		double plotY = spaceUsed_2;
		availableHeight -= spaceUsed_2;
		xAxis.setAxisPosition("bottom");
		(double, double) t17807_t = xAxis.calculateSpace(availableWidth, availableHeight);
		spaceUsed_1 = t17807_t.$1;
		spaceUsed_2 = t17807_t.$2;
		availableHeight -= spaceUsed_2;
		yAxis.setAxisPosition("left");
		(double, double) t17808_t = yAxis.calculateSpace(availableWidth, availableHeight);
		spaceUsed_1 = t17808_t.$1;
		spaceUsed_2 = t17808_t.$2;
		double plotX = spaceUsed_1;
		availableWidth -= spaceUsed_1;
		(double, double) t17809_t = legend.calculateSpace(availableWidth, chartHeight);
		double legendSpace_1 = t17809_t.$1;
		double legendSpace_2 = t17809_t.$2;
		availableWidth -= legendSpace_1;
		if (availableWidth > 0.0) {
			chartWidth += availableWidth;
		}
		if (availableHeight > 0.0) {
			chartHeight += availableHeight;
		}
		plot.calculateSpace(chartWidth, chartHeight);
		plot.setBoundingBoxXY(plotX, plotY);
		title.alignTo(plotX, plotX + chartWidth);
		legend.setBoundingBoxXY(plotX + chartWidth, plotY + math.max((chartHeight - legendSpace_2) / 2.0, 0.0));
		xAxis.setRange(plotX, plotX + chartWidth);
		xAxis.setBoundingBoxXY(plotX, plotY + chartHeight);
		yAxis.setRange(plotY, plotY + chartHeight);
		yAxis.setBoundingBoxXY(0.0, plotY);
		if (chart.plots.any((XyChartLayoutStepPlot p) => p.kind == 1)) {
			xAxis.recalculateOuterPaddingToDrawBar();
		}
	}

	static void calculateHorizontalSpace(XyChartLayoutStepChart chart, XyChartLayoutStepChartTitle title, XyChartLayoutStepPlotArea plot, XyChartLayoutStepLegend legend, XyChartDrawnAxis xAxis, XyChartDrawnAxis yAxis) {
		double availableWidth = chart.width;
		double availableHeight = chart.height;
		double chartWidth = ((availableWidth * chart.plotReservedSpacePercent) / 100.0).floorToDouble();
		double chartHeight = ((availableHeight * chart.plotReservedSpacePercent) / 100.0).floorToDouble();
		(double, double) t17810_t = plot.calculateSpace(chartWidth, chartHeight);
		double spaceUsed_1 = t17810_t.$1;
		double spaceUsed_2 = t17810_t.$2;
		availableWidth -= spaceUsed_1;
		availableHeight -= spaceUsed_2;
		(double, double) t17811_t = title.calculateSpace(chart.width, availableHeight);
		spaceUsed_1 = t17811_t.$1;
		spaceUsed_2 = t17811_t.$2;
		double titleYEnd = spaceUsed_2;
		availableHeight -= spaceUsed_2;
		xAxis.setAxisPosition("left");
		(double, double) t17812_t = xAxis.calculateSpace(availableWidth, availableHeight);
		spaceUsed_1 = t17812_t.$1;
		spaceUsed_2 = t17812_t.$2;
		availableWidth -= spaceUsed_1;
		double plotX = spaceUsed_1;
		yAxis.setAxisPosition("top");
		(double, double) t17813_t = yAxis.calculateSpace(availableWidth, availableHeight);
		spaceUsed_1 = t17813_t.$1;
		spaceUsed_2 = t17813_t.$2;
		availableHeight -= spaceUsed_2;
		double plotY = titleYEnd + spaceUsed_2;
		(double, double) t17814_t = legend.calculateSpace(availableWidth, chartHeight);
		double legendSpace_1 = t17814_t.$1;
		double legendSpace_2 = t17814_t.$2;
		availableWidth -= legendSpace_1;
		if (availableWidth > 0.0) {
			chartWidth += availableWidth;
		}
		if (availableHeight > 0.0) {
			chartHeight += availableHeight;
		}
		plot.calculateSpace(chartWidth, chartHeight);
		plot.setBoundingBoxXY(plotX, plotY);
		title.alignTo(plotX, plotX + chartWidth);
		legend.setBoundingBoxXY(plotX + chartWidth, plotY + math.max((chartHeight - legendSpace_2) / 2.0, 0.0));
		yAxis.setRange(plotX, plotX + chartWidth);
		yAxis.setBoundingBoxXY(plotX, titleYEnd);
		xAxis.setRange(plotY, plotY + chartHeight);
		xAxis.setBoundingBoxXY(0.0, plotY);
		if (chart.plots.any((XyChartLayoutStepPlot p) => p.kind == 1)) {
			xAxis.recalculateOuterPaddingToDrawBar();
		}
	}

	static List<XyChartDataLabel> dataLabels(List<XyChartRect> rects, List<double?> labelData, bool horizontal, bool outside, String? fill) {
		List<(XyChartRect, String)> items = <(XyChartRect, String)>[];
		for (int i = 0; i < rects.length; i++) {
			double? t17815_p = null;
			if ((i >= labelData.length) || ((t17815_p = labelData[i]) == null)) {
				throw MermaidParseException.ofMermaidDiagnostic(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(0, "Cannot read properties of undefined (reading 'toString')", 0, 0));
			}
			XyChartRect data = rects[i];
			if ((data.width > 0.0) && (data.height > 0.0)) {
				items.add((data, JsNumber.toString_(t17815_p!)));
			}
		}
		List<XyChartDataLabel> labels = <XyChartDataLabel>[];
		List<double> sizes = <double>[];
		if (horizontal) {
			double rightMargin = 10.0;
			bool fits(XyChartRect data, String label, double fontSize) => ((fontSize * (label.length.toDouble())) * 0.7) <= (data.width - 10.0);
			List<(XyChartRect, String)> t17816_l = items;
			int t17817_n = t17816_l.length;
			for (int t17818_i = 0; t17818_i < t17817_n; t17818_i++) {
				(XyChartRect, String) t17819_e = t17816_l[t17818_i];
				XyChartRect data = t17819_e.$1;
				String label = t17819_e.$2;
				{
					double fontSize = data!.height * 0.7;
					while ((!fits(data!, label!, fontSize)) && (fontSize > 0.0)) {
						fontSize -= 1.0;
					}
					sizes.add(fontSize);
				}
			}
			double size = (sizes.length == 0) ? double.infinity : XyChartLayoutStep.smallest(sizes).floorToDouble();
			List<(XyChartRect, String)> t17820_l = items;
			int t17821_n = t17820_l.length;
			for (int t17822_i = 0; t17822_i < t17821_n; t17822_i++) {
				(XyChartRect, String) t17823_e = t17820_l[t17822_i];
				XyChartRect data = t17823_e.$1;
				String label = t17823_e.$2;
				{
					double x = outside ? ((data!.x + data!.width) + 10.0) : ((data!.x + data!.width) - 10.0);
					labels.add(XyChartDataLabel(label!, x, data!.y + (data!.height / 2.0), outside ? "start" : "end", "middle", fill, size));
				}
			}
		} else {
			double yOffset = 10.0;
			bool fits2(XyChartRect data, String label, double fontSize) {
				double textWidth = (fontSize * (label.length.toDouble())) * 0.7;
				double centerX = data.x + (data.width / 2.0);
				double leftEdge = centerX - (textWidth / 2.0);
				double rightEdge = centerX + (textWidth / 2.0);
				bool horizontalFits = (leftEdge >= data.x) && (rightEdge <= (data.x + data.width));
				bool verticalFits = ((data.y + 10.0) + fontSize) <= (data.y + data.height);
				return horizontalFits && verticalFits;
			}
			List<(XyChartRect, String)> t17824_l = items;
			int t17825_n = t17824_l.length;
			for (int t17826_i = 0; t17826_i < t17825_n; t17826_i++) {
				(XyChartRect, String) t17827_e = t17824_l[t17826_i];
				XyChartRect data = t17827_e.$1;
				String label = t17827_e.$2;
				{
					double fontSize = data!.width / ((label!.length.toDouble()) * 0.7);
					while ((!fits2(data!, label!, fontSize)) && (fontSize > 0.0)) {
						fontSize -= 1.0;
					}
					sizes.add(fontSize);
				}
			}
			double size = (sizes.length == 0) ? double.infinity : XyChartLayoutStep.smallest(sizes).floorToDouble();
			List<(XyChartRect, String)> t17828_l = items;
			int t17829_n = t17828_l.length;
			for (int t17830_i = 0; t17830_i < t17829_n; t17830_i++) {
				(XyChartRect, String) t17831_e = t17828_l[t17830_i];
				XyChartRect data = t17831_e.$1;
				String label = t17831_e.$2;
				{
					double y = outside ? (data!.y - 10.0) : (data!.y + 10.0);
					labels.add(XyChartDataLabel(label!, data!.x + (data!.width / 2.0), y, "middle", outside ? "auto" : "hanging", fill, size));
				}
			}
		}
		return labels;
	}

	static double smallest(List<double> sizes) {
		double smallest = sizes[0];
		for (int i = 1; (i < sizes.length) && (!smallest.isNaN); i++) {
			if ((sizes[i] < smallest) || sizes[i].isNaN) {
				smallest = sizes[i];
			}
		}
		return smallest;
	}
}
