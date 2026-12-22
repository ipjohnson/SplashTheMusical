// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class MarkerElement {
	late String tag;
	late List<MarkerAttribute> attributes;
	late List<MarkerElement> children;

	MarkerElement(String Tag, List<MarkerAttribute> Attributes, List<MarkerElement> Children) {
		this.tag = Tag;
		this.attributes = Attributes;
		this.children = Children;
	}

	MarkerElement._copy(MarkerElement other) {
		this.tag = other.tag;
		this.attributes = other.attributes;
		this.children = other.children;
	}

	MarkerElement copy() {
		return MarkerElement._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is MarkerElement && this.tag == other.tag && this.attributes == other.attributes && this.children == other.children;
	}

	@override
	int get hashCode => Object.hash(this.tag, this.attributes, this.children);
}
