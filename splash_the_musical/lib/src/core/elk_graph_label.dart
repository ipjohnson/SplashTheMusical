// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ElkGraphLabel {
	late String text;
	double width = 0.0;
	double height = 0.0;
	late List<(String, String)> layoutOptions;
	String? terminal = null;

	ElkGraphLabel(String Text, double Width, double Height, List<(String, String)> LayoutOptions, String? Terminal) {
		this.text = Text;
		this.width = Width;
		this.height = Height;
		this.layoutOptions = LayoutOptions;
		this.terminal = Terminal;
	}

	ElkGraphLabel._copy(ElkGraphLabel other) {
		this.text = other.text;
		this.width = other.width;
		this.height = other.height;
		this.layoutOptions = other.layoutOptions;
		this.terminal = other.terminal;
	}

	ElkGraphLabel copy() {
		return ElkGraphLabel._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ElkGraphLabel && this.text == other.text && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.height == other.height || (this.height.isNaN && other.height.isNaN)) && this.layoutOptions == other.layoutOptions && this.terminal == other.terminal;
	}

	@override
	int get hashCode => Object.hash(this.text, this.width, this.height, this.layoutOptions, this.terminal);
}
