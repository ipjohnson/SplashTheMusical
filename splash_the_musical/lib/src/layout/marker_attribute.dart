// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class MarkerAttribute {
	late String name;
	late String value;
	int theme = 0;
	bool isStyle = false;

	MarkerAttribute.ofStringStringMarkerThemeValueBool(String Name, String Value, int Theme, bool IsStyle) {
		this.name = Name;
		this.value = Value;
		this.theme = Theme;
		this.isStyle = IsStyle;
	}

	MarkerAttribute();

	MarkerAttribute._copy(MarkerAttribute other) {
		this.name = other.name;
		this.value = other.value;
		this.theme = other.theme;
		this.isStyle = other.isStyle;
	}

	MarkerAttribute copy() {
		return MarkerAttribute._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is MarkerAttribute && this.name == other.name && this.value == other.value && this.theme == other.theme && this.isStyle == other.isStyle;
	}

	@override
	int get hashCode => Object.hash(this.name, this.value, this.theme, this.isStyle);
}
