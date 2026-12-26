// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class CynefinRenderer {

	static void render(CynefinLayout layout, SvgWriter svg, DiagramRenderContext? context) {
		AnimationStylesheet? animation = (context == null) ? null : context!.animation;
		StateDrawing? states = (context == null) ? null : context!.states;
		MessageDrawing? messages = (context == null) ? null : context!.messages;
		Set<String>? scaled = (context == null) ? null : context!.scaled;
		if (layout == null) {
			throw ArgumentError("ArgumentNullException: layout");
		}
		if (svg == null) {
			throw ArgumentError("ArgumentNullException: svg");
		}
		CynefinRenderer.writeTextSvgWriterStringString(svg, "title", layout.accessibilityTitle);
		CynefinRenderer.writeTextSvgWriterStringString(svg, "desc", layout.accessibilityDescription);
		if (layout.arrows.length > 0) {
			svg.startElementString("defs");
			svg.startElementString("marker");
			svg.writeAttributeStringString("id", layout.markerId);
			svg.writeAttributeStringString("viewBox", "0 0 10 10");
			svg.writeAttributeStringDouble("refX", 9.0);
			svg.writeAttributeStringDouble("refY", 5.0);
			svg.writeAttributeStringDouble("markerWidth", 6.0);
			svg.writeAttributeStringDouble("markerHeight", 6.0);
			svg.writeAttributeStringString("orient", "auto-start-reverse");
			svg.startElementString("path");
			svg.writeAttributeStringString("d", "M 0 0 L 10 5 L 0 10 z");
			svg.writeAttributeStringString("class", "cynefinArrowHead");
			svg.endElement();
			svg.endElement();
			svg.endElement();
		}
		svg.startElementString("g");
		svg.writeAttributeStringT<SvgTranslate>("transform", SvgTranslate.ofDoubleDoubleString(layout.padding, layout.padding, ", "));
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "cynefin-backgrounds");
		List<CynefinRect> t8509_l = layout.quadrants;
		int t8510_n = t8509_l.length;
		for (int t8511_i = 0; t8511_i < t8510_n; t8511_i++) {
			CynefinRect quadrant = t8509_l[t8511_i];
			{
				svg.startElementString("rect");
				svg.writeAttributeStringString("class", "cynefinDomain");
				svg.writeAttributeStringDouble("x", quadrant.x);
				svg.writeAttributeStringDouble("y", quadrant.y);
				svg.writeAttributeStringDouble("width", quadrant.width);
				svg.writeAttributeStringDouble("height", quadrant.height);
				CynefinRenderer.writeFill(svg, quadrant.fill);
				svg.writeAttributeStringDouble("fill-opacity", 0.4);
				svg.writeAttributeStringString("stroke", "none");
				svg.endElement();
			}
		}
		svg.endElement();
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "cynefin-boundaries");
		List<CynefinCurve> t8512_l = layout.boundaries;
		int t8513_n = t8512_l.length;
		for (int t8514_i = 0; t8514_i < t8513_n; t8514_i++) {
			CynefinCurve boundary = t8512_l[t8514_i];
			{
				CynefinRenderer.writeCurve(svg, "cynefinBoundary", boundary);
			}
		}
		CynefinRenderer.writeCurve(svg, "cynefinCliff", layout.cliff);
		svg.endElement();
		CynefinEllipse confusion = layout.confusion;
		double left = confusion.x - confusion.radiusX;
		double right = confusion.x + confusion.radiusX;
		svg.startElementString("path");
		svg.writeAttributeStringString("class", "cynefinConfusion");
		SvgValueHandler t8515_h = SvgValueHandler.ofIntIntSvgWriter(26, 10, svg);
		t8515_h.appendLiteral("M");
		t8515_h.appendFormattedDouble(left);
		t8515_h.appendLiteral(",");
		t8515_h.appendFormattedDouble(confusion.y);
		t8515_h.appendLiteral(" A");
		t8515_h.appendFormattedDouble(confusion.radiusX);
		t8515_h.appendLiteral(",");
		t8515_h.appendFormattedDouble(confusion.radiusY);
		t8515_h.appendLiteral(" 0 1,1 ");
		t8515_h.appendFormattedDouble(right);
		t8515_h.appendLiteral(",");
		t8515_h.appendFormattedDouble(confusion.y);
		t8515_h.appendLiteral(" A");
		t8515_h.appendFormattedDouble(confusion.radiusX);
		t8515_h.appendLiteral(",");
		t8515_h.appendFormattedDouble(confusion.radiusY);
		t8515_h.appendLiteral(" 0 1,1 ");
		t8515_h.appendFormattedDouble(left);
		t8515_h.appendLiteral(",");
		t8515_h.appendFormattedDouble(confusion.y);
		t8515_h.appendLiteral(" Z");
		svg.writeAttributeStringSvgValueHandler("d", t8515_h);
		CynefinRenderer.writeFill(svg, confusion.fill);
		svg.writeAttributeStringDouble("fill-opacity", 0.5);
		svg.endElement();
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "cynefin-labels");
		List<CynefinText> t8516_l = layout.domainLabels;
		int t8517_n = t8516_l.length;
		for (int t8518_i = 0; t8518_i < t8517_n; t8518_i++) {
			CynefinText label = t8516_l[t8518_i];
			{
				bool classed = CynefinRenderer.begin(svg, label.owner, animation);
				CynefinRenderer.writeTextSvgWriterStringCynefinTextString(svg, "cynefinDomainLabel", label, "middle");
				CynefinRenderer.end(svg, label.owner, layout, classed, scaled);
			}
		}
		svg.endElement();
		if (layout.subtitles.length > 0) {
			svg.startElementString("g");
			svg.writeAttributeStringString("class", "cynefin-subtitles");
			int start = 0;
			while (start < layout.subtitles.length) {
				String? owner = layout.subtitles[start].owner;
				int end = start + 1;
				while ((end < layout.subtitles.length) && (layout.subtitles[end].owner == owner)) {
					end++;
				}
				bool classed = CynefinRenderer.begin(svg, owner, animation);
				for (int i = start; i < end; i++) {
					CynefinRenderer.writeTextSvgWriterStringCynefinTextString(svg, "cynefinSubtitle", layout.subtitles[i], "middle");
				}
				CynefinRenderer.end(svg, owner, layout, classed, scaled);
				start = end;
			}
			svg.endElement();
		}
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "cynefin-items");
		List<CynefinItemDrawing> t8519_l = layout.items;
		int t8520_n = t8519_l.length;
		for (int t8521_i = 0; t8521_i < t8520_n; t8521_i++) {
			CynefinItemDrawing item = t8519_l[t8521_i];
			{
				bool classed = CynefinRenderer.begin(svg, item.owner, animation);
				svg.startElementString("g");
				svg.writeAttributeStringT<SvgTranslate>("transform", SvgTranslate.ofDoubleDoubleString(item.x, item.y, ", "));
				svg.startElementString("rect");
				svg.writeAttributeStringString("class", item.overflow ? "cynefinItemOverflow" : "cynefinItem");
				svg.writeAttributeStringDouble("x", 0.0);
				svg.writeAttributeStringDouble("y", 0.0);
				svg.writeAttributeStringDouble("width", item.width);
				svg.writeAttributeStringDouble("height", 26.0);
				svg.writeAttributeStringDouble("rx", 4.0);
				svg.writeAttributeStringDouble("ry", 4.0);
				CynefinRenderer.writeFill(svg, item.fill);
				svg.writeAttributeStringDouble("fill-opacity", item.overflow ? 0.6 : 0.95);
				svg.endElement();
				CynefinRenderer.writeTextSvgWriterStringCynefinTextString(svg, "cynefinItemText", CynefinText.ofStringDoubleDoubleString(item.text, item.width / 2.0, 13.0, null), "central");
				svg.endElement();
				AnimationStylesheet.endGroup(svg, classed);
				svg.endLayer();
			}
		}
		svg.endElement();
		if (layout.arrows.length > 0) {
			svg.startElementString("g");
			svg.writeAttributeStringString("class", "cynefin-arrows");
			String marker = "url(#${layout.markerId})";
			List<CynefinArrow> t8522_l = layout.arrows;
			int t8523_n = t8522_l.length;
			for (int t8524_i = 0; t8524_i < t8523_n; t8524_i++) {
				CynefinArrow arrow = t8522_l[t8524_i];
				{
					bool classed = CynefinRenderer.begin(svg, arrow.owner, animation);
					svg.startElementString("path");
					svg.writeAttributeStringString("class", "cynefinArrowLine");
					SvgValueHandler t8525_h = SvgValueHandler.ofIntIntSvgWriter(7, 6, svg);
					t8525_h.appendLiteral("M");
					t8525_h.appendFormattedDouble(arrow.x1);
					t8525_h.appendLiteral(",");
					t8525_h.appendFormattedDouble(arrow.y1);
					t8525_h.appendLiteral(" Q");
					t8525_h.appendFormattedDouble(arrow.controlX);
					t8525_h.appendLiteral(",");
					t8525_h.appendFormattedDouble(arrow.controlY);
					t8525_h.appendLiteral(" ");
					t8525_h.appendFormattedDouble(arrow.x2);
					t8525_h.appendLiteral(",");
					t8525_h.appendFormattedDouble(arrow.y2);
					svg.writeAttributeStringSvgValueHandler("d", t8525_h);
					svg.writeAttributeStringString("fill", "none");
					svg.writeAttributeStringString("marker-end", marker);
					if (classed) {
						svg.writeAttributeStringString("data-edge", "true");
					}
					svg.endElement();
					if (classed) {
						animation!.writeTravels(svg, arrow.owner);
					}
					String? text = null;
					if ((text = arrow.label) != null) {
						CynefinRenderer.writeTextSvgWriterStringCynefinTextString(svg, "cynefinArrowLabel", CynefinText.ofStringDoubleDoubleString(text!, arrow.controlX, arrow.controlY - 6.0, null), "auto");
					}
					AnimationStylesheet.endGroup(svg, classed);
					svg.endLayer();
					if (states != null) {
						states!.writeLink(svg, arrow.owner, CynefinAnimation.pathData(arrow), CynefinAnimation.arrowWidth(context!.config), null);
					}
					if (messages != null) {
						messages!.writeLink(svg, arrow.owner);
					}
				}
			}
			svg.endElement();
		}
		CynefinRenderer.writeStates(svg, layout, states);
		if ((messages != null) && CynefinRenderer.drawsTokens(layout, messages!)) {
			svg.startElementSvgName(SvgName.G);
			svg.writeAttributeSvgNameString(SvgName.Class, "stm-tokens");
			List<CynefinArrow> t8527_l = layout.arrows;
			int t8528_n = t8527_l.length;
			for (int t8529_i = 0; t8529_i < t8528_n; t8529_i++) {
				CynefinArrow arrow = t8527_l[t8529_i];
				{
					messages!.writeTokens(svg, arrow.owner);
				}
			}
			svg.endElement();
		}
		CynefinText? t8530_p;
		if ((t8530_p = layout.title) != null) {
			CynefinRenderer.writeTextSvgWriterStringCynefinTextString(svg, "cynefinTitle", t8530_p!, "middle");
		}
		svg.endElement();
	}

	static bool begin(SvgWriter svg, String? id, AnimationStylesheet? animation) {
		if (id == null) {
			return false;
		}
		svg.beginLayer(id!);
		return AnimationStylesheet.startGroup(svg, (animation == null) ? null : animation!.classOf(id!, 0));
	}

	static void end(SvgWriter svg, String? id, CynefinLayout layout, bool classed, Set<String>? scaled) {
		if (id == null) {
			return;
		}
		List<ShapeBounds?> extent = List<ShapeBounds?>.filled(1, null);
		if (((scaled != null) && scaled!.contains(id!)) && (dictionaryTryGetValue<String, ShapeBounds>(layout.domainExtents, id!, extent, ShapeBounds()))) {
			AnimationStylesheet.writeExtent(svg, extent[0]!);
		}
		AnimationStylesheet.endGroup(svg, classed);
		svg.endLayer();
	}

	static void writeStates(SvgWriter svg, CynefinLayout layout, StateDrawing? states) {
		if ((states == null) || (!CynefinRenderer.drawsStates(layout, states!))) {
			return;
		}
		svg.startElementSvgName(SvgName.G);
		svg.writeAttributeSvgNameString(SvgName.Class, "stm-states");
		for (final MapEntry(key: id, value: box) in layout.domainExtents.entries) {
			{
				states!.writeOn(svg, id, (box.minX + box.maxX) / 2.0, (box.minY + box.maxY) / 2.0, box.width, box.height);
			}
		}
		List<CynefinItemDrawing> t8532_l = layout.items;
		int t8533_n = t8532_l.length;
		for (int t8534_i = 0; t8534_i < t8533_n; t8534_i++) {
			CynefinItemDrawing item = t8532_l[t8534_i];
			{
				ShapeBounds box = CynefinAnimation.badge(item);
				states!.writeOn(svg, item.owner, (box.minX + box.maxX) / 2.0, (box.minY + box.maxY) / 2.0, box.width, box.height);
			}
		}
		svg.endElement();
	}

	static bool drawsTokens(CynefinLayout layout, MessageDrawing messages) {
		List<CynefinArrow> t8535_l = layout.arrows;
		int t8536_n = t8535_l.length;
		for (int t8537_i = 0; t8537_i < t8536_n; t8537_i++) {
			CynefinArrow arrow = t8535_l[t8537_i];
			{
				if (messages.drawsTokens(arrow.owner)) {
					return true;
				}
			}
		}
		return false;
	}

	static bool drawsStates(CynefinLayout layout, StateDrawing states) {
		for (final String id in layout.domainExtents.keys) {
			{
				if (states.drawsString(id)) {
					return true;
				}
			}
		}
		List<CynefinItemDrawing> t8538_l = layout.items;
		int t8539_n = t8538_l.length;
		for (int t8540_i = 0; t8540_i < t8539_n; t8540_i++) {
			CynefinItemDrawing item = t8538_l[t8540_i];
			{
				if (states.drawsString(item.owner)) {
					return true;
				}
			}
		}
		return false;
	}

	static void writeCurve(SvgWriter svg, String className, CynefinCurve curve) {
		svg.startElementString("path");
		svg.writeAttributeStringString("class", className);
		svg.writeAttributeStringT<CynefinCurve>("d", curve);
		svg.writeAttributeStringString("fill", "none");
		svg.endElement();
	}

	static void writeFill(SvgWriter svg, String? fill) {
		if (fill != null) {
			svg.writeAttributeStringString("fill", fill!);
		}
	}

	static void writeTextSvgWriterStringCynefinTextString(SvgWriter svg, String className, CynefinText text, String baseline) {
		svg.startElementString("text");
		svg.writeAttributeStringString("class", className);
		svg.writeAttributeStringDouble("x", text.x);
		svg.writeAttributeStringDouble("y", text.y);
		svg.writeAttributeStringString("text-anchor", "middle");
		svg.writeAttributeStringString("dominant-baseline", baseline);
		svg.writeText(chars(text.text), 0, text.text.length);
		svg.endElement();
	}

	static void writeTextSvgWriterStringString(SvgWriter svg, String name, String? text) {
		if (text == null) {
			return;
		}
		svg.startElementString(name);
		svg.writeText(chars(text!), 0, text!.length);
		svg.endElement();
	}
}
