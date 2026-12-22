// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class TreeViewAnimation {
	static const String RootId = "/";

	static Map<TreeViewNode, String> ids(TreeViewDocument document) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		Map<TreeViewNode, String> ids = <TreeViewNode, String>{};
		Set<String> taken = <String>{"/"};
		Stack<(TreeViewNode, String?)> stack_ = Stack<(TreeViewNode, String?)>();
		for (int i = document.nodes.length - 1; i >= 0; i--) {
			stack_.push((document.nodes[i], null));
		}
		List<(TreeViewNode, String?)?> item = List<(TreeViewNode, String?)?>.filled(1, null);
		while (stack_.tryPop(item, null)) {
			String path = (item[0]!.$2 == null) ? item[0]!.$1.name : "${item[0]!.$2 ?? ""}/${item[0]!.$1.name}";
			String id = path;
			for (int n = 2; !taken.add(id); n++) {
				id = "${path} (${n})";
			}
			ids[item[0]!.$1] = id;
			for (int i = item[0]!.$1.children.length - 1; i >= 0; i--) {
				stack_.push((item[0]!.$1.children[i], path));
			}
		}
		return ids;
	}

	static AnimationScope scope(TreeViewDocument document) {
		Map<TreeViewNode, String> ids = TreeViewAnimation.ids(document);
		ScopeElement root = ScopeElement(AnimationElement.ofStringAnimationElementKind("/", 0), "/", "/", null, null, <String>[]);
		List<ScopeElement> elements = <ScopeElement>[root];
		Map<String, List<ScopeBranch>> branches = <String, List<ScopeBranch>>{};
		void walk(ScopeElement parent, List<TreeViewNode> children) {
			List<ScopeBranch> list = <ScopeBranch>[];
			branches[parent.element.id] = list;
			List<TreeViewNode> t15973_l = children;
			int t15974_n = t15973_l.length;
			for (int t15975_i = 0; t15975_i < t15974_n; t15975_i++) {
				TreeViewNode child = t15973_l[t15975_i];
				{
					String id = dictionaryGet<TreeViewNode, String>(ids, child);
					List<String?> classes = (child.cssClass == null) ? (<String?>[]) : StringSplit.splitStringCharArrayBoolBool(child.cssClass!, null, true, false);
					ScopeElement element = ScopeElement(AnimationElement.ofStringAnimationElementKind(id, 0), id, child.name, null, null, classes.cast<String>());
					elements.add(element);
					list.add(ScopeBranch(null, element));
					walk(element, child.children);
				}
			}
		}
		walk(root, document.nodes);
		return AnimationScope.graph("tree view", elements, <String, List<String>>{}, ScopeWords("node", "line", "node"), false, branches, null, null, null);
	}

	static AttentionPlace? place(TreeViewLayout layout, AnimationElement element) {
		List<TreeViewPart> t15976_l = layout.parts;
		int t15977_n = t15976_l.length;
		for (int t15978_i = 0; t15978_i < t15977_n; t15978_i++) {
			TreeViewPart part_ = t15976_l[t15978_i];
			{
				TreeViewRow? row = null;
				if (((row = part_ is TreeViewRow ? part_ as TreeViewRow : null) != null) && (row!.owner == element.id)) {
					TreeViewBox box = row!.drawn ?? row!.box;
					ShapeBounds bounds = ShapeBounds.ofDoubleDoubleDoubleDouble(box.x, box.y, box.x + box.width, box.y + box.height);
					return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(bounds, bounds, null);
				}
			}
		}
		return null;
	}
}
