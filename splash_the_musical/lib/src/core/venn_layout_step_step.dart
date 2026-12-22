// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class VennLayoutStepStep {
	late VennDocument document;
	late DiagramRenderContext context;
	final List<CssRule> _rules = <CssRule>[];
	MermaidValue? _variables = null;

	VennLayoutStepStep(VennDocument document, DiagramRenderContext context) {
		this.document = document;
		this.context = context;
		this._variables = context.config.themeVariables;
	}

	VennLayout run() {
		MermaidConfig config = this.context.config;
		VennDiagramConfig venn = config.venn;
		double width = venn.width ?? 800.0;
		double height = venn.height ?? 450.0;
		double scale = width / 1600.0;
		String? title = this.document.diagramTitle;
		double titleHeight = ((title ?? "").isEmpty) ? 0.0 : (48.0 * scale);
		double chartHeight = height - titleHeight;
		List<String> themeColors = <String>[];
		List<String?> t17127_a = VennLayoutStep.PaletteNames;
		int t17128_o = 0;
		int t17129_n = VennLayoutStep.PaletteNames.length;
		for (int t17130_i = 0; t17130_i < t17129_n; t17130_i++) {
			String name = t17127_a[t17128_o + t17130_i]!;
			{
				String? color = null;
				if ((color = this.truthy(name)) != null) {
					themeColors.add(color!);
				}
			}
		}
		Map<String, Map<String, String>> styleByKey = this.styleByKey();
		List<VennLayoutStepRenderSet> renderSets = VennLayoutStep.renderSets(this.document);
		int setCount = 0;
		List<VennLayoutStepRenderSet> t17132_l = renderSets;
		int t17133_n = t17132_l.length;
		for (int t17134_i = 0; t17134_i < t17133_n; t17134_i++) {
			VennLayoutStepRenderSet set = t17132_l[t17134_i];
			{
				if (set.sets.length == 1) {
					setCount++;
				}
			}
		}
		ResourceGuard.nodesAfterLayout((renderSets.length) + (((setCount) * (setCount - 1)) ~/ 2), this.context.limits);
		VennTitleDrawing? titleDrawing = null;
		if (!((title ?? "").isEmpty)) {
			VennLayoutStepInlineStyle titleStyle = VennLayoutStepInlineStyle();
			titleStyle.set("fill", this.truthy("vennTitleTextColor") ?? this.value("titleColor"));
			titleDrawing = VennTitleDrawing(title!, width / 2.0, 32.0 * scale, "${JsNumber.toString_(32.0 * scale)}px", this.rule("text", titleStyle));
		}
		List<VennArea> areas = <VennArea>[];
		List<VennLayoutStepRenderSet> t17135_l = renderSets;
		int t17136_n = t17135_l.length;
		for (int t17137_i = 0; t17137_i < t17136_n; t17137_i++) {
			VennLayoutStepRenderSet set = t17135_l[t17137_i];
			{
				areas.add(VennArea(set.sets, set.size));
			}
		}
		Checkpoint checkpoint = this.context.checkpoint;
		void Function()? check = checkpoint.isActive ? (() => checkpoint.check(0, 0)) : null;
		Mulberry32 t17138_d = Mulberry32(1);
		VennSolution chart = layout$.VennLayout.chart(areas, width, chartHeight, 15.0, t17138_d.next, check);
		Mulberry32 t17139_d = Mulberry32(1);
		VennSolution layout = layout$.VennLayout.layout(areas, width, chartHeight, venn.padding ?? 15.0, t17139_d.next, check);
		List<VennAreaDrawing> drawn = this.areas(renderSets, chart, layout, HandDrawn.for_(config, this.context), themeColors, styleByKey, scale);
		List<VennTextAreaDrawing>? textAreas = (this.document.texts.length > 0) ? this.textAreas(renderSets, layout, styleByKey, scale) : null;
		VennLayout t17140_new = VennLayout(width, (!(venn.useMaxWidth ?? true)) ? height : null, SvgViewBox.ofDoubleDoubleDoubleDouble(0.0, 0.0, width, height), this._rules);
		t17140_new.title = titleDrawing;
		t17140_new.offsetY = titleHeight;
		t17140_new.areas = drawn;
		t17140_new.textAreas = textAreas ?? (<VennTextAreaDrawing>[]);
		t17140_new.hasTextNodes = textAreas != null;
		return t17140_new;
	}

	List<VennAreaDrawing> areas(List<VennLayoutStepRenderSet> renderSets, VennSolution chart, VennSolution layout, HandDrawn? hand, List<String> themeColors, Map<String, Map<String, String>> styleByKey, double scale) {
		Set<String> removed = VennLayoutStep.removed(renderSets);
		List<VennLayoutStepRenderSet> data = <VennLayoutStepRenderSet>[];
		List<VennLayoutStepRenderSet> t17141_l = renderSets;
		int t17142_n = t17141_l.length;
		for (int t17143_i = 0; t17143_i < t17142_n; t17143_i++) {
			VennLayoutStepRenderSet set = t17141_l[t17143_i];
			{
				if (!VennLayoutStep.namesAny(set.sets, removed)) {
					data.add(set);
				}
			}
		}
		JsObject<String> labels = JsObject<String>();
		List<VennLayoutStepRenderSet> t17144_l = data;
		int t17145_n = t17144_l.length;
		for (int t17146_i = 0; t17146_i < t17145_n; t17146_i++) {
			VennLayoutStepRenderSet datum = t17144_l[t17146_i];
			{
				String key = StringJoin.joinCharIEnumerable(44, datum.sets);
				if ((!((datum.label ?? "").isEmpty)) && (key != "__proto__")) {
					labels.setItem(key, datum.label!);
				}
			}
		}
		JsObject<String> colours = JsObject<String>();
		int colourIndex = 0;
		String? colourFn(String key) {
			if (colours.in_(key)) {
				List<String?> known = List<String?>.filled(1, null);
				return colours.tryGetValue(key, known) ? known[0]! : null;
			}
			JsObject<String> t17147_v = colours;
			String t17148_v = key;
			String t17149_v = VennLayoutStep.Category10[colourIndex]!;
			t17147_v.setItem(t17148_v, t17149_v);
			String colour = t17149_v;
			colourIndex = (colourIndex + 1).remainder(VennLayoutStep.Category10.length);
			return colour;
		}
		List<String?> vennColours = List<String?>.filled(data.length, null);
		for (int i = 0; i < data.length; i++) {
			if (data[i].sets.length == 1) {
				vennColours[i] = colourFn(data[i].sets[0]);
			}
		}
		bool themeDark = Khroma.isDark(this.truthy("background") ?? "#f4f4f4");
		String fontSize = "${JsNumber.toString_(48.0 * scale)}px";
		List<VennAreaDrawing> drawn = <VennAreaDrawing>[];
		List<(int, String)> crossHatched = <(int, String)>[];
		int circleIndex = 0;
		for (int n = 0; n < data.length; n++) {
			VennLayoutStepRenderSet datum = data[n];
			String key = StringJoin.joinCharIEnumerable(44, datum.sets);
			String label = VennLayoutStepStep.words(VennLayoutStepStep.label(labels, datum, key));
			List<VennCircleState> circles = <VennCircleState>[];
			List<String> t17150_l = datum.sets;
			int t17151_n = t17150_l.length;
			for (int t17152_i = 0; t17152_i < t17151_n; t17152_i++) {
				String set = t17150_l[t17152_i];
				{
					circles.add(chart.circles.getItem(set));
				}
			}
			List<VennArc> arcs = <VennArc>[];
			CircleIntersection.intersectionArea(circles, arcs);
			VennTextCentre centre = chart.textCentres.getItem(key);
			Map<String, String>? custom = styleByKey[StringJoin.joinCharIEnumerable(124, datum.sets)];
			VennLayoutStepInlineStyle pathStyle = VennLayoutStepInlineStyle();
			VennLayoutStepInlineStyle textStyle = VennLayoutStepInlineStyle();
			pathStyle.set("fill-opacity", "0");
			RoughDrawable? rough = null;
			String? fill = null;
			String? fillOpacity = null;
			String className;
			if (datum.sets.length == 1) {
				int i = circleIndex++;
				pathStyle.set("fill", vennColours[n]);
				pathStyle.set("fill-opacity", ".25");
				textStyle.set("fill", vennColours[n]);
				String? paletteColor = (themeColors.length > 0) ? themeColors[i.remainder(themeColors.length)] : null;
				String? baseColor = VennLayoutStepStep.nonEmpty(custom, "fill") ?? (paletteColor ?? this.value("primaryColor"));
				fill = baseColor;
				fillOpacity = ((custom == null) ? null : (custom!["fill-opacity"])) ?? "0.1";
				String? strokeColor = VennLayoutStepStep.nonEmpty(custom, "stroke") ?? baseColor;
				String strokeWidth = VennLayoutStepStep.nonEmpty(custom, "stroke-width") ?? JsNumber.toString_(5.0 * scale);
				if (hand != null) {
					List<VennCircleState?> circle = List<VennCircleState?>.filled(1, null);
					if (layout.circles.tryGetValue(datum.sets[0], circle)) {
						RoughOptions t17153_new = hand!.defaults().copy();
						t17153_new.roughness = 0.7;
						t17153_new.fill = Khroma.transparentize(baseColor ?? "undefined", 0.7);
						t17153_new.fillStyle = "hachure";
						t17153_new.fillWeight = 2.0;
						t17153_new.hachureGap = 8.0;
						t17153_new.hachureAngle = ((-41) + (i * 60)).toDouble();
						t17153_new.stroke = strokeColor ?? "undefined";
						t17153_new.strokeWidth = SankeyNumber.parseFloat(chars(strokeWidth), 0, strokeWidth.length);
						rough = RoughGenerator.circle(circle[0]!.X, circle[0]!.Y, circle[0]!.Radius * 2.0, t17153_new);
					}
				} else {
					pathStyle.set("fill", baseColor);
					pathStyle.set("fill-opacity", fillOpacity!);
					pathStyle.set("stroke", strokeColor);
					pathStyle.set("stroke-width", strokeWidth);
					pathStyle.set("stroke-opacity", "0.95");
				}
				String textColor = VennLayoutStepStep.nonEmpty(custom, "color") ?? (themeDark ? Khroma.lighten(baseColor ?? "undefined", 30.0) : Khroma.darken(baseColor ?? "undefined", 30.0));
				textStyle.set("font-size", fontSize);
				textStyle.set("fill", textColor);
				className = "venn-area venn-circle venn-set-${(i.remainder(8)).toString()}";
			} else {
				textStyle.set("fill", "#444");
				textStyle.set("font-size", fontSize);
				textStyle.set("fill", ((custom == null) ? null : (custom!["color"])) ?? (this.value("vennSetTextColor") ?? (this.value("primaryTextColor") ?? this.value("textColor"))));
				if (hand == null) {
					pathStyle.set("fill-opacity", (VennLayoutStepStep.nonEmpty(custom, "fill") != null) ? "1" : "0");
					pathStyle.set("fill", ((custom == null) ? null : (custom!["fill"])) ?? "transparent");
				} else {
					String? customFill = null;
					if ((customFill = VennLayoutStepStep.nonEmpty(custom, "fill")) != null) {
						crossHatched.add((drawn.length, customFill!));
					}
				}
				className = "venn-area venn-intersection";
			}
			VennAreaDrawing t17155_new = VennAreaDrawing(datum.sets, className, VennPath.ofIReadOnlyList(arcs), this.rule("path", pathStyle), label, centre.x.floorToDouble(), centre.y.floorToDouble(), this.rule("text", textStyle));
			t17155_new.rough = rough;
			t17155_new.fill = fill;
			t17155_new.fillOpacity = fillOpacity;
			drawn.add(t17155_new);
		}
		List<(int, String)> t17156_l = crossHatched;
		int t17157_n = t17156_l.length;
		for (int t17158_i = 0; t17158_i < t17157_n; t17158_i++) {
			(int, String) t17159_e = t17156_l[t17158_i];
			int index = t17159_e.$1;
			String fill = t17159_e.$2;
			{
				VennAreaDrawing area = drawn[index];
				String pathText = SvgText.format<VennPath>(area.path);
				RoughOptions options = hand!.defaults().copy();
				options.roughness = 0.7;
				options.fill = Khroma.transparentize(fill!, 0.3);
				options.fillStyle = "cross-hatch";
				options.fillWeight = 2.0;
				options.hachureGap = 6.0;
				options.hachureAngle = 60.0;
				options.stroke = "none";
				RoughDrawable path = RoughGenerator.path(pathText, options);
				VennAreaDrawing roughArea = area.copy();
				roughArea.rough = path;
				drawn[index] = roughArea;
			}
		}
		return drawn;
	}

	List<VennTextAreaDrawing> textAreas(List<VennLayoutStepRenderSet> renderSets, VennSolution layout, Map<String, Map<String, String>> styleByKey, double scale) {
		Map<String, VennLayoutStepRenderSet> areaByKey = <String, VennLayoutStepRenderSet>{};
		List<VennLayoutStepRenderSet> t17160_l = renderSets;
		int t17161_n = t17160_l.length;
		for (int t17162_i = 0; t17162_i < t17161_n; t17162_i++) {
			VennLayoutStepRenderSet set = t17160_l[t17162_i];
			{
				areaByKey[StringJoin.joinCharIEnumerable(124, set.sets)] = set;
			}
		}
		Map<String, List<VennText>> nodesByArea = <String, List<VennText>>{};
		List<String> order = <String>[];
		List<VennText> t17163_l = this.document.texts;
		int t17164_n = t17163_l.length;
		for (int t17165_i = 0; t17165_i < t17164_n; t17165_i++) {
			VennText node = t17163_l[t17165_i];
			{
				List<String?> sets = List<String?>.of(node.sets, growable: false);
				ArraySort.sortTSpanComparison<String>(sets, 0, sets.length, (String t17166_a, String t17167_b) => StringCompareOrdinal.compareOrdinalStringString(t17166_a, t17167_b));
				String key = StringJoin.joinCharStringArray(124, sets);
				List<List<VennText>?> nodes = List<List<VennText>?>.filled(1, null);
				if (!(dictionaryTryGetValue<String, List<VennText>>(nodesByArea, key, nodes, null))) {
					nodesByArea[key] = nodes[0] = <VennText>[];
					order.add(key);
				}
				nodes[0]!.add(node);
			}
		}
		bool debug = this.context.config.venn.useDebugLayout ?? false;
		double areaFontSize = 40.0 * scale;
		FontSpec font = FontSpec.ofStringDoubleIntFontStyle(this.fontFamily(), areaFontSize, 400, 0);
		String fontSizeText = "${JsNumber.toString_(areaFontSize)}px";
		List<VennTextAreaDrawing> result = <VennTextAreaDrawing>[];
		List<String> t17168_l = order;
		int t17169_n = t17168_l.length;
		for (int t17170_i = 0; t17170_i < t17169_n; t17170_i++) {
			String key = t17168_l[t17170_i];
			{
				List<VennLayoutStepRenderSet?> area = List<VennLayoutStepRenderSet?>.filled(1, null);
				List<VennTextCentre?> text = List<VennTextCentre?>.filled(1, null);
				if ((!(dictionaryTryGetValue<String, VennLayoutStepRenderSet>(areaByKey, key, area, null))) || (!layout.textCentres.tryGetValue(StringJoin.joinCharIEnumerable(44, area[0]!.sets), text))) {
					continue;
				}
				List<VennText> nodes = dictionaryGet<String, List<VennText>>(nodesByArea, key);
				double minCircleRadius = double.infinity;
				double innerRadiusRaw = double.infinity;
				List<String> t17171_l = area[0]!.sets;
				int t17172_n = t17171_l.length;
				for (int t17173_i = 0; t17173_i < t17172_n; t17173_i++) {
					String set = t17171_l[t17173_i];
					{
						VennCircleState circle = layout.circles.getItem(set);
						minCircleRadius = math.min(minCircleRadius, circle.Radius);
						innerRadiusRaw = math.min(innerRadiusRaw, circle.Radius - JsMath.hypot(text[0]!.x - circle.X, text[0]!.y - circle.Y));
					}
				}
				double innerRadius = innerRadiusRaw.isFinite ? math.max(0.0, innerRadiusRaw) : 0.0;
				if ((innerRadius == 0.0) && minCircleRadius.isFinite) {
					innerRadius = minCircleRadius * 0.6;
				}
				double innerWidth = math.max(80.0 * scale, (innerRadius * 2.0) * 0.95);
				double innerHeight = math.max(60.0 * scale, (innerRadius * 2.0) * 0.95);
				double labelOffsetBase = (!((area[0]!.label ?? "").isEmpty)) ? math.min(32.0 * scale, innerRadius * 0.25) : 0.0;
				double labelOffset = labelOffsetBase + ((nodes.length <= 2) ? (30.0 * scale) : 0.0);
				double startX = text[0]!.x - (innerWidth / 2.0);
				double startY = (text[0]!.y - (innerHeight / 2.0)) + labelOffset;
				int cols = math.max(1, math.sqrt(nodes.length.toDouble()).ceilToDouble().toInt());
				int rows = math.max(1, ((nodes.length.toDouble()) / (cols.toDouble())).ceilToDouble().toInt());
				double cellWidth = innerWidth / (cols.toDouble());
				double cellHeight = innerHeight / (rows.toDouble());
				List<VennTextNodeDrawing> drawnNodes = <VennTextNodeDrawing>[];
				for (int i = 0; i < nodes.length; i++) {
					this.context.checkpoint.check(0, 0);
					int col = i.remainder(cols);
					int row = i ~/ cols;
					double x = startX + (cellWidth * ((col.toDouble()) + 0.5));
					double y = startY + (cellHeight * ((row.toDouble()) + 0.5));
					double boxWidth = cellWidth * 0.9;
					double boxHeight = cellHeight * 0.9;
					VennLayoutStepInlineStyle style = VennLayoutStepInlineStyle();
					Map<String, String>? nodeStyle = styleByKey[nodes[i].id];
					style.set("fill", (nodeStyle == null) ? null : (nodeStyle!["color"]));
					drawnNodes.add(VennTextNodeDrawing(x - (boxWidth / 2.0), y - (boxHeight / 2.0), boxWidth, boxHeight, this.lines(nodes[i].label ?? nodes[i].id, font, boxWidth, y), this.rule("text", style), debug ? (VennDebugCell(startX + (cellWidth * (col.toDouble())), startY + (cellHeight * (row.toDouble())), cellWidth, cellHeight, scale)) : null));
				}
				VennDebugCircle? debugCircle = debug ? (VennDebugCircle(text[0]!.x, text[0]!.y, innerRadius, scale)) : null;
				VennTextAreaDrawing t17174_new = VennTextAreaDrawing(fontSizeText, debugCircle, drawnNodes);
				t17174_new.sets = area[0]!.sets;
				result.add(t17174_new);
			}
		}
		return result;
	}

	List<(String, double)> lines(String text, FontSpec font, double width, double middle) {
		ITextMeasurer measurer = this.context.textMeasurer;
		List<String> lines = <String>[];
		String line = "";
		Uint16List t17175_a = chars(text);
		int t17176_o = 0;
		int t17177_n = text.length;
		Uint16List t17178_a = chars(" \t\n\u000c\r");
		int t17179_o = 0;
		int t17180_n = 5;
		int t17181_s = 0;
		int t17182_e = CharSpan.splitAnyEnd(t17175_a, t17176_o, t17177_n, t17181_s, t17178_a, t17179_o, t17180_n);
		for (; t17181_s <= t17177_n; t17181_s = t17182_e + 1, t17182_e = CharSpan.splitAnyEnd(t17175_a, t17176_o, t17177_n, t17181_s, t17178_a, t17179_o, t17180_n)) {
			{
				String word = text.substring(t17181_s, t17182_e);
				if (word.length == 0) {
					continue;
				}
				String candidate = (line.length == 0) ? word : "${line} ${word}";
				if ((line.length > 0) && (measurer.measure(chars(candidate), 0, candidate.length, font).width > width)) {
					lines.add(line);
					line = word;
				} else {
					line = candidate;
				}
			}
		}
		if ((line.length > 0) || (lines.length == 0)) {
			lines.add(line);
		}
		TextMetrics metrics = measurer.measure(chars(""), 0, 0, font);
		double ascent = JsMath.round(metrics.ascent);
		double lineHeight = ascent + JsMath.round(metrics.descent);
		double top = middle - (((lines.length.toDouble()) * lineHeight) / 2.0);
		List<(String, double)> result = <(String, double)>[];
		for (int i = 0; i < lines.length; i++) {
			result.add((lines[i], (top + ((i.toDouble()) * lineHeight)) + ascent));
		}
		return result;
	}

	static String label(JsObject<String> labels, VennLayoutStepRenderSet datum, String key) {
		List<String?> label = List<String?>.filled(1, null);
		if (labels.tryGetValue(key, label)) {
			return label[0]!;
		}
		if (labels.in_(key)) {
			throw VennException("label.split is not a function");
		}
		return (datum.sets.length == 1) ? datum.sets[0] : "";
	}

	static String words(String label) {
		int start = 0;
		List<String> words = <String>[];
		for (int i = 0; i <= label.length; i++) {
			if ((i == label.length) || VennLayoutStepStep.isJsSpace(label.codeUnitAt(i))) {
				if (i > start) {
					words.add(label.substring(start, i));
				}
				start = i + 1;
			}
		}
		return (words.length == 1) ? words[0] : StringJoin.joinCharIEnumerable(32, words);
	}

	static bool isJsSpace(int c) {
		return (c == 65279) || ((c != 133) && CharIsWhiteSpace.isWhiteSpace(c));
	}

	Map<String, Map<String, String>> styleByKey() {
		Map<String, Map<String, String>> result = <String, Map<String, String>>{};
		List<VennStyle> t17183_l = this.document.styles;
		int t17184_n = t17183_l.length;
		for (int t17185_i = 0; t17185_i < t17184_n; t17185_i++) {
			VennStyle style = t17183_l[t17185_i];
			{
				List<String?> targets = List<String?>.of(style.targets, growable: false);
				ArraySort.sortTSpanComparison<String>(targets, 0, targets.length, (String t17186_a, String t17187_b) => StringCompareOrdinal.compareOrdinalStringString(t17186_a, t17187_b));
				String key = StringJoin.joinCharStringArray(124, targets);
				List<Map<String, String>?> properties = List<Map<String, String>?>.filled(1, null);
				if (!(dictionaryTryGetValue<String, Map<String, String>>(result, key, properties, null))) {
					result[key] = properties[0] = <String, String>{};
				}
				List<VennStyleProperty> t17188_l = style.properties;
				int t17189_n = t17188_l.length;
				for (int t17190_i = 0; t17190_i < t17189_n; t17190_i++) {
					VennStyleProperty property = t17188_l[t17190_i];
					{
						properties[0]![property.name] = property.value;
					}
				}
			}
		}
		return result;
	}

	static String? nonEmpty(Map<String, String>? style, String name) {
		String? value = null;
		return (((value = (style == null) ? null : (style![name])) != null) && (value!.length > 0)) ? value! : null;
	}

	String? rule(String element, VennLayoutStepInlineStyle style) {
		if (style.isEmpty) {
			return null;
		}
		String name = "stm-style-${this._rules.length.toString()}";
		this._rules.add(CssStyleRule.ofIReadOnlyListCssDeclarationSpan(<CssSelector>[CssSelector.parse("${element}.${name}")], style.declarations, 0, style.declarations.length));
		return name;
	}

	String fontFamily() {
		return StringTrim.trimEndStringChar(this.value("fontFamily") ?? (this.context.config.fontFamily ?? ""), 59);
	}

	String? value(String name) {
		MermaidValue? value = null;
		MermaidValue? t17193_p;
		return ((((t17193_p = this._variables) != null) && (t17193_p!.kind == 5)) && (((value = this._variables!.getItem(name)) != null) && (value!.kind == 3))) ? value!.string : null;
	}

	String? truthy(String name) {
		String? value = null;
		return (((value = this.value(name)) != null) && (value!.length > 0)) ? value! : null;
	}
}
