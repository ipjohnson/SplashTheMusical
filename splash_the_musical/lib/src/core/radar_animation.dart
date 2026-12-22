// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class RadarAnimation {
	static const String CurvePrefix = "curve:";

	static String curveId(int index) {
		return "curve:${(index + 1).toString()}";
	}

	static AnimationScope scope(RadarDocument document) {
		int axes = document.axes.length;
		List<Float64List?> values = List<Float64List?>.filled(document.curves.length, null);
		for (int i = 0; i < values.length; i++) {
			values[i] = RadarDb.values(document, document.curves[i]);
		}
		double max = document.max ?? RadarLayoutStep.curvesMax(values);
		double min = document.min ?? 0.0;
		List<(String, ScopeElement)> elements = <(String, ScopeElement)>[];
		List<(ScopeElement, double)> areas = <(ScopeElement, double)>[];
		List<ScopeElement> sizedFn(double? area) {
			List<ScopeElement> sized = <ScopeElement>[];
			List<(ScopeElement, double)> t13742_l = areas;
			int t13743_n = t13742_l.length;
			for (int t13744_i = 0; t13744_i < t13743_n; t13744_i++) {
				(ScopeElement, double) t13745_e = t13742_l[t13744_i];
				ScopeElement curve = t13745_e.$1;
				double value = t13745_e.$2;
				{
					if ((area != null) && (value == area!)) {
						sized.add(curve!);
					}
				}
			}
			return sized;
		}
		for (int i = 0; i < values.length; i++) {
			if ((values[i]!.length != axes) || (axes == 0)) {
				continue;
			}
			RadarCurve curve = document.curves[i];
			ScopeElement element = ScopeElement(AnimationElement.ofStringAnimationElementKind(RadarAnimation.curveId(elements.length), 0), curve.name, StringTrim.trimString(RadarDb.label(curve.name, curve.label)), null, null, <String>[]);
			elements.add(("curve:", element));
			Float64List radii = Float64List(values[i]!.length);
			for (int k = 0; k < radii.length; k++) {
				radii[k] = RadarLayoutStep.relativeRadius(values[i]![k], min, max, 1.0);
			}
			double area = 0.0;
			for (int k = 0; k < radii.length; k++) {
				area += radii[k] * radii[(k + 1).remainder(radii.length)];
			}
			if (area.isFinite) {
				areas.add((element, MathRound.roundDoubleInt(area, 9)));
			}
		}
		double? lowest = null;
		double? biggest = null;
		List<(ScopeElement, double)> t13746_l = areas;
		int t13747_n = t13746_l.length;
		for (int t13748_i = 0; t13748_i < t13747_n; t13748_i++) {
			(ScopeElement, double) t13749_e = t13746_l[t13748_i];
			double value = t13749_e.$2;
			{
				double? t13750_p;
				lowest = (((t13750_p = lowest) != null) && (t13750_p! <= value)) ? t13750_p! : value;
				double? t13751_p;
				biggest = (((t13751_p = biggest) != null) && (t13751_p! >= value)) ? t13751_p! : value;
			}
		}
		return AnimationScope.numberedStringStringStringIEnumerableBoolAnimationPlanIReadOnlyListIReadOnlyListIReadOnlyListIReadOnlyDictionaryBoolIReadOnlyList("radar chart", "curve", "write a curve's name or label, curve:<n>, curve:<first>..curve:<last>, nodes, or the highlight biggest or lowest", elements, false, null, sizedFn(lowest), sizedFn(biggest), null, null, false, null);
	}

	static ShapeBounds box(RadarLayout layout, RadarCurveDrawing curve) {
		ShapeBounds box = ShapeBounds.of(curve.points.cast<ShapePoint>());
		return box.offset(layout.center);
	}

	static AttentionPlace? place(RadarLayout layout, AnimationElement element) {
		for (int i = 0; i < layout.curves.length; i++) {
			if (RadarAnimation.curveId(i) == element.id) {
				ShapeBounds box = RadarAnimation.box(layout, layout.curves[i]!);
				return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(box, box, null);
			}
		}
		return null;
	}
}
