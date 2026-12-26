// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AgentflowDiagramConfig {
	double? useWidth = null;
	bool? useMaxWidth = true;
	String? theme = "redux-color";
	String? look = "neo";
	String? layout = null;
	double? titleTopMargin = 25.0;
	double? diagramPadding = 8.0;
	double? nodeSpacing = 50.0;
	double? rankSpacing = 50.0;
	double? wrappingWidth = 120.0;
	double? minNodeWidth = 120.0;

	MermaidValue toValue() {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "useWidth", this.useWidth);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "useMaxWidth", this.useMaxWidth);
		ConfigValues.addOrderedDictionaryStringString(entries, "theme", this.theme);
		ConfigValues.addOrderedDictionaryStringString(entries, "look", this.look);
		ConfigValues.addOrderedDictionaryStringString(entries, "layout", this.layout);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "titleTopMargin", this.titleTopMargin);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "diagramPadding", this.diagramPadding);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "nodeSpacing", this.nodeSpacing);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "rankSpacing", this.rankSpacing);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "wrappingWidth", this.wrappingWidth);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "minNodeWidth", this.minNodeWidth);
		return MermaidValue.fromEntries(entries);
	}

	static AgentflowDiagramConfig fromValue(MermaidValue? value) {
		MermaidValue mapping = value ?? MermaidValue.null_;
		AgentflowDiagramConfig t6024_new = AgentflowDiagramConfig();
		t6024_new.useWidth = ConfigValues.readNumber(mapping.getItem("useWidth"));
		t6024_new.useMaxWidth = ConfigValues.readBoolean(mapping.getItem("useMaxWidth"));
		t6024_new.theme = ConfigValues.readString(mapping.getItem("theme"));
		t6024_new.look = ConfigValues.readString(mapping.getItem("look"));
		t6024_new.layout = ConfigValues.readString(mapping.getItem("layout"));
		t6024_new.titleTopMargin = ConfigValues.readNumber(mapping.getItem("titleTopMargin"));
		t6024_new.diagramPadding = ConfigValues.readNumber(mapping.getItem("diagramPadding"));
		t6024_new.nodeSpacing = ConfigValues.readNumber(mapping.getItem("nodeSpacing"));
		t6024_new.rankSpacing = ConfigValues.readNumber(mapping.getItem("rankSpacing"));
		t6024_new.wrappingWidth = ConfigValues.readNumber(mapping.getItem("wrappingWidth"));
		t6024_new.minNodeWidth = ConfigValues.readNumber(mapping.getItem("minNodeWidth"));
		return t6024_new;
	}
}
