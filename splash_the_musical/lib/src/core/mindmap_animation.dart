// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class MindmapAnimation {

	static AnimationScope scope(MindmapDocument document) {
		List<ScopeElement> nodes = <ScopeElement>[];
		List<ScopeElement> edges = <ScopeElement>[];
		Map<String, List<ScopeBranch>> branches = <String, List<ScopeBranch>>{};
		MindmapNode? root = null;
		if ((root = document.root) != null) {
			Stack<(MindmapNode, ScopeElement?)> stack_ = Stack<(MindmapNode, ScopeElement?)>();
			stack_.push((root!, null));
			List<(MindmapNode, ScopeElement?)?> item = List<(MindmapNode, ScopeElement?)?>.filled(1, null);
			while (stack_.tryPop(item, null)) {
				(MindmapNode, ScopeElement?) t13114_t = item[0]!;
				MindmapNode? node = t13114_t.$1;
				ScopeElement? parent = t13114_t.$2;
				String id = nodes.length.toString();
				List<String?> classes = (node!.class_ == null) ? (<String?>[]) : StringSplit.splitStringCharBoolBool(node!.class_!, 32, true, false);
				ScopeElement element = ScopeElement(AnimationElement.ofStringAnimationElementKind(id, 0), node!.id, node!.label, null, null, classes.cast<String>());
				nodes.add(element);
				branches[id] = <ScopeBranch>[];
				if (parent != null) {
					ScopeElement edge = ScopeElement(AnimationElement.ofStringAnimationElementKind("edge_${parent!.element.id}_${id}", 2), null, "", parent!.sourceId, node!.id, <String>[]);
					edges.add(edge);
					(dictionaryGet<String, List<ScopeBranch>>(branches, parent!.element.id)).add(ScopeBranch(edge, element));
				}
				for (int i = node!.children.length - 1; i >= 0; i--) {
					stack_.push((node!.children[i], element));
				}
			}
		}
		return AnimationScope.graph("mindmap", <ScopeElement>[...nodes, ...edges], <String, List<String>>{}, ScopeWords("node", "edge", "node or edge"), false, branches, null, null, null);
	}
}
