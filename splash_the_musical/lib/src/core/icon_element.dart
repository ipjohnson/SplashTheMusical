// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class IconElement {
	String? name = null;
	late List<IconAttribute> attributes;
	late List<IconElement> children;
	String? text = null;

	IconElement(String? Name, List<IconAttribute> Attributes, List<IconElement> Children, String? Text) {
		this.name = Name;
		this.attributes = Attributes;
		this.children = Children;
		this.text = Text;
	}

	IconElement._copy(IconElement other) {
		this.name = other.name;
		this.attributes = other.attributes;
		this.children = other.children;
		this.text = other.text;
	}

	IconElement copy() {
		return IconElement._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is IconElement && this.name == other.name && this.attributes == other.attributes && this.children == other.children && this.text == other.text;
	}

	@override
	int get hashCode => Object.hash(this.name, this.attributes, this.children, this.text);
}
