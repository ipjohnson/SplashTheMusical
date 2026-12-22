// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class VennAnimation {
	static const String SetPrefix = "set:";
	static const String OverlapPrefix = "overlap:";

	static String id(List<String> sets) {
		return (sets.length == 1) ? sets[0] : StringJoin.joinCharIEnumerable(38, sets);
	}

	static AnimationScope scope(VennDocument document) {
		List<(String, ScopeElement)> elements = <(String, ScopeElement)>[];
		List<(ScopeElement, double)> sizes = <(ScopeElement, double)>[];
		List<ScopeElement> sized(double? size) {
			List<ScopeElement> picked = <ScopeElement>[];
			List<(ScopeElement, double)> t17064_l = sizes;
			int t17065_n = t17064_l.length;
			for (int t17066_i = 0; t17066_i < t17065_n; t17066_i++) {
				(ScopeElement, double) t17067_e = t17064_l[t17066_i];
				ScopeElement set = t17067_e.$1;
				double setSize = t17067_e.$2;
				{
					if ((size != null) && (setSize == size!)) {
						picked.add(set!);
					}
				}
			}
			return picked;
		}
		List<ScopeElement> overlaps = <ScopeElement>[];
		Set<String> seen = <String>{};
		List<(List<String>, String?, double, bool)> t17068_l = VennAnimation.drawn(document);
		int t17069_n = t17068_l.length;
		for (int t17070_i = 0; t17070_i < t17069_n; t17070_i++) {
			(List<String>, String?, double, bool) t17071_e = t17068_l[t17070_i];
			List<String> area_1 = t17071_e.$1;
			String? area_2 = t17071_e.$2;
			double area_3 = t17071_e.$3;
			bool area_4 = t17071_e.$4;
			{
				String id = VennAnimation.id(area_1);
				if (!seen.add(id)) {
					continue;
				}
				bool set = area_1.length == 1;
				ScopeElement element = ScopeElement(AnimationElement.ofStringAnimationElementKind(id, 0), id, area_2 ?? (set ? id : ""), null, null, <String>[]);
				elements.add((set ? "set:" : "overlap:", element));
				if (set) {
					sizes.add((element, area_3));
				} else {
					overlaps.add(element);
				}
			}
		}
		return AnimationScope.numberedStringStringStringIEnumerableBoolAnimationPlanIReadOnlyListIReadOnlyListIReadOnlyListIReadOnlyDictionaryBoolIReadOnlyList("Venn diagram", "set", "write a set's id or label, an overlap's sets such as A&B or its label, set:<n>, overlap:<n>, nodes, or the highlight biggest or lowest", elements, false, null, sized((sizes.length > 0) ? VennAnimation.smallest(sizes) : null), sized((sizes.length > 0) ? VennAnimation.largest(sizes) : null), overlaps, null, false, null);
	}

	static double smallest(List<(ScopeElement, double)> sizes) {
		double min = sizes[0].$2;
		for (int i = 1; (i < sizes.length) && (!min.isNaN); i++) {
			double size = sizes[i].$2;
			if ((size < min) || size.isNaN) {
				min = size;
			}
		}
		return min;
	}

	static double largest(List<(ScopeElement, double)> sizes) {
		double max = sizes[0].$2;
		for (int i = 1; i < sizes.length; i++) {
			double size = sizes[i].$2;
			if ((size > max) || max.isNaN) {
				max = size;
			}
		}
		return max;
	}

	static AnimationOrder order(VennDocument document, AnimationScope scope) {
		Map<String, ScopeElement> byId = <String, ScopeElement>{};
		List<ScopeElement> t17072_l = scope.elements;
		int t17073_n = t17072_l.length;
		for (int t17074_i = 0; t17074_i < t17073_n; t17074_i++) {
			ScopeElement e = t17072_l[t17074_i];
			{
				dictionaryAdd(byId, e.element.id, e);
			}
		}
		List<List<ScopeElement>> positions = <List<ScopeElement>>[];
		Set<String> placed = <String>{};
		List<(List<String>, List<ScopeElement>)> unions = <(List<String>, List<ScopeElement>)>[];
		List<(List<String>, String?, double, bool)> t17075_l = VennAnimation.drawn(document);
		int t17076_n = t17075_l.length;
		for (int t17077_i = 0; t17077_i < t17076_n; t17077_i++) {
			(List<String>, String?, double, bool) t17078_e = t17075_l[t17077_i];
			List<String> area_1 = t17078_e.$1;
			String? area_2 = t17078_e.$2;
			double area_3 = t17078_e.$3;
			bool area_4 = t17078_e.$4;
			{
				String id = VennAnimation.id(area_1);
				List<ScopeElement?> element = List<ScopeElement?>.filled(1, null);
				if ((!(dictionaryTryGetValue<String, ScopeElement>(byId, id, element, null))) || (!placed.add(id))) {
					continue;
				}
				if (!area_4) {
					int union = unions.indexWhere(((List<String>, List<ScopeElement>) u) => VennAnimation.within(area_1, u.$1));
					if (union >= 0) {
						unions[union].$2.add(element[0]!);
						continue;
					}
				}
				List<ScopeElement> position = <ScopeElement>[element[0]!];
				positions.add(position);
				if (area_1.length >= 3) {
					unions.add((area_1, position));
				}
			}
		}
		return AnimationOrder(<List<ScopeElement>>[...positions], <ScopeElement>[]);
	}

	static AnimationTarget target(VennLayout layout, AnimationElement element) {
		List<VennAreaDrawing> t17079_l = layout.areas;
		int t17080_n = t17079_l.length;
		for (int t17081_i = 0; t17081_i < t17080_n; t17081_i++) {
			VennAreaDrawing area = t17079_l[t17081_i];
			{
				String? fill = null;
				if (((fill = area.fill) != null) && (VennAnimation.id(area.sets) == element.id)) {
					return AnimationTarget.ofStringStringStringDouble(fill!, fill!, null, 1.0);
				}
			}
		}
		return AnimationTarget();
	}

	static AttentionPlace? place(VennLayout layout, AnimationElement element) {
		List<VennAreaDrawing> t17083_l = layout.areas;
		int t17084_n = t17083_l.length;
		for (int t17085_i = 0; t17085_i < t17084_n; t17085_i++) {
			VennAreaDrawing area = t17083_l[t17085_i];
			{
				ShapeBounds? t17086_p = null;
				if ((VennAnimation.id(area.sets) == element.id) && ((t17086_p = VennAnimation.box(area)) != null)) {
					ShapeBounds placed = t17086_p!.offset(ShapePoint.ofDoubleDouble(0.0, layout.offsetY));
					return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(placed, placed, null);
				}
			}
		}
		return null;
	}

	static ShapeBounds? box(VennAreaDrawing area) {
		List<VennArc> arcs = area.path.arcs;
		if (arcs.length == 0) {
			return null;
		}
		if (arcs.length == 1) {
			VennCircleState circle = arcs[0].circle;
			return ShapeBounds.ofDoubleDoubleDoubleDouble(circle.X - circle.Radius, circle.Y - circle.Radius, circle.X + circle.Radius, circle.Y + circle.Radius);
		}
		PathSampler? sampler = null;
		if (!(((sampler = PathSampler.read(SvgText.format<VennPath>(area.path))) != null) && (sampler!.totalLength > 0.0))) {
			return null;
		}
		double minX = double.infinity;
		double minY = double.infinity;
		double maxX = double.negativeInfinity;
		double maxY = double.negativeInfinity;
		for (int i = 0; i <= 64; i++) {
			PathPoint? t17089_p;
			if ((t17089_p = sampler!.pointAtLength((sampler!.totalLength * (i.toDouble())) / 64.0)) != null) {
				double t17090_d = math.min(minX, t17089_p!.x);
				double t17091_d = math.min(minY, t17089_p!.y);
				double t17092_d = math.max(maxX, t17089_p!.x);
				double t17093_d = math.max(maxY, t17089_p!.y);
				minX = t17090_d;
				minY = t17091_d;
				maxX = t17092_d;
				maxY = t17093_d;
			}
		}
		return minX.isFinite ? (ShapeBounds.ofDoubleDoubleDoubleDouble(minX, minY, maxX, maxY)) : null;
	}

	static double opacity(String? value) {
		Float64List opacity = Float64List(1);
		return ((doubleTryParse(value, 167, opacity)) && opacity[0].isFinite) ? MathClamp.clampDoubleDoubleDouble(opacity[0], 0.0, 1.0) : 0.1;
	}

	static List<(List<String>, String?, double, bool)> drawn(VennDocument document) {
		List<(List<String>, String?, double, bool)> drawn = <(List<String>, String?, double, bool)>[];
		List<VennLayoutStepRenderSet> sets = VennLayoutStep.renderSets(document);
		Set<String> removed = VennLayoutStep.removed(sets);
		for (int i = 0; i < sets.length; i++) {
			VennLayoutStepRenderSet set = sets[i];
			if (!VennLayoutStep.namesAny(set.sets, removed)) {
				drawn.add((set.sets, ((set.label ?? "").isEmpty) ? null : StringTrim.trimString(set.label!), set.size, i < document.subsets.length));
			}
		}
		return drawn;
	}

	static bool within(List<String> sets, List<String> union) {
		List<String> t17094_l = sets;
		int t17095_n = t17094_l.length;
		for (int t17096_i = 0; t17096_i < t17095_n; t17096_i++) {
			String set = t17094_l[t17096_i];
			{
				bool found = false;
				List<String> t17097_l = union;
				int t17098_n = t17097_l.length;
				for (int t17099_i = 0; t17099_i < t17098_n; t17099_i++) {
					String member = t17097_l[t17099_i];
					{
						if (member == set) {
							found = true;
							break;
						}
					}
				}
				if (!found) {
					return false;
				}
			}
		}
		return true;
	}
}
