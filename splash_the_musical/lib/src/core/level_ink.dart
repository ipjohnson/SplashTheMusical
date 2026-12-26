// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class LevelInk {
	late String fill;
	late String stroke;
	late String text;

	LevelInk.ofStringStringString(String Fill, String Stroke, String Text) {
		this.fill = Fill;
		this.stroke = Stroke;
		this.text = Text;
	}

	LevelInk();

	LevelInk._copy(LevelInk other) {
		this.fill = other.fill;
		this.stroke = other.stroke;
		this.text = other.text;
	}

	LevelInk copy() {
		return LevelInk._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is LevelInk && this.fill == other.fill && this.stroke == other.stroke && this.text == other.text;
	}

	@override
	int get hashCode => Object.hash(this.fill, this.stroke, this.text);
}
