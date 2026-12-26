// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class CynefinAnimation {
	static const String OverflowId = "confusion/more";
	static final Int32List DrawnDomains = Int32List.fromList([0, 1, 3, 2, 4]);

	static ScopeWords get words {
		return ScopeWords("domain", "transition", "domain, item or transition");
	}

	static String domainId(int domain) {
		return CynefinLexer.name(domain);
	}

	static String transitionId(int number) {
		return "transition-${number.toString()}";
	}

	static List<(int, List<(String, String)>, String?)> items(CynefinDocument document) {
		List<(int, List<(String, String)>, String?)> blocks = <(int, List<(String, String)>, String?)>[];
		List<CynefinDomainBlock> t8369_l = CynefinLayoutStep.domains(document);
		int t8370_n = t8369_l.length;
		for (int t8371_i = 0; t8371_i < t8370_n; t8371_i++) {
			CynefinDomainBlock block = t8369_l[t8371_i];
			{
				int shown = (block.domain == 4) ? math.min(block.items.length, 3) : block.items.length;
				Set<String> taken = <String>{};
				List<(String, String)> items = <(String, String)>[];
				for (int i = 0; i < shown; i++) {
					String path = "${CynefinAnimation.domainId(block.domain)}/${block.items[i]}";
					String id = path;
					for (int n = 2; !taken.add(id); n++) {
						id = "${path} (${n})";
					}
					items.add((id, block.items[i]));
				}
				String? overflow = (block.items.length > shown) ? CynefinLayoutStep.overflowText(block.items.length - shown) : null;
				blocks.add((block.domain, items, overflow));
			}
		}
		return blocks;
	}

	static AnimationScope scope(CynefinDocument document) {
		List<ScopeElement> elements = <ScopeElement>[];
		Int32List t8372_a = CynefinAnimation.DrawnDomains;
		int t8373_o = 0;
		int t8374_n = CynefinAnimation.DrawnDomains.length;
		for (int t8375_i = 0; t8375_i < t8374_n; t8375_i++) {
			int domain = t8372_a[t8373_o + t8375_i];
			{
				String id = CynefinAnimation.domainId(domain);
				elements.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(id, 0), id, CynefinLayoutStep.domainLabel(domain), null, null, <String>[]));
			}
		}
		List<(int, List<(String, String)>, String?)> t8376_l = CynefinAnimation.items(document);
		int t8377_n = t8376_l.length;
		for (int t8378_i = 0; t8378_i < t8377_n; t8378_i++) {
			(int, List<(String, String)>, String?) t8379_e = t8376_l[t8378_i];
			List<(String, String)> items = t8379_e.$2;
			String? overflow = t8379_e.$3;
			{
				List<(String, String)> t8380_l = items!;
				int t8381_n = t8380_l.length;
				for (int t8382_i = 0; t8382_i < t8381_n; t8382_i++) {
					(String, String) t8383_e = t8380_l[t8382_i];
					String id = t8383_e.$1;
					String text = t8383_e.$2;
					{
						elements.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(id!, 0), id!, text!, null, null, <String>[]));
					}
				}
				if (overflow != null) {
					elements.add(ScopeElement(AnimationElement.ofStringAnimationElementKind("confusion/more", 0), "confusion/more", overflow!, null, null, <String>[]));
				}
			}
		}
		int number = 0;
		List<CynefinTransition> t8384_l = document.transitions;
		int t8385_n = t8384_l.length;
		for (int t8386_i = 0; t8386_i < t8385_n; t8386_i++) {
			CynefinTransition transition = t8384_l[t8386_i];
			{
				if (transition.from != transition.to) {
					elements.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(CynefinAnimation.transitionId(++number), 2), null, transition.label ?? "", CynefinAnimation.domainId(transition.from), CynefinAnimation.domainId(transition.to), <String>[]));
				}
			}
		}
		return AnimationScope.graph("Cynefin diagram", elements, <String, List<String>>{}, CynefinAnimation.words, false, null, null, null, null);
	}

	static AnimationOrder order(CynefinDocument document, AnimationScope scope) {
		List<List<ScopeElement>> positions = <List<ScopeElement>>[];
		List<(int, List<(String, String)>, String?)> t8387_l = CynefinAnimation.items(document);
		int t8388_n = t8387_l.length;
		for (int t8389_i = 0; t8389_i < t8388_n; t8389_i++) {
			(int, List<(String, String)>, String?) t8390_e = t8387_l[t8389_i];
			List<(String, String)> items = t8390_e.$2;
			String? overflow = t8390_e.$3;
			{
				List<ScopeElement> position = <ScopeElement>[];
				List<(String, String)> t8391_l = items!;
				int t8392_n = t8391_l.length;
				for (int t8393_i = 0; t8393_i < t8392_n; t8393_i++) {
					(String, String) t8394_e = t8391_l[t8393_i];
					String id = t8394_e.$1;
					{
						ScopeElement? element = null;
						if ((element = scope.find(id!)) != null) {
							position.add(element!);
						}
					}
				}
				ScopeElement? more = null;
				if ((overflow != null) && ((more = scope.find("confusion/more")) != null)) {
					position.add(more!);
				}
				if (position.length > 0) {
					positions.add(position);
				}
			}
		}
		List<ScopeElement> edges = <ScopeElement>[];
		List<ScopeElement> t8397_l = scope.elements;
		int t8398_n = t8397_l.length;
		for (int t8399_i = 0; t8399_i < t8398_n; t8399_i++) {
			ScopeElement element = t8397_l[t8399_i];
			{
				if (element.element.kind == 2) {
					edges.add(element);
					positions.add(<ScopeElement>[element]);
				}
			}
		}
		return AnimationOrder(positions, edges);
	}

	static String pathData(CynefinArrow arrow) {
		return "M${CynefinAnimation.n(arrow.x1)},${CynefinAnimation.n(arrow.y1)} Q${CynefinAnimation.n(arrow.controlX)},${CynefinAnimation.n(arrow.controlY)} ${CynefinAnimation.n(arrow.x2)},${CynefinAnimation.n(arrow.y2)}";
	}

	static AnimationTarget target(CynefinLayout layout, MermaidConfig config, AnimationElement element) {
		CynefinArrow? arrow = null;
		return ((element.kind == 2) && ((arrow = CynefinAnimation.arrowOf(layout, element.id)) != null)) ? (AnimationTarget.ofStringStringStringDouble(null, CynefinStyles.paint(CynefinStyles.variables(config), "arrowColor"), CynefinAnimation.pathData(arrow!), CynefinAnimation.arrowWidth(config))) : (AnimationTarget());
	}

	static double arrowWidth(MermaidConfig config) {
		MermaidValue? variables = CynefinStyles.variables(config);
		Float64List width = Float64List(1);
		return (((doubleTryParse(CynefinStyles.text((variables == null) ? null : variables!.getItem("arrowWidth")), 167, width)) && width[0].isFinite) && (width[0] > 0.0)) ? width[0] : 1.0;
	}

	static AttentionPlace? place(CynefinLayout layout, AnimationElement element) {
		double shift = layout.padding;
		List<ShapeBounds?> domain = List<ShapeBounds?>.filled(1, null);
		if (dictionaryTryGetValue<String, ShapeBounds>(layout.domainExtents, element.id, domain, ShapeBounds())) {
			ShapeBounds box = CynefinAnimation.shift(domain[0]!, shift);
			return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(box, box, null);
		}
		CynefinItemDrawing? item = null;
		if ((item = CynefinAnimation.itemOf(layout, element.id)) != null) {
			ShapeBounds box = CynefinAnimation.shift(CynefinAnimation.badge(item!), shift);
			return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(box, box, null);
		}
		CynefinArrow? arrow = null;
		if ((arrow = CynefinAnimation.arrowOf(layout, element.id)) != null) {
			double x = ((0.25 * arrow!.x1) + (0.5 * arrow!.controlX)) + (0.25 * arrow!.x2);
			double y = ((0.25 * arrow!.y1) + (0.5 * arrow!.controlY)) + (0.25 * arrow!.y2);
			ShapeBounds box = (ShapeBounds.ofDoubleDoubleDoubleDouble(math.min(arrow!.x1, arrow!.x2), math.min(arrow!.y1, arrow!.y2), math.max(arrow!.x1, arrow!.x2), math.max(arrow!.y1, arrow!.y2))).add(x, y);
			return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(CynefinAnimation.shift(box, shift), CynefinAnimation.shift(ShapeBounds.ofDoubleDoubleDoubleDouble(x, y, x, y), shift), null);
		}
		return null;
	}

	static ShapeBounds badge(CynefinItemDrawing item) {
		return ShapeBounds.ofDoubleDoubleDoubleDouble(item.x, item.y, item.x + item.width, item.y + 26.0);
	}

	static CynefinArrow? arrowOf(CynefinLayout layout, String id) {
		List<CynefinArrow> t8403_l = layout.arrows;
		int t8404_n = t8403_l.length;
		for (int t8405_i = 0; t8405_i < t8404_n; t8405_i++) {
			CynefinArrow arrow = t8403_l[t8405_i];
			{
				if (arrow.owner == id) {
					return arrow;
				}
			}
		}
		return null;
	}

	static CynefinItemDrawing? itemOf(CynefinLayout layout, String id) {
		List<CynefinItemDrawing> t8406_l = layout.items;
		int t8407_n = t8406_l.length;
		for (int t8408_i = 0; t8408_i < t8407_n; t8408_i++) {
			CynefinItemDrawing item = t8406_l[t8408_i];
			{
				if (item.owner == id) {
					return item;
				}
			}
		}
		return null;
	}

	static ShapeBounds shift(ShapeBounds box, double by) {
		return ShapeBounds.ofDoubleDoubleDoubleDouble(box.minX + by, box.minY + by, box.maxX + by, box.maxY + by);
	}

	static String n(double value) {
		return JsNumber.toString_(value);
	}
}
