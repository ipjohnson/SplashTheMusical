// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class VennRenderer {

	static void render(VennLayout layout, SvgWriter svg, AnimationStylesheet? animation, StateDrawing? states) {
		if (layout == null) {
			throw ArgumentError("ArgumentNullException: layout");
		}
		if (svg == null) {
			throw ArgumentError("ArgumentNullException: svg");
		}
		VennTitleDrawing? title = null;
		if ((title = layout.title) != null) {
			svg.startElementString("text");
			String? titleClass = null;
			svg.writeAttributeStringString("class", ((titleClass = title!.styleClass) != null) ? "venn-title ${titleClass!}" : "venn-title");
			svg.writeAttributeStringString("font-size", title!.fontSize);
			svg.writeAttributeStringString("text-anchor", "middle");
			svg.writeAttributeStringString("dominant-baseline", "middle");
			svg.writeAttributeStringDouble("x", title!.x);
			svg.writeAttributeStringDouble("y", title!.y);
			svg.writeText(chars(title!.text), 0, title!.text.length);
			svg.endElement();
		}
		svg.startElementString("g");
		svg.writeAttributeStringT<SvgTranslate>("transform", SvgTranslate.ofDoubleDoubleString(0.0, layout.offsetY, ", "));
		bool animates = (svg.recordsLayers || (animation != null)) || (states != null);
		List<VennAreaDrawing> t17316_l = layout.areas;
		int t17317_n = t17316_l.length;
		for (int t17318_i = 0; t17318_i < t17317_n; t17318_i++) {
			VennAreaDrawing area = t17316_l[t17318_i];
			{
				String? id = animates ? VennAnimation.id(area.sets) : null;
				if (((id != null) && (area.sets.length > 1)) && (states != null)) {
					VennRenderer.writeRegionSvgWriterStateDrawingStringVennLayoutVennAreaDrawing(svg, states!, id!, layout, area);
				}
				bool animated = VennRenderer.begin(svg, id, animation);
				svg.startElementString("g");
				svg.writeAttributeStringString("class", area.className);
				svg.writeAttributeStringString("data-venn-sets", StringJoin.joinCharIEnumerable(95, area.sets));
				RoughDrawable? rough = null;
				if ((rough = area.rough) != null) {
					svg.startElementString("g");
					RoughElements.writePaths(svg, rough!);
					svg.endElement();
				} else {
					svg.startElementString("path");
					svg.writeAttributeStringT<VennPath>("d", area.path);
					String? pathClass = null;
					if ((pathClass = area.pathStyleClass) != null) {
						svg.writeAttributeStringString("class", pathClass!);
					}
					svg.endElement();
				}
				svg.startElementString("text");
				String? labelClass = null;
				svg.writeAttributeStringString("class", ((labelClass = area.labelStyleClass) != null) ? "label ${labelClass!}" : "label");
				svg.writeAttributeStringString("text-anchor", "middle");
				svg.writeAttributeStringString("dy", ".35em");
				svg.writeAttributeStringDouble("x", area.labelX);
				svg.writeAttributeStringDouble("y", area.labelY);
				svg.startElementString("tspan");
				svg.writeAttributeStringDouble("x", area.labelX);
				svg.writeAttributeStringDouble("y", area.labelY);
				svg.writeAttributeStringString("dy", "0.35em");
				svg.writeText(chars(area.label), 0, area.label.length);
				svg.endElement();
				svg.endElement();
				svg.endElement();
				VennRenderer.end(svg, id, animated);
			}
		}
		if (layout.hasTextNodes) {
			svg.startElementString("g");
			svg.writeAttributeStringString("class", "venn-text-nodes");
			List<VennTextAreaDrawing> t17322_l = layout.textAreas;
			int t17323_n = t17322_l.length;
			for (int t17324_i = 0; t17324_i < t17323_n; t17324_i++) {
				VennTextAreaDrawing textArea = t17322_l[t17324_i];
				{
					String? id = animates ? VennRenderer.textAreaId(layout, textArea) : null;
					bool animated = VennRenderer.begin(svg, id, animation);
					VennRenderer.writeTextArea(textArea, svg);
					VennRenderer.end(svg, id, animated);
				}
			}
			svg.endElement();
		}
		if (states != null) {
			VennRenderer.writeStates(layout, svg, states!);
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

	static void writeRegionSvgWriterStateDrawingStringVennLayoutVennAreaDrawing(SvgWriter svg, StateDrawing states, String id, VennLayout layout, VennAreaDrawing area) {
		states.writeRegion(svg, id, (SvgWriter writer) => VennRenderer.writeRegionSvgWriterVennLayoutVennAreaDrawing(writer, layout, area));
	}

	static String? textAreaId(VennLayout layout, VennTextAreaDrawing textArea) {
		List<VennAreaDrawing> t17325_l = layout.areas;
		int t17326_n = t17325_l.length;
		for (int t17327_i = 0; t17327_i < t17326_n; t17327_i++) {
			VennAreaDrawing area = t17325_l[t17327_i];
			{
				if (VennWriter.sameIds(area.sets, textArea.sets)) {
					return VennAnimation.id(textArea.sets);
				}
			}
		}
		return null;
	}

	static VennAreaDrawing? circle(VennLayout layout, String set) {
		List<VennAreaDrawing> t17328_l = layout.areas;
		int t17329_n = t17328_l.length;
		for (int t17330_i = 0; t17330_i < t17329_n; t17330_i++) {
			VennAreaDrawing area = t17328_l[t17330_i];
			{
				String t17332_p;
				List<String> t17331_p;
				if ((((t17331_p = area.sets) != null) && ((t17331_p.length == 1) && ((identical(t17332_p = t17331_p[0], t17332_p)) || true))) && (t17332_p == set)) {
					return area;
				}
			}
		}
		return null;
	}

	static void writeRegionSvgWriterVennLayoutVennAreaDrawing(SvgWriter svg, VennLayout layout, VennAreaDrawing area) {
		List<String> t17333_l = area.sets;
		int t17334_n = t17333_l.length;
		for (int t17335_i = 0; t17335_i < t17334_n; t17335_i++) {
			String set = t17333_l[t17335_i];
			{
				VennAreaDrawing? circle = null;
				if ((!(((circle = VennRenderer.circle(layout, set)) != null) && (circle!.fill != null))) || (!SvgValues.isAllowedPaint(chars(circle!.fill!), 0, circle!.fill!.length))) {
					continue;
				}
				svg.startElementString("path");
				svg.writeAttributeStringT<VennPath>("d", area.path);
				svg.writeAttributeStringString("fill", circle!.fill!);
				svg.writeAttributeStringDouble("fill-opacity", VennAnimation.opacity(circle!.fillOpacity));
				svg.writeAttributeStringString("stroke", "none");
				svg.endElement();
			}
		}
	}

	static void writeStates(VennLayout layout, SvgWriter svg, StateDrawing states) {
		List<(String, ShapeBounds)> drawn = <(String, ShapeBounds)>[];
		List<VennAreaDrawing> t17338_l = layout.areas;
		int t17339_n = t17338_l.length;
		for (int t17340_i = 0; t17340_i < t17339_n; t17340_i++) {
			VennAreaDrawing area = t17338_l[t17340_i];
			{
				String id = VennAnimation.id(area.sets);
				ShapeBounds? t17341_p = null;
				if (states.drawsString(id) && ((t17341_p = VennAnimation.box(area)) != null)) {
					drawn.add((id, t17341_p!));
				}
			}
		}
		if (drawn.length == 0) {
			return;
		}
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "stm-states");
		List<(String, ShapeBounds)> t17342_l = drawn;
		int t17343_n = t17342_l.length;
		for (int t17344_i = 0; t17344_i < t17343_n; t17344_i++) {
			(String, ShapeBounds) t17345_e = t17342_l[t17344_i];
			String id = t17345_e.$1;
			ShapeBounds box = t17345_e.$2;
			{
				states.writeOn(svg, id!, (box.minX + box.maxX) / 2.0, (box.minY + box.maxY) / 2.0, box.width, box.height);
			}
		}
		svg.endElement();
	}

	static void writeTextArea(VennTextAreaDrawing area, SvgWriter svg) {
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "venn-text-area");
		svg.writeAttributeStringString("font-size", area.fontSize);
		VennDebugCircle? circle = null;
		if ((circle = area.debug) != null) {
			svg.startElementString("circle");
			svg.writeAttributeStringString("class", "venn-text-debug-circle");
			svg.writeAttributeStringDouble("cx", circle!.x);
			svg.writeAttributeStringDouble("cy", circle!.y);
			svg.writeAttributeStringDouble("r", circle!.radius);
			svg.writeAttributeStringString("fill", "none");
			svg.writeAttributeStringString("stroke", "purple");
			svg.writeAttributeStringDouble("stroke-width", 1.5 * circle!.scale);
			SvgValueHandler t17347_h = SvgValueHandler.ofIntIntSvgWriter(1, 2, svg);
			t17347_h.appendFormattedDouble(6.0 * circle!.scale);
			t17347_h.appendLiteral(" ");
			t17347_h.appendFormattedDouble(4.0 * circle!.scale);
			svg.writeAttributeStringSvgValueHandler("stroke-dasharray", t17347_h);
			svg.endElement();
		}
		List<VennTextNodeDrawing> t17348_l = area.nodes;
		int t17349_n = t17348_l.length;
		for (int t17350_i = 0; t17350_i < t17349_n; t17350_i++) {
			VennTextNodeDrawing node = t17348_l[t17350_i];
			{
				VennDebugCell? cell = null;
				if ((cell = node.debug) != null) {
					svg.startElementString("rect");
					svg.writeAttributeStringString("class", "venn-text-debug-cell");
					svg.writeAttributeStringDouble("x", cell!.x);
					svg.writeAttributeStringDouble("y", cell!.y);
					svg.writeAttributeStringDouble("width", cell!.width);
					svg.writeAttributeStringDouble("height", cell!.height);
					svg.writeAttributeStringString("fill", "none");
					svg.writeAttributeStringString("stroke", "teal");
					svg.writeAttributeStringDouble("stroke-width", cell!.scale);
					SvgValueHandler t17352_h = SvgValueHandler.ofIntIntSvgWriter(1, 2, svg);
					t17352_h.appendFormattedDouble(4.0 * cell!.scale);
					t17352_h.appendLiteral(" ");
					t17352_h.appendFormattedDouble(3.0 * cell!.scale);
					svg.writeAttributeStringSvgValueHandler("stroke-dasharray", t17352_h);
					svg.endElement();
				}
				double centre = node.x + (node.width / 2.0);
				svg.startElementString("text");
				String? nodeClass = null;
				svg.writeAttributeStringString("class", ((nodeClass = node.styleClass) != null) ? "venn-text-node ${nodeClass!}" : "venn-text-node");
				svg.writeAttributeStringString("text-anchor", "middle");
				List<(String, double)> t17354_l = node.lines;
				int t17355_n = t17354_l.length;
				for (int t17356_i = 0; t17356_i < t17355_n; t17356_i++) {
					(String, double) t17357_e = t17354_l[t17356_i];
					String text = t17357_e.$1;
					double baseline = t17357_e.$2;
					{
						svg.startElementString("tspan");
						svg.writeAttributeStringDouble("x", centre);
						svg.writeAttributeStringDouble("y", baseline);
						svg.writeText(chars(text!), 0, text!.length);
						svg.endElement();
					}
				}
				svg.endElement();
			}
		}
		svg.endElement();
	}
}
