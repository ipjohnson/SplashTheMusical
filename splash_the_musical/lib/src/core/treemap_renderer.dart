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
		SvgValueHandler t16420_h = SvgValueHandler.ofIntIntSvgWriter(14, 1, svg);
		t16420_h.appendLiteral("translate(0, ");
		t16420_h.appendFormattedDouble(layout.titleHeight);
		t16420_h.appendLiteral(")");
		svg.writeAttributeStringSvgValueHandler("transform", t16420_h);
		svg.writeAttributeStringString("class", "treemapContainer");
		Map<TreemapNode, String>? ids = ((svg.recordsLayers || (animation != null)) || (states != null)) ? layout.animationIds : null;
		List<TreemapSectionDrawing> t16421_l = layout.sections;
		int t16422_n = t16421_l.length;
		for (int t16423_i = 0; t16423_i < t16422_n; t16423_i++) {
			TreemapSectionDrawing section = t16421_l[t16423_i];
			{
				String? id = (((section != null) && (section.node != null)) && (section.label != null)) ? ((ids == null) ? null : (ids![section.node!])) : null;
				bool animated = TreemapRenderer.begin(svg, id, animation);
				TreemapRenderer.section(section, svg, svgId);
				TreemapRenderer.end(svg, id, animated);
			}
		}
		List<TreemapLeafDrawing> t16426_l = layout.leaves;
		int t16427_n = t16426_l.length;
		for (int t16428_i = 0; t16428_i < t16427_n; t16428_i++) {
			TreemapLeafDrawing leaf = t16426_l[t16428_i];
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
		List<TreemapSectionDrawing> t16430_l = layout.sections;
		int t16431_n = t16430_l.length;
		for (int t16432_i = 0; t16432_i < t16431_n; t16432_i++) {
			TreemapSectionDrawing section = t16430_l[t16432_i];
			{
				List<String?> id = List<String?>.filled(1, null);
				if (((((section != null) && (section.node != null)) && (section.label != null)) && (dictionaryTryGetValue<TreemapNode, String>(ids, section.node!, id, null))) && states.drawsString(id[0]!)) {
					boxes.add((id[0]!, section.box));
				}
			}
		}
		List<TreemapLeafDrawing> t16435_l = layout.leaves;
		int t16436_n = t16435_l.length;
		for (int t16437_i = 0; t16437_i < t16436_n; t16437_i++) {
			TreemapLeafDrawing leaf = t16435_l[t16437_i];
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
		List<(String, TreemapBox)> t16439_l = boxes;
		int t16440_n = t16439_l.length;
		for (int t16441_i = 0; t16441_i < t16440_n; t16441_i++) {
			(String, TreemapBox) t16442_e = t16439_l[t16441_i];
			String id = t16442_e.$1;
			TreemapBox box = t16442_e.$2;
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
		SvgValueHandler t16443_h = SvgValueHandler.ofIntIntSvgWriter(12, 2, svg);
		t16443_h.appendLiteral("translate(");
		t16443_h.appendFormattedDouble(box.x);
		t16443_h.appendLiteral(",");
		t16443_h.appendFormattedDouble(box.y);
		t16443_h.appendLiteral(")");
		svg.writeAttributeStringSvgValueHandler("transform", t16443_h);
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
		SvgValueHandler t16444_h = SvgValueHandler.ofIntIntSvgWriter(14, 2, svg);
		t16444_h.appendLiteral("clip-section-");
		t16444_h.appendFormattedString(svgId);
		t16444_h.appendLiteral("-");
		t16444_h.appendFormattedInt(section.index);
		svg.writeAttributeStringSvgValueHandler("id", t16444_h);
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
			SvgValueHandler t16449_h = SvgValueHandler.ofIntIntSvgWriter(20, 2, svg);
			t16449_h.appendLiteral("url(#clip-section-");
			t16449_h.appendFormattedString(svgId);
			t16449_h.appendLiteral("-");
			t16449_h.appendFormattedInt(section.index);
			t16449_h.appendLiteral(")");
			svg.writeAttributeStringSvgValueHandler("clip-path", t16449_h);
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
		SvgValueHandler t16454_h = SvgValueHandler.ofIntIntSvgWriter(12, 2, svg);
		t16454_h.appendLiteral("translate(");
		t16454_h.appendFormattedDouble(box.x);
		t16454_h.appendLiteral(",");
		t16454_h.appendFormattedDouble(box.y);
		t16454_h.appendLiteral(")");
		svg.writeAttributeStringSvgValueHandler("transform", t16454_h);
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
		SvgValueHandler t16458_h = SvgValueHandler.ofIntIntSvgWriter(6, 2, svg);
		t16458_h.appendLiteral("clip-");
		t16458_h.appendFormattedString(svgId);
		t16458_h.appendLiteral("-");
		t16458_h.appendFormattedInt(leaf.index);
		svg.writeAttributeStringSvgValueHandler("id", t16458_h);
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
			SvgValueHandler t16461_h = SvgValueHandler.ofIntIntSvgWriter(12, 2, svg);
			t16461_h.appendLiteral("url(#clip-");
			t16461_h.appendFormattedString(svgId);
			t16461_h.appendLiteral("-");
			t16461_h.appendFormattedInt(leaf.index);
			t16461_h.appendLiteral(")");
			svg.writeAttributeStringSvgValueHandler("clip-path", t16461_h);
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
			SvgValueHandler t16464_h = SvgValueHandler.ofIntIntSvgWriter(12, 2, svg);
			t16464_h.appendLiteral("url(#clip-");
			t16464_h.appendFormattedString(svgId);
			t16464_h.appendLiteral("-");
			t16464_h.appendFormattedInt(leaf.index);
			t16464_h.appendLiteral(")");
			svg.writeAttributeStringSvgValueHandler("clip-path", t16464_h);
			svg.writeText(chars(value!.text), 0, value!.text.length);
			svg.endElement();
		}
		svg.endElement();
	}
}
