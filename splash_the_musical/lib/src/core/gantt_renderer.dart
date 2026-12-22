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
			List<GanttExcludeRange> t11994_l = drawing.excludes;
			int t11995_n = t11994_l.length;
			for (int t11996_i = 0; t11996_i < t11995_n; t11996_i++) {
				GanttExcludeRange range = t11994_l[t11996_i];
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
		List<GanttBand> t11998_l = drawing.bands;
		int t11999_n = t11998_l.length;
		for (int t12000_i = 0; t12000_i < t11999_n; t12000_i++) {
			GanttBand band = t11998_l[t12000_i];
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
			List<GanttBar> t12002_l = drawing.bars;
			int t12003_n = t12002_l.length;
			for (int t12004_i = 0; t12004_i < t12003_n; t12004_i++) {
				GanttBar bar = t12002_l[t12004_i];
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
		List<GanttBar> t12008_l = bars;
		int t12009_n = t12008_l.length;
		for (int t12010_i = 0; t12010_i < t12009_n; t12010_i++) {
			GanttBar bar = t12008_l[t12010_i];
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
		SvgValueHandler t12012_h = SvgValueHandler.ofIntIntSvgWriter(13, 2, svg);
		t12012_h.appendLiteral("translate(");
		t12012_h.appendFormattedDouble(axis.translateX);
		t12012_h.appendLiteral(", ");
		t12012_h.appendFormattedDouble(axis.translateY);
		t12012_h.appendLiteral(")");
		svg.writeAttributeStringSvgValueHandler("transform", t12012_h);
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
		List<GanttTick> t12013_l = axis.ticks;
		int t12014_n = t12013_l.length;
		for (int t12015_i = 0; t12015_i < t12014_n; t12015_i++) {
			GanttTick tick = t12013_l[t12015_i];
			{
				svg.startElementString("g");
				svg.writeAttributeStringString("class", "tick");
				svg.writeAttributeStringDouble("opacity", 1.0);
				SvgValueHandler t12016_h = SvgValueHandler.ofIntIntSvgWriter(13, 1, svg);
				t12016_h.appendLiteral("translate(");
				t12016_h.appendFormattedDouble(tick.x);
				t12016_h.appendLiteral(",0)");
				svg.writeAttributeStringSvgValueHandler("transform", t12016_h);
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
		List<GanttBar> t12017_l = bars;
		int t12018_n = t12017_l.length;
		for (int t12019_i = 0; t12019_i < t12018_n; t12019_i++) {
			GanttBar bar = t12017_l[t12019_i];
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
					SvgValueHandler t12020_h = SvgValueHandler.ofIntIntSvgWriter(51, 4, svg);
					t12020_h.appendLiteral("translate(");
					t12020_h.appendFormattedDouble(bar.centerX);
					t12020_h.appendLiteral(",");
					t12020_h.appendFormattedDouble(bar.centerY);
					t12020_h.appendLiteral(") rotate(45) scale(0.8,0.8) translate(");
					t12020_h.appendFormattedDouble(-bar.centerX);
					t12020_h.appendLiteral(",");
					t12020_h.appendFormattedDouble(-bar.centerY);
					t12020_h.appendLiteral(")");
					svg.writeAttributeStringSvgValueHandler("transform", t12020_h);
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
		List<GanttBar> t12021_l = bars;
		int t12022_n = t12021_l.length;
		for (int t12023_i = 0; t12023_i < t12022_n; t12023_i++) {
			GanttBar bar = t12021_l[t12023_i];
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
		List<GanttSectionTitle> t12024_l = layout.drawing.sectionTitles;
		int t12025_n = t12024_l.length;
		for (int t12026_i = 0; t12026_i < t12025_n; t12026_i++) {
			GanttSectionTitle title = t12024_l[t12026_i];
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
		List<GanttSectionTitle> t12027_l = layout.drawing.sectionTitles;
		int t12028_n = t12027_l.length;
		for (int t12029_i = 0; t12029_i < t12028_n; t12029_i++) {
			GanttSectionTitle title = t12027_l[t12029_i];
			{
				String? id = GanttRenderer.sectionId(layout, title);
				if (id != null) {
					svg.beginLayer(id!);
				}
				bool animated = AnimationStylesheet.startGroup(svg, (id == null) ? null : ((animation == null) ? null : animation!.classOf(id!, 0)));
				svg.startElementString("text");
				SvgValueHandler t12030_h = SvgValueHandler.ofIntIntSvgWriter(2, 1, svg);
				t12030_h.appendFormattedDouble(title.dy);
				t12030_h.appendLiteral("em");
				svg.writeAttributeStringSvgValueHandler("dy", t12030_h);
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
