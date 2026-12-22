// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class WardleyRenderer {

	static void render(WardleyLayout layout, SvgWriter svg, String svgId, DiagramRenderContext? context) {
		if (layout == null) {
			throw ArgumentError("ArgumentNullException: layout");
		}
		if (svg == null) {
			throw ArgumentError("ArgumentNullException: svg");
		}
		svg.startElementString("defs");
		WardleyRenderer.marker(svg, "arrow-${svgId}", "6", "auto-start-reverse", 9.0, "M 0 0 L 10 5 L 0 10 z", layout.evolutionStroke);
		WardleyRenderer.marker(svg, "link-arrow-end-${svgId}", "5", "auto", 9.0, "M 0 0 L 10 5 L 0 10 z", layout.linkStroke);
		WardleyRenderer.marker(svg, "link-arrow-start-${svgId}", "5", "auto", 1.0, "M 10 0 L 0 5 L 10 10 z", layout.linkStroke);
		svg.endElement();
		WardleyRendererDrawing drawing = WardleyRendererDrawing(svg, svgId, (context == null) ? null : context!.animation, (context == null) ? null : context!.states, (context == null) ? null : context!.messages, (context == null) ? null : context!.scaled);
		drawing.write(layout.map);
		drawing.writeAfter(layout.map);
	}

	static void marker(SvgWriter svg, String id, String size, String orient, double refX, String path, String? fill) {
		svg.startElementString("marker");
		svg.writeAttributeStringString("id", id);
		svg.writeAttributeStringString("viewBox", "0 0 10 10");
		svg.writeAttributeStringDouble("refX", refX);
		svg.writeAttributeStringDouble("refY", 5.0);
		svg.writeAttributeStringString("markerWidth", size);
		svg.writeAttributeStringString("markerHeight", size);
		svg.writeAttributeStringString("orient", orient);
		svg.startElementString("path");
		svg.writeAttributeStringString("d", path);
		WardleyRenderer.paint(svg, "fill", fill);
		svg.writeAttributeStringString("stroke", "none");
		svg.endElement();
		svg.endElement();
	}

	static void write(SvgWriter svg, IWardleyShape shape, String svgId, bool edge) {
		WardleyLine? line = null;
		WardleyCircle? circle = null;
		WardleyRect? rect = null;
		WardleyArrowPath? arrow = null;
		WardleyText? text = null;
		IWardleyShape t17648_s = shape;
		if ((line = t17648_s is WardleyLine ? t17648_s as WardleyLine : null) != null) {
			svg.startElementString("line");
			WardleyRenderer.class_(svg, line!.class_);
			WardleyRenderer.coordinate(svg, "x1", line!.x1);
			WardleyRenderer.coordinate(svg, "y1", line!.y1);
			WardleyRenderer.coordinate(svg, "x2", line!.x2);
			WardleyRenderer.coordinate(svg, "y2", line!.y2);
			WardleyRenderer.paint(svg, "stroke", line!.stroke);
			if (line!.strokeWidth > 0.0) {
				svg.writeAttributeStringDouble("stroke-width", line!.strokeWidth);
			}
			String? dash = null;
			if ((dash = line!.dashArray) != null) {
				svg.writeAttributeStringString("stroke-dasharray", dash!);
			}
			double? t17650_p;
			if ((t17650_p = line!.opacity) != null) {
				svg.writeAttributeStringDouble("opacity", t17650_p!);
			}
			WardleyRenderer.markerAttribute(svg, "marker-end", line!.markerEnd, svgId);
			WardleyRenderer.markerAttribute(svg, "marker-start", line!.markerStart, svgId);
			if (edge) {
				svg.writeAttributeStringString("data-edge", "true");
			}
			svg.endElement();
		} else if ((circle = t17648_s is WardleyCircle ? t17648_s as WardleyCircle : null) != null) {
			svg.startElementString("circle");
			WardleyRenderer.class_(svg, circle!.class_);
			svg.writeAttributeStringDouble("cx", circle!.cx);
			svg.writeAttributeStringDouble("cy", circle!.cy);
			svg.writeAttributeStringDouble("r", circle!.r);
			WardleyRenderer.paint(svg, "fill", circle!.fill);
			WardleyRenderer.paint(svg, "stroke", circle!.stroke);
			svg.writeAttributeStringDouble("stroke-width", circle!.strokeWidth);
			svg.endElement();
		} else if ((rect = t17648_s is WardleyRect ? t17648_s as WardleyRect : null) != null) {
			svg.startElementString("rect");
			WardleyRenderer.class_(svg, rect!.class_);
			double? t17651_p;
			if ((t17651_p = rect!.x) != null) {
				svg.writeAttributeStringDouble("x", t17651_p!);
			}
			double? t17652_p;
			if ((t17652_p = rect!.y) != null) {
				svg.writeAttributeStringDouble("y", t17652_p!);
			}
			svg.writeAttributeStringDouble("width", rect!.width);
			svg.writeAttributeStringDouble("height", rect!.height);
			WardleyRenderer.paint(svg, "fill", rect!.fill);
			WardleyRenderer.paint(svg, "stroke", rect!.stroke);
			double? t17653_p;
			if ((t17653_p = rect!.strokeWidth) != null) {
				svg.writeAttributeStringDouble("stroke-width", t17653_p!);
			}
			double? t17654_p;
			if ((t17654_p = rect!.radius) != null) {
				svg.writeAttributeStringDouble("rx", t17654_p!);
				svg.writeAttributeStringDouble("ry", t17654_p!);
			}
			svg.endElement();
		} else if ((arrow = t17648_s is WardleyArrowPath ? t17648_s as WardleyArrowPath : null) != null) {
			List<(double, double)> p = arrow!.points;
			svg.startElementString("path");
			SvgValueHandler t17655_h = SvgValueHandler.ofIntIntSvgWriter(29, 14, svg);
			t17655_h.appendLiteral("M ");
			t17655_h.appendFormattedDouble(p[0].$1);
			t17655_h.appendLiteral(" ");
			t17655_h.appendFormattedDouble(p[0].$2);
			t17655_h.appendLiteral(" L ");
			t17655_h.appendFormattedDouble(p[1].$1);
			t17655_h.appendLiteral(" ");
			t17655_h.appendFormattedDouble(p[1].$2);
			t17655_h.appendLiteral(" L ");
			t17655_h.appendFormattedDouble(p[2].$1);
			t17655_h.appendLiteral(" ");
			t17655_h.appendFormattedDouble(p[2].$2);
			t17655_h.appendLiteral(" L ");
			t17655_h.appendFormattedDouble(p[3].$1);
			t17655_h.appendLiteral(" ");
			t17655_h.appendFormattedDouble(p[3].$2);
			t17655_h.appendLiteral(" L ");
			t17655_h.appendFormattedDouble(p[4].$1);
			t17655_h.appendLiteral(" ");
			t17655_h.appendFormattedDouble(p[4].$2);
			t17655_h.appendLiteral(" L ");
			t17655_h.appendFormattedDouble(p[5].$1);
			t17655_h.appendLiteral(" ");
			t17655_h.appendFormattedDouble(p[5].$2);
			t17655_h.appendLiteral(" L ");
			t17655_h.appendFormattedDouble(p[6].$1);
			t17655_h.appendLiteral(" ");
			t17655_h.appendFormattedDouble(p[6].$2);
			t17655_h.appendLiteral(" Z");
			svg.writeAttributeStringSvgValueHandler("d", t17655_h);
			WardleyRenderer.paint(svg, "fill", arrow!.fill);
			WardleyRenderer.paint(svg, "stroke", arrow!.stroke);
			svg.writeAttributeStringDouble("stroke-width", 1.0);
			svg.endElement();
		} else if ((text = t17648_s is WardleyText ? t17648_s as WardleyText : null) != null) {
			svg.startElementString("text");
			WardleyRenderer.class_(svg, text!.class_);
			WardleyRenderer.coordinate(svg, "x", text!.x);
			WardleyRenderer.coordinate(svg, "y", text!.y);
			WardleyRenderer.paint(svg, "fill", text!.fill);
			svg.writeAttributeStringDouble("font-size", text!.fontSize);
			String? weight = null;
			if ((weight = text!.fontWeight) != null) {
				svg.writeAttributeStringString("font-weight", weight!);
			}
			String? anchor = null;
			if ((anchor = text!.anchor) != null) {
				svg.writeAttributeStringString("text-anchor", anchor!);
			}
			String? baseline = null;
			if ((baseline = text!.baseline) != null) {
				svg.writeAttributeStringString("dominant-baseline", baseline!);
			}
			(double, double, double)? t17659_p;
			if (((((t17659_p = text!.rotation) != null) && t17659_p!.$1.isFinite) && t17659_p!.$2.isFinite) && t17659_p!.$3.isFinite) {
				SvgValueHandler t17660_h = SvgValueHandler.ofIntIntSvgWriter(10, 3, svg);
				t17660_h.appendLiteral("rotate(");
				t17660_h.appendFormattedDouble(t17659_p!.$1);
				t17660_h.appendLiteral(" ");
				t17660_h.appendFormattedDouble(t17659_p!.$2);
				t17660_h.appendLiteral(" ");
				t17660_h.appendFormattedDouble(t17659_p!.$3);
				t17660_h.appendLiteral(")");
				svg.writeAttributeStringSvgValueHandler("transform", t17660_h);
			}
			svg.writeText(chars(text!.text), 0, text!.text.length);
			svg.endElement();
		}
	}

	static void coordinate(SvgWriter svg, String name, double value) {
		if (value.isFinite) {
			svg.writeAttributeStringDouble(name, value);
		}
	}

	static void class_(SvgWriter svg, String? cls) {
		if (cls != null) {
			svg.writeAttributeStringString("class", cls!);
		}
	}

	static void markerAttribute(SvgWriter svg, String name, int marker, String svgId) {
		String? prefix = (marker == 1) ? "url(#arrow-" : ((marker == 2) ? "url(#link-arrow-end-" : ((marker == 3) ? "url(#link-arrow-start-" : null));
		if (prefix != null) {
			svg.writeAttributeStringString(name, "${prefix!}${svgId})");
		}
	}

	static void paint(SvgWriter svg, String name, String? value) {
		if ((value != null) && SvgValues.isAllowedPaint(chars(value!), 0, value!.length)) {
			svg.writeAttributeStringString(name, value!);
		}
	}
}
