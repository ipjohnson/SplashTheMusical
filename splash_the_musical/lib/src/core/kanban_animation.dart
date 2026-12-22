// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class KanbanAnimation {

	static AnimationScope scope(KanbanDocument document) {
		List<KanbanDataNode> nodes;
		try {
			nodes = KanbanData.from(document).nodes;
		} catch (t12912_e) {
			if (t12912_e is MermaidParseException) {
				return AnimationScope.none("kanban");
			} else {
				rethrow;
			}
		}
		Set<String> seen = <String>{};
		List<ScopeElement> elements = <ScopeElement>[];
		List<ScopeElement> columns = <ScopeElement>[];
		Map<String, List<ScopeElement>> cards = <String, List<ScopeElement>>{};
		List<ScopeElement>? stack_ = null;
		List<KanbanDataNode> t12913_l = nodes;
		int t12914_n = t12913_l.length;
		for (int t12915_i = 0; t12915_i < t12914_n; t12915_i++) {
			KanbanDataNode node = t12913_l[t12915_i];
			{
				if (node.isGroup) {
					stack_ = null;
				}
				if (!seen.add(node.id)) {
					continue;
				}
				if (node.isGroup) {
					ScopeElement column = ScopeElement(AnimationElement.ofStringAnimationElementKind(node.id, 1), node.id, node.label, null, null, <String>[]);
					elements.add(column);
					columns.add(column);
					cards[node.id] = stack_ = <ScopeElement>[];
					continue;
				}
				List<String?> classes = (node.cssClasses == null) ? (<String?>[]) : StringSplit.splitStringCharBoolBool(node.cssClasses!, 32, true, false);
				ScopeElement card = ScopeElement(AnimationElement.ofStringAnimationElementKind(node.id, 0), node.id, node.label, null, null, classes.cast<String>());
				elements.add(card);
				if (stack_ != null) {
					stack_!.add(card);
				}
			}
		}
		ScopeElement? busiest = null;
		int most = 0;
		List<ScopeElement> t12916_l = columns;
		int t12917_n = t12916_l.length;
		for (int t12918_i = 0; t12918_i < t12917_n; t12918_i++) {
			ScopeElement column = t12916_l[t12918_i];
			{
				int count = (dictionaryGet<String, List<ScopeElement>>(cards, column.element.id)).length;
				if ((busiest == null) || (count > most)) {
					busiest = column;
					most = count;
				}
			}
		}
		return AnimationScope.graph("kanban board", elements, <String, List<String>>{}, ScopeWords("card", "link", "card or column"), false, null, AnimationBoard(columns, cards), (busiest == null) ? (<ScopeElement>[]) : (<ScopeElement>[busiest!]), null);
	}

	static AnimationOrder order(AnimationScope scope) {
		List<List<ScopeElement>> positions = <List<ScopeElement>>[];
		AnimationBoard? board = null;
		if ((board = scope.board) == null) {
			return AnimationOrder(<List<ScopeElement>>[], <ScopeElement>[]);
		}
		List<ScopeElement> t12920_l = board!.columns;
		int t12921_n = t12920_l.length;
		for (int t12922_i = 0; t12922_i < t12921_n; t12922_i++) {
			ScopeElement column = t12920_l[t12922_i];
			{
				List<ScopeElement> cards = dictionaryGet<String, List<ScopeElement>>(board!.cards, column.element.id);
				positions.add((cards.length > 0) ? (<ScopeElement>[column, cards[0]]) : (<ScopeElement>[column]));
				for (int i = 1; i < cards.length; i++) {
					positions.add(<ScopeElement>[cards[i]]);
				}
			}
		}
		return AnimationOrder(<List<ScopeElement>>[...positions], <ScopeElement>[]);
	}

	static PointPick? point(AnimationScope scope) {
		ScopeElement t12924_p;
		List<ScopeElement> t12923_p;
		return (((t12923_p = scope.biggest) != null) && ((t12923_p.length == 1) && ((identical(t12924_p = t12923_p[0], t12924_p)) || true))) ? PointPick.of(<ScopeElement>[t12924_p]) : null;
	}

	static AttentionPlace? place(KanbanLayout layout, AnimationElement element) {
		if (element.kind == 1) {
			KanbanSectionDrawing? section = null;
			return ((section = KanbanAnimation.sectionWithId(layout, element.id)) != null) ? (AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(ShapeBounds.ofDoubleDoubleDoubleDouble(section!.x, section!.y, section!.x + section!.width, section!.y + section!.height), ShapeBounds.ofDoubleDoubleDoubleDouble(section!.x, section!.y, section!.x + section!.width, layout.cardsTop), null)) : null;
		}
		KanbanCardDrawing? card = null;
		List<KanbanCardDrawing> t12926_l = layout.cards;
		int t12927_n = t12926_l.length;
		for (int t12928_i = 0; t12928_i < t12927_n; t12928_i++) {
			KanbanCardDrawing drawn = t12926_l[t12928_i];
			{
				if (drawn.id == element.id) {
					card = drawn;
					break;
				}
			}
		}
		if (card == null) {
			return null;
		}
		ShapeBounds box = ShapeBounds.ofDoubleDoubleDoubleDouble(card!.x - (card!.width / 2.0), card!.y - (card!.height / 2.0), card!.x + (card!.width / 2.0), card!.y + (card!.height / 2.0));
		return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(box, box, null);
	}

	static KanbanSectionDrawing? sectionWithId(KanbanLayout layout, String id) {
		List<KanbanSectionDrawing> t12929_l = layout.sections;
		int t12930_n = t12929_l.length;
		for (int t12931_i = 0; t12931_i < t12930_n; t12931_i++) {
			KanbanSectionDrawing section = t12929_l[t12931_i];
			{
				if (section.id == id) {
					return section;
				}
			}
		}
		return null;
	}

	static BoardGeometry board(KanbanLayout layout) {
		List<BoardColumn> columns = <BoardColumn>[];
		Set<String> seen = <String>{};
		List<KanbanSectionDrawing> t12932_l = layout.sections;
		int t12933_n = t12932_l.length;
		for (int t12934_i = 0; t12934_i < t12933_n; t12934_i++) {
			KanbanSectionDrawing section = t12932_l[t12934_i];
			{
				if (seen.add(section.id)) {
					KanbanLabel title = section.label;
					ShapePoint count = ShapePoint.ofDoubleDouble((section.x + section.width) - 18.0, title.box.hasText ? (title.y + (title.box.height / 2.0)) : (section.y + 14.0));
					columns.add(BoardColumn(section.id, section.x, section.y, section.width, section.height, layout.cardsTop, count));
				}
			}
		}
		Map<String, BoardCard> cards = <String, BoardCard>{};
		Map<String, List<String>> stacks = <String, List<String>>{};
		List<BoardColumn> t12935_l = columns;
		int t12936_n = t12935_l.length;
		for (int t12937_i = 0; t12937_i < t12936_n; t12937_i++) {
			BoardColumn column = t12935_l[t12937_i];
			{
				dictionaryAdd(stacks, column.id, <String>[]);
			}
		}
		List<KanbanCardDrawing> t12938_l = layout.cards;
		int t12939_n = t12938_l.length;
		for (int t12940_i = 0; t12940_i < t12939_n; t12940_i++) {
			KanbanCardDrawing card = t12938_l[t12940_i];
			{
				List<List<String>?> stack_ = List<List<String>?>.filled(1, null);
				if ((dictionaryTryGetValue<String, List<String>>(stacks, card.column, stack_, null)) && dictionaryTryAdd(cards, card.id, BoardCard(card.x, card.y, card.stack_))) {
					stack_[0]!.add(card.id);
				}
			}
		}
		double extra = layout.titleExtra;
		SvgViewBox? t12941_p;
		double bottom = ((t12941_p = layout.viewBox) != null) ? (t12941_p!.y + t12941_p!.height) : 0.0;
		Map<String, List<String>> stackLists = <String, List<String>>{};
		for (final MapEntry(key: id, value: stack_) in stacks.entries) {
			{
				dictionaryAdd(stackLists, id, stack_);
			}
		}
		return BoardGeometry(columns, cards, stackLists, 5.0, (double stack_) => KanbanLayoutStep.columnHeight(stack_, extra), bottom, layout.padding);
	}
}
