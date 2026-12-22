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
		List<CynefinDomainBlock> t8317_l = CynefinLayoutStep.domains(document);
		int t8318_n = t8317_l.length;
		for (int t8319_i = 0; t8319_i < t8318_n; t8319_i++) {
			CynefinDomainBlock block = t8317_l[t8319_i];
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
		Int32List t8320_a = CynefinAnimation.DrawnDomains;
		int t8321_o = 0;
		int t8322_n = CynefinAnimation.DrawnDomains.length;
		for (int t8323_i = 0; t8323_i < t8322_n; t8323_i++) {
			int domain = t8320_a[t8321_o + t8323_i];
			{
				String id = CynefinAnimation.domainId(domain);
				elements.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(id, 0), id, CynefinLayoutStep.domainLabel(domain), null, null, <String>[]));
			}
		}
		List<(int, List<(String, String)>, String?)> t8324_l = CynefinAnimation.items(document);
		int t8325_n = t8324_l.length;
		for (int t8326_i = 0; t8326_i < t8325_n; t8326_i++) {
			(int, List<(String, String)>, String?) t8327_e = t8324_l[t8326_i];
			List<(String, String)> items = t8327_e.$2;
			String? overflow = t8327_e.$3;
			{
				List<(String, String)> t8328_l = items!;
				int t8329_n = t8328_l.length;
				for (int t8330_i = 0; t8330_i < t8329_n; t8330_i++) {
					(String, String) t8331_e = t8328_l[t8330_i];
					String id = t8331_e.$1;
					String text = t8331_e.$2;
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
		List<CynefinTransition> t8332_l = document.transitions;
		int t8333_n = t8332_l.length;
		for (int t8334_i = 0; t8334_i < t8333_n; t8334_i++) {
			CynefinTransition transition = t8332_l[t8334_i];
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
		List<(int, List<(String, String)>, String?)> t8335_l = CynefinAnimation.items(document);
		int t8336_n = t8335_l.length;
		for (int t8337_i = 0; t8337_i < t8336_n; t8337_i++) {
			(int, List<(String, String)>, String?) t8338_e = t8335_l[t8337_i];
			List<(String, String)> items = t8338_e.$2;
			String? overflow = t8338_e.$3;
			{
				List<ScopeElement> position = <ScopeElement>[];
				List<(String, String)> t8339_l = items!;
				int t8340_n = t8339_l.length;
				for (int t8341_i = 0; t8341_i < t8340_n; t8341_i++) {
					(String, String) t8342_e = t8339_l[t8341_i];
					String id = t8342_e.$1;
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
		List<ScopeElement> t8345_l = scope.elements;
		int t8346_n = t8345_l.length;
		for (int t8347_i = 0; t8347_i < t8346_n; t8347_i++) {
			ScopeElement element = t8345_l[t8347_i];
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
		List<CynefinArrow> t8351_l = layout.arrows;
		int t8352_n = t8351_l.length;
		for (int t8353_i = 0; t8353_i < t8352_n; t8353_i++) {
			CynefinArrow arrow = t8351_l[t8353_i];
			{
				if (arrow.owner == id) {
					return arrow;
				}
			}
		}
		return null;
	}

	static CynefinItemDrawing? itemOf(CynefinLayout layout, String id) {
		List<CynefinItemDrawing> t8354_l = layout.items;
		int t8355_n = t8354_l.length;
		for (int t8356_i = 0; t8356_i < t8355_n; t8356_i++) {
			CynefinItemDrawing item = t8354_l[t8356_i];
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
