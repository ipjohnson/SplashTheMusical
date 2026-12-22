// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class JourneyRenderer {

	static void render(JourneyLayout layout, SvgWriter svg, List<String>? sections, AnimationStylesheet? animation, StateDrawing? states) {
		if (layout == null) {
			throw ArgumentError("ArgumentNullException: layout");
		}
		if (svg == null) {
			throw ArgumentError("ArgumentNullException: svg");
		}
		JourneyDrawing drawing = layout.drawing;
		svg.startElementString("defs");
		svg.startElementString("marker");
		svg.writeAttributeStringString("id", drawing.markerId);
		svg.writeAttributeStringDouble("refX", 5.0);
		svg.writeAttributeStringDouble("refY", 2.0);
		svg.writeAttributeStringDouble("markerWidth", 6.0);
		svg.writeAttributeStringDouble("markerHeight", 4.0);
		svg.writeAttributeStringString("orient", "auto");
		svg.startElementString("path");
		svg.writeAttributeStringString("d", "M 0,0 V 4 L6,2 Z");
		svg.endElement();
		svg.endElement();
		svg.endElement();
		List<JourneyLegendEntry> t12875_l = drawing.legend;
		int t12876_n = t12875_l.length;
		for (int t12877_i = 0; t12877_i < t12876_n; t12877_i++) {
			JourneyLegendEntry entry = t12875_l[t12877_i];
			{
				JourneyRenderer.actor(svg, entry.circle);
				List<JourneyLegendLine> t12878_l = entry.lines;
				int t12879_n = t12878_l.length;
				for (int t12880_i = 0; t12880_i < t12879_n; t12880_i++) {
					JourneyLegendLine line = t12878_l[t12880_i];
					{
						svg.startElementString("text");
						svg.writeAttributeStringDouble("x", line.x);
						svg.writeAttributeStringDouble("y", line.y);
						svg.writeAttributeStringString("class", "legend");
						svg.startElementString("tspan");
						svg.writeAttributeStringDouble("x", line.textX);
						svg.writeText(chars(line.text), 0, line.text.length);
						svg.endElement();
						svg.endElement();
					}
				}
			}
		}
		int tasks = 0;
		List<IJourneyPart> t12881_l = drawing.parts;
		int t12882_n = t12881_l.length;
		for (int t12883_i = 0; t12883_i < t12882_n; t12883_i++) {
			IJourneyPart part_ = t12881_l[t12883_i];
			{
				JourneySectionPart? header = null;
				String? id = (part_ is JourneyTaskPart) ? JourneyAnimation.taskId(tasks++) : (((header = part_ is JourneySectionPart ? part_ as JourneySectionPart : null) != null) ? JourneyAnimation.sectionId(sections ?? (<String>[]), header!.name) : null);
				if (id != null) {
					svg.beginLayer(id!);
				}
				bool animated = AnimationStylesheet.startGroup(svg, (id == null) ? null : ((animation == null) ? null : animation!.classOf(id!, 0)));
				svg.startElementString("g");
				JourneySectionPart? section = null;
				if ((section = part_ is JourneySectionPart ? part_ as JourneySectionPart : null) != null) {
					JourneyRenderer.rect(svg, section!.rect);
					JourneyRenderer.label(svg, section!.label, drawing);
				} else {
					JourneyTaskPart? task = null;
					if ((task = part_ is JourneyTaskPart ? part_ as JourneyTaskPart : null) != null) {
						JourneyRenderer.task(svg, task!, drawing);
					}
				}
				svg.endElement();
				AnimationStylesheet.endGroup(svg, animated);
				if (id != null) {
					svg.endLayer();
				}
			}
		}
		List<JourneyTaskPart> faces = <JourneyTaskPart>[];
		List<IJourneyPart> t12884_l = drawing.parts;
		int t12885_n = t12884_l.length;
		for (int t12886_i = 0; t12886_i < t12885_n; t12886_i++) {
			IJourneyPart part_ = t12884_l[t12886_i];
			{
				JourneyTaskPart? face = null;
				if ((face = part_ is JourneyTaskPart ? part_ as JourneyTaskPart : null) != null) {
					faces.add(face!);
				}
			}
		}
		if ((states != null) && JourneyRenderer.drawsFace(faces.length, states!)) {
			svg.startElementString("g");
			svg.writeAttributeStringString("class", "stm-states");
			for (int i = 0; i < faces.length; i++) {
				ShapeBounds face = JourneyAnimation.face(faces[i].face);
				states!.writeOn(svg, JourneyAnimation.taskId(i), (face.minX + face.maxX) / 2.0, (face.minY + face.maxY) / 2.0, face.width, face.height);
			}
			svg.endElement();
		}
		JourneyTitle? title = null;
		if ((title = drawing.title) != null) {
			svg.startElementString("text");
			svg.writeAttributeStringDouble("x", title!.x);
			svg.writeAttributeStringDouble("font-size", title!.fontSize);
			svg.writeAttributeStringString("font-weight", "bold");
			svg.writeAttributeStringDouble("y", title!.y);
			String? fill = null;
			if ((fill = title!.fill) != null) {
				svg.writeAttributeStringString("fill", fill!);
			}
			String? family = null;
			if ((family = title!.fontFamily) != null) {
				svg.writeAttributeStringString("font-family", family!);
			}
			svg.writeText(chars(title!.text), 0, title!.text.length);
			svg.endElement();
		}
		JourneyActivityLine activity = drawing.activityLine;
		svg.startElementString("line");
		svg.writeAttributeStringDouble("x1", activity.x1);
		svg.writeAttributeStringDouble("y1", activity.y);
		svg.writeAttributeStringDouble("x2", activity.x2);
		svg.writeAttributeStringDouble("y2", activity.y);
		svg.writeAttributeStringDouble("stroke-width", 4.0);
		svg.writeAttributeStringString("stroke", "black");
		svg.writeAttributeStringString("marker-end", "url(#${drawing.markerId})");
		svg.endElement();
	}

	static void task(SvgWriter svg, JourneyTaskPart task, JourneyDrawing drawing) {
		svg.startElementString("line");
		svg.writeAttributeStringString("id", task.lineId);
		svg.writeAttributeStringDouble("x1", task.center);
		svg.writeAttributeStringDouble("y1", task.lineTop);
		svg.writeAttributeStringDouble("x2", task.center);
		svg.writeAttributeStringDouble("y2", task.lineBottom);
		svg.writeAttributeStringString("class", "task-line");
		svg.writeAttributeStringString("stroke-width", "1px");
		svg.writeAttributeStringString("stroke-dasharray", "4 2");
		svg.writeAttributeStringString("stroke", "#666");
		svg.endElement();
		JourneyRenderer.face(svg, task.face);
		JourneyRenderer.rect(svg, task.rect);
		List<JourneyActor> t12890_l = task.people;
		int t12891_n = t12890_l.length;
		for (int t12892_i = 0; t12892_i < t12891_n; t12892_i++) {
			JourneyActor person = t12890_l[t12892_i];
			{
				JourneyRenderer.actor(svg, person);
			}
		}
		JourneyRenderer.label(svg, task.label, drawing);
	}

	static void face(SvgWriter svg, JourneyFace face) {
		double Radius = 15.0;
		svg.startElementString("circle");
		svg.writeAttributeStringDouble("cx", face.cx);
		svg.writeAttributeStringDouble("cy", JourneyFace.drawn(face.cy));
		svg.writeAttributeStringString("class", "face");
		svg.writeAttributeStringDouble("r", 15.0);
		svg.writeAttributeStringDouble("stroke-width", 2.0);
		svg.endElement();
		svg.startElementString("g");
		JourneyRenderer.eye(svg, face.cx - 5.0, face.cy - 5.0);
		JourneyRenderer.eye(svg, face.cx + 5.0, face.cy - 5.0);
		if (face.mood == 2) {
			svg.startElementString("line");
			svg.writeAttributeStringString("class", "mouth");
			svg.writeAttributeStringString("stroke", "#666");
			svg.writeAttributeStringDouble("x1", face.cx - 5.0);
			svg.writeAttributeStringDouble("y1", JourneyFace.drawn(face.cy + 7.0));
			svg.writeAttributeStringDouble("x2", face.cx + 5.0);
			svg.writeAttributeStringDouble("y2", JourneyFace.drawn(face.cy + 7.0));
			svg.writeAttributeStringString("stroke-width", "1px");
			svg.endElement();
		} else {
			bool smile = face.mood == 0;
			double y = face.cy + ((smile ? 2 : 7).toDouble());
			svg.startElementString("path");
			svg.writeAttributeStringString("class", "mouth");
			svg.writeAttributeStringString("d", smile ? "M7.5,0A7.5,7.5,0,1,1,-7.5,0L-6.818,0A6.818,6.818,0,1,0,6.818,0Z" : "M-7.5,0A7.5,7.5,0,1,1,7.5,0L6.818,0A6.818,6.818,0,1,0,-6.818,0Z");
			if (y.isFinite) {
				svg.writeAttributeStringT<SvgTranslate>("transform", SvgTranslate.ofDoubleDoubleString(face.cx, y, ", "));
			}
			svg.endElement();
		}
		svg.endElement();
	}

	static void eye(SvgWriter svg, double cx, double cy) {
		svg.startElementString("circle");
		svg.writeAttributeStringDouble("cx", cx);
		svg.writeAttributeStringDouble("cy", JourneyFace.drawn(cy));
		svg.writeAttributeStringDouble("r", 1.5);
		svg.writeAttributeStringDouble("stroke-width", 2.0);
		svg.writeAttributeStringString("fill", "#666");
		svg.writeAttributeStringString("stroke", "#666");
		svg.endElement();
	}

	static void actor(SvgWriter svg, JourneyActor actor) {
		svg.startElementString("circle");
		svg.writeAttributeStringDouble("cx", actor.cx);
		svg.writeAttributeStringDouble("cy", actor.cy);
		svg.writeAttributeStringString("class", "actor-${actor.position.toString()}");
		String? fill = null;
		if ((fill = actor.fill) != null) {
			svg.writeAttributeStringString("fill", fill!);
		}
		svg.writeAttributeStringString("stroke", "#000");
		svg.writeAttributeStringDouble("r", 7.0);
		String? title = null;
		if ((title = actor.title) != null) {
			svg.startElementString("title");
			svg.writeText(chars(title!), 0, title!.length);
			svg.endElement();
		}
		svg.endElement();
	}

	static void rect(SvgWriter svg, JourneyRect rect) {
		svg.startElementString("rect");
		svg.writeAttributeStringDouble("x", rect.x);
		svg.writeAttributeStringDouble("y", rect.y);
		String? fill = null;
		if ((fill = rect.fill) != null) {
			svg.writeAttributeStringString("fill", fill!);
		}
		svg.writeAttributeStringString("stroke", "#666");
		svg.writeAttributeStringDouble("width", rect.width);
		svg.writeAttributeStringDouble("height", rect.height);
		svg.writeAttributeStringDouble("rx", 3.0);
		svg.writeAttributeStringDouble("ry", 3.0);
		svg.writeAttributeStringString("class", rect.class_);
		svg.endElement();
	}

	static void label(SvgWriter svg, JourneyLabel label, JourneyDrawing drawing) {
		List<JourneyLabelLine> t12896_l = label.lines;
		int t12897_n = t12896_l.length;
		for (int t12898_i = 0; t12898_i < t12897_n; t12898_i++) {
			JourneyLabelLine line = t12896_l[t12898_i];
			{
				svg.startElementString("text");
				svg.writeAttributeStringDouble("x", label.x);
				svg.writeAttributeStringDouble("y", line.y);
				int t12899_s = drawing.placement;
				if (t12899_s == 0) {
					svg.writeAttributeStringString("class", "label");
					svg.writeAttributeStringString("text-anchor", "middle");
					svg.writeText(chars(line.text), 0, line.text.length);
				} else if (t12899_s == 2) {
					svg.writeAttributeStringString("text-anchor", "middle");
					svg.writeAttributeStringString("class", label.class_);
					svg.writeText(chars(line.text), 0, line.text.length);
				} else {
					String? fill = null;
					if ((fill = label.fill) != null) {
						svg.writeAttributeStringString("fill", fill!);
					}
					svg.writeAttributeStringString("dominant-baseline", "central");
					svg.writeAttributeStringString("alignment-baseline", "central");
					svg.writeAttributeStringString("class", label.class_);
					svg.writeAttributeStringString("text-anchor", "middle");
					String? size = null;
					if ((size = drawing.taskFontSize) != null) {
						svg.writeAttributeStringString("font-size", size!);
					}
					String? family = null;
					if ((family = drawing.taskFontFamily) != null) {
						svg.writeAttributeStringString("font-family", family!);
					}
					svg.startElementString("tspan");
					svg.writeAttributeStringDouble("x", label.x);
					if (line.dy.isFinite) {
						svg.writeAttributeStringDouble("dy", line.dy);
					}
					svg.writeText(chars(line.text), 0, line.text.length);
					svg.endElement();
				}
				svg.endElement();
			}
		}
	}

	static bool drawsFace(int count, StateDrawing states) {
		for (int i = 0; i < count; i++) {
			if (states.drawsString(JourneyAnimation.taskId(i))) {
				return true;
			}
		}
		return false;
	}
}
