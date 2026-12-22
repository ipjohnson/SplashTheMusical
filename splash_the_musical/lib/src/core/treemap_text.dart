// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class TreemapText {
	late String text;
	double y = 0.0;
	double fontSize = 0.0;
	String? fill = null;
	String? styleClass = null;

	TreemapText(String Text, double Y, double FontSize, String? Fill, String? StyleClass) {
		this.text = Text;
		this.y = Y;
		this.fontSize = FontSize;
		this.fill = Fill;
		this.styleClass = StyleClass;
	}

	TreemapText._copy(TreemapText other) {
		this.text = other.text;
		this.y = other.y;
		this.fontSize = other.fontSize;
		this.fill = other.fill;
		this.styleClass = other.styleClass;
	}

	TreemapText copy() {
		return TreemapText._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is TreemapText && this.text == other.text && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.fontSize == other.fontSize || (this.fontSize.isNaN && other.fontSize.isNaN)) && this.fill == other.fill && this.styleClass == other.styleClass;
	}

	@override
	int get hashCode => Object.hash(this.text, this.y, this.fontSize, this.fill, this.styleClass);
}
