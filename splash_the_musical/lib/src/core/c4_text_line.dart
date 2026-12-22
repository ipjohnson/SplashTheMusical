// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class C4TextLine {
	late String text;
	double x = 0.0;
	double y = 0.0;
	double dy = 0.0;
	late FontSpec font;
	late String fill;
	bool italic = false;

	C4TextLine(String Text, double X, double Y, double Dy, FontSpec Font, String Fill, bool Italic) {
		this.text = Text;
		this.x = X;
		this.y = Y;
		this.dy = Dy;
		this.font = Font;
		this.fill = Fill;
		this.italic = Italic;
	}

	C4TextLine._copy(C4TextLine other) {
		this.text = other.text;
		this.x = other.x;
		this.y = other.y;
		this.dy = other.dy;
		this.font = other.font;
		this.fill = other.fill;
		this.italic = other.italic;
	}

	C4TextLine copy() {
		return C4TextLine._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is C4TextLine && this.text == other.text && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.dy == other.dy || (this.dy.isNaN && other.dy.isNaN)) && this.font == other.font && this.fill == other.fill && this.italic == other.italic;
	}

	@override
	int get hashCode => Object.hash(this.text, this.x, this.y, this.dy, this.font, this.fill, this.italic);
}
