// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartTitle {
	late String text;
	double x = 0.0;
	double y = 0.0;
	late String class_;

	FlowchartTitle(String Text, double X, double Y, String Class) {
		this.text = Text;
		this.x = X;
		this.y = Y;
		this.class_ = Class;
	}

	FlowchartTitle._copy(FlowchartTitle other) {
		this.text = other.text;
		this.x = other.x;
		this.y = other.y;
		this.class_ = other.class_;
	}

	FlowchartTitle copy() {
		return FlowchartTitle._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is FlowchartTitle && this.text == other.text && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && this.class_ == other.class_;
	}

	@override
	int get hashCode => Object.hash(this.text, this.x, this.y, this.class_);
}
