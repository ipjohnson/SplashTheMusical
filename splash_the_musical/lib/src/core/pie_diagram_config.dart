// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class PieDiagramConfig {
	double? useWidth = 984.0;
	bool? useMaxWidth = true;
	String? theme = null;
	String? look = null;
	String? layout = null;
	double? textPosition = 0.75;
	double? donutHole = 0.0;
	String? legendPosition = "right";
	String? highlightSlice = "";

	MermaidValue toValue() {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "useWidth", this.useWidth);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "useMaxWidth", this.useMaxWidth);
		ConfigValues.addOrderedDictionaryStringString(entries, "theme", this.theme);
		ConfigValues.addOrderedDictionaryStringString(entries, "look", this.look);
		ConfigValues.addOrderedDictionaryStringString(entries, "layout", this.layout);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "textPosition", this.textPosition);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "donutHole", this.donutHole);
		ConfigValues.addOrderedDictionaryStringString(entries, "legendPosition", this.legendPosition);
		ConfigValues.addOrderedDictionaryStringString(entries, "highlightSlice", this.highlightSlice);
		return MermaidValue.fromEntries(entries);
	}

	static PieDiagramConfig fromValue(MermaidValue? value) {
		MermaidValue mapping = value ?? MermaidValue.null_;
		PieDiagramConfig t6003_new = PieDiagramConfig();
		t6003_new.useWidth = ConfigValues.readNumber(mapping.getItem("useWidth"));
		t6003_new.useMaxWidth = ConfigValues.readBoolean(mapping.getItem("useMaxWidth"));
		t6003_new.theme = ConfigValues.readString(mapping.getItem("theme"));
		t6003_new.look = ConfigValues.readString(mapping.getItem("look"));
		t6003_new.layout = ConfigValues.readString(mapping.getItem("layout"));
		t6003_new.textPosition = ConfigValues.readNumber(mapping.getItem("textPosition"));
		t6003_new.donutHole = ConfigValues.readNumber(mapping.getItem("donutHole"));
		t6003_new.legendPosition = ConfigValues.readString(mapping.getItem("legendPosition"));
		t6003_new.highlightSlice = ConfigValues.readString(mapping.getItem("highlightSlice"));
		return t6003_new;
	}
}
