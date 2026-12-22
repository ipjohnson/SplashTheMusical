// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SwimlaneNodeBounds {
	late String id;
	double cx = 0.0;
	double cy = 0.0;
	late SwimlaneRect rect;

	SwimlaneNodeBounds(String Id, double Cx, double Cy, SwimlaneRect Rect) {
		this.id = Id;
		this.cx = Cx;
		this.cy = Cy;
		this.rect = Rect;
	}

	SwimlaneNodeBounds._copy(SwimlaneNodeBounds other) {
		this.id = other.id;
		this.cx = other.cx;
		this.cy = other.cy;
		this.rect = other.rect;
	}

	SwimlaneNodeBounds copy() {
		return SwimlaneNodeBounds._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SwimlaneNodeBounds && this.id == other.id && (this.cx == other.cx || (this.cx.isNaN && other.cx.isNaN)) && (this.cy == other.cy || (this.cy.isNaN && other.cy.isNaN)) && this.rect == other.rect;
	}

	@override
	int get hashCode => Object.hash(this.id, this.cx, this.cy, this.rect);
}
