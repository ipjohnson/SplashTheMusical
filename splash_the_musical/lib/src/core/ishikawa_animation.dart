// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class IshikawaAnimation {

	static ScopeWords get words {
		return ScopeWords("cause", "bone", "effect or cause");
	}

	static Map<IshikawaNode, String> idsIshikawaDocument(IshikawaDocument document) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		IshikawaNode? root = null;
		return ((root = document.root) != null) ? IshikawaAnimation.idsIshikawaNode(root!) : (<IshikawaNode, String>{});
	}

	static Map<IshikawaNode, String> idsIshikawaNode(IshikawaNode root) {
		Map<IshikawaNode, String> ids = <IshikawaNode, String>{};
		Set<String> taken = <String>{};
		String take(String path) {
			String id = path;
			for (int n = 2; !taken.add(id); n++) {
				id = "${path} (${n})";
			}
			return id;
		}
		ids[root] = take(root.text);
		Stack<(IshikawaNode, String?)> stack_ = Stack<(IshikawaNode, String?)>();
		for (int i = root.children.length - 1; i >= 0; i--) {
			stack_.push((root.children[i], null));
		}
		List<(IshikawaNode, String?)?> item = List<(IshikawaNode, String?)?>.filled(1, null);
		while (stack_.tryPop(item, null)) {
			String path = (item[0]!.$2 == null) ? item[0]!.$1.text : "${item[0]!.$2 ?? ""}/${item[0]!.$1.text}";
			ids[item[0]!.$1] = take(path);
			for (int i = item[0]!.$1.children.length - 1; i >= 0; i--) {
				stack_.push((item[0]!.$1.children[i], path));
			}
		}
		return ids;
	}

	static AnimationScope scope(IshikawaDocument document) {
		Map<IshikawaNode, String> ids = IshikawaAnimation.idsIshikawaDocument(document);
		ScopeElement elementFn(IshikawaNode node) => ScopeElement(AnimationElement.ofStringAnimationElementKind(dictionaryGet<IshikawaNode, String>(ids, node), 0), dictionaryGet<IshikawaNode, String>(ids, node), node.text, null, null, <String>[]);
		List<ScopeElement> elements = <ScopeElement>[];
		Map<String, List<ScopeBranch>> branches = <String, List<ScopeBranch>>{};
		void walk(ScopeElement parent, List<IshikawaNode> children) {
			List<ScopeBranch> list = <ScopeBranch>[];
			branches[parent.element.id] = list;
			List<IshikawaNode> t12392_l = children;
			int t12393_n = t12392_l.length;
			for (int t12394_i = 0; t12394_i < t12393_n; t12394_i++) {
				IshikawaNode child = t12392_l[t12394_i];
				{
					ScopeElement element = elementFn(child);
					elements.add(element);
					list.add(ScopeBranch(null, element));
					walk(element, child.children);
				}
			}
		}
		IshikawaNode? root = null;
		if ((root = document.root) != null) {
			ScopeElement effect = elementFn(root!);
			elements.add(effect);
			walk(effect, root!.children);
		}
		return AnimationScope.graph("Ishikawa diagram", elements, <String, List<String>>{}, IshikawaAnimation.words, false, branches, null, null, null);
	}

	static AnimationOrder order(AnimationScope scope, String? from) {
		ScopeElement? named = null;
		ScopeElement? start = (((from != null) && ((named = scope.find(from!)) != null)) && (named!.element.kind == 0)) ? named! : IshikawaAnimation.firstNode(scope);
		if (start == null) {
			return AnimationOrder(<List<ScopeElement>>[], <ScopeElement>[]);
		}
		List<List<ScopeElement>> positions = <List<ScopeElement>>[(<ScopeElement?>[start!]).cast<ScopeElement>()];
		List<List<ScopeBranch>?> causes = List<List<ScopeBranch>?>.filled(1, null);
		if (dictionaryTryGetValue<String, List<ScopeBranch>>(scope.branches, start!.element.id, causes, null)) {
			List<ScopeBranch> t12397_l = causes[0]!;
			int t12398_n = t12397_l.length;
			for (int t12399_i = 0; t12399_i < t12398_n; t12399_i++) {
				ScopeBranch cause = t12397_l[t12399_i];
				{
					List<ScopeElement> position = <ScopeElement>[cause.child];
					List<List<ScopeElement>> t12400_l = scope.levels(cause.child, null);
					int t12401_n = t12400_l.length;
					for (int t12402_i = 0; t12402_i < t12401_n; t12402_i++) {
						List<ScopeElement> level = t12400_l[t12402_i];
						{
							listAddRange(position, level);
						}
					}
					positions.add(position);
				}
			}
		}
		return AnimationOrder(positions, <ScopeElement>[]);
	}

	static AttentionPlace? place(IshikawaLayout layout, AnimationElement element) {
		IshikawaDrawing? drawing = null;
		if ((drawing = layout.drawing) == null) {
			return null;
		}
		if (layout.idOf(drawing!.head.node) == element.id) {
			ShapeBounds head = IshikawaAnimation.bounds(drawing!.head.box);
			return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(head, head, null);
		}
		List<IshikawaPair> t12404_l = drawing!.pairs;
		int t12405_n = t12404_l.length;
		for (int t12406_i = 0; t12406_i < t12405_n; t12406_i++) {
			IshikawaPair pair = t12404_l[t12406_i];
			{
				List<IshikawaBranch> t12407_l = pair.branches;
				int t12408_n = t12407_l.length;
				for (int t12409_i = 0; t12409_i < t12408_n; t12409_i++) {
					IshikawaBranch branch = t12407_l[t12409_i];
					{
						if (layout.idOf(branch.node) == element.id) {
							return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(IshikawaAnimation.bounds(branch.extent), IshikawaAnimation.bounds(branch.labelBox), null);
						}
						List<IshikawaBone> t12410_l = branch.bones;
						int t12411_n = t12410_l.length;
						for (int t12412_i = 0; t12412_i < t12411_n; t12412_i++) {
							IshikawaBone bone = t12410_l[t12412_i];
							{
								if (layout.idOf(bone.node) == element.id) {
									return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(IshikawaAnimation.bounds(bone.extent), IshikawaAnimation.bounds(bone.label.box), null);
								}
							}
						}
					}
				}
			}
		}
		return null;
	}

	static ShapeBounds bounds(IshikawaBox box) {
		return ShapeBounds.ofDoubleDoubleDoubleDouble(box.x, box.y, box.right, box.bottom);
	}

	static ScopeElement? firstNode(AnimationScope scope) {
		List<ScopeElement> t12413_l = scope.elements;
		int t12414_n = t12413_l.length;
		for (int t12415_i = 0; t12415_i < t12414_n; t12415_i++) {
			ScopeElement element = t12413_l[t12415_i];
			{
				if (element.element.kind == 0) {
					return element;
				}
			}
		}
		return null;
	}
}
