// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class BoardGeometry {
	late List<BoardColumn> columns;
	late Map<String, BoardCard> cards;
	late Map<String, List<String>> stacks;
	double gap = 0.0;
	late double Function(double) heightOf;
	double viewBottom = 0.0;
	double padding = 0.0;

	BoardGeometry(List<BoardColumn> Columns, Map<String, BoardCard> Cards, Map<String, List<String>> Stacks, double Gap, double Function(double) HeightOf, double ViewBottom, double Padding) {
		this.columns = Columns;
		this.cards = Cards;
		this.stacks = Stacks;
		this.gap = Gap;
		this.heightOf = HeightOf;
		this.viewBottom = ViewBottom;
		this.padding = Padding;
	}

	BoardGeometry._copy(BoardGeometry other) {
		this.columns = other.columns;
		this.cards = other.cards;
		this.stacks = other.stacks;
		this.gap = other.gap;
		this.heightOf = other.heightOf;
		this.viewBottom = other.viewBottom;
		this.padding = other.padding;
	}

	BoardGeometry copy() {
		return BoardGeometry._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is BoardGeometry && this.columns == other.columns && this.cards == other.cards && this.stacks == other.stacks && (this.gap == other.gap || (this.gap.isNaN && other.gap.isNaN)) && this.heightOf == other.heightOf && (this.viewBottom == other.viewBottom || (this.viewBottom.isNaN && other.viewBottom.isNaN)) && (this.padding == other.padding || (this.padding.isNaN && other.padding.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.columns, this.cards, this.stacks, this.gap, this.heightOf, this.viewBottom, this.padding);
}
