// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class QuadrantDbPoint {
	late String text;
	late String className;
	late String x;
	late String y;
	late QuadrantStyles styles;

	QuadrantDbPoint(String Text, String ClassName, String X, String Y, QuadrantStyles Styles) {
		this.text = Text;
		this.className = ClassName;
		this.x = X;
		this.y = Y;
		this.styles = Styles;
	}

	QuadrantDbPoint._copy(QuadrantDbPoint other) {
		this.text = other.text;
		this.className = other.className;
		this.x = other.x;
		this.y = other.y;
		this.styles = other.styles;
	}

	QuadrantDbPoint copy() {
		return QuadrantDbPoint._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is QuadrantDbPoint && this.text == other.text && this.className == other.className && this.x == other.x && this.y == other.y && this.styles == other.styles;
	}

	@override
	int get hashCode => Object.hash(this.text, this.className, this.x, this.y, this.styles);
}
