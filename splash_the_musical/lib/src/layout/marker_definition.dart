// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class MarkerDefinition {
	late String name;
	String? class_ = null;
	bool inDefs = false;
	late List<MarkerAttribute> attributes;
	late List<MarkerElement> children;

	MarkerDefinition(String Name, String? Class, bool InDefs, List<MarkerAttribute> Attributes, List<MarkerElement> Children) {
		this.name = Name;
		this.class_ = Class;
		this.inDefs = InDefs;
		this.attributes = Attributes;
		this.children = Children;
	}

	MarkerDefinition._copy(MarkerDefinition other) {
		this.name = other.name;
		this.class_ = other.class_;
		this.inDefs = other.inDefs;
		this.attributes = other.attributes;
		this.children = other.children;
	}

	MarkerDefinition copy() {
		return MarkerDefinition._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is MarkerDefinition && this.name == other.name && this.class_ == other.class_ && this.inDefs == other.inDefs && this.attributes == other.attributes && this.children == other.children;
	}

	@override
	int get hashCode => Object.hash(this.name, this.class_, this.inDefs, this.attributes, this.children);
}
