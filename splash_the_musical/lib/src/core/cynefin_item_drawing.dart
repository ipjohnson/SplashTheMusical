// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class CynefinItemDrawing {
	int domain = 0;
	late String text;
	double x = 0.0;
	double y = 0.0;
	double width = 0.0;
	String? fill = null;
	bool overflow = false;
	String owner = "";

	CynefinItemDrawing(int Domain, String Text, double X, double Y, double Width, String? Fill, bool Overflow) {
		this.domain = Domain;
		this.text = Text;
		this.x = X;
		this.y = Y;
		this.width = Width;
		this.fill = Fill;
		this.overflow = Overflow;
	}

	CynefinItemDrawing._copy(CynefinItemDrawing other) {
		this.domain = other.domain;
		this.text = other.text;
		this.x = other.x;
		this.y = other.y;
		this.width = other.width;
		this.fill = other.fill;
		this.overflow = other.overflow;
		this.owner = other.owner;
	}

	CynefinItemDrawing copy() {
		return CynefinItemDrawing._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is CynefinItemDrawing && this.domain == other.domain && this.text == other.text && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && this.fill == other.fill && this.overflow == other.overflow && this.owner == other.owner;
	}

	@override
	int get hashCode => Object.hash(this.domain, this.text, this.x, this.y, this.width, this.fill, this.overflow, this.owner);
}
