// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class C4Renderer {

	static void render(C4Layout layout, SvgWriter svg, String svgId, Checkpoint checkpoint, MermaidStyles? styles, (String, ITextMeasurer)? labelBox, AnimationStylesheet? animation, StateDrawing? states, MessageDrawing? messages) {
		if (layout == null) {
			throw ArgumentError("ArgumentNullException: layout");
		}
		if (svg == null) {
			throw ArgumentError("ArgumentNullException: svg");
		}
		List<C4ShapeDrawing> shapes = <C4ShapeDrawing>[];
		if (states != null) {
			List<C4Drawing> t7823_l = layout.drawings;
			int t7824_n = t7823_l.length;
			for (int t7825_i = 0; t7825_i < t7824_n; t7825_i++) {
				C4Drawing drawing = t7823_l[t7825_i];
				{
					C4ShapeDrawing? shape = null;
					if ((shape = drawing is C4ShapeDrawing ? drawing as C4ShapeDrawing : null) != null) {
						shapes.add(shape!);
					}
				}
			}
		}
		if ((states != null) && shapes.any((C4ShapeDrawing s) => states!.drawsBehind(s.alias))) {
			svg.startElementSvgName(SvgName.G);
			svg.writeAttributeSvgNameString(SvgName.Class, "stm-replicas");
			List<C4ShapeDrawing> t7826_l = shapes;
			int t7827_n = t7826_l.length;
			for (int t7828_i = 0; t7828_i < t7827_n; t7828_i++) {
				C4ShapeDrawing shape = t7826_l[t7828_i];
				{
					states!.writeBehind(svg, shape.alias, shape.centerX, shape.centerY, shape.width, shape.height);
				}
			}
			svg.endElement();
		}
		List<C4Drawing> t7829_l = layout.drawings;
		int t7830_n = t7829_l.length;
		for (int t7831_i = 0; t7831_i < t7830_n; t7831_i++) {
			C4Drawing drawing = t7829_l[t7831_i];
			{
				checkpoint.check(0, 0);
				C4ShapeDrawing? shape = null;
				C4BoundaryDrawing? boundary = null;
				C4Drawing t7832_s = drawing;
				if ((shape = t7832_s is C4ShapeDrawing ? t7832_s as C4ShapeDrawing : null) != null) {
					svg.beginLayer(shape!.alias);
					bool animatedShape = AnimationStylesheet.startGroup(svg, (animation == null) ? null : animation!.classOf(shape!.alias, 0));
					C4Renderer.writeShape(svg, shape!, svgId);
					AnimationStylesheet.endGroup(svg, animatedShape);
					svg.endLayer();
				} else if ((boundary = t7832_s is C4BoundaryDrawing ? t7832_s as C4BoundaryDrawing : null) != null) {
					svg.beginLayer(boundary!.alias);
					bool animatedBoundary = AnimationStylesheet.startGroup(svg, (animation == null) ? null : animation!.classOf(boundary!.alias, 0));
					C4Renderer.writeBoundary(svg, boundary!);
					AnimationStylesheet.endGroup(svg, animatedBoundary);
					svg.endLayer();
				}
			}
		}
		if ((styles != null) && svg.writesFragments) {
			svg.writeFragment(styles!.markers<int>(0, (SvgWriter writer, int _) => C4Renderer.writeMarkers(writer, "\u0001")), svgId);
		} else {
			C4Renderer.writeMarkers(svg, svgId);
		}
		svg.startElementString("g");
		for (int i = 0; i < layout.rels.length; i++) {
			checkpoint.check(0, 0);
			C4RelDrawing rel = layout.rels[i];
			String id = C4Animation.relId(i);
			String? classes = (animation == null) ? null : animation!.classOf(id, 0);
			svg.beginLayer(id);
			bool animated = AnimationStylesheet.startGroup(svg, classes);
			C4Renderer.writeRel(svg, rel, svgId, labelBox == null, animated);
			if (animation != null) {
				animation!.writeTravels(svg, id);
			}
			AnimationStylesheet.endGroup(svg, animated);
			svg.endLayer();
			if (states != null) {
				states!.writeLink(svg, id, C4Animation.pathData(rel), 1.0, null);
			}
			if (messages != null) {
				messages!.writeLink(svg, id);
			}
		}
		if (labelBox != null) {
			for (int i = 0; i < layout.rels.length; i++) {
				checkpoint.check(0, 0);
				String id = C4Animation.relId(i);
				svg.beginLayer(id);
				bool animated = (layout.rels[i].texts.length > 0) && AnimationStylesheet.startGroup(svg, (animation == null) ? null : animation!.classOf(id, 0));
				List<C4TextLine> t7833_l = layout.rels[i].texts;
				int t7834_n = t7833_l.length;
				for (int t7835_i = 0; t7835_i < t7834_n; t7835_i++) {
					C4TextLine text = t7833_l[t7835_i];
					{
						C4Renderer.writeLabelBox(svg, text, labelBox!.$1, labelBox!.$2);
						C4Renderer.writeLine(svg, text);
					}
				}
				AnimationStylesheet.endGroup(svg, animated);
				svg.endLayer();
			}
		}
		svg.endElement();
		if ((states != null) && shapes.any((C4ShapeDrawing s) => states!.drawsString(s.alias))) {
			svg.startElementSvgName(SvgName.G);
			svg.writeAttributeSvgNameString(SvgName.Class, "stm-states");
			List<C4ShapeDrawing> t7836_l = shapes;
			int t7837_n = t7836_l.length;
			for (int t7838_i = 0; t7838_i < t7837_n; t7838_i++) {
				C4ShapeDrawing shape = t7836_l[t7838_i];
				{
					states!.writeOn(svg, shape.alias, shape.centerX, shape.centerY, shape.width, shape.height);
				}
			}
			svg.endElement();
		}
		if ((messages != null) && C4Renderer.drawsTokens(layout, messages!)) {
			svg.startElementSvgName(SvgName.G);
			svg.writeAttributeSvgNameString(SvgName.Class, "stm-tokens");
			for (int i = 0; i < layout.rels.length; i++) {
				messages!.writeTokens(svg, C4Animation.relId(i));
			}
			svg.endElement();
		}
		C4TextLine? title = null;
		if ((title = layout.title) != null) {
			svg.startElementString("text");
			svg.writeAttributeStringDouble("x", title!.x);
			svg.writeAttributeStringDouble("y", title!.y);
			svg.writeText(chars(title!.text), 0, title!.text.length);
			svg.endElement();
		}
	}

	static bool drawsTokens(C4Layout layout, MessageDrawing messages) {
		for (int i = 0; i < layout.rels.length; i++) {
			if (messages.drawsTokens(C4Animation.relId(i))) {
				return true;
			}
		}
		return false;
	}

	static void writeShape(SvgWriter svg, C4ShapeDrawing shape, String svgId) {
		svg.startElementString("g");
		svg.writeAttributeStringT<SvgTranslate>("transform", C4Renderer.translate(shape.centerX, shape.centerY));
		svg.startElementString("g");
		svg.writeAttributeStringString("class", (shape.styleClass == null) ? shape.classes : "${shape.classes} ${shape.styleClass!}");
		svg.writeAttributeStringString("id", "${svgId}-${shape.alias}");
		List<ShapeElement> t7840_l = shape.geometry.elements;
		int t7841_n = t7840_l.length;
		for (int t7842_i = 0; t7842_i < t7841_n; t7842_i++) {
			ShapeElement element = t7840_l[t7842_i];
			{
				C4Renderer.writeElement(svg, element, shape);
			}
		}
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "label");
		svg.writeAttributeStringT<SvgTranslate>("transform", C4Renderer.translate(shape.geometry.labelTranslate.x, shape.geometry.labelTranslate.y));
		List<C4LabelSection> t7843_l = shape.sections;
		int t7844_n = t7843_l.length;
		for (int t7845_i = 0; t7845_i < t7844_n; t7845_i++) {
			C4LabelSection section = t7843_l[t7845_i];
			{
				C4Renderer.writeSection(svg, section, shape.fontColor);
			}
		}
		svg.endElement();
		svg.endElement();
		svg.endElement();
	}

	static void writeSection(SvgWriter svg, C4LabelSection section, String fontColor) {
		svg.startElementString("g");
		svg.writeAttributeStringString("class", section.class_);
		svg.writeAttributeStringT<SvgTranslate>("transform", C4Renderer.translate(section.x, section.y));
		svg.startElementString("g");
		svg.startElementString("text");
		C4Renderer.writeFont(svg, section.font);
		C4Renderer.paint(svg, "fill", fontColor);
		double size = section.font.size;
		for (int i = 0; i < section.box.lines.length; i++) {
			List<LabelRun> line = section.box.lines[i];
			if (line.length == 0) {
				continue;
			}
			svg.startElementString("tspan");
			svg.writeAttributeStringString("class", "text-outer-tspan");
			svg.writeAttributeStringDouble("x", 0.0);
			svg.writeAttributeStringDouble("y", (((i.toDouble()) * 1.1) - 0.1) * size);
			svg.writeAttributeStringDouble("dy", 1.1 * size);
			svg.writeAttributeStringString("text-anchor", "middle");
			List<LabelRun> t7846_l = line;
			int t7847_n = t7846_l.length;
			for (int t7848_i = 0; t7848_i < t7847_n; t7848_i++) {
				LabelRun word = t7846_l[t7848_i];
				{
					svg.startElementString("tspan");
					svg.writeAttributeStringString("class", "text-inner-tspan");
					svg.writeText(chars(word.text), 0, word.text.length);
					svg.endElement();
				}
			}
			svg.endElement();
		}
		svg.endElement();
		svg.endElement();
		svg.endElement();
	}

	static void writeElement(SvgWriter svg, ShapeElement element, C4ShapeDrawing shape) {
		int t7849_s = element.kind;
		if (t7849_s == 0) {
			svg.startElementString("rect");
			svg.writeAttributeStringDouble("x", element.x);
			svg.writeAttributeStringDouble("y", element.y);
			svg.writeAttributeStringDouble("width", element.width);
			svg.writeAttributeStringDouble("height", element.height);
			if (element.rx != 0.0) {
				svg.writeAttributeStringDouble("rx", element.rx);
				svg.writeAttributeStringDouble("ry", element.ry);
			}
		} else if (t7849_s == 1) {
			svg.startElementString("polygon");
			svg.writeAttributeStringT<SvgPoints>("points", SvgPoints.ofIReadOnlyList(element.points!));
		} else if (t7849_s == 2) {
			svg.startElementString("path");
			svg.writeAttributeStringString("d", element.pathData!);
		} else if (t7849_s == 3) {
			svg.startElementString("circle");
			svg.writeAttributeStringDouble("cx", element.x);
			svg.writeAttributeStringDouble("cy", element.y);
			svg.writeAttributeStringDouble("r", element.rx);
		} else if (t7849_s == 4) {
			svg.startElementString("ellipse");
			svg.writeAttributeStringDouble("cx", element.x);
			svg.writeAttributeStringDouble("cy", element.y);
			svg.writeAttributeStringDouble("rx", element.rx);
			svg.writeAttributeStringDouble("ry", element.ry);
		} else if (t7849_s == 5) {
			svg.startElementString("line");
			svg.writeAttributeStringDouble("x1", element.x);
			svg.writeAttributeStringDouble("y1", element.y);
			svg.writeAttributeStringDouble("x2", element.width);
			svg.writeAttributeStringDouble("y2", element.height);
		} else if (t7849_s == 7) {
			svg.startElementString("g");
		} else {
			return;
		}
		String? cls = null;
		if ((cls = element.class_) != null) {
			svg.writeAttributeStringString("class", cls!);
		}
		ShapePoint? t7851_p;
		if ((t7851_p = element.translate) != null) {
			svg.writeAttributeStringT<SvgTranslate>("transform", C4Renderer.translate(t7851_p!.x, t7851_p!.y));
		}
		if (element.kind != 7) {
			C4Renderer.paint(svg, "fill", shape.fill);
			C4Renderer.paint(svg, "stroke", shape.stroke);
		}
		List<(String, String)> t7852_l = element.attributes ?? (<(String, String)>[]);
		int t7853_n = t7852_l.length;
		for (int t7854_i = 0; t7854_i < t7853_n; t7854_i++) {
			(String, String) attribute = t7852_l[t7854_i];
			{
				String name = attribute.$1;
				String value = attribute.$2;
				if ((SvgValues.WriterAttributes.contains(name) || SvgValues.isDataOrAriaName(chars(name), 0, name.length)) && SvgValues.isAllowedValueStringCharSpan(name, chars(value), 0, value.length)) {
					svg.writeAttributeStringString(name, value);
				}
			}
		}
		List<ShapeElement> t7855_l = element.children ?? (<ShapeElement>[]);
		int t7856_n = t7855_l.length;
		for (int t7857_i = 0; t7857_i < t7856_n; t7857_i++) {
			ShapeElement child = t7855_l[t7857_i];
			{
				C4Renderer.writeElement(svg, child, shape);
			}
		}
		svg.endElement();
	}

	static void writeBoundary(SvgWriter svg, C4BoundaryDrawing boundary) {
		svg.startElementString("g");
		svg.startElementString("rect");
		svg.writeAttributeStringDouble("x", boundary.x);
		svg.writeAttributeStringDouble("y", boundary.y);
		C4Renderer.paint(svg, "fill", boundary.fill);
		C4Renderer.paint(svg, "stroke", boundary.stroke);
		svg.writeAttributeStringDouble("width", boundary.width);
		svg.writeAttributeStringDouble("height", boundary.height);
		svg.writeAttributeStringDouble("rx", 2.5);
		svg.writeAttributeStringDouble("ry", 2.5);
		svg.writeAttributeStringDouble("stroke-width", 1.0);
		if (boundary.dashed) {
			svg.writeAttributeStringString("stroke-dasharray", "7.0,7.0");
		}
		svg.endElement();
		List<C4TextLine> t7858_l = boundary.texts;
		int t7859_n = t7858_l.length;
		for (int t7860_i = 0; t7860_i < t7859_n; t7860_i++) {
			C4TextLine text = t7858_l[t7860_i];
			{
				C4Renderer.writeLine(svg, text);
			}
		}
		svg.endElement();
	}

	static void writeRel(SvgWriter svg, C4RelDrawing rel, String svgId, bool texts, bool animated) {
		if (rel.isLine) {
			svg.startElementString("line");
			svg.writeAttributeStringDouble("x1", rel.start.x);
			svg.writeAttributeStringDouble("y1", rel.start.y);
			svg.writeAttributeStringDouble("x2", rel.end.x);
			svg.writeAttributeStringDouble("y2", rel.end.y);
			svg.writeAttributeStringString("stroke-width", "1");
			C4Renderer.paint(svg, "stroke", rel.stroke);
			svg.writeAttributeStringString("fill", "none");
		} else {
			svg.startElementString("path");
			svg.writeAttributeStringString("fill", "none");
			svg.writeAttributeStringString("stroke-width", "1");
			C4Renderer.paint(svg, "stroke", rel.stroke);
			svg.writeAttributeStringString("d", rel.pathData);
		}
		if (rel.arrowEnd) {
			svg.writeAttributeStringString("marker-end", "url(#${svgId}-arrowhead)");
		}
		if (rel.arrowStart) {
			svg.writeAttributeStringString("marker-start", "url(#${svgId}-arrowend)");
		}
		if (animated) {
			svg.writeAttributeStringString("data-edge", "true");
		}
		svg.endElement();
		if (!texts) {
			return;
		}
		List<C4TextLine> t7861_l = rel.texts;
		int t7862_n = t7861_l.length;
		for (int t7863_i = 0; t7863_i < t7862_n; t7863_i++) {
			C4TextLine text = t7861_l[t7863_i];
			{
				C4Renderer.writeLine(svg, text);
			}
		}
	}

	static void writeLabelBox(SvgWriter svg, C4TextLine line, String paint, ITextMeasurer measurer) {
		if (line.text.length == 0) {
			return;
		}
		TextMetrics metrics = measurer.measure(chars(line.text), 0, line.text.length, line.font);
		double height = metrics.ascent + metrics.descent;
		double x = line.x - (metrics.width / 2.0);
		double y = (line.y + line.dy) - (height / 2.0);
		svg.startElementString("path");
		SvgValueHandler t7864_h = SvgValueHandler.ofIntIntSvgWriter(6, 5, svg);
		t7864_h.appendLiteral("M");
		t7864_h.appendFormattedDouble(x);
		t7864_h.appendLiteral(",");
		t7864_h.appendFormattedDouble(y);
		t7864_h.appendLiteral("H");
		t7864_h.appendFormattedDouble(x + metrics.width);
		t7864_h.appendLiteral("V");
		t7864_h.appendFormattedDouble(y + height);
		t7864_h.appendLiteral("H");
		t7864_h.appendFormattedDouble(x);
		t7864_h.appendLiteral("Z");
		svg.writeAttributeStringSvgValueHandler("d", t7864_h);
		C4Renderer.paint(svg, "fill", paint);
		svg.endElement();
	}

	static void writeLine(SvgWriter svg, C4TextLine line) {
		svg.startElementString("text");
		svg.writeAttributeStringDouble("x", line.x);
		svg.writeAttributeStringDouble("y", line.y);
		svg.writeAttributeStringString("text-anchor", "middle");
		svg.writeAttributeStringString("dominant-baseline", "middle");
		C4Renderer.writeFont(svg, line.font);
		C4Renderer.paint(svg, "fill", line.fill);
		if (line.italic) {
			svg.writeAttributeStringString("font-style", "italic");
		}
		svg.startElementString("tspan");
		svg.writeAttributeStringDouble("dy", line.dy);
		svg.writeAttributeStringString("alignment-baseline", "mathematical");
		svg.writeText(chars(line.text), 0, line.text.length);
		svg.endElement();
		svg.endElement();
	}

	static void writeFont(SvgWriter svg, FontSpec font) {
		svg.writeAttributeStringDouble("font-size", font.size);
		int t7865_s;
		svg.writeAttributeStringString("font-weight", ((t7865_s = font.weight) == 700) ? "bold" : ((t7865_s == 400) ? "normal" : font.weight.toString()));
		if (font.family.length > 0) {
			svg.writeAttributeStringString("font-family", font.family);
		}
	}

	static void writeMarkers(SvgWriter svg, String svgId) {
		void marker(String suffix, List<(String, String)?> attributes, List<List<(String, String)?>?> paths) {
			svg.startElementString("defs");
			svg.startElementString("marker");
			svg.writeAttributeStringString("id", "${svgId}${suffix}");
			List<(String, String)?> t7866_l = attributes;
			int t7867_n = t7866_l.length;
			for (int t7868_i = 0; t7868_i < t7867_n; t7868_i++) {
				(String, String) t7869_e = t7866_l[t7868_i]!;
				String name = t7869_e.$1;
				String value = t7869_e.$2;
				{
					svg.writeAttributeStringString(name!, value!);
				}
			}
			List<List<(String, String)?>?> t7870_a = paths;
			int t7871_o = 0;
			int t7872_n = paths.length;
			for (int t7873_i = 0; t7873_i < t7872_n; t7873_i++) {
				List<(String, String)?> path = t7870_a[t7871_o + t7873_i]!;
				{
					svg.startElementString("path");
					List<(String, String)?> t7874_l = path;
					int t7875_n = t7874_l.length;
					for (int t7876_i = 0; t7876_i < t7875_n; t7876_i++) {
						(String, String) t7877_e = t7874_l[t7876_i]!;
						String name = t7877_e.$1;
						String value = t7877_e.$2;
						{
							svg.writeAttributeStringString(name!, value!);
						}
					}
					svg.endElement();
				}
			}
			svg.endElement();
			svg.endElement();
		}
		List<(String, String)?> userSpace = <(String, String)?>[("markerUnits", "userSpaceOnUse"), ("markerWidth", "12"), ("markerHeight", "12"), ("orient", "auto")];
		marker("-arrowhead", List<(String, String)?>.of(<(String, String)?>[("refX", "9"), ("refY", "5"), ...userSpace], growable: false), <List<(String, String)?>?>[<(String, String)?>[("d", "M 0 0 L 10 5 L 0 10 z")]]);
		marker("-arrowend", List<(String, String)?>.of(<(String, String)?>[("refX", "1"), ("refY", "5"), ...userSpace], growable: false), <List<(String, String)?>?>[<(String, String)?>[("d", "M 10 0 L 0 5 L 10 10 z")]]);
		marker("-crosshead", <(String, String)?>[("markerWidth", "15"), ("markerHeight", "8"), ("orient", "auto"), ("refX", "16"), ("refY", "4")], <List<(String, String)?>?>[<(String, String)?>[("fill", "black"), ("stroke", "#000000"), ("stroke-dasharray", "0, 0"), ("stroke-width", "1px"), ("d", "M 9,2 V 6 L16,4 Z")], <(String, String)?>[("fill", "none"), ("stroke", "#000000"), ("stroke-dasharray", "0, 0"), ("stroke-width", "1px"), ("d", "M 0,1 L 6,7 M 6,1 L 0,7")]]);
		marker("-filled-head", <(String, String)?>[("refX", "18"), ("refY", "7"), ("markerWidth", "20"), ("markerHeight", "28"), ("orient", "auto")], <List<(String, String)?>?>[<(String, String)?>[("d", "M 18,7 L9,13 L14,7 L9,1 Z")]]);
	}

	static void paint(SvgWriter svg, String name, String? value) {
		if ((value != null) && SvgValues.isAllowedPaint(chars(value!), 0, value!.length)) {
			svg.writeAttributeStringString(name, value!);
		}
	}

	static SvgTranslate translate(double x, double y) {
		return SvgTranslate.ofDoubleDoubleString(x, y, ", ");
	}
}
