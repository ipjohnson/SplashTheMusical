// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class VennDiagramConfig {
	double? useWidth = null;
	bool? useMaxWidth = true;
	String? theme = "redux-color";
	String? look = "neo";
	String? layout = null;
	double? width = 800.0;
	double? height = 450.0;
	double? padding = 8.0;
	bool? useDebugLayout = false;

	MermaidValue toValue() {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "useWidth", this.useWidth);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "useMaxWidth", this.useMaxWidth);
		ConfigValues.addOrderedDictionaryStringString(entries, "theme", this.theme);
		ConfigValues.addOrderedDictionaryStringString(entries, "look", this.look);
		ConfigValues.addOrderedDictionaryStringString(entries, "layout", this.layout);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "width", this.width);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "height", this.height);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "padding", this.padding);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "useDebugLayout", this.useDebugLayout);
		return MermaidValue.fromEntries(entries);
	}

	static VennDiagramConfig fromValue(MermaidValue? value) {
		MermaidValue mapping = value ?? MermaidValue.null_;
		VennDiagramConfig t6016_new = VennDiagramConfig();
		t6016_new.useWidth = ConfigValues.readNumber(mapping.getItem("useWidth"));
		t6016_new.useMaxWidth = ConfigValues.readBoolean(mapping.getItem("useMaxWidth"));
		t6016_new.theme = ConfigValues.readString(mapping.getItem("theme"));
		t6016_new.look = ConfigValues.readString(mapping.getItem("look"));
		t6016_new.layout = ConfigValues.readString(mapping.getItem("layout"));
		t6016_new.width = ConfigValues.readNumber(mapping.getItem("width"));
		t6016_new.height = ConfigValues.readNumber(mapping.getItem("height"));
		t6016_new.padding = ConfigValues.readNumber(mapping.getItem("padding"));
		t6016_new.useDebugLayout = ConfigValues.readBoolean(mapping.getItem("useDebugLayout"));
		return t6016_new;
	}
}
