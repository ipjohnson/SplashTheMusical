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
		List<VennAreaDrawing> t17483_l = layout.areas;
		int t17484_n = t17483_l.length;
		for (int t17485_i = 0; t17485_i < t17484_n; t17485_i++) {
			VennAreaDrawing area = t17483_l[t17485_i];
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
			List<VennTextAreaDrawing> t17489_l = layout.textAreas;
			int t17490_n = t17489_l.length;
			for (int t17491_i = 0; t17491_i < t17490_n; t17491_i++) {
				VennTextAreaDrawing textArea = t17489_l[t17491_i];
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
		List<VennAreaDrawing> t17492_l = layout.areas;
		int t17493_n = t17492_l.length;
		for (int t17494_i = 0; t17494_i < t17493_n; t17494_i++) {
			VennAreaDrawing area = t17492_l[t17494_i];
			{
				if (VennWriter.sameIds(area.sets, textArea.sets)) {
					return VennAnimation.id(textArea.sets);
				}
			}
		}
		return null;
	}

	static VennAreaDrawing? circle(VennLayout layout, String set) {
		List<VennAreaDrawing> t17495_l = layout.areas;
		int t17496_n = t17495_l.length;
		for (int t17497_i = 0; t17497_i < t17496_n; t17497_i++) {
			VennAreaDrawing area = t17495_l[t17497_i];
			{
				String t17499_p;
				List<String> t17498_p;
				if ((((t17498_p = area.sets) != null) && ((t17498_p.length == 1) && ((identical(t17499_p = t17498_p[0], t17499_p)) || true))) && (t17499_p == set)) {
					return area;
				}
			}
		}
		return null;
	}

	static void writeRegionSvgWriterVennLayoutVennAreaDrawing(SvgWriter svg, VennLayout layout, VennAreaDrawing area) {
		List<String> t17500_l = area.sets;
		int t17501_n = t17500_l.length;
		for (int t17502_i = 0; t17502_i < t17501_n; t17502_i++) {
			String set = t17500_l[t17502_i];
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
		List<VennAreaDrawing> t17505_l = layout.areas;
		int t17506_n = t17505_l.length;
		for (int t17507_i = 0; t17507_i < t17506_n; t17507_i++) {
			VennAreaDrawing area = t17505_l[t17507_i];
			{
				String id = VennAnimation.id(area.sets);
				ShapeBounds? t17508_p = null;
				if (states.drawsString(id) && ((t17508_p = VennAnimation.box(area)) != null)) {
					drawn.add((id, t17508_p!));
				}
			}
		}
		if (drawn.length == 0) {
			return;
		}
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "stm-states");
		List<(String, ShapeBounds)> t17509_l = drawn;
		int t17510_n = t17509_l.length;
		for (int t17511_i = 0; t17511_i < t17510_n; t17511_i++) {
			(String, ShapeBounds) t17512_e = t17509_l[t17511_i];
			String id = t17512_e.$1;
			ShapeBounds box = t17512_e.$2;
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
			SvgValueHandler t17514_h = SvgValueHandler.ofIntIntSvgWriter(1, 2, svg);
			t17514_h.appendFormattedDouble(6.0 * circle!.scale);
			t17514_h.appendLiteral(" ");
			t17514_h.appendFormattedDouble(4.0 * circle!.scale);
			svg.writeAttributeStringSvgValueHandler("stroke-dasharray", t17514_h);
			svg.endElement();
		}
		List<VennTextNodeDrawing> t17515_l = area.nodes;
		int t17516_n = t17515_l.length;
		for (int t17517_i = 0; t17517_i < t17516_n; t17517_i++) {
			VennTextNodeDrawing node = t17515_l[t17517_i];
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
					SvgValueHandler t17519_h = SvgValueHandler.ofIntIntSvgWriter(1, 2, svg);
					t17519_h.appendFormattedDouble(4.0 * cell!.scale);
					t17519_h.appendLiteral(" ");
					t17519_h.appendFormattedDouble(3.0 * cell!.scale);
					svg.writeAttributeStringSvgValueHandler("stroke-dasharray", t17519_h);
					svg.endElement();
				}
				double centre = node.x + (node.width / 2.0);
				svg.startElementString("text");
				String? nodeClass = null;
				svg.writeAttributeStringString("class", ((nodeClass = node.styleClass) != null) ? "venn-text-node ${nodeClass!}" : "venn-text-node");
				svg.writeAttributeStringString("text-anchor", "middle");
				List<(String, double)> t17521_l = node.lines;
				int t17522_n = t17521_l.length;
				for (int t17523_i = 0; t17523_i < t17522_n; t17523_i++) {
					(String, double) t17524_e = t17521_l[t17523_i];
					String text = t17524_e.$1;
					double baseline = t17524_e.$2;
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
