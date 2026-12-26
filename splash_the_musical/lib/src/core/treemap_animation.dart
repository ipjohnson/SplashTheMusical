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
		List<TreemapNode> t16402_l = TreemapAnimation.walk(document);
		int t16403_n = t16402_l.length;
		for (int t16404_i = 0; t16404_i < t16403_n; t16404_i++) {
			TreemapNode node = t16402_l[t16404_i];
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
			List<(ScopeElement, double)> t16405_l = values;
			int t16406_n = t16405_l.length;
			for (int t16407_i = 0; t16407_i < t16406_n; t16407_i++) {
				(ScopeElement, double) t16408_e = t16405_l[t16407_i];
				ScopeElement tile = t16408_e.$1;
				double tileValue = t16408_e.$2;
				{
					if ((value != null) && (tileValue == value!)) {
						valued.add(tile!);
					}
				}
			}
			return valued;
		}
		List<TreemapNode> t16409_l = TreemapAnimation.walk(document);
		int t16410_n = t16409_l.length;
		for (int t16411_i = 0; t16411_i < t16410_n; t16411_i++) {
			TreemapNode node = t16409_l[t16411_i];
			{
				bool section = node.children.length > 0;
				String? cls = null;
				ScopeElement element = ScopeElement(AnimationElement.ofStringAnimationElementKind(dictionaryGet<TreemapNode, String>(ids, node), section ? 1 : 0), null, StringTrim.trimString(node.name), null, null, ((cls = node.className) != null) ? (<String>[cls!]) : (<String>[]));
				elements.add((section ? "section:" : "tile:", element));
				double? t16413_p = null;
				if (((!section) && ((t16413_p = node.value) != null)) && t16413_p!.isFinite) {
					values.add((element, t16413_p!));
				}
			}
		}
		double? lowest = null;
		double? biggest = null;
		List<(ScopeElement, double)> t16414_l = values;
		int t16415_n = t16414_l.length;
		for (int t16416_i = 0; t16416_i < t16415_n; t16416_i++) {
			(ScopeElement, double) t16417_e = t16414_l[t16416_i];
			double tileValue = t16417_e.$2;
			{
				double? t16418_p;
				lowest = (((t16418_p = lowest) != null) && (t16418_p! <= tileValue)) ? t16418_p! : tileValue;
				double? t16419_p;
				biggest = (((t16419_p = biggest) != null) && (t16419_p! >= tileValue)) ? t16419_p! : tileValue;
			}
		}
		return AnimationScope.numberedStringStringStringIEnumerableBoolAnimationPlanIReadOnlyListIReadOnlyListIReadOnlyListIReadOnlyDictionaryBoolIReadOnlyList("treemap", "tile", "write a tile's or a section's name, tile:<n>, section:<n>, a range such as tile:1..tile:3, nodes, or the highlight biggest or lowest", elements, false, null, valuedFn(lowest), valuedFn(biggest), null, null, false, null);
	}

	static AnimationOrder order(TreemapDocument document, AnimationScope scope) {
		Map<TreemapNode, String> ids = TreemapAnimation.ids(document);
		Map<String, ScopeElement> byId = <String, ScopeElement>{};
		List<ScopeElement> t16420_l = scope.elements;
		int t16421_n = t16420_l.length;
		for (int t16422_i = 0; t16422_i < t16421_n; t16422_i++) {
			ScopeElement element = t16420_l[t16422_i];
			{
				dictionaryAdd(byId, element.element.id, element);
			}
		}
		List<List<ScopeElement>> positions = <List<ScopeElement>>[];
		List<ScopeElement> waiting = <ScopeElement>[];
		List<TreemapNode> t16423_l = TreemapAnimation.walk(document);
		int t16424_n = t16423_l.length;
		for (int t16425_i = 0; t16425_i < t16424_n; t16425_i++) {
			TreemapNode node = t16423_l[t16425_i];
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
		TreemapBox? t16426_p;
		if ((t16426_p = TreemapAnimation.box(layout, element)) == null) {
			return null;
		}
		ShapeBounds bounds = ShapeBounds.ofDoubleDoubleDoubleDouble(t16426_p!.x, t16426_p!.y + layout.titleHeight, t16426_p!.x + t16426_p!.width, (t16426_p!.y + layout.titleHeight) + t16426_p!.height);
		return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(bounds, bounds, null);
	}

	static AnimationTarget target(TreemapLayout layout, AnimationElement element) {
		Map<TreemapNode, String> ids = layout.animationIds;
		List<TreemapLeafDrawing> t16427_l = layout.leaves;
		int t16428_n = t16427_l.length;
		for (int t16429_i = 0; t16429_i < t16428_n; t16429_i++) {
			TreemapLeafDrawing leaf = t16427_l[t16429_i];
			{
				TreemapNode? node = null;
				if (((node = leaf.node) != null) && ((ids[node!]) == element.id)) {
					return AnimationTarget.ofStringStringStringDouble(leaf.fill, leaf.fill, null, 1.0);
				}
			}
		}
		List<TreemapSectionDrawing> t16431_l = layout.sections;
		int t16432_n = t16431_l.length;
		for (int t16433_i = 0; t16433_i < t16432_n; t16433_i++) {
			TreemapSectionDrawing section = t16431_l[t16433_i];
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
		List<TreemapLeafDrawing> t16436_l = layout.leaves;
		int t16437_n = t16436_l.length;
		for (int t16438_i = 0; t16438_i < t16437_n; t16438_i++) {
			TreemapLeafDrawing leaf = t16436_l[t16438_i];
			{
				TreemapNode? node = null;
				if (((node = leaf.node) != null) && ((ids[node!]) == element.id)) {
					return leaf.box;
				}
			}
		}
		List<TreemapSectionDrawing> t16440_l = layout.sections;
		int t16441_n = t16440_l.length;
		for (int t16442_i = 0; t16442_i < t16441_n; t16442_i++) {
			TreemapSectionDrawing section = t16440_l[t16442_i];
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
