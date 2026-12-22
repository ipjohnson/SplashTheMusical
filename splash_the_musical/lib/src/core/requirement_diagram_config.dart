// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RequirementDiagramConfig {
	double? useWidth = null;
	bool? useMaxWidth = true;
	String? theme = "redux-color";
	String? look = "neo";
	String? layout = null;
	String? rectFill = "#f9f9f9";
	String? textColor = "#333";
	String? rectBorderSize = "0.5px";
	String? rectBorderColor = "#bbb";
	double? rectMinWidth = 200.0;
	double? rectMinHeight = 200.0;
	double? fontSize = 14.0;
	double? rectPadding = 10.0;
	double? lineHeight = 20.0;

	MermaidValue toValue() {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "useWidth", this.useWidth);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "useMaxWidth", this.useMaxWidth);
		ConfigValues.addOrderedDictionaryStringString(entries, "theme", this.theme);
		ConfigValues.addOrderedDictionaryStringString(entries, "look", this.look);
		ConfigValues.addOrderedDictionaryStringString(entries, "layout", this.layout);
		ConfigValues.addOrderedDictionaryStringString(entries, "rect_fill", this.rectFill);
		ConfigValues.addOrderedDictionaryStringString(entries, "text_color", this.textColor);
		ConfigValues.addOrderedDictionaryStringString(entries, "rect_border_size", this.rectBorderSize);
		ConfigValues.addOrderedDictionaryStringString(entries, "rect_border_color", this.rectBorderColor);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "rect_min_width", this.rectMinWidth);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "rect_min_height", this.rectMinHeight);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "fontSize", this.fontSize);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "rect_padding", this.rectPadding);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "line_height", this.lineHeight);
		return MermaidValue.fromEntries(entries);
	}

	static RequirementDiagramConfig fromValue(MermaidValue? value) {
		MermaidValue mapping = value ?? MermaidValue.null_;
		RequirementDiagramConfig t6007_new = RequirementDiagramConfig();
		t6007_new.useWidth = ConfigValues.readNumber(mapping.getItem("useWidth"));
		t6007_new.useMaxWidth = ConfigValues.readBoolean(mapping.getItem("useMaxWidth"));
		t6007_new.theme = ConfigValues.readString(mapping.getItem("theme"));
		t6007_new.look = ConfigValues.readString(mapping.getItem("look"));
		t6007_new.layout = ConfigValues.readString(mapping.getItem("layout"));
		t6007_new.rectFill = ConfigValues.readString(mapping.getItem("rect_fill"));
		t6007_new.textColor = ConfigValues.readString(mapping.getItem("text_color"));
		t6007_new.rectBorderSize = ConfigValues.readString(mapping.getItem("rect_border_size"));
		t6007_new.rectBorderColor = ConfigValues.readString(mapping.getItem("rect_border_color"));
		t6007_new.rectMinWidth = ConfigValues.readNumber(mapping.getItem("rect_min_width"));
		t6007_new.rectMinHeight = ConfigValues.readNumber(mapping.getItem("rect_min_height"));
		t6007_new.fontSize = ConfigValues.readNumber(mapping.getItem("fontSize"));
		t6007_new.rectPadding = ConfigValues.readNumber(mapping.getItem("rect_padding"));
		t6007_new.lineHeight = ConfigValues.readNumber(mapping.getItem("line_height"));
		return t6007_new;
	}
}
