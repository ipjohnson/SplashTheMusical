// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class XyChartRenderer {

	static void render(XyChartLayout layout, SvgWriter svg, AnimationStylesheet? animation, StateDrawing? states, MessageDrawing? messages) {
		if (layout == null) {
			throw ArgumentError("ArgumentNullException: layout");
		}
		if (svg == null) {
			throw ArgumentError("ArgumentNullException: svg");
		}
		XyChartRendererGroup main = XyChartRendererGroup("main");
		Map<String, XyChartRendererGroup> groups = <String, XyChartRendererGroup>{};
		List<XyChartShape> t18131_l = layout.shapes;
		int t18132_n = t18131_l.length;
		for (int t18133_i = 0; t18133_i < t18132_n; t18133_i++) {
			XyChartShape shape = t18131_l[t18133_i];
			{
				if (shape.isEmpty) {
					continue;
				}
				XyChartRenderer.getGroup(main, groups, shape.groups).children.add(shape);
			}
		}
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "main");
		svg.startElementString("rect");
		svg.writeAttributeStringDouble("width", layout.chartWidth);
		svg.writeAttributeStringDouble("height", layout.chartHeight);
		svg.writeAttributeStringString("class", "background");
		XyChartRenderer.paint(svg, "fill", layout.background);
		svg.endElement();
		XyChartRenderer.writeChildren(svg, main, animation, messages);
		List<String> owners = <String>[];
		Set<String> seen = <String>{};
		List<XyChartShape> t18134_l = layout.shapes;
		int t18135_n = t18134_l.length;
		for (int t18136_i = 0; t18136_i < t18135_n; t18136_i++) {
			XyChartShape shape = t18134_l[t18136_i];
			{
				List<String> t18137_l = shape.owners;
				int t18138_n = t18137_l.length;
				for (int t18139_i = 0; t18139_i < t18138_n; t18139_i++) {
					String owner = t18137_l[t18139_i];
					{
						if (seen.add(owner)) {
							owners.add(owner);
						}
					}
				}
			}
		}
		if (messages != null) {
			List<String> t18140_l = owners;
			int t18141_n = t18140_l.length;
			for (int t18142_i = 0; t18142_i < t18141_n; t18142_i++) {
				String owner = t18140_l[t18142_i];
				{
					messages!.writeValues(svg, owner);
				}
			}
		}
		if ((states != null) && owners.any(states!.drawsString)) {
			svg.startElementString("g");
			svg.writeAttributeStringString("class", "stm-states");
			List<String> t18143_l = owners;
			int t18144_n = t18143_l.length;
			for (int t18145_i = 0; t18145_i < t18144_n; t18145_i++) {
				String owner = t18143_l[t18145_i];
				{
					ShapeBounds box = XyChartAnimation.box(layout, owner);
					if (!box.isEmpty) {
						states!.writeOn(svg, owner, (box.minX + box.maxX) / 2.0, (box.minY + box.maxY) / 2.0, box.width, box.height);
					}
				}
			}
			svg.endElement();
		}
		svg.endElement();
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "mermaid-tmp-group");
		svg.endElement();
	}

	static XyChartRendererGroup getGroup(XyChartRendererGroup main, Map<String, XyChartRendererGroup> groups, List<String> classes) {
		List<XyChartRendererGroup?> element = List<XyChartRendererGroup?>.filled(1, null);
		element[0] = main;
		String prefix = "";
		for (int i = 0; i < classes.length; i++) {
			List<XyChartRendererGroup?> previous = List<XyChartRendererGroup?>.filled(1, null);
			XyChartRendererGroup parent = ((i > 0) && (dictionaryTryGetValue<String, XyChartRendererGroup>(groups, prefix, previous, null))) ? previous[0]! : main;
			prefix = "${prefix}${classes[i]}";
			if (!(dictionaryTryGetValue<String, XyChartRendererGroup>(groups, prefix, element, null))) {
				element[0] = XyChartRendererGroup(classes[i]);
				groups[prefix] = element[0]!;
				parent.children.add(element[0]!);
			}
		}
		return element[0]!;
	}

	static void writeChildren(SvgWriter svg, XyChartRendererGroup group, AnimationStylesheet? animation, MessageDrawing? messages) {
		List<Object> t18146_l = group.children;
		int t18147_n = t18146_l.length;
		for (int t18148_i = 0; t18148_i < t18147_n; t18148_i++) {
			Object child = t18146_l[t18148_i];
			{
				XyChartRendererGroup? inner = null;
				if ((inner = child is XyChartRendererGroup ? child as XyChartRendererGroup : null) != null) {
					svg.startElementString("g");
					svg.writeAttributeStringString("class", inner!.class_);
					XyChartRenderer.writeChildren(svg, inner!, animation, messages);
					svg.endElement();
				} else {
					XyChartRenderer.writeShape(svg, child as XyChartShape, animation, messages);
				}
			}
		}
	}

	static void writeShape(SvgWriter svg, XyChartShape shape, AnimationStylesheet? animation, MessageDrawing? messages) {
		bool bars = (shape.rects.length > 0) && (shape.owners.length == shape.rects.length);
		String? whole = ((!bars) && (shape.owners.length == 1)) ? shape.owners[0] : null;
		List<String> labelled = <String>[];
		for (int i = 0; i < shape.rects.length; i++) {
			XyChartRect rect = shape.rects[i];
			String? owner = bars ? shape.owners[i] : null;
			if (((owner != null) && (rect.width > 0.0)) && (rect.height > 0.0)) {
				labelled.add(owner!);
			}
			bool animated = XyChartRenderer.begin(svg, owner, animation);
			svg.startElementString("rect");
			XyChartRenderer.number(svg, "x", rect.x);
			XyChartRenderer.number(svg, "y", rect.y);
			XyChartRenderer.number(svg, "width", rect.width);
			XyChartRenderer.number(svg, "height", rect.height);
			XyChartRenderer.paint(svg, "fill", rect.fill);
			XyChartRenderer.paint(svg, "stroke", rect.stroke);
			svg.writeAttributeStringDouble("stroke-width", rect.strokeWidth);
			svg.endElement();
			XyChartRenderer.end(svg, owner, animated);
			if (owner != null) {
				if (messages != null) {
					messages!.writeLink(svg, owner!);
				}
			}
		}
		for (int i = 0; i < shape.dataLabels.length; i++) {
			XyChartDataLabel label = shape.dataLabels[i];
			String? owner = (i < labelled.length) ? labelled[i] : null;
			bool animated = XyChartRenderer.begin(svg, owner, animation);
			svg.startElementString("text");
			XyChartRenderer.number(svg, "x", label.x);
			XyChartRenderer.number(svg, "y", label.y);
			svg.writeAttributeStringString("text-anchor", label.anchor);
			svg.writeAttributeStringString("dominant-baseline", label.baseline);
			XyChartRenderer.paint(svg, "fill", label.fill);
			if (label.fontSize >= 0.0) {
				SvgValueHandler t18149_h = SvgValueHandler.ofIntIntSvgWriter(2, 1, svg);
				t18149_h.appendFormattedDouble(label.fontSize);
				t18149_h.appendLiteral("px");
				svg.writeAttributeStringSvgValueHandler("font-size", t18149_h);
			}
			svg.writeText(chars(label.text), 0, label.text.length);
			svg.endElement();
			XyChartRenderer.end(svg, owner, animated);
		}
		bool plotted = XyChartRenderer.begin(svg, whole, animation);
		List<XyChartText> t18150_l = shape.texts;
		int t18151_n = t18150_l.length;
		for (int t18152_i = 0; t18152_i < t18151_n; t18152_i++) {
			XyChartText text = t18150_l[t18152_i];
			{
				svg.startElementString("text");
				svg.writeAttributeStringDouble("x", 0.0);
				svg.writeAttributeStringDouble("y", 0.0);
				XyChartRenderer.paint(svg, "fill", text.fill);
				svg.writeAttributeStringDouble("font-size", text.fontSize);
				svg.writeAttributeStringString("dominant-baseline", (text.verticalPos == "top") ? "text-before-edge" : "middle");
				String t18153_s;
				svg.writeAttributeStringString("text-anchor", ((t18153_s = text.horizontalPos) == "left") ? "start" : ((t18153_s == "right") ? "end" : "middle"));
				SvgValueHandler t18154_h = SvgValueHandler.ofIntIntSvgWriter(22, 3, svg);
				t18154_h.appendLiteral("translate(");
				t18154_h.appendFormattedDouble(text.x);
				t18154_h.appendLiteral(", ");
				t18154_h.appendFormattedDouble(text.y);
				t18154_h.appendLiteral(") rotate(");
				t18154_h.appendFormattedDouble(text.rotation);
				t18154_h.appendLiteral(")");
				svg.writeAttributeStringSvgValueHandler("transform", t18154_h);
				svg.writeText(chars(text.shown), 0, text.shown.length);
				svg.endElement();
			}
		}
		List<XyChartPath> t18155_l = shape.paths;
		int t18156_n = t18155_l.length;
		for (int t18157_i = 0; t18157_i < t18156_n; t18157_i++) {
			XyChartPath path = t18155_l[t18157_i];
			{
				svg.startElementString("path");
				if (path.d.length > 0) {
					svg.writeAttributeStringString("d", path.d);
				}
				svg.writeAttributeStringString("fill", path.fill ?? "none");
				XyChartRenderer.paint(svg, "stroke", path.stroke);
				svg.writeAttributeStringDouble("stroke-width", path.strokeWidth);
				svg.endElement();
			}
		}
		XyChartRenderer.end(svg, whole, plotted);
	}

	static bool begin(SvgWriter svg, String? id, AnimationStylesheet? animation) {
		if (id == null) {
			return false;
		}
		svg.beginLayer(id!);
		return AnimationStylesheet.startGroup(svg, (animation == null) ? null : animation!.classOf(id!, 0));
	}

	static void end(SvgWriter svg, String? id, bool animated) {
		if (id == null) {
			return;
		}
		AnimationStylesheet.endGroup(svg, animated);
		svg.endLayer();
	}

	static void number(SvgWriter svg, String name, double value) {
		if (value.isFinite) {
			svg.writeAttributeStringDouble(name, value);
		}
	}

	static void paint(SvgWriter svg, String name, String? value) {
		if ((value != null) && SvgValues.isAllowedPaint(chars(value!), 0, value!.length)) {
			svg.writeAttributeStringString(name, value!);
		}
	}
}
