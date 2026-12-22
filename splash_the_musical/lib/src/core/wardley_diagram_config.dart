// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class WardleyDiagramConfig {
	double? useWidth = null;
	bool? useMaxWidth = null;
	String? theme = null;
	String? look = null;
	String? layout = null;
	double? width = null;
	double? height = null;
	double? padding = null;
	double? nodeRadius = null;
	double? nodeLabelOffset = null;
	double? axisFontSize = null;
	double? labelFontSize = null;
	bool? showGrid = null;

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
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "nodeRadius", this.nodeRadius);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "nodeLabelOffset", this.nodeLabelOffset);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "axisFontSize", this.axisFontSize);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "labelFontSize", this.labelFontSize);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "showGrid", this.showGrid);
		return MermaidValue.fromEntries(entries);
	}

	static WardleyDiagramConfig fromValue(MermaidValue? value) {
		MermaidValue mapping = value ?? MermaidValue.null_;
		WardleyDiagramConfig t6017_new = WardleyDiagramConfig();
		t6017_new.useWidth = ConfigValues.readNumber(mapping.getItem("useWidth"));
		t6017_new.useMaxWidth = ConfigValues.readBoolean(mapping.getItem("useMaxWidth"));
		t6017_new.theme = ConfigValues.readString(mapping.getItem("theme"));
		t6017_new.look = ConfigValues.readString(mapping.getItem("look"));
		t6017_new.layout = ConfigValues.readString(mapping.getItem("layout"));
		t6017_new.width = ConfigValues.readNumber(mapping.getItem("width"));
		t6017_new.height = ConfigValues.readNumber(mapping.getItem("height"));
		t6017_new.padding = ConfigValues.readNumber(mapping.getItem("padding"));
		t6017_new.nodeRadius = ConfigValues.readNumber(mapping.getItem("nodeRadius"));
		t6017_new.nodeLabelOffset = ConfigValues.readNumber(mapping.getItem("nodeLabelOffset"));
		t6017_new.axisFontSize = ConfigValues.readNumber(mapping.getItem("axisFontSize"));
		t6017_new.labelFontSize = ConfigValues.readNumber(mapping.getItem("labelFontSize"));
		t6017_new.showGrid = ConfigValues.readBoolean(mapping.getItem("showGrid"));
		return t6017_new;
	}
}
