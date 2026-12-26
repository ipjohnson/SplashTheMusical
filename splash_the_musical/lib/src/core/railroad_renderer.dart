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
		List<RailroadRuleDrawing> t14255_l = layout.rules;
		int t14256_n = t14255_l.length;
		for (int t14257_i = 0; t14257_i < t14256_n; t14257_i++) {
			RailroadRuleDrawing rule = t14255_l[t14257_i];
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
				SvgValueHandler t14258_h = SvgValueHandler.ofIntIntSvgWriter(15, 8, svg);
				t14258_h.appendLiteral("M ");
				t14258_h.appendFormattedDouble(rule.startX + rule.markerRadius);
				t14258_h.appendLiteral(" ");
				t14258_h.appendFormattedDouble(rule.baselineY);
				t14258_h.appendLiteral(" L ");
				t14258_h.appendFormattedDouble(rule.definitionX);
				t14258_h.appendLiteral(" ");
				t14258_h.appendFormattedDouble(rule.baselineY);
				t14258_h.appendLiteral(" M ");
				t14258_h.appendFormattedDouble(definitionEnd);
				t14258_h.appendLiteral(" ");
				t14258_h.appendFormattedDouble(rule.baselineY);
				t14258_h.appendLiteral(" L ");
				t14258_h.appendFormattedDouble(rule.endX - rule.markerRadius);
				t14258_h.appendLiteral(" ");
				t14258_h.appendFormattedDouble(rule.baselineY);
				svg.writeAttributeStringSvgValueHandler("d", t14258_h);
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
		List<RailroadRuleDrawing> t14259_l = layout.rules;
		int t14260_n = t14259_l.length;
		for (int t14261_i = 0; t14261_i < t14260_n; t14261_i++) {
			RailroadRuleDrawing rule = t14259_l[t14261_i];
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
		List<(String, ShapeBounds)> t14262_l = rings;
		int t14263_n = t14262_l.length;
		for (int t14264_i = 0; t14264_i < t14263_n; t14264_i++) {
			(String, ShapeBounds) t14265_e = t14262_l[t14264_i];
			String id = t14265_e.$1;
			ShapeBounds box = t14265_e.$2;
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
		int t14266_p;
		if ((((t14266_p = item.kind) == 0) || (t14266_p == 1)) || (t14266_p == 2)) {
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
