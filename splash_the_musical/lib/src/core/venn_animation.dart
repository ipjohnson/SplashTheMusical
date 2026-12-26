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
			List<(ScopeElement, double)> t17231_l = sizes;
			int t17232_n = t17231_l.length;
			for (int t17233_i = 0; t17233_i < t17232_n; t17233_i++) {
				(ScopeElement, double) t17234_e = t17231_l[t17233_i];
				ScopeElement set = t17234_e.$1;
				double setSize = t17234_e.$2;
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
		List<(List<String>, String?, double, bool)> t17235_l = VennAnimation.drawn(document);
		int t17236_n = t17235_l.length;
		for (int t17237_i = 0; t17237_i < t17236_n; t17237_i++) {
			(List<String>, String?, double, bool) t17238_e = t17235_l[t17237_i];
			List<String> area_1 = t17238_e.$1;
			String? area_2 = t17238_e.$2;
			double area_3 = t17238_e.$3;
			bool area_4 = t17238_e.$4;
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
		List<ScopeElement> t17239_l = scope.elements;
		int t17240_n = t17239_l.length;
		for (int t17241_i = 0; t17241_i < t17240_n; t17241_i++) {
			ScopeElement e = t17239_l[t17241_i];
			{
				dictionaryAdd(byId, e.element.id, e);
			}
		}
		List<List<ScopeElement>> positions = <List<ScopeElement>>[];
		Set<String> placed = <String>{};
		List<(List<String>, List<ScopeElement>)> unions = <(List<String>, List<ScopeElement>)>[];
		List<(List<String>, String?, double, bool)> t17242_l = VennAnimation.drawn(document);
		int t17243_n = t17242_l.length;
		for (int t17244_i = 0; t17244_i < t17243_n; t17244_i++) {
			(List<String>, String?, double, bool) t17245_e = t17242_l[t17244_i];
			List<String> area_1 = t17245_e.$1;
			String? area_2 = t17245_e.$2;
			double area_3 = t17245_e.$3;
			bool area_4 = t17245_e.$4;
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
		List<VennAreaDrawing> t17246_l = layout.areas;
		int t17247_n = t17246_l.length;
		for (int t17248_i = 0; t17248_i < t17247_n; t17248_i++) {
			VennAreaDrawing area = t17246_l[t17248_i];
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
		List<VennAreaDrawing> t17250_l = layout.areas;
		int t17251_n = t17250_l.length;
		for (int t17252_i = 0; t17252_i < t17251_n; t17252_i++) {
			VennAreaDrawing area = t17250_l[t17252_i];
			{
				ShapeBounds? t17253_p = null;
				if ((VennAnimation.id(area.sets) == element.id) && ((t17253_p = VennAnimation.box(area)) != null)) {
					ShapeBounds placed = t17253_p!.offset(ShapePoint.ofDoubleDouble(0.0, layout.offsetY));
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
			PathPoint? t17256_p;
			if ((t17256_p = sampler!.pointAtLength((sampler!.totalLength * (i.toDouble())) / 64.0)) != null) {
				double t17257_d = math.min(minX, t17256_p!.x);
				double t17258_d = math.min(minY, t17256_p!.y);
				double t17259_d = math.max(maxX, t17256_p!.x);
				double t17260_d = math.max(maxY, t17256_p!.y);
				minX = t17257_d;
				minY = t17258_d;
				maxX = t17259_d;
				maxY = t17260_d;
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
		List<String> t17261_l = sets;
		int t17262_n = t17261_l.length;
		for (int t17263_i = 0; t17263_i < t17262_n; t17263_i++) {
			String set = t17261_l[t17263_i];
			{
				bool found = false;
				List<String> t17264_l = union;
				int t17265_n = t17264_l.length;
				for (int t17266_i = 0; t17266_i < t17265_n; t17266_i++) {
					String member = t17264_l[t17266_i];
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
