// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class KanbanAnimation {

	static AnimationScope scope(KanbanDocument document) {
		List<KanbanDataNode> nodes;
		try {
			nodes = KanbanData.from(document).nodes;
		} catch (t12804_e) {
			if (t12804_e is MermaidParseException) {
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
		List<KanbanDataNode> t12805_l = nodes;
		int t12806_n = t12805_l.length;
		for (int t12807_i = 0; t12807_i < t12806_n; t12807_i++) {
			KanbanDataNode node = t12805_l[t12807_i];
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
		List<ScopeElement> t12808_l = columns;
		int t12809_n = t12808_l.length;
		for (int t12810_i = 0; t12810_i < t12809_n; t12810_i++) {
			ScopeElement column = t12808_l[t12810_i];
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
		List<ScopeElement> t12812_l = board!.columns;
		int t12813_n = t12812_l.length;
		for (int t12814_i = 0; t12814_i < t12813_n; t12814_i++) {
			ScopeElement column = t12812_l[t12814_i];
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
		ScopeElement t12816_p;
		List<ScopeElement> t12815_p;
		return (((t12815_p = scope.biggest) != null) && ((t12815_p.length == 1) && ((identical(t12816_p = t12815_p[0], t12816_p)) || true))) ? PointPick.of(<ScopeElement>[t12816_p]) : null;
	}

	static AttentionPlace? place(KanbanLayout layout, AnimationElement element) {
		if (element.kind == 1) {
			KanbanSectionDrawing? section = null;
			return ((section = KanbanAnimation.sectionWithId(layout, element.id)) != null) ? (AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(ShapeBounds.ofDoubleDoubleDoubleDouble(section!.x, section!.y, section!.x + section!.width, section!.y + section!.height), ShapeBounds.ofDoubleDoubleDoubleDouble(section!.x, section!.y, section!.x + section!.width, layout.cardsTop), null)) : null;
		}
		KanbanCardDrawing? card = null;
		List<KanbanCardDrawing> t12818_l = layout.cards;
		int t12819_n = t12818_l.length;
		for (int t12820_i = 0; t12820_i < t12819_n; t12820_i++) {
			KanbanCardDrawing drawn = t12818_l[t12820_i];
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
		List<KanbanSectionDrawing> t12821_l = layout.sections;
		int t12822_n = t12821_l.length;
		for (int t12823_i = 0; t12823_i < t12822_n; t12823_i++) {
			KanbanSectionDrawing section = t12821_l[t12823_i];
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
		List<KanbanSectionDrawing> t12824_l = layout.sections;
		int t12825_n = t12824_l.length;
		for (int t12826_i = 0; t12826_i < t12825_n; t12826_i++) {
			KanbanSectionDrawing section = t12824_l[t12826_i];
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
		List<BoardColumn> t12827_l = columns;
		int t12828_n = t12827_l.length;
		for (int t12829_i = 0; t12829_i < t12828_n; t12829_i++) {
			BoardColumn column = t12827_l[t12829_i];
			{
				dictionaryAdd(stacks, column.id, <String>[]);
			}
		}
		List<KanbanCardDrawing> t12830_l = layout.cards;
		int t12831_n = t12830_l.length;
		for (int t12832_i = 0; t12832_i < t12831_n; t12832_i++) {
			KanbanCardDrawing card = t12830_l[t12832_i];
			{
				List<List<String>?> stack_ = List<List<String>?>.filled(1, null);
				if ((dictionaryTryGetValue<String, List<String>>(stacks, card.column, stack_, null)) && dictionaryTryAdd(cards, card.id, BoardCard(card.x, card.y, card.stack_))) {
					stack_[0]!.add(card.id);
				}
			}
		}
		double extra = layout.titleExtra;
		SvgViewBox? t12833_p;
		double bottom = ((t12833_p = layout.viewBox) != null) ? (t12833_p!.y + t12833_p!.height) : 0.0;
		Map<String, List<String>> stackLists = <String, List<String>>{};
		for (final MapEntry(key: id, value: stack_) in stacks.entries) {
			{
				dictionaryAdd(stackLists, id, stack_);
			}
		}
		return BoardGeometry(columns, cards, stackLists, 5.0, (double stack_) => KanbanLayoutStep.columnHeight(stack_, extra), bottom, layout.padding);
	}
}
