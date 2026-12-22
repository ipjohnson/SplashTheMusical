// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class RailroadRenderer {

	static void render(RailroadLayout layout, SvgWriter svg, AnimationStylesheet? animation, StateDrawing? states, Set<String>? scaled) {
		if (layout == null) {
			throw ArgumentError("ArgumentNullException: layout");
		}
		if (svg == null) {
			throw ArgumentError("ArgumentNullException: svg");
		}
		List<RailroadRuleDrawing> t14086_l = layout.rules;
		int t14087_n = t14086_l.length;
		for (int t14088_i = 0; t14088_i < t14087_n; t14088_i++) {
			RailroadRuleDrawing rule = t14086_l[t14088_i];
			{
				RailroadRendererDrawing drawing = RailroadRendererDrawing(svg, layout.cornerRadius, rule.owner, animation, ((scaled != null) && scaled!.contains(rule.owner)) ? RailroadAnimation.extent(rule, layout.font.size) : null);
				svg.startElementString("g");
				svg.writeAttributeStringString("class", "railroad-rule");
				svg.writeAttributeStringT<SvgTranslate>("transform", SvgTranslate.ofDoubleDoubleString(0.0, rule.y, ", "));
				svg.startElementString("g");
				svg.writeAttributeStringT<SvgTranslate>("transform", SvgTranslate.ofDoubleDoubleString(rule.definitionX, rule.definitionY, ", "));
				drawing.writeItem(rule.definition, rule.definitionX, rule.y + rule.definitionY);
				svg.endElement();
				bool classed = drawing.begin(rule.owner);
				svg.startElementString("g");
				svg.writeAttributeStringString("class", "railroad-rule-name-group");
				svg.startElementString("text");
				svg.writeAttributeStringString("class", "railroad-rule-name");
				svg.writeAttributeStringDouble("x", 0.0);
				svg.writeAttributeStringDouble("y", rule.baselineY);
				svg.writeText(chars(rule.name), 0, rule.name.length);
				svg.endElement();
				svg.endElement();
				RailroadRenderer.writeMarker(svg, "railroad-start", rule.startX, rule.baselineY, rule.markerRadius);
				RailroadRenderer.writeMarker(svg, "railroad-end", rule.endX, rule.baselineY, rule.markerRadius);
				double definitionEnd = rule.definitionX + rule.definition.width;
				svg.startElementString("path");
				svg.writeAttributeStringString("class", "railroad-line");
				SvgValueHandler t14089_h = SvgValueHandler.ofIntIntSvgWriter(15, 8, svg);
				t14089_h.appendLiteral("M ");
				t14089_h.appendFormattedDouble(rule.startX + rule.markerRadius);
				t14089_h.appendLiteral(" ");
				t14089_h.appendFormattedDouble(rule.baselineY);
				t14089_h.appendLiteral(" L ");
				t14089_h.appendFormattedDouble(rule.definitionX);
				t14089_h.appendLiteral(" ");
				t14089_h.appendFormattedDouble(rule.baselineY);
				t14089_h.appendLiteral(" M ");
				t14089_h.appendFormattedDouble(definitionEnd);
				t14089_h.appendLiteral(" ");
				t14089_h.appendFormattedDouble(rule.baselineY);
				t14089_h.appendLiteral(" L ");
				t14089_h.appendFormattedDouble(rule.endX - rule.markerRadius);
				t14089_h.appendLiteral(" ");
				t14089_h.appendFormattedDouble(rule.baselineY);
				svg.writeAttributeStringSvgValueHandler("d", t14089_h);
				svg.endElement();
				drawing.end(classed, 0.0, rule.y);
				svg.endElement();
			}
		}
		RailroadRenderer.writeStates(svg, layout, states);
	}

	static void writeStates(SvgWriter svg, RailroadLayout layout, StateDrawing? states) {
		if (states == null) {
			return;
		}
		List<(String, ShapeBounds)> rings = <(String, ShapeBounds)>[];
		List<RailroadRuleDrawing> t14090_l = layout.rules;
		int t14091_n = t14090_l.length;
		for (int t14092_i = 0; t14092_i < t14091_n; t14092_i++) {
			RailroadRuleDrawing rule = t14090_l[t14092_i];
			{
				rings.add((rule.owner, RailroadAnimation.nameBox(rule, layout.font.size)));
			}
		}
		listAddRange(rings, RailroadAnimation.boxes(layout));
		if (!rings.any(((String, ShapeBounds) r) => states!.drawsString(r.$1))) {
			return;
		}
		svg.startElementSvgName(SvgName.G);
		svg.writeAttributeSvgNameString(SvgName.Class, "stm-states");
		List<(String, ShapeBounds)> t14093_l = rings;
		int t14094_n = t14093_l.length;
		for (int t14095_i = 0; t14095_i < t14094_n; t14095_i++) {
			(String, ShapeBounds) t14096_e = t14093_l[t14095_i];
			String id = t14096_e.$1;
			ShapeBounds box = t14096_e.$2;
			{
				states!.writeOn(svg, id!, (box.minX + box.maxX) / 2.0, (box.minY + box.maxY) / 2.0, box.width, box.height);
			}
		}
		svg.endElement();
	}

	static void writeItem(SvgWriter svg, RailroadItem item, double? cornerRadius, RailroadRendererDrawing drawing, double x, double y) {
		svg.startElementString("g");
		svg.writeAttributeStringString("class", RailroadRenderer.class_(item.kind));
		if (item.placed) {
			svg.writeAttributeStringT<SvgTranslate>("transform", SvgTranslate.ofDoubleDoubleString(item.x, item.y, ", "));
			x += item.x;
			y += item.y;
		}
		int t14097_p;
		if ((((t14097_p = item.kind) == 0) || (t14097_p == 1)) || (t14097_p == 2)) {
			svg.startElementString("rect");
			svg.writeAttributeStringDouble("x", 0.0);
			svg.writeAttributeStringDouble("y", 0.0);
			svg.writeAttributeStringDouble("width", item.width);
			svg.writeAttributeStringDouble("height", item.height);
			if (item.kind == 0) {
				svg.writeAttributeStringDouble("rx", 10.0);
				svg.writeAttributeStringDouble("ry", 10.0);
			} else if (cornerRadius != null) {
				svg.writeAttributeStringDouble("rx", cornerRadius!);
				svg.writeAttributeStringDouble("ry", cornerRadius!);
			}
			svg.endElement();
			svg.startElementString("text");
			svg.writeAttributeStringDouble("x", item.width / 2.0);
			svg.writeAttributeStringDouble("y", item.height / 2.0);
			svg.writeAttributeStringString("dominant-baseline", "middle");
			svg.writeText(chars(item.text), 0, item.text.length);
			svg.endElement();
		} else {
			int next = 0;
			for (int i = 0; i < item.children.length; i++) {
				drawing.writeItem(item.children[i], x, y);
				int start = next;
				while ((next < item.paths.length) && (item.paths[next].after == i)) {
					next++;
				}
				if (next > start) {
					drawing.writeLines(item.paths, start, next - start, x, y);
				}
			}
		}
		svg.endElement();
	}

	static void writeMarker(SvgWriter svg, String className, double x, double y, double radius) {
		svg.startElementString("g");
		svg.writeAttributeStringString("class", className);
		svg.startElementString("circle");
		svg.writeAttributeStringDouble("cx", x);
		svg.writeAttributeStringDouble("cy", y);
		svg.writeAttributeStringDouble("r", radius);
		svg.endElement();
		svg.endElement();
	}

	static String class_(int kind) {
		return (kind == 0) ? "railroad-terminal" : ((kind == 1) ? "railroad-nonterminal" : ((kind == 2) ? "railroad-special" : ((kind == 3) ? "railroad-sequence" : ((kind == 4) ? "railroad-choice" : ((kind == 5) ? "railroad-optional" : "railroad-repetition")))));
	}
}
