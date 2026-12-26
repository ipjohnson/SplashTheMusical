// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class BlockAnimation {

	static AnimationScope scope(BlockDocument document) {
		BlockDb db = BlockDb.from(document);
		List<ScopeElement> elements = <ScopeElement>[];
		Map<String, List<String>> children = <String, List<String>>{};
		Set<String> drawn = <String>{};
		void walk(List<BlockDbBlock> blocks, List<String>? members, int depth) {
			List<BlockDbBlock> t7163_l = blocks;
			int t7164_n = t7163_l.length;
			for (int t7165_i = 0; t7165_i < t7164_n; t7165_i++) {
				BlockDbBlock block = t7163_l[t7165_i];
				{
					String? id = null;
					BlockDbBlock? registered = null;
					if ((((id = block.id) == null) || (block.type == "group")) || (!(((registered = db.block(id!)) != null) && (!(registered!.type == "space"))))) {
						continue;
					}
					bool composite = registered!.type == "composite";
					if (drawn.add(id!)) {
						if (members != null) {
							members!.add(id!);
						}
						elements.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(id!, composite ? 1 : 0), id!, block.label ?? "", null, null, block.classes ?? (<String>[])));
					}
					List<BlockDbBlock>? inside = null;
					if ((composite && ((inside = block.children) != null)) && (depth < 64)) {
						List<List<String>?> list = List<List<String>?>.filled(1, null);
						if (!(dictionaryTryGetValue<String, List<String>>(children, id!, list, null))) {
							children[id!] = list[0] = <String>[];
						}
						walk(inside!, list[0]!, depth + 1);
					}
				}
			}
		}
		walk(db.blocks, null, 0);
		List<BlockDbBlock> t7170_l = db.edges;
		int t7171_n = t7170_l.length;
		for (int t7172_i = 0; t7172_i < t7171_n; t7172_i++) {
			BlockDbBlock edge = t7170_l[t7172_i];
			{
				if ((((((edge != null) && (edge.id != null)) && (edge.start != null)) && (edge.end != null)) && drawn.contains(edge.start!)) && drawn.contains(edge.end!)) {
					elements.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(edge.id!, 2), null, edge.label ?? "", edge.start!, edge.end!, <String>[]));
				}
			}
		}
		return AnimationScope.graph("block diagram", elements, children, null, false, null, null, null, null);
	}

	static AnimationElement drawn(BlockLayout layout, AnimationElement element, bool asNode) {
		if (element.kind == 2) {
			AnimationElement t7176_new = element.copy();
			t7176_new.id = "${layout.edgeIdPrefix}${element.id}";
			return t7176_new;
		}
		if ((element.kind == 1) && asNode) {
			AnimationElement t7177_new = element.copy();
			t7177_new.kind = 0;
			return t7177_new;
		}
		return element;
	}
}
