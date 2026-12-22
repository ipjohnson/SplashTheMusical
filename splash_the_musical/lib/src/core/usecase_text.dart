// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class UsecaseText {
	late String text;
	bool markdown = false;

	UsecaseText(String Text, bool Markdown) {
		this.text = Text;
		this.markdown = Markdown;
	}

	UsecaseText._copy(UsecaseText other) {
		this.text = other.text;
		this.markdown = other.markdown;
	}

	UsecaseText copy() {
		return UsecaseText._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is UsecaseText && this.text == other.text && this.markdown == other.markdown;
	}

	@override
	int get hashCode => Object.hash(this.text, this.markdown);
}
