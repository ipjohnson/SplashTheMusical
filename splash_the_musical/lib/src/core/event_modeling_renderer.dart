// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class EventModelingRenderer {

	static void render(EventModelingLayout layout, SvgWriter svg, Checkpoint checkpoint, AnimationStylesheet? animation, StateDrawing? states, MessageDrawing? messages) {
		if (layout == null) {
			throw ArgumentError("ArgumentNullException: layout");
		}
		if (svg == null) {
			throw ArgumentError("ArgumentNullException: svg");
		}
		bool animated = (((animation != null) || (states != null)) || (messages != null)) || svg.recordsLayers;
		List<String>? laneIds = animated ? EventModelingAnimation.drawingLaneIds(layout.lanes) : null;
		if (layout.relations.length > 0) {
			svg.startElementString("defs");
			svg.startElementString("marker");
			svg.writeAttributeStringString("id", layout.markerId);
			svg.writeAttributeStringDouble("markerWidth", 10.0);
			svg.writeAttributeStringDouble("markerHeight", 7.0);
			svg.writeAttributeStringDouble("refX", 10.0);
			svg.writeAttributeStringDouble("refY", 3.5);
			svg.writeAttributeStringString("orient", "auto");
			svg.startElementString("polygon");
			svg.writeAttributeStringString("points", "0 0, 10 3.5, 0 7");
			EventModelingRenderer.writePaint(svg, "fill", layout.arrowheadFill);
			svg.endElement();
			svg.endElement();
			svg.endElement();
		}
		for (int i = 0; i < layout.lanes.length; i++) {
			checkpoint.check(0, 0);
			EventModelingLaneDrawing lane = layout.lanes[i];
			bool classed = EventModelingRenderer.begin(svg, (laneIds == null) ? null : laneIds![i], animation);
			svg.startElementString("g");
			svg.writeAttributeStringString("class", "em-swimlane");
			svg.startElementString("rect");
			svg.writeAttributeStringDouble("x", 0.0);
			svg.writeAttributeStringDouble("y", lane.y);
			svg.writeAttributeStringDouble("rx", 3.0);
			svg.writeAttributeStringDouble("width", layout.laneWidth);
			svg.writeAttributeStringDouble("height", lane.height);
			EventModelingRenderer.writePaint(svg, "fill", layout.laneFill);
			EventModelingRenderer.writePaint(svg, "stroke", layout.laneStroke);
			svg.endElement();
			svg.startElementString("text");
			svg.writeAttributeStringString("font-weight", "bold");
			svg.writeAttributeStringDouble("x", 30.0);
			svg.writeAttributeStringDouble("y", lane.y + 30.0);
			svg.writeText(chars(lane.label), 0, lane.label.length);
			svg.endElement();
			svg.endElement();
			EventModelingRenderer.end(svg, classed);
		}
		List<EventModelingBoxDrawing> t9311_l = layout.boxes;
		int t9312_n = t9311_l.length;
		for (int t9313_i = 0; t9313_i < t9312_n; t9313_i++) {
			EventModelingBoxDrawing box = t9311_l[t9313_i];
			{
				checkpoint.check(0, 0);
				bool classed = EventModelingRenderer.begin(svg, box.name, animation);
				svg.startElementString("g");
				svg.writeAttributeStringString("class", "em-box");
				svg.startElementString("rect");
				svg.writeAttributeStringDouble("x", box.x);
				svg.writeAttributeStringDouble("y", box.y);
				svg.writeAttributeStringDouble("rx", 3.0);
				svg.writeAttributeStringDouble("width", box.width);
				svg.writeAttributeStringDouble("height", box.height);
				EventModelingRenderer.writePaint(svg, "stroke", box.stroke);
				EventModelingRenderer.writePaint(svg, "fill", box.fill);
				svg.endElement();
				List<EventModelingTextLine> t9314_l = box.lines;
				int t9315_n = t9314_l.length;
				for (int t9316_i = 0; t9316_i < t9315_n; t9316_i++) {
					EventModelingTextLine line = t9314_l[t9316_i];
					{
						svg.startElementString("text");
						svg.writeAttributeStringString("class", "em-box-text");
						svg.writeAttributeStringDouble("x", line.x);
						svg.writeAttributeStringDouble("y", line.y);
						if (line.bold) {
							svg.writeAttributeStringString("text-anchor", "middle");
							svg.writeAttributeStringString("font-weight", "bold");
						}
						svg.writeText(chars(line.text), 0, line.text.length);
						svg.endElement();
					}
				}
				svg.endElement();
				EventModelingRenderer.end(svg, classed);
			}
		}
		String marker = "url(#${layout.markerId})";
		for (int i = 0; i < layout.relations.length; i++) {
			EventModelingRelationDrawing relation = layout.relations[i];
			String? id = animated ? EventModelingAnimation.relationId(i + 1) : null;
			bool classed = EventModelingRenderer.begin(svg, id, animation);
			svg.startElementString("path");
			svg.writeAttributeStringString("class", "em-relation");
			svg.writeAttributeStringString("fill", "none");
			EventModelingRenderer.writePaint(svg, "stroke", layout.relationStroke);
			svg.writeAttributeStringDouble("stroke-width", 1.0);
			svg.writeAttributeStringString("marker-end", marker);
			SvgValueHandler t9317_h = SvgValueHandler.ofIntIntSvgWriter(5, 4, svg);
			t9317_h.appendLiteral("M");
			t9317_h.appendFormattedDouble(relation.x1);
			t9317_h.appendLiteral(" ");
			t9317_h.appendFormattedDouble(relation.y1);
			t9317_h.appendLiteral(" L");
			t9317_h.appendFormattedDouble(relation.x2);
			t9317_h.appendLiteral(" ");
			t9317_h.appendFormattedDouble(relation.y2);
			svg.writeAttributeStringSvgValueHandler("d", t9317_h);
			if (classed) {
				svg.writeAttributeStringString("data-edge", "true");
			}
			svg.endElement();
			if (classed) {
				animation!.writeTravels(svg, id!);
			}
			EventModelingRenderer.end(svg, classed);
			if (id != null) {
				if (states != null) {
					states!.writeLink(svg, id!, EventModelingAnimation.pathData(relation), 1.0, null);
				}
				if (messages != null) {
					messages!.writeLink(svg, id!);
				}
			}
		}
		EventModelingRenderer.writeStates(svg, layout, laneIds, states);
		EventModelingRenderer.writeTokens(svg, layout, messages);
	}

	static bool begin(SvgWriter svg, String? id, AnimationStylesheet? animation) {
		if (id == null) {
			return false;
		}
		svg.beginLayer(id!);
		return AnimationStylesheet.startGroup(svg, (animation == null) ? null : animation!.classOf(id!, 0));
	}

	static void end(SvgWriter svg, bool classed) {
		AnimationStylesheet.endGroup(svg, classed);
		svg.endLayer();
	}

	static void writeStates(SvgWriter svg, EventModelingLayout layout, List<String>? laneIds, StateDrawing? states) {
		if (((states == null) || (laneIds == null)) || (!(laneIds!.any(states!.drawsString) || EventModelingRenderer.drawsBox(layout, states!)))) {
			return;
		}
		svg.startElementSvgName(SvgName.G);
		svg.writeAttributeSvgNameString(SvgName.Class, "stm-states");
		for (int i = 0; i < layout.lanes.length; i++) {
			EventModelingLaneDrawing lane = layout.lanes[i];
			states!.writeOn(svg, laneIds![i], layout.laneWidth / 2.0, lane.y + (lane.height / 2.0), layout.laneWidth, lane.height);
		}
		List<EventModelingBoxDrawing> t9318_l = layout.boxes;
		int t9319_n = t9318_l.length;
		for (int t9320_i = 0; t9320_i < t9319_n; t9320_i++) {
			EventModelingBoxDrawing box = t9318_l[t9320_i];
			{
				states!.writeOn(svg, box.name, box.x + (box.width / 2.0), box.y + (box.height / 2.0), box.width, box.height);
			}
		}
		svg.endElement();
	}

	static void writeTokens(SvgWriter svg, EventModelingLayout layout, MessageDrawing? messages) {
		if ((messages == null) || (!EventModelingRenderer.drawsTokens(layout, messages!))) {
			return;
		}
		svg.startElementSvgName(SvgName.G);
		svg.writeAttributeSvgNameString(SvgName.Class, "stm-tokens");
		for (int n = 1; n <= layout.relations.length; n++) {
			messages!.writeTokens(svg, EventModelingAnimation.relationId(n));
		}
		svg.endElement();
	}

	static bool drawsBox(EventModelingLayout layout, StateDrawing states) {
		List<EventModelingBoxDrawing> t9321_l = layout.boxes;
		int t9322_n = t9321_l.length;
		for (int t9323_i = 0; t9323_i < t9322_n; t9323_i++) {
			EventModelingBoxDrawing box = t9321_l[t9323_i];
			{
				if (states.drawsString(box.name)) {
					return true;
				}
			}
		}
		return false;
	}

	static bool drawsTokens(EventModelingLayout layout, MessageDrawing messages) {
		for (int n = 1; n <= layout.relations.length; n++) {
			if (messages.drawsTokens(EventModelingAnimation.relationId(n))) {
				return true;
			}
		}
		return false;
	}

	static void writePaint(SvgWriter svg, String name, String? paint) {
		if (paint != null) {
			svg.writeAttributeStringString(name, paint!);
		}
	}
}
