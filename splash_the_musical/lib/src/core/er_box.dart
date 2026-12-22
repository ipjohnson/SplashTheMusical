// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class ErBox {

	static void draw(FlowchartMeasure measure, ErBoxSettings settings, FlowNode node) {
		bool html = measure.nodeHtmlLabels;
		double padding = settings.diagramPadding;
		double textPadding = settings.entityPadding;
		List<ErAttribute> attributes = node.attributes ?? (<ErAttribute>[]);
		ErBox.refuseBlankLine(node.label);
		for (int i = 0; i < attributes.length; i++) {
			ErAttribute attribute = attributes[i];
			ErBox.refuseBlankLine(attribute.type);
			ErBox.refuseBlankLine(attribute.name);
			ErBox.refuseBlankLine(attribute.comment);
		}
		if ((attributes.length == 0) && (node.label.length > 0)) {
			ErBox.plain(measure, settings, node, html, padding);
			return;
		}
		if (settings.scalePadding) {
			padding *= 1.25;
			textPadding *= 1.25;
		}
		FlowchartLabelBox name = ErBox.text(measure, node.label, html);
		double nameHeight = name.height + textPadding;
		double shapeWidth = name.width;
		List<(FlowchartLabelBox, FlowchartLabelBox, FlowchartLabelBox, FlowchartLabelBox)> cells = <(FlowchartLabelBox, FlowchartLabelBox, FlowchartLabelBox, FlowchartLabelBox)>[];
		List<(double, double)> rows = <(double, double)>[];
		double maxType = 0.0;
		double maxName = 0.0;
		double maxKeys = 0.0;
		double maxComment = 0.0;
		double yOffset = 0.0;
		List<ErAttribute> t8791_l = attributes;
		int t8792_n = t8791_l.length;
		for (int t8793_i = 0; t8793_i < t8792_n; t8793_i++) {
			ErAttribute attribute = t8791_l[t8793_i];
			{
				FlowchartLabelBox type = ErBox.text(measure, attribute.type, html);
				FlowchartLabelBox attributeName = ErBox.text(measure, attribute.name, html);
				FlowchartLabelBox keys = ErBox.text(measure, StringJoin.joinCharIEnumerable(44, attribute.keys), html);
				FlowchartLabelBox comment = ErBox.text(measure, attribute.comment ?? "", html);
				maxType = math.max(maxType, type.width + padding);
				maxName = math.max(maxName, attributeName.width + padding);
				maxKeys = math.max(maxKeys, keys.width + padding);
				maxComment = math.max(maxComment, comment.width + padding);
				shapeWidth = math.max(shapeWidth, math.max(math.max(type.width, attributeName.width), math.max(keys.width, comment.width)));
				double rowHeight = math.max(math.max(type.height, attributeName.height), math.max(keys.height, comment.height)) + textPadding;
				cells.add((type, attributeName, keys, comment));
				rows.add((yOffset, rowHeight));
				yOffset += rowHeight;
			}
		}
		int sections = 4;
		bool keysPresent = maxKeys > padding;
		if (!keysPresent) {
			maxKeys = 0.0;
			sections--;
		}
		bool commentPresent = maxComment > padding;
		if (!commentPresent) {
			maxComment = 0.0;
			sections--;
		}
		double difference = (name.width + (padding * 2.0)) - (((maxType + maxName) + maxKeys) + maxComment);
		if (difference > 0.0) {
			maxType += difference / (sections.toDouble());
			maxName += difference / (sections.toDouble());
			if (maxKeys > 0.0) {
				maxKeys += difference / (sections.toDouble());
			}
			if (maxComment > 0.0) {
				maxComment += difference / (sections.toDouble());
			}
		}
		double maxWidth = ((maxType + maxName) + maxKeys) + maxComment;
		double w = math.max(shapeWidth + (padding * 2.0), maxWidth);
		double h = math.max(yOffset + nameHeight, 0.0);
		double x = (-w) / 2.0;
		double y = (-h) / 2.0;
		List<(FlowchartLabelBox, double, double)> labels = <(FlowchartLabelBox, double, double)>[(name, (-name.width) / 2.0, y + (textPadding / 2.0))];
		double top = (y + nameHeight) + (textPadding / 2.0);
		for (int i = 0; i < cells.length; i++) {
			(FlowchartLabelBox, FlowchartLabelBox, FlowchartLabelBox, FlowchartLabelBox) t8794_t = cells[i];
			FlowchartLabelBox? type = t8794_t.$1;
			FlowchartLabelBox? attributeName = t8794_t.$2;
			FlowchartLabelBox? keys = t8794_t.$3;
			FlowchartLabelBox? comment = t8794_t.$4;
			double rowY = rows[i].$1 + top;
			double left = x + (padding / 2.0);
			labels.add((type!, left, rowY));
			labels.add((attributeName!, left + maxType, rowY));
			labels.add((keys!, (left + maxType) + maxName, rowY));
			labels.add((comment!, ((left + maxType) + maxName) + maxKeys, rowY));
		}
		double right = x + w;
		if (!html) {
			List<(FlowchartLabelBox, double, double)> t8795_l = labels;
			int t8796_n = t8795_l.length;
			for (int t8797_i = 0; t8797_i < t8796_n; t8797_i++) {
				(FlowchartLabelBox, double, double) t8798_e = t8795_l[t8797_i];
				FlowchartLabelBox box = t8798_e.$1;
				double labelX = t8798_e.$2;
				{
					if ((box!.lines.length == 0) || (box!.width == 0.0)) {
						right = math.max(right, labelX);
					}
				}
			}
		}
		node.labels = labels;
		ErBoxColumns columns = ErBoxColumns(x, y, w, h, nameHeight, maxType, maxName, maxKeys, keysPresent, commentPresent);
		HandDrawn? hand = null;
		if ((hand = measure.handDrawn) != null) {
			int texts = 1 + (4 * attributes.length);
			List<String?> styles = ErBox.backgroundStyles(hand!);
			hand!.queue(texts, () {
				RoughOptions options = hand!.nodeOverrides(node.cssCompiledStyles, styles.cast<String>()).copy();
				options.roughness = 0.0;
				options.fillStyle = "solid";
				List<ShapeElement> elements = ErBox.roughBox(settings, options, columns, rows);
				node.background = ErBox.geometry(ShapeBounds.ofDoubleDoubleDoubleDouble(x, y, right, y + h), elements);
				node.backgroundStyles = styles.cast<String>();
			});
			hand!.queue(2 * texts, () {
				List<ShapeElement> elements = ErBox.roughBox(settings, hand!.nodeOverrides(node.cssCompiledStyles, node.cssStyles), columns, rows);
				ShapeBounds drawn = ShapeDrawings.boundsOf(elements, null, ShapePoint());
				ShapeBounds t8800_new = drawn.copy();
				t8800_new.maxX = math.max(drawn.maxX, right);
				ErBox.place(node, ErBox.geometry(t8800_new, elements));
			});
			return;
		}
		ErBox.place(node, ErBox.geometry(ShapeBounds.ofDoubleDoubleDoubleDouble(x, y, right, y + h), ErBox.classic(node, settings, columns, rows)));
	}

	static List<String?> backgroundStyles(HandDrawn hand) {
		return <String?>["stroke: none", "fill: ${hand.theme("background") ?? "undefined"}"];
	}

	static ShapeGeometry geometry(ShapeBounds bounds, List<ShapeElement> elements) {
		ShapeGeometry t8801_new = ShapeGeometry();
		t8801_new.width = bounds.width;
		t8801_new.height = bounds.height;
		t8801_new.bounds = bounds;
		t8801_new.elements = elements;
		t8801_new.intersect = ShapeIntersect.rect;
		return t8801_new;
	}

	static void place(FlowNode node, ShapeGeometry geometry) {
		node.geometry = geometry;
		node.width = geometry.width;
		node.height = geometry.height;
	}

	static List<ShapeElement> roughBox(ErBoxSettings settings, RoughOptions options, ErBoxColumns c, List<(double, double)> rows) {
		ShapeElement divider(double x1, double y1, double x2, double y2) {
			List<ShapePoint?> points = ErBox.lineToPolygon(x1, y1, x2, y2, 0.0001);
			List<RoughPoint?> roughPoints = List<RoughPoint?>.filled(points.length, null);
			for (int i = 0; i < points.length; i++) {
				roughPoints[i] = RoughPoint.ofDoubleDouble(points[i]!.x, points[i]!.y);
			}
			ShapeElement t8802_new = ShapeElement();
			t8802_new.kind = 1;
			t8802_new.class_ = "divider";
			t8802_new.rough = true;
			t8802_new.points = points.cast<ShapePoint>();
			t8802_new.drawable = RoughGenerator.polygon(roughPoints.cast<RoughPoint>(), options);
			return t8802_new;
		}
		double x = c.x;
		double y = c.y;
		double w = c.w;
		double h = c.h;
		ShapeElement t8803_new = ShapeElement();
		t8803_new.kind = 0;
		t8803_new.class_ = "outer-path";
		t8803_new.rough = true;
		t8803_new.x = x;
		t8803_new.y = y;
		t8803_new.width = w;
		t8803_new.height = h;
		t8803_new.drawable = RoughGenerator.rectangle(x, y, w, h, options);
		List<ShapeElement> elements = <ShapeElement>[t8803_new];
		for (int i = 0; i < rows.length; i++) {
			(double, double) t8804_t = rows[i];
			double rowY = t8804_t.$1;
			double rowHeight = t8804_t.$2;
			bool even = (((i + 1).remainder(2)) == 0) && (rowY != 0.0);
			String? fill = even ? settings.rowEven : settings.rowOdd;
			RoughOptions rowOptions = options.copy();
			rowOptions.fill = ((fill ?? "").isEmpty) ? null : fill!;
			rowOptions.stroke = settings.nodeBorder ?? "undefined";
			double top = (c.nameHeight + y) + rowY;
			ShapeElement t8805_new = ShapeElement();
			t8805_new.kind = 0;
			t8805_new.class_ = even ? "row-rect-even" : "row-rect-odd";
			t8805_new.rough = true;
			t8805_new.x = x;
			t8805_new.y = top;
			t8805_new.width = w;
			t8805_new.height = rowHeight;
			t8805_new.drawable = RoughGenerator.rectangle(x, top, w, rowHeight, rowOptions);
			elements.add(t8805_new);
		}
		double bottom = h + y;
		double nameLine = c.nameHeight + y;
		elements.add(divider(x, nameLine, w + x, nameLine));
		elements.add(divider(c.maxType + x, nameLine, c.maxType + x, bottom));
		if (c.keysPresent) {
			elements.add(divider((c.maxType + c.maxName) + x, nameLine, (c.maxType + c.maxName) + x, bottom));
		}
		if (c.commentPresent) {
			elements.add(divider(((c.maxType + c.maxName) + c.maxKeys) + x, nameLine, ((c.maxType + c.maxName) + c.maxKeys) + x, bottom));
		}
		elements.add(divider(x, nameLine, w + x, nameLine));
		return elements;
	}

	static List<ShapePoint?> lineToPolygon(double x1, double y1, double x2, double y2, double thickness) {
		return (x1 == x2) ? (<ShapePoint?>[ShapePoint.ofDoubleDouble(x1 - (thickness / 2.0), y1), ShapePoint.ofDoubleDouble(x1 + (thickness / 2.0), y1), ShapePoint.ofDoubleDouble(x2 + (thickness / 2.0), y2), ShapePoint.ofDoubleDouble(x2 - (thickness / 2.0), y2)]) : (<ShapePoint?>[ShapePoint.ofDoubleDouble(x1, y1 - (thickness / 2.0)), ShapePoint.ofDoubleDouble(x1, y1 + (thickness / 2.0)), ShapePoint.ofDoubleDouble(x2, y2 + (thickness / 2.0)), ShapePoint.ofDoubleDouble(x2, y2 - (thickness / 2.0))]);
	}

	static List<ShapeElement> classic(FlowNode node, ErBoxSettings settings, ErBoxColumns c, List<(double, double)> rows) {
		double x = c.x;
		double y = c.y;
		double w = c.w;
		double h = c.h;
		double nameHeight = c.nameHeight;
		double maxType = c.maxType;
		double maxName = c.maxName;
		double maxKeys = c.maxKeys;
		bool keysPresent = c.keysPresent;
		bool commentPresent = c.commentPresent;
		RoughPaint paint = RoughOutline.paint(node);
		ShapeElement t8806_new = ShapeElement();
		t8806_new.kind = 0;
		t8806_new.class_ = "outer-path";
		t8806_new.rough = true;
		t8806_new.x = x;
		t8806_new.y = y;
		t8806_new.width = w;
		t8806_new.height = h;
		t8806_new.roughjs = paint;
		List<ShapeElement> elements = <ShapeElement>[t8806_new];
		for (int i = 0; i < rows.length; i++) {
			(double, double) t8807_t = rows[i];
			double rowY = t8807_t.$1;
			double rowHeight = t8807_t.$2;
			bool even = (((i + 1).remainder(2)) == 0) && (rowY != 0.0);
			String? fill = even ? settings.rowEven : settings.rowOdd;
			String? border = null;
			String? stroke = (((border = settings.nodeBorder) != null) && SvgValues.isAllowedPaint(chars(border!), 0, border!.length)) ? border! : null;
			RoughPaint rowPaint = paint.copy();
			rowPaint.fill = ((fill != null) && SvgValues.isAllowedPaint(chars(fill!), 0, fill!.length)) ? fill! : null;
			rowPaint.stroke = stroke;
			rowPaint.filled = !((fill ?? "").isEmpty);
			ShapeElement t8809_new = ShapeElement();
			t8809_new.kind = 0;
			t8809_new.class_ = even ? "row-rect-even" : "row-rect-odd";
			t8809_new.rough = true;
			t8809_new.x = x;
			t8809_new.y = (nameHeight + y) + rowY;
			t8809_new.width = w;
			t8809_new.height = rowHeight;
			t8809_new.roughjs = rowPaint;
			elements.add(t8809_new);
		}
		double bottom = h + y;
		double nameLine = nameHeight + y;
		elements.add(ErBox.divider(x, nameLine, w + x, nameLine, paint));
		elements.add(ErBox.divider(maxType + x, nameLine, maxType + x, bottom, paint));
		if (keysPresent) {
			elements.add(ErBox.divider((maxType + maxName) + x, nameLine, (maxType + maxName) + x, bottom, paint));
		}
		if (commentPresent) {
			elements.add(ErBox.divider(((maxType + maxName) + maxKeys) + x, nameLine, ((maxType + maxName) + maxKeys) + x, bottom, paint));
		}
		elements.add(ErBox.divider(x, nameLine, w + x, nameLine, paint));
		return elements;
	}

	static void plain(FlowchartMeasure measure, ErBoxSettings settings, FlowNode node, bool html, double padding) {
		double paddingY = padding * 1.5;
		double minimum = ((MermaidText.calculateTextWidth(chars(node.label), 0, node.label.length, settings.configFont, measure.font.measurer) + (padding * 2.0)) < settings.minEntityWidth) ? settings.minEntityWidth : 0.0;
		FlowchartFont? font = null;
		double? t8810_p;
		if ((t8810_p = FlowchartStyles.labelFontSize(node.cssCompiledStyles, node.cssStyles)) != null) {
			FlowchartFont t8811_new = FlowchartFont(measure.font.measurer, measure.font.family, t8810_p!);
			t8811_new.checkpoint = measure.font.checkpoint;
			font = t8811_new;
		}
		FlowchartLabelBox label = measure.text(node.label, node.labelType, (minimum > 0.0) ? minimum : measure.wrappingWidth, html, font);
		label.fontSize = (font == null) ? null : font!.size;
		label.runsSetStyle = !html;
		label.atTextOrigin = !html;
		double w = math.max(label.width + (padding * 2.0), minimum);
		double h = label.height + (paddingY * 2.0);
		double x = (-w) / 2.0;
		double y = (-h) / 2.0;
		ShapeElement rect = ShapeElement();
		rect.kind = 0;
		rect.class_ = "basic label-container";
		rect.x = x;
		rect.y = y;
		rect.width = w;
		rect.height = h;
		ShapeGeometry geometry = ErBox.geometry(ShapeBounds.ofDoubleDoubleDoubleDouble(x, y, x + w, y + h), <ShapeElement>[rect]);
		node.labels = <(FlowchartLabelBox, double, double)>[(label, (-label.width) / 2.0, (-label.height) / 2.0)];
		HandDrawn? hand = null;
		if ((hand = measure.handDrawn) != null) {
			node.background = geometry;
			node.backgroundStyles = ErBox.backgroundStyles(hand!).cast<String>();
			hand!.queue(2, () {
				ShapeElement roughRect = rect.copy();
				roughRect.rough = true;
				ErBox.place(node, hand!.apply(ErBox.geometry(geometry.bounds, <ShapeElement>[roughRect]), node.cssCompiledStyles, node.cssStyles));
			});
			return;
		}
		ErBox.place(node, geometry);
	}

	static void refuseBlankLine(String? text) {
		MermaidTextLineEnumerator t8813_e = MermaidText.splitBreaks(chars(text ?? ""), 0, (text ?? "").length).getEnumerator();
		while (t8813_e.moveNext()) {
			Uint16List line_a = t8813_e.current_a;
			int line_o = t8813_e.current_o;
			int line_n = t8813_e.current_n;
			{
				if ((!(line_n == 0)) && (CharSpan.indexOfAnyExceptCharSpanCharSpan(line_a, line_o, line_n, chars(" \t\n\r"), 0, 4) < 0)) {
					throw MermaidParseException.ofMermaidDiagnostic(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(0, "svg element not in render tree", 0, 0));
				}
			}
		}
	}

	static FlowchartLabelBox text(FlowchartMeasure measure, String text, bool html) {
		if (text.length == 0) {
			return FlowchartLabelBox.empty(html);
		}
		String generic = ClassMemberText.genericTypes(text);
		if (generic == text) {
			FlowchartLabelBox box = measure.text(text, 2, double.infinity, html, null);
			box.alignStart = true;
			box.atTextOrigin = !html;
			return box;
		}
		String escaped = StringReplace.replaceStringStringString(StringReplace.replaceStringStringString(generic, "<", "&lt;"), ">", "&gt;");
		if (html) {
			List<List<LabelRun>> lines = FlowchartLabelText.lines(escaped, 2, true, measure.markdownAutoWrap);
			StringBuffer joined = StringBuffer();
			List<List<LabelRun>> t8814_l = lines;
			int t8815_n = t8814_l.length;
			for (int t8816_i = 0; t8816_i < t8815_n; t8816_i++) {
				List<LabelRun> line = t8814_l[t8816_i];
				{
					List<LabelRun> t8817_l = line;
					int t8818_n = t8817_l.length;
					for (int t8819_i = 0; t8819_i < t8818_n; t8819_i++) {
						LabelRun run = t8817_l[t8819_i];
						{
							(joined..write(run.text ?? ""));
						}
					}
				}
			}
			List<List<LabelRun>> flat = <List<LabelRun>>[<LabelRun>[LabelRun.ofStringBoolBool(joined.toString(), false, false)]];
			FlowchartLabelBox box = FlowchartLabelText.measure(flat, measure.font, double.infinity, 0.0, true, 0.0);
			box.alignStart = true;
			return box;
		}
		List<List<LabelRun>> svgLines = FlowchartLabels.svgLines(escaped, 2);
		if (svgLines.length > 0) {
			StringBuffer joined = StringBuffer();
			List<LabelRun> t8820_l = svgLines[0];
			int t8821_n = t8820_l.length;
			for (int t8822_i = 0; t8822_i < t8821_n; t8822_i++) {
				LabelRun run = t8820_l[t8822_i];
				{
					(joined..write(run.text ?? ""));
				}
			}
			svgLines[0] = <LabelRun>[LabelRun.ofStringBoolBool(joined.toString(), false, false)];
		}
		FlowchartLabelBox svgBox = FlowchartLabelText.measureSvg(svgLines, measure.font, double.infinity, 0.0, false);
		svgBox.atTextOrigin = true;
		svgBox.alignStart = true;
		return svgBox;
	}

	static ShapeElement divider(double x1, double y1, double x2, double y2, RoughPaint paint) {
		ShapeElement t8823_new = ShapeElement();
		t8823_new.kind = 1;
		t8823_new.class_ = "divider";
		t8823_new.points = RoughOutline.thick(x1, y1, x2, y2, 0.02).cast<ShapePoint>();
		t8823_new.roughjs = paint;
		return t8823_new;
	}
}
