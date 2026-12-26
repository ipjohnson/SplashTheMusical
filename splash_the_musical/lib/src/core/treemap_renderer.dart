// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class TreemapRenderer {

	static void render(TreemapLayout layout, SvgWriter svg, String svgId, AnimationStylesheet? animation, StateDrawing? states) {
		if (layout == null) {
			throw ArgumentError("ArgumentNullException: layout");
		}
		if (svg == null) {
			throw ArgumentError("ArgumentNullException: svg");
		}
		String? title = null;
		if ((title = layout.title) != null) {
			svg.startElementString("text");
			svg.writeAttributeStringDouble("x", layout.titleX);
			svg.writeAttributeStringDouble("y", layout.titleHeight / 2.0);
			svg.writeAttributeStringString("class", "treemapTitle");
			svg.writeAttributeStringString("text-anchor", "middle");
			svg.writeAttributeStringString("dominant-baseline", "middle");
			svg.writeText(chars(title!), 0, title!.length);
			svg.endElement();
		}
		svg.startElementString("g");
		SvgValueHandler t16589_h = SvgValueHandler.ofIntIntSvgWriter(14, 1, svg);
		t16589_h.appendLiteral("translate(0, ");
		t16589_h.appendFormattedDouble(layout.titleHeight);
		t16589_h.appendLiteral(")");
		svg.writeAttributeStringSvgValueHandler("transform", t16589_h);
		svg.writeAttributeStringString("class", "treemapContainer");
		Map<TreemapNode, String>? ids = ((svg.recordsLayers || (animation != null)) || (states != null)) ? layout.animationIds : null;
		List<TreemapSectionDrawing> t16590_l = layout.sections;
		int t16591_n = t16590_l.length;
		for (int t16592_i = 0; t16592_i < t16591_n; t16592_i++) {
			TreemapSectionDrawing section = t16590_l[t16592_i];
			{
				String? id = (((section != null) && (section.node != null)) && (section.label != null)) ? ((ids == null) ? null : (ids![section.node!])) : null;
				bool animated = TreemapRenderer.begin(svg, id, animation);
				TreemapRenderer.section(section, svg, svgId);
				TreemapRenderer.end(svg, id, animated);
			}
		}
		List<TreemapLeafDrawing> t16595_l = layout.leaves;
		int t16596_n = t16595_l.length;
		for (int t16597_i = 0; t16597_i < t16596_n; t16597_i++) {
			TreemapLeafDrawing leaf = t16595_l[t16597_i];
			{
				TreemapNode? node = null;
				String? id = ((node = leaf.node) != null) ? ((ids == null) ? null : (ids![node!])) : null;
				bool animated = TreemapRenderer.begin(svg, id, animation);
				TreemapRenderer.leaf(leaf, svg, svgId);
				TreemapRenderer.end(svg, id, animated);
			}
		}
		if ((states != null) && (ids != null)) {
			TreemapRenderer.writeStates(layout, svg, ids!, states!);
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

	static void end(SvgWriter svg, String? id, bool animated) {
		if (id != null) {
			AnimationStylesheet.endGroup(svg, animated);
			svg.endLayer();
		}
	}

	static void writeStates(TreemapLayout layout, SvgWriter svg, Map<TreemapNode, String> ids, StateDrawing states) {
		List<(String, TreemapBox)> boxes = <(String, TreemapBox)>[];
		List<TreemapSectionDrawing> t16599_l = layout.sections;
		int t16600_n = t16599_l.length;
		for (int t16601_i = 0; t16601_i < t16600_n; t16601_i++) {
			TreemapSectionDrawing section = t16599_l[t16601_i];
			{
				List<String?> id = List<String?>.filled(1, null);
				if (((((section != null) && (section.node != null)) && (section.label != null)) && (dictionaryTryGetValue<TreemapNode, String>(ids, section.node!, id, null))) && states.drawsString(id[0]!)) {
					boxes.add((id[0]!, section.box));
				}
			}
		}
		List<TreemapLeafDrawing> t16604_l = layout.leaves;
		int t16605_n = t16604_l.length;
		for (int t16606_i = 0; t16606_i < t16605_n; t16606_i++) {
			TreemapLeafDrawing leaf = t16604_l[t16606_i];
			{
				List<String?> id = List<String?>.filled(1, null);
				TreemapNode? node = null;
				if ((((node = leaf.node) != null) && (dictionaryTryGetValue<TreemapNode, String>(ids, node!, id, null))) && states.drawsString(id[0]!)) {
					boxes.add((id[0]!, leaf.box));
				}
			}
		}
		if (boxes.length == 0) {
			return;
		}
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "stm-states");
		List<(String, TreemapBox)> t16608_l = boxes;
		int t16609_n = t16608_l.length;
		for (int t16610_i = 0; t16610_i < t16609_n; t16610_i++) {
			(String, TreemapBox) t16611_e = t16608_l[t16610_i];
			String id = t16611_e.$1;
			TreemapBox box = t16611_e.$2;
			{
				states.writeOn(svg, id!, box.x + (box.width / 2.0), box.y + (box.height / 2.0), box.width, box.height);
			}
		}
		svg.endElement();
	}

	static void section(TreemapSectionDrawing section, SvgWriter svg, String svgId) {
		TreemapBox box = section.box;
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "treemapSection");
		SvgValueHandler t16612_h = SvgValueHandler.ofIntIntSvgWriter(12, 2, svg);
		t16612_h.appendLiteral("translate(");
		t16612_h.appendFormattedDouble(box.x);
		t16612_h.appendLiteral(",");
		t16612_h.appendFormattedDouble(box.y);
		t16612_h.appendLiteral(")");
		svg.writeAttributeStringSvgValueHandler("transform", t16612_h);
		bool shown = section.label != null;
		if (shown) {
			svg.startElementString("rect");
			svg.writeAttributeStringDouble("width", box.width);
			svg.writeAttributeStringDouble("height", 25.0);
			svg.writeAttributeStringString("class", "treemapSectionHeader");
			svg.writeAttributeStringString("fill", "none");
			svg.writeAttributeStringDouble("fill-opacity", 0.6);
			svg.writeAttributeStringDouble("stroke-width", 0.6);
			svg.endElement();
		}
		svg.startElementString("clipPath");
		SvgValueHandler t16613_h = SvgValueHandler.ofIntIntSvgWriter(14, 2, svg);
		t16613_h.appendLiteral("clip-section-");
		t16613_h.appendFormattedString(svgId);
		t16613_h.appendLiteral("-");
		t16613_h.appendFormattedInt(section.index);
		svg.writeAttributeStringSvgValueHandler("id", t16613_h);
		svg.startElementString("rect");
		svg.writeAttributeStringDouble("width", math.max(0.0, box.width - 12.0));
		svg.writeAttributeStringDouble("height", 25.0);
		svg.endElement();
		svg.endElement();
		if (shown) {
			svg.startElementString("rect");
			svg.writeAttributeStringDouble("width", box.width);
			svg.writeAttributeStringDouble("height", box.height);
			String? rectClass = null;
			svg.writeAttributeStringString("class", ((rectClass = section.rectClass) != null) ? "treemapSection section${section.index} ${rectClass!}" : "treemapSection section${section.index}");
			String? fill = null;
			if ((fill = section.fill) != null) {
				svg.writeAttributeStringString("fill", fill!);
			}
			svg.writeAttributeStringDouble("fill-opacity", 0.6);
			String? stroke = null;
			if ((stroke = section.stroke) != null) {
				svg.writeAttributeStringString("stroke", stroke!);
			}
			svg.writeAttributeStringDouble("stroke-width", 2.0);
			svg.writeAttributeStringDouble("stroke-opacity", 0.4);
			svg.endElement();
			TreemapText label = section.label!;
			svg.startElementString("text");
			String? labelClass = null;
			svg.writeAttributeStringString("class", ((labelClass = label.styleClass) != null) ? "treemapSectionLabel ${labelClass!}" : "treemapSectionLabel");
			svg.writeAttributeStringDouble("x", 6.0);
			svg.writeAttributeStringDouble("y", label.y);
			svg.writeAttributeStringString("dominant-baseline", "middle");
			svg.writeAttributeStringString("font-weight", "bold");
			SvgValueHandler t16618_h = SvgValueHandler.ofIntIntSvgWriter(20, 2, svg);
			t16618_h.appendLiteral("url(#clip-section-");
			t16618_h.appendFormattedString(svgId);
			t16618_h.appendLiteral("-");
			t16618_h.appendFormattedInt(section.index);
			t16618_h.appendLiteral(")");
			svg.writeAttributeStringSvgValueHandler("clip-path", t16618_h);
			svg.writeAttributeStringDouble("font-size", label.fontSize);
			String? labelFill = null;
			if ((labelFill = label.fill) != null) {
				svg.writeAttributeStringString("fill", labelFill!);
			}
			svg.writeText(chars(label.text), 0, label.text.length);
			svg.endElement();
			TreemapText? value = null;
			if ((value = section.value) != null) {
				svg.startElementString("text");
				String? valueClass = null;
				svg.writeAttributeStringString("class", ((valueClass = value!.styleClass) != null) ? "treemapSectionValue ${valueClass!}" : "treemapSectionValue");
				svg.writeAttributeStringDouble("x", box.width - 10.0);
				svg.writeAttributeStringDouble("y", value!.y);
				svg.writeAttributeStringString("text-anchor", "end");
				svg.writeAttributeStringString("dominant-baseline", "middle");
				svg.writeAttributeStringString("font-style", "italic");
				svg.writeAttributeStringDouble("font-size", value!.fontSize);
				String? valueFill = null;
				if ((valueFill = value!.fill) != null) {
					svg.writeAttributeStringString("fill", valueFill!);
				}
				svg.writeText(chars(value!.text), 0, value!.text.length);
				svg.endElement();
			}
		}
		svg.endElement();
	}

	static void leaf(TreemapLeafDrawing leaf, SvgWriter svg, String svgId) {
		TreemapBox box = leaf.box;
		svg.startElementString("g");
		svg.writeAttributeStringString("class", leaf.groupClass);
		SvgValueHandler t16623_h = SvgValueHandler.ofIntIntSvgWriter(12, 2, svg);
		t16623_h.appendLiteral("translate(");
		t16623_h.appendFormattedDouble(box.x);
		t16623_h.appendLiteral(",");
		t16623_h.appendFormattedDouble(box.y);
		t16623_h.appendLiteral(")");
		svg.writeAttributeStringSvgValueHandler("transform", t16623_h);
		svg.startElementString("rect");
		svg.writeAttributeStringDouble("width", box.width);
		svg.writeAttributeStringDouble("height", box.height);
		String? rectClass = null;
		svg.writeAttributeStringString("class", ((rectClass = leaf.rectClass) != null) ? "treemapLeaf ${rectClass!}" : "treemapLeaf");
		String? fill = null;
		if ((fill = leaf.fill) != null) {
			svg.writeAttributeStringString("fill", fill!);
		}
		svg.writeAttributeStringDouble("fill-opacity", 0.3);
		String? stroke = null;
		if ((stroke = leaf.fill) != null) {
			svg.writeAttributeStringString("stroke", stroke!);
		}
		svg.writeAttributeStringDouble("stroke-width", 3.0);
		svg.endElement();
		svg.startElementString("clipPath");
		SvgValueHandler t16627_h = SvgValueHandler.ofIntIntSvgWriter(6, 2, svg);
		t16627_h.appendLiteral("clip-");
		t16627_h.appendFormattedString(svgId);
		t16627_h.appendLiteral("-");
		t16627_h.appendFormattedInt(leaf.index);
		svg.writeAttributeStringSvgValueHandler("id", t16627_h);
		svg.startElementString("rect");
		svg.writeAttributeStringDouble("width", math.max(0.0, box.width - 4.0));
		svg.writeAttributeStringDouble("height", math.max(0.0, box.height - 4.0));
		svg.endElement();
		svg.endElement();
		TreemapText? label = null;
		if ((label = leaf.label) != null) {
			svg.startElementString("text");
			String? labelClass = null;
			svg.writeAttributeStringString("class", ((labelClass = label!.styleClass) != null) ? "treemapLabel ${labelClass!}" : "treemapLabel");
			svg.writeAttributeStringDouble("x", box.width / 2.0);
			svg.writeAttributeStringDouble("y", label!.y);
			svg.writeAttributeStringString("text-anchor", "middle");
			svg.writeAttributeStringString("dominant-baseline", "middle");
			SvgValueHandler t16630_h = SvgValueHandler.ofIntIntSvgWriter(12, 2, svg);
			t16630_h.appendLiteral("url(#clip-");
			t16630_h.appendFormattedString(svgId);
			t16630_h.appendLiteral("-");
			t16630_h.appendFormattedInt(leaf.index);
			t16630_h.appendLiteral(")");
			svg.writeAttributeStringSvgValueHandler("clip-path", t16630_h);
			svg.writeText(chars(label!.text), 0, label!.text.length);
			svg.endElement();
		}
		TreemapText? value = null;
		if ((value = leaf.value) != null) {
			svg.startElementString("text");
			String? valueClass = null;
			svg.writeAttributeStringString("class", ((valueClass = value!.styleClass) != null) ? "treemapValue ${valueClass!}" : "treemapValue");
			svg.writeAttributeStringDouble("x", box.width / 2.0);
			svg.writeAttributeStringDouble("y", value!.y);
			svg.writeAttributeStringString("text-anchor", "middle");
			svg.writeAttributeStringString("dominant-baseline", "hanging");
			SvgValueHandler t16633_h = SvgValueHandler.ofIntIntSvgWriter(12, 2, svg);
			t16633_h.appendLiteral("url(#clip-");
			t16633_h.appendFormattedString(svgId);
			t16633_h.appendLiteral("-");
			t16633_h.appendFormattedInt(leaf.index);
			t16633_h.appendLiteral(")");
			svg.writeAttributeStringSvgValueHandler("clip-path", t16633_h);
			svg.writeText(chars(value!.text), 0, value!.text.length);
			svg.endElement();
		}
		svg.endElement();
	}
}
