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
			List<(ScopeElement, double)> t17722_l = valued;
			int t17723_n = t17722_l.length;
			for (int t17724_i = 0; t17724_i < t17723_n; t17724_i++) {
				(ScopeElement, double) t17725_e = t17722_l[t17724_i];
				ScopeElement bar = t17725_e.$1;
				double number = t17725_e.$2;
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
		List<XyChartDbPlot> t17726_l = db.plots;
		int t17727_n = t17726_l.length;
		for (int t17728_i = 0; t17728_i < t17727_n; t17728_i++) {
			XyChartDbPlot plot = t17726_l[t17728_i];
			{
				if (plot.kind == 0) {
					elements.add(("line:", ScopeElement(AnimationElement.ofStringAnimationElementKind(XyChartAnimation.lineId(lines++), 0), null, plot.title, null, null, <String>[])));
					continue;
				}
				List<(String, double?)> t17729_l = plot.data;
				int t17730_n = t17729_l.length;
				for (int t17731_i = 0; t17731_i < t17730_n; t17731_i++) {
					(String, double?) t17732_e = t17729_l[t17731_i];
					String category = t17732_e.$1;
					double? value = t17732_e.$2;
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
		List<(ScopeElement, double)> t17733_l = valued;
		int t17734_n = t17733_l.length;
		for (int t17735_i = 0; t17735_i < t17734_n; t17735_i++) {
			(ScopeElement, double) t17736_e = t17733_l[t17735_i];
			double number = t17736_e.$2;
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
		List<XyChartShape> t17737_l = layout.shapes;
		int t17738_n = t17737_l.length;
		for (int t17739_i = 0; t17739_i < t17738_n; t17739_i++) {
			XyChartShape shape = t17737_l[t17739_i];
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
					List<XyChartPath> t17740_l = shape.paths;
					int t17741_n = t17740_l.length;
					for (int t17742_i = 0; t17742_i < t17741_n; t17742_i++) {
						XyChartPath path = t17740_l[t17742_i];
						{
							List<PathPoint> t17743_l = path.points;
							int t17744_n = t17743_l.length;
							for (int t17745_i = 0; t17745_i < t17744_n; t17745_i++) {
								PathPoint point = t17743_l[t17745_i];
								{
									box = box.add(point.x, point.y);
								}
							}
						}
					}
					List<XyChartText> t17746_l = shape.texts;
					int t17747_n = t17746_l.length;
					for (int t17748_i = 0; t17748_i < t17747_n; t17748_i++) {
						XyChartText text = t17746_l[t17748_i];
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
