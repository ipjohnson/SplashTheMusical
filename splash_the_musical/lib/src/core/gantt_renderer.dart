// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class GanttRenderer {

	static void render(GanttLayout layout, SvgWriter svg, AnimationStylesheet? animation, StateDrawing? states, MessageDrawing? messages) {
		if (layout == null) {
			throw ArgumentError("ArgumentNullException: layout");
		}
		if (svg == null) {
			throw ArgumentError("ArgumentNullException: svg");
		}
		GanttDrawing drawing = layout.drawing;
		if (drawing.excludes.length > 0) {
			svg.startElementString("g");
			List<GanttExcludeRange> t11887_l = drawing.excludes;
			int t11888_n = t11887_l.length;
			for (int t11889_i = 0; t11889_i < t11888_n; t11889_i++) {
				GanttExcludeRange range = t11887_l[t11889_i];
				{
					svg.startElementString("rect");
					svg.writeAttributeStringString("id", range.id);
					svg.writeAttributeStringDouble("x", range.x);
					svg.writeAttributeStringDouble("y", range.y);
					svg.writeAttributeStringDouble("width", range.width);
					svg.writeAttributeStringDouble("height", range.height);
					svg.writeAttributeStringString("class", "exclude-range");
					svg.endElement();
				}
			}
			svg.endElement();
		}
		GanttRenderer.axis(svg, drawing.bottomAxis);
		GanttAxis? top = null;
		if ((top = drawing.topAxis) != null) {
			GanttRenderer.axis(svg, top!);
		}
		svg.startElementString("g");
		List<GanttBand> t11891_l = drawing.bands;
		int t11892_n = t11891_l.length;
		for (int t11893_i = 0; t11893_i < t11892_n; t11893_i++) {
			GanttBand band = t11891_l[t11893_i];
			{
				svg.startElementString("rect");
				svg.writeAttributeStringDouble("x", 0.0);
				svg.writeAttributeStringDouble("y", band.y);
				svg.writeAttributeStringDouble("width", band.width);
				svg.writeAttributeStringDouble("height", band.height);
				svg.writeAttributeStringString("class", band.class_);
				svg.endElement();
			}
		}
		svg.endElement();
		GanttRenderer.bars(svg, drawing.bars, animation, messages);
		if ((messages != null) && (messages!.drawsPlayheads == true)) {
			messages!.writePlayheads(svg);
		}
		GanttRenderer.sectionTitles(svg, layout, animation);
		if ((states != null) && GanttRenderer.drawsAnyBar(drawing.bars, states!)) {
			svg.startElementString("g");
			svg.writeAttributeStringString("class", "stm-states");
			List<GanttBar> t11895_l = drawing.bars;
			int t11896_n = t11895_l.length;
			for (int t11897_i = 0; t11897_i < t11896_n; t11897_i++) {
				GanttBar bar = t11895_l[t11897_i];
				{
					String? id = null;
					if ((id = bar.task.id) != null) {
						states!.writeOn(svg, id!, bar.x + (bar.width / 2.0), bar.y + (bar.height / 2.0), bar.width, bar.height);
					}
				}
			}
			svg.endElement();
		}
		GanttTodayLine? today = null;
		if ((today = drawing.today) != null) {
			svg.startElementString("g");
			svg.writeAttributeStringString("class", "today");
			svg.startElementString("line");
			svg.writeAttributeStringDouble("x1", today!.x);
			svg.writeAttributeStringDouble("x2", today!.x);
			svg.writeAttributeStringDouble("y1", today!.y1);
			svg.writeAttributeStringDouble("y2", today!.y2);
			String? style = null;
			svg.writeAttributeStringString("class", ((style = today!.styleClass) != null) ? "today ${style!}" : "today");
			svg.endElement();
			svg.endElement();
		}
		svg.startElementString("text");
		svg.writeAttributeStringDouble("x", drawing.title.x);
		svg.writeAttributeStringDouble("y", drawing.title.y);
		svg.writeAttributeStringString("class", "titleText");
		svg.writeText(chars(drawing.title.text), 0, drawing.title.text.length);
		svg.endElement();
	}

	static bool drawsAnyBar(List<GanttBar> bars, StateDrawing states) {
		List<GanttBar> t11901_l = bars;
		int t11902_n = t11901_l.length;
		for (int t11903_i = 0; t11903_i < t11902_n; t11903_i++) {
			GanttBar bar = t11901_l[t11903_i];
			{
				String? id = null;
				if (((id = bar.task.id) != null) && states.drawsString(id!)) {
					return true;
				}
			}
		}
		return false;
	}

	static void axis(SvgWriter svg, GanttAxis axis) {
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "grid");
		SvgValueHandler t11905_h = SvgValueHandler.ofIntIntSvgWriter(13, 2, svg);
		t11905_h.appendLiteral("translate(");
		t11905_h.appendFormattedDouble(axis.translateX);
		t11905_h.appendLiteral(", ");
		t11905_h.appendFormattedDouble(axis.translateY);
		t11905_h.appendLiteral(")");
		svg.writeAttributeStringSvgValueHandler("transform", t11905_h);
		svg.writeAttributeStringString("fill", "none");
		svg.writeAttributeStringDouble("font-size", 10.0);
		svg.writeAttributeStringString("font-family", "sans-serif");
		svg.writeAttributeStringString("text-anchor", "middle");
		svg.startElementString("path");
		svg.writeAttributeStringString("class", "domain");
		svg.writeAttributeStringString("stroke", "currentColor");
		svg.writeAttributeStringString("d", axis.domain);
		svg.endElement();
		int k = axis.top ? (-1) : 1;
		List<GanttTick> t11906_l = axis.ticks;
		int t11907_n = t11906_l.length;
		for (int t11908_i = 0; t11908_i < t11907_n; t11908_i++) {
			GanttTick tick = t11906_l[t11908_i];
			{
				svg.startElementString("g");
				svg.writeAttributeStringString("class", "tick");
				svg.writeAttributeStringDouble("opacity", 1.0);
				SvgValueHandler t11909_h = SvgValueHandler.ofIntIntSvgWriter(13, 1, svg);
				t11909_h.appendLiteral("translate(");
				t11909_h.appendFormattedDouble(tick.x);
				t11909_h.appendLiteral(",0)");
				svg.writeAttributeStringSvgValueHandler("transform", t11909_h);
				svg.startElementString("line");
				svg.writeAttributeStringString("stroke", "currentColor");
				svg.writeAttributeStringDouble("y2", (k.toDouble()) * axis.tickSize);
				svg.endElement();
				svg.startElementString("text");
				svg.writeAttributeStringString("fill", "#000");
				svg.writeAttributeStringDouble("y", (k * 3).toDouble());
				svg.writeAttributeStringString("dy", axis.top ? "0em" : "1em");
				svg.writeAttributeStringString("text-anchor", "middle");
				svg.writeAttributeStringString("stroke", "none");
				svg.writeAttributeStringDouble("font-size", 10.0);
				svg.writeText(chars(tick.label), 0, tick.label.length);
				svg.endElement();
				svg.endElement();
			}
		}
		svg.endElement();
	}

	static void bars(SvgWriter svg, List<GanttBar> bars, AnimationStylesheet? animation, MessageDrawing? messages) {
		svg.startElementString("g");
		List<GanttBar> t11910_l = bars;
		int t11911_n = t11910_l.length;
		for (int t11912_i = 0; t11912_i < t11911_n; t11912_i++) {
			GanttBar bar = t11910_l[t11912_i];
			{
				String id = bar.task.id ?? "";
				svg.beginLayer(id);
				bool animated = AnimationStylesheet.startGroup(svg, (animation == null) ? null : animation!.classOf(id, 0));
				svg.startElementString("rect");
				svg.writeAttributeStringString("id", bar.id);
				svg.writeAttributeStringDouble("rx", 3.0);
				svg.writeAttributeStringDouble("ry", 3.0);
				svg.writeAttributeStringDouble("x", bar.x);
				svg.writeAttributeStringDouble("y", bar.y);
				svg.writeAttributeStringDouble("width", bar.width);
				svg.writeAttributeStringDouble("height", bar.height);
				if (bar.task.milestone) {
					SvgValueHandler t11913_h = SvgValueHandler.ofIntIntSvgWriter(51, 4, svg);
					t11913_h.appendLiteral("translate(");
					t11913_h.appendFormattedDouble(bar.centerX);
					t11913_h.appendLiteral(",");
					t11913_h.appendFormattedDouble(bar.centerY);
					t11913_h.appendLiteral(") rotate(45) scale(0.8,0.8) translate(");
					t11913_h.appendFormattedDouble(-bar.centerX);
					t11913_h.appendLiteral(",");
					t11913_h.appendFormattedDouble(-bar.centerY);
					t11913_h.appendLiteral(")");
					svg.writeAttributeStringSvgValueHandler("transform", t11913_h);
				}
				svg.writeAttributeStringString("class", bar.class_);
				svg.endElement();
				AnimationStylesheet.endGroup(svg, animated);
				svg.endLayer();
				if (messages != null) {
					messages!.writeLink(svg, id);
				}
			}
		}
		List<GanttBar> t11914_l = bars;
		int t11915_n = t11914_l.length;
		for (int t11916_i = 0; t11916_i < t11915_n; t11916_i++) {
			GanttBar bar = t11914_l[t11916_i];
			{
				String id = bar.task.id ?? "";
				svg.beginLayer(id);
				bool animated = AnimationStylesheet.startGroup(svg, (animation == null) ? null : animation!.classOf(id, 0));
				GanttRenderer.text(svg, bar.text, true);
				AnimationStylesheet.endGroup(svg, animated);
				svg.endLayer();
				if (messages != null) {
					messages!.writeName(svg, id, (SvgWriter writer) => GanttRenderer.text(writer, bar.text, false));
				}
			}
		}
		svg.endElement();
	}

	static void text(SvgWriter svg, GanttBarText text, bool withId) {
		svg.startElementString("text");
		if (withId) {
			svg.writeAttributeStringString("id", text.id);
		}
		svg.writeAttributeStringDouble("font-size", text.fontSize);
		svg.writeAttributeStringDouble("x", text.x);
		svg.writeAttributeStringDouble("y", text.y);
		svg.writeAttributeStringString("class", text.class_);
		svg.writeText(chars(text.text), 0, text.text.length);
		svg.endElement();
	}

	static GanttSectionTitle? sectionTitle(GanttLayout layout, String id) {
		List<GanttSectionTitle> t11917_l = layout.drawing.sectionTitles;
		int t11918_n = t11917_l.length;
		for (int t11919_i = 0; t11919_i < t11918_n; t11919_i++) {
			GanttSectionTitle title = t11917_l[t11919_i];
			{
				if (GanttRenderer.sectionId(layout, title) == id) {
					return title;
				}
			}
		}
		return null;
	}

	static String? sectionId(GanttLayout layout, GanttSectionTitle title) {
		int index = -1;
		for (int i = 0; i < layout.sections.length; i++) {
			if (layout.sections[i] == title.name) {
				index = i;
				break;
			}
		}
		return (index < 0) ? null : GanttAnimation.sectionId(index);
	}

	static void sectionTitles(SvgWriter svg, GanttLayout layout, AnimationStylesheet? animation) {
		svg.startElementString("g");
		List<GanttSectionTitle> t11920_l = layout.drawing.sectionTitles;
		int t11921_n = t11920_l.length;
		for (int t11922_i = 0; t11922_i < t11921_n; t11922_i++) {
			GanttSectionTitle title = t11920_l[t11922_i];
			{
				String? id = GanttRenderer.sectionId(layout, title);
				if (id != null) {
					svg.beginLayer(id!);
				}
				bool animated = AnimationStylesheet.startGroup(svg, (id == null) ? null : ((animation == null) ? null : animation!.classOf(id!, 0)));
				svg.startElementString("text");
				SvgValueHandler t11923_h = SvgValueHandler.ofIntIntSvgWriter(2, 1, svg);
				t11923_h.appendFormattedDouble(title.dy);
				t11923_h.appendLiteral("em");
				svg.writeAttributeStringSvgValueHandler("dy", t11923_h);
				svg.writeAttributeStringDouble("x", 10.0);
				svg.writeAttributeStringDouble("y", title.y);
				svg.writeAttributeStringString("font-size", title.fontSize);
				svg.writeAttributeStringString("class", title.class_);
				for (int j = 0; j < title.rows.length; j++) {
					svg.startElementString("tspan");
					svg.writeAttributeStringString("alignment-baseline", "central");
					svg.writeAttributeStringString("x", "10");
					if (j > 0) {
						svg.writeAttributeStringString("dy", "1em");
					}
					svg.writeText(chars(title.rows[j]), 0, title.rows[j].length);
					svg.endElement();
				}
				svg.endElement();
				AnimationStylesheet.endGroup(svg, animated);
				if (id != null) {
					svg.endLayer();
				}
			}
		}
		svg.endElement();
	}
}
