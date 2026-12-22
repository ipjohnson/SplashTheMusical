// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class PieRenderer {

	static void render(PieLayout layout, SvgWriter svg, AnimationStylesheet? animation, StateDrawing? states) {
		if (layout == null) {
			throw ArgumentError("ArgumentNullException: layout");
		}
		if (svg == null) {
			throw ArgumentError("ArgumentNullException: svg");
		}
		svg.startElementString("g");
		svg.writeAttributeStringString("transform", "translate(225,225)");
		svg.startElementString("g");
		String? pieTransform = null;
		if ((pieTransform = layout.pieTransform) != null) {
			svg.writeAttributeStringString("transform", pieTransform!);
		}
		svg.startElementString("circle");
		svg.writeAttributeStringDouble("cx", 0.0);
		svg.writeAttributeStringDouble("cy", 0.0);
		svg.writeAttributeStringDouble("r", layout.outerCircleRadius);
		svg.writeAttributeStringString("class", "pieOuterCircle");
		svg.endElement();
		for (int i = 0; i < layout.slices.length; i++) {
			PieSliceDrawing slice = layout.slices[i];
			String id = PieAnimation.sliceId(i);
			svg.beginLayer(id);
			bool animated = AnimationStylesheet.startGroup(svg, (animation == null) ? null : animation!.classOf(id, 0));
			svg.startElementString("path");
			svg.writeAttributeStringString("d", slice.path);
			String? fill = null;
			if ((fill = slice.fill) != null) {
				svg.writeAttributeStringString("fill", fill!);
			}
			svg.writeAttributeStringString("class", slice.className);
			if (slice.highlighted) {
				svg.writeAttributeStringString("transform", "scale(1.05)");
			}
			svg.endElement();
			AnimationStylesheet.endGroup(svg, animated);
			svg.endLayer();
		}
		for (int i = 0; i < layout.slices.length; i++) {
			PieSliceDrawing slice = layout.slices[i];
			String id = PieAnimation.sliceId(i);
			svg.beginLayer(id);
			bool animated = AnimationStylesheet.startGroup(svg, (animation == null) ? null : animation!.classOf(id, 0));
			svg.startElementString("text");
			svg.writeAttributeStringString("transform", slice.labelTransform);
			svg.writeAttributeStringString("text-anchor", "middle");
			svg.writeAttributeStringString("class", "slice");
			svg.writeText(chars(slice.percent), 0, slice.percent.length);
			svg.endElement();
			AnimationStylesheet.endGroup(svg, animated);
			svg.endLayer();
		}
		svg.endElement();
		svg.startElementString("text");
		svg.writeAttributeStringDouble("x", 0.0);
		svg.writeAttributeStringDouble("y", -200.0);
		svg.writeAttributeStringString("class", "pieTitleText");
		svg.writeText(chars(layout.title), 0, layout.title.length);
		svg.endElement();
		List<PieLegendDrawing> t13460_l = layout.legend;
		int t13461_n = t13460_l.length;
		for (int t13462_i = 0; t13462_i < t13461_n; t13462_i++) {
			PieLegendDrawing entry = t13460_l[t13462_i];
			{
				int? t13463_p;
				String? follower = ((t13463_p = entry.slice) != null) ? PieAnimation.legendId(t13463_p!) : null;
				if (follower != null) {
					svg.beginLayer(follower!);
				}
				bool followed = AnimationStylesheet.startGroup(svg, (follower == null) ? null : ((animation == null) ? null : animation!.classOf(follower!, 0)));
				svg.startElementString("g");
				svg.writeAttributeStringString("class", "legend");
				svg.writeAttributeStringString("transform", entry.transform);
				svg.startElementString("rect");
				svg.writeAttributeStringDouble("width", 18.0);
				svg.writeAttributeStringDouble("height", 18.0);
				String? color = null;
				if ((color = entry.color) != null) {
					svg.writeAttributeStringString("fill", color!);
					svg.writeAttributeStringString("stroke", color!);
				}
				svg.endElement();
				svg.startElementString("text");
				svg.writeAttributeStringDouble("x", 22.0);
				svg.writeAttributeStringDouble("y", 14.0);
				svg.writeText(chars(entry.text), 0, entry.text.length);
				svg.endElement();
				svg.endElement();
				AnimationStylesheet.endGroup(svg, followed);
				if (follower != null) {
					svg.endLayer();
				}
			}
		}
		svg.endElement();
		if ((states != null) && PieRenderer.drawsAny(states!, layout.slices.length)) {
			svg.startElementString("g");
			svg.writeAttributeStringString("class", "stm-states");
			for (int i = 0; i < layout.slices.length; i++) {
				ShapeBounds ring = PieAnimation.ring(layout.slices[i]);
				states!.writeOn(svg, PieAnimation.sliceId(i), (ring.minX + ring.maxX) / 2.0, (ring.minY + ring.maxY) / 2.0, ring.width, ring.height);
			}
			svg.endElement();
		}
	}

	static bool drawsAny(StateDrawing states, int slices) {
		for (int i = 0; i < slices; i++) {
			if (states.drawsString(PieAnimation.sliceId(i))) {
				return true;
			}
		}
		return false;
	}
}
