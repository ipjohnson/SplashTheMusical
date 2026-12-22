// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SankeyDiagramConfig {
	double? useWidth = null;
	bool? useMaxWidth = true;
	String? theme = null;
	String? look = null;
	String? layout = null;
	double? width = 600.0;
	double? height = 400.0;
	String? linkColor = "gradient";
	String? nodeAlignment = "justify";
	bool? showValues = true;
	String? prefix = "";
	String? suffix = "";
	double? nodeWidth = 10.0;
	double? nodePadding = 12.0;
	String? labelStyle = "legacy";
	Map<String, String>? nodeColors = null;

	MermaidValue toValue() {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "useWidth", this.useWidth);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "useMaxWidth", this.useMaxWidth);
		ConfigValues.addOrderedDictionaryStringString(entries, "theme", this.theme);
		ConfigValues.addOrderedDictionaryStringString(entries, "look", this.look);
		ConfigValues.addOrderedDictionaryStringString(entries, "layout", this.layout);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "width", this.width);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "height", this.height);
		ConfigValues.addOrderedDictionaryStringString(entries, "linkColor", this.linkColor);
		ConfigValues.addOrderedDictionaryStringString(entries, "nodeAlignment", this.nodeAlignment);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "showValues", this.showValues);
		ConfigValues.addOrderedDictionaryStringString(entries, "prefix", this.prefix);
		ConfigValues.addOrderedDictionaryStringString(entries, "suffix", this.suffix);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "nodeWidth", this.nodeWidth);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "nodePadding", this.nodePadding);
		ConfigValues.addOrderedDictionaryStringString(entries, "labelStyle", this.labelStyle);
		ConfigValues.addOrderedDictionaryStringIReadOnlyDictionary(entries, "nodeColors", this.nodeColors);
		return MermaidValue.fromEntries(entries);
	}

	static SankeyDiagramConfig fromValue(MermaidValue? value) {
		MermaidValue mapping = value ?? MermaidValue.null_;
		SankeyDiagramConfig t6008_new = SankeyDiagramConfig();
		t6008_new.useWidth = ConfigValues.readNumber(mapping.getItem("useWidth"));
		t6008_new.useMaxWidth = ConfigValues.readBoolean(mapping.getItem("useMaxWidth"));
		t6008_new.theme = ConfigValues.readString(mapping.getItem("theme"));
		t6008_new.look = ConfigValues.readString(mapping.getItem("look"));
		t6008_new.layout = ConfigValues.readString(mapping.getItem("layout"));
		t6008_new.width = ConfigValues.readNumber(mapping.getItem("width"));
		t6008_new.height = ConfigValues.readNumber(mapping.getItem("height"));
		t6008_new.linkColor = ConfigValues.readString(mapping.getItem("linkColor"));
		t6008_new.nodeAlignment = ConfigValues.readString(mapping.getItem("nodeAlignment"));
		t6008_new.showValues = ConfigValues.readBoolean(mapping.getItem("showValues"));
		t6008_new.prefix = ConfigValues.readString(mapping.getItem("prefix"));
		t6008_new.suffix = ConfigValues.readString(mapping.getItem("suffix"));
		t6008_new.nodeWidth = ConfigValues.readNumber(mapping.getItem("nodeWidth"));
		t6008_new.nodePadding = ConfigValues.readNumber(mapping.getItem("nodePadding"));
		t6008_new.labelStyle = ConfigValues.readString(mapping.getItem("labelStyle"));
		t6008_new.nodeColors = ConfigValues.readStringMap(mapping.getItem("nodeColors"));
		return t6008_new;
	}
}
