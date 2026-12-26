// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class DiagramCrumb {
	late String text;
	late String focus;
	int page = 0;

	DiagramCrumb(String Text, String Focus, int Page) {
		this.text = Text;
		this.focus = Focus;
		this.page = Page;
	}

	DiagramCrumb._copy(DiagramCrumb other) {
		this.text = other.text;
		this.focus = other.focus;
		this.page = other.page;
	}

	DiagramCrumb copy() {
		return DiagramCrumb._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is DiagramCrumb && this.text == other.text && this.focus == other.focus && this.page == other.page;
	}

	@override
	int get hashCode => Object.hash(this.text, this.focus, this.page);
}
