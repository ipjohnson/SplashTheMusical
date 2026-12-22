// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class C4LabelSection {
	late String class_;
	late FlowchartLabelBox box;
	late FontSpec font;
	double x = 0.0;
	double y = 0.0;

	C4LabelSection(String Class, FlowchartLabelBox Box, FontSpec Font, double X, double Y) {
		this.class_ = Class;
		this.box = Box;
		this.font = Font;
		this.x = X;
		this.y = Y;
	}

	C4LabelSection._copy(C4LabelSection other) {
		this.class_ = other.class_;
		this.box = other.box;
		this.font = other.font;
		this.x = other.x;
		this.y = other.y;
	}

	C4LabelSection copy() {
		return C4LabelSection._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is C4LabelSection && this.class_ == other.class_ && this.box == other.box && this.font == other.font && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.class_, this.box, this.font, this.x, this.y);
}
