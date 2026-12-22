// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ClassBoxContent {
	String? annotation = null;
	late String label;
	late List<ClassBoxLine> members;
	late List<ClassBoxLine> methods;
	double padding = 0.0;
	bool hideEmptyMembersBox = false;
	bool useGradient = false;

	ClassBoxContent(String? Annotation, String Label, List<ClassBoxLine> Members, List<ClassBoxLine> Methods, double Padding, bool HideEmptyMembersBox, bool UseGradient) {
		this.annotation = Annotation;
		this.label = Label;
		this.members = Members;
		this.methods = Methods;
		this.padding = Padding;
		this.hideEmptyMembersBox = HideEmptyMembersBox;
		this.useGradient = UseGradient;
	}

	ClassBoxContent._copy(ClassBoxContent other) {
		this.annotation = other.annotation;
		this.label = other.label;
		this.members = other.members;
		this.methods = other.methods;
		this.padding = other.padding;
		this.hideEmptyMembersBox = other.hideEmptyMembersBox;
		this.useGradient = other.useGradient;
	}

	ClassBoxContent copy() {
		return ClassBoxContent._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ClassBoxContent && this.annotation == other.annotation && this.label == other.label && this.members == other.members && this.methods == other.methods && (this.padding == other.padding || (this.padding.isNaN && other.padding.isNaN)) && this.hideEmptyMembersBox == other.hideEmptyMembersBox && this.useGradient == other.useGradient;
	}

	@override
	int get hashCode => Object.hash(this.annotation, this.label, this.members, this.methods, this.padding, this.hideEmptyMembersBox, this.useGradient);
}
