// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class TimelineRenderer {

	static void render(TimelineLayout layout, SvgWriter svg, String svgId, AnimationStylesheet? animation, StateDrawing? states) {
		if (layout == null) {
			throw ArgumentError("ArgumentNullException: layout");
		}
		if (svg == null) {
			throw ArgumentError("ArgumentNullException: svg");
		}
		if ((layout.hasMarker || (layout.gradient != null)) || (layout.dropShadow != null)) {
			TimelineRenderer.writeDefinitions(layout, svg, svgId);
		}
		for (int i = 0; i < layout.parts.length; i++) {
			if (i == layout.titleAt) {
				TimelineRenderer.writeTitle(layout.title, svg);
			}
			TimelinePart part_ = layout.parts[i];
			String? owner = null;
			if ((owner = part_.owner) != null) {
				svg.beginLayer(owner!);
			}
			String? id = null;
			bool animated = AnimationStylesheet.startGroup(svg, ((id = part_.owner) != null) ? ((animation == null) ? null : animation!.classOf(id!, 0)) : null);
			TimelineNode? node = null;
			TimelineLine? line = null;
			TimelinePart t16092_s = part_;
			if ((node = t16092_s is TimelineNode ? t16092_s as TimelineNode : null) != null) {
				TimelineRenderer.writeNode(node!, svg, svgId);
			} else if ((line = t16092_s is TimelineLine ? t16092_s as TimelineLine : null) != null) {
				TimelineRenderer.writeLine(line!, svg, svgId);
			}
			AnimationStylesheet.endGroup(svg, animated);
			if (part_.owner != null) {
				svg.endLayer();
			}
		}
		if (layout.titleAt >= layout.parts.length) {
			TimelineRenderer.writeTitle(layout.title, svg);
		}
		List<TimelineNode> owners = layout.nodes.where((TimelineNode n) => (n.kind != 2) && (n.owner != null)).toList();
		if ((states != null) && owners.any((TimelineNode n) => states!.drawsString(n.owner!))) {
			svg.startElementString("g");
			svg.writeAttributeStringString("class", "stm-states");
			List<TimelineNode> t16093_l = owners;
			int t16094_n = t16093_l.length;
			for (int t16095_i = 0; t16095_i < t16094_n; t16095_i++) {
				TimelineNode node = t16093_l[t16095_i];
				{
					states!.writeOn(svg, node.owner!, node.x + (node.width / 2.0), node.y + (node.height / 2.0), node.width, node.height);
				}
			}
			svg.endElement();
		}
	}

	static void writeDefinitions(TimelineLayout layout, SvgWriter svg, String svgId) {
		svg.startElementString("defs");
		if (layout.hasMarker) {
			svg.startElementString("marker");
			svg.writeAttributeStringString("id", "${svgId}-arrowhead");
			svg.writeAttributeStringDouble("refX", 5.0);
			svg.writeAttributeStringDouble("refY", 2.0);
			svg.writeAttributeStringDouble("markerWidth", 6.0);
			svg.writeAttributeStringDouble("markerHeight", 4.0);
			svg.writeAttributeStringString("orient", "auto");
			svg.startElementString("path");
			svg.writeAttributeStringString("d", "M 0,0 V 4 L6,2 Z");
			svg.endElement();
			svg.endElement();
		}
		(String, String)? t16096_p;
		if ((t16096_p = layout.dropShadow) != null) {
			svg.startElementString("filter");
			svg.writeAttributeStringString("id", "${svgId}-drop-shadow");
			svg.writeAttributeStringString("height", "130%");
			svg.writeAttributeStringString("width", "130%");
			svg.startElementString("feDropShadow");
			svg.writeAttributeStringDouble("dx", 4.0);
			svg.writeAttributeStringDouble("dy", 4.0);
			svg.writeAttributeStringDouble("stdDeviation", 0.0);
			svg.writeAttributeStringString("flood-opacity", t16096_p!.$2);
			svg.writeAttributeStringString("flood-color", t16096_p!.$1);
			svg.endElement();
			svg.endElement();
		}
		(String, String)? t16097_p;
		if ((t16097_p = layout.gradient) != null) {
			svg.startElementString("linearGradient");
			svg.writeAttributeStringString("id", "${svgId}-gradient");
			svg.writeAttributeStringString("gradientUnits", "objectBoundingBox");
			svg.writeAttributeStringString("x1", "0%");
			svg.writeAttributeStringString("y1", "0%");
			svg.writeAttributeStringString("x2", "100%");
			svg.writeAttributeStringString("y2", "0%");
			List<(String, String)?> t16098_l = <(String, String)?>[("0%", t16097_p!.$1), ("100%", t16097_p!.$2)];
			int t16099_n = t16098_l.length;
			for (int t16100_i = 0; t16100_i < t16099_n; t16100_i++) {
				(String, String) t16101_e = t16098_l[t16100_i]!;
				String offset = t16101_e.$1;
				String color = t16101_e.$2;
				{
					svg.startElementString("stop");
					svg.writeAttributeStringString("offset", offset!);
					if (SvgValues.isAllowedPaint(chars(color!), 0, color!.length)) {
						svg.writeAttributeStringString("stop-color", color!);
					}
					svg.writeAttributeStringDouble("stop-opacity", 1.0);
					svg.endElement();
				}
			}
			svg.endElement();
		}
		svg.endElement();
	}

	static void writeNode(TimelineNode node, SvgWriter svg, String svgId) {
		svg.startElementString("g");
		String? wrapper = null;
		if ((wrapper = node.wrapperClass) != null) {
			svg.writeAttributeStringString("class", wrapper!);
		}
		svg.writeAttributeStringT<SvgTranslate>("transform", SvgTranslate.ofDoubleDoubleString(node.x, node.y, ", "));
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "timeline-node section-${node.section}");
		if (node.neo) {
			svg.writeAttributeStringString("data-look", "neo");
		}
		svg.startElementString("g");
		svg.startElementString("path");
		svg.writeAttributeStringString("id", "${svgId}-node-${node.number.toString()}");
		svg.writeAttributeStringString("class", "node-bkg node-undefined");
		double w = node.width;
		double h = node.height;
		if (node.square) {
			SvgValueHandler t16103_h = SvgValueHandler.ofIntIntSvgWriter(14, 4, svg);
			t16103_h.appendLiteral("M0 ");
			t16103_h.appendFormattedDouble(h - 5.0);
			t16103_h.appendLiteral(" v");
			t16103_h.appendFormattedDouble(-(h - 5.0));
			t16103_h.appendLiteral(" h");
			t16103_h.appendFormattedDouble(w);
			t16103_h.appendLiteral(" v");
			t16103_h.appendFormattedDouble(h);
			t16103_h.appendLiteral(" H0 Z");
			svg.writeAttributeStringSvgValueHandler("d", t16103_h);
		} else {
			SvgValueHandler t16104_h = SvgValueHandler.ofIntIntSvgWriter(34, 4, svg);
			t16104_h.appendLiteral("M0 ");
			t16104_h.appendFormattedDouble(h - 5.0);
			t16104_h.appendLiteral(" v");
			t16104_h.appendFormattedDouble((-h) + 10.0);
			t16104_h.appendLiteral(" q0,-5,5,-5 h");
			t16104_h.appendFormattedDouble(w - 10.0);
			t16104_h.appendLiteral(" q5,0,5,5 v");
			t16104_h.appendFormattedDouble(h - 5.0);
			t16104_h.appendLiteral(" H0 Z");
			svg.writeAttributeStringSvgValueHandler("d", t16104_h);
		}
		svg.endElement();
		if (!node.square) {
			svg.startElementString("line");
			svg.writeAttributeStringString("class", "node-line-${node.section}");
			svg.writeAttributeStringDouble("x1", 0.0);
			svg.writeAttributeStringDouble("y1", h);
			svg.writeAttributeStringDouble("x2", w);
			svg.writeAttributeStringDouble("y2", h);
			svg.endElement();
		}
		svg.endElement();
		svg.startElementString("g");
		svg.writeAttributeStringT<SvgTranslate>("transform", SvgTranslate.ofDoubleDoubleString(node.textX, node.textY, ", "));
		svg.startElementString("text");
		svg.writeAttributeStringString("dy", "1em");
		svg.writeAttributeStringString("alignment-baseline", "middle");
		svg.writeAttributeStringString("dominant-baseline", "middle");
		svg.writeAttributeStringString("text-anchor", "middle");
		for (int i = 0; i < node.text.lines.length; i++) {
			svg.startElementString("tspan");
			svg.writeAttributeStringDouble("x", 0.0);
			svg.writeAttributeStringString("dy", (i == 0) ? "1em" : "1.1em");
			svg.writeText(chars(node.text.lines[i]), 0, node.text.lines[i].length);
			svg.endElement();
		}
		svg.endElement();
		svg.endElement();
		svg.endElement();
		svg.endElement();
	}

	static void writeLine(TimelineLine line, SvgWriter svg, String svgId) {
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "lineWrapper");
		svg.startElementString("line");
		svg.writeAttributeStringDouble("x1", line.x1);
		svg.writeAttributeStringDouble("y1", line.y1);
		svg.writeAttributeStringDouble("x2", line.x2);
		svg.writeAttributeStringDouble("y2", line.y2);
		svg.writeAttributeStringDouble("stroke-width", line.strokeWidth);
		svg.writeAttributeStringString("stroke", "black");
		if (line.arrow) {
			svg.writeAttributeStringString("marker-end", "url(#${svgId}-arrowhead)");
		}
		if (line.dashed) {
			svg.writeAttributeStringString("stroke-dasharray", "5,5");
		}
		svg.endElement();
		svg.endElement();
	}

	static void writeTitle(TimelineTitle? title, SvgWriter svg) {
		if (title == null) {
			return;
		}
		svg.startElementString("text");
		svg.writeAttributeStringDouble("x", title!.x);
		svg.writeAttributeStringDouble("font-size", title!.fontSize);
		svg.writeAttributeStringString("font-weight", "bold");
		svg.writeAttributeStringDouble("y", title!.y);
		svg.writeText(chars(title!.text), 0, title!.text.length);
		svg.endElement();
	}
}
