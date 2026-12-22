// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class UsecaseDbActor {
	late String id;
	late UsecaseText label;
	late String type;
	String? icon = null;
	bool business = false;
	String? stereotype = null;
	String? parentId = null;
	late List<String> classes;
	late List<String> styles;

	UsecaseDbActor(String Id, UsecaseText Label, String Type, String? Icon, bool Business, String? Stereotype, String? ParentId, List<String> Classes, List<String> Styles) {
		this.id = Id;
		this.label = Label;
		this.type = Type;
		this.icon = Icon;
		this.business = Business;
		this.stereotype = Stereotype;
		this.parentId = ParentId;
		this.classes = Classes;
		this.styles = Styles;
	}

	UsecaseDbActor._copy(UsecaseDbActor other) {
		this.id = other.id;
		this.label = other.label;
		this.type = other.type;
		this.icon = other.icon;
		this.business = other.business;
		this.stereotype = other.stereotype;
		this.parentId = other.parentId;
		this.classes = other.classes;
		this.styles = other.styles;
	}

	UsecaseDbActor copy() {
		return UsecaseDbActor._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is UsecaseDbActor && this.id == other.id && this.label == other.label && this.type == other.type && this.icon == other.icon && this.business == other.business && this.stereotype == other.stereotype && this.parentId == other.parentId && this.classes == other.classes && this.styles == other.styles;
	}

	@override
	int get hashCode => Object.hash(this.id, this.label, this.type, this.icon, this.business, this.stereotype, this.parentId, this.classes, this.styles);
}
