// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class XyChartAnimation {
	static const String BarPrefix = "bar:";
	static const String LinePrefix = "line:";

	static String barId(int index) {
		return "bar:${(index + 1).toString()}";
	}

	static String lineId(int index) {
		return "line:${(index + 1).toString()}";
	}

	static AnimationScope scope(XyChartDocument document) {
		XyChartDb db = XyChartDb.from(document, null);
		List<(String, ScopeElement)> elements = <(String, ScopeElement)>[];
		Map<String, double> values = <String, double>{};
		List<(ScopeElement, double)> valued = <(ScopeElement, double)>[];
		List<ScopeElement> valuedFn(double? value) {
			List<ScopeElement> matching = <ScopeElement>[];
			List<(ScopeElement, double)> t17889_l = valued;
			int t17890_n = t17889_l.length;
			for (int t17891_i = 0; t17891_i < t17890_n; t17891_i++) {
				(ScopeElement, double) t17892_e = t17889_l[t17891_i];
				ScopeElement bar = t17892_e.$1;
				double number = t17892_e.$2;
				{
					if ((value != null) && (number == value!)) {
						matching.add(bar!);
					}
				}
			}
			return matching;
		}
		int bars = 0;
		int lines = 0;
		List<XyChartDbPlot> t17893_l = db.plots;
		int t17894_n = t17893_l.length;
		for (int t17895_i = 0; t17895_i < t17894_n; t17895_i++) {
			XyChartDbPlot plot = t17893_l[t17895_i];
			{
				if (plot.kind == 0) {
					elements.add(("line:", ScopeElement(AnimationElement.ofStringAnimationElementKind(XyChartAnimation.lineId(lines++), 0), null, plot.title, null, null, <String>[])));
					continue;
				}
				List<(String, double?)> t17896_l = plot.data;
				int t17897_n = t17896_l.length;
				for (int t17898_i = 0; t17898_i < t17897_n; t17898_i++) {
					(String, double?) t17899_e = t17896_l[t17898_i];
					String category = t17899_e.$1;
					double? value = t17899_e.$2;
					{
						ScopeElement element = ScopeElement(AnimationElement.ofStringAnimationElementKind(XyChartAnimation.barId(bars++), 0), null, category!, null, null, <String>[]);
						elements.add(("bar:", element));
						if ((value != null) && value!.isFinite) {
							values[element.element.id] = value!;
							valued.add((element, value!));
						}
					}
				}
			}
		}
		double? lowest = null;
		double? highest = null;
		List<(ScopeElement, double)> t17900_l = valued;
		int t17901_n = t17900_l.length;
		for (int t17902_i = 0; t17902_i < t17901_n; t17902_i++) {
			(ScopeElement, double) t17903_e = t17900_l[t17902_i];
			double number = t17903_e.$2;
			{
				if ((lowest == null) || ((lowest != null) && (number < lowest!))) {
					lowest = number;
				}
				if ((highest == null) || ((highest != null) && (number > highest!))) {
					highest = number;
				}
			}
		}
		return AnimationScope.numberedStringStringStringIEnumerableBoolAnimationPlanIReadOnlyListIReadOnlyListIReadOnlyListIReadOnlyDictionaryBoolIReadOnlyList("XY chart", "bar", "write a bar's category, bar:<n>, bar:<first>..bar:<last>, a line's title, line:<n>, nodes, or the highlight biggest or lowest", elements, false, null, valuedFn(lowest), valuedFn(highest), null, values, false, null);
	}

	static ShapeBounds box(XyChartLayout layout, String id) {
		ShapeBounds box = ShapeBounds.none;
		List<XyChartShape> t17904_l = layout.shapes;
		int t17905_n = t17904_l.length;
		for (int t17906_i = 0; t17906_i < t17905_n; t17906_i++) {
			XyChartShape shape = t17904_l[t17906_i];
			{
				for (int i = 0; i < shape.owners.length; i++) {
					if (shape.owners[i] != id) {
						continue;
					}
					if (shape.rects.length > 0) {
						XyChartRect rect = shape.rects[i];
						box = box.union(ShapeBounds.ofDoubleDoubleDoubleDouble(rect.x, rect.y, rect.x + rect.width, rect.y + rect.height));
						continue;
					}
					List<XyChartPath> t17907_l = shape.paths;
					int t17908_n = t17907_l.length;
					for (int t17909_i = 0; t17909_i < t17908_n; t17909_i++) {
						XyChartPath path = t17907_l[t17909_i];
						{
							List<PathPoint> t17910_l = path.points;
							int t17911_n = t17910_l.length;
							for (int t17912_i = 0; t17912_i < t17911_n; t17912_i++) {
								PathPoint point = t17910_l[t17912_i];
								{
									box = box.add(point.x, point.y);
								}
							}
						}
					}
					List<XyChartText> t17913_l = shape.texts;
					int t17914_n = t17913_l.length;
					for (int t17915_i = 0; t17915_i < t17914_n; t17915_i++) {
						XyChartText text = t17913_l[t17915_i];
						{
							box = box.add(text.x, text.y);
						}
					}
				}
			}
		}
		return ((box.isEmpty || (!box.width.isFinite)) || (!box.height.isFinite)) ? ShapeBounds.none : box;
	}

	static AttentionPlace? place(XyChartLayout layout, AnimationElement element) {
		ShapeBounds box = XyChartAnimation.box(layout, element.id);
		return box.isEmpty ? null : (AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(box, box, null));
	}
}
