// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ClassBoxLine {
	late String text;
	bool italic = false;
	bool underline = false;

	ClassBoxLine.ofStringBoolBool(String Text, bool Italic, bool Underline) {
		this.text = Text;
		this.italic = Italic;
		this.underline = Underline;
	}

	ClassBoxLine();

	ClassBoxLine._copy(ClassBoxLine other) {
		this.text = other.text;
		this.italic = other.italic;
		this.underline = other.underline;
	}

	ClassBoxLine copy() {
		return ClassBoxLine._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ClassBoxLine && this.text == other.text && this.italic == other.italic && this.underline == other.underline;
	}

	@override
	int get hashCode => Object.hash(this.text, this.italic, this.underline);
}
