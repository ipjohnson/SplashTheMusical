// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class UsecaseModelBuilderSymbol implements StructValue {
	int Kind = 0;
	bool Generated = false;
	int First = 0;
	late String LabelText;
	bool LabelMarkdown = false;
	int Shape = 0;
	int Parent = 0;
	String? Stereotype = null;
	int ActorType = 0;
	String? Icon = null;
	int Business = 0;
	bool Package = false;

	UsecaseModelBuilderSymbol();

	UsecaseModelBuilderSymbol._copy(UsecaseModelBuilderSymbol other) {
		this.Kind = other.Kind;
		this.Generated = other.Generated;
		this.First = other.First;
		this.LabelText = other.LabelText;
		this.LabelMarkdown = other.LabelMarkdown;
		this.Shape = other.Shape;
		this.Parent = other.Parent;
		this.Stereotype = other.Stereotype;
		this.ActorType = other.ActorType;
		this.Icon = other.Icon;
		this.Business = other.Business;
		this.Package = other.Package;
	}

	UsecaseModelBuilderSymbol copy() {
		return UsecaseModelBuilderSymbol._copy(this);
	}
}
