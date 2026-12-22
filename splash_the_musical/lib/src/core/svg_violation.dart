// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SvgViolation {
	late String kind;
	late String name;
	String? parentElement = null;

	SvgViolation.ofStringStringString(String Kind, String Name, String? ParentElement) {
		this.kind = Kind;
		this.name = Name;
		this.parentElement = ParentElement;
	}

	SvgViolation();

	SvgViolation._copy(SvgViolation other) {
		this.kind = other.kind;
		this.name = other.name;
		this.parentElement = other.parentElement;
	}

	SvgViolation copy() {
		return SvgViolation._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SvgViolation && this.kind == other.kind && this.name == other.name && this.parentElement == other.parentElement;
	}

	@override
	int get hashCode => Object.hash(this.kind, this.name, this.parentElement);

	String toString() {
		return (this.parentElement != null) ? "${this.kind} '${this.name}' on <${this.parentElement!}>" : "${this.kind} <${this.name}>";
	}
}
