// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SankeyLabelDrawing {
	late String text;
	double x = 0.0;
	double y = 0.0;
	bool anchorEnd = false;
	late SankeyBox box;

	SankeyLabelDrawing(String Text, double X, double Y, bool AnchorEnd, SankeyBox Box) {
		this.text = Text;
		this.x = X;
		this.y = Y;
		this.anchorEnd = AnchorEnd;
		this.box = Box;
	}

	SankeyLabelDrawing._copy(SankeyLabelDrawing other) {
		this.text = other.text;
		this.x = other.x;
		this.y = other.y;
		this.anchorEnd = other.anchorEnd;
		this.box = other.box;
	}

	SankeyLabelDrawing copy() {
		return SankeyLabelDrawing._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SankeyLabelDrawing && this.text == other.text && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && this.anchorEnd == other.anchorEnd && this.box == other.box;
	}

	@override
	int get hashCode => Object.hash(this.text, this.x, this.y, this.anchorEnd, this.box);
}
