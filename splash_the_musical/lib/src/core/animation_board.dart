// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationBoard {
	late List<ScopeElement> columns;
	late Map<String, List<ScopeElement>> cards;

	AnimationBoard(List<ScopeElement> Columns, Map<String, List<ScopeElement>> Cards) {
		this.columns = Columns;
		this.cards = Cards;
	}

	AnimationBoard._copy(AnimationBoard other) {
		this.columns = other.columns;
		this.cards = other.cards;
	}

	AnimationBoard copy() {
		return AnimationBoard._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AnimationBoard && this.columns == other.columns && this.cards == other.cards;
	}

	@override
	int get hashCode => Object.hash(this.columns, this.cards);

	String? columnOf(String cardId) {
		for (final MapEntry(key: column, value: cards) in this.cards.entries) {
			{
				List<ScopeElement> t4749_l = cards;
				int t4750_n = t4749_l.length;
				for (int t4751_i = 0; t4751_i < t4750_n; t4751_i++) {
					ScopeElement card = t4749_l[t4751_i];
					{
						if (card.element.id == cardId) {
							return column;
						}
					}
				}
			}
		}
		return null;
	}
}
