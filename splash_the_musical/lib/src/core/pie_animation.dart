// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class PieAnimation {
	static const String SlicePrefix = "slice:";

	static String sliceId(int index) {
		return "slice:${(index + 1).toString()}";
	}

	static String legendId(int index) {
		return "${PieAnimation.sliceId(index)}~legend";
	}

	static PieBisector bisector(PieAngles angles) {
		double middle = (angles.startAngle + angles.endAngle) / 2.0;
		return PieBisector.ofDoubleDouble(MathRound.roundDoubleInt(JsMath.sin(middle), 6), MathRound.roundDoubleInt(-JsMath.cos(middle), 6));
	}

	static AnimationScope scope(PieDocument document) {
		List<(String, double)> sections = PieLayoutStep.sections(document);
		List<(String, ScopeElement)> elements = <(String, ScopeElement)>[];
		List<ScopeFollower> followers = <ScopeFollower>[];
		List<(ScopeElement, double)> values = <(ScopeElement, double)>[];
		List<ScopeElement> valuedFn(double? value) {
			List<ScopeElement> valued = <ScopeElement>[];
			List<(ScopeElement, double)> t13355_l = values;
			int t13356_n = t13355_l.length;
			for (int t13357_i = 0; t13357_i < t13356_n; t13357_i++) {
				(ScopeElement, double) t13358_e = t13355_l[t13357_i];
				ScopeElement slice = t13358_e.$1;
				double sliceValue = t13358_e.$2;
				{
					if ((value != null) && (sliceValue == value!)) {
						valued.add(slice!);
					}
				}
			}
			return valued;
		}
		List<(int, PieAngles)> t13359_l = PieLayoutStep.drawnSlices(sections);
		int t13360_n = t13359_l.length;
		for (int t13361_i = 0; t13361_i < t13360_n; t13361_i++) {
			(int, PieAngles) t13362_e = t13359_l[t13361_i];
			int index = t13362_e.$1;
			PieAngles angles = t13362_e.$2;
			{
				(String, double) t13363_t = sections[index];
				String? label = t13363_t.$1;
				double value = t13363_t.$2;
				PieBisector bisector = PieAnimation.bisector(angles);
				ScopeElement element = ScopeElement(AnimationElement.ofStringAnimationElementKind(PieAnimation.sliceId(elements.length), 0), null, StringTrim.trimString(label!), null, null, <String>[]);
				element.pull = (bisector.x, bisector.y);
				element.pullOnly = true;
				followers.add(ScopeFollower(AnimationElement.ofStringAnimationElementKind(PieAnimation.legendId(elements.length), 0), element));
				elements.add(("slice:", element));
				values.add((element, value));
			}
		}
		double? lowest = null;
		double? biggest = null;
		if (values.length > 0) {
			double low = values[0].$2;
			double high = low;
			for (int i = 1; i < values.length; i++) {
				double value = values[i].$2;
				if ((value < low) || value.isNaN) {
					low = value;
				}
				if ((value > high) || high.isNaN) {
					high = value;
				}
			}
			lowest = low;
			biggest = high;
		}
		return AnimationScope.numberedStringStringStringIEnumerableBoolAnimationPlanIReadOnlyListIReadOnlyListIReadOnlyListIReadOnlyDictionaryBoolIReadOnlyList("pie chart", "slice", "write a slice's label, slice:<n>, slice:<first>..slice:<last>, nodes, or the highlight biggest or lowest", elements, false, null, valuedFn(lowest), valuedFn(biggest), null, null, false, followers);
	}

	static AttentionPlace? place(PieLayout layout, AnimationElement element) {
		for (int i = 0; i < layout.slices.length; i++) {
			if (PieAnimation.sliceId(i) == element.id) {
				ShapeBounds box = PieAnimation.box(layout.slices[i].box);
				return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(box, box, null);
			}
		}
		return null;
	}

	static ShapeBounds ring(PieSliceDrawing slice) {
		ShapeBounds box = PieAnimation.box(slice.box);
		double x = slice.bisector.x;
		double y = slice.bisector.y;
		double pull = 10.0;
		return box.union(ShapeBounds.ofDoubleDoubleDoubleDouble(box.minX + (x * pull), box.minY + (y * pull), box.maxX + (x * pull), box.maxY + (y * pull)));
	}

	static ShapeBounds box(PieBox box) {
		return ShapeBounds.ofDoubleDoubleDoubleDouble(box.x, box.y, box.x + box.width, box.y + box.height);
	}
}
