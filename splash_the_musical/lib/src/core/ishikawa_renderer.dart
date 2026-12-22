// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class IshikawaRenderer {

	static void render(IshikawaLayout layout, SvgWriter svg, AnimationStylesheet? animation, StateDrawing? states, Set<String>? scaled) {
		if (layout == null) {
			throw ArgumentError("ArgumentNullException: layout");
		}
		if (svg == null) {
			throw ArgumentError("ArgumentNullException: svg");
		}
		IshikawaDrawing? drawing = null;
		if ((drawing = layout.drawing) == null) {
			return;
		}
		bool named = (((animation != null) || (states != null)) || (scaled != null)) || svg.recordsLayers;
		String id(IshikawaNode node) => named ? layout.idOf(node) : "";
		String markerUrl = "url(#${drawing!.markerId})";
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "ishikawa");
		svg.startElementString("defs");
		svg.startElementString("marker");
		svg.writeAttributeStringString("id", drawing!.markerId);
		svg.writeAttributeStringString("viewBox", "0 0 10 10");
		svg.writeAttributeStringDouble("refX", 0.0);
		svg.writeAttributeStringDouble("refY", 5.0);
		svg.writeAttributeStringDouble("markerWidth", 6.0);
		svg.writeAttributeStringDouble("markerHeight", 6.0);
		svg.writeAttributeStringString("orient", "auto");
		svg.startElementString("path");
		svg.writeAttributeStringString("d", "M 10 0 L 0 5 L 10 10 Z");
		svg.writeAttributeStringString("class", "ishikawa-arrow");
		svg.endElement();
		svg.endElement();
		svg.endElement();
		IshikawaRenderer.line(svg, "ishikawa-spine", drawing!.spine, null);
		IshikawaHead head = drawing!.head;
		bool classed = IshikawaRenderer.begin(svg, id(head.node), animation);
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "ishikawa-head-group");
		SvgValueHandler t12632_h = SvgValueHandler.ofIntIntSvgWriter(13, 1, svg);
		t12632_h.appendLiteral("translate(0,");
		t12632_h.appendFormattedDouble(head.y);
		t12632_h.appendLiteral(")");
		svg.writeAttributeStringSvgValueHandler("transform", t12632_h);
		svg.startElementString("path");
		svg.writeAttributeStringString("class", "ishikawa-head");
		SvgValueHandler t12633_h = SvgValueHandler.ofIntIntSvgWriter(19, 4, svg);
		t12633_h.appendLiteral("M 0 ");
		t12633_h.appendFormattedDouble((-head.height) / 2.0);
		t12633_h.appendLiteral(" L 0 ");
		t12633_h.appendFormattedDouble(head.height / 2.0);
		t12633_h.appendLiteral(" Q ");
		t12633_h.appendFormattedDouble(head.width * 2.4);
		t12633_h.appendLiteral(" 0 0 ");
		t12633_h.appendFormattedDouble((-head.height) / 2.0);
		t12633_h.appendLiteral(" Z");
		svg.writeAttributeStringSvgValueHandler("d", t12633_h);
		svg.endElement();
		IshikawaRenderer.text(svg, head.label, (head.labelDx, head.labelDy));
		svg.endElement();
		IshikawaRenderer.end(svg, id(head.node), IshikawaAnimation.bounds(head.box), classed, scaled);
		List<IshikawaPair> t12634_l = drawing!.pairs;
		int t12635_n = t12634_l.length;
		for (int t12636_i = 0; t12636_i < t12635_n; t12636_i++) {
			IshikawaPair pair = t12634_l[t12636_i];
			{
				svg.startElementString("g");
				svg.writeAttributeStringString("class", "ishikawa-pair");
				List<IshikawaBranch> t12637_l = pair.branches;
				int t12638_n = t12637_l.length;
				for (int t12639_i = 0; t12639_i < t12638_n; t12639_i++) {
					IshikawaBranch branch = t12637_l[t12639_i];
					{
						classed = IshikawaRenderer.begin(svg, id(branch.node), animation);
						IshikawaRenderer.line(svg, "ishikawa-branch", branch.line, markerUrl);
						svg.startElementString("g");
						svg.writeAttributeStringString("class", "ishikawa-label-group");
						svg.startElementString("rect");
						svg.writeAttributeStringString("class", "ishikawa-label-box");
						svg.writeAttributeStringDouble("x", branch.labelBox.x);
						svg.writeAttributeStringDouble("y", branch.labelBox.y);
						svg.writeAttributeStringDouble("width", branch.labelBox.width);
						svg.writeAttributeStringDouble("height", branch.labelBox.height);
						svg.endElement();
						IshikawaRenderer.text(svg, branch.label, null);
						svg.endElement();
						IshikawaRenderer.end(svg, id(branch.node), IshikawaAnimation.bounds(branch.extent), classed, scaled);
						List<IshikawaBone> t12640_l = branch.bones;
						int t12641_n = t12640_l.length;
						for (int t12642_i = 0; t12642_i < t12641_n; t12642_i++) {
							IshikawaBone bone = t12640_l[t12642_i];
							{
								classed = IshikawaRenderer.begin(svg, id(bone.node), animation);
								svg.startElementString("g");
								svg.writeAttributeStringString("class", "ishikawa-sub-group");
								IshikawaRenderer.line(svg, "ishikawa-sub-branch", bone.line, markerUrl);
								IshikawaRenderer.text(svg, bone.label, null);
								svg.endElement();
								IshikawaRenderer.end(svg, id(bone.node), IshikawaAnimation.bounds(bone.extent), classed, scaled);
							}
						}
					}
				}
				svg.endElement();
			}
		}
		IshikawaRenderer.writeStates(svg, layout, drawing!, states);
		svg.endElement();
	}

	static bool begin(SvgWriter svg, String id, AnimationStylesheet? animation) {
		svg.beginLayer(id);
		return AnimationStylesheet.startGroup(svg, (animation == null) ? null : animation!.classOf(id, 0));
	}

	static void end(SvgWriter svg, String id, ShapeBounds extent, bool classed, Set<String>? scaled) {
		if ((scaled != null) && scaled!.contains(id)) {
			AnimationStylesheet.writeExtent(svg, extent);
		}
		AnimationStylesheet.endGroup(svg, classed);
		svg.endLayer();
	}

	static void writeStates(SvgWriter svg, IshikawaLayout layout, IshikawaDrawing drawing, StateDrawing? states) {
		if (states == null) {
			return;
		}
		List<(String, IshikawaBox)> rings = <(String, IshikawaBox)>[(layout.idOf(drawing.head.node), drawing.head.box)];
		List<IshikawaPair> t12643_l = drawing.pairs;
		int t12644_n = t12643_l.length;
		for (int t12645_i = 0; t12645_i < t12644_n; t12645_i++) {
			IshikawaPair pair = t12643_l[t12645_i];
			{
				List<IshikawaBranch> t12646_l = pair.branches;
				int t12647_n = t12646_l.length;
				for (int t12648_i = 0; t12648_i < t12647_n; t12648_i++) {
					IshikawaBranch branch = t12646_l[t12648_i];
					{
						rings.add((layout.idOf(branch.node), branch.labelBox));
						List<IshikawaBone> t12649_l = branch.bones;
						int t12650_n = t12649_l.length;
						for (int t12651_i = 0; t12651_i < t12650_n; t12651_i++) {
							IshikawaBone bone = t12649_l[t12651_i];
							{
								rings.add((layout.idOf(bone.node), bone.label.box));
							}
						}
					}
				}
			}
		}
		if (!rings.any(((String, IshikawaBox) r) => states!.drawsString(r.$1))) {
			return;
		}
		svg.startElementSvgName(SvgName.G);
		svg.writeAttributeSvgNameString(SvgName.Class, "stm-states");
		List<(String, IshikawaBox)> t12652_l = rings;
		int t12653_n = t12652_l.length;
		for (int t12654_i = 0; t12654_i < t12653_n; t12654_i++) {
			(String, IshikawaBox) t12655_e = t12652_l[t12654_i];
			String id = t12655_e.$1;
			IshikawaBox box = t12655_e.$2;
			{
				states!.writeOn(svg, id!, box.x + (box.width / 2.0), box.y + (box.height / 2.0), box.width, box.height);
			}
		}
		svg.endElement();
	}

	static void line(SvgWriter svg, String className, IshikawaLine line, String? markerUrl) {
		svg.startElementString("line");
		svg.writeAttributeStringString("class", className);
		svg.writeAttributeStringDouble("x1", line.x1);
		svg.writeAttributeStringDouble("y1", line.y1);
		svg.writeAttributeStringDouble("x2", line.x2);
		svg.writeAttributeStringDouble("y2", line.y2);
		if (markerUrl != null) {
			svg.writeAttributeStringString("marker-start", markerUrl!);
		}
		svg.endElement();
	}

	static void text(SvgWriter svg, IshikawaText text, (double, double)? translate) {
		svg.startElementString("text");
		svg.writeAttributeStringString("class", text.className);
		svg.writeAttributeStringString("text-anchor", text.anchor);
		String? baseline = null;
		if ((baseline = text.baseline) != null) {
			svg.writeAttributeStringString("dominant-baseline", baseline!);
		}
		svg.writeAttributeStringDouble("x", text.x);
		svg.writeAttributeStringDouble("y", text.y);
		if (translate != null) {
			SvgValueHandler t12657_h = SvgValueHandler.ofIntIntSvgWriter(12, 2, svg);
			t12657_h.appendLiteral("translate(");
			t12657_h.appendFormattedDouble(translate!.$1);
			t12657_h.appendLiteral(",");
			t12657_h.appendFormattedDouble(translate!.$2);
			t12657_h.appendLiteral(")");
			svg.writeAttributeStringSvgValueHandler("transform", t12657_h);
		}
		for (int i = 0; i < text.lines.length; i++) {
			svg.startElementString("tspan");
			svg.writeAttributeStringDouble("x", text.x);
			svg.writeAttributeStringDouble("dy", (i == 0) ? 0.0 : text.lineHeight);
			svg.writeText(chars(text.lines[i]), 0, text.lines[i].length);
			svg.endElement();
		}
		svg.endElement();
	}
}
