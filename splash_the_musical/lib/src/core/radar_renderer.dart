// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class RadarRenderer {

	static void render(RadarLayout layout, SvgWriter svg, AnimationStylesheet? animation, StateDrawing? states) {
		if (layout == null) {
			throw ArgumentError("ArgumentNullException: layout");
		}
		if (svg == null) {
			throw ArgumentError("ArgumentNullException: svg");
		}
		svg.startElementString("g");
		svg.writeAttributeStringT<SvgTranslate>("transform", SvgTranslate.ofDoubleDoubleString(layout.center.x, layout.center.y, ", "));
		bool polygon = layout.graticule == 1;
		Float64List t13828_a = (polygon && (layout.ringDirections.length == 0)) ? (Float64List.fromList([])) : layout.rings;
		int t13829_o = 0;
		int t13830_n = t13828_a.length;
		for (int t13831_i = 0; t13831_i < t13830_n; t13831_i++) {
			double ring = t13828_a[t13829_o + t13831_i];
			{
				if (polygon) {
					svg.startElementString("polygon");
					svg.writeAttributeStringT<RadarRingPoints>("points", RadarRingPoints.ofShapePointArrayDouble(layout.ringDirections, ring));
				} else {
					svg.startElementString("circle");
					svg.writeAttributeStringDouble("r", ring);
				}
				svg.writeAttributeStringString("class", "radarGraticule");
				svg.endElement();
			}
		}
		List<RadarAxisDrawing?> t13832_a = layout.axes;
		int t13833_o = 0;
		int t13834_n = layout.axes.length;
		for (int t13835_i = 0; t13835_i < t13834_n; t13835_i++) {
			RadarAxisDrawing axis = t13832_a[t13833_o + t13835_i]!;
			{
				svg.startElementString("line");
				svg.writeAttributeStringDouble("x1", 0.0);
				svg.writeAttributeStringDouble("y1", 0.0);
				svg.writeAttributeStringDouble("x2", axis.end.x);
				svg.writeAttributeStringDouble("y2", axis.end.y);
				svg.writeAttributeStringString("class", "radarAxisLine");
				svg.endElement();
				svg.startElementString("text");
				svg.writeAttributeStringDouble("x", axis.labelAt.x);
				svg.writeAttributeStringDouble("y", axis.labelAt.y);
				svg.writeAttributeStringString("text-anchor", axis.anchor);
				svg.writeAttributeStringString("dominant-baseline", axis.baseline);
				svg.writeAttributeStringString("class", "radarAxisLabel");
				svg.writeText(chars(axis.label), 0, axis.label.length);
				svg.endElement();
			}
		}
		for (int c = 0; c < layout.curves.length; c++) {
			RadarCurveDrawing curve = layout.curves[c]!;
			String id = RadarAnimation.curveId(c);
			svg.beginLayer(id);
			bool animated = AnimationStylesheet.startGroup(svg, (animation == null) ? null : animation!.classOf(id, 0));
			if (polygon) {
				svg.startElementString("polygon");
				svg.writeAttributeStringT<SvgPoints>("points", SvgPoints.ofIReadOnlyList(curve.points.cast<ShapePoint>()));
			} else {
				svg.startElementString("path");
				svg.writeAttributeStringT<RadarCurvePath>("d", RadarCurvePath.ofShapePointArrayDouble(curve.points, layout.curveTension));
			}
			SvgValueHandler t13836_h = SvgValueHandler.ofIntIntSvgWriter(11, 1, svg);
			t13836_h.appendLiteral("radarCurve-");
			t13836_h.appendFormattedInt(curve.index);
			svg.writeAttributeStringSvgValueHandler("class", t13836_h);
			svg.endElement();
			AnimationStylesheet.endGroup(svg, animated);
			svg.endLayer();
		}
		List<RadarLegendDrawing?> t13837_a = layout.legend;
		int t13838_o = 0;
		int t13839_n = layout.legend.length;
		for (int t13840_i = 0; t13840_i < t13839_n; t13840_i++) {
			RadarLegendDrawing entry = t13837_a[t13838_o + t13840_i]!;
			{
				svg.startElementString("g");
				svg.writeAttributeStringT<SvgTranslate>("transform", SvgTranslate.ofDoubleDoubleString(entry.at.x, entry.at.y, ", "));
				svg.startElementString("rect");
				svg.writeAttributeStringDouble("width", 12.0);
				svg.writeAttributeStringDouble("height", 12.0);
				SvgValueHandler t13841_h = SvgValueHandler.ofIntIntSvgWriter(15, 1, svg);
				t13841_h.appendLiteral("radarLegendBox-");
				t13841_h.appendFormattedInt(entry.index);
				svg.writeAttributeStringSvgValueHandler("class", t13841_h);
				svg.endElement();
				svg.startElementString("text");
				svg.writeAttributeStringDouble("x", 16.0);
				svg.writeAttributeStringDouble("y", 0.0);
				svg.writeAttributeStringString("dominant-baseline", "hanging");
				svg.writeAttributeStringString("class", "radarLegendText");
				svg.writeText(chars(entry.label), 0, entry.label.length);
				svg.endElement();
				svg.endElement();
			}
		}
		svg.startElementString("text");
		svg.writeAttributeStringString("class", "radarTitle");
		svg.writeAttributeStringDouble("x", 0.0);
		svg.writeAttributeStringDouble("y", layout.titleY);
		svg.writeAttributeStringString("dominant-baseline", "hanging");
		svg.writeText(chars(layout.title), 0, layout.title.length);
		svg.endElement();
		svg.endElement();
		if ((states != null) && RadarRenderer.drawsAny(states!, layout.curves.length)) {
			svg.startElementString("g");
			svg.writeAttributeStringString("class", "stm-states");
			for (int i = 0; i < layout.curves.length; i++) {
				ShapeBounds box = RadarAnimation.box(layout, layout.curves[i]!);
				states!.writeOn(svg, RadarAnimation.curveId(i), (box.minX + box.maxX) / 2.0, (box.minY + box.maxY) / 2.0, box.width, box.height);
			}
			svg.endElement();
		}
	}

	static bool drawsAny(StateDrawing states, int curves) {
		for (int i = 0; i < curves; i++) {
			if (states.drawsString(RadarAnimation.curveId(i))) {
				return true;
			}
		}
		return false;
	}
}
