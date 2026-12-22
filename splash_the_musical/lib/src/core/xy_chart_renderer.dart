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
		List<XyChartShape> t17964_l = layout.shapes;
		int t17965_n = t17964_l.length;
		for (int t17966_i = 0; t17966_i < t17965_n; t17966_i++) {
			XyChartShape shape = t17964_l[t17966_i];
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
		List<XyChartShape> t17967_l = layout.shapes;
		int t17968_n = t17967_l.length;
		for (int t17969_i = 0; t17969_i < t17968_n; t17969_i++) {
			XyChartShape shape = t17967_l[t17969_i];
			{
				List<String> t17970_l = shape.owners;
				int t17971_n = t17970_l.length;
				for (int t17972_i = 0; t17972_i < t17971_n; t17972_i++) {
					String owner = t17970_l[t17972_i];
					{
						if (seen.add(owner)) {
							owners.add(owner);
						}
					}
				}
			}
		}
		if (messages != null) {
			List<String> t17973_l = owners;
			int t17974_n = t17973_l.length;
			for (int t17975_i = 0; t17975_i < t17974_n; t17975_i++) {
				String owner = t17973_l[t17975_i];
				{
					messages!.writeValues(svg, owner);
				}
			}
		}
		if ((states != null) && owners.any(states!.drawsString)) {
			svg.startElementString("g");
			svg.writeAttributeStringString("class", "stm-states");
			List<String> t17976_l = owners;
			int t17977_n = t17976_l.length;
			for (int t17978_i = 0; t17978_i < t17977_n; t17978_i++) {
				String owner = t17976_l[t17978_i];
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
		List<Object> t17979_l = group.children;
		int t17980_n = t17979_l.length;
		for (int t17981_i = 0; t17981_i < t17980_n; t17981_i++) {
			Object child = t17979_l[t17981_i];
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
				SvgValueHandler t17982_h = SvgValueHandler.ofIntIntSvgWriter(2, 1, svg);
				t17982_h.appendFormattedDouble(label.fontSize);
				t17982_h.appendLiteral("px");
				svg.writeAttributeStringSvgValueHandler("font-size", t17982_h);
			}
			svg.writeText(chars(label.text), 0, label.text.length);
			svg.endElement();
			XyChartRenderer.end(svg, owner, animated);
		}
		bool plotted = XyChartRenderer.begin(svg, whole, animation);
		List<XyChartText> t17983_l = shape.texts;
		int t17984_n = t17983_l.length;
		for (int t17985_i = 0; t17985_i < t17984_n; t17985_i++) {
			XyChartText text = t17983_l[t17985_i];
			{
				svg.startElementString("text");
				svg.writeAttributeStringDouble("x", 0.0);
				svg.writeAttributeStringDouble("y", 0.0);
				XyChartRenderer.paint(svg, "fill", text.fill);
				svg.writeAttributeStringDouble("font-size", text.fontSize);
				svg.writeAttributeStringString("dominant-baseline", (text.verticalPos == "top") ? "text-before-edge" : "middle");
				String t17986_s;
				svg.writeAttributeStringString("text-anchor", ((t17986_s = text.horizontalPos) == "left") ? "start" : ((t17986_s == "right") ? "end" : "middle"));
				SvgValueHandler t17987_h = SvgValueHandler.ofIntIntSvgWriter(22, 3, svg);
				t17987_h.appendLiteral("translate(");
				t17987_h.appendFormattedDouble(text.x);
				t17987_h.appendLiteral(", ");
				t17987_h.appendFormattedDouble(text.y);
				t17987_h.appendLiteral(") rotate(");
				t17987_h.appendFormattedDouble(text.rotation);
				t17987_h.appendLiteral(")");
				svg.writeAttributeStringSvgValueHandler("transform", t17987_h);
				svg.writeText(chars(text.shown), 0, text.shown.length);
				svg.endElement();
			}
		}
		List<XyChartPath> t17988_l = shape.paths;
		int t17989_n = t17988_l.length;
		for (int t17990_i = 0; t17990_i < t17989_n; t17990_i++) {
			XyChartPath path = t17988_l[t17990_i];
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
