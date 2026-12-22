// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class TreemapAnimation {
	static const String TilePrefix = "tile:";
	static const String SectionPrefix = "section:";

	static Map<TreemapNode, String> ids(TreemapDocument document) {
		Map<TreemapNode, String> ids = <TreemapNode, String>{};
		int tiles = 0;
		int sections = 0;
		List<TreemapNode> t16233_l = TreemapAnimation.walk(document);
		int t16234_n = t16233_l.length;
		for (int t16235_i = 0; t16235_i < t16234_n; t16235_i++) {
			TreemapNode node = t16233_l[t16235_i];
			{
				ids[node] = (node.children.length > 0) ? TreemapAnimation.id("section:", ++sections) : TreemapAnimation.id("tile:", ++tiles);
			}
		}
		return ids;
	}

	static AnimationScope scope(TreemapDocument document) {
		Map<TreemapNode, String> ids = TreemapAnimation.ids(document);
		List<(String, ScopeElement)> elements = <(String, ScopeElement)>[];
		List<(ScopeElement, double)> values = <(ScopeElement, double)>[];
		List<ScopeElement> valuedFn(double? value) {
			List<ScopeElement> valued = <ScopeElement>[];
			List<(ScopeElement, double)> t16236_l = values;
			int t16237_n = t16236_l.length;
			for (int t16238_i = 0; t16238_i < t16237_n; t16238_i++) {
				(ScopeElement, double) t16239_e = t16236_l[t16238_i];
				ScopeElement tile = t16239_e.$1;
				double tileValue = t16239_e.$2;
				{
					if ((value != null) && (tileValue == value!)) {
						valued.add(tile!);
					}
				}
			}
			return valued;
		}
		List<TreemapNode> t16240_l = TreemapAnimation.walk(document);
		int t16241_n = t16240_l.length;
		for (int t16242_i = 0; t16242_i < t16241_n; t16242_i++) {
			TreemapNode node = t16240_l[t16242_i];
			{
				bool section = node.children.length > 0;
				String? cls = null;
				ScopeElement element = ScopeElement(AnimationElement.ofStringAnimationElementKind(dictionaryGet<TreemapNode, String>(ids, node), section ? 1 : 0), null, StringTrim.trimString(node.name), null, null, ((cls = node.className) != null) ? (<String>[cls!]) : (<String>[]));
				elements.add((section ? "section:" : "tile:", element));
				double? t16244_p = null;
				if (((!section) && ((t16244_p = node.value) != null)) && t16244_p!.isFinite) {
					values.add((element, t16244_p!));
				}
			}
		}
		double? lowest = null;
		double? biggest = null;
		List<(ScopeElement, double)> t16245_l = values;
		int t16246_n = t16245_l.length;
		for (int t16247_i = 0; t16247_i < t16246_n; t16247_i++) {
			(ScopeElement, double) t16248_e = t16245_l[t16247_i];
			double tileValue = t16248_e.$2;
			{
				double? t16249_p;
				lowest = (((t16249_p = lowest) != null) && (t16249_p! <= tileValue)) ? t16249_p! : tileValue;
				double? t16250_p;
				biggest = (((t16250_p = biggest) != null) && (t16250_p! >= tileValue)) ? t16250_p! : tileValue;
			}
		}
		return AnimationScope.numberedStringStringStringIEnumerableBoolAnimationPlanIReadOnlyListIReadOnlyListIReadOnlyListIReadOnlyDictionaryBoolIReadOnlyList("treemap", "tile", "write a tile's or a section's name, tile:<n>, section:<n>, a range such as tile:1..tile:3, nodes, or the highlight biggest or lowest", elements, false, null, valuedFn(lowest), valuedFn(biggest), null, null, false, null);
	}

	static AnimationOrder order(TreemapDocument document, AnimationScope scope) {
		Map<TreemapNode, String> ids = TreemapAnimation.ids(document);
		Map<String, ScopeElement> byId = <String, ScopeElement>{};
		List<ScopeElement> t16251_l = scope.elements;
		int t16252_n = t16251_l.length;
		for (int t16253_i = 0; t16253_i < t16252_n; t16253_i++) {
			ScopeElement element = t16251_l[t16253_i];
			{
				dictionaryAdd(byId, element.element.id, element);
			}
		}
		List<List<ScopeElement>> positions = <List<ScopeElement>>[];
		List<ScopeElement> waiting = <ScopeElement>[];
		List<TreemapNode> t16254_l = TreemapAnimation.walk(document);
		int t16255_n = t16254_l.length;
		for (int t16256_i = 0; t16256_i < t16255_n; t16256_i++) {
			TreemapNode node = t16254_l[t16256_i];
			{
				ScopeElement element = dictionaryGet<String, ScopeElement>(byId, dictionaryGet<TreemapNode, String>(ids, node));
				if (node.children.length > 0) {
					waiting.add(element);
					continue;
				}
				positions.add(<ScopeElement>[element, ...waiting]);
				waiting.clear();
			}
		}
		return AnimationOrder(positions, <ScopeElement>[]);
	}

	static AttentionPlace? place(TreemapLayout layout, AnimationElement element) {
		TreemapBox? t16257_p;
		if ((t16257_p = TreemapAnimation.box(layout, element)) == null) {
			return null;
		}
		ShapeBounds bounds = ShapeBounds.ofDoubleDoubleDoubleDouble(t16257_p!.x, t16257_p!.y + layout.titleHeight, t16257_p!.x + t16257_p!.width, (t16257_p!.y + layout.titleHeight) + t16257_p!.height);
		return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(bounds, bounds, null);
	}

	static AnimationTarget target(TreemapLayout layout, AnimationElement element) {
		Map<TreemapNode, String> ids = layout.animationIds;
		List<TreemapLeafDrawing> t16258_l = layout.leaves;
		int t16259_n = t16258_l.length;
		for (int t16260_i = 0; t16260_i < t16259_n; t16260_i++) {
			TreemapLeafDrawing leaf = t16258_l[t16260_i];
			{
				TreemapNode? node = null;
				if (((node = leaf.node) != null) && ((ids[node!]) == element.id)) {
					return AnimationTarget.ofStringStringStringDouble(leaf.fill, leaf.fill, null, 1.0);
				}
			}
		}
		List<TreemapSectionDrawing> t16262_l = layout.sections;
		int t16263_n = t16262_l.length;
		for (int t16264_i = 0; t16264_i < t16263_n; t16264_i++) {
			TreemapSectionDrawing section = t16262_l[t16264_i];
			{
				if ((((section != null) && (section.node != null)) && (section.label != null)) && ((ids[section.node!]) == element.id)) {
					return AnimationTarget.ofStringStringStringDouble(section.fill, section.stroke, null, 1.0);
				}
			}
		}
		return AnimationTarget();
	}

	static TreemapBox? box(TreemapLayout layout, AnimationElement element) {
		Map<TreemapNode, String> ids = layout.animationIds;
		List<TreemapLeafDrawing> t16267_l = layout.leaves;
		int t16268_n = t16267_l.length;
		for (int t16269_i = 0; t16269_i < t16268_n; t16269_i++) {
			TreemapLeafDrawing leaf = t16267_l[t16269_i];
			{
				TreemapNode? node = null;
				if (((node = leaf.node) != null) && ((ids[node!]) == element.id)) {
					return leaf.box;
				}
			}
		}
		List<TreemapSectionDrawing> t16271_l = layout.sections;
		int t16272_n = t16271_l.length;
		for (int t16273_i = 0; t16273_i < t16272_n; t16273_i++) {
			TreemapSectionDrawing section = t16271_l[t16273_i];
			{
				if ((((section != null) && (section.node != null)) && (section.label != null)) && ((ids[section.node!]) == element.id)) {
					return section.box;
				}
			}
		}
		return null;
	}

	static List<TreemapNode> walk(TreemapDocument document) {
		List<TreemapNode> walked = <TreemapNode>[];
		Stack<TreemapNode> stack_ = Stack<TreemapNode>();
		for (int i = document.nodes.length - 1; i >= 0; i--) {
			stack_.push(document.nodes[i]);
		}
		List<TreemapNode?> node = List<TreemapNode?>.filled(1, null);
		while (stack_.tryPop(node, null)) {
			walked.add(node[0]!);
			for (int i = node[0]!.children.length - 1; i >= 0; i--) {
				stack_.push(node[0]!.children[i]);
			}
		}
		return walked;
	}

	static String id(String prefix, int number) {
		return "${prefix}${number.toString()}";
	}
}
