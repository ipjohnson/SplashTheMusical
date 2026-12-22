// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class BoardColumn {
	late String id;
	double x = 0.0;
	double y = 0.0;
	double width = 0.0;
	double height = 0.0;
	double cardsTop = 0.0;
	late ShapePoint count;

	BoardColumn(String Id, double X, double Y, double Width, double Height, double CardsTop, ShapePoint Count) {
		this.id = Id;
		this.x = X;
		this.y = Y;
		this.width = Width;
		this.height = Height;
		this.cardsTop = CardsTop;
		this.count = Count;
	}

	BoardColumn._copy(BoardColumn other) {
		this.id = other.id;
		this.x = other.x;
		this.y = other.y;
		this.width = other.width;
		this.height = other.height;
		this.cardsTop = other.cardsTop;
		this.count = other.count;
	}

	BoardColumn copy() {
		return BoardColumn._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is BoardColumn && this.id == other.id && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.height == other.height || (this.height.isNaN && other.height.isNaN)) && (this.cardsTop == other.cardsTop || (this.cardsTop.isNaN && other.cardsTop.isNaN)) && this.count == other.count;
	}

	@override
	int get hashCode => Object.hash(this.id, this.x, this.y, this.width, this.height, this.cardsTop, this.count);
}
