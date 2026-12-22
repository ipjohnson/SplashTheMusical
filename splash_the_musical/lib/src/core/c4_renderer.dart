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
			List<C4Drawing> t7771_l = layout.drawings;
			int t7772_n = t7771_l.length;
			for (int t7773_i = 0; t7773_i < t7772_n; t7773_i++) {
				C4Drawing drawing = t7771_l[t7773_i];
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
			List<C4ShapeDrawing> t7774_l = shapes;
			int t7775_n = t7774_l.length;
			for (int t7776_i = 0; t7776_i < t7775_n; t7776_i++) {
				C4ShapeDrawing shape = t7774_l[t7776_i];
				{
					states!.writeBehind(svg, shape.alias, shape.centerX, shape.centerY, shape.width, shape.height);
				}
			}
			svg.endElement();
		}
		List<C4Drawing> t7777_l = layout.drawings;
		int t7778_n = t7777_l.length;
		for (int t7779_i = 0; t7779_i < t7778_n; t7779_i++) {
			C4Drawing drawing = t7777_l[t7779_i];
			{
				checkpoint.check(0, 0);
				C4ShapeDrawing? shape = null;
				C4BoundaryDrawing? boundary = null;
				C4Drawing t7780_s = drawing;
				if ((shape = t7780_s is C4ShapeDrawing ? t7780_s as C4ShapeDrawing : null) != null) {
					svg.beginLayer(shape!.alias);
					bool animatedShape = AnimationStylesheet.startGroup(svg, (animation == null) ? null : animation!.classOf(shape!.alias, 0));
					C4Renderer.writeShape(svg, shape!, svgId);
					AnimationStylesheet.endGroup(svg, animatedShape);
					svg.endLayer();
				} else if ((boundary = t7780_s is C4BoundaryDrawing ? t7780_s as C4BoundaryDrawing : null) != null) {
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
				List<C4TextLine> t7781_l = layout.rels[i].texts;
				int t7782_n = t7781_l.length;
				for (int t7783_i = 0; t7783_i < t7782_n; t7783_i++) {
					C4TextLine text = t7781_l[t7783_i];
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
			List<C4ShapeDrawing> t7784_l = shapes;
			int t7785_n = t7784_l.length;
			for (int t7786_i = 0; t7786_i < t7785_n; t7786_i++) {
				C4ShapeDrawing shape = t7784_l[t7786_i];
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
		List<ShapeElement> t7788_l = shape.geometry.elements;
		int t7789_n = t7788_l.length;
		for (int t7790_i = 0; t7790_i < t7789_n; t7790_i++) {
			ShapeElement element = t7788_l[t7790_i];
			{
				C4Renderer.writeElement(svg, element, shape);
			}
		}
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "label");
		svg.writeAttributeStringT<SvgTranslate>("transform", C4Renderer.translate(shape.geometry.labelTranslate.x, shape.geometry.labelTranslate.y));
		List<C4LabelSection> t7791_l = shape.sections;
		int t7792_n = t7791_l.length;
		for (int t7793_i = 0; t7793_i < t7792_n; t7793_i++) {
			C4LabelSection section = t7791_l[t7793_i];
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
			List<LabelRun> t7794_l = line;
			int t7795_n = t7794_l.length;
			for (int t7796_i = 0; t7796_i < t7795_n; t7796_i++) {
				LabelRun word = t7794_l[t7796_i];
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
		int t7797_s = element.kind;
		if (t7797_s == 0) {
			svg.startElementString("rect");
			svg.writeAttributeStringDouble("x", element.x);
			svg.writeAttributeStringDouble("y", element.y);
			svg.writeAttributeStringDouble("width", element.width);
			svg.writeAttributeStringDouble("height", element.height);
			if (element.rx != 0.0) {
				svg.writeAttributeStringDouble("rx", element.rx);
				svg.writeAttributeStringDouble("ry", element.ry);
			}
		} else if (t7797_s == 1) {
			svg.startElementString("polygon");
			svg.writeAttributeStringT<SvgPoints>("points", SvgPoints.ofIReadOnlyList(element.points!));
		} else if (t7797_s == 2) {
			svg.startElementString("path");
			svg.writeAttributeStringString("d", element.pathData!);
		} else if (t7797_s == 3) {
			svg.startElementString("circle");
			svg.writeAttributeStringDouble("cx", element.x);
			svg.writeAttributeStringDouble("cy", element.y);
			svg.writeAttributeStringDouble("r", element.rx);
		} else if (t7797_s == 4) {
			svg.startElementString("ellipse");
			svg.writeAttributeStringDouble("cx", element.x);
			svg.writeAttributeStringDouble("cy", element.y);
			svg.writeAttributeStringDouble("rx", element.rx);
			svg.writeAttributeStringDouble("ry", element.ry);
		} else if (t7797_s == 5) {
			svg.startElementString("line");
			svg.writeAttributeStringDouble("x1", element.x);
			svg.writeAttributeStringDouble("y1", element.y);
			svg.writeAttributeStringDouble("x2", element.width);
			svg.writeAttributeStringDouble("y2", element.height);
		} else if (t7797_s == 7) {
			svg.startElementString("g");
		} else {
			return;
		}
		String? cls = null;
		if ((cls = element.class_) != null) {
			svg.writeAttributeStringString("class", cls!);
		}
		ShapePoint? t7799_p;
		if ((t7799_p = element.translate) != null) {
			svg.writeAttributeStringT<SvgTranslate>("transform", C4Renderer.translate(t7799_p!.x, t7799_p!.y));
		}
		if (element.kind != 7) {
			C4Renderer.paint(svg, "fill", shape.fill);
			C4Renderer.paint(svg, "stroke", shape.stroke);
		}
		List<(String, String)> t7800_l = element.attributes ?? (<(String, String)>[]);
		int t7801_n = t7800_l.length;
		for (int t7802_i = 0; t7802_i < t7801_n; t7802_i++) {
			(String, String) attribute = t7800_l[t7802_i];
			{
				String name = attribute.$1;
				String value = attribute.$2;
				if ((SvgValues.WriterAttributes.contains(name) || SvgValues.isDataOrAriaName(chars(name), 0, name.length)) && SvgValues.isAllowedValueStringCharSpan(name, chars(value), 0, value.length)) {
					svg.writeAttributeStringString(name, value);
				}
			}
		}
		List<ShapeElement> t7803_l = element.children ?? (<ShapeElement>[]);
		int t7804_n = t7803_l.length;
		for (int t7805_i = 0; t7805_i < t7804_n; t7805_i++) {
			ShapeElement child = t7803_l[t7805_i];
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
		List<C4TextLine> t7806_l = boundary.texts;
		int t7807_n = t7806_l.length;
		for (int t7808_i = 0; t7808_i < t7807_n; t7808_i++) {
			C4TextLine text = t7806_l[t7808_i];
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
		List<C4TextLine> t7809_l = rel.texts;
		int t7810_n = t7809_l.length;
		for (int t7811_i = 0; t7811_i < t7810_n; t7811_i++) {
			C4TextLine text = t7809_l[t7811_i];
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
		SvgValueHandler t7812_h = SvgValueHandler.ofIntIntSvgWriter(6, 5, svg);
		t7812_h.appendLiteral("M");
		t7812_h.appendFormattedDouble(x);
		t7812_h.appendLiteral(",");
		t7812_h.appendFormattedDouble(y);
		t7812_h.appendLiteral("H");
		t7812_h.appendFormattedDouble(x + metrics.width);
		t7812_h.appendLiteral("V");
		t7812_h.appendFormattedDouble(y + height);
		t7812_h.appendLiteral("H");
		t7812_h.appendFormattedDouble(x);
		t7812_h.appendLiteral("Z");
		svg.writeAttributeStringSvgValueHandler("d", t7812_h);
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
		int t7813_s;
		svg.writeAttributeStringString("font-weight", ((t7813_s = font.weight) == 700) ? "bold" : ((t7813_s == 400) ? "normal" : font.weight.toString()));
		if (font.family.length > 0) {
			svg.writeAttributeStringString("font-family", font.family);
		}
	}

	static void writeMarkers(SvgWriter svg, String svgId) {
		void marker(String suffix, List<(String, String)?> attributes, List<List<(String, String)?>?> paths) {
			svg.startElementString("defs");
			svg.startElementString("marker");
			svg.writeAttributeStringString("id", "${svgId}${suffix}");
			List<(String, String)?> t7814_l = attributes;
			int t7815_n = t7814_l.length;
			for (int t7816_i = 0; t7816_i < t7815_n; t7816_i++) {
				(String, String) t7817_e = t7814_l[t7816_i]!;
				String name = t7817_e.$1;
				String value = t7817_e.$2;
				{
					svg.writeAttributeStringString(name!, value!);
				}
			}
			List<List<(String, String)?>?> t7818_a = paths;
			int t7819_o = 0;
			int t7820_n = paths.length;
			for (int t7821_i = 0; t7821_i < t7820_n; t7821_i++) {
				List<(String, String)?> path = t7818_a[t7819_o + t7821_i]!;
				{
					svg.startElementString("path");
					List<(String, String)?> t7822_l = path;
					int t7823_n = t7822_l.length;
					for (int t7824_i = 0; t7824_i < t7823_n; t7824_i++) {
						(String, String) t7825_e = t7822_l[t7824_i]!;
						String name = t7825_e.$1;
						String value = t7825_e.$2;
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
