// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SubGraphTitleMarginConfig {
	double? top = 0.0;
	double? bottom = 0.0;

	MermaidValue toValue() {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "top", this.top);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "bottom", this.bottom);
		return MermaidValue.fromEntries(entries);
	}

	static SubGraphTitleMarginConfig fromValue(MermaidValue? value) {
		MermaidValue mapping = value ?? MermaidValue.null_;
		SubGraphTitleMarginConfig t6011_new = SubGraphTitleMarginConfig();
		t6011_new.top = ConfigValues.readNumber(mapping.getItem("top"));
		t6011_new.bottom = ConfigValues.readNumber(mapping.getItem("bottom"));
		return t6011_new;
	}
}
