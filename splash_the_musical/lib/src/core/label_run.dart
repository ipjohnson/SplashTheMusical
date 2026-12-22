// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class LabelRun {
	late String text;
	bool bold = false;
	bool italic = false;

	LabelRun.ofStringBoolBool(String Text, bool Bold, bool Italic) {
		this.text = Text;
		this.bold = Bold;
		this.italic = Italic;
	}

	LabelRun();

	LabelRun._copy(LabelRun other) {
		this.text = other.text;
		this.bold = other.bold;
		this.italic = other.italic;
	}

	LabelRun copy() {
		return LabelRun._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is LabelRun && this.text == other.text && this.bold == other.bold && this.italic == other.italic;
	}

	@override
	int get hashCode => Object.hash(this.text, this.bold, this.italic);
}
