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
		List<CynefinRect> t8457_l = layout.quadrants;
		int t8458_n = t8457_l.length;
		for (int t8459_i = 0; t8459_i < t8458_n; t8459_i++) {
			CynefinRect quadrant = t8457_l[t8459_i];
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
		List<CynefinCurve> t8460_l = layout.boundaries;
		int t8461_n = t8460_l.length;
		for (int t8462_i = 0; t8462_i < t8461_n; t8462_i++) {
			CynefinCurve boundary = t8460_l[t8462_i];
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
		SvgValueHandler t8463_h = SvgValueHandler.ofIntIntSvgWriter(26, 10, svg);
		t8463_h.appendLiteral("M");
		t8463_h.appendFormattedDouble(left);
		t8463_h.appendLiteral(",");
		t8463_h.appendFormattedDouble(confusion.y);
		t8463_h.appendLiteral(" A");
		t8463_h.appendFormattedDouble(confusion.radiusX);
		t8463_h.appendLiteral(",");
		t8463_h.appendFormattedDouble(confusion.radiusY);
		t8463_h.appendLiteral(" 0 1,1 ");
		t8463_h.appendFormattedDouble(right);
		t8463_h.appendLiteral(",");
		t8463_h.appendFormattedDouble(confusion.y);
		t8463_h.appendLiteral(" A");
		t8463_h.appendFormattedDouble(confusion.radiusX);
		t8463_h.appendLiteral(",");
		t8463_h.appendFormattedDouble(confusion.radiusY);
		t8463_h.appendLiteral(" 0 1,1 ");
		t8463_h.appendFormattedDouble(left);
		t8463_h.appendLiteral(",");
		t8463_h.appendFormattedDouble(confusion.y);
		t8463_h.appendLiteral(" Z");
		svg.writeAttributeStringSvgValueHandler("d", t8463_h);
		CynefinRenderer.writeFill(svg, confusion.fill);
		svg.writeAttributeStringDouble("fill-opacity", 0.5);
		svg.endElement();
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "cynefin-labels");
		List<CynefinText> t8464_l = layout.domainLabels;
		int t8465_n = t8464_l.length;
		for (int t8466_i = 0; t8466_i < t8465_n; t8466_i++) {
			CynefinText label = t8464_l[t8466_i];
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
		List<CynefinItemDrawing> t8467_l = layout.items;
		int t8468_n = t8467_l.length;
		for (int t8469_i = 0; t8469_i < t8468_n; t8469_i++) {
			CynefinItemDrawing item = t8467_l[t8469_i];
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
			List<CynefinArrow> t8470_l = layout.arrows;
			int t8471_n = t8470_l.length;
			for (int t8472_i = 0; t8472_i < t8471_n; t8472_i++) {
				CynefinArrow arrow = t8470_l[t8472_i];
				{
					bool classed = CynefinRenderer.begin(svg, arrow.owner, animation);
					svg.startElementString("path");
					svg.writeAttributeStringString("class", "cynefinArrowLine");
					SvgValueHandler t8473_h = SvgValueHandler.ofIntIntSvgWriter(7, 6, svg);
					t8473_h.appendLiteral("M");
					t8473_h.appendFormattedDouble(arrow.x1);
					t8473_h.appendLiteral(",");
					t8473_h.appendFormattedDouble(arrow.y1);
					t8473_h.appendLiteral(" Q");
					t8473_h.appendFormattedDouble(arrow.controlX);
					t8473_h.appendLiteral(",");
					t8473_h.appendFormattedDouble(arrow.controlY);
					t8473_h.appendLiteral(" ");
					t8473_h.appendFormattedDouble(arrow.x2);
					t8473_h.appendLiteral(",");
					t8473_h.appendFormattedDouble(arrow.y2);
					svg.writeAttributeStringSvgValueHandler("d", t8473_h);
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
			List<CynefinArrow> t8475_l = layout.arrows;
			int t8476_n = t8475_l.length;
			for (int t8477_i = 0; t8477_i < t8476_n; t8477_i++) {
				CynefinArrow arrow = t8475_l[t8477_i];
				{
					messages!.writeTokens(svg, arrow.owner);
				}
			}
			svg.endElement();
		}
		CynefinText? t8478_p;
		if ((t8478_p = layout.title) != null) {
			CynefinRenderer.writeTextSvgWriterStringCynefinTextString(svg, "cynefinTitle", t8478_p!, "middle");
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
		List<CynefinItemDrawing> t8480_l = layout.items;
		int t8481_n = t8480_l.length;
		for (int t8482_i = 0; t8482_i < t8481_n; t8482_i++) {
			CynefinItemDrawing item = t8480_l[t8482_i];
			{
				ShapeBounds box = CynefinAnimation.badge(item);
				states!.writeOn(svg, item.owner, (box.minX + box.maxX) / 2.0, (box.minY + box.maxY) / 2.0, box.width, box.height);
			}
		}
		svg.endElement();
	}

	static bool drawsTokens(CynefinLayout layout, MessageDrawing messages) {
		List<CynefinArrow> t8483_l = layout.arrows;
		int t8484_n = t8483_l.length;
		for (int t8485_i = 0; t8485_i < t8484_n; t8485_i++) {
			CynefinArrow arrow = t8483_l[t8485_i];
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
		List<CynefinItemDrawing> t8486_l = layout.items;
		int t8487_n = t8486_l.length;
		for (int t8488_i = 0; t8488_i < t8487_n; t8488_i++) {
			CynefinItemDrawing item = t8486_l[t8488_i];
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
