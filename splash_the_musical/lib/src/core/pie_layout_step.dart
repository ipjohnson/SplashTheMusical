// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class PieLayoutStep {
	static final List<String?> PaletteNames = PieLayoutStep.buildPaletteNames();

	static List<String?> buildPaletteNames() {
		return <String?>["pie1", "pie2", "pie3", "pie4", "pie5", "pie6", "pie7", "pie8", "pie9", "pie10", "pie11", "pie12"];
	}

	static PieLayout run(PieDocument document, DiagramRenderContext context) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		MermaidConfig config = context.config;
		PieDiagramConfig pieConfig = config.pie;
		MermaidValue? variables = config.themeVariables;
		MermaidValue? option(String name) => ((variables != null) && (variables!.kind == 5)) ? variables!.getItem(name) : null;
		double outerStrokeWidth = PieLayoutStep.parseFontSize(option("pieOuterStrokeWidth")) ?? 2.0;
		double textPosition = pieConfig.textPosition ?? 0.75;
		double? t13540_p;
		double innerHole = ((((t13540_p = pieConfig.donutHole) != null) && (t13540_p! > 0.0)) && (t13540_p! <= 0.9)) ? pieConfig.donutHole! : 0.0;
		double radius = (math.min(450.0, 450.0) / 2.0) - 40.0;
		double innerRadius = innerHole * radius;
		double labelRadius = radius * textPosition;
		List<(String, double)> sections = PieLayoutStep.sections(document);
		double sum = 0.0;
		List<(String, double)> t13541_l = sections;
		int t13542_n = t13541_l.length;
		for (int t13543_i = 0; t13543_i < t13542_n; t13543_i++) {
			(String, double) t13544_e = t13541_l[t13543_i];
			double value = t13544_e.$2;
			{
				sum += value;
			}
		}
		List<String?> palette = List<String?>.filled(PieLayoutStep.PaletteNames.length, null);
		for (int i = 0; i < palette.length; i++) {
			MermaidValue? color = null;
			palette[i] = ((((color = option(PieLayoutStep.PaletteNames[i]!)) != null) && (color!.kind == 3)) && SvgValues.isAllowedPaint(chars(color!.string), 0, color!.string.length)) ? color!.string : null;
		}
		MermaidValue? font = null;
		String family = StringTrim.trimEndStringChar((((font = option("fontFamily")) != null) && (font!.kind == 3)) ? font!.string : (config.fontFamily ?? ""), 59);
		double rootSize = PieLayoutStep.cssPixels(option("fontSize")) ?? 16.0;
		FontSpec titleFont = FontSpec.ofStringDoubleIntFontStyle(family, PieLayoutStep.cssPixels(option("pieTitleTextSize")) ?? rootSize, 400, 0);
		FontSpec legendFont = FontSpec.ofStringDoubleIntFontStyle(family, PieLayoutStep.cssPixels(option("pieLegendTextSize")) ?? rootSize, 400, 0);
		String? highlight = pieConfig.highlightSlice;
		List<(int, PieAngles, bool, String)> slices = <(int, PieAngles, bool, String)>[];
		List<(int, PieAngles)> t13549_l = PieLayoutStep.drawnSlices(sections);
		int t13550_n = t13549_l.length;
		for (int t13551_i = 0; t13551_i < t13550_n; t13551_i++) {
			(int, PieAngles) t13552_e = t13549_l[t13551_i];
			int index = t13552_e.$1;
			PieAngles angles = t13552_e.$2;
			{
				(String, double) t13553_t = sections[index];
				String section_1 = t13553_t.$1;
				double section_2 = t13553_t.$2;
				String className = "pieCircle";
				bool highlighted = false;
				if (highlight == "hover") {
					className = "${className} highlightedOnHover";
				} else if (highlight == section_1) {
					className = "${className} highlighted";
					highlighted = true;
				}
				slices.add((index, angles, highlighted, className));
			}
		}
		double legendHeight = 22.0;
		double totalLegendHeight = (sections.length.toDouble()) * legendHeight;
		List<String?> texts = List<String?>.filled(sections.length, null);
		List<TextMetrics?> metrics = List<TextMetrics?>.filled(sections.length, null);
		double longestTextWidth = (sections.length == 0) ? double.negativeInfinity : 0.0;
		for (int i = 0; i < sections.length; i++) {
			(String, double) t13554_t = sections[i];
			String? label = t13554_t.$1;
			double value = t13554_t.$2;
			texts[i] = document.showData ? "${label!} [${JsNumber.toString_(value)}]" : label!;
			metrics[i] = PieLayoutStep.drawn(context.textMeasurer, texts[i]!, legendFont);
			longestTextWidth = (i == 0) ? metrics[i]!.width : math.max(longestTextWidth, metrics[i]!.width);
		}
		double chartAndLegendHeight = 450.0;
		double chartAndLegendWidth = 490.0;
		double pieOffset_1 = 0.0;
		double pieOffset_2 = 0.0;
		String? pieTransform = null;
		String? legendPosition = pieConfig.legendPosition;
		(double, double) Function(int) legendAt;
		bool spaced = false;
		double legendNudge_1 = -1.0;
		double legendNudge_2 = 0.0;
		if (legendPosition == "center") {
			legendAt = (int i) => (((-longestTextWidth) / 2.0) - 22.0, ((i.toDouble()) * legendHeight) - ((legendHeight * (sections.length.toDouble())) / 2.0));
		} else if (legendPosition == "top") {
			chartAndLegendHeight += totalLegendHeight;
			legendAt = (int i) => (((-longestTextWidth) / 2.0) - 22.0, ((i.toDouble()) * legendHeight) - radius);
			spaced = true;
			legendNudge_1 = 0.0;
			legendNudge_2 = 1.0;
			double t13555_d = totalLegendHeight + legendHeight;
			pieOffset_1 = 0.0;
			pieOffset_2 = t13555_d;
			pieTransform = "translate(0, ${PieLayoutStep.n(pieOffset_2)})";
		} else if (legendPosition == "bottom") {
			chartAndLegendHeight += totalLegendHeight;
			legendAt = (int i) => (((-longestTextWidth) / 2.0) - 22.0, ((i.toDouble()) * legendHeight) - ((-radius) - legendHeight));
			legendNudge_1 = 0.0;
			legendNudge_2 = -1.0;
		} else if (legendPosition == "left") {
			chartAndLegendWidth += 22.0 + longestTextWidth;
			legendAt = (int i) => ((-radius) - 22.0, ((i.toDouble()) * legendHeight) - ((legendHeight * (sections.length.toDouble())) / 2.0));
			double t13556_d = (longestTextWidth + 18.0) + 4.0;
			pieOffset_1 = t13556_d;
			pieOffset_2 = 0.0;
			pieTransform = "translate(${PieLayoutStep.n(pieOffset_1)}, 0)";
			legendNudge_1 = 1.0;
			legendNudge_2 = 0.0;
		} else {
			chartAndLegendWidth += 22.0 + longestTextWidth;
			legendAt = (int i) => (216.0, ((i.toDouble()) * legendHeight) - ((legendHeight * (sections.length.toDouble())) / 2.0));
		}
		Map<String, int> domain = <String, int>{};
		String? colorFn(String label) => palette[(dictionaryGet<String, int>(domain, label)).remainder(palette.length)];
		for (int i = 0; i < sections.length; i++) {
			domain[sections[i].$1] = i;
		}
		List<PieSliceDrawing> slicesDrawn = <PieSliceDrawing>[];
		List<(int, PieAngles, bool, String)> t13557_l = slices;
		int t13558_n = t13557_l.length;
		for (int t13559_i = 0; t13559_i < t13558_n; t13559_i++) {
			(int, PieAngles, bool, String) t13560_e = t13557_l[t13559_i];
			int index = t13560_e.$1;
			PieAngles arc = t13560_e.$2;
			bool highlighted = t13560_e.$3;
			String className = t13560_e.$4;
			{
				(String, double) t13561_t = sections[index];
				String? label = t13561_t.$1;
				double value = t13561_t.$2;
				(double, double) t13562_t = PieArc.centroid(labelRadius, labelRadius, arc);
				double cx = t13562_t.$1;
				double cy = t13562_t.$2;
				(double, double, double, double) t13563_t = PieArc.bounds(innerRadius, radius, arc);
				double minX = t13563_t.$1;
				double minY = t13563_t.$2;
				double maxX = t13563_t.$3;
				double maxY = t13563_t.$4;
				double scale = highlighted ? 1.05 : 1.0;
				double originX = 225.0 + pieOffset_1;
				double originY = 225.0 + pieOffset_2;
				PieBox box = PieBox.ofDoubleDoubleDoubleDouble(originX + (minX * scale), originY + (minY * scale), (maxX - minX) * scale, (maxY - minY) * scale);
				PieSliceDrawing t13564_new = PieSliceDrawing(label!, PieArc.path(innerRadius, radius, arc), colorFn(label!), className!, highlighted, "${PieLayoutStep.percent(value, sum)}%", "translate(${PieLayoutStep.n(cx)},${PieLayoutStep.n(cy)})", box);
				t13564_new.bisector = PieAnimation.bisector(arc);
				slicesDrawn.add(t13564_new);
			}
		}
		Int32List drawnAt = Int32List(sections.length);
		drawnAt.fillRange(0, drawnAt.length, -1);
		for (int i = 0; i < slices.length; i++) {
			drawnAt[slices[i].$1] = i;
		}
		List<PieLegendDrawing> legend = <PieLegendDrawing>[];
		for (int i = 0; i < sections.length; i++) {
			(double, double) t13565_t = legendAt(i);
			double x = t13565_t.$1;
			double y = t13565_t.$2;
			double left = 225.0 + x;
			double top = 225.0 + y;
			TextMetrics textBox = metrics[i]!;
			double minY = math.min(top, ((top + 18.0) - 4.0) - textBox.ascent);
			double maxY = math.max(top + 18.0, ((top + 18.0) - 4.0) + textBox.descent);
			double maxX = math.max(left + 18.0, ((left + 18.0) + 4.0) + textBox.width);
			String transform = spaced ? "translate(${PieLayoutStep.n(x)}, ${PieLayoutStep.n(y)})" : "translate(${PieLayoutStep.n(x)},${PieLayoutStep.n(y)})";
			PieLegendDrawing t13566_new = PieLegendDrawing(sections[i].$1, texts[i]!, colorFn(sections[i].$1), transform, PieBox.ofDoubleDoubleDoubleDouble(left, minY, maxX - left, maxY - minY));
			t13566_new.slice = (drawnAt[i] < 0) ? null : drawnAt[i];
			legend.add(t13566_new);
		}
		String title = document.diagramTitle ?? "";
		TextMetrics titleMetrics = PieLayoutStep.drawn(context.textMeasurer, title, titleFont);
		double titleWidth = titleMetrics.width;
		double titleLeft = 225.0 - (titleWidth / 2.0);
		double titleRight = 225.0 + (titleWidth / 2.0);
		double titleBaseline = 25.0;
		PieBox? titleBox = (titleWidth > 0.0) ? (PieBox.ofDoubleDoubleDoubleDouble(titleLeft, titleBaseline - titleMetrics.ascent, titleWidth, titleMetrics.height)) : null;
		double viewBoxX = math.min(0.0, titleLeft);
		double viewBoxRight = math.max(chartAndLegendWidth, titleRight);
		double totalWidth = viewBoxRight - viewBoxX;
		PieLayout t13567_new = PieLayout(totalWidth, (!(pieConfig.useMaxWidth ?? true)) ? chartAndLegendHeight : null, SvgViewBox.ofDoubleDoubleDoubleDouble(viewBoxX, 0.0, totalWidth, chartAndLegendHeight));
		t13567_new.pieTransform = pieTransform;
		t13567_new.pieOffset = (pieOffset_1, pieOffset_2);
		t13567_new.outerCircleRadius = radius + (outerStrokeWidth / 2.0);
		t13567_new.slices = slicesDrawn;
		t13567_new.legend = legend;
		t13567_new.legendNudge = (legendNudge_1, legendNudge_2);
		t13567_new.title = title;
		t13567_new.titleBox = titleBox;
		return t13567_new;
	}

	static List<(int, PieAngles)> drawnSlices(List<(String, double)> sections) {
		double sum = 0.0;
		List<(String, double)> t13568_l = sections;
		int t13569_n = t13568_l.length;
		for (int t13570_i = 0; t13570_i < t13569_n; t13570_i++) {
			(String, double) t13571_e = t13568_l[t13570_i];
			double value = t13571_e.$2;
			{
				sum += value;
			}
		}
		List<int> shown = <int>[];
		for (int i = 0; i < sections.length; i++) {
			if (((sections[i].$2 / sum) * 100.0) >= 1.0) {
				shown.add(i);
			}
		}
		Float64List shownValues = Float64List(shown.length);
		for (int n = 0; n < shown.length; n++) {
			shownValues[n] = sections[shown[n]].$2;
		}
		List<PieAngles?> angles = PieArc.pie(shownValues);
		List<(int, PieAngles)> drawn = <(int, PieAngles)>[];
		for (int n = 0; n < shown.length; n++) {
			if (PieLayoutStep.percent(sections[shown[n]].$2, sum) != "0") {
				drawn.add((shown[n], angles[n]!));
			}
		}
		return drawn;
	}

	static List<(String, double)> sections(PieDocument document) {
		Set<String> seen = <String>{};
		List<(String, double)> sections = <(String, double)>[];
		List<PieSection> t13572_l = document.sections;
		int t13573_n = t13572_l.length;
		for (int t13574_i = 0; t13574_i < t13573_n; t13574_i++) {
			PieSection section = t13572_l[t13574_i];
			{
				if (seen.add(section.label)) {
					sections.add((section.label, section.value));
				}
			}
		}
		return sections;
	}

	static String percent(double value, double sum) {
		double percent = (value / sum) * 100.0;
		return percent.isFinite ? JsNumber.toString_(MathRound.roundIn(percent, 0, 1)) : JsNumber.toString_(percent);
	}

	static double? parseFontSize(MermaidValue? value) {
		if ((value != null) && (value!.kind == 2)) {
			return value!.number;
		}
		if (!((value != null) && (value!.kind == 3))) {
			return null;
		}
		Uint16List t13577_a = chars(value!.string);
		int t13578_p = CharSpan.trimStartCharSpan(t13577_a, 0, value!.string.length);
		int t13579_o = t13578_p ~/ 67108864;
		int t13580_n = t13578_p % 67108864;
		Uint16List span_a = t13577_a;
		int span_o = t13579_o;
		int span_n = t13580_n;
		int t13581_p = 0;
		int end = ((span_n > 0) && (((t13581_p = span_a[span_o]) == 43) || (t13581_p == 45))) ? 1 : 0;
		int digits = end;
		while ((end < span_n) && CharIsAscii.isAsciiDigit(span_a[span_o + end])) {
			end++;
		}
		Float64List number = Float64List(1);
		return ((end > digits) && (doubleTryParseSpan(span_a, span_o, end, 4, number))) ? number[0] : null;
	}

	static double? cssPixels(MermaidValue? value) {
		if (!((value != null) && (value!.kind == 3))) {
			return null;
		}
		Uint16List t13583_a = chars(value!.string);
		int t13584_p = CharSpan.trimCharSpan(t13583_a, 0, value!.string.length);
		int t13585_o = t13584_p ~/ 67108864;
		int t13586_n = t13584_p % 67108864;
		Uint16List text_a = t13583_a;
		int text_o = t13585_o;
		int text_n = t13586_n;
		Float64List pixels = Float64List(1);
		return (CharSpan.endsWithCharSpanCharSpan(text_a, text_o, text_n, chars("px"), 0, 2) && (doubleTryParseSpan(text_a, text_o, text_n - 2, 32, pixels))) ? pixels[0] : null;
	}

	static TextMetrics drawn(ITextMeasurer measurer, String text, FontSpec font) {
		Uint16List t13587_a = chars(PieLayoutStep.collapse(text));
		TextMetrics metrics = measurer.measure(t13587_a, 0, t13587_a.length, font);
		return TextMetrics.ofDoubleDoubleDouble((metrics.width * 64.0).ceilToDouble() / 64.0, JsMath.round(metrics.ascent), JsMath.round(metrics.descent));
	}

	static String collapse(String text) {
		return StringJoin.joinCharStringArray(32, StringSplit.splitStringCharArrayBoolBool(text, Uint16List.fromList([32, 9, 10, 13]), true, false));
	}

	static String n(double value) {
		return JsNumber.toString_(value);
	}
}
