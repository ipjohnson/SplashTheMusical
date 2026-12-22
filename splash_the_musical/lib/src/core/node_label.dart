// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class NodeLabel {
	double? width = 75.0;
	double? height = 100.0;
	double? x = -25.0;
	double? y = 0.0;

	MermaidValue toValue() {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "width", this.width);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "height", this.height);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "x", this.x);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "y", this.y);
		return MermaidValue.fromEntries(entries);
	}

	static NodeLabel fromValue(MermaidValue? value) {
		MermaidValue mapping = value ?? MermaidValue.null_;
		NodeLabel t6001_new = NodeLabel();
		t6001_new.width = ConfigValues.readNumber(mapping.getItem("width"));
		t6001_new.height = ConfigValues.readNumber(mapping.getItem("height"));
		t6001_new.x = ConfigValues.readNumber(mapping.getItem("x"));
		t6001_new.y = ConfigValues.readNumber(mapping.getItem("y"));
		return t6001_new;
	}
}
