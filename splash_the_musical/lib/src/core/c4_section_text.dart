// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class C4SectionText {
	late String class_;
	late String text;
	late FontSpec font;

	C4SectionText(String Class, String Text, FontSpec Font) {
		this.class_ = Class;
		this.text = Text;
		this.font = Font;
	}

	C4SectionText._copy(C4SectionText other) {
		this.class_ = other.class_;
		this.text = other.text;
		this.font = other.font;
	}

	C4SectionText copy() {
		return C4SectionText._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is C4SectionText && this.class_ == other.class_ && this.text == other.text && this.font == other.font;
	}

	@override
	int get hashCode => Object.hash(this.class_, this.text, this.font);
}
