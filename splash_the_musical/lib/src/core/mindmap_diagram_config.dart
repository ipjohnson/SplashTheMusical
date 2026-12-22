// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MindmapDiagramConfig {
	double? useWidth = null;
	bool? useMaxWidth = true;
	String? theme = null;
	String? look = null;
	String? layout = null;
	String? colorBy = "branch";
	double? padding = 10.0;
	double? maxNodeWidth = 200.0;
	String? layoutAlgorithm = "cose-bilkent";

	MermaidValue toValue() {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "useWidth", this.useWidth);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "useMaxWidth", this.useMaxWidth);
		ConfigValues.addOrderedDictionaryStringString(entries, "theme", this.theme);
		ConfigValues.addOrderedDictionaryStringString(entries, "look", this.look);
		ConfigValues.addOrderedDictionaryStringString(entries, "layout", this.layout);
		ConfigValues.addOrderedDictionaryStringString(entries, "colorBy", this.colorBy);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "padding", this.padding);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "maxNodeWidth", this.maxNodeWidth);
		ConfigValues.addOrderedDictionaryStringString(entries, "layoutAlgorithm", this.layoutAlgorithm);
		return MermaidValue.fromEntries(entries);
	}

	static MindmapDiagramConfig fromValue(MermaidValue? value) {
		MermaidValue mapping = value ?? MermaidValue.null_;
		MindmapDiagramConfig t6000_new = MindmapDiagramConfig();
		t6000_new.useWidth = ConfigValues.readNumber(mapping.getItem("useWidth"));
		t6000_new.useMaxWidth = ConfigValues.readBoolean(mapping.getItem("useMaxWidth"));
		t6000_new.theme = ConfigValues.readString(mapping.getItem("theme"));
		t6000_new.look = ConfigValues.readString(mapping.getItem("look"));
		t6000_new.layout = ConfigValues.readString(mapping.getItem("layout"));
		t6000_new.colorBy = ConfigValues.readString(mapping.getItem("colorBy"));
		t6000_new.padding = ConfigValues.readNumber(mapping.getItem("padding"));
		t6000_new.maxNodeWidth = ConfigValues.readNumber(mapping.getItem("maxNodeWidth"));
		t6000_new.layoutAlgorithm = ConfigValues.readString(mapping.getItem("layoutAlgorithm"));
		return t6000_new;
	}
}
