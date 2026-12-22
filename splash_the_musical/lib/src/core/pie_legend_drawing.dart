// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class PieLegendDrawing {
	late String label;
	late String text;
	String? color = null;
	late String transform;
	late PieBox box;
	int? slice = null;

	PieLegendDrawing(String Label, String Text, String? Color, String Transform, PieBox Box) {
		this.label = Label;
		this.text = Text;
		this.color = Color;
		this.transform = Transform;
		this.box = Box;
	}

	PieLegendDrawing._copy(PieLegendDrawing other) {
		this.label = other.label;
		this.text = other.text;
		this.color = other.color;
		this.transform = other.transform;
		this.box = other.box;
		this.slice = other.slice;
	}

	PieLegendDrawing copy() {
		return PieLegendDrawing._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is PieLegendDrawing && this.label == other.label && this.text == other.text && this.color == other.color && this.transform == other.transform && this.box == other.box && this.slice == other.slice;
	}

	@override
	int get hashCode => Object.hash(this.label, this.text, this.color, this.transform, this.box, this.slice);
}
