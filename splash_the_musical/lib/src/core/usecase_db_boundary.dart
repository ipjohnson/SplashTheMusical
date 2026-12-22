// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class UsecaseDbBoundary {
	late String id;
	late UsecaseText label;
	late String type;
	late List<String> members;
	late List<String> classes;
	late List<String> styles;

	UsecaseDbBoundary(String Id, UsecaseText Label, String Type, List<String> Members, List<String> Classes, List<String> Styles) {
		this.id = Id;
		this.label = Label;
		this.type = Type;
		this.members = Members;
		this.classes = Classes;
		this.styles = Styles;
	}

	UsecaseDbBoundary._copy(UsecaseDbBoundary other) {
		this.id = other.id;
		this.label = other.label;
		this.type = other.type;
		this.members = other.members;
		this.classes = other.classes;
		this.styles = other.styles;
	}

	UsecaseDbBoundary copy() {
		return UsecaseDbBoundary._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is UsecaseDbBoundary && this.id == other.id && this.label == other.label && this.type == other.type && this.members == other.members && this.classes == other.classes && this.styles == other.styles;
	}

	@override
	int get hashCode => Object.hash(this.id, this.label, this.type, this.members, this.classes, this.styles);
}
