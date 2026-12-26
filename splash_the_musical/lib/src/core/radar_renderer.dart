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
		Float64List t13997_a = (polygon && (layout.ringDirections.length == 0)) ? (Float64List.fromList([])) : layout.rings;
		int t13998_o = 0;
		int t13999_n = t13997_a.length;
		for (int t14000_i = 0; t14000_i < t13999_n; t14000_i++) {
			double ring = t13997_a[t13998_o + t14000_i];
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
		List<RadarAxisDrawing?> t14001_a = layout.axes;
		int t14002_o = 0;
		int t14003_n = layout.axes.length;
		for (int t14004_i = 0; t14004_i < t14003_n; t14004_i++) {
			RadarAxisDrawing axis = t14001_a[t14002_o + t14004_i]!;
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
			SvgValueHandler t14005_h = SvgValueHandler.ofIntIntSvgWriter(11, 1, svg);
			t14005_h.appendLiteral("radarCurve-");
			t14005_h.appendFormattedInt(curve.index);
			svg.writeAttributeStringSvgValueHandler("class", t14005_h);
			svg.endElement();
			AnimationStylesheet.endGroup(svg, animated);
			svg.endLayer();
		}
		List<RadarLegendDrawing?> t14006_a = layout.legend;
		int t14007_o = 0;
		int t14008_n = layout.legend.length;
		for (int t14009_i = 0; t14009_i < t14008_n; t14009_i++) {
			RadarLegendDrawing entry = t14006_a[t14007_o + t14009_i]!;
			{
				svg.startElementString("g");
				svg.writeAttributeStringT<SvgTranslate>("transform", SvgTranslate.ofDoubleDoubleString(entry.at.x, entry.at.y, ", "));
				svg.startElementString("rect");
				svg.writeAttributeStringDouble("width", 12.0);
				svg.writeAttributeStringDouble("height", 12.0);
				SvgValueHandler t14010_h = SvgValueHandler.ofIntIntSvgWriter(15, 1, svg);
				t14010_h.appendLiteral("radarLegendBox-");
				t14010_h.appendFormattedInt(entry.index);
				svg.writeAttributeStringSvgValueHandler("class", t14010_h);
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
