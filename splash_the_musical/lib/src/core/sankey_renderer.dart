// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class SankeyRenderer {

	static void render(SankeyLayout layout, SvgWriter svg, AnimationStylesheet? animation, StateDrawing? states, MessageDrawing? messages) {
		if (layout == null) {
			throw ArgumentError("ArgumentNullException: layout");
		}
		if (svg == null) {
			throw ArgumentError("ArgumentNullException: svg");
		}
		bool animates = ((svg.recordsLayers || (animation != null)) || (states != null)) || (messages != null);
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "nodes");
		List<SankeyNodeDrawing> t14518_l = layout.nodes;
		int t14519_n = t14518_l.length;
		for (int t14520_i = 0; t14520_i < t14519_n; t14520_i++) {
			SankeyNodeDrawing node = t14518_l[t14520_i];
			{
				bool animated = SankeyRenderer.begin(svg, animates ? node.id : null, animation);
				svg.startElementString("g");
				svg.writeAttributeStringString("class", "node");
				svg.writeAttributeStringString("id", node.elementId);
				SvgValueHandler t14521_h = SvgValueHandler.ofIntIntSvgWriter(12, 2, svg);
				t14521_h.appendLiteral("translate(");
				t14521_h.appendFormattedDouble(node.x0);
				t14521_h.appendLiteral(",");
				t14521_h.appendFormattedDouble(node.y0);
				t14521_h.appendLiteral(")");
				svg.writeAttributeStringSvgValueHandler("transform", t14521_h);
				svg.writeAttributeStringDouble("x", node.x0);
				svg.writeAttributeStringDouble("y", node.y0);
				svg.startElementString("rect");
				svg.writeAttributeStringDouble("height", node.y1 - node.y0);
				svg.writeAttributeStringDouble("width", node.x1 - node.x0);
				String? fill = null;
				if ((fill = node.fill) != null) {
					svg.writeAttributeStringString("fill", fill!);
				}
				svg.endElement();
				svg.endElement();
				SankeyRenderer.end(svg, animates ? node.id : null, animated);
			}
		}
		svg.endElement();
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "node-labels");
		svg.writeAttributeStringDouble("font-size", 14.0);
		if (layout.outlined) {
			SankeyRenderer.labels(layout, svg, "sankey-label-bg", animates, animation);
			SankeyRenderer.labels(layout, svg, "sankey-label-fg", animates, animation);
		} else {
			SankeyRenderer.labels(layout, svg, null, animates, animation);
		}
		svg.endElement();
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "links");
		svg.writeAttributeStringString("fill", "none");
		svg.writeAttributeStringDouble("stroke-opacity", 0.5);
		for (int i = 0; i < layout.links.length; i++) {
			SankeyLinkDrawing link = layout.links[i];
			String? id = animates ? SankeyAnimation.linkId(i) : null;
			svg.startElementString("g");
			svg.writeAttributeStringString("class", "link");
			String? gradientId = null;
			if ((gradientId = link.gradientId) != null) {
				svg.startElementString("linearGradient");
				svg.writeAttributeStringString("id", gradientId!);
				svg.writeAttributeStringString("gradientUnits", "userSpaceOnUse");
				svg.writeAttributeStringDouble("x1", link.gradientX1);
				svg.writeAttributeStringDouble("x2", link.gradientX2);
				SankeyRenderer.stop(svg, "0%", link.startColor);
				SankeyRenderer.stop(svg, "100%", link.endColor);
				svg.endElement();
			}
			bool animated = SankeyRenderer.begin(svg, id, animation);
			svg.startElementString("path");
			svg.writeAttributeStringString("d", link.path);
			String? stroke = null;
			if ((stroke = link.stroke) != null) {
				svg.writeAttributeStringString("stroke", stroke!);
			}
			svg.writeAttributeStringDouble("stroke-width", link.strokeWidth);
			if (animated) {
				svg.writeAttributeStringString("data-edge", "true");
			}
			svg.endElement();
			if (animated) {
				animation!.writeTravels(svg, id!);
			}
			SankeyRenderer.end(svg, id, animated);
			svg.endElement();
			if (id != null) {
				if (states != null) {
					states!.writeLink(svg, id!, link.path, link.strokeWidth, null);
				}
				if (messages != null) {
					messages!.writeLink(svg, id!);
				}
			}
		}
		svg.endElement();
		if (states != null) {
			SankeyRenderer.writeStates(layout, svg, states!);
		}
		if (messages != null) {
			SankeyRenderer.writeTokens(layout, svg, messages!);
		}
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

	static void writeStates(SankeyLayout layout, SvgWriter svg, StateDrawing states) {
		bool drawsAny = false;
		List<SankeyNodeDrawing> t14525_l = layout.nodes;
		int t14526_n = t14525_l.length;
		for (int t14527_i = 0; t14527_i < t14526_n; t14527_i++) {
			SankeyNodeDrawing node = t14525_l[t14527_i];
			{
				if (states.drawsString(node.id)) {
					drawsAny = true;
					break;
				}
			}
		}
		if (!drawsAny) {
			return;
		}
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "stm-states");
		List<SankeyNodeDrawing> t14528_l = layout.nodes;
		int t14529_n = t14528_l.length;
		for (int t14530_i = 0; t14530_i < t14529_n; t14530_i++) {
			SankeyNodeDrawing node = t14528_l[t14530_i];
			{
				states.writeOn(svg, node.id, (node.x0 + node.x1) / 2.0, (node.y0 + node.y1) / 2.0, node.x1 - node.x0, node.y1 - node.y0);
			}
		}
		svg.endElement();
	}

	static void writeTokens(SankeyLayout layout, SvgWriter svg, MessageDrawing messages) {
		bool drawsAny = false;
		for (int i = 0; (i < layout.links.length) && (!drawsAny); i++) {
			drawsAny = messages.drawsTokens(SankeyAnimation.linkId(i));
		}
		if (!drawsAny) {
			return;
		}
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "stm-tokens");
		for (int i = 0; i < layout.links.length; i++) {
			messages.writeTokens(svg, SankeyAnimation.linkId(i));
		}
		svg.endElement();
	}

	static void labels(SankeyLayout layout, SvgWriter svg, String? className, bool animates, AnimationStylesheet? animation) {
		for (int i = 0; i < layout.labels.length; i++) {
			SankeyLabelDrawing label = layout.labels[i];
			String? id = (animates && (i < layout.nodes.length)) ? layout.nodes[i].id : null;
			bool animated = SankeyRenderer.begin(svg, id, animation);
			svg.startElementString("text");
			if (className != null) {
				svg.writeAttributeStringString("class", className!);
			}
			svg.writeAttributeStringDouble("x", label.x);
			svg.writeAttributeStringDouble("y", label.y);
			svg.writeAttributeStringString("dy", layout.labelDy);
			svg.writeAttributeStringString("text-anchor", label.anchorEnd ? "end" : "start");
			svg.writeText(chars(label.text), 0, label.text.length);
			svg.endElement();
			SankeyRenderer.end(svg, id, animated);
		}
	}

	static void stop(SvgWriter svg, String offset, String? color) {
		svg.startElementString("stop");
		svg.writeAttributeStringString("offset", offset);
		if (color != null) {
			svg.writeAttributeStringString("stop-color", color!);
		}
		svg.endElement();
	}
}
