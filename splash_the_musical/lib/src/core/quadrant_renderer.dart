// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class QuadrantRenderer {

	static void render(QuadrantLayout layout, SvgWriter svg, AnimationStylesheet? animation, StateDrawing? states) {
		if (layout == null) {
			throw ArgumentError("ArgumentNullException: layout");
		}
		if (svg == null) {
			throw ArgumentError("ArgumentNullException: svg");
		}
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "main");
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "quadrants");
		List<QuadrantArea> t13861_l = layout.quadrants;
		int t13862_n = t13861_l.length;
		for (int t13863_i = 0; t13863_i < t13862_n; t13863_i++) {
			QuadrantArea quadrant = t13861_l[t13863_i];
			{
				svg.startElementString("g");
				svg.writeAttributeStringString("class", "quadrant");
				svg.startElementString("rect");
				svg.writeAttributeStringDouble("x", quadrant.x);
				svg.writeAttributeStringDouble("y", quadrant.y);
				svg.writeAttributeStringDouble("width", quadrant.width);
				svg.writeAttributeStringDouble("height", quadrant.height);
				QuadrantRenderer.paint(svg, "fill", quadrant.fill);
				svg.endElement();
				QuadrantRenderer.text(svg, quadrant.text);
				svg.endElement();
			}
		}
		svg.endElement();
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "border");
		List<QuadrantLine> t13864_l = layout.borderLines;
		int t13865_n = t13864_l.length;
		for (int t13866_i = 0; t13866_i < t13865_n; t13866_i++) {
			QuadrantLine line = t13864_l[t13866_i];
			{
				svg.startElementString("line");
				svg.writeAttributeStringDouble("x1", line.x1);
				svg.writeAttributeStringDouble("y1", line.y1);
				svg.writeAttributeStringDouble("x2", line.x2);
				svg.writeAttributeStringDouble("y2", line.y2);
				QuadrantRenderer.paint(svg, "stroke", line.stroke);
				svg.writeAttributeStringDouble("stroke-width", line.strokeWidth);
				svg.endElement();
			}
		}
		svg.endElement();
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "data-points");
		for (int i = 0; i < layout.points.length; i++) {
			QuadrantDot point = layout.points[i];
			String id = QuadrantAnimation.drawnId(layout, i);
			svg.startElementString("g");
			svg.writeAttributeStringString("class", "data-point");
			svg.beginLayer(id);
			bool animated = AnimationStylesheet.startGroup(svg, (animation == null) ? null : animation!.classOf(id, 0));
			svg.startElementString("circle");
			svg.writeAttributeStringDouble("cx", point.x);
			svg.writeAttributeStringDouble("cy", point.y);
			svg.writeAttributeStringDouble("r", point.radius);
			QuadrantRenderer.paint(svg, "fill", point.fill);
			QuadrantRenderer.paint(svg, "stroke", point.stroke);
			svg.writeAttributeStringString("stroke-width", point.strokeWidth);
			svg.endElement();
			AnimationStylesheet.endGroup(svg, animated);
			svg.endLayer();
			svg.beginLayer(id);
			animated = AnimationStylesheet.startGroup(svg, (animation == null) ? null : animation!.classOf(id, 0));
			QuadrantRenderer.text(svg, point.text);
			AnimationStylesheet.endGroup(svg, animated);
			svg.endLayer();
			svg.endElement();
		}
		svg.endElement();
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "labels");
		List<QuadrantText> t13867_l = layout.axisLabels;
		int t13868_n = t13867_l.length;
		for (int t13869_i = 0; t13869_i < t13868_n; t13869_i++) {
			QuadrantText label = t13867_l[t13869_i];
			{
				svg.startElementString("g");
				svg.writeAttributeStringString("class", "label");
				QuadrantRenderer.text(svg, label);
				svg.endElement();
			}
		}
		svg.endElement();
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "title");
		QuadrantText? title = null;
		if ((title = layout.title) != null) {
			QuadrantRenderer.text(svg, title!);
		}
		svg.endElement();
		svg.endElement();
		if ((states != null) && QuadrantRenderer.drawsAny(states!, layout)) {
			svg.startElementString("g");
			svg.writeAttributeStringString("class", "stm-states");
			for (int i = 0; i < layout.points.length; i++) {
				ShapeBounds ring = QuadrantAnimation.ring(layout.points[i]);
				states!.writeOn(svg, QuadrantAnimation.drawnId(layout, i), (ring.minX + ring.maxX) / 2.0, (ring.minY + ring.maxY) / 2.0, ring.width, ring.height);
			}
			svg.endElement();
		}
	}

	static void text(SvgWriter svg, QuadrantText text) {
		svg.startElementString("text");
		svg.writeAttributeStringDouble("x", 0.0);
		svg.writeAttributeStringDouble("y", 0.0);
		QuadrantRenderer.paint(svg, "fill", text.fill);
		svg.writeAttributeStringDouble("font-size", text.fontSize);
		svg.writeAttributeStringString("dominant-baseline", text.hanging ? "hanging" : "middle");
		svg.writeAttributeStringString("text-anchor", text.start ? "start" : "middle");
		SvgValueHandler t13871_h = SvgValueHandler.ofIntIntSvgWriter(22, 3, svg);
		t13871_h.appendLiteral("translate(");
		t13871_h.appendFormattedDouble(text.x);
		t13871_h.appendLiteral(", ");
		t13871_h.appendFormattedDouble(text.y);
		t13871_h.appendLiteral(") rotate(");
		t13871_h.appendFormattedDouble(text.rotation);
		t13871_h.appendLiteral(")");
		svg.writeAttributeStringSvgValueHandler("transform", t13871_h);
		svg.writeText(chars(text.text), 0, text.text.length);
		svg.endElement();
	}

	static void paint(SvgWriter svg, String name, String? value) {
		if ((value != null) && SvgValues.isAllowedPaint(chars(value!), 0, value!.length)) {
			svg.writeAttributeStringString(name, value!);
		}
	}

	static bool drawsAny(StateDrawing states, QuadrantLayout layout) {
		for (int i = 0; i < layout.points.length; i++) {
			if (states.drawsString(QuadrantAnimation.drawnId(layout, i))) {
				return true;
			}
		}
		return false;
	}
}
