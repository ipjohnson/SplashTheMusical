// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class QuadrantAnimation {
	static const String PointPrefix = "point:";
	static final (double, double) Corner = (MathRound.roundDoubleInt(math.sqrt(0.5), 6), -MathRound.roundDoubleInt(math.sqrt(0.5), 6));

	static String pointId(int index) {
		return "point:${(index + 1).toString()}";
	}

	static String drawnId(QuadrantLayout layout, int index) {
		return QuadrantAnimation.pointId((layout.points.length - 1) - index);
	}

	static AnimationScope scope(QuadrantDocument document) {
		List<(String, ScopeElement)> elements = <(String, ScopeElement)>[];
		List<(ScopeElement, double, double)> places = <(ScopeElement, double, double)>[];
		List<ScopeElement> nearestFn(double cornerX, double cornerY) {
			double distanceFn((ScopeElement, double, double) p) => JsMath.pow(p.$2 - cornerX, 2.0) + JsMath.pow(p.$3 - cornerY, 2.0);
			if (places.length == 0) {
				return <ScopeElement>[];
			}
			double least = distanceFn(places[0]);
			for (int i = 1; i < places.length; i++) {
				double distance = distanceFn(places[i]);
				if ((distance < least) || distance.isNaN) {
					least = distance;
				}
			}
			List<ScopeElement> nearest = <ScopeElement>[];
			List<(ScopeElement, double, double)> t13492_l = places;
			int t13493_n = t13492_l.length;
			for (int t13494_i = 0; t13494_i < t13493_n; t13494_i++) {
				(ScopeElement, double, double) t13495_e = t13492_l[t13494_i];
				ScopeElement place_1 = t13495_e.$1;
				double place_2 = t13495_e.$2;
				double place_3 = t13495_e.$3;
				{
					if (distanceFn((place_1, place_2, place_3)) == least) {
						nearest.add(place_1);
					}
				}
			}
			return nearest;
		}
		List<QuadrantStatement> t13496_l = document.statements;
		int t13497_n = t13496_l.length;
		for (int t13498_i = 0; t13498_i < t13497_n; t13498_i++) {
			QuadrantStatement statement = t13496_l[t13498_i];
			{
				QuadrantPoint? point = null;
				if ((point = statement is QuadrantPoint ? statement as QuadrantPoint : null) == null) {
					continue;
				}
				String? name = null;
				ScopeElement element = ScopeElement(AnimationElement.ofStringAnimationElementKind(QuadrantAnimation.pointId(elements.length), 0), null, StringTrim.trimString(point!.text), null, null, ((name = point!.className) != null) ? (<String>[name!]) : (<String>[]));
				element.pull = QuadrantAnimation.Corner;
				elements.add(("point:", element));
				Float64List x = Float64List(1);
				Float64List y = Float64List(1);
				if ((doubleTryParse(point!.x, 167, x)) && (doubleTryParse(point!.y, 167, y))) {
					places.add((element, x[0], y[0]));
				}
			}
		}
		return AnimationScope.numberedStringStringStringIEnumerableBoolAnimationPlanIReadOnlyListIReadOnlyListIReadOnlyListIReadOnlyDictionaryBoolIReadOnlyList("quadrant chart", "point", "write a point's text, point:<n>, point:<first>..point:<last>, nodes, or the highlight biggest or lowest", elements, false, null, nearestFn(0.0, 0.0), nearestFn(1.0, 1.0), null, null, false, null);
	}

	static AttentionPlace? place(QuadrantLayout layout, AnimationElement element) {
		for (int i = 0; i < layout.points.length; i++) {
			if (QuadrantAnimation.drawnId(layout, i) == element.id) {
				ShapeBounds circle = QuadrantAnimation.circle(layout.points[i]);
				QuadrantText text = layout.points[i].text;
				return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(circle.add(text.x, text.y), circle, null);
			}
		}
		return null;
	}

	static ShapeBounds circle(QuadrantDot point) {
		return ShapeBounds.ofDoubleDoubleDoubleDouble(point.x - point.radius, point.y - point.radius, point.x + point.radius, point.y + point.radius);
	}

	static ShapeBounds ring(QuadrantDot point) {
		ShapeBounds circle = QuadrantAnimation.circle(point);
		(double, double) t13501_t = QuadrantAnimation.Corner;
		double x = t13501_t.$1;
		double y = t13501_t.$2;
		double pull = 10.0;
		return circle.union(ShapeBounds.ofDoubleDoubleDoubleDouble(circle.minX + (x * pull), circle.minY + (y * pull), circle.maxX + (x * pull), circle.maxY + (y * pull)));
	}
}
